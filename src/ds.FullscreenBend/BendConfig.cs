// One bend setup: side, width share, the app to move (program or title pattern) and whether it is moved automatically,
// the monitor of the strip (device name, empty = primary display) and the mode "movable window" (position, size choice,
// always on top; position relative to the main display, no position yet = NoPosition, since positions on other monitors
// may be negative) and whether the virtual display becomes the primary monitor while it runs. Saved as .fb file
// (JSON); old files with
// "windowTitle" are read as a title pattern.
// Depends on: nothing.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace ds.FullscreenBend;

internal sealed class BendConfig
{
    public const int MinPercent = 10;
    public const int MaxPercent = 95;
    public const string FileExtension = ".fb";
    public const string FreeSize = "free";
    public const int MinWindowWidth = 480;
    public const int MinWindowHeight = 300;
    public const int NoPosition = int.MinValue;

    public static readonly string[] Sizes16x9 = ["1280x720", "1600x900", "1920x1080", "2560x1440"];
    public static readonly string[] Sizes4x3 = ["640x480", "800x600", "1024x768", "1600x1200"];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public string Side { get; set; } = "left";

    public int Percent { get; set; } = 70;

    public string Monitor { get; set; } = "";

    public string Target { get; set; } = "";

    public TargetKind TargetKind { get; set; } = TargetKind.Pattern;

    public string TargetName { get; set; } = "";

    public bool AutoMove { get; set; } = true;

    public bool Floating { get; set; }

    public string WindowSize { get; set; } = FreeSize;

    public int WindowX { get; set; } = NoPosition;

    public int WindowY { get; set; } = NoPosition;

    public int WindowWidth { get; set; } = 1920;

    public int WindowHeight { get; set; } = 1080;

    public bool Topmost { get; set; } = true;

    public bool MainMonitor { get; set; }

    // The resolution of the virtual display follows the app (movable window only); otherwise it is fixed to the window size.
    public bool FollowApp { get; set; }

    public bool UltraLowLatency { get; set; }

    [JsonIgnore]
    public bool FollowsApp => FollowApp && Floating;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WindowTitle
    {
        get => null;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && Target.Length == 0)
            {
                Target = value;
                TargetKind = TargetKind.Pattern;
            }
        }
    }

    [JsonIgnore]
    public bool MirrorOnLeft
    {
        get => !string.Equals(Side, "right", StringComparison.OrdinalIgnoreCase);
        set => Side = value ? "left" : "right";
    }

    [JsonIgnore]
    public bool HasTarget => Target.Trim().Length > 0;

    [JsonIgnore]
    public bool IsFixedSize => FixedSize != null;

    [JsonIgnore]
    public (int Width, int Height)? FixedSize
    {
        get
        {
            var parts = WindowSize.Split('x');

            return parts.Length == 2 && int.TryParse(parts[0], out var width) && int.TryParse(parts[1], out var height) ? (width, height) : null;
        }
    }

    public BendConfig Normalize()
    {
        Percent = Math.Clamp(Percent, MinPercent, MaxPercent);
        Side = MirrorOnLeft ? "left" : "right";
        Target = (Target ?? "").Trim();
        TargetName ??= "";
        Monitor ??= "";

        // Older files marked "no position yet" with -1 / -1; negative positions are real ones on monitors left of or
        // above the primary display.
        if (WindowX == -1 && WindowY == -1)
            (WindowX, WindowY) = (NoPosition, NoPosition);
        WindowSize = string.IsNullOrWhiteSpace(WindowSize) ? FreeSize : WindowSize;

        if (FixedSize is { } size)
        {
            WindowWidth = size.Width;
            WindowHeight = size.Height;
        }

        WindowWidth = Math.Max(MinWindowWidth, WindowWidth / 8 * 8);
        WindowHeight = Math.Max(MinWindowHeight, WindowHeight);
        return this;
    }

    public BendConfig Clone()
    {
        return (BendConfig)MemberwiseClone();
    }

    public bool SameTarget(BendConfig other)
    {
        return Target == other.Target && TargetKind == other.TargetKind;
    }

    public bool SameGeometry(BendConfig other)
    {
        return Floating == other.Floating && MainMonitor == other.MainMonitor && FollowApp == other.FollowApp
            && UltraLowLatency == other.UltraLowLatency && (Floating
            ? WindowWidth == other.WindowWidth && WindowHeight == other.WindowHeight && MirrorOnLeft == other.MirrorOnLeft
            : Percent == other.Percent && MirrorOnLeft == other.MirrorOnLeft && string.Equals(Monitor, other.Monitor, StringComparison.OrdinalIgnoreCase));
    }

    public static BendConfig Load(string path)
    {
        var config = JsonSerializer.Deserialize<BendConfig>(File.ReadAllText(path), JsonOptions)
            ?? throw new InvalidDataException("Empty configuration.");

        return config.Normalize();
    }

    public void Save(string path)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }
}

internal enum TargetKind
{
    Pattern,

    App
}
