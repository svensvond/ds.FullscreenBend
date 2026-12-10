# Tests

From 0.4.0 "▶" / "■" means a click on the system bar (pill at the bottom) on the tab "Start".

a) Setup, virtual display, stuck driver (0.2.0, 0.2.1, 0.2.3, 0.2.7, 0.2.8, 0.3.0, 0.3.1, 0.3.9.8)
   - Where: start `publish\ds.FullscreenBend.exe`, tab "Start", start/stop by a click on the system bar (pill at the bottom).
   - Do: Side "links", ▶; look in the Windows display settings; in Citrix choose "Benutzerdefiniertes Layout" 2 + 3. Then side "rechts" and Apply, look again, in Citrix choose 1 + 3. Change the share several times; Exit.
   - Expected: With "links" the virtual display sits left of monitor 2, with "rechts" right of monitor 1, both aligned at the top; the monitor picture in the tab shows the same position. Citrix accepts the combination. No administrator prompt when changing. If the driver does not come back: a warning "Treiber reagiert nicht" (yellow stripe on top, yellow "!", text: only the driver of the virtual display is restarted) asks at once; "Treiber neu starten" restarts it (administrator prompt), "Später" leaves the hint "Treiber hängt …" in the system state and ↻ in "Einstellungen" → "Treiber". After Exit the display is gone.
   - Checked by me: builds without errors; monitor picture shows the virtual display left of 2. Connecting on the side not live.
   Result:

b) Mirror picture, mouse switch with focus (0.1.0, 0.2.0, 0.2.7, 0.2.9, 0.3.1, 0.3.9)
   - Where: program runs; Citrix in full screen on the virtual display (monitor 3).
   - Do: In the tab "Log" switch on "Details". Click a local window, then move the mouse over the area. Click into the area (repeat a few times, also with another app than Citrix), type in Citrix, move the mouse into the local part, to the right edge of the 4K monitor and to the left monitor. Push a local window partly over the area and, with Citrix focused, move the mouse over that spot. Alt+Tab to a local program. Move Citrix to monitor 1/2, then close it.
   - Expected: Without Citrix focus the pointer stays normal over the area (no jump). The first click into the area gives the app the focus at once and lands at the right spot, also when the mouse moves a little while clicking and also later on (several times: click a local window, then into the area); the cursor never jumps to the edge of the area; after that the mouse switches seamlessly, picture sharp and smooth, pointer visible in the picture. Over another window in the area the pointer does not jump. After Alt+Tab the pointer comes back on the next move. Moving or closing Citrix leaves area, frame and border in place.
   - Checked by me: builds without errors; not live.
   Result:

c) Glass design, footer, Apply/Reset, window size and position, tabs, settings cards (0.2.0–0.3.5, 0.3.7, 0.4.0)
   - Where: main window "ds.FullscreenBend".
   - Do: Start the program; switch through all three tabs. Change the share in the monitor picture, in "Einstellungen" frame "Leuchtend" – then Reset (↺); same again and Apply (✓) – also with the area running. Drag the window larger and move it. Exit and restart (look at the tab "Start" right after the start). Move the window onto a second monitor, exit, disconnect that monitor (or change the layout), start again. Hover over the footer buttons.
   - Expected: Translucent, blurred window with rounded corners; no badge "AKTIV" in the title bar any more. Tabs: a row, icon left of the text; the chosen tab has orange text on a see-through orange surface with a thin orange edge, which slides to the new tab; the content slides in. Footer: only Exit (⏻) left, only red on hover; right Reset and Apply with tooltips – no Start/Stop and no status text. Changes only take effect with Apply; Apply and Reset are only active with changes. Size and position stay after restart; if the window would be off screen, it opens centred on the main monitor.
   - Checked by me: builds without errors and warnings; not looked at (no screenshot), not live.
   Result:

d) Area height, Explorer load, area in front (0.2.2–0.2.6, 0.3.1, 0.3.4, 0.3.6, 0.3.9.9)
   - Where: tab "Start" (no switch "Volle Höhe" any more).
   - Do: ▶; keep Task Manager open, work for a minute, press the Windows key; drag a local window over the area, then click into the area; maximize a local window on the 4K monitor; minimize and maximize the app.
   - Expected: The area always ends above the taskbar, the taskbar stays reachable. Explorer stays calm. A local window can cover the area; a click into the area gives the app the focus and brings the area to the front. A maximized local window fills the whole 4K monitor (also behind the area). Minimizing and maximizing the app does not make the area jump.
   - Checked by me: compiles and starts without errors; not live.
   Result:

e) Card "App": app picker, pattern, move now, move automatically (0.2.2, 0.2.5, 0.3.1–0.3.3, 0.3.6, 0.3.9.1, 0.4.0)
   - Where: tab "Start" → card "App"; PowerShell.
   - Do: Click on the app (icon, name, title): the dialog "App auswählen" opens. Type a part of a program name, ↓ and Enter; open again, click a line; open again, type "Citrix*" with no line marked and Enter; open again, Esc. Apply each time. Close the chosen app and look at the card. With the area running move the app off the virtual display, then "Jetzt verschieben". Click the bar "Automatisch verschieben" (off, Apply, ▶ start), then on again. With the program running `publish\ds.FullscreenBend.exe -window "adz*" -size 70`.
   - Expected: The dialog shows a filter field (typing starts at once) and the groups "Zuletzt verschoben" (also apps not open right now, greyed, "nicht geöffnet") and "Offene Fenster", each line with icon, program name and window title. A line taken saves the app (program): the card shows icon, program name and the current window title, "Gerade nicht geöffnet" when it is closed. Text taken without a marked line saves a pattern: the card shows „Citrix*“ and "Muster – passt auf …" or "Muster – kein passendes Fenster offen". After Apply the app's window sits on the virtual display and appears under "Zuletzt verschoben" next time. "Jetzt verschieben" puts it there at once; it is greyed out while the area is stopped or no window is found. Bar on: orange with glowing dot and "Automatisch verschieben – an"; off: grey, app row and button hidden, nothing is moved on Start. The command sets 70 % and fetches the first window matching the pattern.
   - Checked by me: builds without errors; dialog and card not looked at, not live.
   Result:

