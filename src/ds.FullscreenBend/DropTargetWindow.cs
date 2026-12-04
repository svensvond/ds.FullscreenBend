// Click-through outline over the mirror area while a dragged window would go onto the virtual display when let go: a
// dashed rounded rectangle in the accent colour where it will land, lightly filled, with "Loslassen: in den Bereich"
// above it (inside when there is no room). Owned by the mirror window, so it stays directly above the area and below the
// dragged window. Drawn with per-pixel alpha (layered window), redrawn only when the target changes.
// Depends on: Native, AppTheme (accent), Texts.

using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ds.FullscreenBend;

internal sealed class DropTargetWindow : Form
{
    private const int Radius = 8;
    private const int LabelHeight = 22;

    private Rectangle? _target;

    public DropTargetWindow(Rectangle area)
    {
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

    public void ShowTarget(Rectangle? target, Form owner)
    {
        if (target == _target)
            return;

        _target = target;

        if (target is not { } rect)
        {
            Hide();
            return;
        }

        Render(Rectangle.Intersect(new Rectangle(rect.X - Left, rect.Y - Top, rect.Width, rect.Height), new Rectangle(0, 0, Width, Height)));

        if (!Visible)
            Show(owner);
    }

    private void Render(Rectangle target)
    {
        using var bitmap = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), PixelFormat.Format32bppArgb);
        var accent = Color.FromArgb(AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var box = Rectangle.Inflate(target, -2, -2);

            if (box.Width > 2 * Radius && box.Height > 2 * Radius)
            {
                using var path = RoundedRectangle(box, Radius);
                using var fill = new SolidBrush(Color.FromArgb(26, accent));
                using var pen = new Pen(accent, 2) { DashStyle = DashStyle.Dash };

                graphics.FillPath(fill, path);
                graphics.DrawPath(pen, path);
            }

            using var font = new Font("Segoe UI Semibold", 9.5f);
            using var text = new SolidBrush(accent);
            var labelTop = box.Top - LabelHeight >= 0 ? box.Top - LabelHeight : box.Top + 6;
            graphics.DrawString(Texts.Get("DropHint"), font, text, box.Left + 10, labelTop + 2);
        }

        UpdateLayer(bitmap);
    }

    private static GraphicsPath RoundedRectangle(Rectangle box, int radius)
    {
        var diameter = 2 * radius;
        var path = new GraphicsPath();
        path.AddArc(box.Left, box.Top, diameter, diameter, 180, 90);
        path.AddArc(box.Right - diameter, box.Top, diameter, diameter, 270, 90);
        path.AddArc(box.Right - diameter, box.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(box.Left, box.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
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
