// Info dialog (click on the program name) and changelog window (click on the version): dark borderless WPF windows with
// the main window's theme; drag at the header, close with ✕ or Esc. The changelog is embedded at build time from
// docs\Changelog.md (resource "Changelog.md").
// Depends on: Texts, Log, Theme.xaml (through the owner's resources).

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
        head.Children.Add(new WpfControls.Image
        {
            Source = new WpfMedia.Imaging.BitmapImage(new Uri("pack://application:,,,/Assets/app.ico")),
            Width = 56,
            Height = 56,
            Margin = new Wpf.Thickness(0, 0, 14, 0)
        });

        var name = new WpfControls.TextBlock { FontSize = 22, FontWeight = Wpf.FontWeights.Bold, VerticalAlignment = Wpf.VerticalAlignment.Center };
        name.Inlines.Add(new WpfDocuments.Run("ds.") { Foreground = Brush(owner, "Muted") });
        name.Inlines.Add(new WpfDocuments.Run("FullscreenBend"));

        var nameBlock = new WpfControls.StackPanel { VerticalAlignment = Wpf.VerticalAlignment.Center };
        nameBlock.Children.Add(name);
        nameBlock.Children.Add(new WpfControls.TextBlock { Text = version, FontFamily = new WpfMedia.FontFamily("Consolas"), Foreground = Brush(owner, "Value") });
        head.Children.Add(nameBlock);

        content.Children.Add(head);
        content.Children.Add(new WpfControls.TextBlock { Text = Texts.Get("InfoDescription"), TextWrapping = Wpf.TextWrapping.Wrap, Margin = new Wpf.Thickness(0, 0, 0, 14) });
        content.Children.Add(Line(owner, "©", $"{DateTime.Now.Year} determ sense"));
        content.Children.Add(Line(owner, Texts.Get("InfoDriver"), $"{DriverName} ({DriverSource})"));
        content.Children.Add(Line(owner, Texts.Get("InfoSettings"), Path.Combine(folder, "settings.json")));
        content.Children.Add(Line(owner, Texts.Get("InfoLog"), Log.FilePath));

        CreateWindow(owner, Texts.Get("InfoTip"), content, 520).ShowDialog();
    }

    private static WpfControls.DockPanel Line(Wpf.Window owner, string label, string value)
    {
        var line = new WpfControls.DockPanel { Margin = new Wpf.Thickness(0, 3, 0, 3) };
        line.Children.Add(new WpfControls.TextBlock { Text = label, Width = 110, Foreground = Brush(owner, "Muted") });
        line.Children.Add(new WpfControls.TextBox { Text = value, IsReadOnly = true, BorderThickness = new Wpf.Thickness(0), Background = WpfMedia.Brushes.Transparent, Padding = new Wpf.Thickness(0), TextWrapping = Wpf.TextWrapping.Wrap });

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
                list.Children.Add(new WpfControls.TextBlock { Text = line[3..], FontSize = 16, FontWeight = Wpf.FontWeights.Bold, Foreground = Brush(owner, "Value"), Margin = new Wpf.Thickness(0, 14, 0, 2) });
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

        CreateWindow(owner, Texts.Get("ChangelogTip"), scroll, 640).ShowDialog();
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


    // --- Window

    private static Wpf.Window CreateWindow(Wpf.Window owner, string title, Wpf.UIElement content, double width)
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
            Background = Brush(owner, "Panel"),
            BorderBrush = Brush(owner, "LineHover"),
            BorderThickness = new Wpf.Thickness(1),
            Foreground = Brush(owner, "Text"),
            FontFamily = owner.FontFamily,
            FontSize = 13.5,
            UseLayoutRounding = true
        };

        window.Resources.MergedDictionaries.Add(owner.Resources);

        var close = new WpfControls.Button { Style = (Wpf.Style)owner.FindResource("ChromeButton"), Content = "✕", FontSize = 13 };
        close.Click += (_, _) => window.Close();

        var header = new WpfControls.DockPanel { Background = WpfMedia.Brushes.Transparent, Margin = new Wpf.Thickness(22, 8, 8, 4) };
        WpfControls.DockPanel.SetDock(close, WpfControls.Dock.Right);
        header.Children.Add(close);
        header.Children.Add(new WpfControls.TextBlock { Text = title.ToUpperInvariant(), FontWeight = Wpf.FontWeights.Bold, FontSize = 12, Foreground = Brush(owner, "Muted"), VerticalAlignment = Wpf.VerticalAlignment.Center });
        header.MouseLeftButtonDown += (_, _) => window.DragMove();

        var root = new WpfControls.DockPanel();
        WpfControls.DockPanel.SetDock(header, WpfControls.Dock.Top);
        root.Children.Add(header);
        root.Children.Add(content);

        window.Content = root;
        window.KeyDown += (_, e) =>
        {
            if (e.Key == Wpf.Input.Key.Escape)
                window.Close();
        };

        return window;
    }

    private static WpfMedia.Brush Brush(Wpf.Window owner, string key)
    {
        return (WpfMedia.Brush)owner.FindResource(key);
    }
}