f) Dragging the border, busy animation (0.2.2, 0.2.6, 0.3.1, 0.3.3, 0.3.4, 0.3.9.16)
   - Where: inner edge of the virtual area; Citrix in full screen on the virtual display, "Explorer neu starten" on, window title set.
   - Do: Drag the grip, let go; right after try to drag again; repeat quickly several times. Then ▶ from stopped.
   - Expected: While dragging a preview with "percent · width × height". After letting go a wider area keeps the old one visible, a narrower one makes the old area disappear at once (no old picture beside the new area); the new one is greyed out with spinner, share, resolution and the current step; the border bar with its tab is gone meanwhile (no grey strip beside the greyed area) and comes back with the new area. The animation stays until Explorer has restarted, then the area appears with the new share; Citrix is fetched afterwards (footer shows the step, e.g. "Warte auf Fenster …") – the animation never waits for it. The area never disappears completely; if a width fails, the old one comes back.
   - Checked by me: builds without errors; not live.
   Result:

g) Language (0.2.2, 0.3.0, 0.3.1)
   - Where: tab "Einstellungen" → "Sprache".
   - Do: Choose English + Apply, then Deutsch + Apply, then System + Apply; restart the program.
   - Expected: All texts switch with Apply, also tabs, tooltips, tray menu, colour names and hotkeys (Ctrl/Strg); the choice stays after restart.
   - Checked by me: builds without errors; not live.
   Result:

h) Configurations (.fb) (0.2.2, 0.3.0, 0.3.1, 0.3.5)
   - Where: tab "Einstellungen" → "Konfiguration (.fb)"; Explorer.
   - Do: Set values, "Speichern …"; change values, click a file in the list; "Laden …" with another file; exit, double click a file. Bin next to an entry – "Abbrechen", then again and "Löschen".
   - Expected: Saved and loaded files show as a list (most recent first, name without extension, path on hover). A click restores side, share and window title and applies them at once. Double click starts the program with the file. The bin asks in the program design; "Löschen" removes the entry and deletes the file, "Abbrechen" changes nothing.
   - Checked by me: builds without errors; not live.
   Result:

i) Driver (0.2.2, 0.3.0, 0.3.3, 0.3.5)
   - Where: tab "Einstellungen" → "Treiber".
   - Do: Bin icon, confirm the notice and the administrator prompt; then look at ▶ and the footer; "Installieren" – first "Abbrechen", then again "Installieren" in the dialog; press ↻. Also restart the program without driver.
   - Expected: Installed: green badge "● installiert" with ↻ and bin; not installed: grey "○ nicht installiert" with "Installieren" only. Without driver ▶ is greyed out, footer and tooltip: "Treiber nicht installiert – bitte unter „Einstellungen“ → „Treiber“ installieren." Uninstall and install ask in a dialog in the program design (Enter confirms, Esc cancels); only "Installieren"/"Deinstallieren" in the dialog leads to the administrator prompt. ↻ restarts the driver (administrator prompt). After that ▶ sets up the area again.
   - Checked by me: builds without errors; actions not live (need admin).
   Result:

j) Restart Explorer (0.2.6, 0.3.1)
   - Where: tab "Einstellungen", switch "Explorer neu starten" (default on).
   - Do: Switch on + Apply, ▶; drag the border; then switch off + Apply and drag the border again.
   - Expected: With on, after ▶ and every size change footer "Explorer wird neu gestartet …", taskbar briefly gone and back. With off no restart.
   - Checked by me: builds without errors; not live.
   Result:

k) Close, notification area, Exit (0.3.0, 0.3.1, 0.3.3, 0.3.6, 0.3.9.15)
   - Where: ✕ in the title bar; icon in the notification area next to the clock; ⏻ bottom left.
   - Do: ▶, then ✕; right click the icon, look at the menu, "Stop"/"Start", a configuration; double click the icon; in "Einstellungen" "Schließen (✕) minimiert" off + Apply, ✕; restart, hover over ⏻, ⏻ while stopped; ▶, then ⏻, "Abbrechen", Ctrl+Alt+F12, "Beenden".
   - Expected: With on the window disappears, the area keeps running, the icon stays. Menu opens right above the icon, looks like a Windows 11 menu with the program header (icon, name, state pill green/orange/grey, accent stripe): "Öffnen" (bold), "Start"/"Stop", "Konfiguration laden ›" opens the files beside it, "Beenden" – all work; a click elsewhere or Esc closes it, it reacts at once. Double click brings the window back. With off ✕ exits. ⏻ turns filled red with a white icon on hover. Stopped: ⏻ exits at once. Running or being set up: ⏻, tray "Beenden" and Ctrl+Alt+F12 first ask; "Abbrechen" keeps everything, confirming exits with the virtual display; the icon disappears.
   - Checked by me: builds without errors; not live.
   Result:

l) Flat icon in the accent colour (0.3.0, 0.3.3, 0.3.4)
   - Where: title bar, taskbar, notification area, info dialog, Explorer (`publish\ds.FullscreenBend.exe`).
   - Do: Start the program, look at the icons; choose another accent colour (test p).
   - Expected: Title bar, taskbar, notification area and info dialog show the flat icon (tile, white monitor, mirrored area as full accent area, rest light; no gloss, no arrow) in the accent colour, sharp also small; they follow the colour at once. The .exe in Explorer shows the same icon in orange.
   - Checked by me: .exe icon rendered and looked at in all sizes (16–256 px); program icons not looked at.
   Result:

m) Edge and frame of the area (0.3.0, 0.3.1, 0.4.9, 0.4.12)
   - Where: tab "Einstellungen" → "Aussehen" → "Rahmen"; 4K monitor, area at the edge (not the movable window).
   - Do: ▶; switch "Rahmen" on and off, each with OK; drag the edge by the capsule; click into the area near the frame.
   - Expected: "Rahmen" is a switch. On: thin accent frame round the area. Off: no frame. In both cases a fine accent line at the edge with a narrow accent capsule carrying three white dots; no grey bar, no blue tab, no glass handle. The edge can be dragged over its whole height; clicks go through the frame. A setting saved as "Glas-Griff" shows as on.
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

