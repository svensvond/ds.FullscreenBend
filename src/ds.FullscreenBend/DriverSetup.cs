// Elevated driver actions:
// "--setup <width> <height> [<refresh rate>]": writes the driver settings for this resolution, installs the Virtual Display Driver if missing,
// otherwise restarts the device (also recovers a crashed driver whose control pipe does not answer).
// "--uninstall": removes the device "Virtual Display Driver" (driver package and settings file stay).
// Depends on: NativeSetup, DriverConfig, Log; driver files in <exe dir>\driver\.

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal static class DriverSetup
{
    public const string HardwareId = @"Root\MttVDD";


    // --- Called from the normal (non-elevated) program

    public static bool RunElevated(int width, int height, int refreshRate = 60)
    {
        return RunElevated($"--setup {width} {height} {(refreshRate > 0 ? refreshRate : 60)}");
    }

    public static bool RunUninstallElevated()
    {
        return RunElevated("--uninstall");
    }

    public static bool IsInstalled()
    {
        return ForEachDevice((_, _) => true);
    }

    // Switched off in Windows (device manager or the "Monitor komplett ausschalten" task).
    public static bool IsDisabled()
    {
        var disabled = false;

        ForEachDevice((_, data) =>
        {
            disabled = NativeSetup.CM_Get_DevNode_Status(out uint _, out var problem, data.DevInst, 0) == 0 && problem == NativeSetup.CM_PROB_DISABLED;
            return true;
        });

        return disabled;
    }

    public static string? GetInstanceId()
    {
        string? id = null;

        ForEachDevice((set, data) =>
        {
            var buffer = new System.Text.StringBuilder(256);

            if (NativeSetup.SetupDiGetDeviceInstanceId(set, ref data, buffer, buffer.Capacity, out _))
                id = buffer.ToString();

            return true;
        });

        return id;
    }

    public static string DescribeDevice()
    {
        var description = "device not present";

        ForEachDevice((_, data) =>
        {
            var result = NativeSetup.CM_Get_DevNode_Status(out var status, out var problem, data.DevInst, 0);
            description = result == 0 ? $"device status 0x{status:X}, problem code {problem}" : $"device status not readable ({result})";
            return true;
        });

        return description;
    }

    public static bool RunElevatedAction(string arguments)
    {
        return RunElevated(arguments);
    }

    private static bool RunElevated(string arguments)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!, arguments)
        {
            UseShellExecute = true,
            Verb = "runas"
        };

        try
        {
            using var process = Process.Start(info)!;
            process.WaitForExit();
            Log.Write($"Elevated '{arguments}' finished with exit code {process.ExitCode}.");
            return process.ExitCode == 0;
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            Log.Warning($"Elevated '{arguments}' not started: {ex.Message}");
            return false;
        }
    }


    // --- Elevated part

    public static int Run(string[] args)
    {
        try
        {
            if (args[0] == "--uninstall")
            {
                DeviceSwitch.Run(["--device-tasks", "remove"]);
                Uninstall();
                return 0;
            }

            var width = int.Parse(args[1]);
            var height = int.Parse(args[2]);
            var refreshRate = args.Length > 3 && int.TryParse(args[3], out var rate) ? rate : 60;

            DriverConfig.Write(width, height, refreshRate, true, Path.Combine(DriverDirectory, "vdd_settings.xml"));

            if (!IsInstalled())
                Install();
            else
                RestartDevice();

            return 0;
        }
        catch (Exception ex)
        {
            Log.Error($"Driver action failed: {ex}");
            return 1;
        }
    }

    private static string DriverDirectory => Path.Combine(AppContext.BaseDirectory, "driver");


    // --- Device

    private static void RestartDevice()
    {
        var restarted = ForEachDevice((set, data) =>
        {
            var parameters = new NativeSetup.SP_PROPCHANGE_PARAMS
            {
                HeaderSize = 8,
                InstallFunction = NativeSetup.DIF_PROPERTYCHANGE,
                StateChange = NativeSetup.DICS_PROPCHANGE,
                Scope = NativeSetup.DICS_FLAG_GLOBAL
            };

            if (!NativeSetup.SetupDiSetClassInstallParams(set, ref data, ref parameters, Marshal.SizeOf(parameters))
                || !NativeSetup.SetupDiCallClassInstaller(NativeSetup.DIF_PROPERTYCHANGE, set, ref data))
                throw new InvalidOperationException($"Device restart failed ({Marshal.GetLastWin32Error()}).");

            return true;
        });

        Log.Write(restarted ? "Virtual display device restarted." : "Virtual display device not found for restart.");
    }

    private static void Uninstall()
    {
        var removed = 0;

        while (removed < 5 && ForEachDevice((set, data) =>
        {
            if (!NativeSetup.SetupDiCallClassInstaller(NativeSetup.DIF_REMOVE, set, ref data))
                throw new InvalidOperationException($"Device removal failed ({Marshal.GetLastWin32Error()}).");

            return true;
        }))
        {
            removed++;
        }

        Log.Write($"Virtual display device removed ({removed}).");
    }

    private static void Install()
    {
        var guid = NativeSetup.DisplayClass;
        var set = NativeSetup.SetupDiCreateDeviceInfoList(ref guid, IntPtr.Zero);

        if (set == NativeSetup.InvalidHandle)
            throw new InvalidOperationException($"SetupDiCreateDeviceInfoList failed ({Marshal.GetLastWin32Error()}).");

        try
        {
            var data = new NativeSetup.SP_DEVINFO_DATA { CbSize = (uint)Marshal.SizeOf<NativeSetup.SP_DEVINFO_DATA>() };

            if (!NativeSetup.SetupDiCreateDeviceInfo(set, "Display", ref guid, "Virtual Display Driver", IntPtr.Zero, NativeSetup.DICD_GENERATE_ID, ref data))
                throw new InvalidOperationException($"SetupDiCreateDeviceInfo failed ({Marshal.GetLastWin32Error()}).");

            var hardwareId = System.Text.Encoding.Unicode.GetBytes(HardwareId + "\0\0");

            if (!NativeSetup.SetupDiSetDeviceRegistryProperty(set, ref data, NativeSetup.SPDRP_HARDWAREID, hardwareId, (uint)hardwareId.Length))
                throw new InvalidOperationException($"Setting hardware id failed ({Marshal.GetLastWin32Error()}).");

            if (!NativeSetup.SetupDiCallClassInstaller(NativeSetup.DIF_REGISTERDEVICE, set, ref data))
                throw new InvalidOperationException($"Registering device failed ({Marshal.GetLastWin32Error()}).");

            var inf = Path.Combine(DriverDirectory, "MttVDD.inf");

            if (!NativeSetup.UpdateDriverForPlugAndPlayDevices(IntPtr.Zero, HardwareId, inf, NativeSetup.INSTALLFLAG_FORCE, out _))
            {
                var error = Marshal.GetLastWin32Error();
                NativeSetup.SetupDiCallClassInstaller(NativeSetup.DIF_REMOVE, set, ref data);
                throw new InvalidOperationException($"Driver installation failed ({error}).");
            }

            Log.Write("Virtual Display Driver installed.");
        }
        finally
        {
            NativeSetup.SetupDiDestroyDeviceInfoList(set);
        }
    }

    private static bool ForEachDevice(Func<IntPtr, NativeSetup.SP_DEVINFO_DATA, bool> action)
    {
        var guid = NativeSetup.DisplayClass;
        var set = NativeSetup.SetupDiGetClassDevs(ref guid, IntPtr.Zero, IntPtr.Zero, NativeSetup.DIGCF_PRESENT);

        if (set == NativeSetup.InvalidHandle)
            return false;

        try
        {
            var data = new NativeSetup.SP_DEVINFO_DATA { CbSize = (uint)Marshal.SizeOf<NativeSetup.SP_DEVINFO_DATA>() };

            for (uint i = 0; NativeSetup.SetupDiEnumDeviceInfo(set, i, ref data); i++)
            {
                if (HasHardwareId(set, data) && action(set, data))
                    return true;
            }

            return false;
        }
        finally
        {
            NativeSetup.SetupDiDestroyDeviceInfoList(set);
        }
    }

    private static bool HasHardwareId(IntPtr set, NativeSetup.SP_DEVINFO_DATA data)
    {
        NativeSetup.SetupDiGetDeviceRegistryProperty(set, ref data, NativeSetup.SPDRP_HARDWAREID, out _, null, 0, out var size);

        if (size == 0)
            return false;

        var buffer = new byte[size];

        if (!NativeSetup.SetupDiGetDeviceRegistryProperty(set, ref data, NativeSetup.SPDRP_HARDWAREID, out _, buffer, size, out _))
            return false;

        return System.Text.Encoding.Unicode.GetString(buffer)
            .Split('\0', StringSplitOptions.RemoveEmptyEntries)
            .Any(id => string.Equals(id, HardwareId, StringComparison.OrdinalIgnoreCase));
    }
}
