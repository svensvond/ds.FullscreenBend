// Frame for the small dialogs (info, changelog, window title): borderless glass window in the main window's theme with a
// header (title, ✕), dragged at the header, closed with ✕ or Esc.
// Fades and zooms in slightly on opening, fades out on closing.
// Depends on: WindowBackdrop, Theme.xaml (through the owner's resources), AppTheme brushes (application resources).

using System.Windows.Shell;
using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal static class DialogWindow
{
    public static Wpf.Window Create(Wpf.Window owner, string title, Wpf.UIElement content, double width, WpfMedia.Brush? stripe = null)
    {
        var window = new Wpf.Window
        {
            Owner = owner,
            Title = title,
            Width = width,
            SizeToContent = Wpf.SizeToContent.Height,
            WindowStyle = Wpf.WindowStyle.None,
            ResizeMode = Wpf.ResizeMode.NoResize,
            ShowInTaskbar = false,
            WindowStartupLocation = Wpf.WindowStartupLocation.CenterOwner,
            FontFamily = owner.FontFamily,
            FontSize = 13.5,
            UseLayoutRounding = true
        };

        window.Resources.MergedDictionaries.Add(owner.Resources);
        window.SetResourceReference(Wpf.Window.BackgroundProperty, "BaseTile");
        window.SetResourceReference(Wpf.Window.ForegroundProperty, "Text");
        WindowChrome.SetWindowChrome(window, new WindowChrome { CaptionHeight = 48, ResizeBorderThickness = new Wpf.Thickness(0), GlassFrameThickness = new Wpf.Thickness(0), CornerRadius = new Wpf.CornerRadius(0) });

        var close = new WpfControls.Button { Style = (Wpf.Style)owner.FindResource("CloseChromeButton") };
        close.Content = new WpfShapes.Path { Style = (Wpf.Style)owner.FindResource("SmallGlyph"), Data = (WpfMedia.Geometry)owner.FindResource("IconX") };
        WindowChrome.SetIsHitTestVisibleInChrome(close, true);
        close.Click += (_, _) => window.Close();

        var header = new WpfControls.DockPanel { Height = 48, Margin = new Wpf.Thickness(22, 0, 8, 0) };
        WpfControls.DockPanel.SetDock(close, WpfControls.Dock.Right);
        header.Children.Add(close);
        header.Children.Add(new WpfControls.TextBlock
        {
            Text = title.ToUpperInvariant(),
            FontWeight = Wpf.FontWeights.Bold,
            FontSize = 12,
            Foreground = (WpfMedia.Brush)owner.FindResource("Muted"),
            VerticalAlignment = Wpf.VerticalAlignment.Center
        });

        var root = new WpfControls.DockPanel();

        if (stripe != null)
        {
            var bar = new WpfControls.Border { Height = 3, Background = stripe };
            WpfControls.DockPanel.SetDock(bar, WpfControls.Dock.Top);
            root.Children.Add(bar);
        }

        WpfControls.DockPanel.SetDock(header, WpfControls.Dock.Top);
        root.Children.Add(header);
        root.Children.Add(content);

        var frame = new WpfControls.Border { BorderBrush = (WpfMedia.Brush)owner.FindResource("Edge2"), BorderThickness = new Wpf.Thickness(1), Child = root };
        frame.SetResourceReference(WpfControls.Border.BackgroundProperty, "Bg");

        window.Content = frame;
        window.SourceInitialized += (_, _) => WindowBackdrop.Enable(window);
        window.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Wpf.Input.Key.Escape)
                window.Close();
        };

        Animate(window, frame);
        return window;
    }

    private static void Animate(Wpf.Window window, Wpf.FrameworkElement frame)
    {
        var scale = new WpfMedia.ScaleTransform(0.96, 0.96);
        frame.RenderTransformOrigin = new Wpf.Point(0.5, 0.5);
        frame.RenderTransform = scale;
        frame.Opacity = 0;

        window.ContentRendered += (_, _) =>
        {
            var ease = new WpfAnimation.CubicEase { EasingMode = WpfAnimation.EasingMode.EaseOut };
            var grow = new WpfAnimation.DoubleAnimation(1, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease };
            frame.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(1, TimeSpan.FromMilliseconds(160)));
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, grow);
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, grow);
        };

        var closing = false;
        window.Closing += (_, e) =>
        {
            if (closing)
                return;

            closing = true;
            e.Cancel = true;

            var fade = new WpfAnimation.DoubleAnimation(0, TimeSpan.FromMilliseconds(120));
            fade.Completed += (_, _) => window.Dispatcher.BeginInvoke(new Action(window.Close));
            frame.BeginAnimation(Wpf.UIElement.OpacityProperty, fade);

            var shrink = new WpfAnimation.DoubleAnimation(0.97, TimeSpan.FromMilliseconds(120));
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, shrink);
            scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, shrink);
        };
    }
}
