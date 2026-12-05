// Floating elements over the main window. Toasts: each status message fades in at the top centre, stays a few seconds
// (longer for long texts) and fades out; a new message replaces the current one at once; clicks go through. Changes
// bar: a floating capsule at the bottom centre with "Verwerfen" and "OK", shown only while something has changed.
// Depends on: MainWindow.xaml (Toast, ToastText, ChangesBar).

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private void ShowToast(string message)
    {
        if (message.Length == 0)
            return;

        ToastText.Text = message;

        var stay = TimeSpan.FromSeconds(Math.Min(8, 3 + message.Length / 40.0));
        var fadeIn = TimeSpan.FromMilliseconds(220);
        var fadeOut = TimeSpan.FromMilliseconds(450);
        var ease = new WpfAnimation.QuadraticEase { EasingMode = WpfAnimation.EasingMode.EaseOut };

        var opacity = new WpfAnimation.DoubleAnimationUsingKeyFrames();
        opacity.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(1, WpfAnimation.KeyTime.FromTimeSpan(fadeIn), ease));
        opacity.KeyFrames.Add(new WpfAnimation.LinearDoubleKeyFrame(1, WpfAnimation.KeyTime.FromTimeSpan(fadeIn + stay)));
        opacity.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(0, WpfAnimation.KeyTime.FromTimeSpan(fadeIn + stay + fadeOut), ease));

        var slide = new WpfAnimation.DoubleAnimation(-8, 0, new Wpf.Duration(fadeIn)) { EasingFunction = ease };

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
