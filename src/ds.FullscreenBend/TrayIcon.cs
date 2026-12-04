// Notification area icon while the program runs: double click opens the window, right click shows the menu the main
// window builds on demand (status, open, start/stop, recent configurations, exit). Dark menu like the main window.
// The icon is drawn in the accent colour and replaced when the colour changes.
// Depends on: AppTheme.

namespace ds.FullscreenBend;

internal sealed record TrayMenuEntry(string Text, Action? Click, bool Header = false, bool Bold = false)
{
    public static readonly TrayMenuEntry Separator = new("-", null);
}

internal sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly ContextMenuStrip _menu = new() { Renderer = new ToolStripProfessionalRenderer(new DarkColors()), ShowImageMargin = false };
    private readonly Func<List<TrayMenuEntry>> _buildMenu;

    public TrayIcon(Func<List<TrayMenuEntry>> buildMenu, Action open)
    {
        _buildMenu = buildMenu;

        _menu.BackColor = Color.FromArgb(0x2B, 0x2B, 0x2B);
        _menu.ForeColor = Color.White;
        _menu.Opening += (_, e) =>
        {
            FillMenu();
            e.Cancel = false;
        };

        _icon = new NotifyIcon
        {
            Icon = AppTheme.CreateTrayIcon(SystemInformation.SmallIconSize.Width),
            Text = "ds.FullscreenBend",
            ContextMenuStrip = _menu,
            Visible = true
        };

        _icon.DoubleClick += (_, _) => open();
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
        _icon.Visible = false;
        _icon.Dispose();
        _menu.Dispose();
    }

    private void FillMenu()
    {
        _menu.Items.Clear();

        foreach (var entry in _buildMenu())
        {
            if (entry == TrayMenuEntry.Separator)
            {
                _menu.Items.Add(new ToolStripSeparator());
                continue;
            }

            var item = new ToolStripMenuItem(entry.Text) { ForeColor = entry.Header ? Color.FromArgb(0x9A, 0xAA, 0xAA) : Color.White };

            if (entry.Header)
            {
                item.Enabled = false;
                item.Font = new Font(_menu.Font.FontFamily, _menu.Font.Size - 1);
            }
            else if (entry.Bold)
                item.Font = new Font(_menu.Font, FontStyle.Bold);

            if (entry.Click is { } click)
                item.Click += (_, _) => click();

            _menu.Items.Add(item);
        }
    }

    private sealed class DarkColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(0x3A, 0x3A, 0x3A);

        public override Color MenuItemBorder => Color.FromArgb(0x3A, 0x3A, 0x3A);

        public override Color MenuBorder => Color.FromArgb(0x3A, 0x3A, 0x3A);

        public override Color ToolStripDropDownBackground => Color.FromArgb(0x2B, 0x2B, 0x2B);

        public override Color SeparatorDark => Color.FromArgb(0x3A, 0x3A, 0x3A);

        public override Color SeparatorLight => Color.FromArgb(0x2B, 0x2B, 0x2B);
    }
}
