// Click-through frame around the mirror area: thin line or glowing edge, drawn with per-pixel alpha (layered window).
// Owned by the mirror window, so it always stays directly above it.
// Depends on: Native.

using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ds.FullscreenBend;

internal enum FrameStyle
{
    Thin,
    Glow,
    Off
}

internal sealed class FrameWindow : Form
{
    private static readonly Color ThinColor = Color.FromArgb(47, 143, 221);
    private static readonly Color GlowColor = Color.FromArgb(63, 224, 200);
    private const int GlowWidth = 10;

    private FrameStyle _style;

    public FrameWindow(Rectangle area, FrameStyle style)
    {
        _style = style;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = false;
        Bounds = area;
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

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Render();
    }

    private void Render()
    {
        using var bitmap = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), PixelFormat.Format32bppArgb);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            graphics.SmoothingMode = SmoothingMode.None;

            if (_style == FrameStyle.Thin)
                DrawEdge(graphics, 0, 2, ThinColor, 255);
            else if (_style == FrameStyle.Glow)
            {
                for (var inset = GlowWidth - 1; inset >= 0; inset--)
                {
                    var strength = 1.0 - inset / (double)GlowWidth;
                    DrawEdge(graphics, inset, 1, GlowColor, (int)(230 * strength * strength));
                }

                DrawEdge(graphics, 0, 2, GlowColor, 255);
            }
        }

        UpdateLayer(bitmap);
    }

    private void DrawEdge(Graphics graphics, int inset, int thickness, Color color, int alpha)
    {
        using var brush = new SolidBrush(Color.FromArgb(alpha, color));
        var width = Width - 2 * inset;
        var height = Height - 2 * inset;

        if (width <= 0 || height <= 0)
            return;

        graphics.FillRectangle(brush, inset, inset, width, thickness);
        graphics.FillRectangle(brush, inset, Height - inset - thickness, width, thickness);
        graphics.FillRectangle(brush, inset, inset + thickness, thickness, height - 2 * thickness);
        graphics.FillRectangle(brush, Width - inset - thickness, inset + thickness, thickness, height - 2 * thickness);
    }

    private void UpdateLayer(Bitmap bitmap)
    {
        var screenDc = Native.GetDC(IntPtr.Zero);
        var memoryDc = Native.CreateCompatibleDC(screenDc);
        var hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
        var oldBitmap = Native.SelectObject(memoryDc, hBitmap);

        try
        {
            var size = new Native.SIZE { Cx = bitmap.Width, Cy = bitmap.Height };
            var source = new Native.POINT { X = 0, Y = 0 };
            var position = new Native.POINT { X = Left, Y = Top };
            var blend = new Native.BLENDFUNCTION { BlendOp = Native.AC_SRC_OVER, SourceConstantAlpha = 255, AlphaFormat = Native.AC_SRC_ALPHA };

            Native.UpdateLayeredWindow(Handle, screenDc, ref position, ref size, memoryDc, ref source, 0, ref blend, Native.ULW_ALPHA);
        }
        finally
        {
            Native.SelectObject(memoryDc, oldBitmap);
            Native.DeleteObject(hBitmap);
            Native.DeleteDC(memoryDc);
            Native.ReleaseDC(IntPtr.Zero, screenDc);
        }
    }
}
