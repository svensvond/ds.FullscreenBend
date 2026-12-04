# Tests

a) Setup, virtual display, stuck driver (0.2.0, 0.2.1, 0.2.3, 0.2.7, 0.2.8, 0.3.0, 0.3.1, 0.3.9.8)
   - Where: start `publish\ds.FullscreenBend.exe`, tab "Start", Start/Stop (▶) in the footer.
   - Do: Side "links", ▶; look in the Windows display settings; in Citrix choose "Benutzerdefiniertes Layout" 2 + 3. Then side "rechts" and Apply, look again, in Citrix choose 1 + 3. Change the share several times; Exit.
   - Expected: With "links" the virtual display sits left of monitor 2, with "rechts" right of monitor 1, both aligned at the top; the monitor picture in the tab shows the same position. Citrix accepts the combination. No administrator prompt when changing. If the driver does not come back: a warning "Treiber reagiert nicht" (yellow stripe on top, yellow "!", text: only the driver of the virtual display is restarted) asks at once; "Treiber neu starten" restarts it (administrator prompt), "Später" leaves the footer hint "Treiber hängt …" and ↻ in "Einstellungen" → "Treiber". After Exit the display is gone.
   - Checked by me: builds without errors; monitor picture shows the virtual display left of 2. Connecting on the side not live.
   Result:

b) Mirror picture, mouse switch with focus (0.1.0, 0.2.0, 0.2.7, 0.2.9, 0.3.1, 0.3.9)
   - Where: program runs; Citrix in full screen on the virtual display (monitor 3).
   - Do: In the tab "Log" switch on "Details". Click a local window, then move the mouse over the area. Click into the area (repeat a few times, also with another app than Citrix), type in Citrix, move the mouse into the local part, to the right edge of the 4K monitor and to the left monitor. Push a local window partly over the area and, with Citrix focused, move the mouse over that spot. Alt+Tab to a local program. Move Citrix to monitor 1/2, then close it.
   - Expected: Without Citrix focus the pointer stays normal over the area (no jump). The first click into the area gives the app the focus at once and lands at the right spot, also when the mouse moves a little while clicking and also later on (several times: click a local window, then into the area); the cursor never jumps to the edge of the area; after that the mouse switches seamlessly, picture sharp and smooth, pointer visible in the picture. Over another window in the area the pointer does not jump. After Alt+Tab the pointer comes back on the next move. Moving or closing Citrix leaves area, frame and border in place.
   - Checked by me: builds without errors; not live.
   Result:

c) Glass design, footer, Start/Stop, Apply/Reset, window size and position, state pill, settings cards (0.2.0–0.3.5, 0.3.7)
   - Where: main window "ds.FullscreenBend".
   - Do: Start the program; switch through all three tabs. Side "rechts", share 60 %, in "Einstellungen" frame "Leuchtend" – then Reset (↺); same again and Apply (✓) – also with the area running. Drag the window larger and move it. Exit and restart (look at the tab "Start" right after the start). Move the window onto a second monitor, exit, disconnect that monitor (or change the layout), start again. ▶, ■, ▶; hover over all footer buttons. ▶ and watch the state pill while the area is set up; ▶ again and press ■ during the setup.
   - Expected: Translucent, blurred window with rounded corners, no version in the title bar. Tab change: the orange pill slides to the new tab, the content slides in. Footer: Exit (⏻) left, only red on hover; right Reset, Apply, divider, Start/Stop (▶ ↔ ■), each with tooltip. Changes only take effect with Apply; Apply and Reset are only active with changes and greyed out again right after Reset or Apply – also while the area runs with a window title. First tab is called "Start" ("Main" in English) and shows its content right after the start. Size and position stay after restart; if the window would be off screen, it opens centred on the main monitor. Settings show the cards "Aussehen" (colours, language) and "Verhalten" (close minimizes, frame, Explorer). State pill right: "Wird aufgebaut …" during setup, "AKTIV" in green with a running heartbeat line only once the area runs, or "Gestoppt"; ■ during setup switches pill and button to "Gestoppt" / ▶ at once. Size and values stay after restart.
   - Checked by me: builds without errors, starts without error in the log; not looked at (no screenshot), glass effect unchecked.
   Result:

d) Area height, Explorer load, area in front (0.2.2–0.2.6, 0.3.1, 0.3.4, 0.3.6, 0.3.9.9)
   - Where: tab "Start" (no switch "Volle Höhe" any more).
   - Do: ▶; keep Task Manager open, work for a minute, press the Windows key; drag a local window over the area, then click into the area; maximize a local window on the 4K monitor; minimize and maximize the app.
   - Expected: The area always ends above the taskbar, the taskbar stays reachable. Explorer stays calm. A local window can cover the area; a click into the area gives the app the focus and brings the area to the front. A maximized local window fills the whole 4K monitor (also behind the area). Minimizing and maximizing the app does not make the area jump.
   - Checked by me: compiles and starts without errors; not live.
   Result:

