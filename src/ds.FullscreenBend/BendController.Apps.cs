// Windows of the chosen app while the area runs: with "Automatisch verschieben" on, a window of the app that turns up
// outside (opened later, or the app chosen while running) is moved onto the virtual display within about a second.
// A window that was in the area once and was then dragged out by hand or taken out with "Herauslösen" is left alone; one
// that jumps out by itself (e.g. a game changing its resolution) is pulled back at once; after the third time within a
// minute it is left outside with a warning (a full-screen game puts itself back on its monitor every time).
// Before a window is moved in, its place (position, size, maximized) is remembered; "Herauslösen" puts it back there,
// or centred on the 4K monitor beside the area if it was never moved in by the program.
// Depends on: WindowFinder, DisplayLayout, Native, Texts (through Report).

namespace ds.FullscreenBend;

internal sealed partial class BendController
{
    private readonly Dictionary<IntPtr, Native.WINDOWPLACEMENT> _homes = [];
    private readonly HashSet<IntPtr> _handled = [];
    private readonly HashSet<IntPtr> _leftOut = [];
    private readonly Dictionary<IntPtr, List<DateTime>> _pulledBack = [];
    private System.Windows.Forms.Timer? _watchTimer;
    private bool _moving;
    private bool _checkingMove;
    private Size? _appSize;

    private void StartWatching()
    {
        if (_watchTimer != null)
            return;

        _watchTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _watchTimer.Tick += async (_, _) => await WatchAsync();
        _watchTimer.Start();
    }

    private void StopWatching()
    {
        _watchTimer?.Dispose();
        _watchTimer = null;
        LeaveWindowMode();
    }

    private void ForgetWindows()
    {
        _homes.Clear();
        _handled.Clear();
        _leftOut.Clear();
        _pulledBack.Clear();
    }

    private void OnWindowDraggedOut(IntPtr handle)
    {
        if (_leftOut.Add(handle))
            Log.Verbose($"Window 0x{handle.ToInt64():X} dragged out by hand; it is left outside.");
    }

    private static string DescribeWindow(IntPtr handle)
    {
        return Native.GetWindowRect(handle, out var rect)
            ? $"{{X={rect.Left},Y={rect.Top},Width={rect.Right - rect.Left},Height={rect.Bottom - rect.Top}}}{(Native.IsZoomed(handle) ? " maximized" : "")}"
            : "unknown";
    }

    // A window of the app that was in the area and is now outside without being dragged out or taken out jumped out by
    // itself; it is pulled back unless that happened too often in the last minute.
    private bool JumpedOut(WindowEntry window, DisplayLayout layout)
    {
        if (_leftOut.Contains(window.Handle) || WindowFinder.IsOn(window.Handle, layout.VirtualBounds))
            return false;

        var now = DateTime.UtcNow;

        if (!_pulledBack.TryGetValue(window.Handle, out var times))
            _pulledBack[window.Handle] = times = [];

        times.RemoveAll(time => now - time > TimeSpan.FromMinutes(1));

        if (times.Count >= 3)
        {
            _leftOut.Add(window.Handle);
            Log.Warning($"Window 0x{window.Handle.ToInt64():X} \"{window.Title}\" keeps leaving the virtual display (at {DescribeWindow(window.Handle)}); it is left outside.");
            Report("StatusWindowJumps", window.Title);
            return false;
        }

        times.Add(now);
        return true;
    }

    // "Auflösung folgt der Anwendung": a game switched the virtual display to another resolution; the movable window
    // takes that size (made smaller where it does not fit) without touching the display. The new size must be seen twice
    // in a row, since games switch back and forth while starting.
    private bool FollowApp(DisplayLayout layout)
    {
        if (!_config.FollowsApp || _moving || VirtualDisplay.GetBounds(layout.VirtualDeviceName) is not { } bounds
            || bounds.Size == layout.VirtualBounds.Size || bounds.Width < 320 || bounds.Height < 200)
        {
            _appSize = null;
            return false;
        }

        if (_appSize != bounds.Size)
        {
            _appSize = bounds.Size;
            return false;
        }

        _appSize = null;
        Log.Write($"The app switched the virtual display to {bounds.Width} × {bounds.Height} (was {layout.VirtualBounds.Width} × {layout.VirtualBounds.Height}); the movable window follows.");

        var config = _config.Clone();
        config.WindowWidth = bounds.Width;
        config.WindowHeight = bounds.Height;
        _config = config;

        var physical = layout.PhysicalBounds;
        StopWindows();
        ShowAreaWindows(config, physical, DisplayLayout.GetBand(physical), layout.VirtualDeviceName, bounds);
        StartWatching();
        return true;
    }

