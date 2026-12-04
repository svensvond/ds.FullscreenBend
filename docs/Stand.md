# Status

## Current state

0.3.6-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.6 built (compiles without errors or warnings; nothing tested live; publish\ not yet updated because the program was running): log search lets go, clear log with eraser and question, setting "drag windows into the area" (default only with Ctrl), area back above the taskbar after a click into it, red exit button, question before exit while active, no "Taskleiste" legend, logo hover animation (name no longer clickable), found window shown under "Fenstertitel".
- 0.3.5 committed locally (not pushed).

Next:
- Exit the program, run build.cmd, then Sven tests 0.3.3–0.3.6 – 18 tests wait for acceptance.
- 0.3.7: "Übernehmen" enabled only with changes – in progress.
- Then: check whether the taskbar below the area is reachable enough with "Full height"; more control via the tray (Plan "Later").

## Inbox


## Open questions


## Details (0.3.7)

### FIX

a) FIX "Übernehmen" stays enabled after Reset (Concept 2.1, Plan 0.3.7 a)
   - Status: in progress
   - What: With the area running and a window title filled in, ✓ in the footer is always enabled, even without changes and right after Reset; it looks as if something is still pending.
   - Decided: ✓ is enabled only with changes.
