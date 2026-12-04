# Tests

a) Setup, virtual display, stuck driver (0.2.0, 0.2.1, 0.2.3, 0.2.7, 0.2.8, 0.3.0, 0.3.1)
   - Where: start `publish\ds.FullscreenBend.exe`, tab "Start", Start/Stop (▶) in the footer.
   - Do: Side "links", ▶; look in the Windows display settings; in Citrix choose "Benutzerdefiniertes Layout" 2 + 3. Then side "rechts" and Apply, look again, in Citrix choose 1 + 3. Change the share several times; Exit.
   - Expected: With "links" the virtual display sits left of monitor 2, with "rechts" right of monitor 1, both aligned at the top; the monitor picture in the tab shows the same position. Citrix accepts the combination. No administrator prompt when changing. If the driver does not come back: footer "Treiber hängt …", ↻ in "Einstellungen" → "Treiber" restarts it (prompt only on click). After Exit the display is gone.
   - Checked by me: builds without errors; monitor picture shows the virtual display left of 2. Connecting on the side not live.
   Result:

b) Mirror picture, mouse switch with focus (0.1.0, 0.2.0, 0.2.7, 0.2.9, 0.3.1)
   - Where: program runs; Citrix in full screen on the virtual display (monitor 3).
   - Do: Click a local window, then move the mouse over the area. Click into the area, type in Citrix, move the mouse into the local part, to the right edge of the 4K monitor and to the left monitor. Push a local window partly over the area and, with Citrix focused, move the mouse over that spot. Alt+Tab to a local program. Move Citrix to monitor 1/2, then close it.
   - Expected: Without Citrix focus the pointer stays normal over the area (no jump). The first click into the area gives Citrix the focus and lands at the right spot; after that the mouse switches seamlessly, picture sharp and smooth, pointer visible in the picture. Over another window in the area the pointer does not jump. After Alt+Tab the pointer comes back on the next move. Moving or closing Citrix leaves area, frame and border in place.
   - Checked by me: builds without errors; not live.
   Result:

c) Glass design, footer, Start/Stop, Apply/Reset, window size and position, state pill, settings cards (0.2.0–0.3.5, 0.3.7)
   - Where: main window "ds.FullscreenBend".
   - Do: Start the program; switch through all three tabs. Side "rechts", share 60 %, in "Einstellungen" frame "Leuchtend" – then Reset (↺); same again and Apply (✓) – also with the area running. Drag the window larger and move it. Exit and restart (look at the tab "Start" right after the start). Move the window onto a second monitor, exit, disconnect that monitor (or change the layout), start again. ▶, ■, ▶; hover over all footer buttons. ▶ and watch the state pill while the area is set up; ▶ again and press ■ during the setup.
   - Expected: Translucent, blurred window with rounded corners, no version in the title bar. Tab change: the orange pill slides to the new tab, the content slides in. Footer: Exit (⏻) left, only red on hover; right Reset, Apply, divider, Start/Stop (▶ ↔ ■), each with tooltip. Changes only take effect with Apply; Apply and Reset are only active with changes and greyed out again right after Reset or Apply – also while the area runs with a window title. First tab is called "Start" ("Main" in English) and shows its content right after the start. Size and position stay after restart; if the window would be off screen, it opens centred on the main monitor. Settings show the cards "Aussehen" (colours, language) and "Verhalten" (close minimizes, frame, Explorer). State pill right: "Wird aufgebaut …" during setup, "AKTIV" in green with a running heartbeat line only once the area runs, or "Gestoppt"; ■ during setup switches pill and button to "Gestoppt" / ▶ at once. Size and values stay after restart.
   - Checked by me: builds without errors, starts without error in the log; not looked at (no screenshot), glass effect unchecked.
   Result:

d) Full height, Explorer load, area on top (0.2.2–0.2.6, 0.3.1, 0.3.4, 0.3.6)
   - Where: tab "Start", switch "Volle Höhe".
   - Do: Switch off, ▶; then switch on + Apply, off + Apply, on + Apply; keep Task Manager open, work for a minute, press the Windows key. With "Volle Höhe" off: drag a local window over the area, then click into the area. With it on: click a local window, then into the area.
   - Expected: Every Apply rebuilds the area (greyed out with busy animation), the app adapts to the new height; Explorer stays calm. Off: area ends above the taskbar. A local window can cover the area; a click into the area gives the app the focus and brings the area to the front. Space stays reserved (maximized windows leave it free). On: area full height over the taskbar only while the app has the focus – with a local window focused the taskbar is in front and reachable; after the Windows key (app focused) the area comes back to the front within a second. After a click on the taskbar it may stay in front; the next click into the area puts the area above it again.
   - Checked by me: compiles without errors; not live.
   Result:

