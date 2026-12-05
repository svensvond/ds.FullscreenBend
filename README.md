# ds.FullscreenBend

Version 0.4.13.0-alpha – Deep Subsystem

Any app (e.g. a Citrix session in full screen) runs on a virtual display; ds.FullscreenBend shows its picture on an adjustable part of the main monitor. Next to it there is room for local programs, the mouse moves seamlessly between both.

## Features

- Glass design (translucent on Windows 11) with selectable accent and base colour; flat program icon in the accent colour; questions as dialogs in the same design. Tabs "Main", "Settings" and "Log" (coloured, filterable by level and text, clearable); monitor picture with real monitors, share and side set by dragging; window size and position remembered; everything on "Main" takes effect at once, settings with OK in a floating bar ("Verwerfen" discards them); target patterns match the window title or the program name; the movable window's title names the app really running in it; messages as toasts; info with version and changelog on a click on logo or name; notification area icon with menu.
- Own virtual display: install, restart and uninstall the driver from the program; the display sits outside on the chosen side, connected on Start, disconnected on Stop/Exit; Start stays disabled until the driver is installed.
- Start/Stop with a large ring button (state and values below, running line while setting up, green glow while running); "Beenden" in the footer bar; with command line or .fb file the area starts at once.
- The mouse only switches when the app on the virtual display has the focus; a click into the area gives it the focus. Windows are moved into the area by letting them go there and dragged out over its edge onto the monitor (Off / with Ctrl / automatic; the window turns half see-through when it changes over).
- Side (left/right) and share of width (10–95 %); the border can also be dragged on the screen at a grip. Or as a movable window ("Immer oben" switchable) of free size or a fixed 16:9 / 4:3 size. While a new size is set up the area is greyed out with a busy animation until the area and Explorer are ready; the app is fetched afterwards.
- The area ends above the taskbar. It is a normal window and comes to the front when the app gets the focus. Around the app it shows a plain dark background instead of the wallpaper.
- Edge of the area: accent line with a grip; frame around the area on or off.
- Option "Restart Explorer" after Start and every size change.
- Choose the app in a dialog (recently moved and open windows) or as a title pattern (with `*`, also on the command line); moved automatically (switchable, also when opened later) or with "Jetzt verschieben", taken back out with "Herauslösen".
- Save and load the setup as a `.fb` file (recently used in the settings, deletable, also by double click).
- Close (✕) optionally puts the program into the notification area; its menu opens right above the icon. Buttons give feedback when pressed.
- Interface German / English / System.

## Technology

C#, .NET 8 (WPF interface), Direct3D 11 / DXGI Desktop Duplication; virtual display driver "Virtual Display Driver" (MIT).

## Quick start

1. `build.cmd`
2. Start `publish\ds.FullscreenBend.exe`, click the system bar at the bottom to start, confirm the administrator prompt if needed (driver installation).
3. Choose the app in the card "Ziel" or use the command line: `ds.FullscreenBend.exe -window "Title*" -size 70`. Exit: "Beenden" bottom left, tray menu or Ctrl+Alt+F12.

Details: [docs/Developer.md](docs/Developer.md), [docs/Concept.md](docs/Concept.md).

## License

Copyright 2026 Deep Subsystem. [PolyForm Noncommercial License 1.0.0](LICENSE.txt): free for private and non-profit use; selling it, passing it on for money or offering paid services with it is not allowed. Companies need permission from Deep Subsystem. The virtual display driver has its own MIT license ([driver/LICENSE.txt](driver/LICENSE.txt)).
