# Developer

## Requirements

- .NET SDK 10 (builds the target `net8.0-windows`), installed system-wide.
- Driver "Virtual Display Driver" 25.7.23 lies in the project under `driver\` (four driver files and the zip `VirtualDisplayDriver-x86.Driver.Only.zip`, no version folder; from GitHub, SHA-256 of the zip checked, signed by SignPath Foundation, valid until 07.09.2027); copied to `publish\driver\`.

## Build and run

- `build.cmd` → `src\build.ps1` → `dotnet build`, output to `publish\`.
- Run: `publish\ds.FullscreenBend.exe` (WPF main window + notification area icon); the area only after Start, with command line/.fb at once. ✕ only hides the window (setting, default on) – exit via ⏻, tray menu or Ctrl+Alt+F12; Ctrl+Alt+F11 brings the window. Before building: if the program is stopped it may be killed; if the area runs, exit first (otherwise the virtual display stays connected).
- Command line: `ds.FullscreenBend.exe ["<file>.fb"] [-window "<title*>"] [-size <percent>]` (also `/window`, `/size`). The file first, then `-window`/`-size` override.
- One instance per user session (mutex `Local\ds.FullscreenBend`); a second start passes its arguments through the named pipe `ds.FullscreenBend.<SessionId>` to the running instance and ends.
- Settings and log: `%LOCALAPPDATA%\ds.FullscreenBend\settings.json` (language, Explorer, close minimizes, frame, accent and base colour, recently used .fb files (10), current configuration, window size and position (centred on the main monitor at start if the title bar is not visible on any monitor); written on Apply, Start, loading a .fb and dragging the border), `log.txt` (line: time, level Verbose/Info/Warning/Error, text; a log without levels is moved once to `log-alt.txt` on start; "Clear log" empties the file).
- Unexpected errors on the UI thread are caught by `DispatcherUnhandledException`: logged as Error and shown in the footer, the program keeps running.
- Changelog: `docs\Changelog.md` is embedded into the program as resource `Changelog.md` (info dialog → Changelog).
- `.fb` file: JSON with `side` (left/right), `percent`, `taskbarOverlap`, `windowTitle`. The extension is registered on every start under `HKCU\Software\Classes` (ProgId `ds.FullscreenBend.Config`).
- Admin part (the program starts itself through UAC): `--setup <width> <height>` (write the settings file, install or restart the device), `--uninstall` (only remove the device `Root\MttVDD`).

## Flow

- Size: width = share of the main monitor width, rounded to multiples of 8; height = monitor height, without "Full height" the height of the work area (leaves out the taskbar, even if Explorer has just pushed it aside and reports its position outside); taskbar position only as fallback.
- Driver: if the virtual display lacks the resolution, `vdd_settings.xml` is written from the backup `*.before-fullscreenbend` plus exactly this resolution (path from `HKLM\SOFTWARE\MikeTheTech\VirtualDisplayDriver\VDDPATH`, else `C:\VirtualDisplayDriver`; file writable for users) and reloaded through the pipe `\\.\pipe\MTTVirtualDisplayPipe` with `RELOAD_DRIVER` (no admin). If the resolution does not come (15 s), reload a second time; if that fails too, device state into the log and "Driver is stuck" + button "Restart driver" (admin part only on click). Without installed device Start is refused (button disabled, hint); installing only via "Install" in the settings after a question.
- Connect: adapter name "Virtual Display Driver" via `ChangeDisplaySettingsEx` (NORESET, then apply globally) outside all real monitors on the chosen side (left of the leftmost / right of the rightmost, aligned at the top) – otherwise Citrix rejects e.g. 2 + 3; the mouse reaches it only through the mirror area; disconnected on exit. The device name (DISPLAYn) changes after every reload.
- Windows: mirror window + border (6 px, grip) as app bar, not topmost; border and frame (click-through window with per-pixel alpha, `UpdateLayeredWindow`) are owned by the mirror window. A WinEvent hook on the foreground change brings the mirror window to the front (`HWND_TOP`) when the app has the focus; "Full height" on: topmost only while the app has the focus (else `HWND_NOTOPMOST` and placed right below the new foreground window), and while topmost only put above the taskbar again if the taskbar lies in front in the z-order (check every second, at most 5× in 30 s) – setting it all the time made Explorer run at full load. Dragging the border → semi-transparent preview (click-through) with percent and size, new width on letting go; mouse switching rests meanwhile. While applying, the old windows stay (mouse switching suspended, border locked) under a click-through greyed-out area with busy animation over the new area; replaced only when the new size stands, after the Explorer restart (taskbar visible, its position unchanged for 1 s, desktop window present; at most 8 s); the app is fetched afterwards in the background (ends when the area is rebuilt or stopped). Stop during setup abandons it at once (state "Stopped"; the setup ends at its next step). If a new width fails, the previous one is applied once more (not with a stuck driver). After an Explorer restart (TaskbarCreated) the mirror window registers as app bar again.
- Mouse switching (low-level hook): jumps only if the foreground window touches the virtual display with at least 64 × 64 px and the mirror window is on top at that spot (`WindowFromPoint`), or if a window is being moved/sized (`GetGUIThreadInfo`, `GUI_INMOVESIZE`) and Ctrl is held or the setting "drag into the area" is on – so windows can be dragged into the area. Click on the mirror window without that focus → pointer to the matching spot, click repeated there via `SendInput` (own injected clicks are ignored); if the app loses the focus, the pointer comes back on the next move.
- Window by title: the first visible window whose title matches the pattern (`*` any, case-insensitive) is put onto the virtual display and maximized (windows without title bar, e.g. Citrix full screen: only set to the display size); checked after 1.5 s and set again up to 3×; awaited up to 60 s after Start/Apply (in the background, after the busy animation).
- Restart Explorer (option, default on): after Start and every size change end all explorer.exe of the session, wait for `Shell_TrayWnd` (6 s), else start explorer.exe; wait until the taskbar has settled; only then create mirror window/app bar.
- Look: `AppTheme` puts the changing brushes (Accent, AccentSoft, AccentHover, AccentLight, AccentColor, Bg, BgSolid, BaseTile, LogoBrush) into the application resources (used as DynamicResource) and draws the flat program icon in the accent colour; `WindowBackdrop` sets dark mode, round corners and, from Windows 11 22H2 (build 22621), the acrylic backdrop behind the transparent WPF content (else opaque base colour).

## Structure

- `src\ds.FullscreenBend\` – C# program (x64, PerMonitorV2): main window and dialogs WPF; mirror, border and frame windows WinForms, all in the WPF message loop. `System.IO` as global using in the project (WPF removes it from the implicit usings); `System.Drawing` and `System.Windows.Forms` are global too – WPF types with the same name need an alias.
  - `Program.cs` start, admin part, single instance, theme; `CommandLine.cs` command line and pipe to the running instance.
  - `MainWindow.xaml` + `.xaml.cs` main window (Apply/Reset, log tab with filters, window title warning every 2 s, window size), hotkeys; `MainWindow.Look.cs` tabs with sliding indicator, state pill with heartbeat, colour pickers, icon; `MainWindow.Diagram.cs` monitor picture; `Theme.xaml` static colours, icons and styles; `AppTheme.cs` accent/base colour and program icon; `WindowBackdrop.cs` translucent window background; `DialogWindow.cs` frame of the dialogs; `ConfirmWindow.cs` question dialog (instead of the Windows message box); `InfoWindows.cs` info dialog and changelog; `LogoAnimation.cs` logo wiggle (hover, opening); `WindowPickerWindow.cs` window title dialog; `TrayIcon.cs` notification area icon; `Texts.cs` texts German/English.
  - `Assets\app.svg` icon template, `Assets\app.ico` (16–256 px, flat, orange; rendered from the SVG with headless Edge via `tmp\icon-render\render.html`; icon of the .exe).
  - `AppSettings.cs` program settings; `BendConfig.cs` configuration (.fb); `FileAssociation.cs` file extension; `Log.cs` log with levels.
  - `BendController.cs` flow; `VirtualDisplay.cs` connect/disconnect; `DriverConfig.cs` settings file, reload; `DriverSetup.cs` admin part; `NativeSetup.cs` SetupAPI.
  - `DisplayLayout.cs` geometry; `MirrorWindow.cs` mirror window, app bar; `SplitterWindow.cs` border with grip; `SplitterPreview.cs` preview while dragging; `BusyOverlay.cs` greyed-out area with busy animation; `FrameWindow.cs` frame; `ExplorerRestart.cs` Explorer restart; `DesktopMirror.cs` capture (DXGI Desktop Duplication) and display (D3D11);
    `PointerShape.cs` pointer image; `MouseRouter.cs` mouse switching through a low-level hook; `WindowFinder.cs` find/move windows; `Native.cs` Win32.
- Packages (NuGet → `packages\`): Vortice.Direct3D11, Vortice.DXGI, Vortice.D3DCompiler.

## Pitfalls

- `ChangeDisplaySettingsEx` directly with `CDS_UPDATEREGISTRY` fails when connecting (−1); only NORESET + global apply works.
- Too many resolutions in `vdd_settings.xml` (86 tested) crash the driver (device error after start); up to 3 additional ones work.
- Uninstalling the device also affects Cathode (same driver).
- If the program crashes, the virtual display stays connected (set again on the next start).
- Pointers that invert pixels (e.g. text cursor) appear black.