e) Window by title, title dialog, found window (0.2.2, 0.2.5, 0.3.1, 0.3.2, 0.3.3, 0.3.6)
   - Where: tab "Start" → "App"; PowerShell.
   - Do: Click into the field "Fenstertitel", type "editor" right away, use ↓ and Enter; open again, click an entry; open again, Esc. Enter a title with no open window; then open the window. ✕ next to the field. With the program running `publish\ds.FullscreenBend.exe -window "adz*" -size 70`; exit and run the same command again.
   - Expected: The dialog in the glass design opens with the cursor in the input; the list filters while typing and highlights the match in orange; "Kein offenes Fenster passt." when nothing matches. Enter takes the entry chosen with ↓ (else the input), a click takes the title, Esc changes nothing. After Apply the window sits on the virtual display. Without a matching window a yellow warning below the field; within 2 s after the window opens it changes to grey "✓ Gefunden: „<title>“" with the full title of the found window (also as tooltip), and back to the warning when it closes. The command sets 70 % and fetches the first matching window.
   - Checked by me: builds without errors; dialog not looked at, not live.
   Result:

f) Dragging the border, busy animation (0.2.2, 0.2.6, 0.3.1, 0.3.3, 0.3.4)
   - Where: inner edge of the virtual area; Citrix in full screen on the virtual display, "Explorer neu starten" on, window title set.
   - Do: Drag the grip, let go; right after try to drag again; repeat quickly several times. Then ▶ from stopped.
   - Expected: While dragging a preview with "percent · width × height". After letting go the old area stays visible, the new one is greyed out with spinner, share, resolution and the current step; the grip cannot be dragged meanwhile. The animation stays until Explorer has restarted, then the area appears with the new share; Citrix is fetched afterwards (footer shows the step, e.g. "Warte auf Fenster …") – the animation never waits for it. The area never disappears completely; if a width fails, the old one comes back.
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
   - Expected: Saved and loaded files show as a list (most recent first, name without extension, path on hover). A click restores side, share, full height and window title and applies them at once. Double click starts the program with the file. The bin asks in the program design; "Löschen" removes the entry and deletes the file, "Abbrechen" changes nothing.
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
   - Do: Switch on + Apply, ▶; drag the border; flip "Volle Höhe" + Apply; then switch off + Apply and drag the border again.
   - Expected: With on, after ▶ and every size change footer "Explorer wird neu gestartet …", taskbar briefly gone and back. With off no restart.
   - Checked by me: builds without errors; not live.
   Result:

k) Close, notification area, Exit (0.3.0, 0.3.1, 0.3.3, 0.3.6)
   - Where: ✕ in the title bar; icon in the notification area next to the clock; ⏻ bottom left.
   - Do: ▶, then ✕; right click the icon, look at the menu, "Stop"/"Start", a configuration; double click the icon; in "Einstellungen" "Schließen (✕) minimiert" off + Apply, ✕; restart, hover over ⏻, ⏻ while stopped; ▶, then ⏻, "Abbrechen", Ctrl+Alt+F12, "Beenden".
   - Expected: With on the window disappears, the area keeps running, the icon stays. Menu: state, "Öffnen", "Start"/"Stop", "Konfiguration laden" with the files, "Beenden" – all work. Double click brings the window back. With off ✕ exits. ⏻ turns filled red with a white icon on hover. Stopped: ⏻ exits at once. Running or being set up: ⏻, tray "Beenden" and Ctrl+Alt+F12 first ask; "Abbrechen" keeps everything, confirming exits with the virtual display; the icon disappears.
   - Checked by me: builds without errors; not live.
   Result:

l) Flat icon in the accent colour (0.3.0, 0.3.3, 0.3.4)
   - Where: title bar, taskbar, notification area, info dialog, Explorer (`publish\ds.FullscreenBend.exe`).
   - Do: Start the program, look at the icons; choose another accent colour (test p).
   - Expected: Title bar, taskbar, notification area and info dialog show the flat icon (tile, white monitor, mirrored area as full accent area, rest light; no gloss, no arrow) in the accent colour, sharp also small; they follow the colour at once. The .exe in Explorer shows the same icon in orange.
   - Checked by me: .exe icon rendered and looked at in all sizes (16–256 px); program icons not looked at.
   Result:

