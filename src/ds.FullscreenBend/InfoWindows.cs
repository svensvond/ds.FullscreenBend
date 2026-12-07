// Info dialog (click on the logo or the version badge): on top a dark band with the company logo "Deep Subsystem" (four
// light squares, a tilted orange one, the name below), then program icon and name with the version as a badge (next to
// it the result of "Updates prüfen": "Neueste Version" or "Update <version>", a click opens the update dialog), the
// details, "Updates prüfen" (a newer version closes the info and asks at once) and "Changelog". Changelog window, both in the glass dialog frame. The changelog is embedded at build time
// from docs\Changelog.md (resource "Changelog.md").
// Depends on: DialogWindow, AppTheme, UpdateInfo, Texts, Log, Theme.xaml (through the owner's resources).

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
    private const string DriverUrl = "https://github.com/VirtualDrivers/Virtual-Display-Driver";

    private const string Copyright = "© 2026 Deep Subsystem";

    private const string LicenseName = "PolyForm Noncommercial 1.0.0";


    // --- Info

    public static void ShowInfo(Wpf.Window owner, string version, UpdateInfo? known, Func<Task<(UpdateInfo? Update, bool Failed)>> check, Action offer)
    {
        Wpf.Window? window = null;
        var folder = Path.GetDirectoryName(Log.FilePath)!;
        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 6, 22, 20) };
        content.Children.Add(CompanyBand());

        var head = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, Margin = new Wpf.Thickness(0, 0, 0, 14) };
        var logo = new WpfControls.Image
        {
            Source = AppTheme.CreateIcon(112),
            Width = 56,
            Height = 56,
            Margin = new Wpf.Thickness(0, 0, 14, 0)
        };

        head.Children.Add(logo);

        var name = new WpfControls.TextBlock { FontSize = 22, FontWeight = Wpf.FontWeights.Bold, VerticalAlignment = Wpf.VerticalAlignment.Center };
        name.Inlines.Add(new WpfDocuments.Run("ds.") { Foreground = Brush(owner, "Soft") });
        name.Inlines.Add(new WpfDocuments.Run("FullscreenBend") { Foreground = Brush(owner, "Accent") });

        var nameBlock = new WpfControls.StackPanel { VerticalAlignment = Wpf.VerticalAlignment.Center };
        nameBlock.Children.Add(name);
        var result = new WpfControls.TextBlock { FontSize = 12, Margin = new Wpf.Thickness(10, 5, 0, 0), VerticalAlignment = Wpf.VerticalAlignment.Center };
        var versionRow = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal };
        versionRow.Children.Add(VersionBadge(owner, version));
        versionRow.Children.Add(result);
        nameBlock.Children.Add(versionRow);

        void ShowResult(UpdateInfo? update, bool failed)
        {
            result.Inlines.Clear();

            if (update == null)
            {
                result.Inlines.Add(new WpfDocuments.Run(failed ? Texts.Get("InfoCheckFailed") : Updater.WithOnline(Texts.Get("InfoLatest"))) { Foreground = Brush(owner, "Muted") });
                return;
            }

            var link = new WpfDocuments.Hyperlink(new WpfDocuments.Run(Texts.Get("UpdateBadge", update.Version))) { Foreground = Brush(owner, "Accent"), ToolTip = Texts.Get("UpdateBadgeTip") };
            link.Click += (_, _) =>
            {
                window?.Close();
                offer();
            };
            result.Inlines.Add(link);
        }

        if (known != null)
            ShowResult(known, false);
        head.Children.Add(nameBlock);

        content.Children.Add(head);
        content.Children.Add(LinkLine(owner, Texts.Get("InfoDriver"), DriverName, DriverUrl, $" ({DriverSource})"));
        content.Children.Add(LinkLine(owner, Texts.Get("InfoLicense"), LicenseName, Path.Combine(AppContext.BaseDirectory, "LICENSE.txt"), ""));
        content.Children.Add(Line(owner, Texts.Get("InfoSettings"), Path.Combine(folder, "settings.json")));
        content.Children.Add(Line(owner, Texts.Get("InfoLog"), Log.FilePath));

        var changelog = new WpfControls.Button
        {
            Style = (Wpf.Style)owner.FindResource("FillButton"),
            Content = Texts.Get("ChangelogTip"),
            HorizontalAlignment = Wpf.HorizontalAlignment.Right,
            VerticalAlignment = Wpf.VerticalAlignment.Center,
            Margin = new Wpf.Thickness(0)
        };

        var checkNow = new WpfControls.Button
        {
            Content = Texts.Get("CheckNow"),
            ToolTip = Texts.Get("CheckNowTip"),
            VerticalAlignment = Wpf.VerticalAlignment.Center,
            Margin = new Wpf.Thickness(0, 0, 10, 0)
        };

        checkNow.Click += async (_, _) =>
        {
            checkNow.IsEnabled = false;
            result.Inlines.Clear();
            result.Inlines.Add(new WpfDocuments.Run(Texts.Get("InfoChecking")) { Foreground = Brush(owner, "Muted") });

            var (update, failed) = await check();
            ShowResult(update, failed);
            checkNow.IsEnabled = true;

            if (update != null)
            {
                window?.Close();
                offer();
            }
        };

        var bottom = new WpfControls.DockPanel { Margin = new Wpf.Thickness(0, 16, 0, 0) };
        WpfControls.DockPanel.SetDock(changelog, WpfControls.Dock.Right);
        WpfControls.DockPanel.SetDock(checkNow, WpfControls.Dock.Right);
        bottom.Children.Add(changelog);
        bottom.Children.Add(checkNow);
        bottom.Children.Add(new WpfControls.TextBlock { Text = Copyright, FontSize = 11.5, Foreground = Brush(owner, "Muted"), VerticalAlignment = Wpf.VerticalAlignment.Center });
        content.Children.Add(bottom);

        window = DialogWindow.Create(owner, Texts.Get("InfoTip"), content, 540);
        changelog.Click += (_, _) => ShowChangelog(window);
        window.ShowDialog();
    }

    private static WpfControls.DockPanel LinkLine(Wpf.Window owner, string label, string text, string url, string after)
    {
        var line = new WpfControls.DockPanel { Margin = new Wpf.Thickness(0, 3, 0, 3) };
        line.Children.Add(new WpfControls.TextBlock { Text = label, Width = 110, Foreground = Brush(owner, "Muted") });

        var link = new WpfDocuments.Hyperlink(new WpfDocuments.Run(text)) { NavigateUri = new Uri(url), Foreground = Brush(owner, "Accent"), ToolTip = url };
        link.RequestNavigate += (_, e) =>
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Log.Warning($"Opening {e.Uri} failed: {ex.Message}");
            }

            e.Handled = true;
        };

        var value = new WpfControls.TextBlock { TextWrapping = Wpf.TextWrapping.Wrap, Foreground = Brush(owner, "Text") };
        value.Inlines.Add(link);
        value.Inlines.Add(new WpfDocuments.Run(after));
        line.Children.Add(value);

        return line;
    }

    public static (string Number, string Tag) SplitVersion(string version)
    {
        var dash = version.IndexOf('-');
        return dash < 0 ? (version, "") : (version[..dash], version[(dash + 1)..].ToUpperInvariant());
    }

    private static Wpf.FrameworkElement VersionBadge(Wpf.Window owner, string version)
    {
        var (number, tag) = SplitVersion(version);
        var row = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal };
        row.Children.Add(new WpfControls.TextBlock { Text = number, FontSize = 12, Foreground = Brush(owner, "Text"), VerticalAlignment = Wpf.VerticalAlignment.Center });

        if (tag.Length > 0)
        {
            row.Children.Add(new WpfControls.Border
            {
                CornerRadius = new Wpf.CornerRadius(8),
                Background = Brush(owner, "AccentSoft"),
                Padding = new Wpf.Thickness(6, 0, 6, 1),
                Margin = new Wpf.Thickness(5, 0, 0, 0),
                Child = new WpfControls.TextBlock { Text = tag, FontSize = 10, FontWeight = Wpf.FontWeights.Bold, Foreground = Brush(owner, "Accent") }
            });
        }

        return new WpfControls.Border
        {
            CornerRadius = new Wpf.CornerRadius(11),
            Background = Brush(owner, "Glass2"),
            BorderBrush = Brush(owner, "Edge"),
            BorderThickness = new Wpf.Thickness(1),
            Padding = new Wpf.Thickness(9, 2, 4, 2),
            Margin = new Wpf.Thickness(0, 5, 0, 0),
            HorizontalAlignment = Wpf.HorizontalAlignment.Left,
            Child = row
        };
    }

    // Company logo "Deep Subsystem" on a dark band across the whole dialog: four light rounded squares, a fifth in orange
    // tilted beside them, the name in spaced capitals below.
    private static Wpf.FrameworkElement CompanyBand()
    {
        var light = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0xE8, 0xE8, 0xEA));
        var orange = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0xF9, 0x73, 0x16));
        var mark = new WpfControls.Canvas { Width = 62, Height = 50, HorizontalAlignment = Wpf.HorizontalAlignment.Center };

        foreach (var (x, y) in new[] { (6.0, 6.0), (26.0, 6.0), (6.0, 26.0), (26.0, 26.0) })
        {
            var square = new Wpf.Shapes.Rectangle { Width = 17, Height = 17, RadiusX = 4, RadiusY = 4, Fill = light };
            WpfControls.Canvas.SetLeft(square, x);
            WpfControls.Canvas.SetTop(square, y);
            mark.Children.Add(square);
        }

        var tilted = new Wpf.Shapes.Rectangle { Width = 12, Height = 12, RadiusX = 3, RadiusY = 3, Fill = orange, RenderTransformOrigin = new Wpf.Point(0.5, 0.5), RenderTransform = new WpfMedia.RotateTransform(-14) };
        WpfControls.Canvas.SetLeft(tilted, 47);
        WpfControls.Canvas.SetTop(tilted, 10);
        mark.Children.Add(tilted);

        var name = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, HorizontalAlignment = Wpf.HorizontalAlignment.Center, Margin = new Wpf.Thickness(0, 6, 0, 0) };

        foreach (var letter in "DEEP SUBSYSTEM")
            name.Children.Add(new WpfControls.TextBlock { Text = letter.ToString(), FontSize = 11, FontWeight = Wpf.FontWeights.ExtraBold, Foreground = light, Margin = new Wpf.Thickness(0, 0, letter == ' ' ? 4 : 2, 0) });

        var stack = new WpfControls.StackPanel();
        stack.Children.Add(mark);
        stack.Children.Add(name);

        return new WpfControls.Border
        {
            Background = new WpfMedia.SolidColorBrush(WpfMedia.Color.FromRgb(0x1B, 0x1C, 0x1F)),
            Padding = new Wpf.Thickness(0, 16, 0, 16),
            Margin = new Wpf.Thickness(-22, -6, -22, 18),
            Child = stack
        };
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
