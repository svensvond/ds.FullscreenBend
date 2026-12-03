// Greyed, click-through area with a turning arc and a label ("70 % · 2688 × 2112"), shown over the new mirror area while
// a new size or setting is applied, so it is visible that the program is working.
// Depends on: Native.

using System.Drawing.Drawing2D;

namespace ds.FullscreenBend;

internal sealed class BusyOverlay : Form
{
    private static readonly Color AreaColor = Color.FromArgb(24, 30, 36);
    private static readonly Color ArcColor = Color.FromArgb(47, 143, 221);
    private static readonly Color TrackColor = Color.FromArgb(60, 72, 82);

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
    private string _label = "";
    private string _detail = "";
    private int _angle;

    public BusyOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = AreaColor;
        Opacity = 0.85;
        DoubleBuffered = true;

        _timer.Tick += (_, _) => Turn();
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

    public void ShowArea(Rectangle area, string label, string detail)
    {
        Bounds = area;
        _label = label;
        _detail = detail;
        Invalidate();

        if (!Visible)
            Show();

        _timer.Start();
    }

    public void SetDetail(string detail)
    {
        _detail = detail;
        Invalidate();
    }

    private void Turn()
    {
        _angle = (_angle + 9) % 360;
        Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        const int size = 72;
        var center = new Point(ClientSize.Width / 2, ClientSize.Height / 2 - 40);
        var circle = new Rectangle(center.X - size / 2, center.Y - size / 2, size, size);

        using (var track = new Pen(TrackColor, 6))
            graphics.DrawEllipse(track, circle);

        using (var arc = new Pen(ArcColor, 6) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            graphics.DrawArc(arc, circle, _angle, 100);

        using var font = new Font(Font.FontFamily, 26, FontStyle.Bold);
        using var small = new Font(Font.FontFamily, 13, FontStyle.Regular);

        var labelBox = new Rectangle(0, circle.Bottom + 22, ClientSize.Width, 48);
        var detailBox = new Rectangle(0, labelBox.Bottom + 4, ClientSize.Width, 30);

        TextRenderer.DrawText(graphics, _label, font, labelBox, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        TextRenderer.DrawText(graphics, _detail, small, detailBox, Color.FromArgb(170, 185, 197), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();

        base.Dispose(disposing);
    }
}
