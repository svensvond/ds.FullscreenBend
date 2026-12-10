// Option "Monitor komplett ausschalten": the device of the Virtual Display Driver is switched off at Stop and on at Start,
// so the virtual monitor is completely gone from Windows while the area is stopped (the driver stays installed).
// Switching a device needs administrator rights; two Windows tasks (Task Scheduler, run as SYSTEM) do it, created once
// elevated ("--device-tasks create <user SID>") and started later by the program without a prompt. The tasks only run
// pnputil from System32 with the fixed instance id of this device – nothing from the (writable) program folder runs with
// administrator rights. Only the user who created them (and administrators) may start them.
// Depends on: DriverSetup, VirtualDisplay, Log.

using System.Diagnostics;
using System.Security.Principal;

namespace ds.FullscreenBend;

internal static class DeviceSwitch
{
    private const string OffTask = "ds.FullscreenBend - virtual monitor off";
    private const string OnTask = "ds.FullscreenBend - virtual monitor on";
    private const int CreateOrUpdate = 6;
    private const int LogonServiceAccount = 5;


    // --- Called from the normal (non-elevated) program

    public static bool TasksExist()
    {
        try
        {
            var root = GetRoot();
            root.GetTask(OffTask);
            root.GetTask(OnTask);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static bool CreateTasksElevated()
    {
        var sid = WindowsIdentity.GetCurrent().User?.Value;
        return sid != null && DriverSetup.RunElevatedAction($"--device-tasks create {sid}") && TasksExist();
    }

    public static bool RemoveTasksElevated()
    {
        return DriverSetup.RunElevatedAction("--device-tasks remove");
    }

    // Switches the device and waits until it is done: off = device disabled; on = virtual display present, plus a second
    // for the driver's control pipe (a reload right after would fail otherwise).
    public static async Task<bool> SwitchAsync(bool on)
    {
        if (on != DriverSetup.IsDisabled())
            return true;

        try
        {
            GetRoot().GetTask(on ? OnTask : OffTask).Run(null);
        }
        catch (Exception ex)
        {
            Log.Warning($"Virtual monitor could not be switched {(on ? "on" : "off")}: {ex.Message}");
            return false;
        }

        var watch = Stopwatch.StartNew();

        while (watch.ElapsedMilliseconds < 15000)
        {
            await Task.Delay(250);

            var done = on ? !DriverSetup.IsDisabled() && VirtualDisplay.FindDeviceName() != null : DriverSetup.IsDisabled();

            if (done)
            {
                if (on)
                    await Task.Delay(1000);

                Log.Write($"Virtual monitor switched {(on ? "on" : "off")} ({watch.ElapsedMilliseconds} ms).");
                return true;
            }
        }

        Log.Warning($"Virtual monitor not switched {(on ? "on" : "off")} after 15 s: {DriverSetup.DescribeDevice()}.");
        return false;
    }


    // --- Elevated part

    public static int Run(string[] args)
    {
        try
        {
            if (args[1] == "remove")
            {
                RemoveTasks();
                return 0;
            }

            var instanceId = DriverSetup.GetInstanceId() ?? throw new InvalidOperationException("Virtual display device not found.");
            CreateTask(OffTask, $"/disable-device \"{instanceId}\"", args[2]);
            CreateTask(OnTask, $"/enable-device \"{instanceId}\"", args[2]);
            Log.Write($"Tasks for switching the virtual monitor created ({instanceId}).");
            return 0;
        }
        catch (Exception ex)
        {
            Log.Error($"Device task action failed: {ex}");
            return 1;
        }
    }

    private static void CreateTask(string name, string arguments, string userSid)
    {
        var pnputil = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "pnputil.exe");
        var xml = $"""
            <?xml version="1.0" encoding="UTF-16"?>
            <Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
              <RegistrationInfo>
                <Author>ds.FullscreenBend</Author>
                <Description>Switches the virtual monitor of ds.FullscreenBend {(arguments.StartsWith("/disable") ? "off" : "on")}. Created by the option "Monitor komplett ausschalten"; switching the option off removes it.</Description>
              </RegistrationInfo>
              <Principals>
                <Principal id="System">
                  <UserId>S-1-5-18</UserId>
                  <RunLevel>HighestAvailable</RunLevel>
                </Principal>
              </Principals>
              <Settings>
                <MultipleInstancesPolicy>Queue</MultipleInstancesPolicy>
                <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
                <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
                <AllowStartOnDemand>true</AllowStartOnDemand>
                <ExecutionTimeLimit>PT1M</ExecutionTimeLimit>
                <Enabled>true</Enabled>
              </Settings>
              <Actions Context="System">
                <Exec>
                  <Command>{pnputil}</Command>
                  <Arguments>{System.Security.SecurityElement.Escape(arguments)}</Arguments>
                </Exec>
              </Actions>
            </Task>
            """;

        // SYSTEM and administrators full access, the user who switched the option on may read and start the task.
        var sddl = $"D:(A;;FA;;;SY)(A;;FA;;;BA)(A;;GRGX;;;{userSid})";
        GetRoot().RegisterTask(name, xml, CreateOrUpdate, "SYSTEM", null, LogonServiceAccount, sddl);
    }

    private static void RemoveTasks()
    {
        var root = GetRoot();

        foreach (var name in new[] { OffTask, OnTask })
        {
            try
            {
                root.DeleteTask(name, 0);
            }
            catch (Exception ex)
            {
                Log.Verbose($"Task '{name}' not removed: {ex.Message}");
            }
        }

        Log.Write("Tasks for switching the virtual monitor removed.");
    }

    private static dynamic GetRoot()
    {
        dynamic service = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service")!)!;
        service.Connect();
        return service.GetFolder("\\");
    }
}
