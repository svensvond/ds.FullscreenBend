// Runs the bend: prepares the driver (settings file + reload via control pipe; elevated only for install or a crashed
// driver), connects and sizes the virtual display outside all real displays on the chosen side (top-aligned), shows mirror, frame and splitter windows, moves the
// configured window onto the virtual display afterwards in the background; reapplies on changes (queued while busy);
// covers the virtual display with a dark backdrop window; disconnects on exit (an old dark wallpaper of 0.3.9.12 is restored first). Stop abandons a running setup at once (it ends at its next step).
// As a movable window the area gets a frame with title bar (FloatingFrameWindow) instead of splitter and frame; moving it
// moves the area at once, a new size is applied like a new share; "always on top" applies at once.
// While applying, the running windows stay (mouse switching suspended, splitter locked and hidden) under a greyed busy overlay of the
// new area; they are replaced only when the new size is ready. A smaller area hides the old windows at once (their
// picture would stay beside the new area). If a new size fails, the previous one is applied again.
// Depends on: BendConfig, DisplayLayout, VirtualDisplay, DriverConfig, DriverSetup, MirrorWindow, SplitterWindow,
// FrameWindow, FloatingFrameWindow, BackdropWindow, BusyOverlay, WindowFinder, VirtualWallpaper, Texts. Runs on the UI thread.
// Windows of the chosen app (automatic moving, "Herauslösen"): BendController.Apps.cs; taskbar and minimizing in the
// movable window: BendController.WindowMode.cs.

using System.Drawing;

namespace ds.FullscreenBend;

internal enum DriverState
{
    Installed,
    Missing,
    Error
}

internal sealed partial class BendController : IDisposable
{
    private MirrorWindow? _mirrorWindow;
    private BackdropWindow? _backdropWindow;
    private SplitterWindow? _splitterWindow;
    private FrameWindow? _frameWindow;
    private FloatingFrameWindow? _floatingFrame;
    private FrameStyle _frameStyle = FrameStyle.Line;
    private DisplayLayout? _layout;
    private BendConfig _config = new();
    private BendConfig? _pending;
    private bool _pendingMove;
    private Rectangle? _restoreArea;
    private Rectangle _maximizedArea;
    private bool _busy;
    private bool _abandoned;
    private int _generation;
    private Size _lastSize;
    private int _refreshRate;
    private BusyOverlay? _busyOverlay;
    private FloatingFrameWindow? _setupFrame;

    public event Action<string, ToastKind>? StatusChanged;

    public event Action? ActiveChanged;

    public bool IsActive => _mirrorWindow != null || (_busy && !_abandoned);

    public bool IsRunning => _mirrorWindow != null && !_busy;


    public bool RestartExplorer { get; set; } = true;

    public bool TurnMonitorOff { get; set; }

    private Task _deviceSwitch = Task.CompletedTask;

    public bool IsBusy => _busy;

    public FrameStyle Frame
    {
        get => _frameStyle;
        set
        {
            _frameStyle = value;

            if (_splitterWindow != null)
                _splitterWindow.Style = value;

            if (_frameWindow != null)
            {
                _frameWindow.Style = value;

                if (value == FrameStyle.Off)
                    _frameWindow.Hide();
                else if (!_frameWindow.Visible)
                    _frameWindow.Show(_mirrorWindow);
            }
        }
    }

    public event Action<int>? PercentChanged;

    public event Action<BendConfig>? WindowChanged;

    public event Action<IntPtr>? AppMoved;

    public event Action? DriverStateChanged;

    public BendConfig Config => _config.Clone();

    public void SetTarget(BendConfig config)
    {
        if (!_config.SameTarget(config))
            _handled.Clear();

        _config.Target = config.Target;
        _config.TargetKind = config.TargetKind;
        _config.TargetName = config.TargetName;
        _config.AutoMove = config.AutoMove;
    }

    public Size GetVirtualSize(BendConfig config)
    {
        var physical = DisplayLayout.GetPhysicalBounds(config);
        return DisplayLayout.GetVirtualSize(physical, DisplayLayout.GetBand(physical), config);
    }

    public Rectangle? CurrentArea => _layout?.MirrorArea;

    public void MoveFloatingTo(Rectangle area)
    {
        if (_layout is not { Floating: true } || _floatingFrame == null || _mirrorWindow == null)
            return;

        _floatingFrame.Bounds = FloatingFrameWindow.FromArea(area);
        OnFloatingSizing(area);
        DisplayLayout.SetWindowPlace(_config, area.Location);
        WindowChanged?.Invoke(_config.Clone());
    }