    private async Task WatchAsync()
    {
        if (IsRunning && _layout is { } current)
            DisplaySetup.KeepPrimary(current.VirtualDeviceName);

        DisplaySetup.KeepTaskbarHidden();

        if (IsRunning && _layout is { Floating: true } floating)
        {
            if (FollowApp(floating))
                return;

            KeepWindowMode(floating);
            UpdateFloatingCaption();
        }

        if (_moving || _checkingMove || !IsRunning || !_config.AutoMove || !_config.HasTarget || _layout is not { } layout)
            return;

        foreach (var window in WindowFinder.FindTargets(_config.Target, _config.TargetKind))
        {
            if (Native.IsIconic(window.Handle))
                continue;

            if (WindowFinder.IsOn(window.Handle, layout.VirtualBounds))
            {
                _handled.Add(window.Handle);
                _leftOut.Remove(window.Handle);
                continue;
            }

            var back = _handled.Contains(window.Handle);

            if (back && !JumpedOut(window, layout))
                continue;

            Log.Write(back
                ? $"Window of the app \"{window.Title}\" left the virtual display by itself (now at {DescribeWindow(window.Handle)}); pulling it back."
                : $"New window of the app \"{window.Title}\" found; moving it to the virtual display.");

            try
            {
                await PlaceWindowAsync(window.Handle, layout, back);
            }
            catch (Exception ex)
            {
                Log.Error($"Moving the new window failed: {ex}");
            }

            // A window that puts itself back at once (a full-screen game) is not reported as moved.
            _checkingMove = true;

            try
            {
                await Task.Delay(800);
            }
            finally
            {
                _checkingMove = false;
            }

            if (!WindowFinder.IsOn(window.Handle, layout.VirtualBounds))
            {
                Log.Warning($"Window \"{window.Title}\" did not stay on the virtual display (now at {DescribeWindow(window.Handle)}).");
                return;
            }

            Report("StatusWindowMoved", window.Title);
            AppMoved?.Invoke(window.Handle);
            return;
        }
    }

    private void RememberHome(IntPtr handle, DisplayLayout layout, bool keepHome)
    {
        _handled.Add(handle);

        if (WindowFinder.IsOn(handle, layout.VirtualBounds) && !Native.IsIconic(handle) || keepHome && _homes.ContainsKey(handle))
            return;

        var placement = new Native.WINDOWPLACEMENT { Length = System.Runtime.InteropServices.Marshal.SizeOf<Native.WINDOWPLACEMENT>() };

        if (Native.GetWindowPlacement(handle, ref placement))
            _homes[handle] = placement;
    }

    public WindowEntry? WindowInArea(BendConfig target)
    {
        return _layout is { } layout && FindInArea(target, layout) is { Count: > 0 } windows ? windows[0] : null;
    }

    // Windows of the target in the area; if there are none, any other window running there counts as the target.
    private List<WindowEntry> FindInArea(BendConfig target, DisplayLayout layout)
    {
        bool InArea(WindowEntry window) => Native.IsIconic(window.Handle) ? _homes.ContainsKey(window.Handle) : WindowFinder.IsOn(window.Handle, layout.VirtualBounds);

        var targets = target.HasTarget ? WindowFinder.FindTargets(target.Target, target.TargetKind).Where(InArea).ToList() : [];

        return targets.Count > 0 ? targets : WindowFinder.List().Where(InArea).ToList();
    }

    public void DetachWindows(BendConfig target)
    {
        if (_layout is not { } layout)
            return;

        var windows = FindInArea(target, layout);

        if (windows.Count == 0)
            Log.Warning("Detach: no window of the app found in the area.");

        foreach (var window in windows)
        {
            _handled.Add(window.Handle);
            _leftOut.Add(window.Handle);
            PutBack(window.Handle);
            Report("StatusWindowDetached", window.Title);
        }
    }

    private void PutBack(IntPtr handle)
    {
        // A maximized window stays maximized on its display when only its placement is set: restore it first.
        Native.ShowWindow(handle, Native.SW_RESTORE);

        if (_homes.Remove(handle, out var home))
        {
            var maximized = home.ShowCmd == Native.SW_MAXIMIZE;
            home.ShowCmd = Native.SW_SHOWNORMAL;

            var placed = Native.SetWindowPlacement(handle, ref home);

            if (maximized)
                Native.ShowWindow(handle, Native.SW_MAXIMIZE);

            Log.Write($"Window 0x{handle.ToInt64():X} put back to its place before it was moved in{(maximized ? " (maximized)" : "")}{(placed ? "" : " – placement refused")}.");
            return;
        }

        var work = Screen.FromRectangle(DisplayLayout.GetPhysicalBounds()).WorkingArea;

        if (!Native.GetWindowRect(handle, out var rect))
            return;

        var width = Math.Min(rect.Right - rect.Left, work.Width);
        var height = Math.Min(rect.Bottom - rect.Top, work.Height);
        var left = work.Left + (work.Width - width) / 2;
        var top = work.Top + (work.Height - height) / 2;

        Native.SetWindowPos(handle, IntPtr.Zero, left, top, width, height, Native.SWP_NOZORDER);
        Log.Write($"Window 0x{handle.ToInt64():X} had no remembered place; centred on the monitor.");
    }
}
