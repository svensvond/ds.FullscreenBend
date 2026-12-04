// Runs the bend: prepares the driver (settings file + reload via control pipe; elevated only for install or a crashed
// driver), connects and sizes the virtual display outside all real displays on the chosen side (top-aligned), shows mirror, frame and splitter windows, moves the
// configured window onto the virtual display afterwards in the background; reapplies on changes (queued while busy);
// covers the virtual display with a dark backdrop window; disconnects on exit (an old dark wallpaper of 0.3.9.12 is restored first). Stop abandons a running setup at once (it ends at its next step).
// While applying, the running windows stay (mouse switching suspended, splitter locked and hidden) under a greyed busy overlay of the
// new area; they are replaced only when the new size is ready. A smaller area hides the old windows at once (their
// picture would stay beside the new area). If a new size fails, the previous one is applied again.
// Depends on: BendConfig, DisplayLayout, VirtualDisplay, DriverConfig, DriverSetup, MirrorWindow, SplitterWindow,
// FrameWindow, BackdropWindow, BusyOverlay, WindowFinder, VirtualWallpaper, Texts. Runs on the UI thread.

using System.Drawing;

namespace ds.FullscreenBend;

internal enum DriverState
{
    Installed,
    Missing,
    Error
}

internal sealed class BendController : IDisposable
{
    private MirrorWindow? _mirrorWindow;
    private BackdropWindow? _backdropWindow;
    private SplitterWindow? _splitterWindow;
    private FrameWindow? _frameWindow;
    private FrameStyle _frameStyle = FrameStyle.Thin;
    private DisplayLayout? _layout;
    private BendConfig _config = new();
    private BendConfig? _pending;
    private bool _pendingMove;
    private bool _busy;
    private bool _abandoned;
    private int _generation;
    private Size _lastSize;
    private BusyOverlay? _busyOverlay;

    public event Action<string>? StatusChanged;

    public event Action? ActiveChanged;

    public bool IsActive => _mirrorWindow != null || (_busy && !_abandoned);

    public bool IsRunning => _mirrorWindow != null && !_busy;


    public bool RestartExplorer { get; set; } = true;

    public bool IsBusy => _busy;

    public FrameStyle Frame
    {
        get => _frameStyle;
        set
        {
            _frameStyle = value;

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

    public event Action? DriverStateChanged;

    public BendConfig Config => _config.Clone();

    public void SetWindowTitle(string title)
    {
        _config.WindowTitle = title;
    }

    public Size GetVirtualSize(BendConfig config)
    {
        var physical = DisplayLayout.GetPhysicalBounds();
        return DisplayLayout.GetVirtualSize(physical, DisplayLayout.GetBand(physical), config.Percent);
    }

    public DriverState GetDriverState()
    {
        if (VirtualDisplay.FindDeviceName() != null)
            return DriverState.Installed;

        return DriverSetup.IsInstalled() ? DriverState.Error : DriverState.Missing;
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

        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height));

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

        HideBusy();
        StopWindows();
        DisconnectVirtual();

        Report("StatusStopped");
        ActiveChanged?.Invoke();
    }

