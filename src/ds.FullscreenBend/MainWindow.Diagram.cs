// Monitor picture on the "Operation" tab: the real displays, the virtual display where it will sit (chosen side,
// outside all real displays) and the mirrored area with the splitter on the main display, scaled to the canvas.
// Drawn in the accent colour.
// Depends on: DisplayLayout, VirtualDisplay, AppTheme, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private void DrawDiagram(BendConfig config, Size virtualSize)
    {
        Diagram.Children.Clear();

        var width = Diagram.ActualWidth > 0 ? Diagram.ActualWidth : 560;
        var height = Diagram.ActualHeight > 0 ? Diagram.ActualHeight : 128;

        var physical = DisplayLayout.GetPhysicalBounds();
        var band = DisplayLayout.GetBand(physical, config.TaskbarOverlap);
        var deviceName = VirtualDisplay.FindDeviceName();
        var screens = DisplayLayout.GetRealScreens(physical, deviceName);
        var target = DisplayLayout.GetVirtualTarget(physical, virtualSize, deviceName, config.MirrorOnLeft);

        var all = screens.Append(target).ToList();
        var left = all.Min(r => r.Left);
        var top = all.Min(r => r.Top);
        var right = all.Max(r => r.Right);
        var bottom = all.Max(r => r.Bottom);

        var scale = Math.Min(width / Math.Max(1, right - left), height / Math.Max(1, bottom - top));
        var offsetX = (width - (right - left) * scale) / 2;

        double X(int value) => offsetX + (value - left) * scale;
        double Y(int value) => (value - top) * scale;

        var number = 1;

        foreach (var screen in screens.OrderBy(r => r == physical ? 0 : 1))
        {
            var label = screen == physical ? "1 · " + (physical.Width >= 3840 ? "4K" : $"{physical.Width}") : (++number).ToString();
            var box = AddMonitor(X(screen.Left), Y(screen.Top), screen.Width * scale, screen.Height * scale, label, false);

            if (screen != physical)
                continue;

            var areaWidth = virtualSize.Width * scale;
            var areaLeft = config.MirrorOnLeft ? 0 : box.Width - areaWidth;
            var areaTop = (band.Top - physical.Top) * scale;
            var areaHeight = band.Height * scale;

            AddArea(box, areaLeft, areaTop, areaWidth, areaHeight, config.MirrorOnLeft, $"{config.Percent} %");

            if (!config.TaskbarOverlap && areaTop + areaHeight < box.Height - 1)
                AddRect(box, 0, box.Height - 5, box.Width, 5, Brush("#33FFFFFF"));
        }

        AddMonitor(X(target.Left), Y(target.Top), target.Width * scale, target.Height * scale, $"{number + 1} · {Texts.Get("MonitorVirtual")}", true);
    }

    private WpfControls.Canvas AddMonitor(double x, double y, double width, double height, string label, bool isVirtual)
    {
        var inner = new WpfControls.Canvas { Width = Math.Max(1, width - 4), Height = Math.Max(1, height - 4), ClipToBounds = true };

        var border = new WpfControls.Border
        {
            Width = Math.Max(4, width),
            Height = Math.Max(4, height),
            CornerRadius = new Wpf.CornerRadius(3),
            BorderThickness = new Wpf.Thickness(2),
            BorderBrush = isVirtual ? Accent() : Brush("#40FFFFFF"),
            Background = isVirtual ? Accent(0x1A) : Brush("#33000000"),
            Child = inner
        };

        if (isVirtual)
        {
            var dash = new WpfShapes.Rectangle
            {
                Width = Math.Max(4, width),
                Height = Math.Max(4, height),
                RadiusX = 3,
                RadiusY = 3,
                Stroke = Accent(),
                StrokeThickness = 2,
                StrokeDashArray = [3, 2]
            };

            border.BorderBrush = WpfMedia.Brushes.Transparent;
            WpfControls.Canvas.SetLeft(dash, x);
            WpfControls.Canvas.SetTop(dash, y);
            Diagram.Children.Add(dash);
        }

        WpfControls.Canvas.SetLeft(border, x);
        WpfControls.Canvas.SetTop(border, y);
        Diagram.Children.Add(border);

        var text = new WpfControls.TextBlock
        {
            Text = label,
            FontSize = 11,
            Foreground = isVirtual ? Accent(0xFF, 0.45) : Brush("#929CA8"),
            FontWeight = Wpf.FontWeights.SemiBold
        };

        WpfControls.Canvas.SetLeft(text, x + 6);
        WpfControls.Canvas.SetTop(text, y + height - 20);
        WpfControls.Panel.SetZIndex(text, 10);
        Diagram.Children.Add(text);

        return inner;
    }

    private static void AddArea(WpfControls.Canvas box, double left, double top, double width, double height, bool mirrorOnLeft, string label)
    {
        var hatch = new WpfMedia.DrawingBrush
        {
            TileMode = WpfMedia.TileMode.Tile,
            Viewport = new Wpf.Rect(0, 0, 10, 10),
            ViewportUnits = WpfMedia.BrushMappingMode.Absolute,
            Transform = new WpfMedia.RotateTransform(45)
        };

        var group = new WpfMedia.DrawingGroup();
        group.Children.Add(new WpfMedia.GeometryDrawing(Accent(0x33), null, new WpfMedia.RectangleGeometry(new Wpf.Rect(0, 0, 10, 10))));
        group.Children.Add(new WpfMedia.GeometryDrawing(Accent(0x55), null, new WpfMedia.RectangleGeometry(new Wpf.Rect(0, 0, 5, 10))));
        hatch.Drawing = group;

        AddRect(box, left, top, width, height, hatch);

        var gripX = mirrorOnLeft ? left + width - 2 : left - 2;
        AddRect(box, gripX, top, 4, height, Accent(0xFF, 0.25));
        AddRect(box, gripX - 4, top + height * 0.4, 12, Math.Min(22, height * 0.25), Accent(), 3);

        var text = new WpfControls.TextBlock { Text = label, FontSize = 11, FontWeight = Wpf.FontWeights.SemiBold, Foreground = Brush("#F4F6F8") };
        WpfControls.Canvas.SetLeft(text, left + 6);
        WpfControls.Canvas.SetTop(text, top + 4);
        box.Children.Add(text);
    }

    private static void AddRect(WpfControls.Canvas canvas, double left, double top, double width, double height, WpfMedia.Brush fill, double radius = 0)
    {
        var rect = new WpfShapes.Rectangle { Width = Math.Max(0, width), Height = Math.Max(0, height), Fill = fill, RadiusX = radius, RadiusY = radius };
        WpfControls.Canvas.SetLeft(rect, left);
        WpfControls.Canvas.SetTop(rect, top);
        canvas.Children.Add(rect);
    }

    private static WpfMedia.SolidColorBrush Accent(byte alpha = 0xFF, double lighten = 0)
    {
        var color = AppTheme.Mix(AppTheme.Accent, WpfMedia.Colors.White, lighten);
        return new WpfMedia.SolidColorBrush(AppTheme.WithAlpha(color, alpha));
    }

    private static WpfMedia.SolidColorBrush Brush(string color)
    {
        return new WpfMedia.SolidColorBrush((WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString(color));
    }
}
