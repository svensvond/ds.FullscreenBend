# Status

## Current state

0.3.5-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.5 built (builds without errors or warnings; tab "Start" after start, ▶ without driver, install dialog, settings cards, log wrap and search field looked at on screenshots; rest not tested live): tab "Start" filled at once, ▶ disabled without driver, dialogs in the program design, log wraps with more space, search field zooms open and cursor fixed, window position remembered, settings "Aussehen" / "Verhalten", delete configurations, flat driver folder.
- 0.3.5 committed locally (not pushed).

Next:
- Sven tests 0.3.3–0.3.5 (Tests.md c, d, f, h, i, l, n first) – 17 tests wait for acceptance.
- 0.3.6: log search field does not let go on click outside – ready to build. Clear log with eraser icon and question – ready to build. New setting: drag windows into the area automatically, otherwise only with Ctrl (default off) – ready to build. Taskbar stays over the area with "Full height" after clicking it – ready to build. Exit button clearly red on mouse-over, question before exit while active – ready to build. No open questions.
- Then: check whether the taskbar below the area is reachable enough with "Full height"; more control via the tray (Plan "Later").

## Inbox


## Open questions


## Details (0.3.6)

### FIX

a) FIX Log search field does not let go on click outside (Concept 2.1, Plan 0.3.6 a)
   - Status: ready to build
   - What: After clicking into the search field in the tab "Log" it keeps the focus when clicking elsewhere (list, empty area, other tab); so it stays wide and the chips stay hidden. A click outside the field, a tab change and Esc take the focus away; if the field is empty it shrinks back and the chips return.

d) FIX Taskbar covers the area with "Full height" (Concept 2.1, Plan 0.3.6 d)
   - Status: ready to build
   - What: With "Full height" the Windows taskbar of the main monitor lies over the bottom of the area. Since 0.3.4 the area should lie above the taskbar while the app has the focus; it gives up after 5 attempts in 30 s so that Explorer does not run at full load. Goal: while the app has the focus the area reliably stays above the taskbar; otherwise the taskbar stays in front.
   - Decided: It happens after clicking on the taskbar of the main monitor – then the taskbar may come to the front. But it must not stay: as soon as the app gets the focus again (click into the area), the area comes back above the taskbar.

### CHANGE

b) CHANGE Clear log: clearer icon and question (Concept 2.1, Plan 0.3.6 b)
   - Status: ready to build
   - What: The button "Log leeren" in the tab "Log" gets an icon that clearly means deleting (today a list with ✕). Before clearing, a question in the program design (the view and log.txt are emptied).
   - Decided: Icon eraser.

e) CHANGE Exit button clearly red on mouse-over (Concept 2.1, Plan 0.3.6 e)
   - Status: ready to build
   - What: Today ⏻ bottom left only gets a faint red edge and tint on mouse-over. On mouse-over it becomes clearly red (filled red, white icon).

### NEW

c) NEW Setting: drag windows into the area automatically (Concept 2.1, Plan 0.3.6 c)
   - Status: ready to build
   - What: New switch in Settings → "Verhalten". On: a window dragged over the mirrored area moves into the virtual display (like today since 0.3.3). Off: this happens only while Ctrl is held during dragging; otherwise the window stays on the local monitor.
   - Decided: Default off – windows go into the area only with Ctrl held.

f) NEW Question before exit while active (Concept 2.1, Plan 0.3.6 f)
   - Status: ready to build
   - What: If the area is running (or being set up), Exit (⏻, tray menu, Ctrl+Alt+F12) first asks in the program design whether to exit and disconnect the virtual display. When stopped the program exits without a question.
