// Feedback when pressing any button of the program (all windows): the button sinks in a little (scale 0.95) and a short
// glow ring in the accent colour lights up; on letting go (or leaving it) it springs back and the ring fades out.
// Registered once for every ButtonBase (buttons, toggle and radio buttons, tabs, chips); other elements (tray menu
// entries) call Press/Release themselves. Elements with their own transform or effect only get what is free.
// Depends on: AppTheme (accent colour).

using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;
using MouseEventHandler = System.Windows.Input.MouseEventHandler;
using Point = System.Windows.Point;

namespace ds.FullscreenBend;

internal static class PressFeedback
{
    private const double PressedScale = 0.95;

    private static readonly DependencyProperty ScaleProperty =
        DependencyProperty.RegisterAttached("PressScale", typeof(ScaleTransform), typeof(PressFeedback));

    private static readonly DependencyProperty RingProperty =
        DependencyProperty.RegisterAttached("PressRing", typeof(DropShadowEffect), typeof(PressFeedback));

    public static void Register()
    {
        EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.PreviewMouseLeftButtonDownEvent,
            new MouseButtonEventHandler((sender, _) => Press((FrameworkElement)sender)), true);
        EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.PreviewMouseLeftButtonUpEvent,
            new MouseButtonEventHandler((sender, _) => Release((FrameworkElement)sender)), true);
        EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.MouseLeaveEvent,
            new MouseEventHandler((sender, _) => Release((FrameworkElement)sender)), true);
    }

    public static void Press(FrameworkElement element)
    {
        if (!element.IsEnabled)
            return;

        if (GetScale(element) is { } scale)
        {
            Animate(scale, ScaleTransform.ScaleXProperty, PressedScale, 60);
            Animate(scale, ScaleTransform.ScaleYProperty, PressedScale, 60);
        }

        if (GetRing(element) is { } ring)
            Animate(ring, DropShadowEffect.OpacityProperty, 0.85, 60);
    }

    public static void Release(FrameworkElement element)
    {
        if (element.GetValue(ScaleProperty) is ScaleTransform scale)
        {
            Animate(scale, ScaleTransform.ScaleXProperty, 1, 140);
            Animate(scale, ScaleTransform.ScaleYProperty, 1, 140);
        }

        if (element.GetValue(RingProperty) is DropShadowEffect ring)
            Animate(ring, DropShadowEffect.OpacityProperty, 0, 240);
    }

    private static ScaleTransform? GetScale(FrameworkElement element)
    {
        if (element.GetValue(ScaleProperty) is ScaleTransform own)
            return own;

        if (element.RenderTransform != null && element.RenderTransform != Transform.Identity)
            return null;

        var scale = new ScaleTransform(1, 1);
        element.RenderTransformOrigin = new Point(0.5, 0.5);
        element.RenderTransform = scale;
        element.SetValue(ScaleProperty, scale);
        return scale;
    }

    private static DropShadowEffect? GetRing(FrameworkElement element)
    {
        if (element.GetValue(RingProperty) is DropShadowEffect own)
        {
            own.Color = AppTheme.Accent;
            return own;
        }

        if (element.Effect != null)
            return null;

        var ring = new DropShadowEffect { Color = AppTheme.Accent, ShadowDepth = 0, BlurRadius = 12, Opacity = 0 };
        element.Effect = ring;
        element.SetValue(RingProperty, ring);
        return ring;
    }

    private static void Animate(Animatable target, DependencyProperty property, double to, int milliseconds)
    {
        var animation = new DoubleAnimation(to, TimeSpan.FromMilliseconds(milliseconds))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        target.BeginAnimation(property, animation);
    }
}