    // While the window is dragged in the monitor picture: only the frame and the mirror follow; the place is reported once
    // at the end (MoveFloatingTo).
    public void MoveFloatingLive(Rectangle area)
    {
        if (_layout is not { Floating: true } || _floatingFrame == null || _mirrorWindow == null)
            return;

        _floatingFrame.Bounds = FloatingFrameWindow.FromArea(area);
        OnFloatingSizing(area);
    }

    public DriverState GetDriverState()
    {
        if (VirtualDisplay.FindDeviceName() != null)
            return DriverState.Installed;

        if (!DriverSetup.IsInstalled())
            return DriverState.Missing;

        return TurnMonitorOff && DriverSetup.IsDisabled() ? DriverState.Installed : DriverState.Error;
    }


    // --- Monitor completely off (option): device switched off after Stop, on before the next Start

    private async Task SwitchMonitorOnAsync()
    {
        await _deviceSwitch;

        if (!DriverSetup.IsDisabled())
            return;

        if (!DeviceSwitch.TasksExist())
        {
            Log.Warning("Virtual display device is switched off in Windows and the tasks to switch it on are missing.");
            return;
        }

        Report("StatusMonitorOn");
        await DeviceSwitch.SwitchAsync(true);
    }

    private void SwitchMonitorOff()
    {
        if (!TurnMonitorOff)
            return;

        var previous = _deviceSwitch;
        _deviceSwitch = Task.Run(async () =>
        {
            await previous;
            await DeviceSwitch.SwitchAsync(false);
            DriverStateChanged?.Invoke();
        });
    }

    public void SwitchMonitorOffWhileStopped()
    {
        if (!IsActive)
            SwitchMonitorOff();
    }

    public async Task SwitchMonitorOnNowAsync()
    {
        await SwitchMonitorOnAsync();
        DriverStateChanged?.Invoke();
    }


    // --- Apply

    public async Task ApplyAsync(BendConfig config, bool moveWindow)
    {
        if (!_busy && GetDriverState() == DriverState.Missing)
        {
            Report("StatusDriverMissing");
            return;
        }

        _abandoned = false;

        // Another size from outside (main window, .fb file): the window is no longer maximized.
        if (_restoreArea != null && (!config.Floating || config.WindowWidth != _maximizedArea.Width || config.WindowHeight != _maximizedArea.Height))
            _restoreArea = null;

        if (_busy)
        {
            _pending = config.Clone();
            _pendingMove |= moveWindow;
            ActiveChanged?.Invoke();
            return;
        }

        _busy = true;
        ActiveChanged?.Invoke();

        try
        {
            await ApplyCoreAsync(config.Clone().Normalize(), moveWindow);

            while (_pending != null)
            {
                var next = _pending;
                var nextMove = _pendingMove;
                _pending = null;
                _pendingMove = false;

                await ApplyCoreAsync(next.Normalize(), nextMove);
            }
        }
        finally
        {
            _busy = false;
            DriverStateChanged?.Invoke();
            ActiveChanged?.Invoke();
        }
    }

    public bool DriverStuck { get; private set; }