e) Window by title, title dialog, found window, send button (0.2.2, 0.2.5, 0.3.1, 0.3.2, 0.3.3, 0.3.6, 0.3.9.1)
   - Where: tab "Start" → "App"; PowerShell.
   - Do: Click into the field "Fenstertitel", type "editor" right away, use ↓ and Enter; open again, click an entry; open again, Esc. Enter a title with no open window; then open the window. ✕ next to the field. With the area running move the app off the virtual display, then click the send arrow next to the field; stop the area and hover over it. With the program running `publish\ds.FullscreenBend.exe -window "adz*" -size 70`; exit and run the same command again.
   - Expected: The dialog in the glass design opens with the cursor in the input; the list filters while typing and highlights the match in orange; "Kein offenes Fenster passt." when nothing matches. Enter takes the entry chosen with ↓ (else the input), a click takes the title, Esc changes nothing. After Apply the window sits on the virtual display. Without a matching window a yellow warning below the field; within 2 s after the window opens it changes to grey "✓ Gefunden: „<title>“" with the full title of the found window (also as tooltip), and back to the warning when it closes. The send arrow puts the found window onto the virtual display again; it is greyed out while the area is stopped or no window is found, its tooltip names the window. The command sets 70 % and fetches the first matching window.
   - Checked by me: builds without errors; dialog not looked at, not live.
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

m) Frame around the area (0.3.0, 0.3.1)
   - Where: tab "Einstellungen" → "Rahmen"; 4K monitor.
   - Do: ▶; "Dünn", "Leuchtend", "Aus" one after the other, each with Apply; click into the area.
   - Expected: Thin: blue 2 px line around the area; Glowing: turquoise edge glowing inwards; Off: no frame – takes effect with Apply. Clicks go through the frame.
   - Checked by me: builds without errors; not live.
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

q) Drag windows into and out of the area (0.3.3, 0.3.6, 0.3.9.17)
   - Where: area running; a local window, e.g. Notepad; "Einstellungen" → "Verhalten" → "Fenster in den Bereich ziehen" (Aus / Mit Strg / Automatisch).
   - Do: "Mit Strg": drag the window over the area and let go – without Ctrl, then with Ctrl. "Automatisch" + Apply: again without Ctrl. "Aus" + Apply: again with Ctrl. Then drag a window inside the area over the edge of the area onto the 4K monitor; also resize a window in the area at its border up to the edge.
   - Expected: Also with the main window of the program and without Ctrl: dragging it over the edge of the area shows no snap preview (no blurred surface). While dragging the cursor stays on the 4K monitor; no snap at any time (no bar, no outline, no "Andockhilfe" afterwards). While letting go would move the window in (Ctrl held, or "Automatisch"), and while a window in the area comes close to its edge with Ctrl held (or "Automatisch"), the window has an accent frame with glow that follows it; it appears and disappears as Ctrl is pressed or released. Dragging out without Ctrl ("Mit Strg") or with "Aus": the window stops at the edge of the area; pressing Ctrl there lets it go on. "Mit Strg" (default): without Ctrl the window stays where dropped, with Ctrl it lands on the virtual display at the matching spot without jumping back to where the drag began first and without the snap helper. "Automatisch": lands there without Ctrl. "Aus": never moves. Dragging out: as soon as the window touches the edge of the virtual display it changes over to the 4K monitor at the same spot (nothing of it appears on the monitor next to the virtual display) and follows the mouse until letting go – it never goes back to its old place on the virtual display, also not with the program's own window; letting go over the area again follows the setting. Resizing at the edge does not move the window out. Moving the pointer out over the inner edge (towards the border) and pressing right away never moves the border; the share stays.
   - Checked by me: compiles and starts without errors; the log showed the cause (cancelling put window and pointer back); not live; maximized windows and resizing are left out of the change-over; whether Windows snaps on the 4K monitor while the drag goes on is untested.
   Result:

r) Dark background on the virtual display (0.3.9.13)
   - Where: tab "Start", area stopped; the virtual display had a wallpaper before.
   - Do: Start the area (▶) and look at the area around the app; look at the other monitors. Drag a window into the area, click into the dark part. Stop with ■; start again and exit the program from the tray.
   - Expected: Around the app the area is plain dark (no picture); 4K monitor and left monitor keep their wallpaper. Windows dragged onto the virtual display lie above the dark surface; a click into the dark part does not bring anything to the front. After stopping and exiting nothing of it stays on any monitor.
   - Checked by me: compiles and starts without errors; not live (whether the surface stays behind all windows also after an Explorer restart is untested).
   Result:

s) Feedback when pressing a button (0.3.9.16)
   - Where: main window (tabs, footer icons, Apply/Reset, chips), dialogs (info, questions), tray menu.
   - Do: Press and hold buttons for a moment, then let go; also press and move the mouse away before letting go.
   - Expected: Each button sinks in a little and a short accent ring lights up while pressed; on letting go or leaving it springs back and the ring fades. Nothing else changes (sizes, layout, colours).
   - Checked by me: compiles and starts without errors; not live.
   Result:
