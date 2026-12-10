// Main window logic: changes on "Start" (monitor picture, movable window and its size, target, automatic moving) are
// saved and applied to the running area at once (when letting go after a drag); changes in the settings (colours,
// language, close button, frame, Explorer option, dragging) take effect only with "OK" and can be discarded; close button (to the notification area or exit), exit, driver actions, .fb configurations
// (recently used list), app card refreshed every 2 s, log tab (coloured parts, level chips with counts, search, clear),
// window size remembered, hotkeys (Ctrl+Alt+F9 release mouse, Ctrl+Alt+F11 show, Ctrl+Alt+F12 exit), command line options from start and later starts.
// Look (tabs, colours, icon) in MainWindow.Look.cs, logo wiggle in LogoAnimation.cs, monitor picture in MainWindow.Diagram.cs,
// card "App" in MainWindow.AppCard.cs, system state with start/stop in MainWindow.SystemState.cs.
// Depends on: AppSettings, BendConfig, BendController, CommandOptions, TrayIcon, AppPickerWindow, InfoWindows, Texts,
// WindowBackdrop, Native, Log, Theme.xaml.

using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Interop;
using System.Windows.Threading;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow : Wpf.Window
{
    private const int ShowHotkeyId = 911;
    private const int ExitHotkeyId = 912;
    private const int ReleaseHotkeyId = 910;

    private readonly AppSettings _settings;
    private readonly BendController _controller;
    private readonly CommandOptions _startOptions;
    private readonly TrayIcon _tray;
    private const int LogLines = 1000;

    private static readonly Regex LogValue = new(@"„[^“]*“|""[^""]*""|\d+(?:[.,]\d+)?(?: ?%| × \d+)?", RegexOptions.Compiled);

    private readonly List<LogEntry> _logEntries = [];
    private readonly DispatcherTimer _windowCheck = new() { Interval = TimeSpan.FromSeconds(2) };
    private HwndSource? _source;
    private bool _showingConfig;
    private bool _exiting;
    private bool _confirmingExit;
    private bool _logSearchAligned;
    private bool _askingDriverRestart;
    private readonly string _version;
    private BendConfig _edit = new();

    public MainWindow(AppSettings settings, BendController controller, CommandOptions startOptions)
    {
        _settings = settings;
        _controller = controller;
        _startOptions = startOptions;

        InitializeComponent();

        _version = GetVersionText();

        BuildColourPickers();
        ShowConfig(settings.Bend);
        ShowProgramSettings();

        _controller.RestartExplorer = settings.RestartExplorer;
        _controller.TurnMonitorOff = settings.TurnMonitorOff;
        MouseRouter.DragIntoArea = settings.DragIntoArea;
        _controller.Frame = settings.Frame;

        _tray = new TrayIcon(BuildTrayMenu, ShowFromTray);
        AppTheme.Changed += OnThemeChanged;
        OnThemeChanged();

        ApplyTexts();
        WireEvents();

        ShowLog();
        Log.Written += entry => RunOnUi(() => AppendLog(entry));

        RestorePlacement();
        _windowCheck.Tick += (_, _) => ShowApp();
        _windowCheck.Start();

        _controller.StatusChanged += (status, kind) => RunOnUi(() => ShowStatus(status, kind));
        _controller.PercentChanged += percent => RunOnUi(() => OnPercentDragged(percent));
        _controller.WindowChanged += config => RunOnUi(() => OnWindowChanged(config));
        _controller.DriverStateChanged += () => RunOnUi(() =>
        {
            UpdateDriverState();
            AskRestartStuckDriver();
        });
        _controller.ActiveChanged += () => RunOnUi(UpdateActiveState);
    }


    // --- Setup

    private void WireEvents()
    {
        WirePicture();
        WireAppCard();
        WireUpdates();
        WireSystemState();

        FloatingSwitch.Click += (_, _) => SetFloating(FloatingSwitch.IsChecked == true);
        FloatingLabel.MouseLeftButtonUp += (_, _) => SetFloating(!_edit.Floating);
        WindowSizeBox.SelectionChanged += (_, _) => OnWindowSizePicked();
        MainMonitorSwitch.Click += (_, _) => SetMainMonitor(MainMonitorSwitch.IsChecked == true);
        MainMonitorLabel.MouseLeftButtonUp += (_, _) => SetMainMonitor(!_edit.MainMonitor);
        AdvancedToggle.MouseLeftButtonUp += (_, _) =>
        {
            AdvancedPanel.Visibility = AdvancedPanel.Visibility == System.Windows.Visibility.Visible ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
            ShowWindowMode();
        };
        FollowAppSwitch.Click += (_, _) => SetFollowApp(FollowAppSwitch.IsChecked == true);
        FollowAppLabel.MouseLeftButtonUp += (_, _) => SetFollowApp(!_edit.FollowApp);
        UltraLowLatencySwitch.Click += (_, _) => SetUltraLowLatency(UltraLowLatencySwitch.IsChecked == true);
        UltraLowLatencyLabel.MouseLeftButtonUp += (_, _) => SetUltraLowLatency(!_edit.UltraLowLatency);
        MinimizeButton.Click += (_, _) => WindowState = Wpf.WindowState.Minimized;
        CloseButton.Click += (_, _) => CloseOrHide();
        QuitButton.Click += (_, _) => Exit();
        ApplyButton.Click += (_, _) => ApplyChanges();
        ResetButton.Click += (_, _) => ResetChanges();
        LogoImage.MouseLeftButtonUp += (_, _) => ShowInfo();
        VersionBadge.Click += async (_, _) => await CheckFromVersionAsync();
        var (versionNumber, versionTag) = InfoWindows.SplitVersion(_version);
        VersionNumberText.Text = "v" + versionNumber;
        VersionTagText.Text = versionTag.ToLowerInvariant();
        LogoAnimation.Attach(LogoImage);

        LanguageSystem.Checked += (_, _) => OnEdited();
        LanguageGerman.Checked += (_, _) => OnEdited();
        LanguageEnglish.Checked += (_, _) => OnEdited();
        CloseSwitch.Click += (_, _) => OnEdited();
        ExplorerSwitch.Click += (_, _) => OnEdited();
        UpdatesSwitch.Click += (_, _) => OnEdited();
        DragOff.Checked += (_, _) => OnEdited();
        DragWithCtrl.Checked += (_, _) => OnEdited();
        DragAutomatic.Checked += (_, _) => OnEdited();
        FrameSwitch.Click += (_, _) => OnEdited();

        RestartDriverButton.Click += async (_, _) => await _controller.RestartDriverAsync();
        MonitorOffSwitch.Click += async (_, _) => await SetMonitorOffAsync(MonitorOffSwitch.IsChecked == true);
        MonitorOffLabel.MouseLeftButtonUp += async (_, _) =>
        {
            if (MonitorOffSwitch.IsEnabled)
                await SetMonitorOffAsync(!_settings.TurnMonitorOff);
        };
        UninstallButton.Click += async (_, _) => await UninstallAsync();
        InstallButton.Click += async (_, _) => await InstallAsync();
        DriverCardButton.Click += (_, _) => ShowDriverSettings();

        LoadButton.Click += async (_, _) => await LoadConfigAsync();
        SaveButton.Click += (_, _) => SaveConfig();

        WireTabs();
        foreach (var chip in new[] { LogVerbose, LogInfo, LogWarning, LogError })
            chip.Click += (_, _) => ShowLog();

        LogSearch.TextChanged += (_, _) =>
        {
            LogSearchHint.Visibility = LogSearch.Text.Length == 0 ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
            ClearSearchButton.Visibility = LogSearch.Text.Length == 0 ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
            ShowLog();
        };
        LogSearch.LayoutUpdated += (_, _) => AlignLogSearchText();
        ClearSearchButton.Click += (_, _) =>
        {
            LogSearch.Clear();
            ReleaseLogSearch();
        };
        LogSearch.KeyDown += (_, e) =>
        {
            if (e.Key == Wpf.Input.Key.Escape)
                ReleaseLogSearch();
        };
        PreviewMouseDown += (_, e) =>
        {
            if (LogSearch.IsKeyboardFocusWithin && e.OriginalSource is Wpf.DependencyObject source && !IsInside(source, LogSearchBox))
                ReleaseLogSearch();
        };
        ClearLogButton.Click += (_, _) => ClearLog();
        CopyLogButton.Click += (_, _) => CopyLog();
        WrapLogButton.Click += (_, _) =>
        {
            _settings.LogWrap = !_settings.LogWrap;
            _settings.Save();
            ApplyLogWrap();
            ShowLog();
        };
        OpenLogFolderButton.Click += (_, _) => OpenLogFolder();
    }

    private static string GetVersionText()
    {
        var informational = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
        informational = informational.Split('+')[0];

        var version = Assembly.GetExecutingAssembly().GetName().Version;
        var suffix = informational.Contains('-') ? informational[informational.IndexOf('-')..] : "";

        return version == null ? informational : $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}{suffix}";
    }

    private void ApplyTexts()
    {
        var german = Texts.IsGerman;

        UseTabText.Text = Texts.Get("TabUse");
        SettingsTabText.Text = Texts.Get("TabSettings");
        LogTabText.Text = Texts.Get("TabLog");
        QuitButton.ToolTip = Texts.Get("QuitTip");
        QuitText.Text = Texts.Get("Quit");
        ResetButton.Content = Texts.Get("Discard");
        ApplyButton.Content = "OK";
        ChangesText.Text = Texts.Get("ChangesPending");
        ApplyButton.ToolTip = $"{Texts.Get("Apply")} – {Texts.Get("ApplyTip")}";
        ResetButton.ToolTip = $"{Texts.Get("Reset")} – {Texts.Get("ResetTip")}";
        LogoImage.ToolTip = Texts.Get("InfoTip");
        CopyLogButton.ToolTip = $"{Texts.Get("CopyLog")} – {Texts.Get("CopyLogTip")}";
        ApplyLogWrap();
        OpenLogFolderText.Text = Texts.Get("LogFiles");
        OpenLogFolderButton.ToolTip = Texts.Get("OpenLogFolder");
        ClearLogButton.ToolTip = $"{Texts.Get("ClearLog")} – {Texts.Get("ClearLogTip")}";
        LogSearchHint.Text = Texts.Get("SearchLog");
        ClearSearchButton.ToolTip = Texts.Get("ClearSearch");
        MinimizeButton.ToolTip = Texts.Get("Minimize");
        CloseButton.ToolTip = Texts.Get("Close");

        MonitorTitle.Text = Texts.Get("VirtualMonitor");
        Diagram.ToolTip = Texts.Get("PictureTip");
        FloatingLabel.Text = Texts.Get("Floating");
        FloatingLabel.ToolTip = Texts.Get("FloatingTip");
        FloatingSwitch.ToolTip = Texts.Get("FloatingTip");
        WindowSizeBox.ToolTip = Texts.Get("WindowSizeTip");
        MainMonitorLabel.Text = Texts.Get("MainMonitor");
        MainMonitorLabel.ToolTip = Texts.Get("MainMonitorTip");
        MainMonitorSwitch.ToolTip = Texts.Get("MainMonitorTip");
        FollowAppLabel.Text = Texts.Get("FollowApp");
        FollowAppLabel.ToolTip = Texts.Get("FollowAppTip");
        FollowAppSwitch.ToolTip = Texts.Get("FollowAppTip");
        UltraLowLatencyLabel.Text = Texts.Get("UltraLowLatency");
        UltraLowLatencyLabel.ToolTip = Texts.Get("UltraLowLatencyTip");
        UltraLowLatencySwitch.ToolTip = Texts.Get("UltraLowLatencyTip");
        FillWindowSizes();
        AppTitle.Text = Texts.Get("App");
        SendWindowText.Text = Texts.Get("SendNow");
        DetachText.Text = Texts.Get("Detach");

        AppearanceTitle.Text = Texts.Get("Appearance");
        BehaviourTitle.Text = Texts.Get("Behaviour");
        AccentLabel.Text = Texts.Get("AccentLabel");
        BaseLabel.Text = Texts.Get("BaseLabel");
        UpdateColourNames();
        LanguageLabel.Text = Texts.Get("Language");
        LanguageSystem.Content = Texts.Get("LanguageSystem");
        CloseLabel.Text = Texts.Get("CloseMinimizes");
        CloseLabel.ToolTip = Texts.Get("CloseMinimizesTip");
        CloseSwitch.ToolTip = Texts.Get("CloseMinimizesTip");
        FrameLabel.Text = Texts.Get("Frame");
        FrameLabel.ToolTip = Texts.Get("FrameTip");
        FrameSwitch.ToolTip = Texts.Get("FrameTip");
        ExplorerLabel.Text = Texts.Get("RestartExplorer");
        ExplorerLabel.ToolTip = Texts.Get("RestartExplorerTip");
        ExplorerSwitch.ToolTip = Texts.Get("RestartExplorerTip");
        MonitorOffLabel.Text = Texts.Get("MonitorOff");
        MonitorOffLabel.ToolTip = Texts.Get("MonitorOffTip");
        MonitorOffSwitch.ToolTip = Texts.Get("MonitorOffTip");
        UpdatesLabel.Text = Texts.Get("CheckUpdates");
        UpdatesLabel.ToolTip = Texts.Get("CheckUpdatesTip");
        UpdatesSwitch.ToolTip = Texts.Get("CheckUpdatesTip");
        UpdateButton.ToolTip = Texts.Get("UpdateBadgeTip");
        VersionBadge.ToolTip = Texts.Get("CheckNowTip");

        if (_update is { } update)
            UpdateText.Text = Texts.Get("UpdateBadge", update.Version);
        DragLabel.Text = Texts.Get("DragIntoArea");
        DragLabel.ToolTip = Texts.Get("DragIntoAreaTip");
        DragOff.Content = Texts.Get("DragOff");
        DragWithCtrl.Content = Texts.Get("DragWithCtrl");
        DragAutomatic.Content = Texts.Get("DragAutomatic");

        DriverTitle.Text = Texts.Get("Driver");
        DriverStatusLabel.Text = Texts.Get("Status");
        RestartDriverButton.ToolTip = Texts.Get("RestartDriver");
        UninstallButton.ToolTip = Texts.Get("Uninstall");
        InstallButton.Content = Texts.Get("Install");
        DriverCardTitle.Text = Texts.Get("DriverCardTitle");
        DriverCardText.Text = Texts.Get("DriverCardText");
        DriverCardButton.Content = Texts.Get("DriverCardButton");

        ConfigTitle.Text = Texts.Get("Config");
        LoadText.Text = Texts.Get("Load");
        SaveButton.Content = Texts.Get("Save");
        SaveButton.ToolTip = Texts.Get("ConfigTip");

        HotkeysTitle.Text = Texts.Get("Hotkeys");
        ShowKeys.Text = german ? "Strg+Alt+F11" : "Ctrl+Alt+F11";
        QuitKeys.Text = german ? "Strg+Alt+F12" : "Ctrl+Alt+F12";
        ReleaseKeys.Text = german ? "Strg+Alt+F9" : "Ctrl+Alt+F9";
        HotkeyReleaseText.Text = Texts.Get("HotkeyRelease");
        HotkeyShowText.Text = Texts.Get("HotkeyShow");
        HotkeyQuitText.Text = Texts.Get("HotkeyQuit");

        UpdatePicture();
        UpdateDriverState();
        UpdateActiveState();
        UpdateConfigList();
        UpdateEditState();
        ShowApp();
        UpdateLogChips();
        Dispatcher.BeginInvoke(() => MoveTabIndicator(false), DispatcherPriority.Loaded);
    }


    // --- Config <-> controls

    private void ShowConfig(BendConfig config)
    {
        _showingConfig = true;

        _edit = config.Clone();
        ShowWindowMode();

        _showingConfig = false;

        UpdatePicture();
        ShowApp();
        UpdateSystemState();
    }

    private void ShowWindowMode()
    {
        var showing = _showingConfig;
        _showingConfig = true;

        FloatingSwitch.IsChecked = _edit.Floating;
        MainMonitorSwitch.IsChecked = _edit.MainMonitor;
        FollowAppSwitch.IsChecked = _edit.FollowApp;
        FollowAppSwitch.IsEnabled = _edit.Floating;
        FollowAppLabel.Opacity = _edit.Floating ? 1 : 0.4;
        UltraLowLatencySwitch.IsChecked = _edit.UltraLowLatency;

        // Folded: a hint which of the advanced switches is on.
        var open = AdvancedPanel.Visibility == System.Windows.Visibility.Visible;
        var on = new[] { (_edit.FollowsApp, "FollowApp"), (_edit.UltraLowLatency, "UltraLowLatency") }.Where(item => item.Item1).Select(item => Texts.Get(item.Item2)).ToList();
        AdvancedToggle.Text = (open ? "▾ " : "▸ ") + Texts.Get("Advanced") + (!open && on.Count > 0 ? "  ·  " + string.Join(", ", on) + " " + Texts.Get("AdvancedOn") : "");
        WindowSizeBox.IsEnabled = _edit.Floating;
        WindowSizeBox.Opacity = _edit.Floating ? 1 : 0.4;
        WindowSizeBox.SelectedItem = WindowSizeBox.Items.OfType<WpfControls.ComboBoxItem>().FirstOrDefault(item => (string?)item.Tag == _edit.WindowSize);

        _showingConfig = showing;
    }

    private void FillWindowSizes()
    {
        var showing = _showingConfig;
        _showingConfig = true;

        WindowSizeBox.Items.Clear();
        WindowSizeBox.Items.Add(new WpfControls.ComboBoxItem { Content = Texts.Get("SizeFree"), Tag = BendConfig.FreeSize });

        foreach (var (group, sizes) in new[] { ("16:9", BendConfig.Sizes16x9), ("4:3", BendConfig.Sizes4x3) })
        {
            WindowSizeBox.Items.Add(new WpfControls.ComboBoxItem { Content = group, IsEnabled = false, FontSize = 11.5 });

            foreach (var size in sizes)
                WindowSizeBox.Items.Add(new WpfControls.ComboBoxItem { Content = size.Replace("x", " × "), Tag = size });
        }

        _showingConfig = showing;
        ShowWindowMode();
    }

    private void SetFloating(bool floating)
    {
        _edit.Floating = floating;
        ShowWindowMode();
        OnEdited();
    }

    private void SetFollowApp(bool followApp)
    {
        if (!_edit.Floating)
            return;

        _edit.FollowApp = followApp;
        ShowWindowMode();
        OnEdited();
    }

    private void SetUltraLowLatency(bool ultraLowLatency)
    {
        _edit.UltraLowLatency = ultraLowLatency;
        ShowWindowMode();
        OnEdited();
    }

    private void SetMainMonitor(bool mainMonitor)
    {
        _edit.MainMonitor = mainMonitor;
        ShowWindowMode();
        OnEdited();
    }

    private void OnWindowSizePicked()
    {
        if (_showingConfig || WindowSizeBox.SelectedItem is not WpfControls.ComboBoxItem { Tag: string size })
            return;

        _edit.WindowSize = size;
        _edit.Normalize();
        OnEdited();
    }

    private void OnWindowChanged(BendConfig config)
    {
        foreach (var target in new[] { _settings.Bend, _edit })
        {
            target.WindowX = config.WindowX;
            target.WindowY = config.WindowY;
            target.WindowWidth = config.WindowWidth;
            target.WindowHeight = config.WindowHeight;
            target.WindowSize = config.WindowSize;
            target.Topmost = config.Topmost;
        }

        _settings.Save();
        ShowWindowMode();
        UpdatePicture();
        UpdateSystemState();
        UpdateEditState();
    }

    private void ShowProgramSettings()
    {
        _showingConfig = true;

        LanguageSystem.IsChecked = _settings.Language == AppLanguage.System;
        LanguageGerman.IsChecked = _settings.Language == AppLanguage.German;
        LanguageEnglish.IsChecked = _settings.Language == AppLanguage.English;
        CloseSwitch.IsChecked = _settings.CloseMinimizesToTray;
        ExplorerSwitch.IsChecked = _settings.RestartExplorer;
        MonitorOffSwitch.IsChecked = _settings.TurnMonitorOff;
        UpdatesSwitch.IsChecked = _settings.CheckUpdates;
        DragOff.IsChecked = _settings.DragIntoArea == DragMode.Off;
        DragWithCtrl.IsChecked = _settings.DragIntoArea == DragMode.WithCtrl;
        DragAutomatic.IsChecked = _settings.DragIntoArea == DragMode.Automatic;
        FrameSwitch.IsChecked = _settings.Frame == FrameStyle.Line;
        ShowColours(_settings.Accent, _settings.Base);

        _showingConfig = false;
    }

    private BendConfig ReadConfig()
    {
        return _edit.Clone().Normalize();
    }

    private AppLanguage ReadLanguage()
    {
        return LanguageGerman.IsChecked == true ? AppLanguage.German : LanguageEnglish.IsChecked == true ? AppLanguage.English : AppLanguage.System;
    }

    private FrameStyle ReadFrame()
    {
        return FrameSwitch.IsChecked == true ? FrameStyle.Line : FrameStyle.Off;
    }

    private DragMode ReadDragMode()
    {
        return DragOff.IsChecked == true ? DragMode.Off : DragAutomatic.IsChecked == true ? DragMode.Automatic : DragMode.WithCtrl;
    }

    // Only the tab "Einstellungen" has unsaved changes; everything on "Start" acts at once.
    private bool HasChanges()
    {
        return ReadLanguage() != _settings.Language || ReadFrame() != _settings.Frame
            || (CloseSwitch.IsChecked == true) != _settings.CloseMinimizesToTray || (ExplorerSwitch.IsChecked == true) != _settings.RestartExplorer
            || (UpdatesSwitch.IsChecked == true) != _settings.CheckUpdates
            || ReadDragMode() != _settings.DragIntoArea
            || AppTheme.CurrentAccent != _settings.Accent || AppTheme.CurrentBase != _settings.Base;
    }

    private void OnEdited()
    {
        if (_showingConfig)
            return;

        UpdatePicture();
        UpdateSystemState();
        UpdateEditState();

        if (_picDrag == PictureDrag.None)
            _ = ApplyStartAsync();
    }

    private static bool SameStart(BendConfig config, BendConfig saved)
    {
        return config.SameGeometry(saved) && config.Percent == saved.Percent && config.SameTarget(saved) && config.TargetName == saved.TargetName
            && config.AutoMove == saved.AutoMove && config.WindowSize == saved.WindowSize
            && config.WindowX == saved.WindowX && config.WindowY == saved.WindowY
            && string.Equals(config.Monitor, saved.Monitor, StringComparison.OrdinalIgnoreCase);
    }

    // Everything on "Start" acts at once: it is saved and, while the area runs, applied to it.
    private async Task ApplyStartAsync()
    {
        var config = ReadConfig();
        var saved = _settings.Bend;

        if (SameStart(config, saved))
            return;

        var pullIn = !config.SameTarget(saved) || config.AutoMove && !saved.AutoMove;

        _settings.Bend = config;
        _settings.Save();

        if (!_controller.IsActive)
            return;

        try
        {
            var running = _controller.Config;

            if (!config.SameGeometry(running) || config.WindowSize != running.WindowSize)
            {
                await _controller.ApplyAsync(config, true);
                return;
            }

            if (config.Floating && (config.WindowX != running.WindowX || config.WindowY != running.WindowY))
                _controller.MoveFloatingTo(DisplayLayout.GetWindowArea(config));

            _controller.SetTarget(config);

            if (pullIn && config.HasTarget && config.AutoMove)
                await _controller.MoveWindowAsync(config, 10);
        }
        catch (Exception ex)
        {
            Log.Error($"Applying the change on \"Start\" failed: {ex}");
        }
    }

    private void UpdateEditState()
    {
        var changed = HasChanges();

        ResetButton.IsEnabled = changed;
        ApplyButton.IsEnabled = !_controller.IsBusy && changed;
        ShowChangesBar(changed);
    }

    private void CommitSettings()
    {
        var languageChanged = ReadLanguage() != _settings.Language;

        _settings.Bend = ReadConfig();
        _settings.Language = ReadLanguage();
        _settings.CloseMinimizesToTray = CloseSwitch.IsChecked == true;
        _settings.RestartExplorer = ExplorerSwitch.IsChecked == true;
        var updatesChanged = (UpdatesSwitch.IsChecked == true) != _settings.CheckUpdates;
        _settings.CheckUpdates = UpdatesSwitch.IsChecked == true;
        _settings.DragIntoArea = ReadDragMode();
        _settings.Frame = ReadFrame();
        _settings.Accent = AppTheme.CurrentAccent;
        _settings.Base = AppTheme.CurrentBase;
        _settings.Save();

        _controller.RestartExplorer = _settings.RestartExplorer;
        MouseRouter.DragIntoArea = _settings.DragIntoArea;
        _controller.Frame = _settings.Frame;

        if (languageChanged)
        {
            Texts.Language = _settings.Language;
            ApplyTexts();
        }

        if (updatesChanged)
            ShowUpdateSetting();
    }

    private void ApplyChanges()
    {
        CommitSettings();
        UpdateEditState();
    }

    private void ResetChanges()
    {
        ShowProgramSettings();
        UpdateEditState();
    }

    private void OnPercentDragged(int percent)
    {
        _edit.Percent = percent;
        _settings.Bend.Percent = percent;
        _settings.Save();

        UpdatePicture();
        UpdateSystemState();
        UpdateEditState();
    }


    // --- State display

    private void UpdateActiveState()
    {
        var active = _controller.IsActive;

        UpdateSystemState();

        if (active)
        {
            var config = _controller.Config;
            var size = _controller.GetVirtualSize(config);
            _tray.SetText(config.Floating
                ? $"ds.FullscreenBend · {Texts.Get("PillActiveWindow", size.Width, size.Height)}"
                : $"ds.FullscreenBend · {Texts.Get("PillActive", config.Percent, Texts.Get(config.MirrorOnLeft ? "Left" : "Right"), size.Width, size.Height)}");
        }
        else
            _tray.SetText($"ds.FullscreenBend · {Texts.Get("PillStopped")}");

        UpdatePicture();
        UpdateEditState();
        ShowApp();
    }

    private void AskRestartStuckDriver()
    {
        if (!_controller.DriverStuck || _askingDriverRestart || _exiting)
            return;

        _askingDriverRestart = true;

        Dispatcher.BeginInvoke(async () =>
        {
            var restart = _controller.DriverStuck
                && ConfirmWindow.Show(this, Texts.Get("DriverStuckTitle"), Texts.Get("DriverStuckConfirm"), Texts.Get("RestartDriver"), true, Texts.Get("Later"));
            _askingDriverRestart = false;

            if (restart)
                await _controller.RestartDriverAsync();
        });
    }

    private void UpdateDriverState()
    {
        var state = _controller.GetDriverState();

        DriverState.Text = Texts.Get(state switch
        {
            ds.FullscreenBend.DriverState.Installed => "DriverInstalled",
            ds.FullscreenBend.DriverState.Missing => "DriverMissing",
            _ => "DriverError"
        });

        var (text, back) = state switch
        {
            ds.FullscreenBend.DriverState.Installed => ("Accent2", "GreenSoft"),
            ds.FullscreenBend.DriverState.Missing => ("Muted", "Glass2"),
            _ => ("Red", "RedSoft")
        };

        DriverState.Foreground = (WpfMedia.Brush)FindResource(text);
        DriverBadge.Background = (WpfMedia.Brush)FindResource(back);

        var missing = state == ds.FullscreenBend.DriverState.Missing;
        RestartDriverButton.Visibility = missing ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
        UninstallButton.Visibility = missing ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
        InstallButton.Visibility = missing ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        UpdateSystemState();
    }

    private void UpdateConfigList()
    {
        ConfigList.Items.Clear();

        foreach (var path in _settings.GetExistingRecentConfigs())
        {
            var button = new WpfControls.Button
            {
                Content = new WpfControls.StackPanel
                {
                    Orientation = WpfControls.Orientation.Horizontal,
                    Children =
                    {
                        new Wpf.Shapes.Rectangle { Width = 14, Height = 11, RadiusX = 2, RadiusY = 2, Fill = (WpfMedia.Brush)FindResource("Accent"), Margin = new Wpf.Thickness(0, 0, 8, 0), VerticalAlignment = Wpf.VerticalAlignment.Center },
                        new WpfControls.TextBlock { Text = Path.GetFileNameWithoutExtension(path), TextTrimming = Wpf.TextTrimming.CharacterEllipsis, MaxWidth = 180 }
                    }
                },
                ToolTip = path,
                Style = (Wpf.Style)FindResource("BaseButton"),
                Margin = new Wpf.Thickness(0, 0, 4, 0),
                FontSize = 13.5
            };

            var delete = new WpfControls.Button
            {
                Content = new Wpf.Shapes.Path { Style = (Wpf.Style)FindResource("SmallGlyph"), Data = (WpfMedia.Geometry)FindResource("IconTrash") },
                ToolTip = Texts.Get("DeleteConfig"),
                Style = (Wpf.Style)FindResource("QuietIconButton"),
                Width = 32,
                Height = 32
            };

            button.Click += (_, _) => HandleCommand(new CommandOptions { ConfigPath = path });
            delete.Click += (_, _) => DeleteConfig(path);

            var entry = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, Margin = new Wpf.Thickness(0, 0, 10, 6) };
            entry.Children.Add(button);
            entry.Children.Add(delete);
            ConfigList.Items.Add(entry);
        }
    }

    private void DeleteConfig(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);

        if (!ConfirmWindow.Show(this, Texts.Get("DeleteConfigTitle"), Texts.Get("DeleteConfigConfirm", name, path), Texts.Get("Delete")))
            return;

        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Error($"Configuration could not be deleted: {path}: {ex.Message}");
            ShowStatus(Texts.Get("StatusConfigDeleteFailed", path), ToastKind.Warning);
            return;
        }

        _settings.RecentConfigs.RemoveAll(entry => string.Equals(entry, path, StringComparison.OrdinalIgnoreCase));
        _settings.Save();
        UpdateConfigList();

        Log.Write($"Configuration deleted: {path}");
        ShowStatus(Texts.Get("StatusConfigDeleted", name), ToastKind.Done);
    }


    // --- Actions

    private async Task ApplyAsync(BendConfig config, bool moveWindow)
    {
        _settings.Bend = config;
        _settings.Save();
        UpdateEditState();

        await _controller.ApplyAsync(config, moveWindow);
    }

    private async Task InstallAsync()
    {
        if (!ConfirmWindow.Show(this, Texts.Get("InstallTitle"), Texts.Get("InstallConfirm"), Texts.Get("Install")))
            return;

        await _controller.InstallDriverAsync();
    }

    private async Task StartStopAsync()
    {
        if (_controller.IsActive)
        {
            _controller.Stop();
            return;
        }

        CommitSettings();
        await ApplyAsync(ReadConfig(), true);
    }

    public async void HandleCommand(CommandOptions options)
    {
        if (options.IsEmpty)
        {
            ShowFromTray();
            return;
        }

        var config = ReadConfig();

        if (options.ConfigPath != null)
        {
            try
            {
                config = BendConfig.Load(options.ConfigPath);
                _settings.AddRecentConfig(options.ConfigPath);
                ShowStatus(Texts.Get("StatusConfigLoaded", options.ConfigPath), ToastKind.Done);
                UpdateConfigList();
            }
            catch (Exception ex)
            {
                ShowStatus(Texts.Get("StatusConfigError", ex.Message), ToastKind.Warning);
                return;
            }
        }

        if (options.WindowTitle != null)
        {
            config.Target = options.WindowTitle;
            config.TargetKind = TargetKind.Pattern;
            config.TargetName = "";
        }

        if (options.Percent != null)
            config.Percent = options.Percent.Value;

        ShowConfig(config);
        await ApplyAsync(config, true);
    }

    private void RestorePlacement()
    {
        if (_settings.WindowWidth >= MinWidth)
            Width = _settings.WindowWidth;

        if (_settings.WindowHeight >= MinHeight)
            Height = _settings.WindowHeight;

        if (_settings.WindowLeft is not { } left || _settings.WindowTop is not { } top)
            return;

        WindowStartupLocation = Wpf.WindowStartupLocation.Manual;
        Left = left;
        Top = top;
    }

    private void EnsureOnScreen(IntPtr handle)
    {
        if (!Native.GetWindowRect(handle, out var rect))
            return;

        var titleBar = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, Math.Min(rect.Bottom, rect.Top + 48));
        var visible = Screen.AllScreens.Any(screen =>
        {
            var overlap = Rectangle.Intersect(screen.WorkingArea, titleBar);
            return overlap.Width >= 120 && overlap.Height >= 24;
        });

        if (visible)
            return;

        var area = Wpf.SystemParameters.WorkArea;
        Left = area.Left + Math.Max(0, (area.Width - Width) / 2);
        Top = area.Top + Math.Max(0, (area.Height - Height) / 2);
        Log.Write("Main window was off screen; centred on the main monitor.");
    }

    private void SavePlacement()
    {
        var bounds = WindowState == Wpf.WindowState.Normal ? new Wpf.Rect(Left, Top, Width, Height) : RestoreBounds;

        if (bounds.Width < MinWidth || bounds.Height < MinHeight)
            return;

        _settings.WindowWidth = Math.Round(bounds.Width);
        _settings.WindowHeight = Math.Round(bounds.Height);
        _settings.WindowLeft = Math.Round(bounds.Left);
        _settings.WindowTop = Math.Round(bounds.Top);
        _settings.Save();
    }

    private async Task LoadConfigAsync()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter = Texts.Get("ConfigFilter") };

        if (dialog.ShowDialog(this) != true)
            return;

        await Task.Yield();
        HandleCommand(new CommandOptions { ConfigPath = dialog.FileName });
    }

    private void SaveConfig()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog { Filter = Texts.Get("ConfigFilter"), DefaultExt = "fb", AddExtension = true };

        if (dialog.ShowDialog(this) != true)
            return;

        ReadConfig().Save(dialog.FileName);
        _settings.AddRecentConfig(dialog.FileName);
        _settings.Save();
        UpdateConfigList();
        ShowStatus(Texts.Get("StatusConfigSaved", dialog.FileName), ToastKind.Done);
    }

    private async Task UninstallAsync()
    {
        if (!ConfirmWindow.Show(this, Texts.Get("UninstallTitle"), Texts.Get("UninstallConfirm"), Texts.Get("UninstallShort")))
            return;

        await _controller.UninstallDriverAsync();

        // The uninstall removes the tasks of "Monitor komplett ausschalten" as well.
        if (_settings.TurnMonitorOff && !DeviceSwitch.TasksExist())
            ApplyMonitorOff(false);
    }

    // Immediate (not with Apply): switching on sets up the tasks after a hint (one administrator prompt), switching off
    // turns the device on again and removes them.
    private async Task SetMonitorOffAsync(bool on)
    {
        MonitorOffSwitch.IsEnabled = false;

        try
        {
            if (on)
            {
                var ok = ConfirmWindow.Show(this, Texts.Get("MonitorOffTitle"), Texts.Get("MonitorOffConfirm"), Texts.Get("MonitorOffSetUp"), false, Texts.Get("Cancel"))
                    && await Task.Run(DeviceSwitch.CreateTasksElevated);

                if (!ok)
                    ShowStatus(Texts.Get("MonitorOffFailed"), ToastKind.Warning);

                ApplyMonitorOff(ok);
            }
            else
            {
                await _controller.SwitchMonitorOnNowAsync();
                await Task.Run(DeviceSwitch.RemoveTasksElevated);
                ApplyMonitorOff(false);
            }
        }
        finally
        {
            MonitorOffSwitch.IsChecked = _settings.TurnMonitorOff;
            MonitorOffSwitch.IsEnabled = true;
            UpdateDriverState();
        }
    }

    private void ApplyMonitorOff(bool on)
    {
        _settings.TurnMonitorOff = on;
        _settings.Save();
        _controller.TurnMonitorOff = on;
        MonitorOffSwitch.IsChecked = on;

        if (on && !_controller.IsActive)
            _controller.SwitchMonitorOffWhileStopped();
    }

    public void ReportError(string message)
    {
        ShowStatus(Texts.Get("StatusError", message), ToastKind.Warning);
    }

    private void RunOnUi(Action action)
    {
        Dispatcher.BeginInvoke(action);
    }


    // --- Log tab

    private int _logLongestLine;

    private void ApplyLogWrap()
    {
        var wrap = _settings.LogWrap;
        LogText.HorizontalScrollBarVisibility = wrap ? WpfControls.ScrollBarVisibility.Disabled : WpfControls.ScrollBarVisibility.Auto;

        WrapLogButton.ToolTip = Texts.Get(wrap ? "WrapLogOn" : "WrapLogOff");
        WrapLogButton.SetResourceReference(Wpf.Controls.Control.ForegroundProperty, wrap ? "Accent" : "Soft");
        WrapLogButton.SetResourceReference(Wpf.Controls.Control.BorderBrushProperty, wrap ? "Accent" : "Edge");
    }

    private void ShowLog()
    {
        if (_logEntries.Count == 0)
            _logEntries.AddRange(Log.ReadTail(LogLines));

        var document = new Wpf.Documents.FlowDocument
        {
            FontFamily = LogText.FontFamily,
            FontSize = LogText.FontSize,
            PagePadding = new Wpf.Thickness(2, 0, 2, 0),
            LineHeight = LogLineHeight,
            LineStackingStrategy = Wpf.LineStackingStrategy.BlockLineHeight
        };
        _logLongestLine = 0;

        foreach (var entry in _logEntries.Where(IsLogVisible))
            document.Blocks.Add(CreateLogLine(entry));

        LogText.Document = document;
        UpdateLogPageWidth();
        UpdateLogChips();

        ScrollLogToEnd();
    }

    private void AppendLog(LogEntry entry)
    {
        _logEntries.Add(entry);

        if (_logEntries.Count > LogLines * 2)
        {
            _logEntries.RemoveRange(0, _logEntries.Count - LogLines);
            ShowLog();
            return;
        }

        UpdateLogChips();

        if (!IsLogVisible(entry))
            return;

        LogText.Document.Blocks.Add(CreateLogLine(entry));
        UpdateLogPageWidth();

        if (LogText.Selection.IsEmpty)
            ScrollLogToEnd();
    }

    private void UpdateLogPageWidth()
    {
        if (_settings.LogWrap)
        {
            LogText.Document.PageWidth = double.NaN;
            return;
        }

        var sample = new WpfMedia.FormattedText("0", System.Globalization.CultureInfo.InvariantCulture, Wpf.FlowDirection.LeftToRight,
            new WpfMedia.Typeface(LogText.FontFamily.Source), LogText.FontSize, WpfMedia.Brushes.Black, WpfMedia.VisualTreeHelper.GetDpi(this).PixelsPerDip);
        LogText.Document.PageWidth = _logLongestLine * sample.WidthIncludingTrailingWhitespace + 24;
    }

    private bool IsLogVisible(LogEntry entry)
    {
        var levelShown = entry.Level switch
        {
            LogLevel.Verbose => LogVerbose.IsChecked == true,
            LogLevel.Warning => LogWarning.IsChecked == true,
            LogLevel.Error => LogError.IsChecked == true,
            _ => LogInfo.IsChecked == true
        };

        var search = LogSearch.Text.Trim();

        return levelShown && (search.Length == 0 || entry.Line.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    private const double LogLineHeight = 19;

    private Wpf.Documents.Paragraph CreateLogLine(LogEntry entry)
    {
        var levelKey = entry.Level switch
        {
            LogLevel.Verbose => "Muted",
            LogLevel.Warning => "Warn",
            LogLevel.Error => "Red",
            _ => "Accent2"
        };

        var (time, message) = Log.Split(entry.Line);
        var level = $"[{entry.Level.ToString().ToUpperInvariant()}] ".PadRight(10);
        var block = new Wpf.Documents.Paragraph { Tag = entry.Line, Margin = new Wpf.Thickness(0, 0, 0, 6) };

        block.Inlines.Add(new Wpf.Documents.Run(time + " ") { Foreground = (WpfMedia.Brush)FindResource("Muted") });
        block.Inlines.Add(new Wpf.Documents.Run(level) { Foreground = (WpfMedia.Brush)FindResource(levelKey) });
        _logLongestLine = Math.Max(_logLongestLine, time.Length + 1 + level.Length + message.Length);

        var textBrush = (WpfMedia.Brush)FindResource(entry.Level == LogLevel.Verbose ? "Muted" : "Text");
        var position = 0;

        foreach (Match match in LogValue.Matches(message))
        {
            if (match.Index > position)
                block.Inlines.Add(new Wpf.Documents.Run(message[position..match.Index]) { Foreground = textBrush });

            var isName = match.Value.StartsWith('„') || match.Value.StartsWith('"');
            block.Inlines.Add(new Wpf.Documents.Run(match.Value) { Foreground = (WpfMedia.Brush)FindResource(isName ? "Value" : "Accent2") });
            position = match.Index + match.Length;
        }

        if (position < message.Length)
            block.Inlines.Add(new Wpf.Documents.Run(message[position..]) { Foreground = textBrush });

        return block;
    }

    private void ScrollLogToEnd()
    {
        LogText.ScrollToEnd();
    }

    private void CopyLog()
    {
        var lines = LogText.Document.Blocks.OfType<Wpf.Documents.Paragraph>().Select(line => (string)line.Tag);
        Wpf.Clipboard.SetText(string.Join(Environment.NewLine, lines));
    }

    private void AlignLogSearchText()
    {
        if (_logSearchAligned || !LogSearch.IsVisible)
            return;

        var caret = LogSearch.GetRectFromCharacterIndex(0);
        if (caret.IsEmpty)
            return;

        _logSearchAligned = true;
        var hintLeft = LogSearchHint.Margin.Left;
        var padding = LogSearch.Padding;
        LogSearch.Padding = new Wpf.Thickness(Math.Max(0, padding.Left + hintLeft - caret.X), padding.Top, padding.Right, padding.Bottom);
    }

    private void ReleaseLogSearch()
    {
        Wpf.Input.FocusManager.SetFocusedElement(this, null);
        Wpf.Input.Keyboard.ClearFocus();
    }

    private static bool IsInside(Wpf.DependencyObject element, Wpf.DependencyObject container)
    {
        for (var current = element; current != null;
             current = current is WpfMedia.Visual ? WpfMedia.VisualTreeHelper.GetParent(current) : Wpf.LogicalTreeHelper.GetParent(current))
        {
            if (current == container)
                return true;
        }

        return false;
    }

    private void ClearLog()
    {
        if (!ConfirmWindow.Show(this, Texts.Get("ClearLog"), Texts.Get("ClearLogConfirm"), Texts.Get("ClearShort")))
            return;

        Log.Clear();
        _logEntries.Clear();
        LogText.Document.Blocks.Clear();
        UpdateLogChips();
    }

    private void UpdateLogChips()
    {
        int Count(LogLevel level) => _logEntries.Count(e => e.Level == level);

        LogVerbose.Content = $"{Texts.Get("LogVerbose")}  {Count(LogLevel.Verbose)}";
        LogInfo.Content = $"{Texts.Get("LogInfo")}  {Count(LogLevel.Info)}";
        LogWarning.Content = $"{Texts.Get("LogWarning")}  {Count(LogLevel.Warning)}";
        LogError.Content = $"{Texts.Get("LogError")}  {Count(LogLevel.Error)}";
    }

    private static void OpenLogFolder()
    {
        var folder = Path.GetDirectoryName(Log.FilePath)!;
        Directory.CreateDirectory(folder);
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", $"\"{folder}\"") { UseShellExecute = true });
    }


    // --- Tray, close and exit

    private TrayMenu BuildTrayMenu()
    {
        var entries = new List<TrayMenuEntry>
        {
            new(Texts.Get("Open"), ShowFromTray, Bold: true),
            new(Texts.Get(_controller.IsActive ? "Stop" : "Start"), async () => await StartStopAsync())
        };

        var configs = _settings.GetExistingRecentConfigs();

        if (configs.Count > 0)
        {
            var children = configs
                .Select(path => new TrayMenuEntry(Path.GetFileNameWithoutExtension(path), () => HandleCommand(new CommandOptions { ConfigPath = path })))
                .ToList();

            entries.Add(TrayMenuEntry.Separator);
            entries.Add(new(Texts.Get("LoadConfigMenu"), null, Children: children));
        }

        entries.Add(TrayMenuEntry.Separator);
        entries.Add(new(Texts.Get("Quit"), () => Exit(false)));

        var (state, kind) = _controller.IsRunning ? ("PillActiveShort", TrayState.Running)
            : _controller.IsActive ? ("PillBusy", TrayState.Busy)
            : ("PillStopped", TrayState.Stopped);

        return new TrayMenu(Texts.Get(state), kind, entries);
    }

    private void ShowFromTray()
    {
        Show();

        if (WindowState == Wpf.WindowState.Minimized)
            WindowState = Wpf.WindowState.Normal;

        Activate();
        LogoAnimation.PlayOnce(LogoImage);
    }

    private void CloseOrHide()
    {
        if (_settings.CloseMinimizesToTray)
            Hide();
        else
            Exit();
    }

    private void Exit(bool ask = true)
    {
        if (_exiting || ask && _confirmingExit)
            return;

        if (ask && _controller.IsActive)
        {
            _confirmingExit = true;
            var confirmed = ConfirmWindow.Show(this, Texts.Get("Quit"), Texts.Get("QuitConfirm"), Texts.Get("Quit"));
            _confirmingExit = false;

            if (!confirmed)
                return;
        }

        _exiting = true;
        _windowCheck.Stop();
        _updateTimer.Stop();
        SavePlacement();
        UnregisterHotkeys();
        _controller.Dispose();
        _tray.Dispose();

        Close();
        Wpf.Application.Current.Shutdown();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!_exiting)
        {
            e.Cancel = true;
            CloseOrHide();
        }

        base.OnClosing(e);
    }


    // --- Lifecycle and hotkeys

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        WindowBackdrop.Enable(this);
        EnsureOnScreen(new WindowInteropHelper(this).Handle);

        _source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        _source?.AddHook(WndProc);

        var handle = new WindowInteropHelper(this).Handle;
        Native.RegisterHotKey(handle, ShowHotkeyId, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, Native.VK_F11);
        Native.RegisterHotKey(handle, ExitHotkeyId, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, Native.VK_F12);

        if (!Native.RegisterHotKey(handle, ReleaseHotkeyId, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, Native.VK_F9))
            Log.Warning("Ctrl+Alt+F9 (release mouse) is already used by another program.");
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        LogoAnimation.PlayOnce(LogoImage);

        if (_startOptions.IsEmpty)
        {
            if (StartBlocked)
                ShowStatus(Texts.Get("StatusDriverMissing"), ToastKind.Warning);
        }
        else
            HandleCommand(_startOptions);
    }

    private void UnregisterHotkeys()
    {
        var handle = new WindowInteropHelper(this).Handle;
        Native.UnregisterHotKey(handle, ShowHotkeyId);
        Native.UnregisterHotKey(handle, ExitHotkeyId);
        Native.UnregisterHotKey(handle, ReleaseHotkeyId);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == Native.WM_HOTKEY)
        {
            var id = wParam.ToInt32();

            if (id == ReleaseHotkeyId)
                _controller.ReleaseMouse();
            else if (id == ShowHotkeyId)
                ShowFromTray();
            else if (id == ExitHotkeyId)
            {
                // Emergency exit: no question, also while one is open (the mouse may be caught).
                Log.Write("Ctrl+Alt+F12: exit without question.");
                Exit(false);
            }
        }

        return IntPtr.Zero;
    }
}
