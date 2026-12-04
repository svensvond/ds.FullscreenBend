// Info dialog (click on the logo; the logo wiggles on opening and mouse-over; shows the version, "Changelog" opens the changes) and changelog
// window, both in the glass dialog frame. The changelog is embedded at build time from docs\Changelog.md
// (resource "Changelog.md").
// Depends on: DialogWindow, AppTheme, LogoAnimation, Texts, Log, Theme.xaml (through the owner's resources).

using System.Reflection;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfDocuments = System.Windows.Documents;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal static class InfoWindows
{
    private const string DriverName = "Virtual Display Driver 25.7.23";
    private const string DriverSource = "MikeTheTech, MIT";


    // --- Info

    public static void ShowInfo(Wpf.Window owner, string version)
    {
        var folder = Path.GetDirectoryName(Log.FilePath)!;
        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 6, 22, 20) };

        var head = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, Margin = new Wpf.Thickness(0, 0, 0, 14) };
        var logo = new WpfControls.Image
        {
            Source = AppTheme.CreateIcon(112),
            Width = 56,
            Height = 56,
            Margin = new Wpf.Thickness(0, 0, 14, 0)
        };

        LogoAnimation.Attach(logo);
        head.Children.Add(logo);

        var name = new WpfControls.TextBlock { FontSize = 22, FontWeight = Wpf.FontWeights.Bold, VerticalAlignment = Wpf.VerticalAlignment.Center };
        name.Inlines.Add(new WpfDocuments.Run("ds.") { Foreground = Brush(owner, "Soft") });
        name.Inlines.Add(new WpfDocuments.Run("FullscreenBend") { Foreground = Brush(owner, "Accent") });

        var nameBlock = new WpfControls.StackPanel { VerticalAlignment = Wpf.VerticalAlignment.Center };
        nameBlock.Children.Add(name);
        nameBlock.Children.Add(new WpfControls.TextBlock { Text = $"{Texts.Get("InfoVersion")} {version}", FontFamily = new WpfMedia.FontFamily("Cascadia Mono, Consolas"), Foreground = Brush(owner, "Soft"), Margin = new Wpf.Thickness(0, 2, 0, 0) });
        head.Children.Add(nameBlock);

        content.Children.Add(head);
        content.Children.Add(new WpfControls.TextBlock { Text = Texts.Get("InfoDescription"), TextWrapping = Wpf.TextWrapping.Wrap, Margin = new Wpf.Thickness(0, 0, 0, 14) });
        content.Children.Add(Line(owner, "©", $"{DateTime.Now.Year} determ sense"));
        content.Children.Add(Line(owner, Texts.Get("InfoDriver"), $"{DriverName} ({DriverSource})"));
        content.Children.Add(Line(owner, Texts.Get("InfoSettings"), Path.Combine(folder, "settings.json")));
        content.Children.Add(Line(owner, Texts.Get("InfoLog"), Log.FilePath));

        var changelog = new WpfControls.Button
        {
            Style = (Wpf.Style)owner.FindResource("FillButton"),
            Content = Texts.Get("ChangelogTip"),
            HorizontalAlignment = Wpf.HorizontalAlignment.Right,
            Margin = new Wpf.Thickness(0, 16, 0, 0)
        };
        content.Children.Add(changelog);

        var window = DialogWindow.Create(owner, Texts.Get("InfoTip"), content, 540);
        window.ContentRendered += (_, _) => LogoAnimation.PlayOnce(logo);
        changelog.Click += (_, _) => ShowChangelog(window);
        window.ShowDialog();
    }

    private static WpfControls.DockPanel Line(Wpf.Window owner, string label, string value)
    {
        var line = new WpfControls.DockPanel { Margin = new Wpf.Thickness(0, 3, 0, 3) };
        line.Children.Add(new WpfControls.TextBlock { Text = label, Width = 110, Foreground = Brush(owner, "Muted") });
        line.Children.Add(new WpfControls.TextBlock { Text = value, TextWrapping = Wpf.TextWrapping.Wrap, Foreground = Brush(owner, "Text") });

        return line;
    }


    // --- Changelog

    public static void ShowChangelog(Wpf.Window owner)
    {
        var list = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 18) };

        foreach (var raw in ReadChangelog())
        {
            var line = raw.Replace("**", "").TrimEnd();

            if (line.Length == 0 || line.StartsWith("# "))
                continue;

            if (line.StartsWith("## "))
            {
                list.Children.Add(new WpfControls.TextBlock { Text = line[3..], FontSize = 16, FontWeight = Wpf.FontWeights.Bold, Foreground = Brush(owner, "Accent"), Margin = new Wpf.Thickness(0, 14, 0, 2) });
                continue;
            }

            if (line.StartsWith("### "))
            {
                list.Children.Add(new WpfControls.TextBlock { Text = line[4..], FontSize = 11.5, FontWeight = Wpf.FontWeights.Bold, Foreground = Brush(owner, "Muted"), Margin = new Wpf.Thickness(0, 6, 0, 2) });
                continue;
            }

            list.Children.Add(Entry(owner, line));
        }

        var scroll = new WpfControls.ScrollViewer { Content = list, VerticalScrollBarVisibility = WpfControls.ScrollBarVisibility.Auto, Height = 520 };

        DialogWindow.Create(owner, Texts.Get("ChangelogTip"), scroll, 640).ShowDialog();
    }

    private static WpfControls.TextBlock Entry(Wpf.Window owner, string line)
    {
        var block = new WpfControls.TextBlock { TextWrapping = Wpf.TextWrapping.Wrap, Margin = new Wpf.Thickness(0, 2, 0, 4) };
        var text = line;
        var dot = text.IndexOf(". ", StringComparison.Ordinal);

        if (dot is > 0 and < 4 && text[..dot].All(char.IsDigit))
            text = text[(dot + 2)..];

        var space = text.IndexOf(' ');
        var tag = space > 0 ? text[..space] : "";
        var color = tag switch
        {
            "FIX" => "Red",
            "CHANGE" => "Warn",
            "NEW" => "Accent2",
            _ => null
        };

        if (color != null)
        {
            block.Inlines.Add(new WpfDocuments.Run(tag + " ") { FontWeight = Wpf.FontWeights.Bold, Foreground = Brush(owner, color) });
            text = text[(space + 1)..];
        }

        block.Inlines.Add(new WpfDocuments.Run(text));
        return block;
    }

    private static string[] ReadChangelog()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Changelog.md");

        if (stream == null)
            return [Texts.Get("ChangelogMissing")];

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Split('\n');
    }


    private static WpfMedia.Brush Brush(Wpf.Window owner, string key)
    {
        return (WpfMedia.Brush)owner.FindResource(key);
    }
}
