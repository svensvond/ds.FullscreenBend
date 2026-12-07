// Monitor setup while the area runs. Before the first Start the setup is remembered (which monitors are on, their
// positions, the main monitor) – also in a file, so it comes back at the next start after a crash. While the area runs
// only the remembered monitors and the virtual display stay on (connecting the virtual display may switch on a monitor
// that was off). With "Virtuelle Anzeige als Hauptmonitor" the virtual display becomes the primary monitor: the primary
// monitor sits at 0,0, so all monitors are moved by its position; the main taskbar moves along and is hidden there.
// The switched layout is also saved in the Windows monitor settings, since Windows brings back its saved layout at the
// next display mode change (a game leaving exclusive full screen); if the old main monitor is back anyway, it is
// switched again. At Stop exactly the remembered setup is put back and saved.
// Depends on: DisplayConfigApi, Native (FindWindow, ShowWindow, IsWindowVisible).

using System.Runtime.InteropServices;
using Api = ds.FullscreenBend.DisplayConfigApi;

namespace ds.FullscreenBend;

internal static class DisplaySetup
{
    private const int SW_HIDE = 0;
    private const int SW_SHOWNA = 8;

    private static readonly string StateFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ds.FullscreenBend", "monitors.txt");

    private static Saved? _saved;
    private static IntPtr _hiddenTaskbar;
    private static DateTime _lastSwitchBack;

    private sealed record Saved(string Primary, Api.PathInfo[] Paths, Api.ModeInfo[] Modes, HashSet<string> Targets);

    // The real primary monitor while the virtual display is primary; null otherwise.
    public static string? HostDevice { get; private set; }

    public static bool IsSwitched => HostDevice != null;

    public static void Remember()
    {
        if (_saved != null)
            return;

        try
        {
            var (paths, modes) = Api.QueryActive();
            var primary = paths.Select(path => (Path: path, Mode: SourceMode(path, modes)))
                .FirstOrDefault(entry => entry.Mode is { PositionX: 0, PositionY: 0 }).Path;

            _saved = new Saved(Api.SourceName(primary), paths, modes, paths.Select(Api.TargetKey).ToHashSet());
            Write(_saved);
            Log.Write($"Monitor setup remembered: {paths.Length} monitor(s) on, primary {_saved.Primary}.");
        }
        catch (Exception ex)
        {
            Log.Warning($"Remembering the monitor setup failed: {ex.Message}");
        }
    }

    // Only the remembered monitors and the virtual display stay on; the primary monitor is the virtual display or the
    // remembered one. Returns whether the virtual display is primary now.
    public static bool Arrange(string virtualDevice, bool virtualPrimary)
    {
        if (_saved is not { } saved)
            return false;

        try
        {
            var (paths, modes) = Api.QueryActive();
            var names = paths.Select(Api.SourceName).ToArray();
            // A virtual display is never switched off here: after a driver reload Windows may give it a new name.
            var keep = Enumerable.Range(0, paths.Length)
                .Where(i => saved.Targets.Contains(Api.TargetKey(paths[i])) || string.Equals(names[i], virtualDevice, StringComparison.OrdinalIgnoreCase)
                    || VirtualDisplay.IsVirtual(names[i]))
                .ToList();

            foreach (var dropped in Enumerable.Range(0, paths.Length).Except(keep))
                Log.Warning($"Monitor {names[dropped]} was switched on by connecting the virtual display; switching it off again.");

            var primaryName = virtualPrimary ? virtualDevice : saved.Primary;
            var primary = keep.FirstOrDefault(i => string.Equals(names[i], primaryName, StringComparison.OrdinalIgnoreCase), -1);

            if (primary < 0)
            {
                Log.Warning($"Main monitor: {primaryName} is not on.");
                primary = keep.FirstOrDefault(i => string.Equals(names[i], saved.Primary, StringComparison.OrdinalIgnoreCase), -1);
                virtualPrimary = false;
            }

            var (keptPaths, keptModes) = Select(paths, modes, keep);

            if (primary >= 0 && SourceModeIndex(paths[primary]) is { } index && index < modes.Length)
            {
                var (dx, dy) = (modes[index].PositionX, modes[index].PositionY);

                for (var i = 0; i < keptModes.Length; i++)
                {
                    if (keptModes[i].InfoType != Api.ModeTypeSource)
                        continue;

                    keptModes[i].PositionX -= dx;
                    keptModes[i].PositionY -= dy;
                }
            }

            var changed = keep.Count != paths.Length || !keptModes.SequenceEqual(modes);

            if (changed)
            {
                var result = Api.Apply(keptPaths, keptModes, true);

                if (result != 0)
                {
                    Log.Error($"Changing the monitor setup failed (code {result}).");
                    return IsSwitched;
                }
            }

            HostDevice = virtualPrimary ? saved.Primary : null;

            if (virtualPrimary)
            {
                if (changed)
                    Log.Write($"Virtual display {virtualDevice} is now the primary monitor (was {saved.Primary}).");

                HideTaskbar();
            }
            else
                ShowTaskbar();

            return virtualPrimary;
        }
        catch (Exception ex)
        {
            Log.Error($"Changing the monitor setup failed: {ex}");
            return IsSwitched;
        }
    }

