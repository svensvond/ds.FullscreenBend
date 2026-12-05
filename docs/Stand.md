# Status

## Current state

0.4.7.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.6 committed locally (not pushed); 0.4.7.0 built (no errors or warnings), in publish (05.12.), not tested live.
- 0.4.7: window onto monitor 2 (left of the main monitor) works; app window that jumps out by itself is pulled back, positions in the log; large card when the driver is missing; system bar says "Initiiert …" and no longer "Fenster".

Next:
- Sven tests cc, dd, ee, u (and the open older ones).
- Open: title bar text, window moving at once in the monitor picture, configurable hotkeys, place of the last message, Explorer restart on resizing, automatic moving.

## Inbox

## Open questions

1. CHANGE Movable window: Explorer restart after resizing (point a)
   - After letting go of a new window size the virtual display is reloaded and – with "Explorer neu starten" on – Explorer restarts, which takes the most time. Leave out the Explorer restart for size changes of the movable window (only at Start), or keep it?
   Answer:

2. FIX "Automatisch verschieben" does not take effect (point d)
   - Today the switch only takes effect with Apply (✓), and a window taken out with "Herauslösen" or dragged out stays outside on purpose. Should switching it on act at once (without Apply) and pull the app in right away, also after "Herauslösen"?
   Answer:

3. CHANGE System bar at the bottom: last message (point e)
   - Where does the last status message go instead: short notice above the footer that fades out, in the footer between Exit and Reset, or only in the tab "Log"?
   Answer:

4. FIX Movable window: title bar text (point g)
   - Which app goes in brackets: the one chosen in the settings even if it is not running, only an app actually running on the virtual display, or nothing in brackets when none runs?
   Answer:

5. NEW Configurable hotkeys (point m)
   - Proposal: in Settings → Hotkeys each hotkey is a field; click it, press the new combination (at least Ctrl, Alt or Win plus a key), Esc cancels, a small "↺" sets it back to the default; if Windows or another program already uses the combination, the field turns red with "belegt". Like that?
   Answer:

6. NEW Configurable hotkeys (point m)
   - Besides "Fenster holen" and "Beenden": also a hotkey for Start/Stop of the area (none by default)?
   Answer:

7. NEW Version number in the footer (point o)
   - With header H5 the version badge is also in the header. Keep it in both places, drop it from the footer (point o falls away), or leave it out of the header?
   Answer:

## Details (0.4.3)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.3 c)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

e) CHANGE System bar: place of the last message (Concept 2.1, Plan 0.4.3 d)
   - What: the message line is gone from the system bar; for now the last message is only in its tooltip and in the tab "Log".

## Details (0.4.7)

### FIX

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Decided: format as above; not urgent.

n) FIX Tab header stays on "Start" after "Treiber installieren" (Concept 2.1, Plan 0.4.7 i)
   - Status: ready to build
   - What: the button on the driver card switches to the settings, but the tab header still marks "Start".
   - Cause: the tab is switched without its header button; the header button must be switched instead.

### CHANGE

h) CHANGE Monitor picture: dragging the window moves the real window (Concept 2.1, Plan 0.4.7 c)
   - Status: ready to build
   - What: today dragging the window in the monitor picture only changes the setting; the window moves only with Apply.
   - Decided: the real window follows in real time while dragging, also onto another monitor (made smaller there at once; the virtual display keeps its size, so no reload).

### NEW

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.

o) NEW Version number in the footer (Concept 2.1, Plan 0.4.7 j)
   - Mockup: http://127.0.0.1:8779/footer-version.html
   - What: the footer shows the version (e.g. 0.4.8.0-alpha); a click opens the info with the changelog.
   - Decided: variant C – small pill in the middle of the footer, number and the suffix ("ALPHA") set off in orange.

p) NEW Company logo "Deep Subsystem" (Concept 2.1, Plan 0.4.7 k)
   - Status: ready to build
   - What: determ sense appears as "Deep Subsystem" with its logo (four green squares, a fifth lighter one tilted beside them, name below); today the program shows "© determ sense" in the info dialog.
   - Also wanted: a completely different header to match it.
   - Decided: logo and "Deep Subsystem" in the info dialog (instead of "© determ sense"); README and file properties stay. Logo redrawn (no file).
   - Mockup: http://127.0.0.1:8779/header-info.html, colours http://127.0.0.1:8779/info-colors.html
   - Decided: info dialog I2 – company band with the logo on top, below in the dark the program icon and name with the version as a small badge ("0.4.8.0" + orange "ALPHA", as in I5), then the details; no subtext. Logo colours: version 8 – dark band, light squares, orange tilted square, light lettering.
   - Decided: header H5 – program icon and name on the left; on the right before the window buttons the state (dot + "Aktiv"/"Gestoppt") and the version badge.

q) NEW Clear button for the app (Concept 2.1, Plan 0.4.7 l)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/app-clear.html
   - What: a button on the card "App" removes the chosen app; then nothing is moved automatically.
   - Decided: variant B – own round button with a bin right beside the picker field (red border on mouse-over), only while an app is chosen.

r) CHANGE Other word for "App" (Concept 2.1, Plan 0.4.7 m)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/app-clear.html
   - What: "App" is replaced in the program (card title, picker, dialog, hints) by another word.
   - Decided: "Ziel" (card title ZIEL, "Ziel auswählen …", dialog "Fenster oder Programm wählen", "Noch kein Ziel gewählt").

s) CHANGE New program icon (Concept 2.1, Plan 0.4.7 n)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/program-icon.html
   - What: the program icon (title bar, taskbar, notification area, exe) is drawn anew.
   - Decided: variant B – monitor outline with a lighter strip on the right (the area), in the accent colour.
