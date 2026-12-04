// Moves the real cursor between the mirror area and the virtual display with a low-level mouse hook.
// Entering the mirror area jumps to the matching point on the virtual display; leaving the virtual display
// over an edge jumps to the matching point just outside the mirror area (if a display is there), else it stops at the edge.
// Direct moves from a local display into the virtual display are blocked, wherever the virtual display lies, so for the
// user it is no display of its own. The cursor only jumps while a window on the virtual display has the focus and only where
// the mirror area is not covered by another window; a click on the visible mirror area without that focus moves the cursor
// to the matching point and repeats the click there, which focuses the app. Losing the focus returns the cursor.
// While a window is being dragged, the cursor jumps into the virtual display regardless, so the window can be moved there –
// always if DragIntoArea is on, otherwise only while Ctrl is held. Every button press inside the area raises AreaPressed.
// Depends on: Native, DisplayLayout. The hook runs on the UI thread (needs its message loop).

using System.Drawing;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal sealed class MouseRouter : IDisposable
{
    private const int MinFocusOverlap = 64;

    private readonly DisplayLayout _layout;
    private readonly IntPtr _mirrorHandle;
    private readonly Native.LowLevelMouseProc _callback;
    private IntPtr _hook;

    public MouseRouter(DisplayLayout layout, IntPtr mirrorHandle)
    {
        _layout = layout;
        _mirrorHandle = mirrorHandle;
        _callback = OnMouse;
    }

    public static bool DragIntoArea { get; set; }

    public bool Suspended { get; set; }

    public event Action? AreaPressed;

    public void Install()
    {
        _hook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _callback, Native.GetModuleHandle(null), 0);

        if (_hook == IntPtr.Zero)
            throw new InvalidOperationException($"Mouse hook failed ({Marshal.GetLastWin32Error()}).");
    }

    public void Dispose()
    {
        if (_hook != IntPtr.Zero)
        {
            Native.UnhookWindowsHookEx(_hook);
            _hook = IntPtr.Zero;
        }

        ReturnCursor();
    }

    public void ReturnCursor()
    {
        Native.GetCursorPos(out var current);

        if (_layout.VirtualBounds.Contains(current.X, current.Y))
        {
            var target = Map(new Point(current.X, current.Y), _layout.VirtualBounds, _layout.MirrorArea);
            Native.SetCursorPos(target.X, target.Y);
        }
    }


    // --- Hook

    private IntPtr OnMouse(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && !Suspended)
        {
            var data = Marshal.PtrToStructure<Native.MSLLHOOKSTRUCT>(lParam);
            var point = new Point(data.Pt.X, data.Pt.Y);
            var message = wParam.ToInt32();

            if (message == Native.WM_MOUSEMOVE && Route(point))
                return 1;

            if ((message == Native.WM_LBUTTONDOWN || message == Native.WM_RBUTTONDOWN)
                && (_layout.MirrorArea.Contains(point) || _layout.VirtualBounds.Contains(point)))
                AreaPressed?.Invoke();

            if ((message == Native.WM_LBUTTONDOWN || message == Native.WM_RBUTTONDOWN) && (data.Flags & Native.LLMHF_INJECTED) == 0
                && ForwardClick(point, message == Native.WM_LBUTTONDOWN))
                return 1;
        }

        return Native.CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    private bool ForwardClick(Point point, bool left)
    {
        if (!_layout.MirrorArea.Contains(point) || !IsMirrorVisibleAt(point) || AppHasFocus())
            return false;

        var target = Map(point, _layout.MirrorArea, _layout.VirtualBounds);
        Native.SetCursorPos(target.X, target.Y);

        var input = new Native.INPUT
        {
            Type = Native.INPUT_MOUSE,
            Mouse = new Native.MOUSEINPUT { Flags = left ? Native.MOUSEEVENTF_LEFTDOWN : Native.MOUSEEVENTF_RIGHTDOWN }
        };

        Native.SendInput(1, [input], Marshal.SizeOf<Native.INPUT>());
        return true;
    }

    public bool AppHasFocus()
    {
        var foreground = Native.GetForegroundWindow();

        if (foreground == IntPtr.Zero || !Native.GetWindowRect(foreground, out var rect))
            return false;

        var overlap = Rectangle.Intersect(_layout.VirtualBounds, Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom));

        return overlap.Width >= MinFocusOverlap && overlap.Height >= MinFocusOverlap;
    }

    private static bool IsDraggingWindow()
    {
        if (!DragIntoArea && (Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) == 0)
            return false;

        var foreground = Native.GetForegroundWindow();

        if (foreground == IntPtr.Zero)
            return false;

        var info = new Native.GUITHREADINFO { Size = Marshal.SizeOf<Native.GUITHREADINFO>() };

        return Native.GetGUIThreadInfo(Native.GetWindowThreadProcessId(foreground, out _), ref info)
            && (info.Flags & Native.GUI_INMOVESIZE) != 0;
    }

    private bool IsMirrorVisibleAt(Point point)
    {
        var window = Native.WindowFromPoint(new Native.POINT { X = point.X, Y = point.Y });

        return window != IntPtr.Zero && Native.GetAncestor(window, Native.GA_ROOT) == _mirrorHandle;
    }

    private bool Route(Point next)
    {
        var virtualBounds = _layout.VirtualBounds;
        var mirror = _layout.MirrorArea;

        Native.GetCursorPos(out var currentPos);
        var inVirtual = virtualBounds.Contains(currentPos.X, currentPos.Y);
        var nextInVirtual = virtualBounds.Contains(next);

        if (inVirtual && nextInVirtual)
        {
            if (AppHasFocus() || IsDraggingWindow())
                return false;

            var back = Map(next, virtualBounds, mirror);
            Native.SetCursorPos(back.X, back.Y);
            return true;
        }

        if (inVirtual)
        {
            LeaveVirtual(next);
            return true;
        }

        if (nextInVirtual)
            return true;

        if (mirror.Contains(next) && (AppHasFocus() && IsMirrorVisibleAt(next) || IsDraggingWindow()))
        {
            var target = Map(next, mirror, virtualBounds);
            Native.SetCursorPos(target.X, target.Y);
            return true;
        }

        return false;
    }

    private void LeaveVirtual(Point next)
    {
        var virtualBounds = _layout.VirtualBounds;
        var mirror = _layout.MirrorArea;

        var clamped = Clamp(next, virtualBounds);
        var mapped = Map(clamped, virtualBounds, mirror);

        var x = next.X < virtualBounds.Left ? mirror.Left - 1
            : next.X >= virtualBounds.Right ? mirror.Right
            : mapped.X;
        var y = next.Y < virtualBounds.Top ? mirror.Top - 1
            : next.Y >= virtualBounds.Bottom ? mirror.Bottom
            : mapped.Y;
        var exit = new Point(x, y);

        var onDisplay = Native.MonitorFromPoint(new Native.POINT { X = exit.X, Y = exit.Y }, Native.MONITOR_DEFAULTTONULL) != IntPtr.Zero;

        if (onDisplay && !virtualBounds.Contains(exit) && !mirror.Contains(exit))
            Native.SetCursorPos(exit.X, exit.Y);
        else
            Native.SetCursorPos(clamped.X, clamped.Y);
    }


    // --- Geometry

    private static Point Clamp(Point point, Rectangle bounds)
    {
        return new Point(
            Math.Clamp(point.X, bounds.Left, bounds.Right - 1),
            Math.Clamp(point.Y, bounds.Top, bounds.Bottom - 1));
    }

    private static Point Map(Point point, Rectangle from, Rectangle to)
    {
        var x = to.Left + (int)((long)(point.X - from.Left) * to.Width / from.Width);
        var y = to.Top + (int)((long)(point.Y - from.Top) * to.Height / from.Height);

        return Clamp(new Point(x, y), to);
    }
}
