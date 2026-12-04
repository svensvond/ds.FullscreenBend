// Plain dark, click-through window over the whole virtual display while the area runs: it hides the wallpaper around
// the app whatever the wallpaper settings are. It lies directly above the Windows desktop (Progman/WorkerW), below every
// other window there, never takes the focus and refuses to be raised. Desktop icons on the virtual display are hidden.
// Depends on: Native.

namespace ds.FullscreenBend;

internal sealed class BackdropWindow : Form
{
    private static readonly Color Background = Color.FromArgb(17, 19, 22);

    private bool _placing;

    public BackdropWindow(Rectangle bounds)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = false;
        BackColor = Background;
        Text = "ds.FullscreenBend backdrop";
        Bounds = bounds;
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

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Native.SetLayeredWindowAttributes(Handle, 0, 255, Native.LWA_ALPHA);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        PlaceAboveDesktop();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.WM_MOUSEACTIVATE)
        {
            m.Result = new IntPtr(Native.MA_NOACTIVATE);
            return;
        }

        if (m.Msg == Native.WM_WINDOWPOSCHANGING && !_placing)
        {
            var flags = (uint)System.Runtime.InteropServices.Marshal.ReadInt32(m.LParam, FlagsOffset);
            System.Runtime.InteropServices.Marshal.WriteInt32(m.LParam, FlagsOffset, (int)(flags | Native.SWP_NOZORDER));
        }

        base.WndProc(ref m);
    }

    private static int FlagsOffset => 2 * IntPtr.Size + 16;

    private void PlaceAboveDesktop()
    {
        var above = FindWindowAboveDesktop();

        if (above == IntPtr.Zero)
        {
            Log.Warning("Windows desktop not found; dark background of the virtual display stays where it is.");
            return;
        }

        _placing = true;
        Native.SetWindowPos(Handle, above, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        _placing = false;

        Log.Verbose($"Dark background on the virtual display placed below 0x{above.ToInt64():X} \"{WindowFinder.GetTitle(above)}\".");
    }

    private IntPtr FindWindowAboveDesktop()
    {
        var desktop = Native.FindWindow("Progman", null);

        if (desktop == IntPtr.Zero)
            return IntPtr.Zero;

        var window = Native.GetWindow(desktop, Native.GW_HWNDPREV);

        while (window != IntPtr.Zero && (window == Handle || IsDesktopPart(window)))
            window = Native.GetWindow(window, Native.GW_HWNDPREV);

        return window;
    }

    private static bool IsDesktopPart(IntPtr window)
    {
        var name = new System.Text.StringBuilder(64);
        Native.GetClassName(window, name, name.Capacity);
        return name.ToString() is "WorkerW" or "Progman";
    }
}