    public async Task RestartDriverAsync()
    {
        var size = GetVirtualSize(_config);
        Report("StatusRestart");

        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height, _refreshRate));

        if (!ok)
        {
            Report("StatusSetupFailed");
            return;
        }

        SetDriverStuck(false);
        await ApplyAsync(_config, true);
    }

    private void SetDriverStuck(bool stuck)
    {
        DriverStuck = stuck;
        DriverStateChanged?.Invoke();
    }

    public void Stop()
    {
        _generation++;
        _pending = null;
        _pendingMove = false;
        _abandoned = _busy;
        _restoreArea = null;

        HideBusy();
        StopWindows();
        DisconnectVirtual();
        ForgetWindows();
        SwitchMonitorOff();

        Report("StatusStopped");
        ActiveChanged?.Invoke();
    }

    private async Task ApplyCoreAsync(BendConfig config, bool moveWindow)
    {
        var previous = _mirrorWindow != null ? _config : null;
        var generation = _generation;
        List<IntPtr> carried = [];

        // A change while the area runs does exactly what Stop and a fresh Start do: everything is put back, then set up
        // and the app caught like at the first Start (the separate re-apply path broke apps too often).
        if (previous != null && _layout is { } running)
        {
            Log.Write("Settings changed while running: stopping and starting again.");
            carried = FindInArea(previous, running).Select(window => window.Handle).ToList();
            HoldWindows();
            StopWindows();
            DisconnectVirtual();
            ForgetWindows();
            moveWindow = true;
        }

        if (await TryApplyAsync(config, moveWindow) || generation != _generation)
        {
            if (generation == _generation && !(config.HasTarget && config.AutoMove))
                CarryBack(carried);

            return;
        }

        if (previous != null && !DriverStuck && !previous.SameGeometry(config))
        {
            Log.Warning(previous.Floating ? $"Falling back to {previous.WindowWidth} × {previous.WindowHeight}." : $"Falling back to {previous.Percent} %.");

            if (previous.Floating)
                Report("StatusFallbackWindow", previous.WindowWidth, previous.WindowHeight);
            else
                Report("StatusFallback", previous.Percent);

            if (await TryApplyAsync(previous, false))
            {
                if (previous.Floating)
                    WindowChanged?.Invoke(previous.Clone());
                else
                    PercentChanged?.Invoke(previous.Percent);

                return;
            }
        }

        if (generation == _generation)
            StopWindows();
    }

    private async Task<bool> TryApplyAsync(BendConfig config, bool moveWindow)
    {
        var generation = _generation;

        try
        {
            _config = config;
            var wasRunning = _mirrorWindow != null;

            HoldWindows();

            // All sizes are worked out with the real primary monitor; the virtual display becomes primary again below.
            DisplaySetup.Remember();


            var physical = DisplayLayout.GetPhysicalBounds(config);
            var band = DisplayLayout.GetBand(physical);
            var size = DisplayLayout.GetVirtualSize(physical, band, config);
            Log.Verbose(config.Floating ? $"Apply: window {size.Width} × {size.Height}, band {band}." : $"Apply: {config.Percent} % {config.Side}, band {band}.");

            var area = config.Floating ? DisplayLayout.GetWindowArea(config) : DisplayLayout.GetMirrorArea(physical, band, size.Width, config.MirrorOnLeft);

            if (_layout != null && (config.Floating || _layout.Floating || area.Width < _layout.MirrorArea.Width))
                HideWindows();

            ShowBusy(area, config.Floating ? $"{size.Width} × {size.Height}" : $"{config.Percent} %  ·  {size.Width} × {size.Height}");

            if (config.Floating)
                ShowSetupFrame(area, config, size);

            // The virtual display runs with the refresh rate of the real monitor the area lies on: a new picture as often as
            // that monitor can show one, and games are not held to 60 frames.
            _refreshRate = DisplayLayout.GetRefreshRate(area);
            await SwitchMonitorOnAsync();
            var deviceName = await EnsureDriverAsync(size);

            if (deviceName == null || generation != _generation)
                return false;

            if (DriverStuck)
                SetDriverStuck(false);

            var target = DisplayLayout.GetVirtualTarget(physical, size, deviceName, config.MirrorOnLeft);

            // With "Hauptmonitor" connecting and the main monitor switch are one change (one flicker); the place of the
            // movable window is taken before, since the switch moves all monitors.
            if (config.MainMonitor && !DisplaySetup.IsSwitched)
                TakeSetupPlace(config);

            if (config.MainMonitor && !DisplaySetup.IsSwitched && DisplaySetup.ConnectAsPrimary(deviceName, target, _refreshRate))
                MoveSetupWindows(new Size(-target.X, -target.Y));
            else
                VirtualDisplay.Connect(deviceName, target, _refreshRate);

            var bounds = await WaitForBoundsAsync(deviceName, size);

            if (generation != _generation)
            {
                DisconnectVirtual();
                return false;
            }

            if (RestartExplorer && (!wasRunning || size != _lastSize))
            {
                Report("StatusExplorer");
                await ExplorerRestart.RestartAsync();

                if (generation != _generation)
                {
                    DisconnectVirtual();
                    return false;
                }
            }

            _lastSize = size;

            // The place of the movable window is taken before the main monitor switch moves all monitors.
            TakeSetupPlace(config);

            // Connecting may have switched on a monitor that was off; with "Hauptmonitor" the virtual display becomes primary.
            DisplaySetup.Arrange(deviceName, config.MainMonitor);
            physical = DisplayLayout.GetPhysicalBounds(config);
            band = DisplayLayout.GetBand(physical);
            bounds = VirtualDisplay.GetBounds(deviceName) ?? bounds;

            StopWindows();
            ShowAreaWindows(config, physical, band, deviceName, bounds);

            HideBusy();
            StartWatching();

            if (config.HasTarget && config.AutoMove)
                _ = FetchWindowAsync(config, moveWindow ? 60 : 3);
            else
                ReportActive();

            return true;
        }
        catch (Exception ex)
        {
            Log.Error($"Apply failed: {ex}");
            Report("StatusError", ex.Message);
            return false;
        }
        finally
        {
            HideBusy();
        }
    }

    // "Maus freigeben": the mouse leaves the area onto the real monitor just beside it, also while a game holds it (the
    // game loses the focus to the desktop and its cursor clip is lifted).
    public void ReleaseMouse()
    {
        if (_layout is not { } layout)
        {
            Log.Verbose("Release mouse: the area does not run.");
            return;
        }

        var area = layout.MirrorArea;
        var middle = area.Top + area.Height / 2;
        var screens = DisplayLayout.GetHostScreens().Select(screen => screen.Bounds).ToList();
        var candidates = new[]
        {
            new Point(area.Right + 40, middle),
            new Point(area.Left - 40, middle),
            new Point(area.Left + area.Width / 2, area.Bottom + 40),
            new Point(area.Left + area.Width / 2, area.Top - 40)
        };
        var place = candidates.Cast<Point?>().FirstOrDefault(point => screens.Any(bounds => bounds.Contains(point!.Value)))
            ?? (screens.Count > 0 ? new Point(screens[0].Left + 40, screens[0].Top + 40) : new Point(area.Right + 40, middle));

        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = true;

        var shell = Native.GetShellWindow();

        if (shell != IntPtr.Zero)
            Native.SetForegroundWindow(shell);

        Native.ClipCursor(IntPtr.Zero);
        Native.SetCursorPos(place.X, place.Y);

        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = false;

        Log.Write($"Release mouse: cursor put at {place.X},{place.Y} beside the area {area}.");
    }

    // Windows that ran in the area before the new size are placed on the new virtual display.
    private bool CarryBack(List<IntPtr> handles)
    {
        if (_layout is not { } layout || handles.Count == 0)
            return false;

        var any = false;

        foreach (var handle in handles)
        {
            if (!Native.IsWindow(handle))
            {
                Log.Warning($"Window 0x{handle.ToInt64():X} from the area is gone after the new size (app closed or crashed).");
                continue;
            }

            Log.Write($"Bringing window 0x{handle.ToInt64():X} back onto the new virtual display (now at {DescribeWindow(handle)}, "
                + $"visible {Native.IsWindowVisible(handle)}, minimized {Native.IsIconic(handle)}).");
            _ = PlaceWindowAsync(handle, layout, true);
            any = true;
        }

        if (any)
            ReportActive();

        return any;
    }

    // The windows of a running area: dark surface on the virtual display, mirror, frame or splitter.
    private void ShowAreaWindows(BendConfig config, Rectangle physical, Rectangle band, string deviceName, Rectangle bounds)
    {
        _layout = DisplayLayout.Create(physical, band, deviceName, bounds, config);

        _backdropWindow = new BackdropWindow(bounds);
        _backdropWindow.Show();

        _mirrorWindow = new MirrorWindow(_layout);
        _mirrorWindow.WindowDraggedOut += OnWindowDraggedOut;
        _mirrorWindow.AreaClicked += BringBackParked;
        _mirrorWindow.Show();

        if (config.Floating)
            ShowFloatingFrame(config);
        else
        {
            _frameWindow = new FrameWindow(_layout.MirrorArea, _frameStyle);

            if (_frameStyle != FrameStyle.Off)
                _frameWindow.Show(_mirrorWindow);

            _splitterWindow = new SplitterWindow(_layout, _frameStyle);
            _splitterWindow.DragStarted += OnSplitterDragStarted;
            _splitterWindow.DragCompleted += OnSplitterDragCompleted;
            _splitterWindow.Show(_mirrorWindow);
        }
    }

    private void HoldWindows()
    {
        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = true;

        if (_splitterWindow != null)
        {
            _splitterWindow.Locked = true;
            _splitterWindow.Hide();
        }

        if (_floatingFrame != null)
            _floatingFrame.Locked = true;
    }

    private void HideWindows()
    {
        _floatingFrame?.Hide();
        _splitterWindow?.Hide();
        _frameWindow?.Hide();
        _mirrorWindow?.Hide();
    }

    private void ShowBusy(Rectangle area, string label)
    {
        _busyOverlay ??= new BusyOverlay();
        _busyOverlay.ShowArea(area, label, Texts.Get("StatusApplying"));
    }

    // The movable window gets its frame already while it is set up and can be moved then; the place where it is let go
    // is kept.
    private void ShowSetupFrame(Rectangle area, BendConfig config, Size size)
    {
        _setupFrame?.Close();
        _setupFrame = new FloatingFrameWindow(area, true, true) { Caption = $"FullscreenBend: {size.Width} × {size.Height}" };
        _setupFrame.Moving += moved => _busyOverlay?.ShowArea(moved, $"{size.Width} × {size.Height}", Texts.Get("StatusApplying"));
        _setupFrame.Moved += moved =>
        {
            DisplayLayout.SetWindowPlace(config, moved.Location);
            WindowChanged?.Invoke(config.Clone());
        };
        _setupFrame.TopmostChanged += topmost => config.Topmost = topmost;
        _setupFrame.CloseRequested += () => _setupFrame?.BeginInvoke(Stop);
        _setupFrame.Show();
    }

    // After the main monitor switch in one step Windows leaves windows at their coordinates, which now lie on the
    // virtual display; the frame and the busy display are moved along with the monitors.
    private void MoveSetupWindows(Size offset)
    {
        if (_setupFrame != null)
            _setupFrame.Location += offset;

        if (_busyOverlay != null)
            _busyOverlay.Location += offset;

        Log.Verbose($"Setup frame and busy display moved by {offset.Width},{offset.Height} with the monitors.");
    }

    private void TakeSetupPlace(BendConfig config)
    {
        if (_setupFrame == null || _setupFrame.Locked)
            return;

        _setupFrame.Locked = true;
        DisplayLayout.SetWindowPlace(config, _setupFrame.Area.Location);
    }

    private void HideBusy()
    {
        if (_setupFrame != null)
        {
            _setupFrame.Close();
            _setupFrame.Dispose();
            _setupFrame = null;
        }

        if (_busyOverlay == null)
            return;

        _busyOverlay.Close();
        _busyOverlay.Dispose();
        _busyOverlay = null;
    }

    public async Task MoveWindowAsync(BendConfig target, int waitSeconds)
    {
        var layout = _layout;
        var pattern = target.TargetKind == TargetKind.App && target.TargetName.Length > 0 ? target.TargetName : target.Target;

        if (layout == null || !target.HasTarget)
            return;

        var deadline = DateTime.UtcNow.AddSeconds(waitSeconds);
        var reportedWait = false;

        while (true)
        {
            if (_layout != layout)
                return;

            var window = WindowFinder.FindTarget(target.Target, target.TargetKind);

            if (window is { } found)
            {
                await PlaceWindowAsync(found.Handle, layout);
                Report("StatusWindowMoved", found.Title);
                AppMoved?.Invoke(found.Handle);
                return;
            }

            if (DateTime.UtcNow >= deadline)
            {
                Report("StatusWindowMissing", pattern);
                return;
            }

            if (!reportedWait)
            {
                Report("StatusWindowWait", pattern);
                reportedWait = true;
            }

            await Task.Delay(500);
        }
    }


    private async Task FetchWindowAsync(BendConfig target, int waitSeconds)
    {
        try
        {
            await MoveWindowAsync(target, waitSeconds);
        }
        catch (Exception ex)
        {
            Log.Error($"Fetching the window failed: {ex}");
            Report("StatusError", ex.Message);
        }
    }

    private async Task PlaceWindowAsync(IntPtr handle, DisplayLayout layout, bool keepHome = false)
    {
        Log.Verbose($"Placing window 0x{handle.ToInt64():X} at {DescribeWindow(handle)} on the virtual display {layout.VirtualBounds}.");
        RememberHome(handle, layout, keepHome);
        _leftOut.Remove(handle);
        WindowFinder.MoveTo(handle, layout.VirtualBounds);
        _moving = true;

        try
        {
            for (var check = 0; check < 3; check++)
            {
                await Task.Delay(1500);

                if (_layout != layout || WindowFinder.Fills(handle, layout.VirtualBounds))
                {
                    Log.Verbose($"Window 0x{handle.ToInt64():X} now at {DescribeWindow(handle)}.");
                    return;
                }

                Log.Warning($"Window does not fill the virtual display yet (at {DescribeWindow(handle)}); placing it again.");
                WindowFinder.MoveTo(handle, layout.VirtualBounds);
            }

            Log.Verbose($"Window 0x{handle.ToInt64():X} finally at {DescribeWindow(handle)}.");
        }
        finally
        {
            _moving = false;
        }
    }


    // --- Driver install / uninstall

    public async Task InstallDriverAsync()
    {
        var wasActive = IsActive;
        var size = GetVirtualSize(_config);
        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height, _refreshRate));

        Report(ok ? "StatusInstalled" : "StatusSetupFailed");
        DriverStateChanged?.Invoke();

        if (ok && wasActive)
            await ApplyAsync(_config, false);
    }

    public async Task UninstallDriverAsync()
    {
        _generation++;
        StopWindows();
        DisconnectVirtual();
        ActiveChanged?.Invoke();

        var ok = await Task.Run(DriverSetup.RunUninstallElevated);
        Report(ok ? "StatusUninstalled" : "StatusUninstallFailed");
        DriverStateChanged?.Invoke();
    }

    public void Dispose()
    {
        HideBusy();
        StopWindows();
        DisconnectVirtual();

        // The task only has to be started; Windows switches the device off after the program has ended.
        SwitchMonitorOff();
        _deviceSwitch.Wait(3000);
    }


    // --- Steps

    private async Task<string?> EnsureDriverAsync(Size size)
    {
        var deviceName = VirtualDisplay.FindDeviceName();

        // Only the area's size may be offered, so a game in exclusive full screen cannot switch to another one.
        if (deviceName != null && VirtualDisplay.HasMode(deviceName, size.Width, size.Height, _refreshRate) && DriverFits(deviceName, size))
            return deviceName;

        if (deviceName != null && TryWriteConfig(size))
        {
            for (var attempt = 1; attempt <= 2; attempt++)
            {
                if (!DriverConfig.TryReload())
                    break;

                Report("StatusReload", size.Width, size.Height);
                // The reload is done when the display offers only the new size (before that the old display is still
                // there and goes away, possibly under another name).
                var reloaded = await WaitForModeAsync(size, true) ?? await WaitForModeAsync(size);

                if (reloaded != null)
                {
                    if (!_config.FollowsApp && VirtualDisplay.OtherModes(reloaded, size.Width, size.Height, _refreshRate) is { Count: > 0 } others)
                        Log.Warning($"Driver still offers other modes besides {size.Width}x{size.Height}: {string.Join(", ", others)}.");

                    return reloaded;
                }

                Log.Warning($"Driver did not offer {size.Width}x{size.Height} at {_refreshRate} Hz after reload {attempt}: {DriverSetup.DescribeDevice()}.");
            }

            // The size without the refresh rate is better than no area at all.
            if (VirtualDisplay.FindDeviceName() is { } fallback && VirtualDisplay.HasMode(fallback, size.Width, size.Height))
            {
                Log.Warning($"Driver offers {size.Width}x{size.Height} but not {_refreshRate} Hz; using its own refresh rate.");
                _refreshRate = 0;
                return fallback;
            }

            SetDriverStuck(true);
            Report("StatusDriverStuck");
            return null;
        }

        if (DriverSetup.IsInstalled())
        {
            Log.Error($"Virtual display not available: {DriverSetup.DescribeDevice()}.");
            SetDriverStuck(true);
            Report("StatusDriverStuck");
            return null;
        }

        Report("StatusInstall");

        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height, _refreshRate));

        if (!ok)
        {
            Report("StatusSetupFailed");
            return null;
        }

        deviceName = await WaitForModeAsync(size);

        if (deviceName == null)
            Report("StatusNoMode", size.Width, size.Height);

        return deviceName;
    }

    private bool TryWriteConfig(Size size)
    {
        try
        {
            DriverConfig.Write(size.Width, size.Height, _refreshRate, !_config.FollowsApp, Path.Combine(AppContext.BaseDirectory, "driver", "vdd_settings.xml"));
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Log.Warning($"Driver settings not writable without admin: {ex.Message}");
            return false;
        }
    }

    private async Task<string?> WaitForModeAsync(Size size, bool onlySize = false)
    {
        for (var attempt = 0; attempt < (onlySize ? 20 : 30); attempt++)
        {
            await Task.Delay(500);

            var deviceName = VirtualDisplay.FindDeviceName();

            if (deviceName != null && VirtualDisplay.HasMode(deviceName, size.Width, size.Height, _refreshRate)
                && (!onlySize || DriverFits(deviceName, size)))
                return deviceName;
        }

        return null;
    }

    // Fixed resolution: the display offers only the area's size; following the app: other sizes too.
    private bool DriverFits(string deviceName, Size size)
    {
        var others = VirtualDisplay.OtherModes(deviceName, size.Width, size.Height, _refreshRate);
        return _config.FollowsApp ? others.Any(mode => !mode.Contains(" Hz")) : others.Count == 0;
    }

    private static async Task<Rectangle> WaitForBoundsAsync(string deviceName, Size size)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var bounds = VirtualDisplay.GetBounds(deviceName);

            if (bounds is { } b && b.Size == size)
                return b;

            await Task.Delay(250);
        }

        throw new InvalidOperationException("The virtual display did not report the requested size.");
    }


    private void ReportActive()
    {
        if (_layout == null)
            return;

        if (_layout.Floating)
            Report("StatusActiveWindow", _layout.VirtualBounds.Width, _layout.VirtualBounds.Height);
        else
            Report("StatusActive", _config.Percent, new TextKey(_config.MirrorOnLeft ? "Left" : "Right"), _layout.VirtualBounds.Width, _layout.VirtualBounds.Height);
    }


    // --- Movable window

    private void ShowFloatingFrame(BendConfig config)
    {
        _mirrorWindow!.TopMost = config.Topmost;

        _floatingFrame = new FloatingFrameWindow(_layout!.MirrorArea, config.IsFixedSize, config.Topmost);
        _floatingFrame.Caption = FloatingCaption(config);
        _floatingFrame.DragStarted += () => SetFrameDragging(true);
        _floatingFrame.DragEnded += () => SetFrameDragging(false);
        _floatingFrame.Moving += OnFloatingMoving;
        _floatingFrame.Moved += OnFloatingMovedByHand;
        _floatingFrame.Sizing += OnFloatingSizing;
        _floatingFrame.Resized += OnFloatingResizedByHand;
        _floatingFrame.MaximizeRequested += ToggleMaximize;
        _floatingFrame.Maximized = _restoreArea != null;
        _floatingFrame.TopmostChanged += SetTopmost;
        _floatingFrame.MinimizeRequested += () => _mirrorWindow!.WindowState = FormWindowState.Minimized;
        _floatingFrame.CloseRequested += () => _floatingFrame?.BeginInvoke(Stop);
        _mirrorWindow!.Text = _floatingFrame.Caption;
        _floatingFrame.Show(_mirrorWindow);
    }

    // "FullscreenBend: 1920 × 1080 (Notepad++) · 144 Hz · 8 ms" – in brackets the app whose window really runs on the
    // virtual display, then its refresh rate and the picture delay (last measured value while nothing changes).
    private string FloatingCaption(BendConfig config)
    {
        if (_layout is not { } layout)
            return "FullscreenBend";

        var caption = $"FullscreenBend: {layout.VirtualBounds.Width} × {layout.VirtualBounds.Height}";

        if (FindInArea(config, layout) is { Count: > 0 } windows)
        {
            var (name, _) = WindowFinder.DescribeProgram(windows[0].Handle);
            var app = name.Length > 0 ? name : windows[0].Process;

            if (app.Length > 0)
                caption += $" ({app})";
        }

        if (VirtualDisplay.GetRefreshRate(layout.VirtualDeviceName) is > 0 and var rate)
            caption += $"  ·  {rate} Hz";

        return caption;
    }

    private void UpdateFloatingCaption()
    {
        if (_floatingFrame == null || _mirrorWindow == null)
            return;

        var caption = FloatingCaption(_config);

        if (caption == _floatingFrame.Caption)
            return;

        _floatingFrame.Caption = caption;
        _mirrorWindow.Text = caption;
    }

    private void OnFloatingMoving(Rectangle area)
    {
        if (_layout == null || _mirrorWindow == null)
            return;

        _layout.MirrorArea = area;
        Native.SetWindowPos(_mirrorWindow.Handle, IntPtr.Zero, area.X, area.Y, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
    }

    private void OnFloatingSizing(Rectangle area)
    {
        if (_layout == null || _mirrorWindow == null)
            return;

        _layout.MirrorArea = area;
        Native.SetWindowPos(_mirrorWindow.Handle, IntPtr.Zero, area.X, area.Y, area.Width, area.Height, Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
    }

    // Let go on another monitor: the window takes the size that fits there (smaller monitor = smaller picture), and back
    // on a larger one its full size again.
    private void SetFrameDragging(bool dragging)
    {
        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.FrameDragging = dragging;
    }

    private void OnFloatingMoved(Rectangle area)
    {
        // Never onto the virtual display: there the window would mirror itself and catch the mouse.
        if (_layout is { } layout && layout.VirtualBounds.Contains(area.X + area.Width / 2, area.Y + area.Height / 2))
        {
            var back = DisplayLayout.GetWindowArea(_config);
            Log.Warning($"Movable window landed on the virtual display at {area.X},{area.Y}; put back to {back.X},{back.Y}.");
            MoveFloatingTo(back);
            return;
        }

        var config = _config.Clone();
        DisplayLayout.SetWindowPlace(config, area.Location);
        var fitted = DisplayLayout.GetWindowArea(config);

        if (fitted.Size != area.Size)
            Log.Write($"Movable window let go on a monitor where {fitted.Width} × {fitted.Height} fits (was {area.Width} × {area.Height}).");

        MoveFloatingTo(fitted.Size != area.Size ? fitted : area);
    }

    private async void OnFloatingResized(Rectangle area)
    {
        var config = _config.Clone();
        config.WindowSize = BendConfig.FreeSize;
        DisplayLayout.SetWindowPlace(config, area.Location);
        config.WindowWidth = area.Width;
        config.WindowHeight = area.Height;
        config.Normalize();

        WindowChanged?.Invoke(config.Clone());
        await ApplyAsync(config, false);
    }

    // --- Maximize: the area fills the work area of its monitor (title bar and grips inside), the size before is kept
    // for restoring; moving or resizing by hand ends the maximized state.

    private void ToggleMaximize()
    {
        if (_layout is not { Floating: true } || _floatingFrame == null)
            return;

        if (_restoreArea is { } restore)
        {
            _restoreArea = null;
            ResizeFloating(restore);
            return;
        }

        var current = _layout.MirrorArea;
        var band = DisplayLayout.GetBand(DisplayLayout.GetHostScreen(current));
        var width = (band.Width - 2 * FloatingFrameWindow.Grip) / 8 * 8;
        var area = new Rectangle(band.Left + (band.Width - width) / 2, band.Top + FloatingFrameWindow.TitleHeight, width,
            band.Height - FloatingFrameWindow.TitleHeight - FloatingFrameWindow.Grip);

        if (area == current)
            return;

        Log.Write($"Movable window maximized: {current.Width} × {current.Height} → {area.Width} × {area.Height}.");
        _restoreArea = current;
        _maximizedArea = area;
        ResizeFloating(area);
    }

    private void ResizeFloating(Rectangle area)
    {
        _floatingFrame!.Maximized = _restoreArea != null;
        MoveFloatingLive(area);
        OnFloatingResized(area);
    }

    private void OnFloatingMovedByHand(Rectangle area)
    {
        // A click on the title (also the first one of a double-click) reports a move to the same place.
        if (area != _maximizedArea)
            ForgetMaximize();

        OnFloatingMoved(area);
    }

    private void OnFloatingResizedByHand(Rectangle area)
    {
        ForgetMaximize();
        OnFloatingResized(area);
    }

    private void ForgetMaximize()
    {
        _restoreArea = null;

        if (_floatingFrame != null)
            _floatingFrame.Maximized = false;
    }

    public void SetTopmost(bool topmost)
    {
        _config.Topmost = topmost;

        if (_mirrorWindow != null && _layout is { Floating: true })
            _mirrorWindow.TopMost = topmost;

        _floatingFrame?.SetTopmost(topmost);
        WindowChanged?.Invoke(_config.Clone());
    }


    // --- Splitter

    private void OnSplitterDragStarted()
    {
        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = true;
    }

    private async void OnSplitterDragCompleted(int percent)
    {
        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = false;

        if (percent == _config.Percent)
            return;

        var config = _config.Clone();
        config.Percent = percent;
        PercentChanged?.Invoke(percent);

        await ApplyAsync(config, false);
    }


    // --- Cleanup

    private void StopWindows()
    {
        StopWatching();

        if (_floatingFrame != null)
        {
            _floatingFrame.Close();
            _floatingFrame.Dispose();
            _floatingFrame = null;
        }

        if (_splitterWindow != null)
        {
            _splitterWindow.Close();
            _splitterWindow.Dispose();
            _splitterWindow = null;
        }

        if (_frameWindow != null)
        {
            _frameWindow.Close();
            _frameWindow.Dispose();
            _frameWindow = null;
        }

        if (_mirrorWindow != null)
        {
            _mirrorWindow.Close();
            _mirrorWindow.Dispose();
            _mirrorWindow = null;
        }

        if (_backdropWindow != null)
        {
            _backdropWindow.Close();
            _backdropWindow.Dispose();
            _backdropWindow = null;
        }

        _layout = null;
    }

    private static void DisconnectVirtual()
    {
        DisplaySetup.Restore();
        VirtualWallpaper.Restore();

        var deviceName = VirtualDisplay.FindDeviceName();

        if (deviceName != null && VirtualDisplay.GetBounds(deviceName) != null)
            VirtualDisplay.Disconnect(deviceName);
    }

    private void Report(string key, params object[] args)
    {
        var status = Texts.Get(key, args);
        var level = key switch
        {
            "StatusError" or "StatusSetupFailed" or "StatusNoMode" or "StatusDriverStuck" or "StatusUninstallFailed" => LogLevel.Error,
            "StatusWindowMissing" or "StatusFallback" or "StatusWindowJumps" => LogLevel.Warning,
            _ => LogLevel.Info
        };
        var kind = level >= LogLevel.Warning || key is "StatusFallbackWindow" or "StatusDriverMissing"
            ? ToastKind.Warning
            : key is "StatusActive" or "StatusActiveWindow" or "StatusWindowMoved" or "StatusWindowDetached" or "StatusStopped" ? ToastKind.Done : ToastKind.Info;

        Log.Write(Texts.GetEnglish(key, args), level);
        _busyOverlay?.SetDetail(status);
        StatusChanged?.Invoke(status, kind);
    }
}
