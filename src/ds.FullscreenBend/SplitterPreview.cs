// Semi-transparent, click-through area shown while the splitter is dragged: the new mirror area with "70 % · 2688 × 2112".
// The mirror image itself stays unchanged until the drag ends.
// Depends on: Native.

namespace ds.FullscreenBend;

internal sealed class SplitterPreview : Form
{
    private static readonly Color AreaColor = Color.FromArgb(0, 120, 212);

    private string _label = "";

    public SplitterPreview()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = AreaColor;
        Opacity = 0.4;
        DoubleBuffered = true;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOPMOST | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE | Native.WS_EX_TRANSPARENT | Native.WS_EX_LAYERED;
            return parameters;
        }
    }

    public void ShowArea(Rectangle area, string label)
    {
        Bounds = area;
        _label = label;
        Invalidate();

        if (!Visible)
            Show();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        using var font = new Font(Font.FontFamily, 28, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, _label, font, ClientRectangle, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }
}
