// Lists visible top-level windows with titles and their program, finds the window of a target (a program by its process
// name, or a title pattern with * = any text, case-insensitive) and moves a window onto the virtual display: maximized,
// or for a borderless (fullscreen) window sized to the display. Gives the program name and the icon of a window's program.
// Depends on: Native.

using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace ds.FullscreenBend;

internal readonly record struct WindowEntry(IntPtr Handle, string Title, string Process);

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
                result.Add(new WindowEntry(handle, title, GetProcessName(processId)));

            return true;
        }, IntPtr.Zero);

        return result;
    }

    public static WindowEntry? FindFirst(string pattern)
    {
        var regex = ToRegex(pattern);

        foreach (var window in List())
        {
            if (MatchesPattern(regex, window.Title, window.Process))
                return window;
        }

        return null;
    }

    public static WindowEntry? FindTarget(string target, TargetKind kind)
    {
        foreach (var window in FindTargets(target, kind))
            return window;

        return null;
    }

    public static List<WindowEntry> FindTargets(string target, TargetKind kind)
    {
        if (target.Trim().Length == 0)
            return [];

        if (kind == TargetKind.Pattern)
        {
            var regex = ToRegex(target);
            return List().Where(window => MatchesPattern(regex, window.Title, window.Process)).ToList();
        }

        return List().Where(window => string.Equals(window.Process, target, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static bool IsOn(IntPtr handle, Rectangle bounds)
    {
        if (!Native.GetWindowRect(handle, out var rect))
            return false;

        return bounds.Contains(new Point((rect.Left + rect.Right) / 2, (rect.Top + rect.Bottom) / 2));
    }

    public static string GetProcessName(uint processId)
    {
        try
        {
            using var process = Process.GetProcessById((int)processId);
            return process.ProcessName;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return "";
        }
    }

    public static (string Name, string Path) DescribeProgram(IntPtr handle)
    {
        Native.GetWindowThreadProcessId(handle, out var processId);

        try
        {
            using var process = Process.GetProcessById((int)processId);
            var path = "";

            try
            {
                path = process.MainModule?.FileName ?? "";
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
            }

            var name = path.Length > 0 ? FileVersionInfo.GetVersionInfo(path).FileDescription : null;
            return (string.IsNullOrWhiteSpace(name) ? process.ProcessName : name!, path);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FileNotFoundException)
        {
            return ("", "");
        }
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

        // Maximized: the frame lies a little outside the display, but every edge of the display must be covered (a
        // window maximized 47 px too low passed before).
        if (Native.IsZoomed(handle))
            return rect.Left <= bounds.Left && rect.Top <= bounds.Top && rect.Right >= bounds.Right && rect.Bottom >= bounds.Bottom
                && rect.Right - rect.Left - bounds.Width <= 32 && rect.Bottom - rect.Top - bounds.Height <= 32;

        return rect.Left == bounds.Left && rect.Top == bounds.Top && rect.Right == bounds.Right && rect.Bottom == bounds.Bottom;
    }

    public static bool IsBorderless(IntPtr handle)
    {
        var style = Native.GetWindowLongPtr(handle, Native.GWL_STYLE).ToInt64();

        return (style & Native.WS_CAPTION) != Native.WS_CAPTION;
    }

    // A pattern matches the whole window title or the program name (with or without ".exe").
    public static bool MatchesPattern(Regex regex, string title, string process)
    {
        return regex.IsMatch(title) || process.Length > 0 && (regex.IsMatch(process) || regex.IsMatch(process + ".exe"));
    }

    public static Regex ToRegex(string pattern)
    {
        var expression = "^" + Regex.Escape(pattern.Trim()).Replace("\\*", ".*") + "$";

        return new Regex(expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    public static string GetTitle(IntPtr handle)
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
