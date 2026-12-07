// Moves the real cursor between the mirror area and the virtual display with a low-level mouse hook.
// Entering the mirror area jumps to the matching point on the virtual display; leaving the virtual display
// over an edge jumps to the matching point just outside the mirror area (if a display is there), else it stops at the edge.
// Direct moves from a local display into the virtual display are blocked, wherever the virtual display lies, so for the
// user it is no display of its own. The cursor only jumps while a window on the virtual display has the focus and only where
// the mirror area is not covered by another window; a click on the visible mirror area without that focus moves the cursor
// to the matching point, brings the app window there to the front and repeats the whole click there (the own button-up is
// dropped) – also when the taskbar has the focus, which swallows a lone click; until the app has the focus (at most 1 s) the
// cursor stays in the virtual display, and movements still in area coordinates are mapped into it instead of counting as
// leaving. Losing the focus returns the cursor.
// A window dragged over the area is not dragged across (that would start Windows snap at the display border): the cursor
// stays on the monitor. Letting it go over the area moves it onto the virtual display at the matching spot (WindowDropped)
// if DragIntoArea is Automatic, or WithCtrl while Ctrl is held; otherwise nothing happens. Desktop and taskbar windows, and
// windows lying mostly elsewhere, never count as the app.
// On dropping, Windows' own drag ends normally (the window stays where it was let go; cancelling would put it back where
// the drag began first); the receiver moves it once the drag has ended (IsMoving).
// Dragging out follows DragIntoArea too (MayCross); when it is not allowed the cursor is held so the window stops at the
// edge of the virtual display. GetHintWindow tells the mirror window which dragged window to fade (would cross now).
// The way out: as soon as a dragged window would cross the edge of the virtual display (its part beyond would really
// lie on the neighbouring monitor), the cursor jumps to the matching spot on the area and Windows' own drag carries the
// window along: it then lies on the local display where it was seen in the area (HandOver). A cursor reaching the edge
// with a window still dragged jumps next to the area the same way. Cancelling the drag would put window and cursor
// back where it started.
// At the inner edge the cursor lands beyond the splitter (bar and tab), so a press there cannot grab it.
// A window being resized (cursor on its border) keeps the cursor inside the virtual display.
// Every cursor jump and button press in the area is logged (Verbose) with its reason.
// Depends on: Native, DisplayLayout, WindowFinder (title for the log), Log. The hook runs on the UI thread (needs its message loop).

