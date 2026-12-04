// Question in the program design (instead of the Windows message box): text and two buttons, the confirming one filled
// in the accent colour; Enter confirms, Esc or ✕ cancels.
// Depends on: DialogWindow, Texts, Theme.xaml.

using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;

namespace ds.FullscreenBend;

internal static class ConfirmWindow
{
    public static bool Show(Wpf.Window owner, string title, string text, string confirmText)
    {
        var confirmed = false;

        var message = new WpfControls.TextBlock
        {
            Text = text,
            TextWrapping = Wpf.TextWrapping.Wrap,
            FontSize = 13.5,
            LineHeight = 20,
            Margin = new Wpf.Thickness(0, 0, 0, 20)
        };

        var cancel = new WpfControls.Button { Content = Texts.Get("Cancel"), IsCancel = true, Margin = new Wpf.Thickness(0, 0, 10, 0), MinWidth = 96 };
        var confirm = new WpfControls.Button { Content = confirmText, Style = (Wpf.Style)owner.FindResource("FillButton"), IsDefault = true, MinWidth = 96 };

        var buttons = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal, HorizontalAlignment = Wpf.HorizontalAlignment.Right };
        buttons.Children.Add(cancel);
        buttons.Children.Add(confirm);

        var content = new WpfControls.StackPanel { Margin = new Wpf.Thickness(22, 0, 22, 20) };
        content.Children.Add(message);
        content.Children.Add(buttons);

        var window = DialogWindow.Create(owner, title, content, 440);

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
