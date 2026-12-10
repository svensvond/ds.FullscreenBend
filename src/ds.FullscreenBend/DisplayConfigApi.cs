// Windows display configuration (QueryDisplayConfig / SetDisplayConfig): the active monitors with their positions,
// changed together in one step without touching monitors that are switched off.
// Depends on: Log.

using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal static class DisplayConfigApi
{
    public const uint QDC_ALL_PATHS = 0x1;
    public const uint QDC_ONLY_ACTIVE_PATHS = 0x2;
    public const uint PathActive = 0x1;
    public const uint PixelFormat32Bpp = 4;
    public const uint SDC_USE_SUPPLIED_DISPLAY_CONFIG = 0x20;
    public const uint SDC_VALIDATE = 0x40;
    public const uint SDC_APPLY = 0x80;
    public const uint SDC_SAVE_TO_DATABASE = 0x200;
    public const uint SDC_ALLOW_CHANGES = 0x400;
    public const uint ModeTypeSource = 1;
    public const uint InvalidModeIndex = 0xFFFFFFFF;

    private const uint GetSourceName = 1;
    private const uint GetTargetName = 2;

    private static (DateTime Time, Dictionary<string, string> Names) _names = (DateTime.MinValue, []);

    [StructLayout(LayoutKind.Sequential)]
    public struct LUID
    {
        public uint LowPart;
        public int HighPart;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PathSource
    {
        public LUID AdapterId;
        public uint Id;
        public uint ModeInfoIdx;
        public uint StatusFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PathTarget
    {
        public LUID AdapterId;
        public uint Id;
        public uint ModeInfoIdx;
        public uint OutputTechnology;
        public uint Rotation;
        public uint Scaling;
        public uint RefreshNumerator;
        public uint RefreshDenominator;
        public uint ScanLineOrdering;
        public int TargetAvailable;
        public uint StatusFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PathInfo
    {
        public PathSource Source;
        public PathTarget Target;
        public uint Flags;
    }

    // Only the source mode part of the union is named (position of the monitor on the desktop); the rest is kept as is.
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct ModeInfo
    {
        [FieldOffset(0)] public uint InfoType;
        [FieldOffset(4)] public uint Id;
        [FieldOffset(8)] public LUID AdapterId;
        [FieldOffset(16)] public uint Width;
        [FieldOffset(20)] public uint Height;
        [FieldOffset(24)] public uint PixelFormat;
        [FieldOffset(28)] public int PositionX;
        [FieldOffset(32)] public int PositionY;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SourceDeviceName
    {
        public uint Type;
        public uint Size;
        public LUID AdapterId;
        public uint Id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string ViewGdiDeviceName;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct TargetDeviceName
    {
        public uint Type;
        public uint Size;
        public LUID AdapterId;
        public uint Id;
        public uint Flags;
        public uint OutputTechnology;
        public ushort ManufactureId;
        public ushort ProductCodeId;
        public uint ConnectorInstance;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string MonitorFriendlyDeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string MonitorDevicePath;
    }

    [DllImport("user32.dll")]
    private static extern int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount);

    [DllImport("user32.dll")]
    private static extern int QueryDisplayConfig(uint flags, ref uint pathCount, [Out] PathInfo[] paths, ref uint modeCount, [Out] ModeInfo[] modes, IntPtr topologyId);

    [DllImport("user32.dll")]
    private static extern int SetDisplayConfig(uint pathCount, PathInfo[]? paths, uint modeCount, ModeInfo[]? modes, uint flags);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigGetDeviceInfo(ref SourceDeviceName request);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigGetDeviceInfo(ref TargetDeviceName request);

    public static (PathInfo[] Paths, ModeInfo[] Modes) QueryActive()
    {
        return Query(QDC_ONLY_ACTIVE_PATHS);
    }

    // Also the possible paths of monitors that are off (not active).
    public static (PathInfo[] Paths, ModeInfo[] Modes) QueryAll()
    {
        return Query(QDC_ALL_PATHS);
    }

    private static (PathInfo[] Paths, ModeInfo[] Modes) Query(uint queryFlags)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var result = GetDisplayConfigBufferSizes(queryFlags, out var pathCount, out var modeCount);

            if (result != 0)
                throw new InvalidOperationException($"Reading the monitor setup failed (code {result}).");

            var paths = new PathInfo[pathCount];
            var modes = new ModeInfo[modeCount];
            result = QueryDisplayConfig(queryFlags, ref pathCount, paths, ref modeCount, modes, IntPtr.Zero);

            // 122 = buffer too small: the setup changed in between.
            if (result == 122)
                continue;

            if (result != 0)
                throw new InvalidOperationException($"Reading the monitor setup failed (code {result}).");

            return (paths[..(int)pathCount], modes[..(int)modeCount]);
        }

        throw new InvalidOperationException("Reading the monitor setup failed: it keeps changing.");
    }

    public static int Apply(PathInfo[] paths, ModeInfo[] modes, bool save)
    {
        var flags = SDC_APPLY | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES | (save ? SDC_SAVE_TO_DATABASE : 0);
        return SetDisplayConfig((uint)paths.Length, paths, (uint)modes.Length, modes, flags);
    }

    // Checks a setup without applying it; 0 = Windows would accept it.
    public static int Validate(PathInfo[] paths, ModeInfo[] modes)
    {
        var flags = SDC_VALIDATE | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES;
        return SetDisplayConfig((uint)paths.Length, paths, (uint)modes.Length, modes, flags);
    }

    // "\\.\DISPLAY2" of a path.
    public static string SourceName(PathInfo path)
    {
        var request = new SourceDeviceName
        {
            Type = GetSourceName,
            Size = (uint)Marshal.SizeOf<SourceDeviceName>(),
            AdapterId = path.Source.AdapterId,
            Id = path.Source.Id
        };

        return DisplayConfigGetDeviceInfo(ref request) == 0 ? request.ViewGdiDeviceName ?? "" : "";
    }

    // Monitor name ("U32G4U") per device ("\\.\DISPLAY2"), read again at most every 2 s (the monitor picture is drawn often).
    public static Dictionary<string, string> MonitorNames()
    {
        if (DateTime.UtcNow - _names.Time < TimeSpan.FromSeconds(2))
            return _names.Names;

        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            foreach (var path in QueryActive().Paths)
            {
                var request = new TargetDeviceName
                {
                    Type = GetTargetName,
                    Size = (uint)Marshal.SizeOf<TargetDeviceName>(),
                    AdapterId = path.Target.AdapterId,
                    Id = path.Target.Id
                };

                if (DisplayConfigGetDeviceInfo(ref request) == 0 && !string.IsNullOrWhiteSpace(request.MonitorFriendlyDeviceName))
                    names.TryAdd(SourceName(path), request.MonitorFriendlyDeviceName.Trim());
            }
        }
        catch (Exception ex)
        {
            Log.Verbose($"Reading the monitor names failed: {ex.Message}");
        }

        _names = (DateTime.UtcNow, names);
        return names;
    }

    public static string TargetKey(PathInfo path)
    {
        return $"{path.Target.AdapterId.HighPart:X}.{path.Target.AdapterId.LowPart:X}.{path.Target.Id:X}";
    }
}