n) Tab "Log" (0.3.1, 0.3.2, 0.3.3, 0.3.5, 0.3.6, 0.3.9.7)
   - Where: tab "Log"; folder with log.txt.
   - Do: ▶, drag the border; switch the chips Verbose/Info/Warnung/Fehler on and off; click into the search and type "Explorer", clear it with ✕; type again, delete the text and click into the list, an empty spot and another tab (also Esc); mark text with the mouse across several lines and copy it with Ctrl+C; make the window narrow; copy (⧉) and paste into an editor; clear (eraser), first "Abbrechen", then again and confirm; "Log-Dateien".
   - Expected: Lines: time grey, [LEVEL] coloured (Verbose grey, Info green, Warning yellow, Error red), text normal, numbers green and quoted names light blue. Long lines wrap, the continuation indented under the text, enough space between the lines. New lines appear at once. Button ↵ next to copy (orange = on), off at first: off, long lines stay in one line and the list scrolls sideways; on, they wrap; stays after restart. Bar in two rows: on top the search over the whole width with copy, clear and "Log-Dateien", below the chips – nothing squeezed, also in a narrow window. In the search the typed text starts exactly where the hint "Suchen …" stands; ✕ appears only with text and empties the search; text can be marked across lines and Ctrl+C copies it, also while new lines arrive; a click outside, a tab change or Esc takes the focus away. Chips show their counts and filter at once; Verbose (also in German) is off at first. Copy takes the shown lines, clear asks first, then empties view and log.txt, "Log-Dateien" opens the folder.
   - Checked by me: screenshots of wrapped lines, open search field and cursor position; filters, copy, clear not live.
   Result:

o) Info dialog, changelog, logo animation, dialog animation (0.3.1, 0.3.3, 0.3.6, 0.3.8, 0.3.9.7)
   - Where: title bar: logo and "ds.FullscreenBend".
   - Do: Click the logo, look at the dialog, "Changelog", scroll, Esc; Esc; hover over the logo; click the name; start the program; hide it with ✕ and open it from the notification area; open the info and hover over its large logo.
   - Expected: Every dialog (info, changelog, questions such as Exit or Clear log, window title) fades and zooms in slightly when opening and fades out when closing (✕, Esc, buttons). Info in the glass design: icon in the accent colour, name, "Version 0.3.9.1-alpha" (all four digits), no description text, © determ sense, driver, paths of settings and log, button "Changelog". Changelog: versions as headings in the accent colour, tags FIX red, CHANGE yellow, NEW green; newest version on top (now in English). On hover the logo grows and wiggles shortly; the name is not clickable (no hand cursor, no dialog). On start and on opening from the notification area the logo in the title bar grows and wiggles once; the large logo in the info dialog stays still.
   - Checked by me: builds without errors; dialogs not looked at.
   Result:

p) Accent and base colour (0.3.3)
   - Where: tab "Einstellungen" → "Allgemein" → "Akzentfarbe", "Grundfarbe".
   - Do: Click several accent swatches and base tiles; Reset; again and Apply; restart.
   - Expected: Default orange and graphite. Each click changes the whole window at once (buttons, tab pill, monitor picture, icon), the name appears next to the swatches; Reset brings back the applied colours, Apply keeps them, they stay after restart.
   - Checked by me: builds without errors; not looked at.
   Result:

q) Drag windows into and out of the area (0.3.3, 0.3.6, 0.3.9.17, 0.4.0, 0.4.1)
   - Where: area running; a local window, e.g. Notepad; "Einstellungen" → "Verhalten" → "Fenster in den Bereich ziehen" (Aus / Mit Strg / Automatisch).
   - Do: "Mit Strg": drag the window over the area and let go – without Ctrl, then with Ctrl. "Automatisch" + Apply: again without Ctrl. "Aus" + Apply: again with Ctrl. Then drag a window inside the area over the edge of the area onto the 4K monitor; also resize a window in the area at its border up to the edge.
   - Expected: No snap at any time (no bar, no outline, no "Andockhilfe"). While letting go would move the window in (Ctrl held, or "Automatisch"), and while a window in the area comes close to its edge with Ctrl held (or "Automatisch"), the edge of the area lights up and pulses in the accent colour and the window itself is half see-through (no frame around the window, nothing lags behind); edge and window go back to normal as Ctrl is released, after dropping and when it leaves that spot. "Mit Strg" (default): without Ctrl the window stays where dropped, with Ctrl it lands on the virtual display at the matching spot. "Automatisch": lands there without Ctrl. "Aus": never moves. Dragging out: as soon as the window touches the edge of the virtual display it changes over to the 4K monitor at the same spot and follows the mouse; without Ctrl ("Mit Strg") or with "Aus" it stops at the edge. Resizing at the edge does not move the window out. Windows that are see-through by themselves keep their own look afterwards.
   - Checked by me: compiles without errors; not live; whether every program accepts the see-through state (e.g. browsers, UWP apps) is untested – the lit edge does not depend on it.
   Result:

r) Dark background on the virtual display (0.3.9.13, 0.4.1)
   - Where: tab "Start", area stopped; the virtual display had a wallpaper before.
   - Do: Start the area (▶) and look at the area around the app; look at the other monitors. Drag a window into the area, click into the dark part; minimize the app in the area. Stop with ■; start again and exit the program from the tray.
   - Expected: Around the app the area is plain dark (no picture); 4K monitor and left monitor keep their wallpaper. Windows dragged onto the virtual display lie above the dark surface; a click into the dark part does not bring anything to the front. With the app minimized the taskbar inside the area stays visible. After stopping and exiting nothing of it stays on any monitor.
   - Checked by me: compiles and starts without errors; not live (whether the surface stays behind all windows also after an Explorer restart is untested).
   Result:

s) Feedback when pressing a button (0.3.9.16)
   - Where: main window (tabs, footer icons, Apply/Reset, chips), dialogs (info, questions), tray menu.
   - Do: Press and hold buttons for a moment, then let go; also press and move the mouse away before letting go.
   - Expected: Each button sinks in a little and a short accent ring lights up while pressed; on letting go or leaving it springs back and the ring fades. Nothing else changes (sizes, layout, colours).
   - Checked by me: compiles and starts without errors; not live.
   Result:

