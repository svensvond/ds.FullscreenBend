// System state on the "Operation" tab: a horizontal rocker switch I | O, "Aktiv"/"Gestoppt" in large letters and the values
// (share and side, or the movable window, and the pixel size), below it the last status message. A click on the card
// starts or stops; while running the "I" glows softly on and off. Without driver the card does not start (hint).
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
        SystemDetailText.Text = $"{Texts.Get(running ? "SystemRunning" : busy ? "SystemStarting" : "SystemSeparated")} · {values}";
        SystemCard.ToolTip = Texts.Get(StartBlocked ? "StatusDriverMissing" : active ? "StopTip" : "StartTip");
        SystemCard.Opacity = StartBlocked ? 0.6 : 1;

        var accent = (WpfMedia.Brush)FindResource("Accent");
        var muted = (WpfMedia.Brush)FindResource("Muted");
        var dark = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x1E, 0x1F, 0x22));

        RockerOn.Background = active ? accent : WpfMedia.Brushes.Transparent;
        RockerOnText.Foreground = active ? dark : muted;
        RockerOff.Background = active ? WpfMedia.Brushes.Transparent : (WpfMedia.Brush)FindResource("Glass2");
        RockerOffText.Foreground = active ? muted : (WpfMedia.Brush)FindResource("Text");
        SystemStateText.Foreground = running ? accent : busy ? (WpfMedia.Brush)FindResource("Soft") : (WpfMedia.Brush)FindResource("Text");

        GlowRocker(running);
    }

    private void GlowRocker(bool on)
    {
        if (!on)
        {
            RockerOn.Effect = null;
            return;
        }

        var glow = new WpfMedia.Effects.DropShadowEffect { Color = AppTheme.Accent, ShadowDepth = 0, BlurRadius = 14, Opacity = 0.25 };
        RockerOn.Effect = glow;

        var pulse = new WpfAnimation.DoubleAnimation(0.25, 0.95, new Wpf.Duration(TimeSpan.FromSeconds(1.2)))
        {
            AutoReverse = true,
            RepeatBehavior = WpfAnimation.RepeatBehavior.Forever,
            EasingFunction = new WpfAnimation.SineEase { EasingMode = WpfAnimation.EasingMode.EaseInOut }
        };

        glow.BeginAnimation(WpfMedia.Effects.DropShadowEffect.OpacityProperty, pulse);
    }
}
