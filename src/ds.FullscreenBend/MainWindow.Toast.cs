// Floating elements over the main window. Toasts: each status message falls in from the top below the tabs, springs
// back briefly, stays a few seconds (longer for long texts) and leaves upwards; a round symbol before the text shows its
// kind ("i" hint, "✓" done, "!" warning or error); a new message replaces the current one at once; clicks go through.
// Changes bar: a floating capsule at the bottom centre with "Verwerfen" and "OK", shown only while something has changed.
// Depends on: MainWindow.xaml (Toast, ToastIcon, ToastIconText, ToastText, ChangesBar), AppTheme.

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal enum ToastKind
{
    Info,

    Done,

    Warning
}

internal partial class MainWindow
{
    private void ShowToast(string message, ToastKind kind = ToastKind.Info)
    {
        if (message.Length == 0)
            return;

        var (symbol, color) = kind switch
        {
            ToastKind.Done => ("✓", WpfMedia.Color.FromRgb(0x4A, 0xDE, 0x80)),
            ToastKind.Warning => ("!", WpfMedia.Color.FromRgb(0xFA, 0xCC, 0x15)),
            _ => ("i", AppTheme.Accent)
        };

        ToastText.Text = message;
        ToastIconText.Text = symbol;
        ToastIconText.Foreground = new WpfMedia.SolidColorBrush(color);
        ToastIcon.Background = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x33, color.R, color.G, color.B));

        var stay = TimeSpan.FromSeconds(Math.Min(8, 3 + message.Length / 40.0));
        var fall = TimeSpan.FromMilliseconds(260);
        var settle = TimeSpan.FromMilliseconds(420);
        var leave = TimeSpan.FromMilliseconds(380);
        var easeOut = new WpfAnimation.QuadraticEase { EasingMode = WpfAnimation.EasingMode.EaseOut };
        var easeIn = new WpfAnimation.QuadraticEase { EasingMode = WpfAnimation.EasingMode.EaseIn };

        var opacity = new WpfAnimation.DoubleAnimationUsingKeyFrames();
        opacity.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(1, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(180)), easeOut));
        opacity.KeyFrames.Add(new WpfAnimation.LinearDoubleKeyFrame(1, WpfAnimation.KeyTime.FromTimeSpan(settle + stay)));
        opacity.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(0, WpfAnimation.KeyTime.FromTimeSpan(settle + stay + leave), easeIn));

        // Falls in from 40 px above, overshoots by 5 px, springs back and settles; leaves upwards.
        var slide = new WpfAnimation.DoubleAnimationUsingKeyFrames();
        slide.KeyFrames.Add(new WpfAnimation.DiscreteDoubleKeyFrame(-40, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.Zero)));
        slide.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(5, WpfAnimation.KeyTime.FromTimeSpan(fall), easeOut));
        slide.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(-2, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(350)), easeOut));
        slide.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(0, WpfAnimation.KeyTime.FromTimeSpan(settle), easeOut));
        slide.KeyFrames.Add(new WpfAnimation.LinearDoubleKeyFrame(0, WpfAnimation.KeyTime.FromTimeSpan(settle + stay)));
        slide.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(-40, WpfAnimation.KeyTime.FromTimeSpan(settle + stay + leave), easeIn));

        Toast.Visibility = Wpf.Visibility.Visible;
        Toast.BeginAnimation(Wpf.UIElement.OpacityProperty, opacity);
        ((WpfMedia.TranslateTransform)Toast.RenderTransform).BeginAnimation(WpfMedia.TranslateTransform.YProperty, slide);
    }

    private void ShowChangesBar(bool show)
    {
        var visible = ChangesBar.Visibility == Wpf.Visibility.Visible;

        if (show == visible)
            return;

        if (!show)
        {
            ChangesBar.BeginAnimation(Wpf.UIElement.OpacityProperty, null);
            ChangesBar.Visibility = Wpf.Visibility.Collapsed;
            return;
        }

        ChangesBar.Visibility = Wpf.Visibility.Visible;
        ChangesBar.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(0, 1, new Wpf.Duration(TimeSpan.FromMilliseconds(180))));
    }
}