t) Monitor picture by dragging (0.4.0, 0.4.6)
   - Where: tab "Start" → card "Virtueller Monitor".
   - Do: Look at the picture. Drag the white handle; click it and press ← →; turn the mouse wheel over the picture. Drag the orange area to the other half of monitor 1 and let go; then onto a half of monitor 2, Apply. Set a small share (10 %) and a large one (95 %). Reset; then Apply with the area running.
   - Expected: Monitors with black frame and stand on a desk edge, each in its real aspect ratio at the same scale; the number big in the middle (1 = 4K monitor), hidden when a monitor is too small for it; the virtual monitor orange with dashed edge, a cable runs from it to the area. No legend, no rows "Seite" and "Anteil der Breite". The handle changes the share (shown in the area), ← → and the wheel by 1 %; the real monitors stay put. Dropped on the other half, area and virtual monitor change side; while dragging a dashed frame shows where it lands. Dropped on monitor 2, the area lies there (share of monitor 2's width) and after Apply the area appears on monitor 2. The system state shows the values; everything only takes effect with Apply.
   - Checked by me: builds without errors; not looked at, not live.
   Result:

u) System bar (0.4.0, 0.4.1, 0.4.2, 0.4.4, 0.4.6, 0.4.7, 0.4.9, 0.4.10, 0.4.11)
   - Where: tab "Start", bottom centre.
   - Do: Hover over the ring, press and hold, let go outside; click it (start), watch the setup, click again (stop). Uninstall the driver (or on a machine without it) and look.
   - Expected: A large ring (about 88 px) with the power symbol, the state in bold below it, the values under that. Stopped: grey ring, only "Gestoppt"; mouse-over: ring and symbol orange; pressed the ring shrinks a little; letting go outside does nothing. "Initiiert …" (orange): an orange line runs round the ring. Running: ring and symbol green, "Aktiv" green, below e.g. "39 % rechts · virtuelle Anzeige 1496 × 2112" (window mode only "virtuelle Anzeige …"); a soft green glow pulses slowly round the ring. Without driver: faded, red ring, red "Treiber fehlt", "zuerst installieren" below, does not start (see ee). No setting "Startknopf" in the settings any more.
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

v) Movable window (0.4.0, 0.4.1)
   - Where: tab "Start" → card "Virtueller Monitor", row "Verschiebbares Fenster" with the size box.
   - Do: Switch on "Verschiebbares Fenster", size "frei", Apply (area running). Drag the window at its title bar, then at a corner and an edge; switch "Immer oben" in its title bar off and on and click another window over it. Choose "1280 × 720" and Apply; try to resize. Drag the window rectangle in the monitor picture and Apply. Switch the option off and Apply. Exit and start again.
   - Expected: Instead of the strip the area is a window with a thin title bar (program name, size, "Immer oben"). Moving takes the picture along at once, the mouse still switches into the app. Resizing shows "Neue Größe W × H" in the title bar and the picture follows the edge at once (stretched); on letting go the virtual display gets that size (busy animation) and the app fills it. With "Immer oben" on, other windows stay below it. Fixed sizes (16:9 and 4:3 groups) give exactly that size; the edges no longer resize, the window only moves. Size box greyed while the option is off. Position, size and "Immer oben" stay after restart; off again brings back the strip at the edge.
   - Checked by me: builds without errors; not looked at, not live; after letting go the driver reload (and the Explorer restart, if switched on) still takes some seconds.
   Result:

w) Automatic moving and "Herauslösen" (0.4.1)
   - Where: tab "Start" → card "App"; an app chosen (e.g. Notepad), "Automatisch verschieben" on, area running.
   - Do: Close the app and open it again; wait a second. Click "Herauslösen". Open the app once more. Drag a window of it into the area by hand (Ctrl) and click "Herauslösen". Maximize the app on the 4K monitor, "Jetzt verschieben", then "Herauslösen"; also maximize it inside the area and click "Herauslösen".
   - Expected: The newly opened app goes into the area by itself. "Herauslösen" (next to "Jetzt verschieben", only clickable while the app is in the area) puts it back where it was before – same place and size, maximized again if it was; a window dragged in by hand comes back centred on the 4K monitor. A window taken out or dragged out stays outside.
   - Checked by me: builds without errors; not live.
   Result:

x) Keyboard focus mark (0.4.1)
   - Where: main window and dialogs.
   - Do: Press Tab several times; click buttons with the mouse after pressing Alt.
   - Expected: No dotted rectangle anywhere; the control reached with the keyboard has a thin accent-coloured rounded edge.
   - Checked by me: builds without errors; not live.
   Result:

y) Movable window without taskbar and minimizing (0.4.2)
   - Where: area running as "Verschiebbares Fenster", an app in it (maximized).
   - Do: Look at the window; minimize the app in it (button or Win+↓); restore it with its button or a double click on its title bar. Switch "Verschiebbares Fenster" off and Apply; switch it on again; Stop.
   - Expected: No taskbar inside the window, the app fills it down to the lower edge. Minimizing: the app comes back at once. Restoring: it is maximized again at once. In the strip mode and after Stop the taskbar of the virtual display is there again.
   - Checked by me: builds without errors; not live (whether the app really covers the place of the hidden taskbar depends on the app).
   Result:

z) Exit from the tray menu (0.4.3)
   - Where: area running, tray icon.
   - Do: Tray menu → "Beenden". Start again, area running, Exit button in the main window.
   - Expected: From the tray the program ends at once without a question, the area stops. The Exit button in the main window still asks first.
   - Checked by me: builds without errors; not live.
   Result:

aa) Movable window: title-bar buttons (0.4.3, 0.4.5)
   - Where: area running as "Verschiebbares Fenster".
   - Do: Look at the taskbar. Click "–" in the title bar of the window; move the mouse over the place where it was; click its taskbar button. Click "×".
   - Expected: Mouse-over lights a surface behind "Immer oben", "–" and "×" ("×" red), pressing makes it darker and the symbol sinks in; letting go outside does nothing. The window has its own taskbar button with the program icon. "–" hides window and frame, the mouse does not jump into the hidden area; the taskbar button brings both back at the same place. "×" stops the area (system bar "Gestoppt"), the program keeps running.
   - Checked by me: builds without errors; not live.
   Result:

