// "Virtuelle Anzeige als Hauptmonitor": while the area runs, the virtual display is made the primary monitor, so
// full-screen games that always start on the primary monitor run there. The primary monitor must sit at 0,0, so all
// monitors are moved by the position of the virtual display; at the end the old primary monitor gets its place back.
// The old primary monitor is also written to a file, so it is restored after a crash at the next start.
// The main taskbar moves along to the virtual display and is hidden there.
// Depends on: Native (EnumDisplayDevices, EnumDisplaySettings, ChangeDisplaySettingsEx, FindWindow, ShowWindow).

using System.Drawing;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal static class PrimaryDisplay
{
    private const int AttachedToDesktop = 0x1;
    private const int PrimaryDevice = 0x4;
    private const uint CDS_SET_PRIMARY = 0x10;
    private const int SW_HIDE = 0;
    private const int SW_SHOWNA = 8;

    private static readonly string StateFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ds.FullscreenBend", "primary.txt");

    private static IntPtr _hiddenTaskbar;

    // The real primary monitor while the virtual display is primary; null otherwise.
    public static string? HostDevice { get; private set; }

    public static bool IsSwitched => HostDevice != null;

    public static bool MakePrimary(string virtualDevice)
    {
        var devices = AttachedDevices();
        var oldPrimary = devices.FirstOrDefault(device => device.Primary);

        if (oldPrimary.Name == null || string.Equals(oldPrimary.Name, virtualDevice, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!devices.Any(device => string.Equals(device.Name, virtualDevice, StringComparison.OrdinalIgnoreCase)))
        {
            Log.Warning("Main monitor: the virtual display is not attached.");
            return false;
        }

        if (!MoveAll(devices, virtualDevice))
            return false;

        HostDevice = oldPrimary.Name;
        TryWrite(oldPrimary.Name);
        Log.Write($"Virtual display {virtualDevice} is now the primary monitor (was {oldPrimary.Name}).");

        HideTaskbar();
        return true;
    }

    public static void Restore()
    {
        ShowTaskbar();

        var host = HostDevice ?? TryRead();

        if (host == null)
            return;

        var devices = AttachedDevices();

        if (devices.FirstOrDefault(device => device.Primary).Name is { } current && !string.Equals(current, host, StringComparison.OrdinalIgnoreCase)
            && devices.Any(device => string.Equals(device.Name, host, StringComparison.OrdinalIgnoreCase)))
        {
            if (MoveAll(devices, host))
                Log.Write($"{host} is the primary monitor again.");
        }

        HostDevice = null;
        TryDelete();
    }

    // The main taskbar sits on the primary monitor, now the virtual display; Explorer may show it again, so this is
    // repeated while the area runs.
    public static void KeepTaskbarHidden()
    {
        if (!IsSwitched)
            return;

        var taskbar = Native.FindWindow("Shell_TrayWnd", null);

        if (taskbar != IntPtr.Zero && Native.IsWindowVisible(taskbar))
            HideTaskbar();
    }

    private static void HideTaskbar()
    {
        var taskbar = Native.FindWindow("Shell_TrayWnd", null);

        if (taskbar == IntPtr.Zero)
            return;

        Native.ShowWindow(taskbar, SW_HIDE);
        _hiddenTaskbar = taskbar;
    }

    private static void ShowTaskbar()
    {
        if (_hiddenTaskbar == IntPtr.Zero)
            return;

        Native.ShowWindow(_hiddenTaskbar, SW_SHOWNA);
        _hiddenTaskbar = IntPtr.Zero;
    }

    // Makes "primary" the primary monitor: every monitor moves by its position, so it lands at 0,0.
    private static bool MoveAll(List<(string Name, bool Primary, Rectangle Bounds)> devices, string primary)
    {
        var origin = devices.First(device => string.Equals(device.Name, primary, StringComparison.OrdinalIgnoreCase)).Bounds.Location;

        foreach (var device in devices)
        {
            var mode = new Native.DEVMODE { Size = (short)Marshal.SizeOf<Native.DEVMODE>() };

            if (!Native.EnumDisplaySettings(device.Name, Native.ENUM_CURRENT_SETTINGS, ref mode))
                continue;

            mode.Fields = Native.DM_POSITION;
            mode.PositionX = device.Bounds.X - origin.X;
            mode.PositionY = device.Bounds.Y - origin.Y;

            var isPrimary = string.Equals(device.Name, primary, StringComparison.OrdinalIgnoreCase);
            var flags = Native.CDS_UPDATEREGISTRY | Native.CDS_NORESET | (isPrimary ? CDS_SET_PRIMARY : 0);
            var result = Native.ChangeDisplaySettingsEx(device.Name, ref mode, IntPtr.Zero, flags, IntPtr.Zero);

            if (result != Native.DISP_CHANGE_SUCCESSFUL)
            {
                Log.Error($"Moving {device.Name} to {mode.PositionX},{mode.PositionY} failed (code {result}).");
                Native.ChangeDisplaySettingsEx(null, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero);
                return false;
            }
        }

        var applied = Native.ChangeDisplaySettingsEx(null, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero);

        if (applied != Native.DISP_CHANGE_SUCCESSFUL)
        {
            Log.Error($"Changing the primary monitor to {primary} failed (code {applied}).");
            return false;
        }

        return true;
    }

    private static List<(string Name, bool Primary, Rectangle Bounds)> AttachedDevices()
    {
        var list = new List<(string, bool, Rectangle)>();
        var device = new Native.DISPLAY_DEVICE { Cb = Marshal.SizeOf<Native.DISPLAY_DEVICE>() };

        for (uint i = 0; Native.EnumDisplayDevices(null, i, ref device, 0); i++)
        {
            if ((device.StateFlags & AttachedToDesktop) != 0 && VirtualDisplay.GetBounds(device.DeviceName) is { } bounds)
                list.Add((device.DeviceName, (device.StateFlags & PrimaryDevice) != 0, bounds));

            device = new Native.DISPLAY_DEVICE { Cb = Marshal.SizeOf<Native.DISPLAY_DEVICE>() };
        }

        return list;
    }

    private static void TryWrite(string device)
    {
        try
        {
            File.WriteAllText(StateFile, device);
        }
        catch (Exception ex)
        {
            Log.Warning($"Remembering the primary monitor failed: {ex.Message}");
        }
    }

    private static string? TryRead()
    {
        try
        {
            return File.Exists(StateFile) ? File.ReadAllText(StateFile).Trim() is { Length: > 0 } device ? device : null : null;
        }
        catch
        {
            return null;
        }
    }

    private static void TryDelete()
    {
        try
        {
            File.Delete(StateFile);
        }
        catch
        {
        }
    }
}
