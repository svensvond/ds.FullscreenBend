// Dialog for the window title (click into the field "Window title"): typing starts at once in the input field (* as
// wildcard), the list below shows the open windows filtered by the input with the match highlighted; a click takes a
// title, Enter confirms (the list entry chosen with ↑/↓, else the field text), Esc cancels.
// Depends on: DialogWindow, WindowFinder, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfDocuments = System.Windows.Documents;
using WpfInput = System.Windows.Input;
using WpfMedia = System.Windows.Media;
using WpfShapes = System.Windows.Shapes;

namespace ds.FullscreenBend;

internal static class WindowPickerWindow
{
    public static string? Show(Wpf.Window owner, string currentPattern)
    {
        var windows = WindowFinder.List().Select(w => w.Title).Distinct().ToList();
        string? result = null;

        var input = new WpfControls.TextBox { Text = currentPattern, Padding = new Wpf.Thickness(38, 9, 14, 9), FontSize = 14 };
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
            Height = 300,
            Background = WpfMedia.Brushes.Transparent,
            BorderThickness = new Wpf.Thickness(0),
            Foreground = (WpfMedia.Brush)owner.FindResource("Text")
        };
        WpfControls.ScrollViewer.SetHorizontalScrollBarVisibility(list, WpfControls.ScrollBarVisibility.Disabled);
        list.ItemContainerStyle = CreateItemStyle(owner);

        var empty = new WpfControls.TextBlock
        {
            Text = Texts.Get("PickEmpty"),
            Foreground = (WpfMedia.Brush)owner.FindResource("Muted"),
            HorizontalAlignment = Wpf.HorizontalAlignment.Center,
            VerticalAlignment = Wpf.VerticalAlignment.Center,
            Visibility = Wpf.Visibility.Collapsed
        };

        var listBox = new WpfControls.Grid();
        listBox.Children.Add(list);
        listBox.Children.Add(empty);

        var listFrame = new WpfControls.Border
        {
            Background = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(0x48, 0, 0, 0)),
            BorderBrush = (WpfMedia.Brush)owner.FindResource("Edge"),
            BorderThickness = new Wpf.Thickness(1),
            CornerRadius = new Wpf.CornerRadius(16),
            Padding = new Wpf.Thickness(6),
            Margin = new Wpf.Thickness(0, 12, 0, 10),
            Child = listBox
        };

        var hint = new WpfControls.TextBlock { Text = Texts.Get("PickHint"), Style = (Wpf.Style)owner.FindResource("MutedText"), FontSize = 12 };

        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 20) };
        content.Children.Add(inputBox);
        content.Children.Add(listFrame);
        content.Children.Add(hint);

        var window = DialogWindow.Create(owner, Texts.Get("PickTitle"), content, 560);

        void Refill()
        {
            var filter = input.Text.Trim();
            var regex = filter.Length == 0 ? null : WindowFinder.ToRegex(filter.Contains('*') ? filter : $"*{filter}*");

            list.Items.Clear();

            foreach (var title in windows.Where(t => regex == null || regex.IsMatch(t)))
                list.Items.Add(CreateLine(owner, title, filter));

            empty.Visibility = list.Items.Count == 0 ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
        }

        void Take(string title)
        {
            result = title;
            window.Close();
        }

        input.TextChanged += (_, _) => Refill();
        input.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == WpfInput.Key.Down && list.Items.Count > 0)
            {
                list.SelectedIndex = Math.Min(list.Items.Count - 1, list.SelectedIndex + 1);
                list.ScrollIntoView(list.SelectedItem);
                e.Handled = true;
            }
            else if (e.Key == WpfInput.Key.Up && list.SelectedIndex > 0)
            {
                list.SelectedIndex--;
                list.ScrollIntoView(list.SelectedItem);
                e.Handled = true;
            }
            else if (e.Key == WpfInput.Key.Enter)
            {
                Take(list.SelectedItem is WpfControls.TextBlock line ? (string)line.Tag : input.Text.Trim());
                e.Handled = true;
            }
        };

        list.PreviewMouseLeftButtonUp += (_, _) =>
        {
            if (list.SelectedItem is WpfControls.TextBlock line)
                Take((string)line.Tag);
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

    private static WpfControls.TextBlock CreateLine(Wpf.Window owner, string title, string filter)
    {
        var line = new WpfControls.TextBlock { Tag = title, TextTrimming = Wpf.TextTrimming.CharacterEllipsis };
        var parts = filter.Split('*', StringSplitOptions.RemoveEmptyEntries);
        var accent = (WpfMedia.Brush)owner.FindResource("Accent");
        var position = 0;

        foreach (var part in parts)
        {
            var index = title.IndexOf(part, position, StringComparison.OrdinalIgnoreCase);

            if (index < 0)
                break;

            if (index > position)
                line.Inlines.Add(new WpfDocuments.Run(title[position..index]));

            line.Inlines.Add(new WpfDocuments.Run(title.Substring(index, part.Length)) { Foreground = accent, FontWeight = Wpf.FontWeights.SemiBold });
            position = index + part.Length;
        }

        if (position < title.Length)
            line.Inlines.Add(new WpfDocuments.Run(title[position..]));

        return line;
    }

    private static Wpf.Style CreateItemStyle(Wpf.Window owner)
    {
        var box = new Wpf.FrameworkElementFactory(typeof(WpfControls.Border), "Box");
        box.SetValue(WpfControls.Border.CornerRadiusProperty, new Wpf.CornerRadius(10));
        box.SetValue(WpfControls.Border.PaddingProperty, new Wpf.Thickness(12, 8, 12, 8));
        box.SetValue(WpfControls.Border.BackgroundProperty, WpfMedia.Brushes.Transparent);
        box.AppendChild(new Wpf.FrameworkElementFactory(typeof(WpfControls.ContentPresenter)));

        var template = new WpfControls.ControlTemplate(typeof(WpfControls.ListBoxItem)) { VisualTree = box };

        var hover = new Wpf.Trigger { Property = Wpf.UIElement.IsMouseOverProperty, Value = true };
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
