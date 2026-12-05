// Menu of the notification area icon, drawn like a Windows 11 menu (dark, rounded, 32 px rows, soft hover) with the
// program header on top (icon, name, state pill, accent stripe). Opens right above the icon (above the taskbar), entries
// with children open a submenu beside them. Closes on a click elsewhere, on Esc or after an entry was chosen.
// Depends on: AppTheme (icon, accent), PressFeedback, TrayIcon (TrayMenu, TrayMenuEntry), Theme.xaml brushes (application resources).

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfEffects = System.Windows.Media.Effects;
using WpfMedia = System.Windows.Media;
using WpfPrimitives = System.Windows.Controls.Primitives;

namespace ds.FullscreenBend;

internal sealed class TrayMenuWindow : Wpf.Window
{
    private const double Shadow = 14;
    private const double Gap = 8;

    private static readonly WpfMedia.Brush Surface = Frozen(WpfMedia.Color.FromRgb(0x2C, 0x2C, 0x2C));
    private static readonly WpfMedia.Brush Border = Frozen(WpfMedia.Color.FromArgb(0x16, 0xFF, 0xFF, 0xFF));
    private static readonly WpfMedia.Brush Hover = Frozen(WpfMedia.Color.FromArgb(0x14, 0xFF, 0xFF, 0xFF));
    private static readonly WpfMedia.Brush ItemText = Frozen(WpfMedia.Color.FromRgb(0xF3, 0xF3, 0xF3));
    private static readonly WpfMedia.Brush Arrow = Frozen(WpfMedia.Color.FromRgb(0x9A, 0x9A, 0x9A));

    private readonly System.Drawing.Point _anchor;
    private bool _closing;

