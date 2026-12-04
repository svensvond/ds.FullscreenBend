// Click-through accent frame with a light glow around a dragged window while letting it go (or crossing the edge of the
// virtual display) would move it between area and monitor. Topmost so it stays above the dragged window; follows it
// (moved only, redrawn when the size changes). Drawn with per-pixel alpha (layered window).
// Depends on: Native, AppTheme (accent).

using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ds.FullscreenBend;

internal sealed class WindowHintWindow : Form
{
    private const int Glow = 8;
    private const int Radius = 9;

    private Rectangle? _bounds;

    public WindowHintWindow()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE | Native.WS_EX_TRANSPARENT | Native.WS_EX_LAYERED | Native.WS_EX_TOPMOST;
            return parameters;
        }
    }

    public void ShowAround(Rectangle? window)
    {
        var bounds = window is { } rect ? Rectangle.Inflate(rect, Glow, Glow) : (Rectangle?)null;

        if (bounds == _bounds)
            return;

        var resized = bounds?.Size != _bounds?.Size;
        _bounds = bounds;

        if (bounds is not { } frame)
        {
            Hide();
            return;
        }

        if (resized)
            Render(frame);
        else
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, frame.X, frame.Y, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);

        if (!Visible)
            Show();
    }

    private void Render(Rectangle frame)
    {
        using var bitmap = new Bitmap(Math.Max(1, frame.Width), Math.Max(1, frame.Height), PixelFormat.Format32bppArgb);
        var accent = Color.FromArgb(AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            for (var inset = 0; inset < Glow - 2; inset++)
            {
                var strength = (inset + 1) / (double)(Glow - 1);
                using var glow = new Pen(Color.FromArgb((int)(90 * strength * strength), accent), 1);
                using var ring = RoundedRectangle(new Rectangle(inset, inset, frame.Width - 2 * inset - 1, frame.Height - 2 * inset - 1), Radius + Glow - inset);
                graphics.DrawPath(glow, ring);
            }

            using var pen = new Pen(accent, 2);
            using var edge = RoundedRectangle(new Rectangle(Glow - 1, Glow - 1, frame.Width - 2 * Glow + 1, frame.Height - 2 * Glow + 1), Radius);
            graphics.DrawPath(pen, edge);
        }

        UpdateLayer(bitmap, frame.Location);
    }

    private static GraphicsPath RoundedRectangle(Rectangle box, int radius)
    {
        var diameter = Math.Max(2, Math.Min(2 * radius, Math.Min(box.Width, box.Height)));
        var path = new GraphicsPath();
        path.AddArc(box.Left, box.Top, diameter, diameter, 180, 90);
        path.AddArc(box.Right - diameter, box.Top, diameter, diameter, 270, 90);
        path.AddArc(box.Right - diameter, box.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(box.Left, box.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void UpdateLayer(Bitmap bitmap, Point location)
    {
        var screenDc = Native.GetDC(IntPtr.Zero);
        var memoryDc = Native.CreateCompatibleDC(screenDc);
        var hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
        var oldBitmap = Native.SelectObject(memoryDc, hBitmap);

        try
        {
            var size = new Native.SIZE { Cx = bitmap.Width, Cy = bitmap.Height };
            var source = new Native.POINT { X = 0, Y = 0 };
            var position = new Native.POINT { X = location.X, Y = location.Y };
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
