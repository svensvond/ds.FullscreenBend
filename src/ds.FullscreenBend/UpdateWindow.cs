// Dialog for a newer version: installed and new version, the changes of the new version (from the release, headings in
// the accent colour, scrollable), "Später" and "Jetzt aktualisieren" (filled, Enter); Esc or ✕ closes it.
// Depends on: DialogWindow, UpdateInfo, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal static class UpdateWindow
{
    public static bool Show(Wpf.Window owner, UpdateInfo update, string installed)
    {
        var confirmed = false;

        var intro = new WpfControls.TextBlock
        {
            Text = Texts.Get("UpdateIntro", installed, update.Version),
            TextWrapping = Wpf.TextWrapping.Wrap,
            FontSize = 13.5,
            Margin = new Wpf.Thickness(0, 0, 0, 10)
        };

        var notes = new WpfControls.StackPanel();

        foreach (var raw in update.Notes.Replace("\r", "").Split('\n'))
        {
            var line = raw.Trim();

            if (line.Length == 0)
                continue;

            var heading = line.StartsWith('#');

            notes.Children.Add(new WpfControls.TextBlock
            {
                Text = line.TrimStart('#', ' '),
                TextWrapping = Wpf.TextWrapping.Wrap,
                FontSize = heading ? 12 : 13,
                LineHeight = 19,
                FontWeight = heading ? Wpf.FontWeights.Bold : Wpf.FontWeights.Normal,
                Foreground = (WpfMedia.Brush)owner.FindResource(heading ? "Muted" : "Text"),
                Margin = new Wpf.Thickness(0, heading && notes.Children.Count > 0 ? 10 : 0, 0, 4)
            });
        }

        var scroller = new WpfControls.ScrollViewer
        {
            Content = notes,
            MaxHeight = 320,
            VerticalScrollBarVisibility = WpfControls.ScrollBarVisibility.Auto,
            Padding = new Wpf.Thickness(0, 0, 8, 0),
            Margin = new Wpf.Thickness(0, 0, 0, 20)
        };

        var later = new WpfControls.Button { Content = Texts.Get("UpdateLater"), IsCancel = true, Margin = new Wpf.Thickness(0, 0, 10, 0), MinWidth = 96 };
        var now = new WpfControls.Button { Content = Texts.Get("UpdateNow"), Style = (Wpf.Style)owner.FindResource("FillButton"), IsDefault = true, MinWidth = 96 };

        var buttons = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, HorizontalAlignment = Wpf.HorizontalAlignment.Right };
        buttons.Children.Add(later);
        buttons.Children.Add(now);

        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 20) };
        content.Children.Add(intro);
        content.Children.Add(scroller);
        content.Children.Add(buttons);

        var window = DialogWindow.Create(owner, Texts.Get("UpdateTitle", update.Version), content, 520);

        later.Click += (_, _) => window.Close();
        now.Click += (_, _) =>
        {
            confirmed = true;
            window.Close();
        };
        window.Loaded += (_, _) => now.Focus();

        window.ShowDialog();
        return confirmed;
    }
}
