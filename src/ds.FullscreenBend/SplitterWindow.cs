// Border with a handle at the inner edge of the mirror area, drawn with per-pixel alpha in the accent colour: "Akzentlinie"
// (and "Aus") = a thin accent line with an accent capsule carrying three dots, "Glas-Griff" = no line, a dark glass capsule
// with two accent strokes. The whole bar stays grabbable (nearly invisible pixels). Dragging it moves the border; on
// release the new share (percent of the main display width) is reported. The mouse router is suspended while dragging; a semi-transparent
// preview shows the new area and size meanwhile. Locked while a new size is applied.
// Depends on: Native, DisplayLayout, BendConfig (limits), SplitterPreview, FrameWindow (style, layered painting), AppTheme.

using System.Drawing.Drawing2D;

namespace ds.FullscreenBend;

internal sealed class SplitterWindow : Form
{
    public const int BarWidth = 6;
    public const int TabWidth = 18;
    private const int TabHeight = 72;

    private readonly DisplayLayout _layout;
    private FrameStyle _style;
    private bool _dragging;
    private int _grabOffset;
    private SplitterPreview? _preview;

    public SplitterWindow(DisplayLayout layout, FrameStyle style)
    {
        _layout = layout;
        _style = style;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = false;
        Cursor = Cursors.SizeWE;
        DoubleBuffered = true;

        var area = layout.MirrorArea;
        var left = layout.MirrorOnLeft ? area.Right : area.Left - TabWidth;
        Bounds = new Rectangle(left, area.Top, TabWidth, area.Height);
    }

    public bool Locked { get; set; }

    public FrameStyle Style
    {
        get => _style;
        set
        {
            _style = value;

            if (IsHandleCreated)
                Render();
        }
    }

    public event Action? DragStarted;

    public event Action<int>? DragCompleted;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE | Native.WS_EX_LAYERED;
            return parameters;
        }
    }


    // --- Shape and painting

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Render();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);

        if (IsHandleCreated)
            Render();
    }

    private void Render()
    {
        var wpfAccent = AppTheme.Accent;
        var accent = Color.FromArgb(wpfAccent.R, wpfAccent.G, wpfAccent.B);
        var inner = _layout.MirrorOnLeft ? 0 : TabWidth - BarWidth;
        var edge = _layout.MirrorOnLeft ? 0 : TabWidth;

        using var bitmap = new Bitmap(TabWidth, Math.Max(1, Height), System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Nearly invisible, so the whole bar can be grabbed.
            using (var grab = new SolidBrush(Color.FromArgb(1, 0, 0, 0)))
                graphics.FillRectangle(grab, inner, 0, BarWidth, Height);

            if (_style == FrameStyle.Glass)
                DrawGlass(graphics, accent);
            else
                DrawLine(graphics, accent, edge);
        }

        FrameWindow.PaintLayered(this, bitmap);
    }

    private void DrawLine(Graphics graphics, Color accent, int edge)
    {
        using (var line = new SolidBrush(accent))
            graphics.FillRectangle(line, edge == 0 ? 0 : edge - 2, 0, 2, Height);

        var capsule = new RectangleF(edge == 0 ? 0 : edge - 14, (Height - 64) / 2f, 14, 64);
        using (var path = Capsule(capsule))
        using (var fill = new SolidBrush(accent))
            graphics.FillPath(fill, path);

        using var dot = new SolidBrush(Color.White);

        for (var i = -1; i <= 1; i++)
            graphics.FillEllipse(dot, capsule.Left + capsule.Width / 2 - 1.6f, capsule.Top + capsule.Height / 2 + i * 7 - 1.6f, 3.2f, 3.2f);
    }

    private void DrawGlass(Graphics graphics, Color accent)
    {
        var capsule = new RectangleF(1, (Height - 76) / 2f, TabWidth - 2, 76);

        using (var path = Capsule(capsule))
        {
            using (var fill = new SolidBrush(Color.FromArgb(200, 30, 32, 36)))
                graphics.FillPath(fill, path);

            using var rim = new Pen(Color.FromArgb(60, 255, 255, 255), 1);
            graphics.DrawPath(rim, path);
        }

        using var stroke = new SolidBrush(accent);
        var middle = capsule.Left + capsule.Width / 2;
        graphics.FillRectangle(stroke, middle - 3, capsule.Top + 24, 2, capsule.Height - 48);
        graphics.FillRectangle(stroke, middle + 1, capsule.Top + 24, 2, capsule.Height - 48);
    }

    private static GraphicsPath Capsule(RectangleF bounds)
    {
        var path = new GraphicsPath();
        var diameter = bounds.Width;
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 180);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 0, 180);
        path.CloseFigure();
        return path;
    }


    // --- Dragging

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (e.Button != MouseButtons.Left || Locked)
            return;

        _dragging = true;
        _grabOffset = e.X;
        Capture = true;
        DragStarted?.Invoke();
        ShowPreview();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        if (!_dragging)
            return;

        var physical = _layout.PhysicalBounds;
        var x = Cursor.Position.X - _grabOffset;
        var min = (int)(physical.Width * BendConfig.MinPercent / 100.0);
        var max = (int)(physical.Width * BendConfig.MaxPercent / 100.0);

        x = _layout.MirrorOnLeft
            ? Math.Clamp(x, physical.Left + min, physical.Left + max)
            : Math.Clamp(x, physical.Right - max - TabWidth, physical.Right - min - TabWidth);

        Left = x;
        ShowPreview();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);

        if (!_dragging)
            return;

        _dragging = false;
        Capture = false;
        HidePreview();

        DragCompleted?.Invoke(CurrentPercent());
    }

    private int CurrentPercent()
    {
        var physical = _layout.PhysicalBounds;
        var width = _layout.MirrorOnLeft ? Left - physical.Left : physical.Right - (Left + TabWidth);
        var percent = (int)Math.Round(width * 100.0 / physical.Width);

        return Math.Clamp(percent, BendConfig.MinPercent, BendConfig.MaxPercent);
    }


    // --- Preview

    private void ShowPreview()
    {
        var physical = _layout.PhysicalBounds;
        var area = _layout.MirrorArea;
        var percent = CurrentPercent();
        var size = DisplayLayout.GetVirtualSize(physical, area, percent);

        var preview = _layout.MirrorOnLeft
            ? Rectangle.FromLTRB(physical.Left, area.Top, Left, area.Bottom)
            : Rectangle.FromLTRB(Left + TabWidth, area.Top, physical.Right, area.Bottom);

        _preview ??= new SplitterPreview();
        _preview.ShowArea(preview, $"{percent} %  ·  {size.Width} × {size.Height}");
    }

    private void HidePreview()
    {
        _preview?.Close();
        _preview?.Dispose();
        _preview = null;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        HidePreview();
        base.OnFormClosed(e);
    }
}
