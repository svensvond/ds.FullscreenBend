# Status

## Current state

0.4.13.1-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.13 committed locally (not pushed); 0.4.13.1 built (no errors or warnings), in publish (05.12.); not tested live.
- 0.4.13.1: "Ziel" shows a window running in the area even if it does not match the target ("Herauslösen" active); dragging the running movable window in the monitor picture no longer brings up "Verwerfen"/"OK".

Next:
- Sven tests ll first (caught mouse), then mm, nn, m, ee, kk, u, gg, hh, jj (and the open older ones).
- Open: own windows out of the captured picture, target pattern "notepad*", driver entry in the info, program file icon, title bar text, configurable hotkeys, Explorer restart on resizing, automatic moving; later releases and update.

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

10. NEW Releases on GitHub (point ai)
   - What goes into the ZIP? A like today (about 5 MB, the PC needs the ".NET 8 Desktop Runtime", the program names it with a link if it is missing; recommended); B everything included (about 70 MB, nothing to install).
   Answer:

11. NEW Update from inside the program (point aj)
   - How is it installed? A ZIP as today, the program unpacks itself next to its exe: small updater of our own, no installer, no new dependency (recommended); B installer with the library "Velopack": setup file, program in the user's folder, start menu entry, small delta updates – but a new dependency and a different way of installing.
   Answer:

12. NEW Update from inside the program (point aj)
   - When does it look and what does it do? Proposal: at start and then once a day; if there is a newer version a hint "Update 0.5.1" in the footer bar next to the version plus a toast; click → dialog with the changes and "Jetzt aktualisieren" / "Später"; a switch "Nach Updates suchen" in the settings (default on). Like that, or install by itself at exit?
   Answer:

13. NEW Update from inside the program (point aj)
   - All versions are "-alpha" today. Should the program offer pre-releases as updates (A always, recommended while everything is alpha; B only with a switch "Vorabversionen" in the settings)?
   Answer:

14. FIX Own windows out of the captured picture (point ap)
   - Since 0.4.13 the movable window can no longer land on the virtual display. Mark our windows anyway as "not to be captured" (safe against any self-mirroring, but missing in your screenshots and screen sharing), or leave it?
   Answer:

## Details (0.4.3)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.3 c)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

ar) CHANGE Everything on "Start" acts at once (Concept 2.1, Plan 0.4.7 al)
   - Status: ready to build
   - What: every change on the tab "Start" is taken over and saved at once: monitor picture (side, monitor, share, window place and size), "Verschiebbares Fenster", window size, target, "Automatisch verschieben". "Verwerfen"/"OK" only for the tab "Einstellungen".
   - Note: while the area runs, a new side, monitor, share or switching the movable window re-applies the area as "OK" does today (some seconds, Explorer restart if switched on).

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

## Details (0.4.7)

### FIX

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Status: ready to build
   - Decided: format as above; in brackets the app whose window really runs on the virtual display (not the target or pattern); nothing in brackets when none runs.

x) FIX Program file: icon looks ugly (Concept 2.1, Plan 0.4.7 s)
   - What: the icon of the program file (.exe) still looks ugly.

af) FIX Target choice: pattern "notepad*" finds nothing (Concept 2.1, Plan 0.4.7 aa)
   - What: in the dialog "Fenster oder Programm wählen" "notepad*" shows no hit, although "notepad.exe" can be chosen.
   - Cause: a text with * is only compared with the whole window title (from its start); Notepad's title is e.g. "Unbenannt – Editor", the program name is not looked at. Without * name, title and program are searched anywhere.
   - Status: ready to build
   - Decided: a pattern with * also matches the program name (e.g. "notepad*" → notepad.exe, notepad++.exe), in the dialog and when moving automatically, as well as the window title.

aq) FIX Moving the window in the monitor picture shows the OK/Verwerfen bar (Concept 2.1, Plan 0.4.7 ak)
   - Status: ready to build (with ar)
   - What: rest after 0.4.13.1 (running area fixed): while the area is stopped, a new window place in the picture still counts as a change with "Verwerfen"/"OK".
   - Decided: moving always acts at once, also while stopped.

ap) FIX Own windows out of the captured picture (Concept 2.1, Plan 0.4.7 aj)
   - What: rest of the fix against self-mirroring (0.4.13): Windows can mark our windows as "not to be captured", then they never show in the mirrored picture.
   - Note: then they are also missing in screenshots and screen sharing (Teams, Snipping Tool) – a black or empty spot.

### NEW

ai) NEW Releases on GitHub (Concept 2.2, Plan 0.5.0 ai)
   - Status: in progress – release workflow and pack script in branch dev; first real run only with a tag on main.
   - What: every version as a release on GitHub: ZIP with program, driver and license files, checksum, changes from the changelog; tag `v<version>` (e.g. `v0.4.12.0-alpha`).
   - Decided: GitHub builds the release itself (GitHub Actions) when Sven pushes a version tag, only for tags on main (a tag on another branch is refused, no release); pushing tags and publishing stay with Sven.

aj) NEW Update from inside the program (Concept 2.2, Plan 0.5.0 aj)
   - What: the program finds a newer release on GitHub, shows it with its changes and updates itself after a click (download, checksum, stop area, replace, restart); settings, log and driver stay untouched.
   - Mockup: after the questions on releases and update are answered (hint in the footer bar, update dialog).

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
