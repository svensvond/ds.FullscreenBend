// Dialog "App auswählen" (click on the app in the card "App"): filter field (typing starts at once), below it the groups
// "Zuletzt verschoben" (also apps not open right now, greyed) and "Offene Fenster", each line with icon, program name
// and window title. A line taken saves the app (its program); text typed into the filter and taken with Enter while no
// line is marked saves the text as a title pattern (* = any text). Enter takes, Esc cancels, ↑/↓ mark a line.
// Depends on: DialogWindow, WindowFinder, AppSettings (RecentApp), Texts, Theme.xaml.

using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfInput = System.Windows.Input;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal sealed record AppChoice(TargetKind Kind, string Target, string Name, string Title, string Path);

internal static class AppPickerWindow
{
    private static readonly Dictionary<string, WpfMedia.ImageSource?> Icons = new(StringComparer.OrdinalIgnoreCase);

    public static AppChoice? Show(Wpf.Window owner, IReadOnlyList<RecentApp> recent, BendConfig current)
    {
        var open = WindowFinder.List()
            .Select(window =>
            {
                var (name, path) = WindowFinder.DescribeProgram(window.Handle);
                return new AppChoice(TargetKind.App, window.Process, name.Length > 0 ? name : window.Process, window.Title, path);
            })
            .Where(choice => choice.Target.Length > 0)
            .ToList();

        var recentChoices = recent
            .Select(app => open.FirstOrDefault(o => string.Equals(o.Target, app.Process, StringComparison.OrdinalIgnoreCase))
                ?? new AppChoice(TargetKind.App, app.Process, app.Name, app.Title, app.Path))
            .ToList();

        var openNow = recentChoices.Where(choice => open.Contains(choice)).ToHashSet();
        AppChoice? result = null;

        var input = new WpfControls.TextBox { Padding = new Wpf.Thickness(38, 9, 14, 9), FontSize = 14 };

        if (current.TargetKind == TargetKind.Pattern)
            input.Text = current.Target;

        var searchIcon = new WpfShapes.Path
        {
            Style = (Wpf.Style)owner.FindResource("SmallGlyph"),
            Data = (WpfMedia.Geometry)owner.FindResource("IconSearch"),
            Stroke = (WpfMedia.Brush)owner.FindResource("Muted"),
            HorizontalAlignment = Wpf.HorizontalAlignment.Left,
            Margin = new Wpf.Thickness(14, 0, 0, 0),
            IsHitTestVisible = false
        };

        var inputBox = new WpfControls.Grid();
        inputBox.Children.Add(input);
        inputBox.Children.Add(searchIcon);

        var list = new WpfControls.ListBox
        {
            Height = 340,
            Background = WpfMedia.Brushes.Transparent,
            BorderThickness = new Wpf.Thickness(0),
            Foreground = (WpfMedia.Brush)owner.FindResource("Text")
        };
        WpfControls.ScrollViewer.SetHorizontalScrollBarVisibility(list, WpfControls.ScrollBarVisibility.Disabled);
        list.ItemContainerStyle = CreateItemStyle(owner);

        var listFrame = new WpfControls.Border
        {
            Background = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x48, 0, 0, 0)),
            BorderBrush = (WpfMedia.Brush)owner.FindResource("Edge"),
            BorderThickness = new Wpf.Thickness(1),
            CornerRadius = new Wpf.CornerRadius(16),
            Padding = new Wpf.Thickness(6),
            Margin = new Wpf.Thickness(0, 12, 0, 10),
            Child = list
        };

        var hint = new WpfControls.TextBlock { Text = Texts.Get("PickHint"), Style = (Wpf.Style)owner.FindResource("MutedText"), FontSize = 12, TextWrapping = Wpf.TextWrapping.Wrap };

        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 20) };
        content.Children.Add(inputBox);
        content.Children.Add(listFrame);
        content.Children.Add(hint);

        var window = DialogWindow.Create(owner, Texts.Get("PickTitle"), content, 600);

        bool Matches(AppChoice choice, string filter)
        {
            if (filter.Length == 0)
                return true;

            if (filter.Contains('*'))
                return WindowFinder.MatchesPattern(WindowFinder.ToRegex(filter), choice.Title, choice.Kind == TargetKind.App ? choice.Target : "");

            return choice.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)
                || choice.Title.Contains(filter, StringComparison.OrdinalIgnoreCase)
                || choice.Target.Contains(filter, StringComparison.OrdinalIgnoreCase);
        }

        void Refill()
        {
            var filter = input.Text.Trim();
            list.Items.Clear();

            var recentShown = recentChoices.Where(choice => Matches(choice, filter)).ToList();
            var openShown = open.Where(choice => !recentChoices.Contains(choice) && Matches(choice, filter)).ToList();

            if (recentShown.Count > 0)
            {
                list.Items.Add(CreateHeader(owner, Texts.Get("PickRecent")));

                foreach (var choice in recentShown)
                    list.Items.Add(CreateLine(owner, choice, !openNow.Contains(choice)));
            }

            if (openShown.Count > 0)
            {
                list.Items.Add(CreateHeader(owner, Texts.Get("PickOpen")));

                foreach (var choice in openShown)
                    list.Items.Add(CreateLine(owner, choice, false));
            }

            if (list.Items.Count == 0)
                list.Items.Add(CreateHeader(owner, filter.Length > 0 ? Texts.Get("PickPattern", filter) : Texts.Get("PickEmpty")));

            list.SelectedIndex = -1;
        }

        void Take(AppChoice choice)
        {
            result = choice;
            window.Close();
        }

        void Move(int step)
        {
            var index = list.SelectedIndex;

            do
                index += step;
            while (index >= 0 && index < list.Items.Count && list.Items[index] is WpfControls.ListBoxItem { Tag: null });

            if (index >= 0 && index < list.Items.Count)
            {
                list.SelectedIndex = index;
                list.ScrollIntoView(list.SelectedItem);
            }
        }

        input.TextChanged += (_, _) => Refill();
        input.PreviewKeyDown += (_, e) =>
        {
            if (e.Key is WpfInput.Key.Down or WpfInput.Key.Up)
            {
                Move(e.Key == WpfInput.Key.Down ? 1 : -1);
                e.Handled = true;
            }
            else if (e.Key == WpfInput.Key.Enter)
            {
                if (list.SelectedItem is WpfControls.ListBoxItem { Tag: AppChoice choice })
                    Take(choice);
                else if (input.Text.Trim().Length > 0)
                    Take(new AppChoice(TargetKind.Pattern, input.Text.Trim(), input.Text.Trim(), "", ""));

                e.Handled = true;
            }
        };

        list.PreviewMouseLeftButtonUp += (_, e) =>
        {
            if (e.OriginalSource is Wpf.DependencyObject source && FindItem(source) is { Tag: AppChoice choice })
                Take(choice);
        };

        window.Loaded += (_, _) =>
        {
            input.Focus();
            input.CaretIndex = input.Text.Length;
        };

        Refill();
        window.ShowDialog();
        return result;
    }

    public static WpfMedia.ImageSource? GetIcon(string path)
    {
        if (path.Length == 0)
            return null;

        if (Icons.TryGetValue(path, out var cached))
            return cached;

        WpfMedia.ImageSource? image = null;

        try
        {
            using var icon = System.Drawing.Icon.ExtractAssociatedIcon(path);

            if (icon != null)
            {
                image = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Wpf.Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                image.Freeze();
            }
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
        }

        Icons[path] = image;
        return image;
    }

    private static WpfControls.ListBoxItem? FindItem(Wpf.DependencyObject source)
    {
        while (source != null && source is not WpfControls.ListBoxItem)
            source = WpfMedia.VisualTreeHelper.GetParent(source) ?? Wpf.LogicalTreeHelper.GetParent(source);

        return source as WpfControls.ListBoxItem;
    }

    private static WpfControls.ListBoxItem CreateHeader(Wpf.Window owner, string text)
    {
        return new WpfControls.ListBoxItem
        {
            Content = new WpfControls.TextBlock { Text = text.ToUpperInvariant(), FontSize = 11, FontWeight = Wpf.FontWeights.Bold, Foreground = (WpfMedia.Brush)owner.FindResource("Muted"), Margin = new Wpf.Thickness(0, 6, 0, 2) },
            IsEnabled = false,
            Focusable = false
        };
    }

    private static WpfControls.ListBoxItem CreateLine(Wpf.Window owner, AppChoice choice, bool closed)
    {
        var icon = new WpfControls.Border
        {
            Width = 30,
            Height = 30,
            CornerRadius = new Wpf.CornerRadius(7),
            Background = (WpfMedia.Brush)owner.FindResource("Glass2"),
            Margin = new Wpf.Thickness(0, 0, 12, 0),
            Child = new WpfControls.Image { Source = GetIcon(choice.Path), Width = 20, Height = 20 }
        };

        var texts = new WpfControls.StackPanel { VerticalAlignment = Wpf.VerticalAlignment.Center };
        texts.Children.Add(new WpfControls.TextBlock { Text = choice.Name, FontWeight = Wpf.FontWeights.SemiBold, TextTrimming = Wpf.TextTrimming.CharacterEllipsis });
        texts.Children.Add(new WpfControls.TextBlock
        {
            Text = closed ? Texts.Get("PickClosed", choice.Title) : choice.Title,
            FontSize = 12,
            Foreground = (WpfMedia.Brush)owner.FindResource("Muted"),
            TextTrimming = Wpf.TextTrimming.CharacterEllipsis
        });

        var line = new WpfControls.DockPanel();
        WpfControls.DockPanel.SetDock(icon, WpfControls.Dock.Left);
        line.Children.Add(icon);
        line.Children.Add(texts);

        return new WpfControls.ListBoxItem { Content = line, Tag = choice, Opacity = closed ? 0.55 : 1, ToolTip = choice.Title.Length > 0 ? choice.Title : null };
    }

    private static Wpf.Style CreateItemStyle(Wpf.Window owner)
    {
        var box = new Wpf.FrameworkElementFactory(typeof(WpfControls.Border), "Box");
        box.SetValue(WpfControls.Border.CornerRadiusProperty, new Wpf.CornerRadius(10));
        box.SetValue(WpfControls.Border.PaddingProperty, new Wpf.Thickness(10, 6, 10, 6));
        box.SetValue(WpfControls.Border.BackgroundProperty, WpfMedia.Brushes.Transparent);
        box.AppendChild(new Wpf.FrameworkElementFactory(typeof(WpfControls.ContentPresenter)));

        var template = new WpfControls.ControlTemplate(typeof(WpfControls.ListBoxItem)) { VisualTree = box };

        var hover = new Wpf.MultiTrigger();
        hover.Conditions.Add(new Wpf.Condition(Wpf.UIElement.IsMouseOverProperty, true));
        hover.Conditions.Add(new Wpf.Condition(Wpf.UIElement.IsEnabledProperty, true));
        hover.Setters.Add(new Wpf.Setter(WpfControls.Border.BackgroundProperty, owner.FindResource("Glass2"), "Box"));
        template.Triggers.Add(hover);

        var selected = new Wpf.Trigger { Property = WpfControls.ListBoxItem.IsSelectedProperty, Value = true };
        selected.Setters.Add(new Wpf.Setter(WpfControls.Border.BackgroundProperty, owner.FindResource("AccentSoft"), "Box"));
        template.Triggers.Add(selected);

        var style = new Wpf.Style(typeof(WpfControls.ListBoxItem));
        style.Setters.Add(new Wpf.Setter(WpfControls.Control.TemplateProperty, template));
        style.Setters.Add(new Wpf.Setter(Wpf.FrameworkElement.CursorProperty, WpfInput.Cursors.Hand));
        return style;
    }
}
