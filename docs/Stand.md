# Status

## Current state

0.4.0.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor or into a movable window.

- 0.3.9.17 committed locally (not pushed); 0.4.0.0 built (no errors or warnings), not committed, not tested live.
- 0.4.0: monitor picture by dragging (real monitors with cable, real aspect ratios), card "App" with picker dialog and "Automatisch verschieben", system state as rocker switch with glow (footer only Exit/Reset/Apply), tabs variant A, dragged window half see-through instead of the frame, new mode "Verschiebbares Fenster" (free or fixed 16:9/4:3 sizes, "Immer oben").

- Test findings 0.4.0: resizing the movable window very slow; Ctrl + dragging shows no change; taskbar inside the area gone after minimizing the app; automatic moving only at Start/Apply. Picture in the area normal again (enlarged picture solved by itself).
- Decided: horizontal rocker I | O, system card no longer pinned to the footer; button "Herauslösen".

Next:
- After "los": build b, c, d, e, f, g, h as 0.4.1.
- Sven tests 0.4.0 (tests c, e, q, t, u, v in Tests.md); then commit.
- 24 tests wait for acceptance.

## Inbox


## Open questions

none

## Details (0.4.0)

### FIX

c) FIX Movable window: resizing is very slow (Concept 2.1, Plan 0.4.0 g)
   - Status: open
   - What: making the window smaller or larger at its edges takes far too long.
   - Assumption: on letting go, the virtual display gets the new resolution (driver reload, mirror restart), which takes seconds; meanwhile the picture does not follow the edge.
   - Test: drag an edge; the picture follows at once, the final size comes without a long wait.

d) FIX Ctrl + dragging: no visible change (Concept 2.1, Plan 0.4.0 e)
   - Status: open
   - What: holding Ctrl while dragging a window shows nothing, so it is not clear when the app goes into or out of the area.
   - Assumption: the half see-through state does not reach the dragged window (some programs refuse it, or the check does not see the drag); also nothing is shown at the area itself.
   - Test: drag a window with Ctrl over the edge of the area; it clearly changes the moment letting go would move it.

e) FIX Area: taskbar inside the area disappears when the app is minimized (Concept 2.1, Plan 0.4.0 e)
   - Status: open
   - What: with the app minimized (or no window left in the area), only the dark background is visible; the taskbar inside the area is gone. Dragging a maximized app out works.
   - Assumption: the dark background covers the whole virtual display, so Windows takes it for a full-screen program and hides the taskbar there.
   - Test: minimize the app in the area; the taskbar inside the area stays visible.

g) FIX "Automatisch verschieben" only moves at Start/Apply (Concept 2.1, Plan 0.4.0 b)
   - Status: ready to build
   - What: with "Automatisch verschieben" on, the app only went into the area on "Jetzt verschieben". Today the app is only looked for right after Start/Apply (a few seconds); an app opened later stays outside.
   - Decided: while the area runs and the switch is on, a window of the chosen app that opens (or is chosen) is moved into the area at once. A window dragged out by hand or with "Herauslösen" is not pulled back.
   - Test: area running, switch on, open the app → it appears in the area without a click.

h) FIX Dotted rectangle on buttons (Concept 2.1, Plan 0.4.0 a)
   - Status: ready to build
   - What: sometimes a dotted rectangle appears on buttons (Windows' keyboard focus mark, shown after a key press such as Alt or Tab).
   - Decided: the dotted rectangle goes away everywhere; with the keyboard the focused control gets a thin accent-coloured edge instead.
   - Test: press Tab several times in the main window and the dialogs → no dotted rectangle, the focused button has an accent edge.

### CHANGE

b) CHANGE System state: other switch instead of the vertical rocker (Concept 2.1, Plan 0.4.0 c)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/system-switch.html
   - What: the vertical rocker switch I/O does not please. The card with "Aktiv" is pinned to the footer at the bottom of the tab.
   - Decided: the card is no longer pinned to the footer; it follows the card "App" with the usual gap between cards. Horizontal rocker I | O (version 2): "I" lit in the accent colour with glow while active, "O" marked while stopped.

f) CHANGE Card "App": button "Herauslösen" beside "Jetzt verschieben" (Concept 2.1, Plan 0.4.0 b)
   - Status: ready to build
   - What: a second button next to "Jetzt verschieben" takes the chosen app out of the area and back onto the 4K monitor (also when it is maximized there); enabled only while the app is in the area. "Jetzt verschieben" stays as it is.
   - Decided: the app goes back to where it was before it was moved in (same position and size; centred on the 4K monitor beside the area if that is unknown, e.g. it was opened directly in the area).
   - Test: app in the area → "Herauslösen" → app back on the monitor, "Herauslösen" disabled.