m) Frame around the area (0.3.0, 0.3.1)
   - Where: tab "Einstellungen" → "Rahmen"; 4K monitor.
   - Do: ▶; "Dünn", "Leuchtend", "Aus" one after the other, each with Apply; click into the area.
   - Expected: Thin: blue 2 px line around the area; Glowing: turquoise edge glowing inwards; Off: no frame – takes effect with Apply. Clicks go through the frame.
   - Checked by me: builds without errors; not live.
   Result:

n) Tab "Log" (0.3.1, 0.3.2, 0.3.3, 0.3.5, 0.3.6)
   - Where: tab "Log"; folder with log.txt.
   - Do: ▶, drag the border; switch the chips Details/Info/Warnung/Fehler on and off; click into the search and type "Explorer", then delete the text and click into the list, an empty spot and another tab (also Esc); make the window narrow; copy (⧉) and paste into an editor; clear (eraser), first "Abbrechen", then again and confirm; "Log-Dateien".
   - Expected: Lines: time grey, [LEVEL] coloured (Verbose grey, Info green, Warning yellow, Error red), text normal, numbers green and quoted names light blue. Long lines wrap, the continuation indented under the text, enough space between the lines. New lines appear at once. Clicking into the search: the chips step aside, the field zooms open to the free width, the cursor sits right after the text; a click outside, a tab change or Esc takes the focus away, an empty field shrinks back and the chips return. Chips show their counts and filter at once; Details is off at first. Copy takes the shown lines, clear asks first, then empties view and log.txt, "Log-Dateien" opens the folder.
   - Checked by me: screenshots of wrapped lines, open search field and cursor position; filters, copy, clear not live.
   Result:

o) Info dialog, changelog, logo animation (0.3.1, 0.3.3, 0.3.6, 0.3.8)
   - Where: title bar: logo and "ds.FullscreenBend".
   - Do: Click the logo, look at the dialog, "Changelog", scroll, Esc; Esc; hover over the logo; click the name; start the program; hide it with ✕ and open it from the notification area; open the info and hover over its large logo.
   - Expected: Info in the glass design: icon in the accent colour, name, "Version 0.3.3-alpha", short description, © determ sense, driver, paths of settings and log, button "Changelog". Changelog: versions as headings in the accent colour, tags FIX red, CHANGE yellow, NEW green; newest version on top (now in English). On hover the logo grows and wiggles shortly; the name is not clickable (no hand cursor, no dialog). On start, on opening from the notification area and on opening the info dialog the logo grows and wiggles once; the large logo in the info dialog also wiggles on mouse-over.
   - Checked by me: builds without errors; dialogs not looked at.
   Result:

p) Accent and base colour (0.3.3)
   - Where: tab "Einstellungen" → "Allgemein" → "Akzentfarbe", "Grundfarbe".
   - Do: Click several accent swatches and base tiles; Reset; again and Apply; restart.
   - Expected: Default orange and graphite. Each click changes the whole window at once (buttons, tab pill, monitor picture, icon), the name appears next to the swatches; Reset brings back the applied colours, Apply keeps them, they stay after restart.
   - Checked by me: builds without errors; not looked at.
   Result:

q) Drag windows into the virtual area (0.3.3, 0.3.6)
   - Where: area running; a local window, e.g. Notepad.
   - Do: Drag the window by its title bar over the mirrored area without and then with Ctrl held; in "Einstellungen" → "Verhalten" switch on "Fenster automatisch in den Bereich ziehen", Apply, drag again without Ctrl.
   - Expected: Default off: without Ctrl the window stays on the local monitor. With Ctrl (or with the setting on) as soon as the mouse enters the area while dragging, it jumps into the virtual display and the window follows; after letting go the window sits on the virtual display and is visible in the area.
   - Checked by me: builds without errors; not live.
   Result:

r) Monitor picture legend (0.3.6)
   - Where: tab "Start", under the monitor picture.
   - Do: Look at the legend with "Volle Höhe" on and off.
   - Expected: Only "eingeblendeter Bereich" and "virtuelle Anzeige"; no "Taskleiste".
   - Checked by me: compiles without errors; not looked at.
   Result:
