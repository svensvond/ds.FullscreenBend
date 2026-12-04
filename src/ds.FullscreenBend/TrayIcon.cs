// Notification area icon while the program runs: double click opens the window, right click opens the menu the main
// window builds on demand (state, open, start/stop, recent configurations, exit) as TrayMenuWindow above the icon.
// The icon is drawn in the accent colour and replaced when the colour changes.
// Depends on: AppTheme, TrayMenuWindow.

namespace ds.FullscreenBend;

internal enum TrayState
{
    Running,
    Busy,
    Stopped
}

internal sealed record TrayMenu(string State, TrayState Kind, List<TrayMenuEntry> Entries);

internal sealed record TrayMenuEntry(string Text, Action? Click, bool Bold = false, List<TrayMenuEntry>? Children = null)
{
    public static readonly TrayMenuEntry Separator = new("-", null);
}

internal sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly Func<TrayMenu> _buildMenu;
    private TrayMenuWindow? _menu;

    public TrayIcon(Func<TrayMenu> buildMenu, Action open)
    {
        _buildMenu = buildMenu;

        _icon = new NotifyIcon
        {
            Icon = AppTheme.CreateTrayIcon(SystemInformation.SmallIconSize.Width),
            Text = "ds.FullscreenBend",
            Visible = true
        };

        _icon.DoubleClick += (_, _) => open();
        _icon.MouseUp += (_, e) =>
        {
            if (e.Button == MouseButtons.Right)
                ShowMenu();
        };
    }

    public void RefreshIcon()
    {
        var old = _icon.Icon;
        _icon.Icon = AppTheme.CreateTrayIcon(SystemInformation.SmallIconSize.Width);
        old?.Dispose();
    }

    public void SetText(string text)
    {
        _icon.Text = text.Length > 127 ? text[..127] : text;
    }

    public void Dispose()
    {
        _menu?.Close();
        _icon.Visible = false;
        _icon.Dispose();
    }

    private void ShowMenu()
    {
        _menu?.Close();

        var menu = new TrayMenuWindow(_buildMenu(), Cursor.Position);
        menu.Closed += (_, _) =>
        {
            if (_menu == menu)
                _menu = null;
        };

        _menu = menu;
        menu.Show();
        menu.Activate();
    }
}
