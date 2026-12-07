// Driver settings file (vdd_settings.xml) and reload through the driver's control pipe.
// Writes the original resolutions plus exactly one resolution for the current share: the driver fails with long lists.
// The refresh rate of the real monitor is added to the global refresh rates (the driver offers them for every resolution).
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

    public static void Write(int width, int height, int refreshRate, string defaultTemplate)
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

        if (!global.Elements("g_refresh_rate").Any(rate => (int?)rate == refreshRate))
            global.Add(new XElement("g_refresh_rate", refreshRate));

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
        Log.Verbose($"{FileName}: original resolutions plus {width}x{height}, refresh rates plus {refreshRate} Hz ({path}).");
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
