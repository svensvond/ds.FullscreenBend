// Makes a dragged window half see-through (50 %) while letting it go (or crossing the edge of the virtual display) would
// move it between area and monitor; gives it back its own look as soon as that is no longer the case. A window that is
// layered already keeps its own transparency settings afterwards.
// Depends on: Native, Log.

namespace ds.FullscreenBend;

internal sealed class WindowFade
{
    private const byte Alpha = 128;

    private IntPtr _window;
    private bool _wasLayered;
    private byte _oldAlpha;
    private uint _oldKey;
    private uint _oldFlags;

    public void Show(IntPtr window)
    {
        if (window == _window)
            return;

        Restore();

        if (window == IntPtr.Zero)
            return;

        var style = Native.GetWindowLongPtr(window, Native.GWL_EXSTYLE).ToInt64();
        _wasLayered = (style & Native.WS_EX_LAYERED) != 0;

        if (_wasLayered && !Native.GetLayeredWindowAttributes(window, out _oldKey, out _oldAlpha, out _oldFlags))
            return;

        if (!_wasLayered)
            Native.SetWindowLongPtr(window, Native.GWL_EXSTYLE, new IntPtr(style | Native.WS_EX_LAYERED));

        if (Native.SetLayeredWindowAttributes(window, 0, Alpha, Native.LWA_ALPHA))
        {
            _window = window;
            Log.Verbose($"Window 0x{window.ToInt64():X} faded while it would change over.");
        }
        else if (!_wasLayered)
            Native.SetWindowLongPtr(window, Native.GWL_EXSTYLE, new IntPtr(style));
    }

    private void Restore()
    {
        if (_window == IntPtr.Zero)
            return;

        var window = _window;
        _window = IntPtr.Zero;

        if (_wasLayered)
        {
            Native.SetLayeredWindowAttributes(window, _oldKey, _oldAlpha, _oldFlags);
            return;
        }

        var style = Native.GetWindowLongPtr(window, Native.GWL_EXSTYLE).ToInt64();
        Native.SetWindowLongPtr(window, Native.GWL_EXSTYLE, new IntPtr(style & ~(long)Native.WS_EX_LAYERED));
    }
}
