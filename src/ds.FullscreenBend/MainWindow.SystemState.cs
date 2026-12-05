// System bar on the "Operation" tab: a start/stop button centred above the footer with the state and, below it, the
// values. Two looks, chosen in the settings: "Taste" (rounded key on a dark base; running it is green and pressed in)
// and "Leuchtscheibe" (domed disc; running it is green). Stopped: play symbol and only "Gestoppt"; setting up
// ("Initiiert …"): a line runs round the button; running: green with a softly pulsing glow, "Aktiv" and the values.
// Mouse-over lightens the button, pressing shrinks it a little; letting go outside does nothing. A click starts or
// stops. Messages appear as toasts. Without driver the bar does not start: it says "Treiber fehlt" and a large dashed
// card above it asks to install the driver, its button opens the driver card in the settings.
// Depends on: BendController, AppTheme, Texts, Theme.xaml, MainWindow.Toast.cs.

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal enum StartButtonStyle
{
    Key,
    Disc
}

internal partial class MainWindow
{
    private enum PillState { Off, Busy, Active }

    private const double ButtonSize = 46;
    private const double LineSize = 56;
    private const double LineThickness = 2.5;

    private PillState _pill = (PillState)(-1);
    private StartButtonStyle _paintedStyle = (StartButtonStyle)(-1);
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
        var tip = Texts.Get(StartBlocked ? "StatusDriverMissing" : active ? "StopTip" : "StartTip");
        SystemCard.ToolTip = StatusText.Text.Length > 0 ? $"{tip}{Environment.NewLine}{StatusText.Text}" : tip;
        SystemCard.Opacity = StartBlocked ? 0.6 : 1;

        SystemStateText.Foreground = running ? GreenBrush(0xFF, 0.25)
            : busy ? (WpfMedia.Brush)FindResource("Accent")
            : StartBlocked ? new WpfMedia.SolidColorBrush(Red)
            : (WpfMedia.Brush)FindResource("Text");
        PowerIcon.Data = (WpfMedia.Geometry)FindResource(active ? "IconStop" : "IconPlay");

