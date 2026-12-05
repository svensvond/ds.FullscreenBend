# Status

## Current state

0.4.8.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.7 committed locally (not pushed); 0.4.8.0 built (no errors or warnings), in publish (05.12.), not tested live.
- 0.4.8: window follows at once when dragged in the monitor picture; header with state and version badge; info dialog with the Deep Subsystem logo; new program icon; "Ziel" instead of "App" with a bin button to clear it; tab header follows "Treiber installieren".

Next:
- Sven tests t, cc, ee, ff, gg (and the open older ones).
- Open: version also in the footer, title bar text, configurable hotkeys, place of the last message, Explorer restart on resizing, automatic moving.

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

## Details (0.4.3)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.3 c)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

e) CHANGE System bar: place of the last message (Concept 2.1, Plan 0.4.3 d)
   - Status: ready to build
   - What: the message line is gone from the system bar; for now the last message is only in its tooltip and in the tab "Log".
   - Decided: the last message goes into the new footer bar (point o, F4), with its time.

## Details (0.4.7)

### FIX

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Decided: format as above; not urgent.

### CHANGE

t) CHANGE Header without the state (Concept 2.1, Plan 0.4.7 o)
   - Status: ready to build
   - What: the dot with "Aktiv"/"Gestoppt" leaves the header again; with footer F4 the version badge moves into the footer too, so the header shows only icon, name and the window buttons.

u) CHANGE System bar: "Aktiv" in green (Concept 2.1, Plan 0.4.7 p)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/active-green.html
   - What: while running, the pill (border, button, ■, "Aktiv") is green instead of orange, perhaps with a glow or another animation.
   - Decided: variant 2 – the round button glows softly green, slowly pulsing (instead of the breathing ■).

### NEW

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.

o) NEW Version number in the footer (Concept 2.1, Plan 0.4.7 j)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/real-footer.html (earlier: footer-version.html, variant C chosen)
   - What: the version goes into a real footer – a bar across the bottom edge of the window, under Exit / Reset / Apply; then it leaves the header. The bar could also take the last message (open question about the place of the last message).
   - Decided: footer F4 – left "ds.FullscreenBend" with the version badge, after a divider the last message with time, right the company mark and "Deep Subsystem"; the version badge leaves the header.

v) CHANGE Strip: border, tab and frame (Concept 2.1, Plan 0.4.7 q)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/strip-edge.html
   - What: the grey vertical bar with the blue square tab and the blue frame look out of place; a new look in the accent colour.
   - Decided: both B (accent line and capsule, 1 px frame) and C (glass handle, soft inner glow) as choices in the setting "Rahmen"; "Dünn" and "Leuchtend" fall away. Setting: "Akzentlinie" (B) / "Glas-Griff" (C) / "Aus" (no frame; line and capsule as in B stay, they are needed for dragging).

w) NEW Info: driver as a link (Concept 2.1, Plan 0.4.7 r)
   - Status: ready to build
   - What: in the info dialog the driver name opens its GitHub page https://github.com/VirtualDrivers/Virtual-Display-Driver (MIT, by MikeTheTech; release 25.7.23 exists there).
