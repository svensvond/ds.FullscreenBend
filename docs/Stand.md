# Status

## Current state

0.4.9.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.8 committed locally (not pushed); 0.4.9.0 built (no errors or warnings), in publish (05.12.), not tested live.
- 0.4.9: header only with icon and name; footer bar with version, last message and "Deep Subsystem"; "Aktiv" in green with a softly glowing button; strip edge "Akzentlinie" / "Glas-Griff" / "Aus"; driver as a link in the info.

Next:
- Sven tests u, m, gg (and the open older ones).
- Open: title bar text, configurable hotkeys, Explorer restart on resizing, automatic moving.

## Inbox

## Open questions

1. CHANGE Movable window: Explorer restart after resizing (point a)
   - After letting go of a new window size the virtual display is reloaded and – with "Explorer neu starten" on – Explorer restarts, which takes the most time. Leave out the Explorer restart for size changes of the movable window (only at Start), or keep it?
   Answer:

2. FIX "Automatisch verschieben" does not take effect (point d)
   - Today the switch only takes effect with Apply (✓), and a window taken out with "Herauslösen" or dragged out stays outside on purpose. Should switching it on act at once (without Apply) and pull the app in right away, also after "Herauslösen"?
   Answer:

3. FIX Movable window: title bar text (point g)
   - Which app goes in brackets: the one chosen in the settings even if it is not running, only an app actually running on the virtual display, or nothing in brackets when none runs?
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

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Decided: format as above; not urgent.

x) FIX Program file: icon looks ugly (Concept 2.1, Plan 0.4.7 s)
   - What: the icon of the program file (.exe) still looks ugly.

### CHANGE

y) CHANGE System bar: nothing beside "Gestoppt" (Concept 2.1, Plan 0.4.7 t)
   - Status: ready to build
   - What: while stopped in strip mode the pill still shows "Streifen links 32 %" next to "Gestoppt".
   - Decided: stopped shows only "Gestoppt" in every mode; the mode stays visible in the monitor picture.

z) CHANGE Footer bar: only the version on the far left (Concept 2.1, Plan 0.4.7 u)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/footer-left.html
   - What: on the left of the footer bar only the version; "ds.FullscreenBend" goes.
   - Decided: variant V4 without the message – left the version as plain text "v0.4.9.0 alpha" (no badge, click → info), right the company mark with "Deep Subsystem"; the last message leaves the footer bar again and stays in the tooltip of the system bar and in the tab "Log".

ab) CHANGE System bar: new button and messages as toasts (Concept 2.1, Plan 0.4.7 w)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/system-button.html (K4, K10)
   - What: the start/stop button of the system bar is redesigned; messages appear as toasts in the program.
   - Decided: both K4 "Taste" and K10 "Leuchtscheibe" as a choice in the settings, with the labels as in the mockup (state, values below); setting up shows a running line round the button. Messages fade in and out as toasts inside the main window. Replaces the fix "Aktiv does not glow".

aa) CHANGE "Bereich" instead of "Streifen" (Concept 2.1, Plan 0.4.7 v)
   - Status: ready to build
   - What: the word "Streifen" appears nowhere in the program any more; it is called "Bereich" (English "area"). Today it is left only in the tooltip of "Verschiebbares Fenster" ("… statt des Streifens am Rand"); "Streifen links 32 %" goes with point y anyway.
   - Decided: also Concept, README and Tests say "area" instead of "strip"; the Changelog stays as written.

### NEW

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