using System.Drawing;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal sealed class MouseRouter : IDisposable
{
    private const int MinFocusOverlap = 64;

    private const int ForwardGraceMilliseconds = 1000;

    private const int ResizeBorder = 10;

    private const int HintEdge = 64;

    private static readonly HashSet<string> ShellClasses = ["Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "TaskbarExtendedUIFlyout"];

    private readonly DisplayLayout _layout;
    private readonly IntPtr _mirrorHandle;
    private readonly Native.LowLevelMouseProc _callback;
    private IntPtr _hook;
    private long _forwardUntil;
    private bool _swallowUp;
    private bool _holdLogged;

    public MouseRouter(DisplayLayout layout, IntPtr mirrorHandle)
    {
        _layout = layout;
        _mirrorHandle = mirrorHandle;
        _callback = OnMouse;
    }

    public static DragMode DragIntoArea { get; set; } = DragMode.WithCtrl;

    public bool Suspended { get; set; }

    // While the movable window itself is dragged, the pointer is never sent onto the virtual display.
    public bool FrameDragging { get; set; }

    public event Action<IntPtr, Rectangle>? WindowDropped;

    public event Action<IntPtr>? WindowDraggedOut;

    public event Action? AreaClicked;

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
            Jump(new Point(current.X, current.Y), target, "returned from the virtual display");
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
                Log.Verbose($"Button down at {point.X},{point.Y} ({((data.Flags & Native.LLMHF_INJECTED) != 0 ? "injected" : "user")}), app focus {AppHasFocus()}.");

            if ((message == Native.WM_LBUTTONDOWN || message == Native.WM_RBUTTONDOWN) && (data.Flags & Native.LLMHF_INJECTED) == 0
                && ForwardClick(point, message == Native.WM_LBUTTONDOWN))
                return 1;

            if (message == Native.WM_LBUTTONUP && (data.Flags & Native.LLMHF_INJECTED) == 0 && _layout.MirrorArea.Contains(point))
                DropWindow(point);

            if ((message == Native.WM_LBUTTONUP || message == Native.WM_RBUTTONUP) && (data.Flags & Native.LLMHF_INJECTED) == 0 && _swallowUp)
            {
                _swallowUp = false;
                return 1;
            }
        }

        return Native.CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    private bool ForwardClick(Point point, bool left)
    {
        if (!_layout.MirrorArea.Contains(point) || !IsMirrorVisibleAt(point) || AppHasFocus())
            return false;

        var target = Map(point, _layout.MirrorArea, _layout.VirtualBounds);
        AreaClicked?.Invoke();
        _forwardUntil = Environment.TickCount64 + ForwardGraceMilliseconds;
        Jump(point, target, "click on the area without app focus, click repeated there");

        var app = Native.GetAncestor(Native.WindowFromPoint(new Native.POINT { X = target.X, Y = target.Y }), Native.GA_ROOT);
        var activated = app != IntPtr.Zero && !IsShellWindow(app) && Native.SetForegroundWindow(app);
        Log.Verbose($"App window 0x{app.ToInt64():X} \"{WindowFinder.GetTitle(app)}\" brought to the front: {activated}.");

        var down = new Native.INPUT
        {
            Type = Native.INPUT_MOUSE,
            Mouse = new Native.MOUSEINPUT { Flags = left ? Native.MOUSEEVENTF_LEFTDOWN : Native.MOUSEEVENTF_RIGHTDOWN }
        };
        var up = new Native.INPUT
        {
            Type = Native.INPUT_MOUSE,
            Mouse = new Native.MOUSEINPUT { Flags = left ? Native.MOUSEEVENTF_LEFTUP : Native.MOUSEEVENTF_RIGHTUP }
        };

        _swallowUp = true;
        Native.SendInput(2, [down, up], Marshal.SizeOf<Native.INPUT>());
        return true;
    }

    public bool AppHasFocus()
    {
        var foreground = Native.GetForegroundWindow();

        if (foreground == IntPtr.Zero || !Native.GetWindowRect(foreground, out var rect))
            return false;

        var bounds = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
        var overlap = Rectangle.Intersect(_layout.VirtualBounds, bounds);

        return overlap.Width >= MinFocusOverlap && overlap.Height >= MinFocusOverlap
            && (long)overlap.Width * overlap.Height * 2 >= (long)bounds.Width * bounds.Height
            && !IsShellWindow(foreground);
    }

    private static bool IsShellWindow(IntPtr window)
    {
        var name = new System.Text.StringBuilder(64);
        Native.GetClassName(window, name, name.Capacity);

        return ShellClasses.Contains(name.ToString());
    }

    private bool IsForwarding()
    {
        if (_forwardUntil == 0)
            return false;

        if (Environment.TickCount64 < _forwardUntil && !AppHasFocus())
            return true;

        _forwardUntil = 0;
        return false;
    }

    private static bool IsDraggingWindow()
    {
        return GetDraggedWindow(false) != IntPtr.Zero;
    }

    private static bool MayCross()
    {
        return DragIntoArea == DragMode.Automatic
            || (DragIntoArea == DragMode.WithCtrl && (Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0);
    }

    private static IntPtr GetDraggedWindow(bool gated)
    {
        if (gated && !MayCross())
            return IntPtr.Zero;

        var foreground = Native.GetForegroundWindow();

        if (foreground == IntPtr.Zero)
            return IntPtr.Zero;

        var info = new Native.GUITHREADINFO { Size = Marshal.SizeOf<Native.GUITHREADINFO>() };

        if (!Native.GetGUIThreadInfo(Native.GetWindowThreadProcessId(foreground, out _), ref info) || (info.Flags & Native.GUI_INMOVESIZE) == 0)
            return IntPtr.Zero;

        var window = info.MoveSize != IntPtr.Zero ? Native.GetAncestor(info.MoveSize, Native.GA_ROOT) : foreground;

        // Our own windows (the movable window's frame above all) are never dropped into the area: it would mirror itself.
        Native.GetWindowThreadProcessId(window, out var processId);
        return processId == (uint)Environment.ProcessId ? IntPtr.Zero : window;
    }

    private void DropWindow(Point point)
    {
        if (GetDropBounds(point) is not { } drop)
            return;

        var (window, bounds) = drop;

        Log.Verbose($"Window 0x{window.ToInt64():X} \"{WindowFinder.GetTitle(window)}\" dropped on the area; Windows' drag ends there, moving it to the virtual display.");
        WindowDropped?.Invoke(window, bounds);
    }

    private (IntPtr Window, Rectangle Bounds)? GetDropBounds(Point point)
    {
        var window = GetDraggedWindow(true);

        if (window == IntPtr.Zero || window == _mirrorHandle || !Native.GetWindowRect(window, out var rect))
            return null;

        var virtualBounds = _layout.VirtualBounds;
        var target = Map(point, _layout.MirrorArea, virtualBounds);
        var width = Math.Min(rect.Right - rect.Left, virtualBounds.Width);
        var height = Math.Min(rect.Bottom - rect.Top, virtualBounds.Height);
        var left = Math.Clamp(target.X - (point.X - rect.Left), virtualBounds.Left, virtualBounds.Right - width);
        var top = Math.Clamp(target.Y - (point.Y - rect.Top), virtualBounds.Top, virtualBounds.Bottom - height);

        return (window, new Rectangle(left, top, width, height));
    }

    public IntPtr GetHintWindow(Point cursor)
    {
        if (!MayCross())
            return IntPtr.Zero;

        var window = GetDraggedWindow(false);

        if (window == IntPtr.Zero || window == _mirrorHandle || Native.IsZoomed(window) || IsResizing(cursor)
            || !Native.GetWindowRect(window, out var rect))
            return IntPtr.Zero;

        var bounds = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);

        if (_layout.MirrorArea.Contains(cursor))
            return window;

        var near = Rectangle.Inflate(_layout.VirtualBounds, -HintEdge, -HintEdge);
        return _layout.VirtualBounds.Contains(cursor) && !near.Contains(bounds) ? window : IntPtr.Zero;
    }

    public static bool IsMoving(IntPtr window)
    {
        var info = new Native.GUITHREADINFO { Size = Marshal.SizeOf<Native.GUITHREADINFO>() };

        return Native.GetGUIThreadInfo(Native.GetWindowThreadProcessId(window, out _), ref info) && (info.Flags & Native.GUI_INMOVESIZE) != 0;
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

        if (FrameDragging)
            return nextInVirtual;

        if (inVirtual && nextInVirtual)
        {
            if (HandOver(new Point(currentPos.X, currentPos.Y), next))
                return true;

            if (AppHasFocus() || IsForwarding() || IsDraggingWindow())
                return false;

            var back = Map(next, virtualBounds, mirror);
            Jump(next, back, "app has no focus, back onto the area");
            return true;
        }

        if (inVirtual && mirror.Contains(next))
        {
            var stale = Map(next, mirror, virtualBounds);
            Jump(next, stale, "movement from before the jump, kept in the virtual display");
            return true;
        }

        if (inVirtual)
        {
            LeaveVirtual(next);
            return true;
        }

        if (nextInVirtual)
            return true;

        if (mirror.Contains(next) && (AppHasFocus() || IsForwarding()) && IsMirrorVisibleAt(next) && !IsDraggingWindow())
        {
            var target = Map(next, mirror, virtualBounds);
            Jump(next, target, "into the virtual display (app focused)");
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

        var splitter = _layout.Floating ? 0 : SplitterWindow.TabWidth;
        var x = next.X < virtualBounds.Left ? mirror.Left - 1 - (_layout.MirrorOnLeft ? 0 : splitter)
            : next.X >= virtualBounds.Right ? mirror.Right + (_layout.MirrorOnLeft ? splitter : 0)
            : mapped.X;
        var y = next.Y < virtualBounds.Top ? mirror.Top - 1
            : next.Y >= virtualBounds.Bottom ? mirror.Bottom
            : mapped.Y;
        var exit = new Point(x, y);

        var onDisplay = Native.MonitorFromPoint(new Native.POINT { X = exit.X, Y = exit.Y }, Native.MONITOR_DEFAULTTONULL) != IntPtr.Zero;

        var dragged = GetDraggedWindow(false);

        if (onDisplay && !virtualBounds.Contains(exit) && !mirror.Contains(exit) && !IsResizing(clamped) && (dragged == IntPtr.Zero || MayCross())
            && (dragged != IntPtr.Zero || !AppHoldsMouse()))
        {
            if (dragged != IntPtr.Zero)
                WindowDraggedOut?.Invoke(dragged);

            Jump(next, exit, dragged != IntPtr.Zero
                ? $"window 0x{dragged.ToInt64():X} \"{WindowFinder.GetTitle(dragged)}\" dragged out of the virtual display, Windows' drag goes on"
                : "left the virtual display at its edge");
        }
        else
            Native.SetCursorPos(clamped.X, clamped.Y);
    }


    // A game that holds the mouse limits the cursor to the virtual display (cursor clip); a cursor put outside would be
    // pushed back by Windows to the opposite edge, and the game would pull it back again and again. Then the mouse stays
    // in the game; "Maus freigeben" (Ctrl+Alt+F10) lets it out.
    private bool AppHoldsMouse()
    {
        var holds = Native.GetClipCursor(out var clip)
            && Rectangle.FromLTRB(clip.Left, clip.Top, clip.Right, clip.Bottom) is var rect
            && rect != SystemInformation.VirtualScreen
            && _layout.VirtualBounds.Contains(rect);

        if (holds && !_holdLogged)
            Log.Write("The app holds the mouse in the virtual display; it stays there – Ctrl+Alt+F10 releases it.");

        _holdLogged = holds;
        return holds;
    }

    private bool HandOver(Point cursor, Point next)
    {
        var window = GetDraggedWindow(false);

        if (window == IntPtr.Zero || window == _mirrorHandle || Native.IsZoomed(window) || IsResizing(cursor)
            || !Native.GetWindowRect(window, out var rect))
            return false;

        var virtualBounds = _layout.VirtualBounds;
        var dx = next.X - cursor.X;
        var dy = next.Y - cursor.Y;

        var crossing = (dx < 0 && rect.Left + dx < virtualBounds.Left)
            || (dx > 0 && rect.Right + dx > virtualBounds.Right)
            || (dy < 0 && rect.Top + dy < virtualBounds.Top)
            || (dy > 0 && rect.Bottom + dy > virtualBounds.Bottom);

        if (!crossing)
            return false;

        if (!MayCross())
        {
            var allowedX = dx < 0 ? Math.Min(0, Math.Max(dx, virtualBounds.Left - rect.Left)) : Math.Max(0, Math.Min(dx, virtualBounds.Right - rect.Right));
            var allowedY = dy < 0 ? Math.Min(0, Math.Max(dy, virtualBounds.Top - rect.Top)) : Math.Max(0, Math.Min(dy, virtualBounds.Bottom - rect.Bottom));
            Native.SetCursorPos(cursor.X + allowedX, cursor.Y + allowedY);
            return true;
        }

        var target = Map(next, virtualBounds, _layout.MirrorArea);
        Jump(next, target, $"window 0x{window.ToInt64():X} \"{WindowFinder.GetTitle(window)}\" reaches the edge of the virtual display, handed over to the area spot, Windows' drag goes on");
        return true;
    }

    private bool IsResizing(Point cursor)
    {
        var window = GetDraggedWindow(false);

        if (window == IntPtr.Zero || !Native.GetWindowRect(window, out var rect))
            return false;

        var inner = Rectangle.FromLTRB(rect.Left + ResizeBorder, rect.Top + ResizeBorder, rect.Right - ResizeBorder, rect.Bottom - ResizeBorder);
        return !inner.Contains(cursor);
    }

    private void Jump(Point from, Point to, string reason)
    {
        Native.SetCursorPos(to.X, to.Y);

        var foreground = Native.GetForegroundWindow();
        Log.Verbose($"Cursor {from.X},{from.Y} -> {to.X},{to.Y}: {reason}; foreground 0x{foreground.ToInt64():X} \"{WindowFinder.GetTitle(foreground)}\", app focus {AppHasFocus()}.");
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