    // Switches the virtual display on at 0,0 as primary monitor and moves the other monitors by its place, all in one
    // change (one flicker). The main taskbar is handled by Arrange afterwards. Returns false if Windows refuses it.
    public static bool ConnectAsPrimary(string virtualDevice, System.Drawing.Rectangle target, int refreshRate)
    {
        try
        {
            var (allPaths, allModes) = Api.QueryAll();
            var active = allPaths.Where(path => (path.Flags & Api.PathActive) != 0).ToList();
            var candidate = allPaths.Select(path => (Path: path, Found: true))
                .FirstOrDefault(entry => (entry.Path.Flags & Api.PathActive) == 0 && entry.Path.Target.TargetAvailable != 0
                    && string.Equals(Api.SourceName(entry.Path), virtualDevice, StringComparison.OrdinalIgnoreCase));

            if (!candidate.Found)
            {
                Log.Verbose($"Main monitor in one step: no free path for {virtualDevice}; connecting in two steps.");
                return false;
            }

            var modes = allModes.ToList();

            for (var i = 0; i < modes.Count; i++)
            {
                if (modes[i].InfoType != Api.ModeTypeSource)
                    continue;

                var mode = modes[i];
                mode.PositionX -= target.X;
                mode.PositionY -= target.Y;
                modes[i] = mode;
            }

            var found = candidate.Path;
            Log.Verbose($"Main monitor in one step: path of {virtualDevice} flags {found.Flags:X}, rotation {found.Target.Rotation}, "
                + $"scaling {found.Target.Scaling}, refresh {found.Target.RefreshNumerator}/{found.Target.RefreshDenominator}, "
                + $"scan line {found.Target.ScanLineOrdering}, {active.Count} active path(s), {modes.Count} mode(s).");

            // Windows leaves some fields of a path that is off empty; the variants go from exact to letting Windows choose.
            var variants = new (string Name, bool Fix, bool Rate, bool SourceMode)[]
            {
                ("exact", false, true, true),
                ("rotation and scaling set", true, true, true),
                ("without refresh rate", true, false, true),
                ("size chosen by Windows", true, false, false)
            };

            foreach (var (name, fix, rate, sourceMode) in variants)
            {
                var path = found;
                path.Flags |= Api.PathActive;
                path.Target.ModeInfoIdx = Api.InvalidModeIndex;
                path.Source.ModeInfoIdx = sourceMode ? (uint)modes.Count : Api.InvalidModeIndex;

                if (fix)
                {
                    path.Target.Rotation = 1;
                    path.Target.Scaling = 1;
                    path.Target.ScanLineOrdering = 0;
                    path.Source.StatusFlags = 0;
                    path.Target.StatusFlags = 0;
                }

                (path.Target.RefreshNumerator, path.Target.RefreshDenominator) = rate && refreshRate > 0 ? ((uint)refreshRate, 1u) : (0u, 0u);

                var tryModes = modes.ToList();

                if (sourceMode)
                {
                    tryModes.Add(new Api.ModeInfo
                    {
                        InfoType = Api.ModeTypeSource,
                        Id = path.Source.Id,
                        AdapterId = path.Source.AdapterId,
                        Width = (uint)target.Width,
                        Height = (uint)target.Height,
                        PixelFormat = Api.PixelFormat32Bpp,
                        PositionX = 0,
                        PositionY = 0
                    });
                }

                var tryPaths = active.Append(path).ToArray();
                var check = Api.Validate(tryPaths, tryModes.ToArray());

                if (check != 0)
                {
                    Log.Verbose($"Main monitor in one step, variant \"{name}\": refused (code {check}).");
                    continue;
                }

                var result = Api.Apply(tryPaths, tryModes.ToArray(), true);

                if (result != 0)
                {
                    Log.Warning($"Main monitor in one step, variant \"{name}\": accepted on check but failed (code {result}); connecting in two steps.");
                    return false;
                }

                Log.Write($"Virtual display {virtualDevice} connected as primary monitor in one step (variant \"{name}\", "
                    + $"{VirtualDisplay.GetBounds(virtualDevice)}, {VirtualDisplay.GetRefreshRate(virtualDevice)} Hz, was {_saved?.Primary}).");
                return true;
            }

            Log.Warning("Main monitor in one step refused by Windows in every variant; connecting in two steps.");
            return false;
        }
        catch (Exception ex)
        {
            Log.Warning($"Main monitor in one step failed: {ex.Message}; connecting in two steps.");
            return false;
        }
    }

