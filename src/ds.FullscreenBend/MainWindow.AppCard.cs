// Card "Ziel" on the "Operation" tab: the chosen app (icon, program name, current window title – or the title pattern)
// opens the dialog "Fenster oder Programm wählen" on click; the bin beside it removes the target (with "Apply");
// "Jetzt verschieben" puts its window onto the virtual display at once (only
// while the area runs and a window is found), "Herauslösen" puts it back where it was (only while it is in the area).
// A window running in the area that does not match the target (e.g. chosen earlier) is shown and counts as the target.
// The bar at the bottom switches "Automatisch verschieben" on and off; with it off, app and buttons are hidden. App
// choice and the switch take effect with "Apply". Apps moved are remembered for the dialog ("Zuletzt verschoben").
// Depends on: AppPickerWindow, WindowFinder, BendController, AppSettings, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private void WireAppCard()
    {
        AppPickerButton.Click += (_, _) => ChooseApp();
        SendWindowButton.Click += async (_, _) => await SendWindowAsync();
        DetachButton.Click += (_, _) => DetachWindow();
        ClearTargetButton.Click += (_, _) => ClearTarget();
        AutoBar.MouseLeftButtonUp += (_, e) =>
        {
            _edit.AutoMove = !_edit.AutoMove;
            e.Handled = true;
            ShowApp();
            OnEdited();
        };
        AutoSwitch.Click += (_, e) =>
        {
            _edit.AutoMove = AutoSwitch.IsChecked == true;
            e.Handled = true;
            ShowApp();
            OnEdited();
        };

        _controller.AppMoved += handle => RunOnUi(() => RememberApp(handle));
    }

    private void ChooseApp()
    {
        if (AppPickerWindow.Show(this, _settings.RecentApps, _edit) is not { } choice)
            return;

        _edit.Target = choice.Target;
        _edit.TargetKind = choice.Kind;
        _edit.TargetName = choice.Kind == TargetKind.App ? choice.Name : "";

        if (choice.Kind == TargetKind.App && choice.Path.Length > 0)
        {
            _settings.AddRecentApp(new RecentApp { Process = choice.Target, Name = choice.Name, Title = choice.Title, Path = choice.Path });
            _settings.Save();
        }

        ShowApp();
        OnEdited();
    }

    private void ClearTarget()
    {
        _edit.Target = "";
        _edit.TargetName = "";
        _edit.TargetKind = TargetKind.Pattern;
        ShowApp();
        OnEdited();
    }

    private void RememberApp(IntPtr handle)
    {
        var (name, path) = WindowFinder.DescribeProgram(handle);
        Native.GetWindowThreadProcessId(handle, out var processId);
        var process = WindowFinder.GetProcessName(processId);

        if (process.Length == 0)
            return;

        _settings.AddRecentApp(new RecentApp { Process = process, Name = name.Length > 0 ? name : process, Title = WindowFinder.GetTitle(handle), Path = path });
        _settings.Save();
    }

    private void ShowApp()
    {
        var auto = _edit.AutoMove;
        var found = _edit.HasTarget ? WindowFinder.FindTarget(_edit.Target, _edit.TargetKind) : null;

        AutoSwitch.IsChecked = auto;
        AutoText.Text = Texts.Get(auto ? "AutoOn" : "AutoOff");
        AutoBar.Background = auto ? (WpfMedia.Brush)FindResource("AccentSoft") : new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x2E, 0, 0, 0));
        AutoBar.BorderBrush = auto ? (WpfMedia.Brush)FindResource("Accent") : (WpfMedia.Brush)FindResource("Edge");
        AutoDot.Fill = auto ? (WpfMedia.Brush)FindResource("Accent") : new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x5A, 0x5F, 0x66));
        AutoDot.Effect = auto ? new WpfMedia.Effects.DropShadowEffect { Color = AppTheme.Accent, ShadowDepth = 0, BlurRadius = 10, Opacity = 0.9 } : null;
        AppRow.Visibility = auto ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;

        var inArea = _controller.IsRunning ? _controller.WindowInArea(_edit) : null;
        var other = inArea is { } areaWindow && !WindowFinder.FindTargets(_edit.Target, _edit.TargetKind).Any(window => window.Handle == areaWindow.Handle);

        if (other && inArea is { } running)
        {
            var (name, path) = WindowFinder.DescribeProgram(running.Handle);
            AppNameText.Text = name.Length > 0 ? name : running.Process;
            AppDetailText.Text = Texts.Get("AppInArea", running.Title);
            SetAppIcon(AppPickerWindow.GetIcon(path));
        }
        else if (!_edit.HasTarget)
        {
            AppNameText.Text = Texts.Get("AppNone");
            AppDetailText.Text = Texts.Get("AppNoneDetail");
            SetAppIcon(null);
        }
        else if (_edit.TargetKind == TargetKind.Pattern)
        {
            AppNameText.Text = $"„{_edit.Target}“";
            AppDetailText.Text = found is { } window ? Texts.Get("AppPatternFound", window.Title) : Texts.Get("AppPattern");
            SetAppIcon(found is { } patternWindow ? AppPickerWindow.GetIcon(WindowFinder.DescribeProgram(patternWindow.Handle).Path) : null);
        }
        else
        {
            var recent = _settings.RecentApps.FirstOrDefault(app => string.Equals(app.Process, _edit.Target, StringComparison.OrdinalIgnoreCase));
            AppNameText.Text = _edit.TargetName.Length > 0 ? _edit.TargetName : recent?.Name ?? _edit.Target;
            AppDetailText.Text = found is { } window ? window.Title : Texts.Get("AppClosed");
            SetAppIcon(AppPickerWindow.GetIcon(recent?.Path ?? (found is { } appWindow ? WindowFinder.DescribeProgram(appWindow.Handle).Path : "")));
        }

        AppPickerButton.ToolTip = Texts.Get("AppPickTip");
        ClearTargetButton.Visibility = _edit.HasTarget ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        ClearTargetButton.ToolTip = Texts.Get("ClearTargetTip");
        SendWindowButton.IsEnabled = found != null && _controller.IsRunning && !other;
        SendWindowButton.ToolTip = found is { } target ? Texts.Get("SendWindowTip", target.Title) : Texts.Get("SendWindowNone");

        DetachButton.IsEnabled = inArea != null;
        DetachButton.ToolTip = Texts.Get(inArea != null ? "DetachTip" : "DetachNone");
    }

    private void DetachWindow()
    {
        try
        {
            _controller.DetachWindows(_edit.Clone());
        }
        catch (Exception ex)
        {
            Log.Error($"Taking the window out failed: {ex}");
        }

        ShowApp();
    }

    private void SetAppIcon(WpfMedia.ImageSource? icon)
    {
        AppIcon.Source = icon;
        AppIcon.Visibility = icon != null ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        AppIconEmpty.Visibility = icon != null ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
    }

    private async Task SendWindowAsync()
    {
        if (!_edit.HasTarget || !_controller.IsRunning)
            return;

        SendWindowButton.IsEnabled = false;

        try
        {
            await _controller.MoveWindowAsync(_edit.Clone(), 0);
        }
        catch (Exception ex)
        {
            Log.Error($"Sending the window failed: {ex}");
        }

        ShowApp();
    }
}
