// Visible border with a tab at the inner edge of the mirror area. Dragging it moves the border; on release the new
// share (percent of the main display width) is reported. The mouse router is suspended while dragging; a semi-transparent
// preview shows the new area and size meanwhile. Locked while a new size is applied.
// Depends on: Native, DisplayLayout, BendConfig (limits), SplitterPreview.

using System.Drawing.Drawing2D;

namespace ds.FullscreenBend;

internal sealed class SplitterWindow : Form
{
    public const int BarWidth = 6;
    private const int TabWidth = 18;
    private const int TabHeight = 72;

    private static readonly Color BarColor = Color.FromArgb(70, 70, 70);
    private static readonly Color TabColor = Color.FromArgb(0, 120, 212);

    private readonly DisplayLayout _layout;
    private bool _dragging;
    private int _grabOffset;
    private SplitterPreview? _preview;

    public SplitterWindow(DisplayLayout layout)
    {
        _layout = layout;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = BarColor;
        Cursor = Cursors.SizeWE;
        DoubleBuffered = true;

        var area = layout.MirrorArea;
        var left = layout.MirrorOnLeft ? area.Right : area.Left - TabWidth;
        Bounds = new Rectangle(left, area.Top, TabWidth, area.Height);
    }

    public bool Locked { get; set; }

    public event Action? DragStarted;

    public event Action<int>? DragCompleted;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOPMOST | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
            return parameters;
        }
    }


    // --- Shape and painting

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        var region = new Region(BarRectangle);
        region.Union(TabRectangle);
        Region = region;
    }

    private Rectangle BarRectangle => _layout.MirrorOnLeft
        ? new Rectangle(0, 0, BarWidth, Height)
        : new Rectangle(TabWidth - BarWidth, 0, BarWidth, Height);

    private Rectangle TabRectangle => new(0, (Height - TabHeight) / 2, TabWidth, TabHeight);

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var tabBrush = new SolidBrush(TabColor);
        e.Graphics.FillRectangle(tabBrush, TabRectangle);

        using var grip = new Pen(Color.White, 1.5f);
        var tab = TabRectangle;

        for (var i = -1; i <= 1; i++)
        {
            var x = tab.Left + tab.Width / 2 + i * 4;
            e.Graphics.DrawLine(grip, x, tab.Top + 18, x, tab.Bottom - 18);
        }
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
