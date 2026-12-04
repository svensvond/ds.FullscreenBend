# Status

## Current state

0.3.9.16-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.6–0.3.9.16 committed locally (not pushed).
- 0.3.9.16 built and running (no errors or warnings): feedback when pressing a button, target outline when dragging a window into the area, border bar gone while a new size is set up. 0.3.9.15: new tray menu above the taskbar, no jump when dropping a window on the area, old area gone at once when making it smaller. 0.3.9.14: leaving the area at its inner edge no longer grabs the border tab. 0.3.9.13: dark surface over the virtual display instead of the wallpaper (0.3.9.12 tried it via the wallpaper, Windows did not show it). 0.3.9.11: a window dragged to the edge of the virtual display changes over to the 4K monitor at the same spot; 0.3.9.10: dragging out no longer cancels Windows' drag. 0.3.9.9: dragging out of the area goes on seamlessly on the 4K monitor; option "Volle Höhe" removed (area always above the taskbar); the area reserves no space any more (no snap at its edge).
- Earlier in 0.3.9: driver warning "Treiber reagiert nicht", cancelled Windows drag on dropping, setting Aus / Mit Strg / Automatisch, markable log, ✕ in the log search, animated dialogs, click into the area reaches the app, send button.

Next:
- Open question on the enlarged picture after a big share.
- 21 tests wait for acceptance; most important: dragging into and out of the area.

## Inbox


## Open questions

1. FIX Picture in the area enlarged after a big share (point a)
   - Back at 27 % ("Einstellungen" → "Anteil der Breite", Apply): is the picture in the area normal again, or does it stay enlarged?
   Answer:

## Details (0.3.9)

### FIX

a) FIX Picture in the area enlarged after a big share (Concept 2.1, Plan 0.3.9 w)
   - What: After the share jumped to 95 %, everything in the area looked enlarged (assumption: Windows picks a larger scaling for the much bigger virtual display).
