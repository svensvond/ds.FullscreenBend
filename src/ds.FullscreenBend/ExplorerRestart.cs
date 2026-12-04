// Restarts Windows Explorer (taskbar, desktop) in the current session and waits until the taskbar is back,
// visible and has kept its position for a second (desktop window present as well).
// Open Explorer folder windows close as with any Explorer restart.
// Depends on: Native, Log.

using System.Diagnostics;

namespace ds.FullscreenBend;

internal static class ExplorerRestart
{
    public static async Task RestartAsync()
    {
        var session = Process.GetCurrentProcess().SessionId;

        foreach (var explorer in Process.GetProcessesByName("explorer").Where(process => process.SessionId == session))
        {
            try
            {
                explorer.Kill();
                explorer.WaitForExit(5000);
            }
            catch (Exception ex)
            {
                Log.Warning($"Explorer could not be stopped: {ex.Message}");
            }
            finally
            {
                explorer.Dispose();
            }
        }

        if (await WaitForTaskbarAsync(TimeSpan.FromSeconds(6)))
        {
            Log.Write("Explorer restarted.");
            return;
        }

        Process.Start(new ProcessStartInfo("explorer.exe") { UseShellExecute = true });

        if (await WaitForTaskbarAsync(TimeSpan.FromSeconds(10)))
            Log.Write("Explorer started.");
        else
            Log.Warning("Explorer did not come back within 10 seconds.");
    }

    private static async Task<bool> WaitForTaskbarAsync(TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;

        while (DateTime.UtcNow < deadline)
        {
            await Task.Delay(250);

            var taskbar = Native.FindWindow("Shell_TrayWnd", null);

            if (taskbar != IntPtr.Zero)
            {
                await WaitUntilSettledAsync(taskbar, deadline.AddSeconds(8));
                return true;
            }
        }

        return false;
    }

    private static async Task WaitUntilSettledAsync(IntPtr taskbar, DateTime deadline)
    {
        Native.RECT? last = null;
        var stableSince = DateTime.UtcNow;

        while (DateTime.UtcNow < deadline)
        {
            await Task.Delay(250);

            var rect = default(Native.RECT);
            var ready = Native.IsWindowVisible(taskbar) && Native.GetWindowRect(taskbar, out rect)
                && Native.FindWindow("Progman", null) != IntPtr.Zero;

            if (!ready || last is not { } previous || !previous.Equals(rect))
            {
                last = ready ? rect : null;
                stableSince = DateTime.UtcNow;
                continue;
            }

            if (DateTime.UtcNow - stableSince >= TimeSpan.FromSeconds(1))
                return;
        }

        Log.Verbose("Taskbar did not settle in time; going on.");
    }
}
