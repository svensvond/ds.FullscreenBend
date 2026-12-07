# Status

## Current state

0.5.8.2-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.5.8.1 committed on dev; 0.5.8.2 built (no errors or warnings), in publish (07.12.); not tested live.
- 0.5.8: monitor names in the monitor picture; 0.5.8.1: movable window no longer jumps into the corner with the main monitor switch; 0.5.8.2: Alt+Tab out of a full-screen game in the movable window works.
- 0.5.7: monitor setup remembered before Start and put back at Stop (switched-off monitor stays off); main monitor switch with the newer Windows functions.
- 0.5.5: log always English; game window jumping back stops after three times with a hint; movable window can be dragged while it is set up; new option "Virtuelle Anzeige als Hauptmonitor".

Next:
- Sven tests a2 (Alt+Tab), a1 (monitor names), xx (main monitor and switched-off monitor, with Borderlands), ww, vv, yy; then tt, uu, ss, rr, ll, oo, pp, qq, mm, nn, m, ee, kk, u, gg, hh, jj (and the open older ones).
- README has an overview with Sven's pictures (not yet on GitHub: needs a push).
- Open: own windows out of the captured picture, driver entry in the info, program file icon, configurable hotkeys, Explorer restart on resizing, automatic moving.

## Inbox

## Open questions

1. CHANGE Movable window: Explorer restart after resizing (point a)
   - After letting go of a new window size the virtual display is reloaded and – with "Explorer neu starten" on – Explorer restarts, which takes the most time. Leave out the Explorer restart for size changes of the movable window (only at Start), or keep it?
   Answer:

2. FIX "Automatisch verschieben" does not take effect (point d)
   - Since everything on "Start" acts at once (point ar), switching it on acts without "OK". A window taken out with "Herauslösen" or dragged out stays outside on purpose today. Pull it in right away when switching on, also after "Herauslösen"?
   Answer:

4. NEW Configurable hotkeys (point m)
   - Proposal: in Settings → Hotkeys each hotkey is a field; click it, press the new combination (at least Ctrl, Alt or Win plus a key), Esc cancels, a small "↺" sets it back to the default; if Windows or another program already uses the combination, the field turns red with "belegt". Like that?
   Answer:

5. NEW Configurable hotkeys (point m)
   - Besides "Fenster holen" and "Beenden": also a hotkey for Start/Stop of the area (none by default)?
   Answer:

6. FIX Program file: icon looks ugly (point x)
   - The program file carries the icon from 0.4.8 (orange monitor outline with a light strip, see tmp\ico_preview.png). Does Explorer still show an older picture (then it is the Windows icon cache), or is this icon itself ugly – and then: mockup with alternatives (e.g. filled tile behind the monitor, thicker strokes for small sizes)?
   Answer:

8. NEW License for FullscreenBend (Concept 1 Approach)
   - Correct the info window entry for the driver from "MikeTheTech, MIT" to "Copyright (c) 2024 Virtual Display, MIT"? (The license file itself is shipped since 0.4.10.)
   Answer:

14. FIX Own windows out of the captured picture (point ap)
   - Since 0.4.13 the movable window can no longer land on the virtual display. Mark our windows anyway as "not to be captured" (safe against any self-mirroring, but missing in your screenshots and screen sharing), or leave it?
   Answer:

17. NEW Monitor picture: mark the main monitor (point bg)
   - Which mark (http://127.0.0.1:8779/main-monitor.html): A taskbar strip at the bottom of the screen, B badge "Haupt" top left, C line "Hauptmonitor" under the name, D star top left, E Windows logo top left?
   Answer:

18. FIX Button press freezes on monitor changes (point bh)
   - Is this what you mean: after a click that changes the monitors (Start, new size, "Virtuelle Anzeige als Hauptmonitor") the button stays pressed and the program does not react until the change is done, instead of showing the click and the busy animation at once?
   Answer:

19. CHANGE Picture closer to real time (point bj)
   - Build all three steps together – virtual display with the refresh rate of the monitor the area lies on, at most one picture waiting, delay measured in the log – or first only the measurement, to see where the time goes?
   Answer:

20. FIX Exclusive full screen paused on Alt+Tab (point bk)
   - Should the program, for the game in the area, switch on the Windows compatibility setting "Vollbildoptimierungen" for its program file (Windows then runs exclusive full screen as a borderless window – no mode change, no black screens; a per-user setting, put back at Stop)? Works for many, not all games (Borderlands GOTY is DirectX 9 – to be tried).
   Answer:

## Details (0.4.3)

### FIX

d) FIX "Automatisch verschieben" switched on, app stays on the main desktop (Concept 2.1, Plan 0.4.3 c)
   - What: after switching "Automatisch verschieben" on, the Claude window stayed on the 4K monitor.
   - Assumption: Apply was not pressed, or the window had been taken out with "Herauslösen" before (then it is left outside on purpose).

### CHANGE

a) CHANGE Movable window: faster new size after letting go (Concept 2.1, Plan 0.4.3 b)
   - What: even with the picture following at once, setting the new size after letting go still takes some seconds (driver reload, Explorer restart).