bb) Movable window: dark background to the bottom (0.4.6)
   - Where: movable window running, no app in it.
   - Do: Look at the bottom of the window.
   - Expected: Dark down to the bottom edge, no strip of wallpaper where the taskbar was (may take up to a second after the start).
   - Checked by me: builds without errors; not live.
   Result:

cc) Movable window on other monitors (0.4.6, 0.4.7, 0.4.8)
   - Where: tab "Start" → monitor picture with "Verschiebbares Fenster" on; and the running window itself.
   - Do: Drag the window rectangle in the picture against each edge of monitor 1 and back; then onto monitor 2, Apply. Drag the real window at its title bar from monitor 2 back to monitor 1 and again onto monitor 2.
   - Expected: At an edge the rectangle stops and follows back as soon as the mouse turns, no jump. Over monitor 2 it moves there; if 1920 × 1080 does not fit, it is drawn (and later shown) smaller. Let go on monitor 2 the real window shrinks to fit with the picture scaled down, the virtual display keeps its size; back on monitor 1 it gets its full size again. Mouse into the app works in both sizes.
   - 0.4.8: with the movable window running, the real window follows the rectangle in the picture at once, also onto monitor 2 (smaller there at once); no Apply needed, the place is kept after letting go.
   - Checked by me: builds without errors; 0.4.7: positions left of the main monitor (negative) are kept now; not live; different scaling (DPI) not tried.
   Result:

dd) App window that jumps out by itself is pulled back (0.4.7)
   - Where: movable window running, app Borderlands chosen, "Automatisch verschieben" on; tab "Log".
   - Do: Start the game in windowed mode; change the resolution in the game a few times. Then drag the game window out of the area by hand and wait; click "Jetzt verschieben". Also "Herauslösen" once and wait.
   - Expected: After each resolution change the game is back in the movable window within about a second (log: "left the virtual display by itself … pulling it back" with positions). Dragged out by hand or taken out it stays outside; "Jetzt verschieben" brings it back. If the game jumps out more than 5 times a minute it is left outside (log warning).
   - Checked by me: builds without errors; not live; whether the game accepts the place on the virtual display in windowed mode is not known.
   Result:

ee) Hint when the driver is missing (0.4.7, 0.4.8, 0.4.12)
   - Where: tab "Start", without the driver (uninstall it in the settings).
   - Do: Look at the page; click "Treiber installieren" on the card.
   - Expected: No ring; in its place at the bottom a large dashed orange card "Treiber erforderlich" with a short text and the button "Treiber installieren"; it does not cover the card "Ziel". The button switches to the tab "Einstellungen" – the tab header marks "Einstellungen" – and shows the card "Treiber". After installing, the card is gone and the ring with "Gestoppt" is back.
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

ff) Target instead of app, bin button (0.4.8)
   - Where: tab "Start" → card "Ziel".
   - Do: Look at the card with and without a chosen target; open the choice; click the bin button beside the field, then Apply.
   - Expected: The card is called "ZIEL", empty it says "Ziel auswählen …" / "Noch kein Ziel gewählt", the dialog "Fenster oder Programm wählen". The round bin button (only while a target is chosen) removes the target; after Apply nothing is moved automatically any more.
   - Checked by me: builds without errors; not looked at, not live.
   Result:

gg) New icon, header, footer bar and info dialog (0.4.8, 0.4.9, 0.4.10, 0.4.11)
   - Where: title bar, taskbar, notification area, program file in Explorer; bottom edge of the main window; click on the version or the program icon.
   - Do: Look at the icon everywhere, also after changing the accent colour; look at the footer bar, hover over and click "Beenden" (with the area running, the question comes); click the version; in the info click the driver name.
   - Expected: Icon = monitor outline with a lighter strip on the right, in the accent colour. Header: only icon, name and the window buttons. No bar with Exit / Reset / Apply any more. Footer bar: left "Beenden" in red with the door icon (light red under the mouse), a divider, "v0.4.11.0 alpha" (click → info); right the company mark and "Deep Subsystem". Info: dark band with the Deep Subsystem logo, icon, name, version badge, the driver as a link, settings, log; at the bottom left "© 2026 Deep Subsystem", at the right "Changelog".
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

hh) Messages as toasts, "Bereich" instead of "Streifen", no "Bereit" (0.4.10, 0.4.11)
   - Where: main window, all tabs; tooltip of "Verschiebbares Fenster".
   - Do: Start the program; press OK after a change, start and stop the area; read the tooltip of "Verschiebbares Fenster".
   - Expected: At program start no message (only "Treiber fehlt" without driver). Each message fades in at the top centre below the title bar (dark box, slides down a little), stays a few seconds (longer texts longer) and fades out; a new message replaces the old one at once; clicks go through it. The tooltip says "… statt am Rand des Monitors zu liegen"; "Streifen" appears nowhere.
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

