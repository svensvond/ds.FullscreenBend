# Status

## Current state

0.3.4-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.4 built (builds without errors or warnings, starts without errors; not tested live): tab "Start" / "Main", flat program icon (also the .exe), area no longer always on top (with "Full height" only while the app has the focus), busy animation no longer waits for the app, state pill "Wird aufgebaut …" during setup and Stop at once, question before the driver installation.
- 0.3.3 committed; 0.3.4 not committed yet.

Next:
- Sven tests 0.3.3 and 0.3.4 (Tests.md c, d, f, i, l first) – 17 tests wait for acceptance.
- 0.3.5: open question about the driver folder: should the driver move to driver\25.7.23\ (four driver files + the zip next to them)?
- Then: check whether the taskbar below the area is reachable enough with "Full height"; more control via the tray (Plan "Later").

## Inbox


## Open questions

1. CHANGE Flatter driver folder (item a)
   - Should the driver move to driver\25.7.23\ (four driver files + the zip next to them)?
   Answer:


## Details (0.3.5)

### CHANGE

a) CHANGE Flatter driver folder (Developer, Plan 0.3.5 a)
   - What: Today the driver lies under driver\VirtualDisplayDriver-25.7.23\files\VirtualDisplayDriver\ (a folder per version, inside it the downloaded zip and the unpacked content two levels deeper). Proposal: driver\25.7.23\ with the four driver files and the zip next to them.
