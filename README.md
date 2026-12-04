# ds.FullscreenBend

Version 0.3.9.17-alpha – determ sense

Any app (e.g. a Citrix session in full screen) runs on a virtual display; ds.FullscreenBend shows its picture on an adjustable part of the main monitor. Next to it there is room for local programs, the mouse moves seamlessly between both.

## Features

- Glass design (translucent on Windows 11) with selectable accent and base colour; flat program icon in the accent colour; questions as dialogs in the same design. Tabs "Main", "Settings" and "Log" (coloured, filterable by level and text, clearable), monitor picture; window size and position remembered; changes take effect with Apply, Reset discards them; info with version and changelog on a click on logo or name; notification area icon with menu.
- Own virtual display: install, restart and uninstall the driver from the program; the display sits outside on the chosen side, connected on Start, disconnected on Stop/Exit; Start stays disabled until the driver is installed.
- All actions as icons in the footer: Exit, Reset, Apply, Start/Stop; with command line or .fb file the area starts at once. State "ACTIVE" with heartbeat in the title bar.
- The mouse only switches when the app on the virtual display has the focus; a click into the area gives it the focus. Windows are moved into the area by letting them go there and dragged out over its edge onto the monitor (Off / with Ctrl / automatic; a frame on the window shows when it changes over).
- Side (left/right) and share of width (10–95 %); the border can also be dragged on the screen at a grip. While a new size is set up the area is greyed out with a busy animation until the area and Explorer are ready; the app is fetched afterwards.
- The area ends above the taskbar. It is a normal window and comes to the front when the app gets the focus. Around the app it shows a plain dark background instead of the wallpaper.
- Frame around the area: Thin, Glowing or Off.
- Option "Restart Explorer" after Start and every size change.
- Move a window by title (with `*`) onto the virtual display – via a dialog (click into the field, type, Enter) or the command line; warning when no window matches.
- Save and load the setup as a `.fb` file (recently used in the settings, deletable, also by double click).
- Close (✕) optionally puts the program into the notification area; its menu opens right above the icon. Buttons give feedback when pressed.
- Interface German / English / System.

## Technology

C#, .NET 8 (WPF interface), Direct3D 11 / DXGI Desktop Duplication; virtual display driver "Virtual Display Driver" (MIT).

## Quick start

1. `build.cmd`
2. Start `publish\ds.FullscreenBend.exe`, press ▶ (Start), confirm the administrator prompt if needed (driver installation).
3. Choose a window or use the command line: `ds.FullscreenBend.exe -window "Title*" -size 70`. Exit: ⏻ bottom left, tray menu or Ctrl+Alt+F12.

Details: [docs/Developer.md](docs/Developer.md), [docs/Concept.md](docs/Concept.md).
