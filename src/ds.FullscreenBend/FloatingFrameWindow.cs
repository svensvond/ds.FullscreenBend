// Frame of the area as a movable window: a thin title bar above the area (program name and size, switch "Immer oben")
// and grips at the edges and corners; the area itself shows through (window region with a hole), so clicks reach the
// mirror window. Moving at the title bar moves the area along at once (Moving); a new size is reported on letting go
// (Resized, width rounded to a multiple of 8); while the edge is dragged, Sizing lets the stretched picture follow at once. With a fixed size the edges do not resize.
// Maximize (button, double-click on the title, Win+Up) is only requested (MaximizeRequested); the controller sets the size. Owned by the mirror window.
// Depends on: Native, DisplayLayout, BendConfig (minimum size), AppTheme (accent), Texts.

using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal sealed class FloatingFrameWindow : Form
{
    public const int TitleHeight = 28;
    public const int Grip = 6;

    private const int WM_NCHITTEST = 0x0084;
    private const int WM_GETMINMAXINFO = 0x0024;
    private const int WM_ENTERSIZEMOVE = 0x0231;
    private const int WM_EXITSIZEMOVE = 0x0232;
    private const int WM_MOVE = 0x0003;
    private const int WM_SYSCOMMAND = 0x0112;
    private const int WM_NCLBUTTONDBLCLK = 0x00A3;
    private const int SC_MAXIMIZE = 0xF030;
    private const int SC_RESTORE = 0xF120;
    private const int HTCLIENT = 1;
    private const int HTCAPTION = 2;
    private const int HTNOWHERE = 0;
    private const int HTLEFT = 10;
    private const int HTRIGHT = 11;
    private const int HTTOP = 12;
    private const int HTTOPLEFT = 13;
    private const int HTTOPRIGHT = 14;
    private const int HTBOTTOM = 15;
    private const int HTBOTTOMLEFT = 16;
    private const int HTBOTTOMRIGHT = 17;

    private static readonly Color BarColor = Color.FromArgb(38, 42, 48);
    private static readonly Color TextColor = Color.FromArgb(188, 196, 206);
    private static readonly Color MutedColor = Color.FromArgb(146, 156, 168);

    private readonly bool _fixedSize;
    private Size _startSize;
    private bool _inSizeMove;
    private bool _topmost;
    private string _caption = "";

    public FloatingFrameWindow(Rectangle area, bool fixedSize, bool topmost)
    {
        _fixedSize = fixedSize;
        _topmost = topmost;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = topmost;
        BackColor = BarColor;
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9f);
        Bounds = FromArea(area);
    }

    public event Action? DragStarted;

    public event Action? DragEnded;

    public event Action<Rectangle>? Moving;

    public event Action<Rectangle>? Moved;

    public event Action<Rectangle>? Sizing;

    public event Action<Rectangle>? Resized;

    public event Action<bool>? TopmostChanged;

    public event Action? MinimizeRequested;

    public event Action? MaximizeRequested;

    private enum TitleButton { None, Pin, Minimize, Maximize, Close }

    private bool _maximized;

    private TitleButton _hover;
    private TitleButton _pressed;

    public event Action? CloseRequested;

    public bool Locked { get; set; }

    public string Caption
    {
        get => _caption;
        set
        {
            _caption = value;
            Invalidate();
        }
    }

    public bool Maximized
    {
        get => _maximized;
        set
        {
            _maximized = value;
            Invalidate();
        }
    }

    public Rectangle Area => ToArea(Bounds);

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
            return parameters;
        }
    }

    public static Rectangle FromArea(Rectangle area)
    {
        return new Rectangle(area.Left - Grip, area.Top - TitleHeight, area.Width + 2 * Grip, area.Height + TitleHeight + Grip);
    }

    private static Rectangle ToArea(Rectangle frame)
    {
        return new Rectangle(frame.Left + Grip, frame.Top + TitleHeight, frame.Width - 2 * Grip, frame.Height - TitleHeight - Grip);
    }

    public void SetTopmost(bool topmost)
    {
        _topmost = topmost;
        TopMost = topmost;
        Invalidate();
    }


    // --- Shape and painting

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);

        var region = new Region(new Rectangle(0, 0, Width, Height));
        region.Exclude(new Rectangle(Grip, TitleHeight, Width - 2 * Grip, Height - TitleHeight - Grip));
        Region = region;
        Invalidate();

        if (_inSizeMove && Area.Size != _startSize)
            Sizing?.Invoke(Area);

        // Maximized by Windows itself (a way not caught below): back to normal, then maximized the own way, so the
        // virtual display follows.
        if (WindowState == FormWindowState.Maximized)
            BeginInvoke(() =>
            {
                WindowState = FormWindowState.Normal;
                RequestMaximize(true);
            });
    }

    private Rectangle PinRectangle
    {
        get
        {
            var width = TextRenderer.MeasureText(Texts.Get("Topmost"), Font).Width + 26;
            return new Rectangle(MinimizeRectangle.Left - width - 6, 5, width, TitleHeight - 10);
        }
    }

    private Rectangle CloseRectangle => new(Width - Grip - 30, 2, 30, TitleHeight - 4);

    private Rectangle MaximizeRectangle => new(CloseRectangle.Left - 30, 2, 30, TitleHeight - 4);

    private Rectangle MinimizeRectangle => new((_fixedSize ? CloseRectangle : MaximizeRectangle).Left - 30, 2, 30, TitleHeight - 4);

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var accent = Color.FromArgb(AppTheme.Accent.R, AppTheme.Accent.G, AppTheme.Accent.B);

        using (var edge = new Pen(Color.FromArgb(150, accent)))
            graphics.DrawRectangle(edge, 0, 0, Width - 1, Height - 1);

        using (var icon = new SolidBrush(accent))
            graphics.FillRectangle(icon, Grip + 4, (TitleHeight - 10) / 2, 10, 10);

        var pin = PinRectangle;
        var size = _inSizeMove && ToArea(Bounds).Size != _startSize ? $"{ToArea(Bounds).Width / 8 * 8} × {ToArea(Bounds).Height}" : null;
        var text = size == null ? _caption : $"{Texts.Get("NewSize")} {size}";
        var textBox = new Rectangle(Grip + 22, 0, pin.Left - Grip - 28, TitleHeight);
        TextRenderer.DrawText(graphics, text, Font, textBox, size == null ? TextColor : accent, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        using var pinPath = RoundedRectangle(pin, 4);
        PaintButtonSurface(graphics, TitleButton.Pin, pinPath);

        if (_topmost)
        {
            using var fill = new SolidBrush(accent);
            graphics.FillPath(fill, pinPath);
        }

        var pinColor = _topmost ? Color.FromArgb(30, 31, 34) : MutedColor;
        using (var pen = new Pen(pinColor, 1.3f))
        {
            var x = pin.Left + 9;
            var y = pin.Top + 3;
            graphics.DrawLine(pen, x - 3, y, x + 3, y);
            graphics.DrawLine(pen, x, y + 7, x, y + 12);
            graphics.DrawPolygon(pen, [new Point(x - 2, y), new Point(x - 2, y + 4), new Point(x - 4, y + 7), new Point(x + 4, y + 7), new Point(x + 2, y + 4), new Point(x + 2, y)]);
        }

        TextRenderer.DrawText(graphics, Texts.Get("Topmost"), Font, new Rectangle(pin.Left + 16, pin.Top, pin.Width - 18, pin.Height), pinColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        var minimize = MinimizeRectangle;
        var close = CloseRectangle;

        using (var minimizePath = RoundedRectangle(Rectangle.Inflate(minimize, -2, -3), 4))
            PaintButtonSurface(graphics, TitleButton.Minimize, minimizePath);

        using (var closePath = RoundedRectangle(Rectangle.Inflate(close, -2, -3), 4))
            PaintButtonSurface(graphics, TitleButton.Close, closePath);

        var middle = TitleHeight / 2;
        using var glyph = new Pen(_hover == TitleButton.Close ? Color.White : TextColor, 1.3f);
        using var minimizeGlyph = new Pen(TextColor, 1.3f);

        if (_pressed == TitleButton.Minimize && _hover == TitleButton.Minimize)
            minimize.Offset(0, 1);

        if (_pressed == TitleButton.Close && _hover == TitleButton.Close)
            close.Offset(0, 1);

        graphics.DrawLine(minimizeGlyph, minimize.Left + 10, middle + minimize.Top - 2, minimize.Right - 10, middle + minimize.Top - 2);

        if (!_fixedSize)
            PaintMaximize(graphics, minimizeGlyph);

        graphics.DrawLine(glyph, close.Left + 10, middle - 5 + close.Top - 2, close.Right - 10, middle + 5 + close.Top - 2);
        graphics.DrawLine(glyph, close.Left + 10, middle + 5 + close.Top - 2, close.Right - 10, middle - 5 + close.Top - 2);
    }

    // Maximize: one square; restore (while maximized): a smaller square with a second one behind it.
    private void PaintMaximize(Graphics graphics, Pen pen)
    {
        var maximize = MaximizeRectangle;

        using (var path = RoundedRectangle(Rectangle.Inflate(maximize, -2, -3), 4))
            PaintButtonSurface(graphics, TitleButton.Maximize, path);

        if (_pressed == TitleButton.Maximize && _hover == TitleButton.Maximize)
            maximize.Offset(0, 1);

        var x = maximize.Left + maximize.Width / 2;
        var y = TitleHeight / 2 + maximize.Top - 2;

        if (!_maximized)
        {
            graphics.DrawRectangle(pen, x - 5, y - 5, 10, 10);
            return;
        }

        graphics.DrawRectangle(pen, x - 5, y - 3, 8, 8);
        graphics.DrawLine(pen, x - 3, y - 5, x + 5, y - 5);
        graphics.DrawLine(pen, x + 5, y - 5, x + 5, y + 3);
    }

    private void PaintButtonSurface(Graphics graphics, TitleButton button, GraphicsPath path)
    {
        if (_hover != button)
            return;

        var pressed = _pressed == button;
        var color = button == TitleButton.Close
            ? (pressed ? Color.FromArgb(150, 30, 20) : Color.FromArgb(196, 43, 28))
            : Color.FromArgb(pressed ? 70 : 38, 255, 255, 255);

        using var fill = new SolidBrush(color);
        graphics.FillPath(fill, path);
    }

    private TitleButton ButtonAt(Point point)
    {
        return PinRectangle.Contains(point) ? TitleButton.Pin
            : MinimizeRectangle.Contains(point) ? TitleButton.Minimize
            : !_fixedSize && MaximizeRectangle.Contains(point) ? TitleButton.Maximize
            : CloseRectangle.Contains(point) ? TitleButton.Close
            : TitleButton.None;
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


    // --- Title buttons (hover, press, click)

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        SetHover(ButtonAt(e.Location));
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHover(TitleButton.None);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (e.Button == MouseButtons.Left)
        {
            _pressed = ButtonAt(e.Location);
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);

        if (e.Button != MouseButtons.Left)
            return;

        var pressed = _pressed;
        _pressed = TitleButton.None;
        Invalidate();

        if (pressed == TitleButton.None || ButtonAt(e.Location) != pressed)
            return;

        switch (pressed)
        {
            case TitleButton.Pin:
                TopmostChanged?.Invoke(!_topmost);
                break;
            case TitleButton.Minimize:
                SetHover(TitleButton.None);
                MinimizeRequested?.Invoke();
                break;
            case TitleButton.Maximize:
                RequestMaximize(!_maximized);
                break;
            case TitleButton.Close:
                CloseRequested?.Invoke();
                break;
        }
    }

    private void SetHover(TitleButton button)
    {
        if (button == _hover)
            return;

        _hover = button;
        Invalidate();
    }

    // Maximizing is done by the controller (new size of the virtual display); a request for the state the window is
    // already in does nothing.
    private void RequestMaximize(bool maximize)
    {
        if (_fixedSize || Locked || maximize == _maximized)
            return;

        MaximizeRequested?.Invoke();
    }


    // --- Moving and resizing (done by Windows through the hit test)

    protected override void WndProc(ref Message m)
    {
        switch (m.Msg)
        {
            case WM_NCHITTEST:
                m.Result = (IntPtr)HitTest(PointToClient(new Point(unchecked((short)(long)m.LParam), unchecked((short)((long)m.LParam >> 16)))));
                return;

            case WM_GETMINMAXINFO:
                base.WndProc(ref m);
                var info = Marshal.PtrToStructure<MinMaxInfo>(m.LParam);
                info.MinTrackSize = new Native.POINT { X = BendConfig.MinWindowWidth + 2 * Grip, Y = BendConfig.MinWindowHeight + TitleHeight + Grip };
                Marshal.StructureToPtr(info, m.LParam, false);
                return;

            // Double-click on the title and Win+Up/Down: Windows would only enlarge the frame.
            case WM_NCLBUTTONDBLCLK when (int)m.WParam == HTCAPTION:
                RequestMaximize(!_maximized);
                return;

            case WM_SYSCOMMAND when ((int)m.WParam & 0xFFF0) == SC_MAXIMIZE:
                RequestMaximize(true);
                return;

            case WM_SYSCOMMAND when ((int)m.WParam & 0xFFF0) == SC_RESTORE && _maximized:
                RequestMaximize(false);
                return;

            case WM_ENTERSIZEMOVE:
                _inSizeMove = true;
                _startSize = ToArea(Bounds).Size;
                DragStarted?.Invoke();
                break;

            case WM_MOVE:
                base.WndProc(ref m);

                if (_inSizeMove && ToArea(Bounds).Size == _startSize)
                    Moving?.Invoke(Area);

                return;

            case WM_EXITSIZEMOVE:
                base.WndProc(ref m);
                _inSizeMove = false;
                DragEnded?.Invoke();
                Invalidate();

                if (Area.Size != _startSize)
                    Resized?.Invoke(Area);
                else
                    Moved?.Invoke(Area);

                return;
        }

        base.WndProc(ref m);
    }

    private int HitTest(Point point)
    {
        if (Locked)
            return HTNOWHERE;

        if (ButtonAt(point) != TitleButton.None)
            return HTCLIENT;

        if (!_fixedSize)
        {
            var left = point.X < Grip;
            var right = point.X >= Width - Grip;
            var top = point.Y < 4;
            var bottom = point.Y >= Height - Grip;

            if (top && left) return HTTOPLEFT;
            if (top && right) return HTTOPRIGHT;
            if (bottom && left) return HTBOTTOMLEFT;
            if (bottom && right) return HTBOTTOMRIGHT;
            if (top) return HTTOP;
            if (bottom) return HTBOTTOM;
            if (left) return HTLEFT;
            if (right) return HTRIGHT;
        }

        return point.Y < TitleHeight ? HTCAPTION : HTNOWHERE;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MinMaxInfo
    {
        public Native.POINT Reserved;
        public Native.POINT MaxSize;
        public Native.POINT MaxPosition;
        public Native.POINT MinTrackSize;
        public Native.POINT MaxTrackSize;
    }
}
