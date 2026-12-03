// One bend setup: side, width share, taskbar overlapping, window title pattern. Saved as .fb file (JSON).
// Depends on: nothing.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace ds.FullscreenBend;

internal sealed class BendConfig
{
    public const int MinPercent = 10;
    public const int MaxPercent = 95;
    public const string FileExtension = ".fb";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public string Side { get; set; } = "left";

    public int Percent { get; set; } = 70;

    public bool TaskbarOverlap { get; set; }

    public string WindowTitle { get; set; } = "";

    [JsonIgnore]
    public bool MirrorOnLeft
    {
        get => !string.Equals(Side, "right", StringComparison.OrdinalIgnoreCase);
        set => Side = value ? "left" : "right";
    }

    public BendConfig Normalize()
    {
        Percent = Math.Clamp(Percent, MinPercent, MaxPercent);
        Side = MirrorOnLeft ? "left" : "right";
        WindowTitle ??= "";
        return this;
    }

    public BendConfig Clone()
    {
        return (BendConfig)MemberwiseClone();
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
