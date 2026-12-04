# Status

## Current state

0.4.4.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor or into a movable window.

- 0.4.3 committed locally (not pushed); 0.4.4.0 built (no errors or warnings), in publish (18:35), not tested live.
- 0.4.4: fix for the hang of the movable window in 0.4.3 (work area set once, quietly); system bar with a running arc and faster halo while "Wird aufgebaut …".
- Movable window: every window in it is kept maximized (in 0.4.2).
- 0.4.3: exit from the tray menu without a question; movable window with "Minimieren" (own taskbar button) and "Schließen" (stops the area); movable window: work area of the virtual display set to the whole display, so the maximized app also covers the place of the hidden taskbar (the strip stayed in 0.4.2).
- 0.4.2: system bar as a floating pill with halo (message for now in its tooltip); movable window without taskbar and minimizing.

Next:
- Sven tests u, y, z, aa (and the open ones of 0.4.0/0.4.1).
- Open: where the last message goes, Explorer restart on resizing, automatic moving.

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

g) CHANGE Movable window: hover and press feedback on its title-bar buttons (Concept 2.1, Plan 0.4.4)
   - Status: ready to build
   - What: "Immer oben", "–" and "×" in the title bar of the movable window show no reaction to the mouse.
   - Decided (proposal): on mouse-over a light rounded surface lights up behind the button ("×" red, like the Exit button); while pressed it gets darker and the symbol sinks in a little; letting go outside does nothing.
   - Test: move the mouse over the three buttons, press and hold, let go outside and inside.
