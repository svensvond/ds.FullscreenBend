// Question in the program design (instead of the Windows message box): text and two buttons, the confirming one filled
// in the accent colour; Enter confirms, Esc or ✕ cancels. As a warning with a yellow stripe on top and a yellow "!".
// Depends on: DialogWindow, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal static class ConfirmWindow
{
    public static bool Show(Wpf.Window owner, string title, string text, string confirmText, bool warning = false, string? cancelText = null)
    {
        var confirmed = false;
        var warn = (WpfMedia.Brush)owner.FindResource("Warn");

        var message = new WpfControls.TextBlock
        {
            Text = text,
            TextWrapping = Wpf.TextWrapping.Wrap,
            FontSize = 13.5,
            LineHeight = 20,
            Margin = new Wpf.Thickness(0, 0, 0, 20)
        };

        Wpf.UIElement body = message;

        if (warning)
        {
            var fill = warn.Clone();
            fill.Opacity = 0.15;
            var icon = new WpfControls.Border
            {
                Width = 36,
                Height = 36,
                CornerRadius = new Wpf.CornerRadius(18),
                BorderThickness = new Wpf.Thickness(1),
                BorderBrush = warn,
                Background = fill,
                Margin = new Wpf.Thickness(0, 0, 14, 0),
                VerticalAlignment = Wpf.VerticalAlignment.Top,
                Child = new WpfControls.TextBlock
                {
                    Text = "!",
                    FontSize = 18,
                    FontWeight = Wpf.FontWeights.Bold,
                    Foreground = warn,
                    HorizontalAlignment = Wpf.HorizontalAlignment.Center,
                    VerticalAlignment = Wpf.VerticalAlignment.Center
                }
            };

            var row = new WpfControls.DockPanel();
            WpfControls.DockPanel.SetDock(icon, WpfControls.Dock.Left);
            row.Children.Add(icon);
            row.Children.Add(message);
            body = row;
        }

        var cancel = new WpfControls.Button { Content = cancelText ?? Texts.Get("Cancel"), IsCancel = true, Margin = new Wpf.Thickness(0, 0, 10, 0), MinWidth = 96 };
        var confirm = new WpfControls.Button { Content = confirmText, Style = (Wpf.Style)owner.FindResource("FillButton"), IsDefault = true, MinWidth = 96 };

        var buttons = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, HorizontalAlignment = Wpf.HorizontalAlignment.Right };
        buttons.Children.Add(cancel);
        buttons.Children.Add(confirm);

        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 20) };
        content.Children.Add(body);
        content.Children.Add(buttons);

        var window = DialogWindow.Create(owner, title, content, 440, warning ? warn : null);

        if (!owner.IsVisible)
            window.WindowStartupLocation = Wpf.WindowStartupLocation.CenterScreen;

        cancel.Click += (_, _) => window.Close();
        confirm.Click += (_, _) =>
        {
            confirmed = true;
            window.Close();
        };
        window.Loaded += (_, _) => confirm.Focus();

        window.ShowDialog();
        return confirmed;
    }
}
