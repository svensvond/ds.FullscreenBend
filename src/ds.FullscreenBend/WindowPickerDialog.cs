// Modal dialog for the window title: input field (pattern with *, also filters the list) and the list of open windows;
// a click in the list puts the title into the field, double-click takes it. Returns the field text.
// Depends on: WindowFinder, Texts.

namespace ds.FullscreenBend;

internal sealed class WindowPickerDialog : Form
{
    private readonly TextBox _title = new() { Width = 460 };
    private readonly ListBox _list = new() { Width = 460, Height = 320, IntegralHeight = false };
    private readonly List<WindowEntry> _windows = WindowFinder.List();
    private bool _takingFromList;

    public WindowPickerDialog(string currentPattern)
    {
        Text = Texts.Get("PickTitle");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(10);

        var ok = new Button { Text = Texts.Get("Ok"), DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = Texts.Get("Cancel"), DialogResult = DialogResult.Cancel, AutoSize = true };
        AcceptButton = ok;
        CancelButton = cancel;

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);

        var layout = new TableLayoutPanel { ColumnCount = 1, AutoSize = true };
        layout.Controls.Add(new Label { Text = Texts.Get("PickPattern"), AutoSize = true });
        layout.Controls.Add(_title);
        layout.Controls.Add(new Label { Text = Texts.Get("PickWindows"), AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        layout.Controls.Add(_list);
        layout.Controls.Add(buttons);
        Controls.Add(layout);

        _title.Text = currentPattern;
        _title.TextChanged += (_, _) => { if (!_takingFromList) Refill(); };
        _list.SelectedIndexChanged += (_, _) => TakeFromList();
        _list.DoubleClick += (_, _) => { if (_list.SelectedItem != null) { DialogResult = DialogResult.OK; Close(); } };

        Refill();
    }

    public string SelectedPattern => _title.Text.Trim();

    private void TakeFromList()
    {
        if (_list.SelectedItem is not string title)
            return;

        _takingFromList = true;
        _title.Text = title;
        _takingFromList = false;
    }

    private void Refill()
    {
        var filter = _title.Text.Trim();
        var regex = filter.Length == 0 ? null : WindowFinder.ToRegex(filter.Contains('*') ? filter : $"*{filter}*");

        _list.BeginUpdate();
        _list.Items.Clear();

        foreach (var window in _windows)
        {
            if (regex == null || regex.IsMatch(window.Title))
                _list.Items.Add(window.Title);
        }

        _list.EndUpdate();
    }
}
