// Extras of the movable window: the taskbar of the virtual display is hidden and its work area set to the whole display,
// every window there is kept maximized (over the taskbar's place) so the app fills the whole display, and a window that is
// minimized while it has the focus (its minimize button) comes back at once. A window that minimizes itself because
// another program got the focus (a full-screen game on Alt+Tab) stays minimized until the next click into the movable
// window. Before it comes back its place is set on the virtual display, so Windows never opens it on another monitor. Checked again every second (Windows may show the taskbar again, e.g. after an Explorer restart); everything is
// given back when the area stops, switches to the strip or the program ends.
// Depends on: Native, WindowFinder, DisplayLayout, Log.

namespace ds.FullscreenBend;

internal sealed partial class BendController
{
    private const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
    private const int SW_HIDE = 0;
    private const int SW_SHOWNA = 8;
    private const uint SPI_SETWORKAREA = 0x002F;
    private const uint MONITOR_DEFAULTTONULL = 0;

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public Native.RECT Monitor;
        public Native.RECT Work;
        public uint Flags;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr MonitorFromRect(ref Native.RECT rect, uint flags);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(uint action, uint param, ref Native.RECT rect, uint winIni);

    private Rectangle? _savedWorkArea;

    private readonly HashSet<IntPtr> _hiddenTaskbars = [];
    private readonly HashSet<IntPtr> _windowsInArea = [];
    private readonly Dictionary<IntPtr, int> _replaced = [];
    private readonly HashSet<IntPtr> _parked = [];
    private IntPtr _minimizeHook;
    private Native.WinEventProc? _minimizeProc;

    private void KeepWindowMode(DisplayLayout layout)
    {
        HideTaskbars(layout.VirtualBounds);
        ClaimWorkArea(layout.VirtualBounds);
        _backdropWindow?.CoverWholeDisplay();
        RefreshWindowsInArea(layout.VirtualBounds);

        if (_minimizeHook == IntPtr.Zero)
        {
            _minimizeProc = (_, _, window, objectId, _, _, _) => OnMinimizeStart(window, objectId);
            _minimizeHook = Native.SetWinEventHook(EVENT_SYSTEM_MINIMIZESTART, EVENT_SYSTEM_MINIMIZESTART, IntPtr.Zero, _minimizeProc, 0, 0, Native.WINEVENT_OUTOFCONTEXT);
        }
    }

    private void LeaveWindowMode()
    {
        if (_minimizeHook != IntPtr.Zero)
        {
            Native.UnhookWinEvent(_minimizeHook);
            _minimizeHook = IntPtr.Zero;
            _minimizeProc = null;
        }

        _windowsInArea.Clear();
        _parked.Clear();

        if (_savedWorkArea is { } saved)
        {
            SetWorkArea(saved);
            _savedWorkArea = null;
        }

        foreach (var taskbar in _hiddenTaskbars)
            Native.ShowWindow(taskbar, SW_SHOWNA);

        if (_hiddenTaskbars.Count > 0)
            Log.Write("Taskbar of the virtual display shown again.");

        _hiddenTaskbars.Clear();
    }

    private void HideTaskbars(Rectangle bounds)
    {
        Native.EnumWindows((window, _) =>
        {
            var name = new System.Text.StringBuilder(64);
            Native.GetClassName(window, name, name.Capacity);

            if (name.ToString() is "Shell_SecondaryTrayWnd" or "Shell_TrayWnd" && Native.IsWindowVisible(window) && WindowFinder.IsOn(window, bounds))
            {
                Native.ShowWindow(window, SW_HIDE);

                if (_hiddenTaskbars.Add(window))
                    Log.Write("Taskbar of the virtual display hidden (movable window).");
            }

            return true;
        }, IntPtr.Zero);
    }

    // The hidden taskbar keeps its place reserved: maximized windows would end above it. The work area of the virtual
    // display is set to the whole display instead (without a broadcast to all windows, which can block), and the
    // maximized windows there are maximized once more so they take the new size.
    private void ClaimWorkArea(Rectangle bounds)
    {
        if (GetWorkArea(bounds) is not { } work || work == bounds)
            return;

        _savedWorkArea ??= work;

        if (!SetWorkArea(bounds))
            return;

        Log.Write($"Work area of the virtual display set to the whole display {bounds} (was {work}).");

        foreach (var window in WindowFinder.List())
        {
            if (Native.IsZoomed(window.Handle) && WindowFinder.IsOn(window.Handle, bounds))
            {
                Native.ShowWindow(window.Handle, Native.SW_RESTORE);
                Native.ShowWindow(window.Handle, Native.SW_MAXIMIZE);
            }
        }
    }

