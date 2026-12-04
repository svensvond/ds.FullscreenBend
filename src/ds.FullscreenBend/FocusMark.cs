// Keyboard focus mark of the program (all windows): instead of Windows' dotted rectangle, a control focused with the
// keyboard gets a thin rounded edge in the accent colour. Registered once for every control; set when it is loaded.
// Depends on: AppTheme (Accent brush in the application resources).

using System.Windows;
using Control = System.Windows.Controls.Control;
using ControlTemplate = System.Windows.Controls.ControlTemplate;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal static class FocusMark
{
    private static Style? _style;

    public static void Register()
    {
        _style = CreateStyle();
        EventManager.RegisterClassHandler(typeof(Control), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnLoaded));
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is Control control && control.FocusVisualStyle != _style)
            control.FocusVisualStyle = _style;
    }

    private static Style CreateStyle()
    {
        var edge = new FrameworkElementFactory(typeof(WpfShapes.Rectangle));
        edge.SetValue(WpfShapes.Shape.StrokeThicknessProperty, 1.5);
        edge.SetValue(WpfShapes.Rectangle.RadiusXProperty, 6.0);
        edge.SetValue(WpfShapes.Rectangle.RadiusYProperty, 6.0);
        edge.SetValue(FrameworkElement.MarginProperty, new Thickness(-2));
        edge.SetValue(UIElement.SnapsToDevicePixelsProperty, true);
        edge.SetResourceReference(WpfShapes.Shape.StrokeProperty, "Accent");

        var style = new Style(typeof(Control));
        style.Setters.Add(new Setter(Control.TemplateProperty, new ControlTemplate(typeof(Control)) { VisualTree = edge }));
        style.Seal();
        return style;
    }
}
