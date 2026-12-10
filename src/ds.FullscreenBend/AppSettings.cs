// Program settings: language, log line break, Explorer restart option, looking for updates, close button behaviour, dragging into the area, frame style, recently used .fb files and moved apps,
// the current bend setup and the main window size and position. Stored as JSON in %LOCALAPPDATA%\ds.FullscreenBend\settings.json.
// Depends on: BendConfig, Texts (AppLanguage), Log.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace ds.FullscreenBend;

internal sealed class AppSettings
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ds.FullscreenBend", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppLanguage Language { get; set; } = AppLanguage.System;

    public bool RestartExplorer { get; set; } = true;

    public bool TurnMonitorOff { get; set; }

    public bool CloseMinimizesToTray { get; set; } = true;

    public bool LogWrap { get; set; }

    public bool CheckUpdates { get; set; } = true;

    public DragMode DragIntoArea { get; set; } = DragMode.WithCtrl;

    public FrameStyle Frame { get; set; } = FrameStyle.Line;

    public AccentColor Accent { get; set; } = AccentColor.Orange;

    public BaseColor Base { get; set; } = BaseColor.Graphite;

    public List<string> RecentConfigs { get; set; } = [];

    public List<RecentApp> RecentApps { get; set; } = [];

    public BendConfig Bend { get; set; } = new();

    public double WindowWidth { get; set; }

    public double WindowHeight { get; set; }

    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }

    public void AddRecentConfig(string path)
    {
        RecentConfigs.RemoveAll(entry => string.Equals(entry, path, StringComparison.OrdinalIgnoreCase));
        RecentConfigs.Insert(0, path);

        if (RecentConfigs.Count > MaxRecentConfigs)
            RecentConfigs.RemoveRange(MaxRecentConfigs, RecentConfigs.Count - MaxRecentConfigs);
    }

    public List<string> GetExistingRecentConfigs()
    {
        return RecentConfigs.Where(File.Exists).ToList();
    }

    private const int MaxRecentConfigs = 10;

    private const int MaxRecentApps = 8;

    public void AddRecentApp(RecentApp app)
    {
        RecentApps.RemoveAll(entry => string.Equals(entry.Process, app.Process, StringComparison.OrdinalIgnoreCase));
        RecentApps.Insert(0, app);

        if (RecentApps.Count > MaxRecentApps)
            RecentApps.RemoveRange(MaxRecentApps, RecentApps.Count - MaxRecentApps);
    }

    // Up to 0.4.8 the frame styles were "Thin" and "Glow", up to 0.4.11 also "Glass"; all of them are now "Line".
    private static string MigrateFrame(string json)
    {
        return System.Text.RegularExpressions.Regex.Replace(json, "(\"Frame\"\\s*:\\s*)\"(Thin|Glow|Glass)\"",
            match => match.Groups[1].Value + "\"Line\"");
    }

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(MigrateFrame(File.ReadAllText(FilePath)), JsonOptions) ?? new AppSettings();
                settings.Bend = (settings.Bend ?? new BendConfig()).Normalize();
                return settings;
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Settings could not be read, using defaults: {ex.Message}");
        }

        return new AppSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
    }
}

internal sealed class RecentApp
{
    public string Process { get; set; } = "";

    public string Name { get; set; } = "";

    public string Title { get; set; } = "";

    public string Path { get; set; } = "";
}

internal enum DragMode
{
    Off,

    WithCtrl,

    Automatic
}