    // Checked every second while the area runs: Windows may have brought back the old main monitor.
    public static void KeepPrimary(string virtualDevice)
    {
        if (!IsSwitched || VirtualDisplay.GetBounds(virtualDevice) is not { } bounds || bounds.Location == System.Drawing.Point.Empty)
            return;

        if (DateTime.UtcNow - _lastSwitchBack < TimeSpan.FromSeconds(5))
            return;

        _lastSwitchBack = DateTime.UtcNow;
        Log.Warning($"Windows made {HostDevice} the primary monitor again (virtual display now at {bounds.X},{bounds.Y}); switching back.");
        Arrange(virtualDevice, true);
    }

    // Puts back exactly the remembered setup (the virtual display is off then).
    public static void Restore()
    {
        ShowTaskbar();
        HostDevice = null;

        var saved = _saved ?? Read();
        _saved = null;

        if (saved == null)
            return;

        var result = Api.Apply(saved.Paths, saved.Modes, true);

        if (result == 0)
            Log.Write($"Monitor setup put back ({saved.Paths.Length} monitor(s), primary {saved.Primary}).");
        else
            Log.Error($"Putting back the monitor setup failed (code {result}).");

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


    // --- Paths and modes

    private static uint? SourceModeIndex(Api.PathInfo path)
    {
        return path.Source.ModeInfoIdx == Api.InvalidModeIndex ? null : path.Source.ModeInfoIdx;
    }

    private static Api.ModeInfo? SourceMode(Api.PathInfo path, Api.ModeInfo[] modes)
    {
        return SourceModeIndex(path) is { } index && index < modes.Length ? modes[index] : null;
    }

    // The chosen paths with only the modes they use, indexes renumbered.
    private static (Api.PathInfo[] Paths, Api.ModeInfo[] Modes) Select(Api.PathInfo[] paths, Api.ModeInfo[] modes, List<int> keep)
    {
        if (keep.Count == paths.Length)
            return (paths.ToArray(), modes.ToArray());

        var newModes = new List<Api.ModeInfo>();
        var mapped = new Dictionary<uint, uint>();

        uint Map(uint index)
        {
            if (index == Api.InvalidModeIndex || index >= modes.Length)
                return Api.InvalidModeIndex;

            if (!mapped.TryGetValue(index, out var newIndex))
            {
                newIndex = (uint)newModes.Count;
                newModes.Add(modes[index]);
                mapped[index] = newIndex;
            }

            return newIndex;
        }

        var newPaths = keep.Select(i =>
        {
            var path = paths[i];
            path.Source.ModeInfoIdx = Map(path.Source.ModeInfoIdx);
            path.Target.ModeInfoIdx = Map(path.Target.ModeInfoIdx);
            return path;
        }).ToArray();

        return (newPaths, newModes.ToArray());
    }


    // --- State file

    private static void Write(Saved saved)
    {
        try
        {
            File.WriteAllLines(StateFile,
            [
                saved.Primary,
                Convert.ToBase64String(MemoryMarshal.AsBytes(saved.Paths.AsSpan())),
                Convert.ToBase64String(MemoryMarshal.AsBytes(saved.Modes.AsSpan()))
            ]);
        }
        catch (Exception ex)
        {
            Log.Warning($"Writing {StateFile} failed: {ex.Message}");
        }
    }

    private static Saved? Read()
    {
        try
        {
            if (!File.Exists(StateFile))
                return null;

            var lines = File.ReadAllLines(StateFile);
            var paths = MemoryMarshal.Cast<byte, Api.PathInfo>(Convert.FromBase64String(lines[1])).ToArray();
            var modes = MemoryMarshal.Cast<byte, Api.ModeInfo>(Convert.FromBase64String(lines[2])).ToArray();

            Log.Write("Monitor setup from the last run found (the program did not stop normally); putting it back.");
            return new Saved(lines[0], paths, modes, paths.Select(Api.TargetKey).ToHashSet());
        }
        catch (Exception ex)
        {
            Log.Warning($"Reading {StateFile} failed: {ex.Message}");
            TryDelete();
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
