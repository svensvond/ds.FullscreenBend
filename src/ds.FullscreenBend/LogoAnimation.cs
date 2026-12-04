// Wiggle of the program logo: grows and turns shortly. Plays on mouse-over (grown while the mouse stays) and once on
// opening (main window shown, info dialog opened).
// Depends on: nothing.

using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal static class LogoAnimation
{
    private const double HoverScale = 1.18;

    private const double OpenScale = 1.12;

    public static void Attach(Wpf.FrameworkElement logo)
    {
        Prepare(logo);

        logo.MouseEnter += (_, _) => Wiggle(logo, HoverScale, false);
        logo.MouseLeave += (_, _) => Scale(logo, 1, TimeSpan.FromMilliseconds(180));
    }

    public static void PlayOnce(Wpf.FrameworkElement logo)
    {
        Prepare(logo);
        Wiggle(logo, OpenScale, !logo.IsMouseOver);
    }

    private static void Prepare(Wpf.FrameworkElement logo)
    {
        if (logo.RenderTransform is WpfMedia.TransformGroup { Children.Count: 2 })
            return;

        logo.RenderTransformOrigin = new Wpf.Point(0.5, 0.5);
        logo.RenderTransform = new WpfMedia.TransformGroup { Children = { new WpfMedia.ScaleTransform(), new WpfMedia.RotateTransform() } };
    }

    private static void Wiggle(Wpf.FrameworkElement logo, double scale, bool shrinkBack)
    {
        var group = (WpfMedia.TransformGroup)logo.RenderTransform;
        var rotate = (WpfMedia.RotateTransform)group.Children[1];

        var turn = new WpfAnimation.DoubleAnimationUsingKeyFrames();
        turn.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(-12, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(120))));
        turn.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(8, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(260))));
        turn.KeyFrames.Add(new WpfAnimation.EasingDoubleKeyFrame(0, WpfAnimation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(400))));
        rotate.BeginAnimation(WpfMedia.RotateTransform.AngleProperty, turn);

        if (!shrinkBack)
        {
            Scale(logo, scale, TimeSpan.FromMilliseconds(180));
            return;
        }

        var pulse = new WpfAnimation.DoubleAnimation(scale, TimeSpan.FromMilliseconds(200)) { AutoReverse = true };
        var transform = (WpfMedia.ScaleTransform)group.Children[0];
        transform.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, pulse);
        transform.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, pulse);
    }

    private static void Scale(Wpf.FrameworkElement logo, double scale, TimeSpan duration)
    {
        if (logo.RenderTransform is not WpfMedia.TransformGroup { Children: [WpfMedia.ScaleTransform transform, ..] })
            return;

        var animation = new WpfAnimation.DoubleAnimation(scale, duration);
        transform.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, animation);
        transform.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, animation);
    }
}
