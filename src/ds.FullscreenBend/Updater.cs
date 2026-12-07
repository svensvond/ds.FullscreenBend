// Update from the GitHub releases: finds the newest release (pre-releases included) with a ZIP and its checksum,
// downloads the ZIP, checks the SHA-256 checksum and unpacks it into a temporary folder. A small PowerShell script then
// waits for the program to end, copies the files next to the exe and starts the program again; its result is read at
// the next start. Settings, log and the installed driver are not touched.
// Depends on: Log.

using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace ds.FullscreenBend;

internal sealed record UpdateInfo(Version Version, string Tag, string Notes, string ZipUrl, string ChecksumUrl);

internal static class Updater
{
    private const string Repository = "svensvond/ds.FullscreenBend";

    private static readonly HttpClient Http = CreateClient();

    private static string WorkFolder => Path.Combine(Path.GetTempPath(), "ds.FullscreenBend-update");

    private static string ResultFile => Path.Combine(Path.GetTempPath(), "ds.FullscreenBend-update.txt");

    public static Version CurrentVersion => typeof(Updater).Assembly.GetName().Version ?? new Version(0, 0);

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ds.FullscreenBend");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    // Newest release on GitHub with a download, also when it is not newer than this one; null before the first check.
    public static Version? LatestOnline { get; private set; }

    // "Neueste Version installiert (0.5.5.0) – online: 0.5.3.0"
    public static string WithOnline(string text)
    {
        return LatestOnline is { } online ? $"{text} – {Texts.Get("OnlineVersion", online)}" : text;
    }

    public static async Task<UpdateInfo?> FindNewerAsync()
    {
        var json = await Http.GetStringAsync($"https://api.github.com/repos/{Repository}/releases?per_page=30");
        using var document = JsonDocument.Parse(json);
        UpdateInfo? newest = null;

        foreach (var release in document.RootElement.EnumerateArray())
        {
            if (release.TryGetProperty("draft", out var draft) && draft.GetBoolean())
                continue;

            var tag = release.GetProperty("tag_name").GetString() ?? "";

            if (ParseVersion(tag) is not { } version || newest != null && version <= newest.Version)
                continue;

            var zip = "";
            var checksum = "";

            foreach (var asset in release.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";

                if (name.EndsWith(".zip.sha256", StringComparison.OrdinalIgnoreCase))
                    checksum = url;
                else if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    zip = url;
            }

            if (zip.Length == 0 || checksum.Length == 0)
                continue;

            var notes = release.TryGetProperty("body", out var body) ? body.GetString() ?? "" : "";
            newest = new UpdateInfo(version, tag, notes, zip, checksum);
        }

        LatestOnline = newest?.Version;
        return newest != null && newest.Version > CurrentVersion ? newest : null;
    }

    // "v0.5.1.0-alpha" -> 0.5.1.0
    private static Version? ParseVersion(string tag)
    {
        var text = tag.TrimStart('v', 'V');
        var dash = text.IndexOf('-');

        if (dash >= 0)
            text = text[..dash];

        return Version.TryParse(text, out var version) ? version : null;
    }

    public static async Task<string> DownloadAsync(UpdateInfo update)
    {
        if (Directory.Exists(WorkFolder))
            Directory.Delete(WorkFolder, true);

        Directory.CreateDirectory(WorkFolder);

        var zip = Path.Combine(WorkFolder, "update.zip");

        await using (var download = await Http.GetStreamAsync(update.ZipUrl))
        await using (var file = File.Create(zip))
            await download.CopyToAsync(file);

        var expected = (await Http.GetStringAsync(update.ChecksumUrl)).Trim().Split(' ', '\t')[0].ToLowerInvariant();
        string actual;

        await using (var file = File.OpenRead(zip))
            actual = Convert.ToHexString(await SHA256.HashDataAsync(file)).ToLowerInvariant();

        if (expected != actual)
            throw new InvalidDataException($"checksum does not match (expected {expected}, got {actual})");

        var files = Path.Combine(WorkFolder, "files");
        ZipFile.ExtractToDirectory(zip, files);

        if (!File.Exists(Path.Combine(files, "ds.FullscreenBend.exe")))
            throw new InvalidDataException("the ZIP does not contain ds.FullscreenBend.exe");

        Log.Write($"Update {update.Tag} downloaded, checksum {actual} correct, unpacked to {files}.");
        return files;
    }

    public static void StartReplacing(string files)
    {
        var target = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
        var exe = Environment.ProcessPath ?? Path.Combine(target, "ds.FullscreenBend.exe");
        var script = Path.Combine(WorkFolder, "update.ps1");
        File.WriteAllText(script, Script);

        var start = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, CreateNoWindow = true };

        foreach (var argument in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-File", script,
                     "-ProcessId", Environment.ProcessId.ToString(), "-Source", files, "-Target", target, "-Exe", exe, "-Result", ResultFile })
            start.ArgumentList.Add(argument);

        Process.Start(start);
        Log.Write($"Updater started: replaces the files in {target} after the program has ended, then starts it again.");
    }

    // Result of the last update ("ok" or "error: …"), or null if there was none; read only once.
    public static string? TakeLastResult()
    {
        try
        {
            if (!File.Exists(ResultFile))
                return null;

            var result = File.ReadAllText(ResultFile).Trim();
            File.Delete(ResultFile);

            if (Directory.Exists(WorkFolder))
                Directory.Delete(WorkFolder, true);

            return result;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Warning($"Result of the last update could not be read: {ex.Message}");
            return null;
        }
    }

    private const string Script = """
        param([int]$ProcessId, [string]$Source, [string]$Target, [string]$Exe, [string]$Result)

        try { Wait-Process -Id $ProcessId -Timeout 60 -ErrorAction Stop } catch { }
        Start-Sleep -Milliseconds 500

        try {
            Copy-Item -Path (Join-Path $Source '*') -Destination $Target -Recurse -Force -ErrorAction Stop
            Set-Content -Path $Result -Value 'ok' -Encoding UTF8
        }
        catch {
            Set-Content -Path $Result -Value ('error: ' + $_.Exception.Message) -Encoding UTF8
        }

        Start-Process -FilePath $Exe
        """;
}