    public TrayMenuWindow(TrayMenu menu, System.Drawing.Point anchor)
    {
        _anchor = anchor;

        WindowStyle = Wpf.WindowStyle.None;
        AllowsTransparency = true;
        Background = WpfMedia.Brushes.Transparent;
        ResizeMode = Wpf.ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        SizeToContent = Wpf.SizeToContent.WidthAndHeight;
        FontFamily = new WpfMedia.FontFamily("Segoe UI");
        FontSize = 13;
        UseLayoutRounding = true;
        Left = -10000;
        Top = -10000;

        Content = CreateFrame(CreateHeader(menu), CreateList(menu.Entries, 256));

        Loaded += (_, _) => PlaceAboveAnchor();
        Deactivated += (_, _) => CloseMenu();
        KeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Escape)
                CloseMenu();
        };
    }

    private void CloseMenu()
    {
        if (_closing)
            return;

        _closing = true;
        Close();
    }


    // --- Placement

    private void PlaceAboveAnchor()
    {
        var source = Wpf.PresentationSource.FromVisual(this);

        if (source?.CompositionTarget == null)
            return;

        var fromDevice = source.CompositionTarget.TransformFromDevice;
        var work = System.Windows.Forms.Screen.FromPoint(_anchor).WorkingArea;
        var anchor = fromDevice.Transform(new Wpf.Point(_anchor.X, _anchor.Y));
        var topLeft = fromDevice.Transform(new Wpf.Point(work.Left, work.Top));
        var bottomRight = fromDevice.Transform(new Wpf.Point(work.Right, work.Bottom));

        var width = ActualWidth - 2 * Shadow;
        var height = ActualHeight - 2 * Shadow;

        var left = Math.Clamp(anchor.X - width + 24, topLeft.X + Gap, bottomRight.X - Gap - width);
        var bottom = anchor.Y >= bottomRight.Y ? bottomRight.Y - Gap : anchor.Y;
        var top = Math.Max(topLeft.Y + Gap, bottom - height);

        Left = left - Shadow;
        Top = top - Shadow;
    }


    // --- Look

    private static Wpf.FrameworkElement CreateFrame(Wpf.UIElement header, Wpf.UIElement list)
    {
        var stripe = new WpfControls.Border
        {
            Height = 2,
            Background = new WpfMedia.LinearGradientBrush(AppTheme.Accent, WpfMedia.Color.FromArgb(0, AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B), 0)
        };

        var panel = new WpfControls.StackPanel();
        panel.Children.Add(header);
        panel.Children.Add(stripe);
        panel.Children.Add(list);

        return CreateSurface(panel);
    }

    private static WpfControls.Border CreateSurface(Wpf.UIElement child)
    {
        return new WpfControls.Border
        {
            Margin = new Wpf.Thickness(Shadow),
            Background = Surface,
            BorderBrush = Border,
            BorderThickness = new Wpf.Thickness(1),
            CornerRadius = new Wpf.CornerRadius(8),
            Effect = new WpfEffects.DropShadowEffect { BlurRadius = 22, ShadowDepth = 4, Direction = 270, Opacity = 0.45, Color = WpfMedia.Colors.Black },
            Child = new WpfControls.Border { CornerRadius = new Wpf.CornerRadius(8), ClipToBounds = true, Child = child }
        };
    }

    private static Wpf.UIElement CreateHeader(TrayMenu menu)
    {
        var grid = new WpfControls.Grid { Margin = new Wpf.Thickness(12, 11, 12, 9) };
        grid.ColumnDefinitions.Add(new WpfControls.ColumnDefinition { Width = Wpf.GridLength.Auto });
        grid.ColumnDefinitions.Add(new WpfControls.ColumnDefinition { Width = new Wpf.GridLength(1, Wpf.GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new WpfControls.ColumnDefinition { Width = Wpf.GridLength.Auto });

        var icon = new WpfControls.Image { Source = AppTheme.CreateIcon(44), Width = 22, Height = 22, Margin = new Wpf.Thickness(0, 0, 9, 0) };

        var name = new WpfControls.TextBlock { VerticalAlignment = Wpf.VerticalAlignment.Center, FontWeight = Wpf.FontWeights.SemiBold, Foreground = ItemText };
        name.Inlines.Add(new Wpf.Documents.Run("ds."));
        name.Inlines.Add(new Wpf.Documents.Run("FullscreenBend") { Foreground = Frozen(AppTheme.Accent) });
        WpfControls.Grid.SetColumn(name, 1);

        var pill = CreatePill(menu.State, menu.Kind);
        WpfControls.Grid.SetColumn(pill, 2);

        grid.Children.Add(icon);
        grid.Children.Add(name);
        grid.Children.Add(pill);
        return grid;
    }

    private static Wpf.FrameworkElement CreatePill(string text, TrayState kind)
    {
        var (fore, back, edge) = kind switch
        {
            TrayState.Running => (WpfMedia.Color.FromRgb(0x4A, 0xDE, 0x80), WpfMedia.Color.FromArgb(0x1F, 0x4A, 0xDE, 0x80), WpfMedia.Color.FromArgb(0x73, 0x4A, 0xDE, 0x80)),
            TrayState.Busy => (AppTheme.Accent, AppTheme.WithAlpha(AppTheme.Accent, 0x29), AppTheme.WithAlpha(AppTheme.Accent, 0x73)),
            _ => (WpfMedia.Color.FromRgb(0x92, 0x9C, 0xA8), WpfMedia.Color.FromArgb(0x10, 0xFF, 0xFF, 0xFF), WpfMedia.Color.FromArgb(0x26, 0xFF, 0xFF, 0xFF))
        };

        return new WpfControls.Border
        {
            Margin = new Wpf.Thickness(12, 0, 0, 0),
            Padding = new Wpf.Thickness(8, 2, 8, 3),
            CornerRadius = new Wpf.CornerRadius(10),
            Background = Frozen(back),
            BorderBrush = Frozen(edge),
            BorderThickness = new Wpf.Thickness(1),
            VerticalAlignment = Wpf.VerticalAlignment.Center,
            Child = new WpfControls.TextBlock { Text = text.ToUpperInvariant(), FontSize = 10.5, FontWeight = Wpf.FontWeights.Bold, Foreground = Frozen(fore) }
        };
    }

    private WpfControls.StackPanel CreateList(IReadOnlyList<TrayMenuEntry> entries, double minWidth)
    {
        var list = new WpfControls.StackPanel { Margin = new Wpf.Thickness(4), MinWidth = minWidth - 8 };

        foreach (var entry in entries)
            list.Children.Add(entry == TrayMenuEntry.Separator ? CreateSeparator() : CreateItem(entry));

        return list;
    }

    private static Wpf.UIElement CreateSeparator()
    {
        return new WpfControls.Border { Height = 1, Background = Hover, Margin = new Wpf.Thickness(0, 4, 0, 4) };
    }

    private Wpf.UIElement CreateItem(TrayMenuEntry entry)
    {
        var grid = new WpfControls.Grid();
        grid.ColumnDefinitions.Add(new WpfControls.ColumnDefinition { Width = new Wpf.GridLength(1, Wpf.GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new WpfControls.ColumnDefinition { Width = Wpf.GridLength.Auto });

        grid.Children.Add(new WpfControls.TextBlock
        {
            Text = entry.Text,
            VerticalAlignment = Wpf.VerticalAlignment.Center,
            Foreground = ItemText,
            FontWeight = entry.Bold ? Wpf.FontWeights.SemiBold : Wpf.FontWeights.Normal
        });

        var item = new WpfControls.Border
        {
            Height = 32,
            Padding = new Wpf.Thickness(12, 0, 10, 0),
            CornerRadius = new Wpf.CornerRadius(4),
            Background = WpfMedia.Brushes.Transparent,
            Child = grid
        };

        item.MouseEnter += (_, _) => item.Background = Hover;
        item.MouseLeave += (_, _) =>
        {
            item.Background = WpfMedia.Brushes.Transparent;
            PressFeedback.Release(item);
        };
        item.MouseLeftButtonDown += (_, _) => PressFeedback.Press(item);

        if (entry.Children is { Count: > 0 } children)
        {
            var arrow = new WpfControls.TextBlock { Text = "›", FontSize = 15, Foreground = Arrow, VerticalAlignment = Wpf.VerticalAlignment.Center, Margin = new Wpf.Thickness(16, 0, 0, 2) };
            WpfControls.Grid.SetColumn(arrow, 1);
            grid.Children.Add(arrow);

            var popup = new WpfPrimitives.Popup
            {
                PlacementTarget = item,
                Placement = WpfPrimitives.PlacementMode.Left,
                HorizontalOffset = Shadow - 2,
                VerticalOffset = -Shadow - 5,
                AllowsTransparency = true,
                StaysOpen = true,
                Child = CreateSurface(CreateList(children, 200))
            };
            grid.Children.Add(popup);

            item.MouseEnter += (_, _) => popup.IsOpen = true;
            item.MouseLeftButtonUp += (_, _) => popup.IsOpen = true;
            MouseMove += (_, e) =>
            {
                if (popup.IsOpen && !item.IsMouseOver && !popup.Child.IsMouseOver)
                    popup.IsOpen = false;
            };
            Closed += (_, _) => popup.IsOpen = false;
        }
        else if (entry.Click is { } click)
        {
            item.MouseLeftButtonUp += (_, _) =>
            {
                CloseMenu();
                click();
            };
        }

        return item;
    }

    private static WpfMedia.SolidColorBrush Frozen(WpfMedia.Color color)
    {
        var brush = new WpfMedia.SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
