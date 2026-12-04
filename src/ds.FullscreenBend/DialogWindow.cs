// Frame for the small dialogs (info, changelog, window title): borderless glass window in the main window's theme with a
// header (title, ✕), dragged at the header, closed with ✕ or Esc.
// Depends on: WindowBackdrop, Theme.xaml (through the owner's resources), AppTheme brushes (application resources).

using System.Windows.Shell;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal static class DialogWindow
{
    public static Wpf.Window Create(Wpf.Window owner, string title, Wpf.UIElement content, double width)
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

        return window;
    }
}
