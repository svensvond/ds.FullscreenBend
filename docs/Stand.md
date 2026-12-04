# Status

## Current state

0.3.3-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.3 built (builds without errors, starts without errors; not looked at, not tested live): glass design with accent and base colour, all actions in the footer, state pill "ACTIVE" with heartbeat, version in the info dialog, new window title dialog, busy animation until Explorer and app are done, dragging windows into the area works again.
- All project documents are now in English.

Next:
- Sven tests 0.3.3 (Tests.md c, e, p, q first) – 17 tests wait for acceptance.
- 0.3.4: tab "Bedienung" becomes "Start" / "Main"; the area is no longer always on top (with "Full height" only while the app has the focus) – both ready to build.
- Flat program icon: variant 2 (tile, split monitor) – ready to build.
- Bugs found in 0.3.3: busy animation hangs waiting for the app, "AKTIV" during setup, no question before the driver installation – ready to build.
- Open question: driver folder flatter?
- Then: more control via the tray (Plan "Later").

## Inbox


## Open questions

1. CHANGE Flatter driver folder (item a)
   - Should the driver move to driver\25.7.23\ (four driver files + the zip next to them)?
   Answer:


## Details (0.3.4)

### FIX

e) FIX Busy animation hangs while waiting for the app (Concept 2.1, Plan 0.3.4 e)
   - Status: ready to build
   - What: Since 0.3.3 the greyed-out area waits for the window with the set title (up to a minute, sometimes it seemed to hang for good, e.g. "Warte auf Fenster „C:\shell\opt\ds.FullscreenBend\publish“ …"). The area no longer waits for the app: the animation ends once the area and (if on) Explorer are ready; the app is fetched afterwards in the background, the footer shows the step.
   - Decided: This replaces the part of 0.3.3 b that waited for the app.

f) FIX State "AKTIV" while the area is not running (yet) (Concept 2.1, Plan 0.3.4 f)
   - Status: ready to build
   - What: While the area is being set up (busy animation) the state pill already shows "AKTIV". During setup it shows "Wird aufgebaut …", "AKTIV" with heartbeat only once the area really runs.
   - What (after Stop): If Stop is pressed while the program still waits for the app, the footer says "Gestoppt", but the pill keeps "AKTIV" and the button stays ■ until the wait ends (up to a minute). Cause confirmed in the code: the setup still counts as running. Stop ends the wait at once; pill and button switch to "Gestoppt" / ▶ immediately.

g) FIX Ask before installing the driver (Concept 2.1, Plan 0.3.4 g)
   - Status: ready to build
   - What: If the driver is not installed, "Start" first asks in the program whether the driver should be installed (with the hint that Windows then asks for administrator rights); only on "Yes" the Windows prompt appears, on "No" nothing happens.

### CHANGE

a) CHANGE Flatter driver folder (Developer, Plan 0.3.4 a)
   - What: Today the driver lies under driver\VirtualDisplayDriver-25.7.23\files\VirtualDisplayDriver\ (a folder per version, inside it the downloaded zip and the unpacked content two levels deeper). Proposal: driver\25.7.23\ with the four driver files and the zip next to them.

b) CHANGE Rename the tab "Bedienung" (Concept 2.1, Plan 0.3.4 b)
   - Status: ready to build
   - What: The first tab gets a new name.
   - Decided: German "Start", English "Main" (today "Bedienung" / "Operation").

c) CHANGE Flat program icon (Concept 2.1, Plan 0.3.4 c)
   - Mockup: http://127.0.0.1:8779/icon-flat.html
   - What: The program icon becomes flat, without 3D effect (no gloss, no gradients, no depth): in the title bar, taskbar, notification area and info dialog in the accent colour, and the icon of the .exe the same way.
   - Status: ready to build
   - Decided: Variant 2 (icon-flat.html): accent tile, white monitor, the mirrored area as a full accent area, the rest light, no arrow. The .exe icon in orange.

d) CHANGE Area no longer always on top (Concept 2.1, Plan 0.3.4 d)
   - What: Today the mirrored area, border and frame always lie on top of all windows. Without "Full height" the area becomes a normal window: its space stays reserved (maximized windows leave it free), but a window moved over it covers it.
   - Status: ready to build
   - Decided: With "Full height" the area lies on top only while the app on the virtual display has the focus; otherwise the taskbar and other windows come to the front. This also makes the taskbar below the area reachable (Plan "Later").
