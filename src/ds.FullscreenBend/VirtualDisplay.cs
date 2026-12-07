// Connects, sizes, positions and disconnects the Virtual Display Driver output (no admin needed).
// Depends on: Native (EnumDisplayDevices, EnumDisplaySettings, ChangeDisplaySettingsEx).

using System.Drawing;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal static class VirtualDisplay
{
    private const string AdapterName = "Virtual Display Driver";

    public static string? FindDeviceName()
    {
        foreach (var device in EnumerateDevices())
        {
            if (string.Equals(device.DeviceString, AdapterName, StringComparison.OrdinalIgnoreCase))
                return device.DeviceName;
        }

        return null;
    }

    public static bool IsVirtual(string deviceName)
    {
        return EnumerateDevices().Any(device => string.Equals(device.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase)
            && string.Equals(device.DeviceString, AdapterName, StringComparison.OrdinalIgnoreCase));
    }

    // refreshRate 0 = any.
    public static bool HasMode(string deviceName, int width, int height, int refreshRate = 0)
    {
        var mode = NewMode();

        for (var i = 0; Native.EnumDisplaySettings(deviceName, i, ref mode); i++)
        {
            if (mode.PelsWidth == width && mode.PelsHeight == height && (refreshRate == 0 || mode.DisplayFrequency == refreshRate))
                return true;
        }

        return false;
    }

    // Modes the display offers besides width x height at the refresh rate (0 = any) ("1920x1080, 1600x900 60 Hz").
    public static List<string> OtherModes(string deviceName, int width, int height, int refreshRate)
    {
        var sizes = new List<string>();
        var mode = NewMode();

        for (var i = 0; Native.EnumDisplaySettings(deviceName, i, ref mode); i++)
        {
            var otherSize = mode.PelsWidth != width || mode.PelsHeight != height;
            var otherRate = refreshRate > 0 && mode.DisplayFrequency != refreshRate;
            var size = otherSize ? $"{mode.PelsWidth}x{mode.PelsHeight}" : $"{mode.PelsWidth}x{mode.PelsHeight} {mode.DisplayFrequency} Hz";

            if ((otherSize || otherRate) && !sizes.Contains(size))
                sizes.Add(size);
        }

        return sizes;
    }

    public static void Connect(string deviceName, Rectangle bounds, int refreshRate = 0)
    {
        var mode = NewMode();
        mode.Fields = Native.DM_POSITION | Native.DM_PELSWIDTH | Native.DM_PELSHEIGHT | (refreshRate > 0 ? Native.DM_DISPLAYFREQUENCY : 0);
        mode.DisplayFrequency = refreshRate;
        mode.PositionX = bounds.X;
        mode.PositionY = bounds.Y;
        mode.PelsWidth = bounds.Width;
        mode.PelsHeight = bounds.Height;

        var result = ApplyMode(deviceName, mode);

        if (result != Native.DISP_CHANGE_SUCCESSFUL)
            throw new InvalidOperationException($"Connecting the virtual display failed (code {result}).");

        Log.Write($"Virtual display {deviceName} connected at {bounds}, {GetRefreshRate(deviceName)} Hz.");
    }

    public static void Disconnect(string deviceName)
    {
        var mode = NewMode();
        mode.Fields = Native.DM_POSITION | Native.DM_PELSWIDTH | Native.DM_PELSHEIGHT;

        var result = ApplyMode(deviceName, mode);
        Log.Write($"Virtual display {deviceName} disconnected (code {result}).");
    }

    public static Rectangle? GetBounds(string deviceName)
    {
        var mode = NewMode();

        if (!Native.EnumDisplaySettings(deviceName, Native.ENUM_CURRENT_SETTINGS, ref mode) || mode.PelsWidth == 0)
            return null;

        return new Rectangle(mode.PositionX, mode.PositionY, mode.PelsWidth, mode.PelsHeight);
    }

    public static int GetRefreshRate(string deviceName)
    {
        var mode = NewMode();
        return Native.EnumDisplaySettings(deviceName, Native.ENUM_CURRENT_SETTINGS, ref mode) ? mode.DisplayFrequency : 0;
    }

    private static int ApplyMode(string deviceName, Native.DEVMODE mode)
    {
        var result = Native.ChangeDisplaySettingsEx(deviceName, ref mode, IntPtr.Zero, Native.CDS_UPDATEREGISTRY | Native.CDS_NORESET, IntPtr.Zero);

        if (result != Native.DISP_CHANGE_SUCCESSFUL)
            return result;

        return Native.ChangeDisplaySettingsEx(null, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero);
    }

    private static Native.DEVMODE NewMode()
    {
        return new Native.DEVMODE { Size = (short)Marshal.SizeOf<Native.DEVMODE>() };
    }

    private static IEnumerable<Native.DISPLAY_DEVICE> EnumerateDevices()
    {
        var device = new Native.DISPLAY_DEVICE { Cb = Marshal.SizeOf<Native.DISPLAY_DEVICE>() };

        for (uint i = 0; Native.EnumDisplayDevices(null, i, ref device, 0); i++)
        {
            yield return device;
            device = new Native.DISPLAY_DEVICE { Cb = Marshal.SizeOf<Native.DISPLAY_DEVICE>() };
        }
    }
}
