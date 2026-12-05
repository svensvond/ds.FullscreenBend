// System bar on the "Operation" tab: a floating pill centred above the footer with a round button, "Aktiv"/"Gestoppt"
// and the mode. Stopped: a play symbol and only the mode ("Fenster" / "Streifen rechts 27 %"); running: a stop symbol
// that breathes slowly and the values with the pixel size; while it is set up, the ring around the button fills again
// and again. No glow. Mouse-over gives the button a light orange background, an orange border and symbol; pressing
// shrinks the pill a little and sinks the symbol in; letting go outside does nothing. A click starts or stops. The last
// status message is shown in its
// tooltip for now. Without driver the bar does not start: it says "Treiber fehlt" and a large dashed card above it asks
// to install the driver, its button opens the driver card in the settings. In window mode no word "Fenster" is shown.
// The header shows the same state with a dot (green running, accent setting up, red without driver, grey stopped).
// Depends on: BendController, AppTheme, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private enum PillState { Off, Busy, Active }

    private PillState _pill = (PillState)(-1);
    private bool _pillPressed;

    private bool StartBlocked => !_controller.IsActive && _controller.GetDriverState() == ds.FullscreenBend.DriverState.Missing;

    private void WireSystemState()
    {
        SystemCard.MouseEnter += (_, _) => PaintPillButton();
        SystemCard.MouseLeave += (_, _) => PaintPillButton();

        SystemCard.MouseLeftButtonDown += (_, _) =>
        {
            if (!StartBlocked)
                PressPill(true);
        };

        SystemCard.MouseLeftButtonUp += async (_, e) =>
        {
            var position = e.GetPosition(SystemCard);
            var inside = position.X >= 0 && position.Y >= 0 && position.X <= SystemCard.ActualWidth && position.Y <= SystemCard.ActualHeight;
            var pressed = _pillPressed;
            PressPill(false);
            PaintPillButton();

            if (pressed && inside && !StartBlocked)
                await StartStopAsync();
        };
    }

    private void UpdateSystemState()
    {
        var active = _controller.IsActive;
        var running = _controller.IsRunning;
        var busy = active && !running;
        var config = active ? _controller.Config : ReadConfig();
        var side = Texts.Get(config.MirrorOnLeft ? "Left" : "Right");

        string values;

        if (running)
        {
            var size = _controller.GetVirtualSize(config);
            values = config.Floating
                ? Texts.Get("SystemWindow", size.Width, size.Height)
                : Texts.Get("SystemStrip", config.Percent, side, size.Width, size.Height);
        }
        else
        {
            values = config.Floating ? "" : Texts.Get("SystemStripMode", config.Percent, side);
        }

        SystemStateText.Text = Texts.Get(running ? "SystemActive" : busy ? "SystemBusy" : StartBlocked ? "SystemDriverMissing" : "SystemStopped");
        HeaderStateText.Text = SystemStateText.Text;
        HeaderStateDot.Fill = (WpfMedia.Brush)FindResource(running ? "Accent2" : busy ? "Accent" : StartBlocked ? "Red" : "Muted");
        SystemStateText.Margin = new Wpf.Thickness(0, 0, values.Length > 0 ? 12 : 0, 0);
        SystemDetailText.Text = values;
        SystemDetailText.Visibility = values.Length > 0 ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        DriverCard.Visibility = StartBlocked ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        var tip = Texts.Get(StartBlocked ? "StatusDriverMissing" : active ? "StopTip" : "StartTip");
        SystemCard.ToolTip = StatusText.Text.Length > 0 ? $"{tip}{Environment.NewLine}{StatusText.Text}" : tip;
        SystemCard.Opacity = StartBlocked ? 0.6 : 1;

        SystemCard.BorderBrush = active ? AccentBrush(0x80) : (WpfMedia.Brush)FindResource("Edge");
        SystemStateText.Foreground = running ? (WpfMedia.Brush)FindResource("Accent") : busy ? (WpfMedia.Brush)FindResource("Soft") : (WpfMedia.Brush)FindResource("Text");
        PowerIcon.Data = (WpfMedia.Geometry)FindResource(active ? "IconStop" : "IconPlay");

        ShowPillState(running ? PillState.Active : busy ? PillState.Busy : PillState.Off);
        PaintPillButton();
    }

    private void ShowDriverSettings()
    {
        SettingsTabButton.IsChecked = true;
        Dispatcher.BeginInvoke(() => DriverTitle.BringIntoView(), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void PaintPillButton()
    {
        var active = _controller.IsActive;
        var hover = SystemCard.IsMouseOver && !StartBlocked;

        if (active)
        {
            PowerRing.BorderBrush = hover ? AccentBrush(0xFF, 0.35) : (WpfMedia.Brush)FindResource("Accent");
            PowerRing.Background = AccentBrush(hover ? (byte)0x4D : (byte)0x26);
            PowerIcon.Fill = hover ? AccentBrush(0xFF, 0.45) : (WpfMedia.Brush)FindResource("Accent");
        }
        else
        {
            PowerRing.BorderBrush = hover ? AccentBrush(0x8C) : (WpfMedia.Brush)FindResource("Edge2");
            PowerRing.Background = hover ? AccentBrush(0x2E) : WpfMedia.Brushes.Transparent;
            PowerIcon.Fill = hover ? (WpfMedia.Brush)FindResource("Accent") : (WpfMedia.Brush)FindResource("Text");
        }
    }

    private static WpfMedia.SolidColorBrush AccentBrush(byte alpha, double lighten = 0)
    {
        var accent = AppTheme.Accent;
        byte Mix(byte channel) => (byte)(channel + (255 - channel) * lighten);
        return new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(alpha, Mix(accent.R), Mix(accent.G), Mix(accent.B)));
    }

    private void PressPill(bool pressed)
    {
        if (pressed == _pillPressed)
            return;

        _pillPressed = pressed;

        if (pressed)
            SystemCard.CaptureMouse();
        else if (SystemCard.IsMouseCaptured)
            SystemCard.ReleaseMouseCapture();

        var card = (WpfMedia.ScaleTransform)SystemCard.RenderTransform;
        var sink = (WpfMedia.TranslateTransform)((WpfMedia.TransformGroup)PowerIcon.RenderTransform).Children[1];
        var duration = new Wpf.Duration(TimeSpan.FromMilliseconds(pressed ? 70 : 140));

        card.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.96 : 1, duration));
        card.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.96 : 1, duration));
        sink.BeginAnimation(WpfMedia.TranslateTransform.YProperty, new WpfAnimation.DoubleAnimation(pressed ? 1 : 0, duration));
        Squeeze(pressed);
    }

    // The symbol shrinks while pressed; while running it breathes instead (the press only adds the sinking).
    private void Squeeze(bool pressed)
    {
        if (_pill == PillState.Active)
            return;

        var scale = (WpfMedia.ScaleTransform)((WpfMedia.TransformGroup)PowerIcon.RenderTransform).Children[0];
        var duration = new Wpf.Duration(TimeSpan.FromMilliseconds(pressed ? 70 : 140));

        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.85 : 1, duration));
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.85 : 1, duration));
    }

    private void ShowPillState(PillState state)
    {
        if (state == _pill)
            return;

        _pill = state;
        var scale = (WpfMedia.ScaleTransform)((WpfMedia.TransformGroup)PowerIcon.RenderTransform).Children[0];

        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, null);
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, null);
        BusyArc.BeginAnimation(System.Windows.Shapes.Shape.StrokeDashOffsetProperty, null);
        BusyArc.Visibility = state == PillState.Busy ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;

        if (state == PillState.Busy)
        {
            BusyArc.BeginAnimation(System.Windows.Shapes.Shape.StrokeDashOffsetProperty, new WpfAnimation.DoubleAnimation(42.2, 0, new Wpf.Duration(TimeSpan.FromSeconds(1.6)))
            {
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever
            });
        }

        if (state == PillState.Active)
        {
            var breathe = new WpfAnimation.DoubleAnimation(0.75, 1, new Wpf.Duration(TimeSpan.FromSeconds(1)))
            {
                AutoReverse = true,
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever,
                EasingFunction = new WpfAnimation.SineEase { EasingMode = WpfAnimation.EasingMode.EaseInOut }
            };

            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, breathe);
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, breathe);
        }
    }
}
