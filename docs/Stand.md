# Status

## Current state

0.4.2.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor or into a movable window.

- 0.4.1 committed locally (not pushed); 0.4.2.0 built (no errors or warnings), in publish (17:53), not tested live.
- Movable window: every window in it is kept maximized (built, not yet in publish – program running).
- 0.4.2: system bar as a floating pill with halo (message for now in its tooltip); movable window without taskbar and minimizing.

Next:
- Sven tests u, y (and the open ones of 0.4.0/0.4.1).
- Open: where the last message goes, "Schließen"/"Minimieren" in the window, Explorer restart on resizing, automatic moving.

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

4. NEW Movable window: "Schließen" in its title bar (point c)
   - What should "Schließen" do: stop the area (like the system switch), or only close the window and go back to the strip at the edge?
   Answer:

5. NEW Movable window: "Minimieren" in its title bar (point c)
   - The window has no taskbar button of its own. How does it come back: by a click on the system bar in the main window, by the tray menu, or should it get a taskbar button of its own?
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

f) CHANGE Exit from the tray menu without a question (Concept 2.1, Plan 0.4.3 e)
   - Status: ready to build
   - What: "Beenden" in the tray menu ends the program at once, without the question "Wirklich beenden?". Exit in the main window keeps its question.
   - Test: tray menu → "Beenden" → program ends at once, the area stops.

### NEW

c) NEW Movable window: "Minimieren" and "Schließen" in the title bar (Concept 2.1, Plan 0.4.3 a)
   - What: next to "Immer oben" in the title bar of the movable window two more buttons: minimize and close.
