// Lists visible top-level windows with titles, matches title patterns (* = any text, case-insensitive)
// and moves a window onto the virtual display: maximized, or for a borderless (fullscreen) window sized to the display.
// Depends on: Native.

using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace ds.FullscreenBend;

internal readonly record struct WindowEntry(IntPtr Handle, string Title);

internal static class WindowFinder
{
    private const uint GW_OWNER = 4;
    private const int DWMWA_CLOAKED = 14;

    public static List<WindowEntry> List()
    {
        var ownProcess = (uint)Environment.ProcessId;
        var result = new List<WindowEntry>();

        Native.EnumWindows((handle, _) =>
        {
            if (!Native.IsWindowVisible(handle) || Native.GetWindow(handle, GW_OWNER) != IntPtr.Zero || IsCloaked(handle))
                return true;

            Native.GetWindowThreadProcessId(handle, out var processId);

            if (processId == ownProcess)
                return true;

            var title = GetTitle(handle);

            if (title.Length > 0 && title != "Program Manager")
                result.Add(new WindowEntry(handle, title));

            return true;
        }, IntPtr.Zero);

        return result;
    }

    public static WindowEntry? FindFirst(string pattern)
    {
        var regex = ToRegex(pattern);

        foreach (var window in List())
        {
            if (regex.IsMatch(window.Title))
                return window;
        }

        return null;
    }

    public static void MoveTo(IntPtr handle, Rectangle bounds)
    {
        if (IsBorderless(handle))
        {
            Native.SetWindowPos(handle, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height, Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
            return;
        }

        Native.ShowWindow(handle, Native.SW_RESTORE);
        Native.SetWindowPos(handle, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height, Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
        Native.ShowWindow(handle, Native.SW_MAXIMIZE);
    }

    public static bool Fills(IntPtr handle, Rectangle bounds)
    {
        if (!Native.GetWindowRect(handle, out var rect))
            return true;

        if (Native.IsZoomed(handle))
            return bounds.Contains(new Point((rect.Left + rect.Right) / 2, (rect.Top + rect.Bottom) / 2))
                && Math.Abs(rect.Right - rect.Left - bounds.Width) <= 32 && Math.Abs(rect.Bottom - rect.Top - bounds.Height) <= 32;

        return rect.Left == bounds.Left && rect.Top == bounds.Top && rect.Right == bounds.Right && rect.Bottom == bounds.Bottom;
    }

    private static bool IsBorderless(IntPtr handle)
    {
        var style = Native.GetWindowLongPtr(handle, Native.GWL_STYLE).ToInt64();

        return (style & Native.WS_CAPTION) != Native.WS_CAPTION;
    }

    public static Regex ToRegex(string pattern)
    {
        var expression = "^" + Regex.Escape(pattern.Trim()).Replace("\\*", ".*") + "$";

        return new Regex(expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static string GetTitle(IntPtr handle)
    {
        var length = Native.GetWindowTextLength(handle);

        if (length == 0)
            return "";

        var builder = new StringBuilder(length + 1);
        Native.GetWindowText(handle, builder, builder.Capacity);
        return builder.ToString();
    }

    private static bool IsCloaked(IntPtr handle)
    {
        return Native.DwmGetWindowAttribute(handle, DWMWA_CLOAKED, out var cloaked, sizeof(int)) == 0 && cloaked != 0;
    }
}
