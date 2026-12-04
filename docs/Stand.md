# Status

## Current state

0.4.1.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor or into a movable window.

- 0.4.0 committed locally (not pushed); 0.4.1.0 built (no errors or warnings), not committed, not tested live.
- After first test: "Herauslösen" fixed for maximized apps, system card now fixed at the bottom above the footer (built, not tested).
- 0.4.1: picture follows at once while resizing the movable window, lit area edge while dragging, taskbar inside the area stays, automatic moving also for windows opened later, accent edge instead of the dotted rectangle, horizontal rocker I | O, button "Herauslösen".

Next:
- Sven tests 0.4.1 (tests q, r, u, v, w, x in Tests.md) and the rest of 0.4.0 (c, e, t); then commit.
- 24 tests wait for acceptance.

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

## Details (0.4.1)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.1 d)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

e) CHANGE System bar at the bottom: new look, no message line (Concept 2.1, Plan 0.4.1 f)
   - Mockup: http://127.0.0.1:8779/system-bar.html
   - What: the card "Aktiv" above the footer does not please at all any more; the line with the last status message does not belong there. Wanted: a different layout of the bar, a different button and a different effect – the glow of today cannot be seen.
   - Decided: version 13 "Schwebende Pille": a centred pill floating above the footer with a round on/off button, "Aktiv" and the values in one line; while active a halo of light swells and fades around it.

## Details (0.4.2)

### CHANGE

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.1 a)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

### NEW

b) NEW Movable window: no taskbar on the virtual display, no minimizing (Concept 2.1, Plan 0.4.2)
   - Status: ready to build
   - What: as a movable window the area shows only the app: the taskbar of the virtual display is hidden and the app fills the whole display. The app in the area cannot be minimized.
   - Decided: for now only in the mode "Verschiebbares Fenster" (strip mode maybe later); taskbar back at once on Stop, in the strip mode and when the program ends. Minimizing: the app comes back at once (works also for apps with their own title bar, where the minimize button cannot be removed).
   - Risk: Windows has no setting for one taskbar per display; hiding it is done by the program and Windows may show it again (e.g. after an Explorer restart) – then it is hidden again.
   - Test: movable window running, app in it → no taskbar in the window, app fills it; minimize the app → it stays; Stop → taskbar back.
