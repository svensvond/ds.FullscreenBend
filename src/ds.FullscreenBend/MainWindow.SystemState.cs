// System bar on the "Operation" tab: a floating pill centred above the footer with a round on/off button, "Aktiv"/
// "Gestoppt" and the values (share and side, or the movable window, and the pixel size). A click starts or stops; while
// running a halo of light swells and fades around it. The last status message is shown in its tooltip for now.
// Without driver the bar does not start (hint).
// Depends on: BendController, AppTheme, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private bool StartBlocked => !_controller.IsActive && _controller.GetDriverState() == ds.FullscreenBend.DriverState.Missing;

    private void WireSystemState()
    {
        SystemCard.MouseLeftButtonUp += async (_, _) =>
        {
            if (!StartBlocked)
                await StartStopAsync();
        };
    }

    private void UpdateSystemState()
    {
        var active = _controller.IsActive;
        var running = _controller.IsRunning;
        var busy = active && !running;
        var config = active ? _controller.Config : ReadConfig();
        var size = _controller.GetVirtualSize(config);
        var values = config.Floating
            ? Texts.Get("SystemWindow", size.Width, size.Height)
            : Texts.Get("SystemStrip", config.Percent, Texts.Get(config.MirrorOnLeft ? "Left" : "Right"), size.Width, size.Height);

        SystemStateText.Text = Texts.Get(running ? "SystemActive" : busy ? "SystemBusy" : "SystemStopped");
        SystemDetailText.Text = values;
        var tip = Texts.Get(StartBlocked ? "StatusDriverMissing" : active ? "StopTip" : "StartTip");
        SystemCard.ToolTip = StatusText.Text.Length > 0 ? $"{tip}{Environment.NewLine}{StatusText.Text}" : tip;
        SystemCard.Opacity = StartBlocked ? 0.6 : 1;

        var accent = (WpfMedia.Brush)FindResource("Accent");
        var muted = (WpfMedia.Brush)FindResource("Muted");

        SystemCard.BorderBrush = active ? new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x80, AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B)) : (WpfMedia.Brush)FindResource("Edge");
        PowerRing.BorderBrush = active ? accent : (WpfMedia.Brush)FindResource("Edge2");
        PowerRing.Background = active ? new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x26, AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B)) : WpfMedia.Brushes.Transparent;
        PowerIcon.Stroke = active ? accent : muted;
        SystemStateText.Foreground = running ? accent : busy ? (WpfMedia.Brush)FindResource("Soft") : (WpfMedia.Brush)FindResource("Text");

        ShowHalo(running);
    }

    private bool _haloOn;

    private void ShowHalo(bool on)
    {
        if (on == _haloOn)
            return;

        _haloOn = on;
        var scale = (WpfMedia.ScaleTransform)SystemHalo.RenderTransform;

        if (!on)
        {
            SystemHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, null);
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, null);
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, null);
            SystemHalo.Opacity = 0;
            return;
        }

        var ease = new WpfAnimation.SineEase { EasingMode = WpfAnimation.EasingMode.EaseInOut };
        var duration = new Wpf.Duration(TimeSpan.FromSeconds(1.1));

        SystemHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(0.08, 0.7, duration)
        {
            AutoReverse = true, RepeatBehavior = WpfAnimation.RepeatBehavior.Forever, EasingFunction = ease
        });

        var swell = new WpfAnimation.DoubleAnimation(0.98, 1.06, duration)
        {
            AutoReverse = true, RepeatBehavior = WpfAnimation.RepeatBehavior.Forever, EasingFunction = ease
        };

        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, swell);
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, swell);
    }
}