    private async Task ApplyCoreAsync(BendConfig config, bool moveWindow)
    {
        var previous = _mirrorWindow != null ? _config : null;
        var generation = _generation;

        if (await TryApplyAsync(config, moveWindow) || generation != _generation)
            return;

        if (previous != null && !DriverStuck && previous.Percent != config.Percent)
        {
            Log.Warning($"Falling back to {previous.Percent} %.");
            Report("StatusFallback", previous.Percent);

            if (await TryApplyAsync(previous, false))
            {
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

            var physical = DisplayLayout.GetPhysicalBounds();
            var band = DisplayLayout.GetBand(physical);
            var size = DisplayLayout.GetVirtualSize(physical, band, config.Percent);
            Log.Verbose($"Apply: {config.Percent} % {config.Side}, band {band}.");

            var area = DisplayLayout.GetMirrorArea(physical, band, size.Width, config.MirrorOnLeft);

            if (_layout != null && area.Width < _layout.MirrorArea.Width)
                HideWindows();

            ShowBusy(area, $"{config.Percent} %  ·  {size.Width} × {size.Height}");

            var deviceName = await EnsureDriverAsync(size);

            if (deviceName == null || generation != _generation)
                return false;

            if (DriverStuck)
                SetDriverStuck(false);

            VirtualDisplay.Connect(deviceName, DisplayLayout.GetVirtualTarget(physical, size, deviceName, config.MirrorOnLeft));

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
            StopWindows();

            _layout = DisplayLayout.Create(physical, band, deviceName, bounds, config.MirrorOnLeft);

            _backdropWindow = new BackdropWindow(bounds);
            _backdropWindow.Show();

            _mirrorWindow = new MirrorWindow(_layout);
            _mirrorWindow.Show();

            _frameWindow = new FrameWindow(_layout.MirrorArea, _frameStyle);

            if (_frameStyle != FrameStyle.Off)
                _frameWindow.Show(_mirrorWindow);

            _splitterWindow = new SplitterWindow(_layout);
            _splitterWindow.DragStarted += OnSplitterDragStarted;
            _splitterWindow.DragCompleted += OnSplitterDragCompleted;
            _splitterWindow.Show(_mirrorWindow);

            HideBusy();

            if (config.WindowTitle.Length > 0)
                _ = FetchWindowAsync(config.WindowTitle, moveWindow ? 60 : 3);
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

    private void HoldWindows()
    {
        if (_mirrorWindow?.Router != null)
            _mirrorWindow.Router.Suspended = true;

        if (_splitterWindow != null)
        {
            _splitterWindow.Locked = true;
            _splitterWindow.Hide();
        }
    }

    private void HideWindows()
    {
        _splitterWindow?.Hide();
        _frameWindow?.Hide();
        _mirrorWindow?.Hide();
    }

    private void ShowBusy(Rectangle area, string label)
    {
        _busyOverlay ??= new BusyOverlay();
        _busyOverlay.ShowArea(area, label, Texts.Get("StatusApplying"));
    }

    private void HideBusy()
    {
        if (_busyOverlay == null)
            return;

        _busyOverlay.Close();
        _busyOverlay.Dispose();
        _busyOverlay = null;
    }

    public async Task MoveWindowAsync(string pattern, int waitSeconds)
    {
        var layout = _layout;

        if (layout == null || pattern.Trim().Length == 0)
            return;

        var deadline = DateTime.UtcNow.AddSeconds(waitSeconds);
        var reportedWait = false;

        while (true)
        {
            if (_layout != layout)
                return;

            var window = WindowFinder.FindFirst(pattern);

            if (window is { } found)
            {
                await PlaceWindowAsync(found.Handle, layout);
                Report("StatusWindowMoved", found.Title);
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


    private async Task FetchWindowAsync(string pattern, int waitSeconds)
    {
        try
        {
            await MoveWindowAsync(pattern, waitSeconds);
        }
        catch (Exception ex)
        {
            Log.Error($"Fetching the window failed: {ex}");
            Report("StatusError", ex.Message);
        }
    }

    private async Task PlaceWindowAsync(IntPtr handle, DisplayLayout layout)
    {
        WindowFinder.MoveTo(handle, layout.VirtualBounds);

        for (var check = 0; check < 3; check++)
        {
            await Task.Delay(1500);

            if (_layout != layout || WindowFinder.Fills(handle, layout.VirtualBounds))
                return;

            Log.Warning("Window does not fill the virtual display yet; placing it again.");
            WindowFinder.MoveTo(handle, layout.VirtualBounds);
        }
    }


    // --- Driver install / uninstall

    public async Task InstallDriverAsync()
    {
        var wasActive = IsActive;
        var size = GetVirtualSize(_config);
        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height));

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
    }


    // --- Steps

    private async Task<string?> EnsureDriverAsync(Size size)
    {
        var deviceName = VirtualDisplay.FindDeviceName();

        if (deviceName != null && VirtualDisplay.HasMode(deviceName, size.Width, size.Height))
            return deviceName;

        if (deviceName != null && TryWriteConfig(size))
        {
            for (var attempt = 1; attempt <= 2; attempt++)
            {
                if (!DriverConfig.TryReload())
                    break;

                Report("StatusReload", size.Width, size.Height);
                var reloaded = await WaitForModeAsync(size);

                if (reloaded != null)
                    return reloaded;

                Log.Warning($"Driver did not offer {size.Width}x{size.Height} after reload {attempt}: {DriverSetup.DescribeDevice()}.");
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

        var ok = await Task.Run(() => DriverSetup.RunElevated(size.Width, size.Height));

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

    private static bool TryWriteConfig(Size size)
    {
        try
        {
            DriverConfig.Write(size.Width, size.Height, Path.Combine(AppContext.BaseDirectory, "driver", "vdd_settings.xml"));
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Log.Warning($"Driver settings not writable without admin: {ex.Message}");
            return false;
        }
    }

    private static async Task<string?> WaitForModeAsync(Size size)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            await Task.Delay(500);

            var deviceName = VirtualDisplay.FindDeviceName();

            if (deviceName != null && VirtualDisplay.HasMode(deviceName, size.Width, size.Height))
                return deviceName;
        }

        return null;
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

        Report("StatusActive", _config.Percent, Texts.Get(_config.MirrorOnLeft ? "Left" : "Right"), _layout.VirtualBounds.Width, _layout.VirtualBounds.Height);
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
        VirtualWallpaper.Restore();

        var deviceName = VirtualDisplay.FindDeviceName();

        if (deviceName != null && VirtualDisplay.GetBounds(deviceName) != null)
            VirtualDisplay.Disconnect(deviceName);
    }

    private void Report(string key, params object[] args)
    {
        var status = Texts.Get(key, args);
        Log.Write(status, key switch
        {
            "StatusError" or "StatusSetupFailed" or "StatusNoMode" or "StatusDriverStuck" or "StatusUninstallFailed" => LogLevel.Error,
            "StatusWindowMissing" or "StatusFallback" => LogLevel.Warning,
            _ => LogLevel.Info
        });
        _busyOverlay?.SetDetail(status);
        StatusChanged?.Invoke(status);
    }
}
