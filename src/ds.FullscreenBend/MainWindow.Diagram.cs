// Monitor picture on the "Operation" tab: the real monitors and the virtual one (outside on the chosen side) as monitors
// with frame and stand on a desk edge, each in its real aspect ratio at one common scale, the monitor name in the middle
// ("U32G4U", the virtual one "Virtuell"; smaller or hidden when it does not fit); the virtual monitor orange and dashed, a cable runs from it to the area.
// Strip: drag the white handle = share of the width (arrow keys after a click on it, or the mouse wheel: 1 %); drag the
// area onto a half of any real monitor = that monitor and side. Movable window: the window is drawn where it lies, on
// any real monitor; dragging it sets a new position (it stays inside the monitor and follows the mouse back at once;
// over another monitor it moves there, made smaller if it does not fit); while the movable window runs, the real window
// follows at once. Every change is saved and applied when letting go.
// The real monitors stay put while the share changes.
// Depends on: DisplayLayout, DisplayConfigApi (monitor names), VirtualDisplay, BendController, AppTheme, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfInput = System.Windows.Input;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private const double FrameSide = 5;
    private const double FrameBottom = 9;
    private const double Gap = 10;

    private enum PictureDrag
    {
        None,
        Edge,
        Area,
        Window
    }

    private sealed record PicScreen(string Name, Rectangle Real, Wpf.Rect Inner);

    private readonly List<PicScreen> _picScreens = [];
    private Wpf.Rect _picInner;
    private double _picScale;
    private Wpf.Point _picLast;
    private Wpf.Vector _picGrab;
    private PicScreen? _picHost;
    private Wpf.Rect _picArea;
    private Wpf.Rect _picEdge;
    private double _picScaleX;
    private double _picScaleY;
    private PictureDrag _picDrag;
    private Wpf.Point _picStart;
    private BendConfig _picStartConfig = new();
    private Rectangle _picWindowStart;
    private double _picAreaShift;
    private bool _handleFocus;


    // --- Interaction

    private void WirePicture()
    {
        Diagram.SizeChanged += (_, _) => UpdatePicture();
        Diagram.MouseLeftButtonDown += OnPictureDown;
        Diagram.MouseMove += OnPictureMove;
        Diagram.MouseLeftButtonUp += OnPictureUp;
        Diagram.LostMouseCapture += (_, _) => _picDrag = PictureDrag.None;
        Diagram.MouseWheel += (_, e) =>
        {
            if (_edit.Floating)
                return;

            SetPercent(_edit.Percent + (e.Delta > 0 ? 1 : -1));
            e.Handled = true;
        };
        Diagram.KeyDown += (_, e) =>
        {
            if (!_handleFocus || _edit.Floating || e.Key is not (WpfInput.Key.Left or WpfInput.Key.Right))
                return;

            var grow = (e.Key == WpfInput.Key.Right) == _edit.MirrorOnLeft;
            SetPercent(_edit.Percent + (grow ? 1 : -1));
            e.Handled = true;
        };
    }

    private void OnPictureDown(object sender, WpfInput.MouseButtonEventArgs e)
    {
        var point = e.GetPosition(Diagram);
        _picStart = point;
        _picStartConfig = _edit.Clone();
        _picAreaShift = 0;
        Diagram.Focus();

        var edge = _picEdge;

        if (!edge.IsEmpty)
            edge.Inflate(6, 0);

        if (!_edit.Floating && !edge.IsEmpty && edge.Contains(point))
        {
            _picDrag = PictureDrag.Edge;
            _handleFocus = true;
        }
        else if (_picArea.Contains(point))
        {
            _picDrag = _edit.Floating ? PictureDrag.Window : PictureDrag.Area;
            _handleFocus = false;
            _picWindowStart = CurrentWindowArea();
            _picLast = point;
            _picGrab = (point - _picArea.TopLeft) / Math.Max(_picScale, 1e-6);
            _picHost = ScreenOf(_picWindowStart);
        }
        else
        {
            _handleFocus = false;
            UpdatePicture();
            return;
        }

        Diagram.CaptureMouse();
        UpdatePicture();
        e.Handled = true;
    }

    private void OnPictureMove(object sender, WpfInput.MouseEventArgs e)
    {
        if (_picDrag == PictureDrag.None)
        {
            var hover = e.GetPosition(Diagram);
            var edge = _picEdge;

            if (!edge.IsEmpty)
                edge.Inflate(6, 0);

            Diagram.Cursor = !_edit.Floating && !edge.IsEmpty && edge.Contains(hover) ? WpfInput.Cursors.SizeWE
                : _picArea.Contains(hover) ? WpfInput.Cursors.SizeAll : null;
            return;
        }

        var point = e.GetPosition(Diagram);
        var dx = point.X - _picStart.X;

        switch (_picDrag)
        {
            case PictureDrag.Edge:
                var sign = _picStartConfig.MirrorOnLeft ? 1 : -1;
                SetPercent(_picStartConfig.Percent + (int)Math.Round(sign * dx / Math.Max(1, _picInner.Width) * 100));
                break;

            case PictureDrag.Area:
                _picAreaShift = dx;
                UpdatePicture();
                break;

            case PictureDrag.Window:
                DragWindow(point);
                break;
        }
    }

    private void OnPictureUp(object sender, WpfInput.MouseButtonEventArgs e)
    {
        if (_picDrag == PictureDrag.Area && ColumnAt(e.GetPosition(Diagram).X) is { } target)
        {
            var onLeft = e.GetPosition(Diagram).X < target.Inner.Left + target.Inner.Width / 2;
            var monitor = IsPrimary(target) ? "" : target.Name;

            if (onLeft != _edit.MirrorOnLeft || !string.Equals(monitor, _edit.Monitor, StringComparison.OrdinalIgnoreCase))
            {
                _edit.MirrorOnLeft = onLeft;
                _edit.Monitor = monitor;
            }
        }

        var movedWindow = _picDrag == PictureDrag.Window && MovesLiveWindow;
        _picDrag = PictureDrag.None;
        _picAreaShift = 0;
        Diagram.ReleaseMouseCapture();

        if (movedWindow)
            _controller.MoveFloatingTo(DisplayLayout.GetWindowArea(_edit));

        OnEdited();
    }

    private void SetPercent(int percent)
    {
        percent = Math.Clamp(percent, BendConfig.MinPercent, BendConfig.MaxPercent);

        if (percent == _edit.Percent)
            return;

        _edit.Percent = percent;
        OnEdited();
    }

    private Rectangle CurrentWindowArea()
    {
        return DisplayLayout.GetWindowArea(_edit);
    }

    // Within one monitor the window moves by the mouse's steps and stops at the edges, so it follows back at once; over
    // another monitor it is put under the mouse there (smaller if it does not fit).
    private void DragWindow(Wpf.Point point)
    {
        if (_picScale <= 0 || ColumnAt(point.X) is not { } host)
            return;

        var current = CurrentWindowArea();
        var band = DisplayLayout.GetBand(host.Real);
        var size = DisplayLayout.FitInto(band, _edit.WindowWidth, _edit.WindowHeight);
        double x, y;

        if (_picHost != null && host.Name == _picHost.Name)
        {
            x = current.X + (point.X - _picLast.X) / _picScale;
            y = current.Y + (point.Y - _picLast.Y) / _picScale;
        }
        else
        {
            x = host.Real.Left + (point.X - host.Inner.Left) / _picScale - Math.Min(_picGrab.X, size.Width);
            y = host.Real.Top + (point.Y - host.Inner.Top) / _picScale - Math.Min(_picGrab.Y, size.Height) + FloatingFrameWindow.TitleHeight;
        }

        var left = (int)Math.Round(Math.Clamp(x, band.Left, Math.Max(band.Left, band.Right - size.Width)));
        var top = (int)Math.Round(Math.Clamp(y, band.Top + FloatingFrameWindow.TitleHeight, Math.Max(band.Top + FloatingFrameWindow.TitleHeight, band.Bottom - size.Height)));

        _picLast = point;
        _picHost = host;

        var origin = DisplayLayout.Origin;

        if (left - origin.X == _edit.WindowX && top - origin.Y == _edit.WindowY)
            return;

        DisplayLayout.SetWindowPlace(_edit, new System.Drawing.Point(left, top));

        // The running window only follows; its place is saved when letting go, so it never counts as an unsaved change.
        if (MovesLiveWindow)
        {
            _controller.MoveFloatingLive(DisplayLayout.GetWindowArea(_edit));
            UpdatePicture();
            return;
        }

        OnEdited();
    }

    // While the movable window runs, dragging it in the picture moves the real window at once.
    private bool MovesLiveWindow => _controller.IsRunning && _controller.Config.Floating && _edit.Floating;

    private PicScreen? ColumnAt(double x)
    {
        if (_picScreens.Count == 0)
            return null;

        return _picScreens.FirstOrDefault(screen => x >= screen.Inner.Left - Gap / 2 - FrameSide && x <= screen.Inner.Right + Gap / 2 + FrameSide)
            ?? _picScreens.MinBy(screen => Math.Min(Math.Abs(x - screen.Inner.Left), Math.Abs(x - screen.Inner.Right)));
    }

    private PicScreen? ScreenOf(Rectangle area)
    {
        var host = DisplayLayout.GetHostScreen(area);
        return _picScreens.FirstOrDefault(screen => screen.Real == host) ?? _picScreens.FirstOrDefault(IsPrimary);
    }

    private static bool IsPrimary(PicScreen screen)
    {
        return screen.Real == DisplayLayout.GetPhysicalBounds();
    }


    // --- Drawing

    private void UpdatePicture()
    {
        Diagram.Children.Clear();

        var width = Diagram.ActualWidth > 0 ? Diagram.ActualWidth : 640;
        var height = Diagram.ActualHeight > 0 ? Diagram.ActualHeight : 168;
        var deskTop = height * 0.8;

        AddDesk(width, height, deskTop);

        var primary = DisplayLayout.GetPhysicalBounds();
        var physical = DisplayLayout.GetPhysicalBounds(_edit);
        var band = DisplayLayout.GetBand(physical);
        var hostScreens = DisplayLayout.GetHostScreens().OrderBy(screen => screen.Bounds.Left).ToList();
        var screens = hostScreens.Select(screen => screen.Bounds).ToList();
        var virtualSize = _controller.GetVirtualSize(_edit);
        var maxVirtual = _edit.Floating ? virtualSize.Width : (int)(physical.Width * BendConfig.MaxPercent / 100.0);

        var bottom = deskTop - 8;
        var tallest = Math.Max(screens.Max(r => r.Height), virtualSize.Height);
        var sumWidth = screens.Sum(r => r.Width) + maxVirtual;
        var count = screens.Count + 1;
        var scale = Math.Min((width - 8 - count * 2 * FrameSide - (count - 1) * Gap) / sumWidth, (bottom - 4 - FrameSide - FrameBottom) / tallest);

        var slot = maxVirtual * scale + 2 * FrameSide;
        var realsWidth = screens.Sum(r => r.Width * scale + 2 * FrameSide) + (screens.Count - 1) * Gap;
        var start = (width - (slot + Gap + realsWidth)) / 2;
        var realsLeft = _edit.MirrorOnLeft ? start + slot + Gap : start;

        double Outer(Size size) => size.Width * scale + 2 * FrameSide;

        var x = realsLeft;
        var names = DisplayConfigApi.MonitorNames();
        _picScreens.Clear();

        foreach (var (name, screen) in hostScreens)
        {
            var outer = new Wpf.Rect(x, bottom - (screen.Height * scale + FrameSide + FrameBottom), Outer(screen.Size), screen.Height * scale + FrameSide + FrameBottom);
            var label = names.TryGetValue(name, out var model) ? model : "Monitor";
            AddMonitor(outer, label, false, screen.Width >= 3840 ? "4K" : null);

            var inner = new Wpf.Rect(outer.Left + FrameSide, outer.Top + FrameSide, outer.Width - 2 * FrameSide, outer.Height - FrameSide - FrameBottom);
            _picScreens.Add(new PicScreen(name, screen, inner));
            x += outer.Width + Gap;
        }

        var virtualOuterWidth = Outer(virtualSize);
        var virtualHeight = virtualSize.Height * scale + FrameSide + FrameBottom;
        var virtualLeft = _edit.MirrorOnLeft ? realsLeft - Gap - virtualOuterWidth : x;
        var virtualOuter = new Wpf.Rect(virtualLeft, bottom - virtualHeight, virtualOuterWidth, virtualHeight);
        AddMonitor(virtualOuter, Texts.Get("VirtualName"), true, null);

        _picScale = scale;

        if (_edit.Floating)
        {
            DrawWindowArea();
        }
        else
        {
            var host = _picScreens.FirstOrDefault(screen => screen.Real == physical) ?? _picScreens[0];
            _picInner = host.Inner;
            _picScaleX = _picInner.Width / physical.Width;
            _picScaleY = _picInner.Height / physical.Height;
            DrawStripArea(physical, band);
        }

        AddCable(new Wpf.Point(virtualOuter.Left + virtualOuter.Width / 2, virtualOuter.Bottom), new Wpf.Point(_picArea.Left + _picArea.Width / 2, _picInner.Bottom), deskTop);
    }

    private void DrawStripArea(Rectangle physical, Rectangle band)
    {
        var areaWidth = Math.Round(_picInner.Width * _edit.Percent / 100.0);
        var left = _edit.MirrorOnLeft ? _picInner.Left : _picInner.Right - areaWidth;
        var top = _picInner.Top + (band.Top - physical.Top) * _picScaleY;
        var areaHeight = band.Height * _picScaleY;

        if (_picDrag == PictureDrag.Area)
        {
            var first = _picScreens.Min(screen => screen.Inner.Left);
            var last = _picScreens.Max(screen => screen.Inner.Right);
            left = Math.Clamp(left + _picAreaShift, first, Math.Max(first, last - areaWidth));
            var mouseX = _picStart.X + _picAreaShift;

            if (ColumnAt(mouseX) is { } target)
            {
                var onLeft = mouseX < target.Inner.Left + target.Inner.Width / 2;
                var sameMonitor = target.Inner == _picInner;

                if (!sameMonitor || onLeft != _edit.MirrorOnLeft)
                {
                    var targetBand = DisplayLayout.GetBand(target.Real);
                    var dropWidth = Math.Round(target.Inner.Width * _edit.Percent / 100.0);
                    var dropTop = target.Inner.Top + (targetBand.Top - target.Real.Top) * _picScale;
                    var dropHeight = targetBand.Height * _picScale;
                    var dropLeft = onLeft ? target.Inner.Left : target.Inner.Right - dropWidth;
                    AddShape(new WpfShapes.Rectangle { Width = dropWidth, Height = dropHeight, Stroke = Accent(), StrokeThickness = 2, StrokeDashArray = [3, 2] }, dropLeft, dropTop);
                }
            }
        }

        _picArea = new Wpf.Rect(left, top, areaWidth, areaHeight);
        AddShape(new WpfShapes.Rectangle { Width = areaWidth, Height = areaHeight, Fill = AreaBrush(), Opacity = _controller.IsActive ? 1 : 0.55 }, left, top);
        AddText($"{_edit.Percent} %", left + 6, top + 4, 11, Brush("#FFFFFF"), Wpf.FontWeights.Bold);

        if (_picDrag == PictureDrag.Area)
        {
            _picEdge = Wpf.Rect.Empty;
            return;
        }

        var edgeX = _edit.MirrorOnLeft ? left + areaWidth - 1.5 : left - 1.5;
        _picEdge = new Wpf.Rect(edgeX, top, 3, areaHeight);
        AddShape(new WpfShapes.Rectangle { Width = 3, Height = areaHeight, Fill = WpfMedia.Brushes.White }, edgeX, top);

        var handle = new WpfShapes.Rectangle { Width = 13, Height = 22, RadiusX = 4, RadiusY = 4, Fill = WpfMedia.Brushes.White };

        if (_handleFocus)
        {
            handle.Stroke = Accent();
            handle.StrokeThickness = 2.5;
        }

        AddShape(handle, edgeX - 5, top + (areaHeight - 22) / 2);
    }

    private void DrawWindowArea()
    {
        var area = _controller.IsRunning && _controller.CurrentArea is { } live && _picDrag == PictureDrag.None && _edit.WindowX == _settings.Bend.WindowX && _edit.WindowY == _settings.Bend.WindowY
            ? live
            : CurrentWindowArea();

        var host = (_picDrag == PictureDrag.Window ? _picHost : null) ?? ScreenOf(area) ?? _picScreens[0];
        var physical = host.Real;
        _picInner = host.Inner;
        _picScaleX = _picScale;
        _picScaleY = _picScale;

        var left = _picInner.Left + (area.Left - physical.Left) * _picScaleX;
        var top = _picInner.Top + (area.Top - FloatingFrameWindow.TitleHeight - physical.Top) * _picScaleY;
        var width = area.Width * _picScaleX;
        var height = (area.Height + FloatingFrameWindow.TitleHeight) * _picScaleY;

        _picArea = new Wpf.Rect(left, top, width, height);
        _picEdge = Wpf.Rect.Empty;

        var clip = new WpfControls.Canvas { Width = _picInner.Width, Height = _picInner.Height, ClipToBounds = true };
        var rect = new WpfShapes.Rectangle { Width = width, Height = height, Fill = AreaBrush(), Stroke = WpfMedia.Brushes.White, StrokeThickness = 1, Opacity = _controller.IsActive ? 1 : 0.55 };
        WpfControls.Canvas.SetLeft(rect, left - _picInner.Left);
        WpfControls.Canvas.SetTop(rect, top - _picInner.Top);
        clip.Children.Add(rect);
        AddShape(clip, _picInner.Left, _picInner.Top);
    }

    private void AddDesk(double width, double height, double deskTop)
    {
        var desk = new WpfShapes.Rectangle
        {
            Width = width + 20,
            Height = height - deskTop + 10,
            Fill = new WpfMedia.LinearGradientBrush(WpfMedia.Color.FromRgb(0x3A, 0x32, 0x29), WpfMedia.Color.FromRgb(0x2A, 0x24, 0x1D), 90)
        };

        AddShape(desk, -10, deskTop);
    }

    private void AddMonitor(Wpf.Rect outer, string name, bool isVirtual, string? sub)
    {
        var screen = new WpfMedia.LinearGradientBrush
        {
            StartPoint = new Wpf.Point(0, 0),
            EndPoint = new Wpf.Point(1, 1),
            GradientStops =
            {
                new WpfMedia.GradientStop(isVirtual ? WpfMedia.Color.FromRgb(0x2A, 0x1A, 0x0E) : WpfMedia.Color.FromRgb(0x10, 0x16, 0x1F), 0),
                new WpfMedia.GradientStop(isVirtual ? WpfMedia.Color.FromRgb(0x3B, 0x24, 0x12) : WpfMedia.Color.FromRgb(0x1B, 0x26, 0x35), 0.45),
                new WpfMedia.GradientStop(isVirtual ? WpfMedia.Color.FromRgb(0x2A, 0x1A, 0x0E) : WpfMedia.Color.FromRgb(0x10, 0x16, 0x1F), 0.46)
            }
        };

        var frame = new WpfControls.Border
        {
            Width = outer.Width,
            Height = outer.Height,
            CornerRadius = new Wpf.CornerRadius(6),
            BorderThickness = new Wpf.Thickness(FrameSide, FrameSide, FrameSide, FrameBottom),
            BorderBrush = isVirtual ? WpfMedia.Brushes.Transparent : Brush("#0B0C0E"),
            Background = screen,
            Opacity = isVirtual && !_controller.IsActive ? 0.6 : 1
        };

        AddShape(new WpfShapes.Rectangle { Width = 10, Height = 12, Fill = Brush("#0B0C0E") }, outer.Left + outer.Width / 2 - 5, outer.Bottom);
        AddShape(new WpfShapes.Rectangle { Width = 44, Height = 4, RadiusX = 2, RadiusY = 2, Fill = Brush("#0B0C0E") }, outer.Left + outer.Width / 2 - 22, outer.Bottom + 11);
        AddShape(frame, outer.Left, outer.Top);

        if (isVirtual)
        {
            var dash = new WpfShapes.Rectangle
            {
                Width = outer.Width - 2,
                Height = outer.Height - 2,
                RadiusX = 6,
                RadiusY = 6,
                Stroke = Accent(),
                StrokeThickness = 4,
                StrokeDashArray = [2, 1.2]
            };

            AddShape(dash, outer.Left + 1, outer.Top + 1);
        }

        var innerWidth = outer.Width - 2 * FrameSide;
        var innerHeight = outer.Height - FrameSide - FrameBottom;

        // The name as large as it fits across the screen (at most 24, below 10 it is left out).
        var fontSize = Math.Min(24, (innerWidth - 8) / Math.Max(1, name.Length * 0.62));

        if (fontSize >= 10 && innerHeight >= 30)
        {
            var text = new WpfControls.TextBlock
            {
                Text = name,
                FontSize = fontSize,
                FontWeight = Wpf.FontWeights.Bold,
                Foreground = isVirtual ? Accent() : Brush("#66FFFFFF"),
                Width = innerWidth,
                TextAlignment = Wpf.TextAlignment.Center,
                IsHitTestVisible = false
            };

            WpfControls.Panel.SetZIndex(text, 20);
            AddShape(text, outer.Left + FrameSide, outer.Top + FrameSide + (innerHeight - fontSize * 1.33) / 2);
        }

        if (sub != null)
        {
            var label = AddText(sub, 0, 0, 11, Brush("#7D8794"), Wpf.FontWeights.SemiBold);
            WpfControls.Panel.SetZIndex(label, 20);
            WpfControls.Canvas.SetLeft(label, outer.Right - FrameSide - 22);
            WpfControls.Canvas.SetTop(label, outer.Bottom - FrameBottom - 17);
        }
    }

    private void AddCable(Wpf.Point from, Wpf.Point to, double deskTop)
    {
        var y = Math.Min(Math.Max(from.Y, to.Y) + 22, deskTop + 18);
        var figure = new WpfMedia.PathFigure { StartPoint = new Wpf.Point(from.X, from.Y + 4) };
        figure.Segments.Add(new WpfMedia.BezierSegment(new Wpf.Point(from.X, y), new Wpf.Point(to.X, y), new Wpf.Point(to.X, to.Y + 8), true));
        var geometry = new WpfMedia.PathGeometry([figure]);

        foreach (var (brush, thickness, opacity) in new[] { (Brush("#0B0C0E"), 5.0, 1.0), (Accent(), 1.5, _controller.IsActive ? 0.8 : 0.3) })
        {
            var path = new WpfShapes.Path { Data = geometry, Stroke = brush, StrokeThickness = thickness, Opacity = opacity, StrokeStartLineCap = WpfMedia.PenLineCap.Round, StrokeEndLineCap = WpfMedia.PenLineCap.Round, IsHitTestVisible = false };
            WpfControls.Panel.SetZIndex(path, -1);
            Diagram.Children.Insert(1, path);
        }
    }

    private void AddShape(Wpf.UIElement element, double left, double top)
    {
        WpfControls.Canvas.SetLeft(element, left);
        WpfControls.Canvas.SetTop(element, top);
        Diagram.Children.Add(element);
    }

    private WpfControls.TextBlock AddText(string text, double left, double top, double size, WpfMedia.Brush brush, Wpf.FontWeight weight)
    {
        var block = new WpfControls.TextBlock { Text = text, FontSize = size, Foreground = brush, FontWeight = weight, IsHitTestVisible = false };
        AddShape(block, left, top);
        return block;
    }

    private static WpfMedia.Brush AreaBrush()
    {
        return new WpfMedia.LinearGradientBrush(AppTheme.WithAlpha(AppTheme.Accent, 0xB3), AppTheme.WithAlpha(AppTheme.Accent, 0x73), 45);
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
