// Glowing edge in the accent colour around the inside of the area while a dragged window would change over when let go
// (into the area, or out of it). Click-through, never takes the focus; owned by the mirror window so it lies above it.
// The edge pulses softly so it is noticed at once.
// Depends on: Native, AppTheme (accent colour).

namespace ds.FullscreenBend;

internal sealed class DropHighlightWindow : Form
{
    private const int Edge = 5;

    private readonly System.Windows.Forms.Timer _pulse = new() { Interval = 40 };
    private int _step;

    public DropHighlightWindow()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        Text = "ds.FullscreenBend drop highlight";
        _pulse.Tick += (_, _) => Pulse();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE | Native.WS_EX_TRANSPARENT | Native.WS_EX_LAYERED;
            return parameters;
        }
    }

    public void ShowAt(Rectangle area, IWin32Window owner)
    {
        if (Visible && Bounds == area)
            return;

        var accent = AppTheme.Accent;
        BackColor = Color.FromArgb(accent.R, accent.G, accent.B);
        Bounds = area;

        using var ring = new Region(new Rectangle(0, 0, area.Width, area.Height));
        ring.Exclude(new Rectangle(Edge, Edge, area.Width - 2 * Edge, area.Height - 2 * Edge));
        Region = ring.Clone();

        if (!Visible)
        {
            _step = 0;
            Pulse();
            Show(owner);
            _pulse.Start();
            Log.Verbose("Area edge lit: letting go would change the window over.");
        }
    }

    public void HideEdge()
    {
        if (!Visible)
            return;

        _pulse.Stop();
        Hide();
    }

    private void Pulse()
    {
        var wave = (Math.Sin(_step++ * 0.16) + 1) / 2;
        Native.SetLayeredWindowAttributes(Handle, 0, (byte)(150 + 105 * wave), Native.LWA_ALPHA);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _pulse.Dispose();

        base.Dispose(disposing);
    }
}
