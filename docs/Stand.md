# Status

## Current state

0.4.6.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.5 committed locally (not pushed); 0.4.6.0 built (no errors or warnings), in publish (05.12. 15:12), not tested live.
- 0.4.6: movable window and strip also on monitor 2 (window made smaller if it does not fit); window in the monitor picture no longer jumps at the edge; dark background also where the taskbar was; system bar with play/stop button, no glow, mouse-over and press feedback, no size while stopped.
- 0.4.5: title-bar buttons of the movable window with hover and press feedback.

Next:
- Sven tests t, u, v, aa, bb, cc (and the open ones of 0.4.0/0.4.1).
- Open: where the last message goes, Explorer restart on resizing, automatic moving.
- Collected for 0.4.7: "Initiiert …" in the system bar; title bar "FullscreenBend: <resolution> (<app>)"; window really moves when dragged in the monitor picture; monitor 2 still not working (FIX); no word "Fenster" in the system bar; game in windowed mode leaves the window (FIX); no hint when the driver is missing (FIX); configurable hotkeys (NEW).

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

5. CHANGE Monitor picture: window really moves (point h)
   - Proposal: within one monitor the real window moves along while dragging; dropping it on another monitor moves it there on letting go (it may get a new size, which reloads the display). Like that, or also on the other monitor already while dragging?
   Answer:

6. NEW Configurable hotkeys (point m)
   - Proposal: in Settings → Hotkeys each hotkey is a field; click it, press the new combination (at least Ctrl, Alt or Win plus a key), Esc cancels, a small "↺" sets it back to the default; if Windows or another program already uses the combination, the field turns red with "belegt". Like that?
   Answer:

7. NEW Configurable hotkeys (point m)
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
   - What: the message line is gone from the system bar; for now the last message is only in its tooltip and in the tab "Log".

## Details (0.4.7)

### FIX

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Decided: format as above; not urgent.

i) FIX Movable window on monitor 2 still does not work (Concept 2.1, Plan 0.4.7 d)
   - Status: ready to build
   - What: in the monitor picture the window stops at the left edge of monitor 1 and does not go over to monitor 2.
   - Cause: monitor 2 lies left of monitor 1, so its positions are negative; the program takes a negative position as "no position set" and puts the window back in the middle of monitor 1. The same would happen with a monitor above monitor 1.

k) FIX Game in windowed mode leaves the movable window (Concept 2.1, Plan 0.4.7 f)
   - Status: ready to build
   - What: Borderlands in borderless window or full screen stays in the area; in windowed mode it ends up on the main desktop and the movable window stays black.
   - Whenever the resolution is changed in the game, the window is outside again.
   - Also "Jetzt verschieben" does not bring it back (window stays on the main desktop, movable window black).
   - Assumption: in windowed mode the game sets its own window size and place (1920 × 1080 plus title bar does not fit the 1920 × 1080 virtual display) and puts itself back on the main monitor; the "left alone" rule alone does not explain it.
   - Log (17:00–17:03): the window is found and placed on the virtual display each time, but several times "does not fill the virtual display yet"; the log has no window positions, so where the game puts itself is not visible.
   - Decided: only a window dragged out by hand or taken out with "Herauslösen" stays outside; one that jumps out by itself is pulled back at once while "Automatisch verschieben" is on. The log also records the window position before and after placing it.

l) FIX No hint when the driver is missing (Concept 2.1, Plan 0.4.7 g)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/driver-hint.html
   - What: without the driver the system bar cannot be started, but nothing says why; the hint is only in the tooltip, since the message line was removed from the system bar.
   - Decided: an explicit, eye-catching notice that the driver must be installed, above the system bar, with a button to install it; the system bar says "Treiber fehlt". Variant D: large dashed card "Treiber erforderlich" in the free space above the system bar, button "Treiber installieren" opens Settings → Driver.

### CHANGE

f) CHANGE System bar: "Initiiert …" instead of "Wird aufgebaut …" (Concept 2.1, Plan 0.4.7 a)
   - Status: ready to build
   - What: while the area is being set up, the system bar says "Initiiert …" (English "Initialising …").

h) CHANGE Monitor picture: dragging the window moves the real window (Concept 2.1, Plan 0.4.7 c)
   - What: today dragging the window in the monitor picture only changes the setting; the window moves only with Apply. It should move at once.

j) CHANGE System bar: no word "Fenster" (Concept 2.1, Plan 0.4.7 e)
   - Status: ready to build
   - What: in window mode the pill no longer says "Fenster"; stopped it shows only "Gestoppt", running only the size.

### NEW

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