ii) Driver license shipped (0.4.10)
   - Where: program folder `publish\driver\`.
   - Do: Open `LICENSE.txt`.
   - Expected: The MIT license of the Virtual Display Driver with "Copyright (c) 2024 Virtual Display" and the link to its GitHub page; the driver installs as before.
   - Checked by me: the build copies the file into `publish\driver\`; text taken word for word from the driver's GitHub repository.
   Result:

jj) Floating "Verwerfen" / "OK" (0.4.11)
   - Where: tabs "Einstellungen" and "Start".
   - Do: Change a setting (e.g. "Rahmen"), look at the bottom of the window; press "Verwerfen"; change it again and press "OK". On "Start" drag the share in the monitor picture.
   - Expected: As soon as something has changed, a dark capsule fades in at the bottom centre above the footer bar: orange dot, "Änderungen nicht übernommen", "Verwerfen" and "OK" (orange). "Verwerfen" sets everything back, "OK" applies (like Apply before); then the capsule is gone. Without changes it is not there. It covers no content (the settings can be scrolled past it, the ring on "Start" sits above it).
   - Checked by me: builds without errors; not started, not looked at, not live.
   Result:

kk) Own license (0.4.12)
   - Where: program folder (publish); info dialog; README.
   - Do: Open `LICENSE.txt` next to the program; open the info and click "PolyForm Noncommercial 1.0.0"; look at the README on the Git server.
   - Expected: `LICENSE.txt` starts with "Required Notice: Copyright 2026 Deep Subsystem", followed by the unchanged PolyForm Noncommercial License 1.0.0. The info has a line "Lizenz" with the link, which opens the file. The README has a section "License" with a short explanation and links to both license files.
   - Checked by me: builds without errors, both license files are in publish; info and README not looked at.
   Result:

ll) Movable window never on the virtual display, emergency exit (0.4.13)
   - Where: tab "Start" with "Verschiebbares Fenster" on and a target; tab "Einstellungen".
   - Do: ▶; drag the movable window by its title bar quickly back and forth and let go with the mouse over its own picture, several times; also after "Herauslösen". Then press Ctrl+Alt+F12 (once also while the question "Beenden?" from "Beenden" is open). In the settings scroll to the bottom.
   - Expected: The window always stays on a real monitor, never shows itself inside, the mouse never gets caught; if it ever lands on the virtual display, it jumps back at once (log: "Movable window landed on the virtual display"). Ctrl+Alt+F12 exits at once without question, the virtual display is disconnected. Settings: the cards reach down to the footer bar, the last card can be scrolled above the floating bar; "Rahmen" is in the card "Aussehen".
   - Checked by me: builds without errors; cause found in the code (own window was treated as a window dropped on the area); not started, not live.
   Result:

mm) "Ziel" with a window in the area that does not match the target (0.4.13.1)
   - Where: tab "Start", card "Ziel", area running.
   - Do: choose an app (e.g. Notepad++) and let it be moved in; then change the target to something else (e.g. "notepad*") and apply; then "Herauslösen".
   - Expected: "Ziel" shows the program name and "<title> – im Bereich" with its icon; "Herauslösen" is active and puts the window back, then "Ziel" shows the target again; "Jetzt verschieben" is off while the other window is in the area.
   - Checked by me: builds without errors; not started, not live.
   Result:

nn) Monitor picture: dragging the running movable window (0.4.13.1)
   - Where: tab "Start", monitor picture, "Verschiebbares Fenster" on, area running.
   - Do: drag the window in the picture around and let go; once also onto another monitor.
   - Expected: the real window follows; the bar "Änderungen nicht übernommen" with "Verwerfen"/"OK" never shows up; after a restart of the program the window is at the new place.
   - Checked by me: builds without errors; not started, not live.
   Result:

oo) Everything on "Start" acts at once (0.4.14)
   - Where: tab "Start", once with the area stopped, once running; tab "Einstellungen".
   - Do: drag the area edge, swap the side, drag the movable window in the picture, switch "Verschiebbares Fenster", change the window size, choose a target, switch "Automatisch verschieben"; then restart the program. In "Einstellungen" change the language.
   - Expected: on "Start" the bar "Verwerfen"/"OK" never appears; every change is kept after the restart; while running the area takes it over at once (new side, share or size: some seconds with busy animation; new target with "Automatisch verschieben": the app is pulled in). In "Einstellungen" the bar appears as before.
   - Checked by me: builds without errors; not started, not live.
   Result:

pp) Target pattern matches the program name (0.4.14)
   - Where: dialog "Fenster oder Programm wählen"; card "Ziel".
   - Do: type "notepad*" in the dialog with Notepad and Notepad++ open; take the pattern as target with "Automatisch verschieben" on, start the area.
   - Expected: the dialog lists both; at start the first matching window is pulled in; "Ziel" shows "Muster – passt auf „…“".
   - Checked by me: builds without errors; not started, not live.
   Result:

qq) Movable window: title bar names the app running in it (0.4.14)
   - Where: movable window, title bar; taskbar entry.
   - Do: start the area without an app inside, then move an app in, then take it out with "Herauslösen".
   - Expected: "FullscreenBend: 1920 × 1080" without brackets, after about a second "FullscreenBend: 1920 × 1080 (<App>)", after taking it out again without brackets.
   - Checked by me: builds without errors; not started, not live.
   Result:

rr) Update from inside the program (0.5.0–0.5.3)
   - Where: footer bar of the main window; info dialog (click on logo or version); tab "Einstellungen", card "Verhalten"; program folder.
   - Do: publish a release with a higher version than the running one (tag on main); start the program, wait some seconds; click "Update …", look at the changes, "Jetzt aktualisieren". Switch "Nach Updates suchen" off and on (with "OK"). In the info dialog click "Updates prüfen" once with and once without a newer release.
   - Expected: toast "Version … ist verfügbar" and an orange "Update …" next to the version; dialog with installed/new version and the changes; after the click the program ends, restarts after a few seconds with the new version (footer) and the toast "Auf Version … aktualisiert"; settings unchanged. Switch off: the hint disappears; on: it comes back. "Updates prüfen": "Prüfe …" next to the version, then "Neueste Version" or "Update …" (click → update dialog), plus the toast; in the settings only the switch, no button. Without internet: automatic check only a warning in the log, "Jetzt prüfen" shows "Prüfen fehlgeschlagen" and a toast.
   - Checked by me: builds without errors; the GitHub API now lists release v0.4.14.0-alpha with ZIP and checksum (names as expected); program not started.
   Result:

ss) Release text with all versions since the previous release (0.5.3.1)
   - Where: GitHub → Releases; update dialog in the program.
   - Do: replace the text of release 0.5.3 with `tmpelease-notes-0.5.3.0.md`; at the next release look at its text.
   - Expected: release 0.5.3 shows 0.5.3, 0.5.2, 0.5.1 and 0.5.0 each with its heading; the next release shows every version since 0.5.3; a single version keeps the old form without a version heading. The update dialog shows the same text.
   - Checked by me: ran the pack script locally – the notes contain 0.5.3 down to 0.5.0 with headings.
   Result:

tt) Version in the footer bar checks for updates (0.5.4)
   - Where: footer bar of the main window; info dialog (click on the logo).
   - Do: move the mouse over the version, click it; open the info with the logo and click "Updates prüfen".
   - Expected: under the mouse a soft box in the accent colour fades in and out; a click without a newer release shows the message "Neueste Version installiert (…)", with a newer one the update dialog opens at once. In the info a newer version closes the info and opens the update dialog.
   - Checked by me: builds without errors; not started.
   Result:

uu) Messages fall in with a symbol (0.5.4)
   - Where: main window, top centre.
   - Do: start and stop the area, save a configuration, provoke a warning (e.g. a target that is not open with "Jetzt verschieben").
   - Expected: each message falls in from above below the tabs, springs back briefly, leaves upwards after a few seconds; "Log" stays visible; symbol "✓" green for done (Aktiv, Gestoppt, saved), "i" in the accent colour for hints, "!" yellow for warnings and errors.
   - Checked by me: builds without errors; not started.
   Result:

vv) Log always in English (0.5.5)
   - Where: tab "Einstellungen" → language "Deutsch", then tab "Log".
   - Do: start and stop the area, move a window in, take it out with "Herauslösen".
   - Expected: all log lines are English (e.g. "Area active: 70 % left …", "Window … moved to the virtual display"); the messages on screen stay German.
   - Checked by me: builds without errors; not started.
   Result:

ww) Game window jumping back (0.5.5)
   - Where: tab "Start", target Borderlands, "Automatisch verschieben" on; in the game full screen on the main monitor.
   - Do: start the area and the game.
   - Expected: the game is pulled back at most three times, then stays on its monitor; message "„…“ springt immer wieder zurück – im Spiel auf Fenster oder randloses Fenster stellen" (yellow "!"), warning in the log, no endless jumping; no "moved" message while it does not stay.
   - Checked by me: builds without errors; not live.
   Result:

xx) Virtual display as main monitor, monitor setup kept (0.5.5, 0.5.7, 0.5.8.1, 0.5.8.3)
   - Where: tab "Start", switch "Virtuelle Anzeige als Hauptmonitor" (below "Verschiebbares Fenster"); one monitor switched off in the Windows display settings.
   - Do: switch it on, start the area (once at the side, once as movable window); start Borderlands in full screen; look at the Windows display settings; move the movable window; stop; switch off while running; save as .fb and load again.
   - Expected: while running the virtual display is monitor "main display" in the Windows settings, the game opens in the area, no taskbar in the area; the movable window appears where it belongs and stays there (no jump into a corner; two flickers while setting up are normal), the monitor picture shows the same place; after Stop (and after switching off) the 4K monitor is the main monitor again with its taskbar, all monitors at their old places; the virtual display stays main monitor the whole run, also after Alt+Tab out of a full-screen game (if Windows switches back, the log shows "switching back" and it is main monitor again within seconds); the switched-off monitor stays off the whole time (in the log at most "switched on by connecting … switching it off again"); the switch is stored in the .fb.
   - Checked by me: builds without errors; reading the monitor setup checked on the PC (layout of the data matches); switching not live (changes the Windows monitor layout).
   Result:

yy) Movable window: dragging while it is set up (0.5.5)
   - Where: tab "Start", "Verschiebbares Fenster" on.
   - Do: start the area; while the busy animation runs, drag the frame at its title bar; also after a new size (drag a corner).
   - Expected: the frame with title bar is there from the start of the setup and can be moved, the busy area moves along; when the setup is done the window stays where it was let go, the monitor picture shows that place.
   - Checked by me: builds without errors; not live.
   Result:

zz) "Neueste Version installiert" with the version online (0.5.6)
   - Where: footer bar (click on the version) and info dialog ("Updates prüfen").
   - Do: check for updates with no newer release online.
   - Expected: message "Neueste Version installiert (0.5.6.0) – online: 0.5.3.0" without full stop at the end; in the info dialog next to the version "Neueste Version – online: 0.5.3.0".
   - Checked by me: builds without errors; not started.
   Result:

a1) Monitor picture with monitor names (0.5.8)
   - Where: tab "Start", monitor picture.
   - Do: look at the picture, stopped and running; switch "Verschiebbares Fenster" on and off.
   - Expected: each real monitor shows its name ("U32G4U", "E24q-30"), the virtual display "Virtuell" in the accent colour; on small monitors the name is smaller, never cut off; "4K" still bottom right.
   - Checked by me: builds without errors; names read on the PC (E24q-30, U32G4U); picture not looked at.
   Result:

a2) Alt+Tab out of a full-screen game in the movable window (0.5.8.2)
   - Where: tab "Start", "Verschiebbares Fenster" and "Virtuelle Anzeige als Hauptmonitor" on, target Borderlands in full screen.
   - Do: start the area and the game; Alt+Tab to a local program, work there; click into the movable window; then minimize another app in the area with its own button.
   - Expected: after Alt+Tab you are in the local program, the game stays minimized (the window shows the dark surface, no jumping onto the 4K monitor); the click into the window brings the game back in the area with focus; an app minimized with its button comes back at once.
   - Checked by me: builds without errors; not live.
   Result:

a3) Refresh rate in the title bar (0.5.9, 0.5.10)
   - Where: tab "Start", "Verschiebbares Fenster" on; tab "Log".
   - Do: start the area (the first start may reload the driver once); look at the title bar of the movable window.
   - Expected: the title bar shows e.g. "FullscreenBend: 1920 × 1080 (Borderlands) · 144 Hz" – the refresh rate of the monitor the window lies on, no ms value; the picture feels more direct than before; in the log "connected at …, 144 Hz", no "Picture delay" lines.
   - Checked by me: builds without errors; not started.
   Result:

a14) Monitor komplett ausschalten (0.5.15)
   - Where: tab "Einstellungen" → card "Treiber", switch "Monitor komplett ausschalten"; Windows display settings; Task Scheduler (root folder).
   - Do: switch it on, read the hint, "Einrichten", confirm the administrator prompt. Look at the display settings. Start the area, then Stop; look again. Exit the program and look again. Once cancel the hint or the prompt. Finally switch the option off.
   - Expected: after "Einrichten" two tasks "ds.FullscreenBend - virtual monitor on/off" exist; while stopped the virtual monitor is not in the display settings at all, the driver card shows "installiert". Start switches it on (status "Virtuelle Anzeige wird eingeschaltet …") and the area runs as before; Stop and Exit make it disappear within a few seconds, without a prompt. Cancel = switch stays off, a hint says so. Switching off: the monitor is there again (disconnected, as before), the tasks are gone (one prompt).
   - Checked by me: builds without errors and warnings; tasks not created (needs your administrator prompt), not started.
   Result:

a13) Movable window: maximize (0.5.14, 0.5.14.1)
   - Where: area running as "Verschiebbares Fenster", title bar; tab "Main", "Fenstergröße".
   - Do: double-click the title; double-click again. Click the new square button between "–" and "×", then the button again. Maximize, then drag the title bar or an edge. Once with the window on another monitor. Once with a fixed size (e.g. 1920 × 1080): look at the title bar right after Start, then maximize.
   - Expected: maximizing fills the work area of the monitor the window is on (taskbar stays free) and the picture inside follows – the virtual display takes the new size like after dragging an edge (some seconds, busy animation); the button shows two squares; double-click or button again returns to the size and place before. Dragging after maximizing ends the maximized state (button back to one square). With a fixed size the button is there from Start on; maximizing switches "Fenstergröße" to "frei" (seen in the tab at once), restoring keeps "frei".
   - Checked by me: builds without errors and warnings; not started.
   Result:

a12) Game window placed exactly (0.5.13.2)
   - Where: movable window; Borderlands in window mode (with title bar).
   - Do: start the area so that the game is caught.
   - Expected: the game fills the window from the top edge (not shifted down); if Windows maximizes it at the wrong place, in the log "maximized at the wrong place … placing it again" and then it fits.
   - Checked by me: builds without errors; not started.
   Result:

a11) Hotkey „Maus freigeben“; mouse stays in the game (0.5.13 – 0.5.13.2)
   - Where: area running with a game that holds the mouse (Borderlands); Settings → Hotkeys.
   - Do: press Ctrl+Alt+F9 while playing; then click into the window.
   - Also: in the game move the mouse hard to the left and right edge – it stays in the game (no coming back in on the other side); in the log once "The app holds the mouse …".
   - Expected: the mouse is just beside the window/area on the real monitor and moves freely; the game stays in the area (in exclusive full screen it may minimize itself); the click brings it back. Settings → Hotkeys lists "Strg+Alt+F9 Maus freigeben"; no warning "already used" in the log at the start. In the log "Release mouse: cursor put at …".
   - Checked by me: builds without errors; not started.
   Result:

a10) Tab "Main": "Erweitert" and start row (0.5.13)
   - Where: tab "Main", window at its usual size.
   - Do: look at the tab stopped and running; open and close "Erweitert"; switch one of the two advanced switches on and fold it again; start and stop with the pill.
   - Expected: no scroll bar, card "Target" fully visible (also with "Erweitert" open); folded: "▸ Erweitert · Ultra Low Latency an"; start row: grey dot "Gestoppt" with orange "▶ Start"; while setting up orange pulsing dot; running: green pulsing dot, "Aktiv" with the values, outlined "■ Stop" (red on mouse-over).
   - Checked by me: builds without errors; not started.
   Result:

a9) Changing settings while running (0.5.13)
   - Where: tab "Main", area running with Borderlands in the movable window.
   - Do: change the window size, then switch "Ultra Low Latency", then "Auflösung folgt der Anwendung" while it runs.
   - Expected: each time the same as Stop and Start: the virtual display goes away, comes back, the game is caught again in the window; in the log "Settings changed while running: stopping and starting again."
   - Checked by me: builds without errors; not started.
   Result:

a8) Ultra Low Latency (0.5.12)
   - Where: tab "Start", switch "Ultra Low Latency"; once with "Verschiebbares Fenster", once without (area at the edge).
   - Do: switch it on, start the area, play for some seconds; look into the log.
   - Expected: in the log "Ultra low latency: pictures go out without waiting …" and after a few seconds "Picture output: …" – with "Composed" it changes nothing, with "Overlay" or "None" the picture should feel more direct (tears possible). Off: as before.
   - Checked by me: builds without errors; not started.
   Result:

a7) Resolution follows the app (0.5.12)
   - Where: tab "Start", "Verschiebbares Fenster" on, switch "Auflösung folgt der Anwendung" (greyed out without movable window).
   - Do: off: start, open the game's video settings – only the window size is offered. On: start (driver reloads once), choose a higher resolution in the game in exclusive full screen.
   - Expected: on – the movable window takes the game's size within about two seconds (smaller if it does not fit on the monitor), picture and mouse fit; in the log "The app switched the virtual display to … the movable window follows".
   - Checked by me: builds without errors; not started.
   Result:

a6) Resizing the movable window with a game in it (0.5.11.3, 0.5.11.4)
   - Where: tab "Start", "Verschiebbares Fenster" on; Borderlands running in the area (once in exclusive full screen, once windowed).
   - Do: drag the window larger and let go; wait until it is set up again.
   - Expected: the window stays on the real monitor where it was let go (also with "Virtuelle Anzeige als Hauptmonitor"); the game comes back into the window at the new size; in the log "Bringing window … back onto the new virtual display" with its place and state. If it does not come back: the log line tells whether the game was gone (crashed) or where it was.
   - Checked by me: builds without errors; not started.
   Result:

a5) Main monitor in one step (0.5.11 – 0.5.11.2)
   - Where: tab "Start", "Verschiebbares Fenster" and "Virtuelle Anzeige als Hauptmonitor" on.
   - Do: start the area; watch the screens; look into the log.
   - Expected: the screen flickers once; while it is set up the frame stays on the real monitor (not on the virtual display); the virtual display runs at the refresh rate of the monitor the window lies on at Start (title bar e.g. "· 100 Hz" on the side monitor, "· 120 Hz" on the main monitor); the movable window shows the picture of the virtual display (not only its frame) and stays where it appeared; the virtual display is main monitor; in the log "connected as primary monitor in one step (variant …)"; no "switching it off again". If it still flickers twice: the log lines "Main monitor in one step …" tell why.
   - Checked by me: builds without errors; not started.
   Result:

a4) Game cannot choose another resolution (0.5.10)
   - Where: tab "Start", area e.g. 1600 × 900; Borderlands in exclusive full screen.
   - Do: start the area (the driver is reloaded once); open the game's video settings and look at the resolution list.
   - Expected: the game offers only 1600 × 900 (or keeps it); picture, mouse and window place stay right; in the log no "still offers other sizes" warning.
   - Checked by me: builds without errors; not started.
   Result:
