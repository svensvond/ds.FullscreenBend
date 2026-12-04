// Puts back the wallpaper of the virtual display that 0.3.9.12 replaced by a dark picture (kept in wallpaper.txt),
// and deletes that picture. Called before the virtual display is disconnected; does nothing once restored.
// Depends on: IDesktopWallpaper (Windows shell COM), Log.

using System.Runtime.InteropServices;

namespace ds.FullscreenBend;

internal static class VirtualWallpaper
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ds.FullscreenBend");

    private static readonly string StateFile = Path.Combine(Folder, "wallpaper.txt");

    public static void Restore()
    {
        if (!File.Exists(StateFile))
            return;

        try
        {
            var lines = File.ReadAllLines(StateFile);
            var wallpaper = (IDesktopWallpaper)new DesktopWallpaper();
            var original = lines.Length > 1 ? lines[1] : "";

            wallpaper.SetWallpaper(lines[0], original);
            File.Delete(StateFile);
            Log.Verbose($"Wallpaper of the virtual display restored (\"{original}\").");

            foreach (var image in Directory.GetFiles(Folder, "dark-*.png"))
                File.Delete(image);
        }
        catch (Exception ex)
        {
            Log.Error($"Restoring the wallpaper of the virtual display failed: {ex.Message}");
        }
    }


    // --- Shell COM

    [ComImport, Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD")]
    private class DesktopWallpaper
    {
    }

    [ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IDesktopWallpaper
    {
        void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitorId, [MarshalAs(UnmanagedType.LPWStr)] string wallpaper);
    }
}
