// Driver settings file (vdd_settings.xml) and reload through the driver's control pipe.
// Writes exactly one resolution, the one of the current area: a game in exclusive full screen can then only choose that
// size (with more sizes offered it switched the virtual display to another one and the area no longer fitted).
// Likewise only the refresh rate of the real monitor is offered (global refresh rates, the driver offers them for every
// resolution), so Windows takes it also when it chooses the mode itself.
// The original file is kept as vdd_settings.xml.before-fullscreenbend and is the base for every write.
// Depends on: Log. Works without admin when the file is writable (default ACL of C:\ subfolders).

using System.IO.Pipes;
using System.Text;
using System.Xml.Linq;
using Microsoft.Win32;

namespace ds.FullscreenBend;

internal static class DriverConfig
{
    private const string DefaultDirectory = @"C:\VirtualDisplayDriver";
    private const string FileName = "vdd_settings.xml";
    private const string BackupSuffix = ".before-fullscreenbend";
    private const string PipeName = "MTTVirtualDisplayPipe";

    public static string FilePath => Path.Combine(GetDirectory(), FileName);

    // onlyThis: only this resolution; otherwise the original ones plus this one (the app may choose another one).
    public static void Write(int width, int height, int refreshRate, bool onlyThis, string defaultTemplate)
    {
        var path = FilePath;
        var backup = path + BackupSuffix;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        if (!File.Exists(backup))
            File.Copy(File.Exists(path) ? path : defaultTemplate, backup);

        var document = XDocument.Load(backup);
        var root = document.Root ?? throw new InvalidDataException($"{FileName} has no root element.");
        var resolutions = root.Element("resolutions");

        if (resolutions == null)
        {
            resolutions = new XElement("resolutions");
            root.Add(resolutions);
        }

        var global = root.Element("global");

        if (global == null)
        {
            global = new XElement("global");
            root.Add(global);
        }

        if (refreshRate > 0)
        {
            global.Elements("g_refresh_rate").Remove();
            global.Add(new XElement("g_refresh_rate", refreshRate));
        }

        if (onlyThis)
            resolutions.RemoveNodes();

        var exists = resolutions.Elements("resolution")
            .Any(r => (int?)r.Element("width") == width && (int?)r.Element("height") == height);

        if (!exists)
        {
            resolutions.Add(new XElement("resolution",
                new XElement("width", width),
                new XElement("height", height),
                new XElement("refresh_rate", refreshRate)));
        }

        document.Save(path);
        Log.Verbose($"{FileName}: {(onlyThis ? "only" : "original resolutions plus")} {width}x{height}, refresh rate {refreshRate} Hz ({path}).");
    }

    public static bool TryReload()
    {
        try
        {
            using var pipe = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut);
            pipe.Connect(2000);

            var command = Encoding.Unicode.GetBytes("RELOAD_DRIVER");
            pipe.Write(command, 0, command.Length);
            pipe.Flush();

            Log.Verbose("Driver reload requested through control pipe.");
            return true;
        }
        catch (Exception ex) when (ex is TimeoutException or IOException or UnauthorizedAccessException)
        {
            Log.Warning($"Driver control pipe not available: {ex.Message}");
            return false;
        }
    }

    private static string GetDirectory()
    {
        using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\MikeTheTech\VirtualDisplayDriver");

        return key?.GetValue("VDDPATH") is string path && path.Length > 0 ? path : DefaultDirectory;
    }
}