    private static Rectangle? GetWorkArea(Rectangle bounds)
    {
        var rect = new Native.RECT { Left = bounds.Left, Top = bounds.Top, Right = bounds.Right, Bottom = bounds.Bottom };
        var monitor = MonitorFromRect(ref rect, MONITOR_DEFAULTTONULL);
        var info = new MonitorInfo { Size = System.Runtime.InteropServices.Marshal.SizeOf<MonitorInfo>() };

        if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info))
            return null;

        var area = Rectangle.FromLTRB(info.Work.Left, info.Work.Top, info.Work.Right, info.Work.Bottom);
        var full = Rectangle.FromLTRB(info.Monitor.Left, info.Monitor.Top, info.Monitor.Right, info.Monitor.Bottom);
        return full == bounds ? area : null;
    }

    private static bool SetWorkArea(Rectangle area)
    {
        var rect = new Native.RECT { Left = area.Left, Top = area.Top, Right = area.Right, Bottom = area.Bottom };
        var ok = SystemParametersInfo(SPI_SETWORKAREA, 0, ref rect, 0);

        if (!ok)
            Log.Warning($"Setting the work area {area} failed (error {System.Runtime.InteropServices.Marshal.GetLastWin32Error()}).");

        return ok;
    }

    private void RefreshWindowsInArea(Rectangle bounds)
    {
        _windowsInArea.Clear();

        foreach (var window in WindowFinder.List())
        {
            if (Native.IsIconic(window.Handle) || !WindowFinder.IsOn(window.Handle, bounds))
                continue;

            _windowsInArea.Add(window.Handle);
            KeepMaximized(window.Handle, bounds);
            CoverTaskbarPlace(window.Handle, bounds);
        }
    }

    private void KeepMaximized(IntPtr window, Rectangle bounds)
    {
        if (WindowFinder.IsBorderless(window) || MouseRouter.IsMoving(window))
            return;

        // Maximized at the wrong place (e.g. below a taskbar that was there a moment ago): placed again, at most three
        // times per window so a window that insists on its place does not flicker.
        if (Native.IsZoomed(window))
        {
            if (WindowFinder.Fills(window, bounds) || _replaced.GetValueOrDefault(window) >= 3)
                return;

            _replaced[window] = _replaced.GetValueOrDefault(window) + 1;
            Log.Write($"Window 0x{window.ToInt64():X} in the movable window maximized at the wrong place ({DescribeWindow(window)}); placing it again.");
            WindowFinder.MoveTo(window, bounds);
            return;
        }

        Native.ShowWindow(window, Native.SW_MAXIMIZE);
        Log.Write($"Window 0x{window.ToInt64():X} in the movable window maximized again.");
    }

    private static void CoverTaskbarPlace(IntPtr window, Rectangle bounds)
    {
        if (!Native.IsZoomed(window) || !Native.GetWindowRect(window, out var rect))
            return;

        var border = Math.Max(0, bounds.Left - rect.Left);

        if (rect.Bottom >= bounds.Bottom + border)
            return;

        Native.SetWindowPos(window, IntPtr.Zero, rect.Left, rect.Top, rect.Right - rect.Left, bounds.Bottom + border - rect.Top,
            Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
    }

    private void OnMinimizeStart(IntPtr window, int objectId)
    {
        if (objectId != 0 || !_windowsInArea.Contains(window) || _layout is not { Floating: true })
            return;

        var foreground = Native.GetForegroundWindow();

        if (foreground != window)
        {
            _parked.Add(window);
            Log.Write($"Window 0x{window.ToInt64():X} on the virtual display minimized itself, \"{WindowFinder.GetTitle(foreground)}\" has the focus; it stays minimized until the next click into the movable window.");
            return;
        }

        Log.Write($"Window 0x{window.ToInt64():X} on the virtual display minimized; bringing it back (movable window).");
        _ = RestoreSoonAsync(window, 150);
    }

    private void BringBackParked()
    {
        if (_parked.Count == 0 || _layout is not { Floating: true })
            return;

        foreach (var window in _parked)
        {
            if (!Native.IsIconic(window))
                continue;

            Log.Write($"Click into the movable window: window 0x{window.ToInt64():X} comes back.");
            _ = RestoreSoonAsync(window, 0);
        }

        _parked.Clear();
    }

    private async Task RestoreSoonAsync(IntPtr window, int delay)
    {
        await Task.Delay(delay);

        // Its restored place onto the virtual display first, so Windows does not open it on the monitor it came from.
        if (_layout is { } layout)
        {
            var placement = new Native.WINDOWPLACEMENT { Length = System.Runtime.InteropServices.Marshal.SizeOf<Native.WINDOWPLACEMENT>() };

            var bounds = layout.VirtualBounds;

            if (Native.GetWindowPlacement(window, ref placement)
                && !bounds.Contains((placement.NormalPosition.Left + placement.NormalPosition.Right) / 2, (placement.NormalPosition.Top + placement.NormalPosition.Bottom) / 2))
            {
                placement.NormalPosition = new Native.RECT { Left = bounds.Left, Top = bounds.Top, Right = bounds.Right, Bottom = bounds.Bottom };
                placement.ShowCmd = Native.SW_SHOWMINIMIZED;
                Native.SetWindowPlacement(window, ref placement);
            }
        }

        Native.ShowWindow(window, Native.SW_RESTORE);
        Native.SetForegroundWindow(window);
    }
}