        ShowPillState(running ? PillState.Active : busy ? PillState.Busy : PillState.Off);
        PaintPillButton();
    }

    // The last status message appears as a toast (and stays in the tooltip of the button).
    private void ShowStatus(string message)
    {
        StatusText.Text = message;
        ShowToast(message);
        UpdateSystemState();
    }

    private void ShowDriverSettings()
    {
        SettingsTabButton.IsChecked = true;
        Dispatcher.BeginInvoke(() => DriverTitle.BringIntoView(), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void PaintPillButton()
    {
        var style = ReadStartButton();
        var active = _controller.IsActive;
        var running = _controller.IsRunning;
        var hover = SystemCard.IsMouseOver && !StartBlocked;
        var key = style == StartButtonStyle.Key;

        if (style != _paintedStyle)
        {
            _paintedStyle = style;
            var radius = key ? 12 : ButtonSize / 2;
            PowerKey.CornerRadius = new Wpf.CornerRadius(radius);
            PowerBase.CornerRadius = new Wpf.CornerRadius(radius);
            PowerHalo.CornerRadius = new Wpf.CornerRadius(radius);
            PowerBase.Visibility = key ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
            BusyLine.RadiusX = BusyLine.RadiusY = key ? radius + 5 : LineSize / 2;
            _pill = (PillState)(-1);
            ShowPillState(running ? PillState.Active : active ? PillState.Busy : PillState.Off);
        }

        WpfMedia.Brush icon;

        if (running)
        {
            PowerKey.Background = key
                ? Vertical(Lighten(0x2B, 0xD0, 0x6A, hover ? 0.15 : 0), Lighten(0x1C, 0x9A, 0x4C, hover ? 0.15 : 0))
                : Dome(Lighten(0x4A, 0xDE, 0x80, hover ? 0.2 : 0), Lighten(0x16, 0xA3, 0x4A, hover ? 0.15 : 0));
            PowerKey.BorderBrush = key ? new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x4A, 0xDE, 0x80)) : WpfMedia.Brushes.Transparent;
            icon = WpfMedia.Brushes.White;
        }
        else if (active)
        {
            PowerKey.Background = key
                ? Vertical(WpfMedia.Color.FromRgb(0x3E, 0x40, 0x46), WpfMedia.Color.FromRgb(0x2C, 0x2E, 0x33))
                : Dome(WpfMedia.Color.FromRgb(0xFD, 0xBA, 0x74), WpfMedia.Color.FromRgb(0xEA, 0x58, 0x0C));
            PowerKey.BorderBrush = key ? (WpfMedia.Brush)FindResource("Accent") : WpfMedia.Brushes.Transparent;
            icon = key ? (WpfMedia.Brush)FindResource("Accent") : WpfMedia.Brushes.White;
        }
        else if (StartBlocked)
        {
            PowerKey.Background = key
                ? Vertical(WpfMedia.Color.FromRgb(0x3E, 0x40, 0x46), WpfMedia.Color.FromRgb(0x2C, 0x2E, 0x33))
                : new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x3A, 0x2A, 0x2A));
            PowerKey.BorderBrush = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x80, Red.R, Red.G, Red.B));
            icon = new WpfMedia.SolidColorBrush(Red);
        }
        else
        {
            PowerKey.Background = key
                ? Vertical(WpfMedia.Color.FromRgb(0x3E, 0x40, 0x46), WpfMedia.Color.FromRgb(0x2C, 0x2E, 0x33))
                : Dome(WpfMedia.Color.FromRgb(0x4A, 0x4C, 0x52), WpfMedia.Color.FromRgb(0x2B, 0x2D, 0x31));
            PowerKey.BorderBrush = hover ? AccentBrush(0xC0) : key ? (WpfMedia.Brush)FindResource("Edge2") : WpfMedia.Brushes.Transparent;
            icon = hover ? (WpfMedia.Brush)FindResource("Accent") : (WpfMedia.Brush)FindResource("Text");
        }

        PowerIcon.Fill = icon;
        PowerKey.BorderThickness = new Wpf.Thickness(key || StartBlocked || (hover && !active) ? 1 : 0);

        // The key stands on its base when stopped and is pressed in while running.
        var sink = (WpfMedia.TranslateTransform)PowerKey.RenderTransform;
        sink.Y = key && running ? 2 : 0;
    }

    private static WpfMedia.Brush Vertical(WpfMedia.Color top, WpfMedia.Color bottom)
    {
        return new WpfMedia.LinearGradientBrush(top, bottom, 90);
    }

    private static WpfMedia.Brush Dome(WpfMedia.Color light, WpfMedia.Color dark)
    {
        return new WpfMedia.RadialGradientBrush(light, dark)
        {
            GradientOrigin = new Wpf.Point(0.5, 0.3),
            Center = new Wpf.Point(0.5, 0.35),
            RadiusX = 0.7,
            RadiusY = 0.7
        };
    }

    private static WpfMedia.Color Lighten(byte r, byte g, byte b, double amount)
    {
        byte Mix(byte channel) => (byte)(channel + (255 - channel) * amount);
        return WpfMedia.Color.FromRgb(Mix(r), Mix(g), Mix(b));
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

        BusyLine.BeginAnimation(System.Windows.Shapes.Shape.StrokeDashOffsetProperty, null);
        BusyLine.Visibility = state == PillState.Busy ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;

        if (state == PillState.Busy)
        {
            // A short line runs round the button: dash = a fifth of the outline, measured in stroke widths.
            var radius = BusyLine.RadiusX;
            var outline = (4 * (LineSize - 2 * radius) + 2 * Math.PI * radius) / LineThickness;
            BusyLine.StrokeDashArray = new WpfMedia.DoubleCollection { outline * 0.2, outline * 0.8 };
            BusyLine.BeginAnimation(System.Windows.Shapes.Shape.StrokeDashOffsetProperty, new WpfAnimation.DoubleAnimation(outline, 0, new Wpf.Duration(TimeSpan.FromSeconds(1.4)))
            {
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever
            });
        }

        PowerHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, null);
        PowerHalo.Opacity = 0;

        if (state == PillState.Active)
        {
            PowerHalo.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(0.35, 0.85, new Wpf.Duration(TimeSpan.FromSeconds(1.4)))
            {
                AutoReverse = true,
                RepeatBehavior = WpfAnimation.RepeatBehavior.Forever,
                EasingFunction = new WpfAnimation.SineEase { EasingMode = WpfAnimation.EasingMode.EaseInOut }
            });
        }
    }
}
