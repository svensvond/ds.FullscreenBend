# Concept – ds.FullscreenBend

## 1. Goal

Any app (original case: a Citrix session in full screen) should only take a fixed part of the main monitor and treat it as a whole monitor. Next to it there is local room to work. With Citrix, window snapping inside the session keeps working this way.

## 2. Core areas

### 2.1 Virtual area

- Independent of Citrix: works for any app. The original case Citrix has to run in full screen, only there the Desktop Viewer offers "virtual monitors".
- Approach: a virtual display driver ("Virtual Display Driver", signed, as in Cathode 1.0.6) gives Windows an additional display as large as the virtual area (e.g. 2688 × 2160 = 70 % of the 4K width). The app runs on it normally, also in full screen.
- A borderless window shows the picture of the virtual display on the set share of the 4K monitor (left/right adjustable), or – option "Verschiebbares Fenster" – in a movable window with a thin title bar (name, size, "Immer oben"); its inner size is the size of the virtual display (free by dragging corners and edges, or fixed 16:9 / 4:3 sizes that only move). The area ends above the taskbar. It reserves no space (a reserved area would count as a screen edge for Windows snap), so maximized local windows lie under it. The area is a normal window (other windows may cover it) and comes to the front when the app gets the focus. While it runs, a plain dark surface lies over the virtual display behind all windows (click-through, never in front), so no wallpaper shows around the app; it is gone on stopping.
- Apps get onto the virtual display by letting them go on the area (setting "Fenster in den Bereich ziehen": Aus / Mit Strg (default) / Automatisch; the window is put onto the virtual display at the matching spot, Windows snap never starts; while it would change over, the window is half see-through); a window dragged out over the edge of the area lands on the 4K monitor next to it, following the same setting (otherwise it stops at the edge); or automatically by the chosen app: a program (picked in the dialog "App auswählen") or a title pattern (main window, command line); "Automatisch verschieben" can be switched off, "Jetzt verschieben" moves at once.
- Mouse: if the app on the virtual display has the focus and the mouse enters the visible area, it jumps to the matching spot of the virtual display; the app gets real input, the keyboard follows the clicked window. At the edge to the local side it jumps back. Without focus the pointer stays local; a click into the area gives the app the focus. If another window lies over the area, the mouse does not jump there. No automatic pause: closing or moving the app leaves the area in place.
- Capture through the graphics card, full resolution, only on change. The window draws the mouse pointer itself.
- Rejected: intercepting monitor queries in the Citrix process (interfering with Citrix); shrinking the window by program after switching to full screen (does not work).
- Other monitors stay unchanged.
- The program manages the virtual display itself: install the driver, connect, set the resolution matching the share, arrange. No Cathode needed.
- Technology: C# tool, .NET 8.
- The virtual display sits outside on the chosen side (left/right), aligned at the top, so Citrix can combine it with the monitor next to it; for the user it is not a monitor of its own.
- A frame marks the mirrored area (Thin / Glowing / Off).
- Operation: graphical main window (WPF) in a glass design (translucent, blurred background on Windows 11, rounded cards, pills), accent colour (default orange) and base colour (default graphite) selectable; flat program icon in the accent colour (title bar, taskbar, notification area). Own title bar: logo and name (click → info with version and changelog), minimize, close. Tabs in a row (icon and text) with a sliding see-through accent surface: "Main" (monitor picture as real monitors with cable in real aspect ratios – share and side set by dragging, arrow keys/wheel for 1 % –, option "Verschiebbares Fenster" with size; card "App" with picker, "Jetzt verschieben" and the bar "Automatisch verschieben"; system state with rocker switch I/O for start/stop, values and last message, the "I" glowing while running), "Settings" (cards "Appearance": accent and base colour, language; "Behaviour": close minimizes, frame, Explorer; driver with install/uninstall after a question; .fb with recently used, each deletable; hotkeys) and "Log" (time, [LEVEL] coloured, values highlighted, line break switchable; text markable and copyable; levels filterable with counts, search field with clear button, copy, clear, log folder). Window resizable, size and position remembered (centred if off screen). Questions appear as dialogs in the program design. Start is disabled while the driver is not installed (hint to the settings). App via the dialog "App auswählen" (type at once, groups "Zuletzt verschoben" and "Offene Fenster" with icon, program and title; a line = program, typed text = title pattern; Enter/Esc). Footer: Exit left (red on hover), Reset, Apply – as icons with tooltips. Changes in both tabs only take effect with Apply (which also fetches the app); dragging the border takes effect at once. While a new size is applied the old area stays, the new one is greyed out with a busy animation until the area and Explorer are ready (the app is fetched afterwards); if it fails, the old one comes back. ✕ puts the program into the notification area (can be switched off); every button sinks in with a short accent ring when pressed; tray menu right above the icon, like a Windows 11 menu with the program header (icon, name, state): open, start/stop, configurations (submenu), exit. Ctrl+Alt+F11 brings the window, Ctrl+Alt+F12 exits.

## 3. Environment (found 03.12.2026)

- Monitors: left 2560×1440, right (main) 3840×2160.
- Citrix Workspace App 25.8.10, new Desktop Viewer; the full-screen window currently spans both monitors.
- All Citrix programs are 32 bit. Two are involved:
  - Desktop Viewer (.NET 8): sets size and position of the full-screen window; queries monitors, monitor info and screen metrics. Has its own monitor selection for full screen (custom layout).
  - Session engine (WFICA32): reports the session's monitors to the server; queries monitors, monitor info, screen metrics, display settings, display topology and work area.
- Visual Studio 2026 Community with C++ tools present.
- Virtual Display Driver installed through Cathode 1.0.6; Citrix visible in the mirrored picture (tested by Sven).