## Details (0.4.7)

### FIX

x) FIX Program file: icon looks ugly (Concept 2.1, Plan 0.4.7 s)
   - What: the icon of the program file (.exe) still looks ugly.

ap) FIX Own windows out of the captured picture (Concept 2.1, Plan 0.4.7 aj)
   - What: rest of the fix against self-mirroring (0.4.13): Windows can mark our windows as "not to be captured", then they never show in the mirrored picture.
   - Note: then they are also missing in screenshots and screen sharing (Teams, Snipping Tool) – a black or empty spot.

### NEW

bg) NEW Monitor picture: mark the main monitor (Concept 2.1, Plan 0.5.0 av)
   - Mockup: http://127.0.0.1:8779/main-monitor.html
   - What: the monitor picture on "Start" shows which monitor is the Windows main monitor; while "Virtuelle Anzeige als Hauptmonitor" runs, the mark is on the virtual display.

bh) FIX Button press freezes on monitor changes (Concept 2.1, Plan 0.5.0 aw)
   - What: on changes that make the system hang for a moment (connecting the virtual display, main monitor switch) the button feels stuck right on the click.
   - Cause (likely): the program makes these monitor changes in the same step that draws the window, so it cannot draw anything until Windows is done.
   - Proposal: show the click and the busy animation first, then make the monitor changes in the background; the program stays movable and drawn meanwhile. Windows itself still freezes the screen briefly at each monitor change (the flicker) – that cannot be avoided.

bj) CHANGE Picture closer to real time (Concept 2.1, Plan 0.5.0 ay)
   - What: the mirrored picture lags behind (noticeable in games); it should come as close to real time as possible.
   - Today (from the program): the virtual display runs at 60 Hz (fixed in the driver settings) – a new picture only every 16.7 ms, and games are held to 60 frames; the copy may wait behind up to three pictures; then Windows puts it on the real monitor with its next refresh. Estimate: about 2–3 pictures, i.e. 35–50 ms.
   - Proposal: 1. virtual display with the refresh rate of the real monitor (e.g. 144 Hz) – the largest gain; 2. at most one picture waiting in the copy; 3. delay measured and written into the log (average per minute).
   - Limit: real time exactly is not possible – the copy onto the real monitor always costs about one refresh of it (at 144 Hz about 7 ms). Estimate after the steps: about 10–15 ms.

bl) FIX Old main monitor comes back while the area runs (Concept 2.1, Plan 0.5.0 ba)
   - Status: ready to build
   - What: with "Virtuelle Anzeige als Hauptmonitor" the U32G4U is main monitor again while the area still runs (07.12., 15:41, after the game paused its full screen); the virtual display is back at its old place left outside, the program does not notice – picture, mouse and windows then use wrong places.
   - Cause: the program sets the switched layout only for the moment, not in the Windows monitor settings; at the next display mode change (the game leaving exclusive full screen) Windows brings back the layout it has saved – the old one.
   - Proposal: while the area runs the switched layout is also saved in the Windows monitor settings (at Stop the remembered one is saved back, as today); and the program checks every second – if the old main monitor is back anyway, it switches again and logs it.

bk) FIX Game holds the mouse, Alt+Tab blacks out all screens (Concept 2.1, Plan 0.5.0 az)
   - What: Borderlands in the movable window with "Virtuelle Anzeige als Hauptmonitor" (07.12., 0.5.8.2): the mouse is caught in a spot Sven cannot see; Alt+Tab – and the Windows key just the same – turns all screens black for a moment; afterwards the window shows the desktop and the taskbar of the virtual display instead of the game.
   - Log (15:35–15:36): the game kept the focus and held the mouse inside its picture; each time the mouse reached the edge of the virtual display the program put it onto the real monitor, and the game took it back at once – 669 times within a minute. The game did not minimize itself this time.
   - Cause: the game runs in exclusive full screen; when it loses the focus it pauses that mode and Windows changes the display mode, which blanks all monitors.
   - Decided: the program has to cope with exclusive full screen itself (not only advice for the game options).
   - Proposal: 1. while the app in the area holds the mouse, the program no longer moves it out at the edge – out with Alt+Tab or the Windows key; 2. when the game pauses its full screen, the program puts everything right (mouse free, taskbar of the virtual display hidden, monitor setup checked) and the game waits; a click into the movable window brings it back in full screen; 3. black screens avoided only with the Windows setting in the open question.

ai) NEW Releases on GitHub (Concept 2.2, Plan 0.5.0 ai)
   - Status: in progress – release workflow and pack script in branch dev; first real run only with a tag on main.
   - What: every version as a release on GitHub: ZIP with program, driver and license files, checksum, changes from the changelog; tag `v<version>` (e.g. `v0.4.12.0-alpha`).
   - Decided: GitHub builds the release itself (GitHub Actions) when Sven pushes a version tag, only for tags on main (a tag on another branch is refused, no release); pushing tags and publishing stay with Sven.
   - Decided: ZIP as today (about 5 MB, needs the ".NET 8 Desktop Runtime").

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
