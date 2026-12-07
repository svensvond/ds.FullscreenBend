// Borderless, non-activating normal window over the mirror area (frame and splitter are owned by it). Reserving the area
// as an app bar (maximized local windows use only the rest) is switched off by ReserveArea: the app bar edge counts as a
// screen edge for Windows snap; other windows may cover the area. When the app on the virtual display gets the focus it
// comes to the front. A window dropped on the area is moved for the mouse router (MouseRouter); while one would be
// moved between area and monitor, WindowFade makes it half see-through and the area edge lights up (DropHighlightWindow).
// After an Explorer restart (TaskbarCreated) it registers the app bar again. As a movable window it has a taskbar button
// of its own (minimizing it hides the area and its frame; the mouse router rests meanwhile).
// Depends on: Native, DisplayLayout, DesktopMirror (rendering), MouseRouter (cursor switching), WindowFade, DropHighlightWindow,
// SplitterWindow (bar width).

namespace ds.FullscreenBend;

internal sealed class MirrorWindow : Form
{
    private const int WS_EX_APPWINDOW = 0x00040000;

    private readonly DisplayLayout _layout;
    private static readonly bool ReserveArea = false;
    private static readonly int TaskbarCreatedMessage = (int)Native.RegisterWindowMessage("TaskbarCreated");

    private DesktopMirror? _mirror;

    private MouseRouter? _router;
    private WindowFade? _fade;
    private DropHighlightWindow? _highlight;
    private System.Windows.Forms.Timer? _hintTimer;
    private bool _appBarRegistered;
    private IntPtr _foregroundHook;
    private Native.WinEventProc? _foregroundProc;

    public MirrorWindow(DisplayLayout layout)
    {
        _layout = layout;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = false;
        BackColor = Color.Black;
        Text = "ds.FullscreenBend";
        Bounds = layout.MirrorArea;

        if (layout.Floating)
        {
            ShowInTaskbar = true;
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
        }
    }

    public MouseRouter? Router => _router;

    public (double DelayMs, int Fps) Stats => _mirror?.Stats ?? (0, 0);

    public event Action<IntPtr>? WindowDraggedOut;

    public event Action? AreaClicked;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= _layout?.Floating == true ? WS_EX_APPWINDOW | Native.WS_EX_NOACTIVATE : Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
            return parameters;
        }
    }


    // --- Lifecycle

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (_router != null)
            _router.Suspended = WindowState == FormWindowState.Minimized;
    }

    private void ShowHint()
    {
        var window = _router?.GetHintWindow(Cursor.Position) ?? IntPtr.Zero;
        _fade?.Show(window);

        if (window != IntPtr.Zero)
            _highlight?.ShowAt(_layout.MirrorArea, this);
        else
            _highlight?.HideEdge();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        RegisterAppBar();
        Bounds = _layout.MirrorArea;

        _mirror = new DesktopMirror(_layout, Handle);
        _mirror.Start();

        _router = new MouseRouter(_layout, Handle);
        _router.WindowDropped += (window, bounds) => BeginInvoke(async () =>
        {
            for (var wait = 0; wait < 30 && MouseRouter.IsMoving(window); wait++)
                await Task.Delay(10);

            Native.SetWindowPos(window, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height, Native.SWP_NOZORDER);
        });
        _router.WindowDraggedOut += window => BeginInvoke(() => WindowDraggedOut?.Invoke(window));
        _router.AreaClicked += () => BeginInvoke(() => AreaClicked?.Invoke());
        _router.Install();

        _fade = new WindowFade();
        _hintTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _highlight = new DropHighlightWindow();
        _hintTimer.Tick += (_, _) => ShowHint();
        _hintTimer.Start();

        _foregroundProc = (_, _, _, _, _, _, _) => OnForegroundChanged();
        _foregroundHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _foregroundProc, 0, 0, Native.WINEVENT_OUTOFCONTEXT);
        OnForegroundChanged();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _hintTimer?.Dispose();
        _hintTimer = null;

        _fade?.Show(IntPtr.Zero);
        _fade = null;

        _highlight?.Close();
        _highlight?.Dispose();
        _highlight = null;

        if (_foregroundHook != IntPtr.Zero)
        {
            Native.UnhookWinEvent(_foregroundHook);
            _foregroundHook = IntPtr.Zero;
        }

        _router?.Dispose();
        _router = null;

        _mirror?.Dispose();
        _mirror = null;

        UnregisterAppBar();

        base.OnFormClosing(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == TaskbarCreatedMessage && IsHandleCreated)
        {
            Log.Write("Taskbar recreated; registering the mirror area again.");
            _appBarRegistered = false;
            RegisterAppBar();
            Bounds = _layout.MirrorArea;
        }

        base.WndProc(ref m);
    }


    // --- Z-order

    private void OnForegroundChanged()
    {
        if (!IsHandleCreated || _router == null)
            return;

        var appFocused = _router.AppHasFocus();
        var foreground = Native.GetForegroundWindow();
        Log.Verbose($"Foreground changed to 0x{foreground.ToInt64():X} \"{WindowFinder.GetTitle(foreground)}\"; app focus {appFocused}.");

        if (appFocused)
            Native.SetWindowPos(Handle, Native.HWND_TOP, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
    }


    // --- App bar

    private void RegisterAppBar()
    {
        if (!ReserveArea)
            return;

        var data = CreateAppBarData();
        data.CallbackMessage = Native.RegisterWindowMessage("FullscreenBendAppBar");
        Native.SHAppBarMessage(Native.ABM_NEW, ref data);
        _appBarRegistered = true;

        var width = _layout.MirrorArea.Width + SplitterWindow.BarWidth;

        data.Edge = _layout.MirrorOnLeft ? Native.ABE_LEFT : Native.ABE_RIGHT;
        data.Rc = new Native.RECT
        {
            Left = _layout.MirrorOnLeft ? _layout.MirrorArea.Left : _layout.MirrorArea.Left - SplitterWindow.BarWidth,
            Top = _layout.MirrorArea.Top,
            Right = _layout.MirrorOnLeft ? _layout.MirrorArea.Right + SplitterWindow.BarWidth : _layout.MirrorArea.Right,
            Bottom = _layout.MirrorArea.Bottom
        };

        Native.SHAppBarMessage(Native.ABM_QUERYPOS, ref data);

        if (_layout.MirrorOnLeft)
            data.Rc.Right = data.Rc.Left + width;
        else
            data.Rc.Left = data.Rc.Right - width;

        Native.SHAppBarMessage(Native.ABM_SETPOS, ref data);
    }

    private void UnregisterAppBar()
    {
        if (!_appBarRegistered)
            return;

        var data = CreateAppBarData();
        Native.SHAppBarMessage(Native.ABM_REMOVE, ref data);
        _appBarRegistered = false;
    }

    private Native.APPBARDATA CreateAppBarData()
    {
        return new Native.APPBARDATA
        {
            CbSize = System.Runtime.InteropServices.Marshal.SizeOf<Native.APPBARDATA>(),
            HWnd = Handle
        };
    }
}
