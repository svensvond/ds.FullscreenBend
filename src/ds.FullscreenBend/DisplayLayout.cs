// Geometry of one run: physical main display, the usable band (full height or above/below the taskbar),
// the virtual display and the mirror area on the main display.
// Virtual width = share of the main display width, rounded to a multiple of 8; the mirror area has exactly the virtual size.
// As a movable window ("Floating") the virtual display has the window's inner size and the area lies where the window
// is (kept on the main display, below its title bar); the area moves with the window (MirrorArea is updated).
// The virtual display sits outside all real displays on the chosen side (top-aligned), so Citrix can combine it with its neighbour.
// Without full height the band follows the monitor work area (keeps the taskbar space even while Explorer has pushed the
// taskbar aside for a covering window); the taskbar position is only a fallback.
// Depends on: Native (taskbar position), VirtualDisplay (current bounds), WinForms Screen (primary display, work area, PerMonitorV2).

using System.Drawing;

namespace ds.FullscreenBend;

internal sealed class DisplayLayout
{
    public required Rectangle PhysicalBounds { get; init; }

    public required string VirtualDeviceName { get; init; }

    public required Rectangle VirtualBounds { get; init; }

    public required Rectangle MirrorArea { get; set; }

    public required bool MirrorOnLeft { get; init; }

    public bool Floating { get; init; }

    public static Rectangle GetPhysicalBounds()
    {
        var primary = Screen.PrimaryScreen ?? throw new InvalidOperationException("No primary display found.");

        return VirtualDisplay.GetBounds(primary.DeviceName) ?? primary.Bounds;
    }

    public static Rectangle GetBand(Rectangle physical)
    {
        var workArea = Screen.FromRectangle(physical).WorkingArea;

        if (workArea.Top > physical.Top || workArea.Bottom < physical.Bottom)
            return Rectangle.FromLTRB(physical.Left, Math.Max(physical.Top, workArea.Top), physical.Right, Math.Min(physical.Bottom, workArea.Bottom));

        var data = new Native.APPBARDATA { CbSize = System.Runtime.InteropServices.Marshal.SizeOf<Native.APPBARDATA>() };
        var state = (int)Native.SHAppBarMessage(Native.ABM_GETSTATE, ref data);

        if ((state & Native.ABS_AUTOHIDE) != 0 || Native.SHAppBarMessage(Native.ABM_GETTASKBARPOS, ref data) == UIntPtr.Zero)
            return physical;

        var taskbar = Rectangle.FromLTRB(data.Rc.Left, data.Rc.Top, data.Rc.Right, data.Rc.Bottom);

        if (!taskbar.IntersectsWith(physical))
            return physical;

        return data.Edge switch
        {
            Native.ABE_BOTTOM => Rectangle.FromLTRB(physical.Left, physical.Top, physical.Right, Math.Min(physical.Bottom, taskbar.Top)),
            Native.ABE_TOP => Rectangle.FromLTRB(physical.Left, Math.Max(physical.Top, taskbar.Bottom), physical.Right, physical.Bottom),
            _ => physical
        };
    }

    public static Size GetVirtualSize(Rectangle physical, Rectangle band, BendConfig config)
    {
        return config.Floating ? new Size(config.WindowWidth, config.WindowHeight) : GetVirtualSize(physical, band, config.Percent);
    }

    public static Rectangle GetWindowArea(Rectangle band, BendConfig config)
    {
        var width = Math.Min(config.WindowWidth, band.Width);
        var height = Math.Min(config.WindowHeight, band.Height - FloatingFrameWindow.TitleHeight);
        var x = config.WindowX < 0 ? band.Left + (band.Width - width) / 2 : config.WindowX;
        var y = config.WindowY < 0 ? band.Top + (band.Height - height) / 2 : config.WindowY;

        x = Math.Clamp(x, band.Left - width + 200, band.Right - 200);
        y = Math.Clamp(y, band.Top + FloatingFrameWindow.TitleHeight, band.Bottom - 100);

        return new Rectangle(x, y, config.WindowWidth, config.WindowHeight);
    }

    public static Size GetVirtualSize(Rectangle physical, Rectangle band, int percent)
    {
        var width = (int)Math.Round(physical.Width * percent / 100.0 / 8) * 8;

        return new Size(width, band.Height);
    }

    public static List<Rectangle> GetRealScreens(Rectangle physical, string? virtualDeviceName)
    {
        var screens = Screen.AllScreens
            .Where(screen => virtualDeviceName == null || !string.Equals(screen.DeviceName, virtualDeviceName, StringComparison.OrdinalIgnoreCase))
            .Select(screen => screen.Bounds)
            .Where(bounds => bounds != physical)
            .ToList();

        screens.Add(physical);
        return screens;
    }

    public static Rectangle GetVirtualTarget(Rectangle physical, Size size, string? virtualDeviceName, bool mirrorOnLeft)
    {
        var screens = GetRealScreens(physical, virtualDeviceName);

        if (mirrorOnLeft)
        {
            var leftmost = screens.MinBy(bounds => bounds.Left);
            return new Rectangle(new Point(leftmost.Left - size.Width, leftmost.Top), size);
        }

        var rightmost = screens.MaxBy(bounds => bounds.Right);
        return new Rectangle(new Point(rightmost.Right, rightmost.Top), size);
    }

    public static Rectangle GetMirrorArea(Rectangle physical, Rectangle band, int width, bool mirrorOnLeft)
    {
        var left = mirrorOnLeft ? physical.Left : physical.Right - width;

        return new Rectangle(left, band.Top, width, band.Height);
    }

    public static DisplayLayout Create(Rectangle physical, Rectangle band, string virtualDeviceName, Rectangle virtualBounds, BendConfig config)
    {
        var mirrorOnLeft = config.MirrorOnLeft;
        var area = config.Floating ? GetWindowArea(band, config) : GetMirrorArea(physical, band, virtualBounds.Width, mirrorOnLeft);

        Log.Verbose($"Physical {physical}, band {band}, virtual {virtualDeviceName} {virtualBounds}, mirror {area}.");

        return new DisplayLayout
        {
            PhysicalBounds = physical,
            VirtualDeviceName = virtualDeviceName,
            VirtualBounds = virtualBounds,
            MirrorArea = area,
            MirrorOnLeft = mirrorOnLeft,
            Floating = config.Floating
        };
    }
}
