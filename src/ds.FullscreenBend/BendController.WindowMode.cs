// Extras of the movable window: the taskbar of the virtual display is hidden and its work area set to the whole display,
// every window there is kept maximized (over the taskbar's place) so the app fills the whole display, and a window that gets minimized comes back at
// once. Checked again every second (Windows may show the taskbar again, e.g. after an Explorer restart); everything is
// given back when the area stops, switches to the strip or the program ends.
// Depends on: Native, WindowFinder, DisplayLayout, Log.

namespace ds.FullscreenBend;

internal sealed partial class BendController
{
    private const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
    private const int SW_HIDE = 0;
    private const int SW_SHOWNA = 8;
    private const uint SPI_SETWORKAREA = 0x002F;
    private const uint SPIF_SENDCHANGE = 0x0002;

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(uint action, uint param, ref Native.RECT rect, uint winIni);

    private Rectangle? _savedWorkArea;

    private readonly HashSet<IntPtr> _hiddenTaskbars = [];
    private readonly HashSet<IntPtr> _windowsInArea = [];
    private IntPtr _minimizeHook;
    private Native.WinEventProc? _minimizeProc;

    private void KeepWindowMode(DisplayLayout layout)
    {
        HideTaskbars(layout.VirtualBounds);
        ClaimWorkArea(layout.VirtualBounds);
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
    // display is set to the whole display instead, so Windows maximizes over the taskbar's place.
    private void ClaimWorkArea(Rectangle bounds)
    {
        var screen = Screen.AllScreens.FirstOrDefault(screen => screen.Bounds == bounds);

        if (screen == null || screen.WorkingArea == bounds)
            return;

        _savedWorkArea ??= screen.WorkingArea;

        if (SetWorkArea(bounds))
            Log.Write($"Work area of the virtual display set to the whole display {bounds} (was {screen.WorkingArea}).");
    }

    private static bool SetWorkArea(Rectangle area)
    {
        var rect = new Native.RECT { Left = area.Left, Top = area.Top, Right = area.Right, Bottom = area.Bottom };
        var ok = SystemParametersInfo(SPI_SETWORKAREA, 0, ref rect, SPIF_SENDCHANGE);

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
            KeepMaximized(window.Handle);
            CoverTaskbarPlace(window.Handle, bounds);
        }
    }

    private static void KeepMaximized(IntPtr window)
    {
        if (Native.IsZoomed(window) || WindowFinder.IsBorderless(window) || MouseRouter.IsMoving(window))
            return;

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

        Log.Write($"Window 0x{window.ToInt64():X} on the virtual display minimized; bringing it back (movable window).");
        _ = RestoreSoonAsync(window);
    }

    private static async Task RestoreSoonAsync(IntPtr window)
    {
        await Task.Delay(150);
        Native.ShowWindow(window, Native.SW_RESTORE);
    }
}
