# Status

## Current state

0.5.12.1-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.5.11.4 committed on dev; 0.5.12.1 built (no errors or warnings), in publish (07.12.); 0.5.12.0 ended right after the start, fixed in 0.5.12.1; not tested live.
- 0.5.12: switches "Auflösung folgt der Anwendung" and "Ultra Low Latency" on tab "Start"; unexpected errors are logged before the program ends.
- 0.5.11.4: movable window no longer jumps onto the virtual display after resizing with the main monitor switch.
- 0.5.11.3: after resizing the movable window the apps of the area are brought back onto the new virtual display (variant C).
- 0.5.11.2: frame no longer on the virtual display while it is set up; driver offers only the refresh rate of the monitor the window lies on (Windows chooses it itself in the one-step switch).
- 0.5.11: fix for the movable window showing only its frame after the driver reload (0.5.10); main monitor switched in the same step as connecting (one flicker).
- 0.5.10: virtual display offers only the area's resolution (game cannot switch to a higher one); delay measurement removed, Hz stays in the title bar.
- 0.5.9: virtual display with the refresh rate of the real monitor, shorter picture queue.
- 0.5.8: monitor names in the monitor picture; 0.5.8.1: movable window no longer jumps into the corner with the main monitor switch; 0.5.8.2: Alt+Tab out of a full-screen game in the movable window works; 0.5.8.3: main monitor switch stays while the area runs.
- 0.5.7: monitor setup remembered before Start and put back at Stop (switched-off monitor stays off); main monitor switch with the newer Windows functions.
- 0.5.5: log always English; game window jumping back stops after three times with a hint; movable window can be dragged while it is set up; new option "Virtuelle Anzeige als Hauptmonitor".

Next:
- Sven tests a7 (resolution follows the app), a8 (ultra low latency), a6 (resizing with a game), a5 (main monitor in one step), a4 (game resolution), a3 (refresh rate), a2 (Alt+Tab), a1 (monitor names), xx (main monitor and switched-off monitor, with Borderlands), ww, vv, yy; then tt, uu, ss, rr, ll, oo, pp, qq, mm, nn, m, ee, kk, u, gg, hh, jj (and the open older ones).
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

20. FIX Exclusive full screen paused on Alt+Tab (point bk)
   - Should the program, for the game in the area, switch on the Windows compatibility setting "Vollbildoptimierungen" for its program file (Windows then runs exclusive full screen as a borderless window – no mode change, no black screens; a per-user setting, put back at Stop)? Works for many, not all games (Borderlands GOTY is DirectX 9 – to be tried).
   Answer:

29. CHANGE Start area: look of the button (point bu)
   - Which look (http://127.0.0.1:8779/start-button.html): A status with pill button "Start"/"Stop" on the right, B wide bar as the button, C large switch, D square button with "LIVE" mark?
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
   - Status: ready to build
   - Decided: yes – window and buttons hang right on the activation (Start, main monitor switch, new size) until the monitor change is done.
   - Proposal: show the click and the busy animation first, then make the monitor changes in the background; the program stays movable and drawn meanwhile. Windows itself still freezes the screen briefly at each monitor change (the flicker) – that cannot be avoided.

bm) CHANGE "Take out" disabled for apps in exclusive full screen (Concept 2.1, Plan 0.5.0 bb)
   - Status: ready to build
   - What: an app in exclusive full screen (e.g. Borderlands) cannot be taken out of the area – it puts itself back on its display; so the button "Take out" is greyed out while such an app runs in the area, the tooltip says why ("Vollbild-App – im Spiel auf Fenster stellen, um sie herauszulösen").
   - Note: the program recognises exclusive full screen by what Windows reports ("Direct3D full screen running") plus the window covering the whole virtual display without border.

bt) FIX Driver stuck after reloading on a new window size (Concept 2.1, Plan 0.5.0 bi)
   - What: movable window resized (2048 × 1168 → 1680 × 930, 07.12., 17:12): after the driver reload Windows reported the driver device as failed (problem code 43), "Driver is stuck"; only "Restart driver" helps.
   - Note: since 0.5.10 every new size needs a reload (before, only sizes not offered yet); the more reloads, the more chances for this. Cause in the driver itself unknown.

bu) FIX Tab "Main" needs a scroll bar; start area too large (Concept 2.1, Plan 0.5.0 bj)
   - Mockup: http://127.0.0.1:8779/switches-layout.html (C), http://127.0.0.1:8779/start-button.html
   - What: with the two new switches (0.5.12) the card "Target" lies behind the start button, only scrolling shows it; the start area (large round button, status below) takes too much room.
   - Decided: tab "Main" never has a scroll bar.
   - Decided: variant C – the two new switches under "Erweitert" to unfold (folded: a hint which one is on); start area as one compact row with a different-looking button.

bv) NEW Hotkey „Maus freigeben“ / "Release mouse" (Concept 2.1, Plan 0.5.0 bk)
   - Decided: name „Maus freigeben“ / "Release mouse".
   - Decided: default Ctrl+Alt+F10; changeable like the other hotkeys (point m).
   - Status: ready to build
   - What: a further hotkey that brings the mouse cursor out of the movable window / area onto the real monitor, also while a game holds it.
   - Assumption: the cursor lands just beside the window on the real monitor, the game keeps running (focus goes to the desktop).

bw) FIX Changing settings while the area runs breaks the app (Concept 2.1, Plan 0.5.0 bl)
   - Status: ready to build
   - What: switching "Auflösung folgt der Anwendung", "Ultra Low Latency", the window size etc. while the area runs mostly breaks the app (07.12., 17:29: driver reloaded although the size stayed the same, positions worked out with the virtual display still as main monitor, game brought back from {-1000,0,3856×2176}).
   - Decided: a change while running does exactly what Stop and a fresh Start do – everything put back, then set up and the app caught like at the first Start; no separate re-apply path any more.

ai) NEW Releases on GitHub (Concept 2.2, Plan 0.5.0 ai)
   - Status: in progress – release workflow and pack script in branch dev; first real run only with a tag on main.
   - What: every version as a release on GitHub: ZIP with program, driver and license files, checksum, changes from the changelog; tag `v<version>` (e.g. `v0.4.12.0-alpha`).
   - Decided: GitHub builds the release itself (GitHub Actions) when Sven pushes a version tag, only for tags on main (a tag on another branch is refused, no release); pushing tags and publishing stay with Sven.
   - Decided: ZIP as today (about 5 MB, needs the ".NET 8 Desktop Runtime").

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden", new Ctrl+Alt+F10 „Maus freigeben“) can be changed in the settings.
   - Decided: hotkeys configurable, „Maus freigeben“ included.
