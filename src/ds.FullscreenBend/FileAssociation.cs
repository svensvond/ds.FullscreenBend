// Registers the .fb extension for the current user (HKCU\Software\Classes, no admin), so a double click opens it here.
// Depends on: Log.

using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ds.FullscreenBend;

internal static class FileAssociation
{
    private const string ProgId = "ds.FullscreenBend.Config";

    [DllImport("shell32.dll")]
    private static extern void SHChangeNotify(int eventId, uint flags, IntPtr item1, IntPtr item2);

    public static void Register()
    {
        try
        {
            var command = $"\"{Environment.ProcessPath}\" \"%1\"";

            using (var current = Registry.CurrentUser.OpenSubKey($@"Software\Classes\{ProgId}\shell\open\command"))
            {
                if (current?.GetValue(null) as string == command)
                    return;
            }

            using (var extension = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{BendConfig.FileExtension}"))
                extension.SetValue(null, ProgId);

            using (var progId = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}"))
                progId.SetValue(null, "ds.FullscreenBend");

            using (var icon = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}\DefaultIcon"))
                icon.SetValue(null, $"\"{Environment.ProcessPath}\",0");

            using (var open = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}\shell\open\command"))
                open.SetValue(null, command);

            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
            Log.Verbose("File extension .fb registered for the current user.");
        }
        catch (Exception ex)
        {
            Log.Warning($"File extension .fb could not be registered: {ex.Message}");
        }
    }
}
