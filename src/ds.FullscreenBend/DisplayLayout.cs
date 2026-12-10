// Geometry of one run: physical main display, the usable band (full height or above/below the taskbar),
// the virtual display and the mirror area on the main display.
// Virtual width = share of the main display width, rounded to a multiple of 8; the mirror area has exactly the virtual size.
// The strip lies on the chosen monitor (Monitor = device name; empty or gone = primary display).
// As a movable window ("Floating") the virtual display has the window's inner size and the area lies where the window
// is, on the real monitor under its centre (below its title bar); if the window does not fit on that monitor, the area is
// made smaller to fit and the picture is scaled down. The area moves with the window (MirrorArea is updated).
// The virtual display sits outside all real displays on the chosen side (top-aligned), so Citrix can combine it with its neighbour.
// Without full height the band follows the monitor work area (keeps the taskbar space even while Explorer has pushed the
// taskbar aside for a covering window); the taskbar position is only a fallback.
// The main display is the primary monitor; while the virtual display is made primary (DisplaySetup), it is the
// monitor that was primary before. Positions of the movable window are kept relative to the main display (Origin), so
// they stay right while all monitors are moved by the switch.
// Depends on: DisplaySetup, Native (taskbar position), VirtualDisplay (current bounds), WinForms Screen (primary display, work area, PerMonitorV2).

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

    public bool UltraLowLatency { get; init; }

    public static Rectangle GetPhysicalBounds()
    {
        var primary = (DisplaySetup.HostDevice is { } host ? Screen.AllScreens.FirstOrDefault(screen => string.Equals(screen.DeviceName, host, StringComparison.OrdinalIgnoreCase)) : null)
            ?? Screen.PrimaryScreen ?? throw new InvalidOperationException("No primary display found.");

        return GetScreenBounds(primary);
    }

    public static Rectangle GetPhysicalBounds(BendConfig config)
    {
        if (config.Floating || config.Monitor.Length == 0)
            return GetPhysicalBounds();

        return GetHostScreens().FirstOrDefault(screen => string.Equals(screen.Name, config.Monitor, StringComparison.OrdinalIgnoreCase)).Bounds is { IsEmpty: false } bounds
            ? bounds
            : GetPhysicalBounds();
    }

    // Refresh rate of the real monitor the area lies on (60 if unknown).
    public static int GetRefreshRate(Rectangle area)
    {
        var centre = new Point(area.Left + area.Width / 2, area.Top + area.Height / 2);
        var screens = GetHostScreens();
        var (name, _) = screens.FirstOrDefault(screen => screen.Bounds.Contains(centre));
        var rate = VirtualDisplay.GetRefreshRate(name ?? screens.FirstOrDefault().Name ?? "");

        return rate is >= 30 and <= 500 ? rate : 60;
    }

    public static Point Origin => GetPhysicalBounds().Location;

    public static void SetWindowPlace(BendConfig config, Point place)
    {
        var origin = Origin;
        config.WindowX = place.X - origin.X;
        config.WindowY = place.Y - origin.Y;
    }

    public static List<(string Name, Rectangle Bounds)> GetHostScreens()
    {
        var virtualDeviceName = VirtualDisplay.FindDeviceName();

        return Screen.AllScreens
            .Where(screen => virtualDeviceName == null || !string.Equals(screen.DeviceName, virtualDeviceName, StringComparison.OrdinalIgnoreCase))
            .Select(screen => (screen.DeviceName, GetScreenBounds(screen)))
            .ToList();
    }

    private static Rectangle GetScreenBounds(Screen screen)
    {
        return VirtualDisplay.GetBounds(screen.DeviceName) ?? screen.Bounds;
    }

    public static Rectangle GetHostScreen(Rectangle window)
    {
        var screens = GetHostScreens();
        var centre = new Point(window.Left + window.Width / 2, window.Top + window.Height / 2);

        if (screens.FirstOrDefault(screen => screen.Bounds.Contains(centre)).Bounds is { IsEmpty: false } under)
            return under;

        return screens.Count == 0
            ? GetPhysicalBounds()
            : screens.MinBy(screen => Distance(screen.Bounds, centre)).Bounds;
    }

    private static double Distance(Rectangle bounds, Point point)
    {
        var dx = Math.Max(0, Math.Max(bounds.Left - point.X, point.X - bounds.Right));
        var dy = Math.Max(0, Math.Max(bounds.Top - point.Y, point.Y - bounds.Bottom));
        return Math.Sqrt((double)dx * dx + (double)dy * dy);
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

    public static Rectangle GetWindowArea(BendConfig config)
    {
        var physical = GetPhysicalBounds();
        var main = GetBand(physical);
        var x = config.WindowX == BendConfig.NoPosition ? main.Left + (main.Width - config.WindowWidth) / 2 : physical.Left + config.WindowX;
        var y = config.WindowY == BendConfig.NoPosition ? main.Top + (main.Height - config.WindowHeight) / 2 : physical.Top + config.WindowY;
        var band = GetBand(GetHostScreen(new Rectangle(x, y, config.WindowWidth, config.WindowHeight)));
        var size = FitInto(band, config.WindowWidth, config.WindowHeight);

        // A window made smaller has its centre elsewhere: the host is the monitor that holds the centre of the window in
        // the size it gets there.
        foreach (var (_, bounds) in GetHostScreens())
        {
            var hostBand = GetBand(bounds);
            var hostSize = FitInto(hostBand, config.WindowWidth, config.WindowHeight);

            if (bounds.Contains(new Point(x + hostSize.Width / 2, y + hostSize.Height / 2)))
            {
                band = hostBand;
                size = hostSize;
                break;
            }
        }

        x = Math.Clamp(x, band.Left - size.Width + 200, band.Right - 200);
        y = Math.Clamp(y, band.Top + FloatingFrameWindow.TitleHeight, band.Bottom - 100);

        return new Rectangle(new Point(x, y), size);
    }

    public static Size FitInto(Rectangle band, int width, int height)
    {
        var fit = Math.Min(1.0, Math.Min(band.Width / (double)width, (band.Height - FloatingFrameWindow.TitleHeight) / (double)height));
        return new Size((int)(width * fit), (int)(height * fit));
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
        var area = config.Floating ? GetWindowArea(config) : GetMirrorArea(physical, band, virtualBounds.Width, mirrorOnLeft);

        Log.Verbose($"Physical {physical}, band {band}, virtual {virtualDeviceName} {virtualBounds}, mirror {area}.");

        return new DisplayLayout
        {
            PhysicalBounds = physical,
            VirtualDeviceName = virtualDeviceName,
            VirtualBounds = virtualBounds,
            MirrorArea = area,
            MirrorOnLeft = mirrorOnLeft,
            Floating = config.Floating,
            UltraLowLatency = config.UltraLowLatency
        };
    }
}
