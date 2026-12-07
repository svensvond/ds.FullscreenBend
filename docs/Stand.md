# Status

## Current state

0.5.4.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.5.3 released on GitHub; 0.5.3.1 committed on dev; 0.5.4.0 built (no errors or warnings), in publish (07.12.); not tested live.
- 0.5.4: click on the version checks for updates and asks at once (also in the info); messages fall in with a symbol per kind, below the tabs.

Next:
- Sven tests tt, uu, ss, rr (needs a release newer than the installed version: e.g. tag v0.5.3.0-alpha, install it, later a higher one); ll first (caught mouse), then oo, pp, qq, mm, nn, m, ee, kk, u, gg, hh, jj (and the open older ones).
- Open: own windows out of the captured picture, driver entry in the info, program file icon, configurable hotkeys, Explorer restart on resizing, automatic moving.

## Inbox

## Open questions

1. CHANGE Movable window: Explorer restart after resizing (point a)
   - After letting go of a new window size the virtual display is reloaded and – with "Explorer neu starten" on – Explorer restarts, which takes the most time. Leave out the Explorer restart for size changes of the movable window (only at Start), or keep it?
   Answer:

2. FIX "Automatisch verschieben" does not take effect (point d)
   - Since everything on "Start" acts at once (point ar), switching it on acts without "OK". A window taken out with "Herauslösen" or dragged out stays outside on purpose today. Pull it in right away when switching on, also after "Herauslösen"?
   Answer:

4. NEW Configurable hotkeys (point m)
   - Proposal: in Settings → Hotkeys each hotkey is a field; click it, press the new combination (at least Ctrl, Alt or Win plus a key), Esc cancels, a small "↺" sets it back to the default; if Windows or another program already uses the combination, the field turns red with "belegt". Like that?
   Answer:

5. NEW Configurable hotkeys (point m)
   - Besides "Fenster holen" and "Beenden": also a hotkey for Start/Stop of the area (none by default)?
   Answer:

6. FIX Program file: icon looks ugly (point x)
   - The program file carries the icon from 0.4.8 (orange monitor outline with a light strip, see tmp\ico_preview.png). Does Explorer still show an older picture (then it is the Windows icon cache), or is this icon itself ugly – and then: mockup with alternatives (e.g. filled tile behind the monitor, thicker strokes for small sizes)?
   Answer:

8. NEW License for FullscreenBend (Concept 1 Approach)
   - Correct the info window entry for the driver from "MikeTheTech, MIT" to "Copyright (c) 2024 Virtual Display, MIT"? (The license file itself is shipped since 0.4.10.)
   Answer:

14. FIX Own windows out of the captured picture (point ap)
   - Since 0.4.13 the movable window can no longer land on the virtual display. Mark our windows anyway as "not to be captured" (safe against any self-mirroring, but missing in your screenshots and screen sharing), or leave it?
   Answer:

16. NEW README with screenshots (point ax)
   - Who takes the screenshots: A Sven takes them and puts them into docs\images under the names above (Claude writes the text around them); B Claude takes pictures of the program windows that are open at that moment (only with consent each time, Claude does not click in the program – Sven sets up each state)?
   Answer:

## Details (0.4.3)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.3 c)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

## Details (0.4.7)

### FIX

x) FIX Program file: icon looks ugly (Concept 2.1, Plan 0.4.7 s)
   - What: the icon of the program file (.exe) still looks ugly.

ap) FIX Own windows out of the captured picture (Concept 2.1, Plan 0.4.7 aj)
   - What: rest of the fix against self-mirroring (0.4.13): Windows can mark our windows as "not to be captured", then they never show in the mirrored picture.
   - Note: then they are also missing in screenshots and screen sharing (Teams, Snipping Tool) – a black or empty spot.

### NEW

az) FIX Game window jumps back and forth (Concept 2.1, Plan 0.5.0 ao)
   - Status: ready to build
   - What: Borderlands (07.12.) sat in full screen on the 4K monitor (3840 × 2160); it was moved onto the virtual display, but each time the game put itself back on the main monitor within a fraction of a second, and the program pulled it back again – endlessly, every 5 s (on 04.12. it stayed, then the game ran in a window).
   - Cause: the game keeps itself on the monitor set in its own options (full screen); it does not let others move it.
   - Proposal: after the third jump back within a minute the program stops pulling it back, puts a warning in the log and a message ("„<App>“ springt immer wieder zurück – im Spiel auf Fenster oder randloses Fenster stellen"); the log says "moved" only when the window really stays.

bb) CHANGE Movable window: frame and moving already while it is set up (Concept 2.1, Plan 0.5.0 aq)
   - Status: ready to build
   - What: while the movable window is being set up (busy animation after Start or a new size), it already shows its frame with the title bar and can be dragged; the place where it is let go is kept when the setup is done.

ba) NEW Option: virtual display as main monitor (Concept 2.1, Plan 0.5.0 ap)
   - What: while the area runs the virtual display becomes the Windows main monitor; games in full screen then open on it by themselves (they use the main monitor), e.g. Borderlands. At Stop the old main monitor comes back.
   - Note: as long as it is on, the main taskbar with the start button, the desktop icons and new windows/dialogs of other programs open on the virtual display (i.e. in the area); with "Verschiebbares Fenster" that is only the window. Windows rearranges the monitor coordinates; switching takes a few seconds like Start.
   - Together with az: the fix stays useful for games set to a certain monitor.
   - Status: ready to build
   - Decided: switch on "Start" next to "Verschiebbares Fenster", acts at once and is saved with the setup (.fb); the main taskbar is hidden on the virtual display (start menu via the Windows key).

ay) FIX Log messages always in English (Concept 2.1, Plan 0.5.0 an)
   - Status: ready to build
   - What: the status messages are written into the log in the language of the interface, so the log is German or mixed; the log should always be English (the messages on screen stay in the chosen language).

ax) NEW README with screenshots and a description of the functions (Concept 2.2, Plan 0.5.0 am)
   - What: screenshots of the program in the README, each with a short description of what it shows; pictures in docs\images.
   - Proposal for the pictures: start.png (tab "Start" running), area.png (area at the edge of a monitor, whole screen), window.png (movable window with an app), settings.png (tab "Einstellungen"), info.png (info dialog).

ai) NEW Releases on GitHub (Concept 2.2, Plan 0.5.0 ai)
   - Status: in progress – release workflow and pack script in branch dev; first real run only with a tag on main.
   - What: every version as a release on GitHub: ZIP with program, driver and license files, checksum, changes from the changelog; tag `v<version>` (e.g. `v0.4.12.0-alpha`).
   - Decided: GitHub builds the release itself (GitHub Actions) when Sven pushes a version tag, only for tags on main (a tag on another branch is refused, no release); pushing tags and publishing stay with Sven.
   - Decided: ZIP as today (about 5 MB, needs the ".NET 8 Desktop Runtime").

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
