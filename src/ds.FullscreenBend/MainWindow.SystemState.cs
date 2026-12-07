// System bar on the "Operation" tab: a large ring with the power symbol, centred above the footer bar, the state in
// bold below and the values under it. Stopped: grey ring, only "Gestoppt"; mouse-over turns the ring orange. Setting up
// ("Initiiert …"): an orange line runs round the ring. Running: green ring and symbol with a softly pulsing green
// glow, "Aktiv" and the values. Pressing shrinks the ring a little; letting go outside does nothing. A click starts or
// stops. Messages appear as toasts. Without driver the ring is hidden; in its place a large dashed card "Treiber
// erforderlich" whose button opens the driver card in the settings.
// Depends on: BendController, AppTheme, Texts, Theme.xaml, MainWindow.Toast.cs.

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

        var values = "";

        if (running)
        {
            var size = _controller.GetVirtualSize(config);
            values = config.Floating
                ? Texts.Get("SystemWindow", size.Width, size.Height)
                : Texts.Get("SystemStrip", config.Percent, side, size.Width, size.Height);
        }
        else if (StartBlocked)
        {
            values = Texts.Get("SystemDriverHint");
        }

        SystemStateText.Text = Texts.Get(running ? "SystemActive" : busy ? "SystemBusy" : StartBlocked ? "SystemDriverMissing" : "SystemStopped");
        SystemDetailText.Text = values;
        SystemDetailText.Visibility = values.Length > 0 ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        DriverCard.Visibility = StartBlocked ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        SystemArea.Visibility = StartBlocked ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
        var tip = Texts.Get(StartBlocked ? "StatusDriverMissing" : active ? "StopTip" : "StartTip");
        SystemCard.ToolTip = StatusText.Text.Length > 0 ? $"{tip}{Environment.NewLine}{StatusText.Text}" : tip;
        SystemCard.Opacity = StartBlocked ? 0.6 : 1;

        SystemStateText.Foreground = running ? GreenBrush(0xFF, 0.25)
            : busy ? (WpfMedia.Brush)FindResource("Accent")
            : StartBlocked ? new WpfMedia.SolidColorBrush(Red)
            : (WpfMedia.Brush)FindResource("Text");

        ShowPillState(running ? PillState.Active : busy ? PillState.Busy : PillState.Off);
        PaintPillButton();
    }

    // The last status message appears as a toast (and stays in the tooltip of the button).
    private void ShowStatus(string message, ToastKind kind = ToastKind.Info)
    {
        StatusText.Text = message;
        ShowToast(message, kind);
        UpdateSystemState();
    }

    private void ShowDriverSettings()
    {
        SettingsTabButton.IsChecked = true;
        Dispatcher.BeginInvoke(() => DriverTitle.BringIntoView(), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void PaintPillButton()
    {
        var running = _controller.IsRunning;
        var busy = _controller.IsActive && !running;
        var hover = SystemCard.IsMouseOver && !StartBlocked;
        var face = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x23, 0x24, 0x27));

        if (running)
        {
            PowerRing.Stroke = GreenBrush(0xFF, hover ? 0.3 : 0);
            PowerFace.Fill = new WpfMedia.RadialGradientBrush(WpfMedia.Color.FromArgb(0x40, Green.R, Green.G, Green.B), WpfMedia.Color.FromArgb(0x0C, Green.R, Green.G, Green.B));
            PowerIcon.Stroke = GreenBrush(0xFF, hover ? 0.45 : 0.25);
        }
        else if (busy)
        {
            PowerRing.Stroke = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x3A, 0x3C, 0x42));
            PowerFace.Fill = face;
            PowerIcon.Stroke = (WpfMedia.Brush)FindResource("Accent");
        }
        else if (StartBlocked)
        {
            PowerRing.Stroke = new WpfMedia.SolidColorBrush(Red);
            PowerFace.Fill = face;
            PowerIcon.Stroke = new WpfMedia.SolidColorBrush(Red);
        }
        else
        {
            PowerRing.Stroke = hover ? AccentBrush(0xC0) : (WpfMedia.Brush)FindResource("Edge2");
            PowerFace.Fill = face;
            PowerIcon.Stroke = hover ? (WpfMedia.Brush)FindResource("Accent") : (WpfMedia.Brush)FindResource("Text");
        }
    }

    private static WpfMedia.SolidColorBrush AccentBrush(byte alpha, double lighten = 0)
    {
        var accent = AppTheme.Accent;
        byte Mix(byte channel) => (byte)(channel + (255 - channel) * lighten);
        return new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(alpha, Mix(accent.R), Mix(accent.G), Mix(accent.B)));
    }

    private static readonly WpfMedia.Color Green = WpfMedia.Color.FromRgb(0x22, 0xC5, 0x5E);

    private static readonly WpfMedia.Color Red = WpfMedia.Color.FromRgb(0xEF, 0x44, 0x44);

    private static WpfMedia.SolidColorBrush GreenBrush(byte alpha, double lighten = 0)
    {
        byte Mix(byte channel) => (byte)(channel + (255 - channel) * lighten);
        return new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(alpha, Mix(Green.R), Mix(Green.G), Mix(Green.B)));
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

        var scale = (WpfMedia.ScaleTransform)PowerHost.RenderTransform;
        var duration = new Wpf.Duration(TimeSpan.FromMilliseconds(pressed ? 70 : 140));

        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.92 : 1, duration));
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, new WpfAnimation.DoubleAnimation(pressed ? 0.92 : 1, duration));
    }

    private void ShowPillState(PillState state)
    {
        if (state == _pill)
            return;

        _pill = state;

        var spin = (WpfMedia.RotateTransform)BusyLine.RenderTransform;
        spin.BeginAnimation(WpfMedia.RotateTransform.AngleProperty, null);
        BusyLine.Visibility = state == PillState.Busy ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;

        if (state == PillState.Busy)
        {
            spin.BeginAnimation(WpfMedia.RotateTransform.AngleProperty, new WpfAnimation.DoubleAnimation(0, 360, new Wpf.Duration(TimeSpan.FromSeconds(1.4)))
            {
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever
            });
        }

        PowerHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, null);
        PowerHalo.Opacity = 0;

        if (state == PillState.Active)
        {
            PowerHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(0.25, 0.6, new Wpf.Duration(TimeSpan.FromSeconds(1.4)))
            {
                AutoReverse = true,
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever,
                EasingFunction = new WpfAnimation.SineEase { EasingMode = WpfAnimation.EasingMode.EaseInOut }
            });
        }
    }
}
