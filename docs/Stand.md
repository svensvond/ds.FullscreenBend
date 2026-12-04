# Status

## Current state

0.3.9.17-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.6–0.3.9.16 committed locally (not pushed); 0.3.9.17 not committed.
- 0.3.9.17 built and running (no errors or warnings): frame around a window that changes over (in and out), dragging out follows the setting (Ctrl). 0.3.9.16: feedback when pressing a button, target outline when dragging a window into the area, border bar gone while a new size is set up. 0.3.9.15: new tray menu above the taskbar, no jump when dropping a window on the area, old area gone at once when making it smaller. 0.3.9.14: leaving the area at its inner edge no longer grabs the border tab. 0.3.9.13: dark surface over the virtual display instead of the wallpaper (0.3.9.12 tried it via the wallpaper, Windows did not show it). 0.3.9.11: a window dragged to the edge of the virtual display changes over to the 4K monitor at the same spot; 0.3.9.10: dragging out no longer cancels Windows' drag. 0.3.9.9: dragging out of the area goes on seamlessly on the 4K monitor; option "Volle Höhe" removed (area always above the taskbar); the area reserves no space any more (no snap at its edge).
- Earlier in 0.3.9: driver warning "Treiber reagiert nicht", cancelled Windows drag on dropping, setting Aus / Mit Strg / Automatisch, markable log, ✕ in the log search, animated dialogs, click into the area reaches the app, send button.

Next:
- 0.4.0 being built: monitor picture by dragging, card "App" with picker, system state as rocker switch, tabs A, glow animation, transparent dragged window, mode "Verschiebbares Fenster".
- Open question on the enlarged picture after a big share.
- 21 tests wait for acceptance; most important: dragging into and out of the area.

## Inbox


## Open questions

1. FIX Picture in the area enlarged after a big share (point a)
   - Back at 27 % ("Einstellungen" → "Anteil der Breite", Apply): is the picture in the area normal again, or does it stay enlarged?
   Answer:

## Details (0.4.0)

### CHANGE

b) CHANGE Monitor picture: set side and share by dragging (Concept 2.1, Plan 0.4.0 a)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/app-full.html
   - What: drag the handle in the picture = share of width; drag the area to the other side of the 4K monitor = left/right, the virtual monitor moves along. No label "virtuell" on the virtual monitor (does not fit when narrow); the number of each monitor shown big in its middle (hidden when the monitor is drawn too small for it); every monitor drawn in its real aspect ratio and at one common scale (virtual monitor = its real resolution, e.g. 1280 × 720 or the strip 1152 × 2088); the virtual monitor clearly different from the real ones.
   - Decided: look "real monitors with cable" – monitors with frame and stand on a desk edge, the virtual monitor orange and dashed, a cable runs from it to the area.
   - Decided: legend and the rows "Seite" and "Anteil der Breite" go; share, side and pixel size are shown in the system state. Fine setting: click the handle, then arrow keys change the share in 1 % steps; the mouse wheel over the picture does the same.

c) CHANGE Card "App": automatic moving on/off and an app picker (Concept 2.1, Plan 0.4.0 b)
   - Status: ready to build
   - What: card becomes "Automatisch verschieben" with an on/off toggle; instead of the text field an app picker (no text input, does not look like a field); the ✕ (clear) goes, on/off replaces it; the send button is unclear and gets reworked.
   - Mockup: http://127.0.0.1:8779/app-full.html
   - Decided: card stays "App"; layout 9 – picker and "Jetzt verschieben" in one row, below it a status bar across the card bottom with light dot, text and switch for "Automatisch verschieben".
   - Decided: picker dialog "App auswählen" as in the mockup – filter field, groups "Zuletzt verschoben" (also apps not open right now, greyed) and "Offene Fenster" with icon, program name and window title; Enter takes it, Esc cancels.
   - Decided: what is remembered depends on the choice – an app picked from the list saves the app (program); a pattern typed into the filter (e.g. "Citrix Desktop*") and taken saves the pattern. The card shows a taken pattern as such.
   - Decided: with "Automatisch verschieben" off, picker and "Jetzt verschieben" are hidden; only the status bar with the switch stays.

d) CHANGE System state big below the card "App", Start/Stop by rocker switch (Concept 2.1, Plan 0.4.0 c)
   - Mockup: http://127.0.0.1:8779/app-full.html
   - What: the badge "AKTIV" leaves the title bar; the state of the whole system is shown big below the card "App".
   - Status: ready to build
   - Decided: look 5 – a rocker switch with I/O, "Aktiv"/"Gestoppt" and the details next to it; flipping it starts/stops. Start/Stop button and status text leave the footer.
   - Decided: "Gestoppt" also shows the set values (share, side or window, pixel size).

e) CHANGE Dragged window transparent instead of a frame (Concept 2.1, Plan 0.4.0 d)
   - What: the frame that shows a window will change over into or out of the area lags behind the window while dragging. Instead, the dragged window itself becomes see-through as long as letting go would move it – when dragging into the area and when dragging out.
   - Status: ready to build
   - Decided: 50 % see-through; the frame goes away completely.

f) CHANGE Tabs "Start / Einstellungen / Log" in a new form (Concept 2.1, Plan 0.4.0 e)
   - Mockup: http://127.0.0.1:8779/tabs.html
   - What: instead of the pill buttons another form for the tabs; 10 versions to choose from.
   - Status: ready to build
   - Decided: a combination of version 1 (row) and 7 (see-through orange surface on the chosen tab): variant A – row, icon left of the text, surface on the chosen tab.

g) NEW Animation in the row "Aktiv" while the system runs (Concept 2.1, Plan 0.4.0 f)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/app-full.html
   - What: the system state row moves gently while the system is active.
   - Decided: proposal 2 – the "I" of the rocker switch glows softly on and off.

### NEW

h) NEW Mode "Verschiebbares Fenster": the mirrored area as a movable window instead of the full-height strip (Concept 2.1, Plan 0.4.0 g)
   - Status: ready to build
   - Mockup: http://127.0.0.1:8779/app-full.html
   - What: besides today's strip at the edge of the 4K monitor (full height) a second mode, in which the area is a normal movable window.
   - Decided: no "Streifen / Fenster" toggle and no name "Streifen"; instead version 1: a switch row "Verschiebbares Fenster" below the monitor picture, the size combo box on the right of the same row; on/off takes effect with "Anwenden".
   - Decided: the window is moved by its own thin title bar.
   - Decided: the window is resized at corners and edges; the virtual display always takes over the window size. Size as a combo box: "frei", then several 16:9 sizes (1280 × 720 … 2560 × 1440) and several 4:3 sizes (640 × 480 … 1600 × 1200), grouped; no separate "16:9" entry. A fixed size locks the window size (only movable).
   - Decided: "immer im Vordergrund" (top most) is a switch in the window's title bar.

## Details (0.3.9)

### FIX

a) FIX Picture in the area enlarged after a big share (Concept 2.1, Plan 0.3.9 w)
   - What: After the share jumped to 95 %, everything in the area looked enlarged (assumption: Windows picks a larger scaling for the much bigger virtual display).
