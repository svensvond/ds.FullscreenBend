# Status

## Current state

0.4.5.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor or into a movable window.

- 0.4.4 committed locally (not pushed); 0.4.5.0 built (no errors or warnings), in publish (18:39), not tested live.
- 0.4.5: title-bar buttons of the movable window with hover and press feedback.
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

f) FIX Movable window: strip of wallpaper at the bottom (Concept 2.1, Plan 0.4.3 f)
   - Status: ready to build
   - What: in the movable window (no app in it) the dark background ends about 50 px above the bottom; the wallpaper shows where the hidden taskbar was.
   - Cause: the dark background still has the old size; it is not told that the program gave the taskbar's place free.
   - Decided: the dark background always covers the whole virtual display in the movable window.

h) FIX System bar: no size while stopped (Concept 2.1, Plan 0.4.3 h)
   - Status: ready to build
   - What: while stopped, the pill shows a size that is not the expected one.
   - Decided: stopped shows no size at all, only "Gestoppt" and the mode ("Fenster" / "Streifen rechts 27 %"); the size only while running.

j) FIX Monitor picture: dragged window jumps at the edge (Concept 2.1, Plan 0.4.3 j)
   - Status: ready to build
   - What: dragging the movable window in the monitor picture against the edge of monitor 1, it stops, and when dragging back it jumps.
   - Cause: the position goes on counting past the edge although the window is held there.
   - Decided: the window stays at the edge and moves back at once when the mouse turns back.

### NEW

k) NEW Movable window onto monitor 2 (Concept 2.1, Plan 0.4.3 k)
   - Status: ready to build
   - Decided: if the window does not fit on the smaller monitor, it is made smaller to fit (picture scaled down).
   - What: the movable window can be dragged in the monitor picture onto monitor 2 (and any other real monitor), not only within monitor 1; dragging the real window there by its title bar works the same.

l) NEW Strip onto monitor 2 (Concept 2.1, Plan 0.4.3 l)
   - Status: ready to build
   - What: like the movable window, the strip (share of a monitor on the left or right) can also lie on monitor 2 (and any other real monitor), not only on monitor 1; chosen by dragging the area in the monitor picture onto that monitor.

### CHANGE

g) CHANGE System bar: play button while stopped (Concept 2.1, Plan 0.4.3 g)
   - Status: ready to build
   - What: while stopped, the round button shows a play symbol instead of the on/off symbol.
   - Decided: version 5 – ▶ while stopped, ■ while running; while setting up, the ring fills. No glow at all (neither stopped nor running), no circling light point while running; instead the ■ breathes slowly (grows and shrinks).

i) CHANGE System bar: hover and press feedback (Concept 2.1, Plan 0.4.3 i)
   - Status: ready to build
   - What: the pill reacts to mouse-over and to pressing (shrinks a little, springs back on letting go).
   - Decided: no glow; mouse-over gives the round button a light orange background and an orange border, the symbol turns orange (lighter while running).

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

e) CHANGE System bar: place of the last message (Concept 2.1, Plan 0.4.3 d)
   - What: the message line is gone from the system bar; for now the last message is only in its tooltip and in the tab "Log".
