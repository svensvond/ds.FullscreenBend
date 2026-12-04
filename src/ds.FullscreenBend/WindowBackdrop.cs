// Translucent, blurred window background (Windows 11 acrylic backdrop behind the WPF content) with rounded corners and
// dark frame. Windows before 11 22H2 keep an opaque background (AppTheme.Translucent stays false).
// Depends on: Native, AppTheme.

using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using Brushes = System.Windows.Media.Brushes;

namespace ds.FullscreenBend;

internal static class WindowBackdrop
{
    public static bool IsSupported => Environment.OSVersion.Version.Build >= 22621;

    public static void Enable(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        var source = HwndSource.FromHwnd(handle);

        if (handle == IntPtr.Zero || source?.CompositionTarget == null)
            return;

        var dark = 1;
        Native.DwmSetWindowAttribute(handle, Native.DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

        var corner = Native.DWMWCP_ROUND;
        Native.DwmSetWindowAttribute(handle, Native.DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));

        if (!IsSupported)
            return;

        if (WindowChrome.GetWindowChrome(window) is { } chrome)
            chrome.GlassFrameThickness = new Thickness(-1);

        source.CompositionTarget.BackgroundColor = Colors.Transparent;
        window.Background = Brushes.Transparent;

        var margins = new Native.MARGINS { Left = -1, Right = -1, Top = -1, Bottom = -1 };
        Native.DwmExtendFrameIntoClientArea(handle, ref margins);

        var backdrop = Native.DWMSBT_TRANSIENTWINDOW;

        if (Native.DwmSetWindowAttribute(handle, Native.DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int)) != 0)
            Log.Warning("Translucent window background is not available.");
    }
}
