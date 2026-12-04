// Borderless, non-activating normal window over the mirror area (frame and splitter are owned by it). Reserves the area
// (plus the splitter bar) as an app bar so maximized local windows use only the rest; other windows may cover it. When the
// app on the virtual display gets the focus it comes to the front. With taskbar overlapping it is topmost only while the
// app has the focus: then it moves back above the taskbar only when the taskbar is actually in front of it, and gives up
// after repeated attempts so it never fights Explorer; a click into the area (app focused) puts it above the taskbar again.
// After an Explorer restart (TaskbarCreated) it registers the app bar again.
// Depends on: Native, DisplayLayout, DesktopMirror (rendering), MouseRouter (cursor switching), SplitterWindow (bar width).

namespace ds.FullscreenBend;

internal sealed class MirrorWindow : Form
{
    private readonly DisplayLayout _layout;
    private readonly bool _aboveTaskbar;
    private const int MaxRaises = 5;
    private static readonly int TaskbarCreatedMessage = (int)Native.RegisterWindowMessage("TaskbarCreated");
    private static readonly TimeSpan RaiseWindow = TimeSpan.FromSeconds(30);

    private readonly System.Windows.Forms.Timer _zOrderTimer = new() { Interval = 1000 };
    private readonly List<DateTime> _raises = [];
    private DesktopMirror? _mirror;
    private MouseRouter? _router;
    private bool _appBarRegistered;
    private bool _topmost;
    private IntPtr _foregroundHook;
    private Native.WinEventProc? _foregroundProc;

    public MirrorWindow(DisplayLayout layout, bool aboveTaskbar)
    {
        _layout = layout;
        _aboveTaskbar = aboveTaskbar;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = false;
        BackColor = Color.Black;
        Text = "ds.FullscreenBend";
        Bounds = layout.MirrorArea;

        _zOrderTimer.Tick += (_, _) => KeepOnTop();
    }

    public MouseRouter? Router => _router;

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


    // --- Lifecycle

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        RegisterAppBar();
        Bounds = _layout.MirrorArea;

        _mirror = new DesktopMirror(_layout, Handle);
        _mirror.Start();

        _router = new MouseRouter(_layout, Handle);
        _router.AreaPressed += () => BeginInvoke(OnAreaPressed);
        _router.Install();

        _foregroundProc = (_, _, _, _, _, _, _) => OnForegroundChanged();
        _foregroundHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _foregroundProc, 0, 0, Native.WINEVENT_OUTOFCONTEXT);
        OnForegroundChanged();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _zOrderTimer.Stop();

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
            _raises.Clear();
        }

        base.WndProc(ref m);
    }


    // --- Z-order

    private void OnForegroundChanged()
    {
        if (!IsHandleCreated || _router == null)
            return;

        if (_router.AppHasFocus())
        {
            if (_aboveTaskbar)
            {
                _topmost = true;
                _raises.Clear();
                _zOrderTimer.Start();
            }

            Native.SetWindowPos(Handle, _aboveTaskbar ? Native.HWND_TOPMOST : Native.HWND_TOP, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            return;
        }

        if (!_topmost)
            return;

        _topmost = false;
        _zOrderTimer.Stop();
        Native.SetWindowPos(Handle, Native.HWND_NOTOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);

        var foreground = Native.GetForegroundWindow();

        if (foreground != IntPtr.Zero && foreground != Handle && (Native.GetWindowLongPtr(foreground, Native.GWL_EXSTYLE).ToInt64() & Native.WS_EX_TOPMOST) == 0)
            Native.SetWindowPos(Handle, foreground, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
    }

    private void OnAreaPressed()
    {
        if (!IsHandleCreated || _router == null || !_aboveTaskbar || !_router.AppHasFocus())
            return;

        _topmost = true;
        _raises.Clear();
        _zOrderTimer.Start();

        if (!IsBelowTaskbar())
            return;

        Log.Verbose("Click into the area; mirror window raised above the taskbar again.");
        Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
    }

    private void KeepOnTop()
    {
        if (!_topmost || !IsBelowTaskbar())
            return;

        var now = DateTime.UtcNow;
        _raises.RemoveAll(time => now - time > RaiseWindow);

        if (_raises.Count >= MaxRaises)
        {
            _zOrderTimer.Stop();
            Log.Warning("Taskbar keeps coming to the front; stopped raising the mirror window above it.");
            return;
        }

        _raises.Add(now);
        Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
    }

    private bool IsBelowTaskbar()
    {
        var taskbar = Native.FindWindow("Shell_TrayWnd", null);

        if (taskbar == IntPtr.Zero)
            return false;

        for (var window = Native.GetWindow(Handle, Native.GW_HWNDPREV); window != IntPtr.Zero; window = Native.GetWindow(window, Native.GW_HWNDPREV))
        {
            if (window == taskbar)
                return true;
        }

        return false;
    }


    // --- App bar

    private void RegisterAppBar()
    {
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
