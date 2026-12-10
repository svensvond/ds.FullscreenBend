# Changelog

## 0.5.15-alpha

### CHANGE

1. CHANGE New switch "Monitor komplett ausschalten" (Settings → "Treiber", off by default = as before): after Stop the virtual display is completely gone from Windows (its driver is switched off), Start switches it on again. Switching it on first explains that two Windows tasks with administrator rights are set up (one administrator prompt); they only switch this device and only you may start them. Switching it off removes them again.

## 0.5.14.1-alpha

### FIX

1. FIX Movable window with a fixed size ("Fenstergröße" e.g. 1920 × 1080) could not be maximized and had no button "Maximieren": now the button is always there; maximizing switches "Fenstergröße" to "frei" and the virtual display takes the monitor size.

## 0.5.14-alpha

### FIX

1. FIX Double-click on the title of the movable window enlarged only the frame, the picture kept its old size: now the window is maximized properly – it fills the monitor (taskbar left free) and the virtual display takes the new size; double-click again goes back to the size before.

### NEW

1. NEW Button "Maximieren" in the title bar of the movable window (between "–" and "×"), with the usual square symbol; while maximized it shows two squares and restores. Not shown with a fixed size.

## 0.5.13.2-alpha

### FIX

1. FIX „Maus freigeben“ did nothing: Ctrl+Alt+F10 is taken by another program on this PC; the hotkey is now Ctrl+Alt+F9 (also under Settings → Hotkeys).
2. FIX Game window shifted down in the movable window: a window maximized at the wrong place (47 px too low) counted as placed; now every edge of the virtual display must be covered, otherwise the window is placed again (at most three times).

## 0.5.13.1-alpha

### FIX

1. FIX Mouse leaving a game at the left edge came back in at the right edge (and ran in circles at the edges): while a game holds the mouse in the virtual display, the program no longer pushes it out at the edge – it stays in the game; Ctrl+Alt+F10 „Maus freigeben“ lets it out. The log says once when a game holds the mouse.

## 0.5.13.0-alpha

### CHANGE

1. CHANGE Changing a setting while the area runs (size, "Auflösung folgt der Anwendung", "Ultra Low Latency", main monitor …) now does exactly what Stop and a fresh Start do: everything is put back, then set up again and the app caught like at the first Start. Before, a separate path broke apps often.
2. CHANGE Tab "Main" without scroll bar: "Auflösung folgt der Anwendung" and "Ultra Low Latency" lie under "Erweitert" (folded it says which one is on); the start area is one compact row – state dot, state and values, and a pill button "▶ Start" / "■ Stop" on the right.

### NEW

1. NEW Hotkey Ctrl+Alt+F10 „Maus freigeben“: puts the mouse just beside the area on the real monitor, also while a game holds it (the desktop gets the focus; a click into the window gives it back to the game). Shown under Settings → Hotkeys.

## 0.5.12.1-alpha

### FIX

1. FIX Program ended right after the start (0.5.12.0): the new error logging was switched on too late; now it comes first.

## 0.5.12.0-alpha

### FIX

1. FIX Program ended without a word in the log (07.12., Borderlands in the movable window): errors outside the main window are now written into the log before the program ends.

### NEW

1. NEW "Auflösung folgt der Anwendung" (tab "Start", only with "Verschiebbares Fenster", off by default): off – the virtual display offers only the window size, a full-screen game cannot choose another resolution; on – the game chooses its resolution and the movable window takes that size (made smaller if it does not fit on the monitor), without reloading the driver.
2. NEW "Ultra Low Latency" (tab "Start", off by default): the picture goes to the monitor at once without waiting for its next refresh – up to one refresh less delay, tears possible. The log says whether Windows allows it and how the picture is shown ("Composed" = Windows waits anyway, "Overlay"/"None" = straight to the monitor).

## 0.5.11.4-alpha

### FIX

1. FIX Movable window jumped mostly onto the virtual display after resizing with "Virtuelle Anzeige als Hauptmonitor": the place was worked out while Windows still reported the old monitor list; the program now waits for the new one.

## 0.5.11.3-alpha

### FIX

1. FIX Resizing the movable window threw the app out: a new size reloads the driver, and Windows moves the windows of the virtual display to the main monitor meanwhile. The program now remembers the windows in the area and brings exactly these back onto the new virtual display (before, it searched by name and did not find the game again). The log says where each window was and whether it still exists. A game in exclusive full screen may still not survive the change.

## 0.5.11.2-alpha

### FIX

1. FIX Movable window lay on the virtual display while it was set up (0.5.11.1, main monitor in one step): the frame and the busy display now move along with the monitors.
2. FIX Main monitor in one step: Windows chooses the refresh rate of the virtual display itself there; the driver now offers only the refresh rate of the monitor the window lies on, so Windows always takes that one.

## 0.5.11.1-alpha

### FIX

1. FIX Main monitor in one step was refused by Windows (0.5.11, still two flickers): the program now checks several variants first and uses the first one Windows accepts; the log names it (or that every variant was refused).

## 0.5.11.0-alpha

### FIX

1. FIX Movable window showed only its frame and the main monitor was not switched (0.5.10): after reloading the driver Windows creates the virtual display anew, sometimes under a new name; the program used the old one and switched the new one off as an unknown monitor. It now waits until the reload is done, and a virtual display is never switched off.

### CHANGE

1. CHANGE "Virtuelle Anzeige als Hauptmonitor": the virtual display is switched on and made main monitor in one step – the screen flickers once instead of twice. If Windows refuses that, the two steps as before (note in the log).

## 0.5.10.0-alpha

### FIX

1. FIX Game in exclusive full screen with a higher resolution than the virtual display: while the area runs, the virtual display offers only its own resolution, so the game can no longer switch to another one and break picture, mouse and window places. (Games list just this one resolution in their settings.)

### CHANGE

1. CHANGE Delay measurement removed: it showed only the program's own part (below 1 ms) and said little. The title bar of the movable window keeps the refresh rate ("… · 144 Hz"); the once-a-minute delay line in the log is gone.

## 0.5.9.0-alpha

### CHANGE

1. CHANGE Picture closer to real time: the virtual display runs with the refresh rate of the real monitor the area lies on (e.g. 144 Hz instead of 60) – new pictures more often, games no longer held to 60 frames; at most one picture waits on the way to the screen. The delay is measured: the title bar of the movable window shows refresh rate and delay ("… · 144 Hz · 8 ms"), the log the average and maximum once a minute. If the driver does not offer the refresh rate, its own is used (warning in the log).

## 0.5.8.3-alpha

### FIX

1. FIX "Virtuelle Anzeige als Hauptmonitor": Windows no longer brings back the old main monitor while the area runs (e.g. when a game leaves its full screen) – the switched layout is now also saved in the Windows monitor settings, and if the old main monitor comes back anyway the program switches again within seconds. At Stop the old layout is saved back as before.

## 0.5.8.2-alpha

### FIX

1. FIX Alt+Tab out of a full-screen game in the movable window: the game no longer comes back at once and jumps onto another monitor. It stays minimized while another program has the focus and comes back on the virtual display with a click into the movable window. A window minimized with its own button still comes back at once.

## 0.5.8.1-alpha

### FIX

1. FIX Movable window jumped into the corner of the screen with "Virtuelle Anzeige als Hauptmonitor": it now stays where it appears (or where it was let go during the setup). The screen still flickers twice (connecting the virtual display and the main monitor switch).

## 0.5.8.0-alpha

### FIX

1. FIX Monitor picture: instead of numbers that did not match the Windows numbering, each monitor shows its name (e.g. "U32G4U", "E24q-30"), the virtual display "Virtuell"; the name is made smaller on small monitors.

## 0.5.7.0-alpha

### FIX

1. FIX Monitor switched off in Windows turned on again, and "Virtuelle Anzeige als Hauptmonitor" did not work (Windows refused the switch). Before Start the program now remembers the monitor setup (which monitors are on, their places, the main monitor); while the area runs only these monitors and the virtual display stay on, and at Stop exactly that setup comes back – also at the next start if the program did not end normally. The main monitor switch uses the newer Windows display functions.

## 0.5.6.0-alpha

### CHANGE

1. CHANGE Message "Neueste Version installiert": no full stop after the bracket, and it names the newest version on GitHub – "Neueste Version installiert (0.5.6.0) – online: 0.5.3.0"; the info dialog shows the same next to the version ("Neueste Version – online: 0.5.3.0").

### NEW

1. NEW README: section "Overview" with pictures of the program (area at the side, movable window, settings, log), each with a short description.

## 0.5.5.0-alpha

### FIX

1. FIX Log always in English: status messages are written into the log in English, whatever language the program shows (on screen they stay in the chosen language).
2. FIX Game window jumping back and forth: a window that puts itself back on its monitor again and again (a game in full screen) is pulled back at most three times a minute; then it stays outside, with a warning in the log and the message "„<App>“ springt immer wieder zurück – im Spiel auf Fenster oder randloses Fenster stellen". "Moved" is only reported when the window really stays.

### CHANGE

1. CHANGE Movable window: while it is set up (busy animation after Start or a new size) it already shows its frame with the title bar and can be dragged; the place where it is let go is kept.

### NEW

1. NEW Option "Virtuelle Anzeige als Hauptmonitor" on "Start" (below "Verschiebbares Fenster"): while the area runs the virtual display is the Windows main monitor, so games in full screen open on it by themselves; at Stop the old main monitor comes back. The main taskbar is hidden meanwhile (start menu via the Windows key). Acts at once and is saved with the setup (.fb).

## 0.5.4.0-alpha

### CHANGE

1. CHANGE Version in the footer bar: lights up softly in the accent colour under the mouse; a click looks for updates at once – if there is a newer version the update dialog asks at once whether to install it, otherwise the message "Neueste Version installiert". The info opens on the logo.
2. CHANGE "Updates prüfen" in the info dialog: a newer version closes the info and asks at once whether to install it.
3. CHANGE Messages: they fall in from the top below the tabs (no longer covering "Log"), spring back briefly and leave upwards; a round symbol before the text shows the kind – "i" hint (accent colour), "✓" done (green), "!" warning or error (yellow).

## 0.5.3.1-alpha

### FIX

1. FIX Release text on GitHub: it lists the changes of every version since the previous release, not only those of its own version (versions never released, such as 0.5.0–0.5.2 in release 0.5.3, were missing – also in the update dialog).

## 0.5.3.0-alpha

### CHANGE

1. CHANGE Info dialog: the button "Jetzt prüfen" is called "Updates prüfen" ("Check updates").

## 0.5.2.0-alpha

### CHANGE

1. CHANGE "Jetzt prüfen" is in the info dialog (click on the logo or the version) instead of the settings: next to "Changelog"; the result shows next to the version – "Neueste Version" or "Update <version>", a click on it opens the update dialog.

## 0.5.1.0-alpha

### NEW

1. NEW Button "Jetzt prüfen" next to "Nach Updates suchen" (Einstellungen → Verhalten): looks for a newer version at once, also with the switch off; toast "Neueste Version installiert" or the hint "Update <version>" in the footer bar.

## 0.5.0.0-alpha

### NEW

1. NEW Update from inside the program: at start and once a day the program looks on GitHub for a newer version (pre-releases included). If there is one, "Update <version>" appears in the footer bar next to the version, with a toast. A click shows the changes; "Jetzt aktualisieren" downloads the new version, checks it, stops the area, replaces the program files and starts again – settings, log and driver stay. Switch "Nach Updates suchen" in the settings (default on).

## 0.4.14.0-alpha

### FIX

1. FIX Target pattern also matches the program name: "notepad*" now finds Notepad (notepad.exe) and Notepad++ (notepad++.exe), in the dialog "Fenster oder Programm wählen" and when moving automatically, as well as the window title.
2. FIX Movable window: the title bar reads "FullscreenBend: 1920 × 1080 (Notepad++)" – in brackets the app that really runs on the virtual display, not the target or pattern; nothing in brackets when none runs.
3. FIX Moving the window in the monitor picture while the area is stopped takes effect at once, no "Verwerfen"/"OK".

### CHANGE

1. CHANGE Everything on "Start" acts at once: monitor picture (side, monitor, share, window place and size), "Verschiebbares Fenster", window size, target and "Automatisch verschieben" are saved at once and, while the area runs, applied to it (a new side, share or size restarts the area as "OK" did). The bar with "Verwerfen"/"OK" is only for "Einstellungen".

## 0.4.13.1-alpha

### FIX

1. FIX "Ziel" shows the window that runs in the area: if a window runs on the virtual display that does not match the target (e.g. chosen before the target was changed), "Ziel" shows it with "– im Bereich", "Herauslösen" takes it out, "Jetzt verschieben" is off.
2. FIX Dragging the movable window in the monitor picture while the area runs no longer brings up the bar "Verwerfen"/"OK"; the new place is saved when letting go.

## 0.4.13.0-alpha

### FIX

1. FIX Movable window no longer lands on the virtual display: letting it go over its own picture used to move it onto the virtual display, where it mirrored itself again and again and caught the mouse. The program never moves its own windows into the area any more; while the window is dragged the pointer is never sent onto the virtual display; and if it lands there anyway, it is put back onto its last place on a real monitor at once.
2. FIX Settings: no empty band at the bottom any more – the cards reach down to the footer bar; the room for the floating "Verwerfen"/"OK" is at the end of the scrolled content.

### CHANGE

1. CHANGE Ctrl+Alt+F12 exits at once without the question "Beenden?" – also when that question is already open (emergency exit, e.g. when the mouse is caught).
2. CHANGE Settings: the switch "Rahmen" is in the card "Aussehen".

## 0.4.12.0-alpha

### CHANGE

1. CHANGE Frame: the setting "Rahmen" is a switch on/off; on = thin accent line round the area. "Glas-Griff" is gone; a saved "Glas-Griff" becomes on. The edge with its capsule stays in every case.
2. CHANGE Missing driver: only the card "Treiber erforderlich" is shown, in the place of the ring; the ring comes back once the driver is installed. The card no longer covers the card "Ziel".

### NEW

1. NEW Own license: ds.FullscreenBend is under the PolyForm Noncommercial License 1.0.0 (Copyright 2026 Deep Subsystem) – free for private and non-profit use, no selling, no paid passing on, no paid services. "LICENSE.txt" lies next to the program, the info dialog names it with a link, the README too.

## 0.4.11.0-alpha

### CHANGE

1. CHANGE System bar: the start/stop button is now a large ring with the power symbol (88 px), the state in bold below it and the values under that. Stopped: grey ring, under the mouse orange; setting up: an orange line runs round the ring; running: green ring and symbol with a softly pulsing green glow; without driver red. The setting "Startknopf" (Taste / Leuchtscheibe) is gone.
2. CHANGE Footer: the bar with Exit, Reset and Apply is gone. "Beenden" is at the far left of the footer bar before the version. While something has changed, a capsule floats at the bottom centre with "Änderungen nicht übernommen", "Verwerfen" and "OK" – in the settings and on "Start".
3. CHANGE No "Bereit" message at program start any more; only "Treiber fehlt" still appears when the driver is missing.

### NEW

1. NEW Info: "© 2026 Deep Subsystem" at the bottom left of the info dialog.

## 0.4.10.0-alpha

### FIX

1. FIX Driver license is shipped: the program folder now has "driver\LICENSE.txt" with the MIT license text and copyright notice of the Virtual Display Driver, as its license requires.

### CHANGE

1. CHANGE System bar: new start/stop button in two looks, chosen in the settings (card "Aussehen", "Startknopf"): "Taste" – a rounded key on a dark base, running green and pressed in – or "Leuchtscheibe" – a domed disc, running green. Beside it the state in bold and the values below. While setting up a line runs round the button; while running it glows softly green and pulses slowly.
2. CHANGE System bar: stopped it shows only "Gestoppt" – no mode and no share beside it, also not at the edge of the monitor.
3. CHANGE Footer bar: on the left only the version as plain text ("v0.4.10.0 alpha", click → info), on the right the company mark with "Deep Subsystem"; program name and last message are gone from it.
4. CHANGE "Bereich" instead of "Streifen": the word "Streifen" no longer appears in the program.

### NEW

1. NEW Toasts: every message fades in at the top centre of the window for a few seconds and fades out again.

## 0.4.9.0-alpha

### CHANGE

1. CHANGE Header: only the program icon, the name and the window buttons; the state and the version have left it (the version is now in the footer bar).
2. CHANGE System bar: while running, the pill is green instead of orange – border, button, ■ and "Aktiv"; the round button glows softly green and pulses slowly (instead of the breathing ■).
3. CHANGE Strip: new edge in the accent colour instead of the grey bar with the blue tab. The setting "Rahmen" offers "Akzentlinie" (fine line, narrow capsule with three dots, thin frame round the area), "Glas-Griff" (dark glass capsule with two accent strokes, soft glow inside the area) and "Aus" (no frame, line and capsule stay for dragging). A saved "Dünn" becomes "Akzentlinie", "Leuchtend" becomes "Glas-Griff".

### NEW

1. NEW Footer bar at the bottom edge of the window: left "ds.FullscreenBend" with the version badge (click → info), after a divider the last message with its time (full text as tooltip), right the company mark with "Deep Subsystem".
2. NEW Info: the driver name is a link that opens its GitHub page.

## 0.4.8.0-alpha

### FIX

1. FIX "Treiber installieren" on the driver card now also moves the tab header to "Einstellungen" (before, "Start" stayed marked).

### CHANGE

1. CHANGE Monitor picture: while the movable window runs, dragging it in the picture moves the real window at once – also onto another monitor, where it gets smaller right away if it does not fit; no Apply needed.
2. CHANGE "Ziel" instead of "App": the card is called "ZIEL", the choice "Ziel auswählen …", the dialog "Fenster oder Programm wählen", with nothing chosen "Noch kein Ziel gewählt".
3. CHANGE New program icon: a monitor outline with a lighter strip on the right (the area), in the accent colour – title bar, taskbar, notification area and the program file.

### NEW

1. NEW Header with state and version: next to the window buttons a dot with the state (green "Aktiv", orange "Initiiert …", red "Treiber fehlt", grey "Gestoppt") and the version as a small badge ("0.4.8.0" with an orange "ALPHA"); a click on the badge opens the info.
2. NEW Info dialog with the company logo: on top a dark band with the Deep Subsystem logo, below the program with its version badge and the details; "© determ sense" is gone.
3. NEW Bin button beside the target: removes the chosen target (takes effect with Apply); after that nothing is moved automatically.

## 0.4.7.0-alpha

### FIX

1. FIX Movable window onto monitor 2: on a monitor left of (or above) the main monitor the window no longer jumps back to the middle of the main monitor – in the monitor picture it can now be dragged over and stays there.
2. FIX App window that jumps out by itself: when the app moves its own window off the virtual display (e.g. a game in windowed mode changing its resolution), it is pulled back at once while "Automatisch verschieben" is on; only a window dragged out by hand or taken out with "Herauslösen" stays outside. If it keeps jumping out (more than 5 times a minute), it is left outside. The log now shows where the window was before and after placing it.
3. FIX Missing driver: instead of a hidden hint in the tooltip, a large dashed card "Treiber erforderlich" appears above the system bar with the button "Treiber installieren", which opens the driver card in the settings; the system bar says "Treiber fehlt".

### CHANGE

1. CHANGE System bar: "Initiiert …" instead of "Wird aufgebaut …" while the area is set up.
2. CHANGE System bar: no word "Fenster" in window mode – stopped it says only "Gestoppt", running "virtuelle Anzeige 1920 × 1080".

## 0.4.6.0-alpha

### FIX

1. FIX Movable window: no more strip of wallpaper at the bottom – the dark background now covers the whole virtual display, also where the hidden taskbar was.
2. FIX System bar: while stopped it no longer shows a size, only "Gestoppt" and the mode ("Fenster" / "Streifen rechts 27 %"); the size only while running.
3. FIX Monitor picture: the dragged window no longer jumps at the edge – it stays inside the monitor and follows the mouse back at once.

### CHANGE

1. CHANGE System bar: play button while stopped, stop symbol while running that breathes slowly; while setting up, the ring around the button fills; no more glow or halo.
2. CHANGE System bar: mouse-over gives the round button a light orange background, an orange border and symbol; pressing shrinks the pill a little and sinks the symbol in; letting go outside does nothing.

### NEW

1. NEW Movable window on other monitors: drag it in the monitor picture (or at its title bar) onto monitor 2 or any other real monitor; if it does not fit there, it is made smaller and the picture scaled down, back on a larger monitor it gets its full size again.
2. NEW Strip on other monitors: drag the area in the monitor picture onto a half of monitor 2 (or any other real monitor) – the strip then lies on that monitor and side.

## 0.4.5.0-alpha

### CHANGE

1. CHANGE Title-bar buttons of the movable window react to the mouse: "Immer oben", "–" and "×" get a light surface on mouse-over ("×" red) and a darker one while pressed, the symbol sinks in a little; letting go outside the button does nothing.

## 0.4.4.0-alpha

### FIX

1. FIX Movable window hangs: After opening, the app vanished, only the taskbar was left and everything hung. The program now sets the full work area of the virtual display only once and without notifying every window, then maximizes the app there once more.

### CHANGE

1. CHANGE System bar moves while the area is set up: During "Wird aufgebaut …" a bright arc runs round the on/off ring and the halo pulses faster and softer; with "Aktiv" it changes to the slow halo.

## 0.4.3.0-alpha

### FIX

1. FIX Error messages when moving the mouse over the monitor picture: With "Verschiebbares Fenster" on, every mouse move over the picture wrote an error into the log ("leeres Rect-Objekt").
2. FIX Movable window: strip at the bottom: A maximized app now reaches down to the lower edge of the window; the place of the hidden taskbar is no longer kept free.

### CHANGE

1. CHANGE Exit from the tray menu without a question: "Beenden" in the tray menu ends the program at once; the Exit button in the main window still asks while the area runs.

### NEW

1. NEW Movable window: "Minimieren" and "Schließen": Next to "Immer oben" in its title bar. "Minimieren" puts the window onto its own taskbar button, a click there brings it back; "Schließen" stops the area, the program keeps running.

## 0.4.2.0-alpha

### CHANGE

1. CHANGE System bar as a floating pill: Instead of the card, a pill centred above the footer with a round on/off button, "Aktiv" / "Gestoppt" and the values in one line; while active a clearly visible halo of light swells and fades around it. The line with the last message is gone (for now the message is in the tooltip of the pill).

### NEW

1. NEW Movable window shows only the app: The taskbar of the virtual display is hidden and the app is always maximized and fills the whole window (restoring it maximizes it again); an app there that gets minimized comes back at once. The taskbar is back on Stop, in the strip mode and when the program ends.

## 0.4.1.0-alpha

### FIX

1. FIX Resizing the movable window: The picture follows the edge at once while it is dragged (stretched); the new size of the virtual display is set once on letting go.
2. FIX Drag feedback: While letting go would move a window into or out of the area, the edge of the area lights up and pulses in the accent colour (in addition to the half see-through window).
3. FIX Taskbar inside the area: It no longer disappears when the app in the area is minimized; the dark background leaves the taskbar free.
4. FIX "Automatisch verschieben": While the area runs, a window of the chosen app that opens later is moved into the area within about a second, not only at Start/Apply. A window dragged out by hand or taken out stays outside.
5. FIX Dotted rectangle on buttons: Instead of Windows' dotted rectangle, a control reached with the keyboard gets a thin accent-coloured edge.

### CHANGE

1. CHANGE System state with a horizontal rocker switch: "I | O" side by side instead of on top of each other; the card sits fixed at the bottom of the tab, directly above the footer.
2. CHANGE Button "Herauslösen": Next to "Jetzt verschieben" a second button takes the app out of the area back to where it was before (same place and size, maximized again if it was); centred on the 4K monitor if that place is unknown. Also works for an app maximized in the area.

## 0.4.0.0-alpha

### CHANGE

1. CHANGE Monitor picture by dragging: The card "Virtueller Monitor" shows the monitors as real monitors with frame and stand on a desk edge, each in its real aspect ratio at one scale, the number big in the middle; the virtual monitor is orange and dashed, a cable leads to the area. Dragging the white handle sets the share, a click on it and ← → or the mouse wheel change it by 1 %; dragging the area to the other half switches the side. Legend and the rows "Seite" and "Anteil der Breite" are gone.
2. CHANGE Card "App" with app picker: A click on the app opens "App auswählen" with "Zuletzt verschoben" and "Offene Fenster" (icon, program, window title); a line saves the program, typed text saves a title pattern. "Jetzt verschieben" moves it at once; the bar "Automatisch verschieben" switches the automatic moving on and off (off hides app and button). The text field "Fenstertitel" and its ✕ are gone.
3. CHANGE System state with rocker switch: Below the card "App" a big display with a rocker switch I/O, "Aktiv" / "Gestoppt" and the values (also when stopped) plus the last message; a click starts or stops. The badge "AKTIV" in the title bar and Start/Stop and the status text in the footer are gone.
4. CHANGE Dragged window see-through instead of a frame: While letting go would move a window into or out of the area, the window itself is half see-through; the lagging frame is gone.
5. CHANGE Tabs in a new form: A row with the icon left of the text; the chosen tab has orange text on a see-through orange surface that slides along.

### NEW

1. NEW Glowing rocker switch: While the system runs, the "I" of the rocker switch glows softly on and off.
2. NEW Movable window: With "Verschiebbares Fenster" below the monitor picture the area becomes a window with a thin title bar (name, size, "Immer oben") instead of the strip at the edge. It moves at its title bar and can be resized at corners and edges – the virtual display takes over the size; or a fixed size (16:9: 1280 × 720 … 2560 × 1440, 4:3: 640 × 480 … 1600 × 1200), then it only moves. Position, size and "Immer oben" are remembered.

## 0.3.9.17-alpha

### FIX

1. FIX Click into the area reaches the app: A click on the area while the app has no focus now lands in the app at the clicked spot and gives it the focus at once, also right after a click on the taskbar; the cursor no longer jumps to the edge of the area.
2. FIX No Windows snap when dragging into the area: A window dragged over the area is no longer pulled across onto the virtual display; on letting go over the area the program puts it there at the matching spot – no snap bar, no outline.
3. FIX Focus and taskbar stay calm when minimizing/maximizing: The Windows desktop and taskbar menus no longer count as "the app has the focus", so the area no longer jumps in front or lets the taskbar cover it by mistake.
4. FIX No Windows snap when dragging out of the area: A window dragged in the area over its edge is put onto the 4K monitor right next to the area and keeps following the mouse until letting go – no snap, no jump of the cursor.
5. FIX Snap helper no longer opens after letting go on the area: Windows' own drag is cancelled instead of ended before the program moves the window, so the snap helper ("Andockhilfe") does not open.
6. FIX No snap at the edge of the area: The area no longer reserves its part of the 4K monitor, so for Windows its edge is no screen edge and dragging a window there no longer starts snap. Maximized windows on the 4K monitor now lie under the area.
7. FIX Dragging out starts no longer at the old place: Dragging a window out of the area no longer puts it and the pointer back onto its old place on the virtual display; the pointer jumps next to the area and Windows' own drag simply carries the window along.
8. FIX Window no longer slides onto the neighbouring monitor: As soon as a dragged window reaches the edge of the virtual display, it changes over to the 4K monitor at the very spot where it was seen in the area and keeps following the mouse – no part of it shows up on the monitor next to the virtual display any more.
9. FIX Leaving the area no longer grabs the border tab: When the pointer leaves the virtual display at the inner edge of the area, it lands just beyond the border and its tab on the 4K monitor, so the next press no longer drags the border along by mistake.
10. FIX No jump when dropping a window on the area: Windows' drag now ends normally, so the window no longer jumps back to where the drag began; it goes straight from where it was let go into the area.
11. FIX Old area gone at once when making the area smaller: While a smaller share is set up, the old, wider area disappears right away; only the busy animation of the new area shows, beside it the normal desktop.
12. FIX Border bar gone while a new size is set up: The border bar with its tab disappears as soon as a new size is being set up and comes back with the new area, at the right spot (before, a grey strip could stay beside the greyed area).

### CHANGE

1. CHANGE Info dialog without description: Under name and version only the details (©, driver, paths) and "Changelog" remain.
2. CHANGE More detail in the log: With "Details" on, the log shows every cursor jump with its reason, every click into the area and every focus change.
3. CHANGE Info dialog without logo animation: The large logo in the info dialog stays still; the logo in the title bar keeps its animation.
4. CHANGE Full version with build number: The info dialog shows all four digits, e.g. "0.3.9.1-alpha", so it is clear which build runs.
5. CHANGE Level chip "Verbose": The first chip in the tab "Log" is called "Verbose" in German too, like the level in the lines.
6. CHANGE Log bar in two rows: On top the search field over the whole width with copy, clear and "Log-Dateien", below the level chips; the search no longer has to zoom open and nothing gets squeezed in a narrow window.
7. CHANGE Line break in the log switchable: The button ↵ next to copy switches the line break on and off (remembered, off by default); off, long lines stay in one line and the list scrolls sideways.
8. CHANGE Log search with clear button: A ✕ inside the search field empties it (only shown while there is text); the typed text starts right after the magnifier, where the hint "Suchen …" stands.
9. CHANGE Setting "Fenster in den Bereich ziehen" with three options: "Aus" (never), "Mit Strg" (only while Ctrl is held, default), "Automatisch" (always); with "Aus" a window over the area is just a window over a window.
10. CHANGE Driver question as a warning: "Treiber reagiert nicht" now has a yellow stripe and a yellow "!"; the text says that only the driver of the virtual display is restarted, the buttons are "Später" and "Treiber neu starten".
11. CHANGE Option "Volle Höhe" removed: The area always ends above the taskbar; the switch in the tab "Start" is gone, and with it everything that put the area over the taskbar.
12. CHANGE New menu of the notification area icon: A right click opens a menu like in Windows 11 right above the icon, with the program header on top (icon, name, state pill, accent stripe); "Öffnen", Start/Stop, "Konfiguration laden ›" with the recent files as a submenu, "Beenden". It closes on a click elsewhere, Esc or after choosing.
13. CHANGE Dragging out follows the setting: "Fenster in den Bereich ziehen" now also applies to dragging a window out over the edge of the area – "Automatisch" always, "Mit Strg" only with Ctrl held, "Aus" never; otherwise the window stops at the edge.

### NEW

1. NEW Question to restart a stuck driver: If the driver does not deliver the new resolution, a dialog asks at once whether to restart it (Windows asks for administrator rights); "Abbrechen" leaves the hint in the footer and the button in the settings.
2. NEW Send button for the window: Next to "Fenstertitel" a button with a send arrow puts the found window onto the virtual display again, e.g. after moving it away yourself; enabled only while the area runs and a window is found.
3. NEW Dialogs animated: All dialogs (info, changelog, questions, window title) fade and zoom in slightly when opening and fade out when closing.
4. NEW Mark text in the log: In the tab "Log" text can be marked with the mouse, also across lines, and copied with Ctrl+C.
5. NEW Dark background on the virtual display: While the area runs, a plain dark surface lies over the virtual display behind all windows, so the area shows no wallpaper around the app – whatever the wallpaper settings are; the other monitors keep theirs. Desktop icons on the virtual display are hidden; on stopping the surface is gone.
6. NEW Feedback when pressing a button: Every button in the program (and every tray menu entry) sinks in a little when pressed and a short ring in the accent colour lights up; both spring back on letting go.
7. NEW Frame around a window that changes over: While a dragged window would go into the area when let go, or out of it over its edge ("Automatisch", or "Mit Strg" with Ctrl held), the window gets a frame in the accent colour with a light glow.

## 0.3.8-alpha

### CHANGE

1. CHANGE Logo wiggles on opening and in the info dialog: The logo in the title bar grows and wiggles once when the main window opens (start, from the notification area); the large logo in the info dialog does the same on opening and on mouse-over.

## 0.3.7-alpha

### FIX

1. FIX "Anwenden" only with changes: ✓ in the footer is enabled only when something was changed; after Reset or Apply it is greyed out again, also while the area runs.

## 0.3.6-alpha

### FIX

1. FIX Log search field lets go: A click outside the search field, a tab change or Esc takes the focus away; an empty field shrinks back and the chips return.
2. FIX Area comes back above the taskbar with "Full height": After a click on the taskbar it may come to the front; a click into the area puts the area above it again.

### CHANGE

1. CHANGE Clear log with eraser icon and question: The button in the tab "Log" shows an eraser and asks before the view and log.txt are emptied.
2. CHANGE Exit button clearly red: ⏻ bottom left turns filled red with a white icon on mouse-over.
3. CHANGE Monitor picture without "Taskleiste" legend: The legend under the monitor picture only names the mirrored area and the virtual display.
4. CHANGE Only the logo opens the info: The logo in the title bar grows and wiggles on mouse-over; the name next to it is no longer clickable.

### NEW

1. NEW Setting "Fenster automatisch in den Bereich ziehen": Settings → "Verhalten". Off (default): a dragged window moves into the area only while Ctrl is held; on: always, as before.
2. NEW Question before exit while active: If the area is running or being set up, Exit (⏻, tray menu, Ctrl+Alt+F12) asks first; when stopped the program exits at once.
3. NEW Found window shown: Under "Fenstertitel" the title of the window found is shown and updated every 2 s; if none matches, the warning appears as before.

## 0.3.5-alpha

### FIX

1. FIX Tab "Start" empty after program start: The content of the first tab shows at once, without switching tabs.
2. FIX Cursor in the log search field: The text cursor sits right after the typed text again.

### CHANGE

1. CHANGE Start disabled without driver: If the driver is not installed, ▶ is greyed out; footer and tooltip ask to install it under "Einstellungen" → "Treiber". The question at Start from 0.3.4 is gone.
2. CHANGE Dialogs in the program design: The questions before installing and uninstalling the driver appear in the glass design of the program instead of the Windows standard dialog; Enter confirms, Esc cancels. Installing now also asks first.
3. CHANGE Log easier to read: Long lines wrap at the window width, the continuation stays indented in the text column; more space between the lines.
4. CHANGE Log search field zooms open: Clicking into the search field lets the level chips step aside and the field grows to the whole free width; empty and without focus it shrinks back.
5. CHANGE Window position remembered: The main window keeps its position after a restart (besides the size); if it would no longer be visible on a monitor, it opens centred on the main monitor.
6. CHANGE Settings card "Allgemein" split: "Aussehen" (accent colour, base colour, language) and "Verhalten" (close minimizes, frame, restart Explorer).
7. CHANGE Driver folder flatter: In the project the driver files and the zip lie directly in driver\ (no version folder).

### NEW

1. NEW Delete configurations: Each entry in the list of recently used .fb files has a bin; after a question it removes the entry and deletes the file.

## 0.3.4-alpha

### FIX

1. FIX Busy animation no longer hangs waiting for the app: The greyed-out area ends as soon as the area and (if on) Explorer are ready; the app is fetched afterwards in the background, the footer shows the step.
2. FIX State "AKTIV" only once the area really runs: During setup the state pill shows "Wird aufgebaut …". Stop during setup switches pill and button to "Gestoppt" / ▶ at once.
3. FIX Question before installing the driver: If the driver is missing, Start first asks in the program whether to install it (Windows then asks for administrator rights); "No" changes nothing.

### CHANGE

1. CHANGE Tab "Bedienung" is now called "Start" (English "Main").
2. CHANGE Flat program icon: orange tile with a white monitor, the mirrored area as a full accent area, the rest light – no gloss, no gradients, no arrow. Title bar, taskbar, notification area and info dialog follow the accent colour; the .exe has it in orange.
3. CHANGE Area no longer always on top: Without "Full height" the area is a normal window – its space stays reserved, but a window moved over it covers it; when the app gets the focus, the area comes to the front. With "Full height" the area lies above the taskbar only while the app has the focus.

## 0.3.3-alpha

### FIX

1. FIX Windows can be dragged into the virtual area again: While a window is being dragged, the mouse jumps into the virtual display as soon as it enters the area, and the window follows onto the virtual display (broken since 0.3.1).

### CHANGE

1. CHANGE All actions in the footer, buttons as icons: Start/Stop moved from the title bar into the footer next to Reset and Apply; Exit sits apart on the left and only turns red on hover. All buttons are icons in the accent colour, the text is in the tooltip; Start/Stop switches between ▶ and ■.
2. CHANGE Busy animation stays until everything is done: The greyed-out area with the spinner now stays until Explorer has finished restarting (if "Restart Explorer" is on) and the app sits on the virtual display and fills it (if a window title is set).
3. CHANGE New glass design for the whole window: translucent, blurred window background (Windows 11), rounded cards, tabs, filters and buttons as pills; the filled tab pill slides to the new tab and the content slides in. The state pill on the right shows "ACTIVE" with a running green heartbeat line, or "Stopped". The version moved from the title bar into the info dialog (click on the logo or the name), which also opens the changelog. "Clear log" is an icon button, log filters show their counts.
4. CHANGE Window title chooser as a dialog in the new design: Clicking into the field opens a dialog where you can type at once; the list below shows the open windows filtered by the input with the match highlighted. A click takes a title, Enter confirms (the entry chosen with ↑/↓, else the input), Esc cancels.
5. CHANGE Documentation in English: README and all project documents are now in English; the program itself stays German/English.

### NEW

1. NEW Accent and base colour: Settings → General → Accent colour (default orange) and Base colour (default graphite), chosen from swatches; the whole window changes at once, "Apply" keeps it, "Reset" undoes it. The program icon follows the accent colour in the title bar, taskbar and notification area.

## 0.3.2-alpha

### FIX

1. FIX Log shows no levels: On the first start the old log without levels is renamed to log-alt.txt; the new log only contains lines with a level.
2. FIX Crash on "Apply": With the area running and the frame visible, the program closed on "Apply". Fixed; in addition an unexpected error no longer ends the program but shows up as Error in the log and in the footer.

### CHANGE

1. CHANGE Log coloured like the template and filterable: Each line shows time (grey), [LEVEL] (coloured) and text; numbers, sizes and quoted names are highlighted. Levels can be switched on and off one by one (Verbose is off at first), plus a search field.
2. CHANGE Main window resizable: Width and height can be dragged (the old size is the minimum), the log uses the whole space; the size is kept after a restart.
3. CHANGE Window title: Clicking into the field opens the chooser with an input field (* as wildcard, a click in the list takes the title); "Choose …" is gone. The tooltip explains * and that only the first window found is taken. If no window matches, a yellow warning shows below (checked every 2 s).

### NEW

1. NEW Button "Clear log": clears the view and the file log.txt.

## 0.3.1-alpha

### FIX

1. FIX Dragging the border: the area no longer disappears: After letting go the old area stays until the new width is ready; only then it switches. If the new width fails, the old one comes back (footer "New width not possible – back to … %"). While switching, the border cannot be dragged.

### CHANGE

1. CHANGE Block "App": "Window" is now "Window title", an ✕ clears the field. "Fetch now" is gone – "Apply" does it now.
2. CHANGE Mouse switches only with focus, no automatic pause: The pointer only jumps onto the virtual display when the app there has the focus and no other window lies over the area at that spot. A click into the area gives the app the focus; if it loses it, the pointer comes back. Closing or moving the app leaves the area in place.
3. CHANGE Side bar removed: The window is narrower; the recently used configurations are in the "Settings" tab under "Configuration (.fb)" next to "Load …" and "Save …".
4. CHANGE "Exit" as a red icon: Bottom right only a red ⏻, the text is in the tooltip.

### NEW

1. NEW "Apply" and "Reset": Changes in "Operation" and "Settings" only take effect with the big "Apply" button bottom right; it also moves the app onto the virtual display. "Reset" discards the changes. Dragging the border still takes effect at once.
2. NEW Busy animation: After letting go of the border, on "Apply" and on "Start" the new area is greyed out and shows a spinner with share, resolution and the current step.
3. NEW Tab "Log": shows the log live and coloured (Verbose grey, Info normal, Warning yellow, Error red); choose from which level on lines are shown; "Copy" and "Open folder".
4. NEW Running border on the status display: While the area runs, a green light strip moves around the status display at the top.
5. NEW Changelog: A click on the version number shows the changelog.
6. NEW Info dialog: A click on "ds.FullscreenBend" shows version, short description, determ sense, the driver used and where settings and log are.

## 0.3.0-alpha

### FIX

1. FIX Virtual display on the chosen side: The virtual display now always sits outside on the side chosen under "Side" (left → left of the leftmost monitor, right → right of the rightmost), aligned at the top. So Citrix can combine it with the monitor next to it.

### NEW

1. NEW Graphical interface: New dark main window with fixed size, tabs "Operation" (monitor picture, side, share, full height, app) and "Settings" (language, close, frame, Explorer, driver, configuration, hotkeys), the recently used configurations on the left. Start/Stop as a grey button with a coloured icon in the title bar; tooltips instead of description lines. Changes to side and share take effect by themselves after a short pause while the area runs – "Apply" is gone.
2. NEW Close puts the program into the notification area: ✕ hides the window, the program keeps running with an icon next to the clock (can be switched off, default on). Double click opens the window, right click shows status, "Open", "Start"/"Stop", configurations and "Exit".
3. NEW Button "Exit": unobtrusive bottom right in the footer; exits the program and disconnects the virtual display.
4. NEW Own icon: icon "glass with depth" for program, window, taskbar and notification area; the title bar shows "ds.FullscreenBend".
5. NEW Frame around the area: The mirrored area on the monitor gets a frame, "Thin", "Glowing" or "Off" (default "Thin"); clicks go through it.

## 0.2.9-alpha

### FIX

1. FIX Area disappears when Citrix spans monitor 2 and the virtual display: The automatic pause only checked the centre of the Citrix window. Now the program only pauses when no window with the given title touches the virtual display.

## 0.2.8-alpha

### FIX

1. FIX Citrix cannot combine the virtual display and the second monitor: The virtual display now sits outside next to the other real monitor (for Sven left of monitor 2, aligned at the top), no longer next to the 4K monitor with the program; so 2 and 3 lie side by side. With only the 4K monitor it sits to its right.

## 0.2.7-alpha

### FIX

1. FIX Administrator prompt during operation: If the driver does not come back after a size change, the program reloads it once more without administrator rights (up to about 30 s). If that fails too, it does not ask by itself: the status line says "Driver is stuck", the button "Restart driver" asks for administrator rights only on click. The log records the driver's state.
2. FIX Mouse disappears when Citrix is on the normal monitors: If the chosen app is not on the virtual display, the program pauses – picture and border disappear, the mouse no longer jumps. When the app comes back, it goes on. Without a window title no pause.

### CHANGE

1. CHANGE Virtual display outside on the right: It now sits right of the outermost monitor (aligned at the top) instead of below, so Citrix can use it together with a physical monitor. For the user it is still not a monitor of its own: the mouse reaches it only through the mirrored area and moves seamlessly, also during the pause.

## 0.2.6-alpha

### FIX

1. FIX Dragging the border only shows a frame: While dragging, a semi-transparent area now shows the new area with a label like "70 % · 2688 × 2112"; the picture stays as it is until letting go.
2. FIX Switch "Full height" has no effect: After "on", Windows reported the taskbar it had pushed aside as outside the screen, so switching back kept full height. The height now follows the free work area of the monitor; the log names the switch position.

### NEW

1. NEW App in full screen again after dragging the border: After every size change the app is put onto the whole virtual display again and checked shortly after; full-screen windows (e.g. Citrix) keep their full-screen mode.
2. NEW Option "Restart Explorer": switch in the settings window, default on. Explorer is restarted after every "Start" and every size change (taskbar briefly gone, open folder windows close); the area then registers with the taskbar again.

## 0.2.5-alpha

### FIX

1. FIX "Full height" takes effect at once: Flipping the switch takes effect at once while the area runs, without "Apply" (picture gone for about 2–3 s); the app on the virtual display is maximized to the new height.

### NEW

1. NEW Take the app at once after choosing: After choosing in the dialog "Choose …" the app is on the virtual display at once, without "Apply".

## 0.2.4-alpha

### CHANGE

1. CHANGE Switch is called "Full height": The switch "Cover taskbar" is now "Full height". "off": the area ends above the taskbar; "on": full height over the taskbar.

### NEW

1. NEW Save the last settings automatically: Side, share, "Full height", window title and language are saved on every change and are there again at the next start.

## 0.2.3-alpha

### FIX

1. FIX Explorer at full load: With "Cover taskbar" on, the program kept pushing itself over the taskbar, Explorer ran at full load and Windows hung. Now it only moves over the taskbar when the taskbar really lies in front, and gives up after repeated attempts.

### NEW

1. NEW Start/Stop button: "Stop" removes area and border and disconnects the virtual display, the program keeps running; "Start" sets everything up again. At program start nothing happens until "Start" – with command line or .fb file at once. "Apply" while stopped only saves.

## 0.2.2-alpha

### FIX

1. FIX Taskbar covers the virtual area: New switch "Taskbar overlapping" (default off). Off: the area ends above the taskbar, the virtual display is lower accordingly. On: the area has full height and covers the taskbar in its part.

### CHANGE

1. CHANGE Texts without Citrix: The program works with any app; the side choice is called "Virtual monitor: left / right".

### NEW

1. NEW Window by title onto the virtual display: A title pattern with `*` moves the first matching window maximized onto the virtual display; windows that only appear later are awaited for up to a minute. Chosen in a dialog with list and filter or by command line `ds.FullscreenBend.exe -window "adz*" -size 70`; if the program already runs, the running instance takes over.
2. NEW Drag the border on the screen: The inner edge of the area has a border with a grip; dragging and letting go takes the new share (picture gone for about 2–3 s). On the border the mouse does not jump.
3. NEW Language: German / English / System in the settings window, takes effect at once.
4. NEW Configuration as .fb file: save and load side, share, taskbar overlapping and window title – via "Load …"/"Save …", the command line or a double click on the file.
5. NEW Install and uninstall the driver: buttons in the settings window with status; uninstalling only removes the device (Cathode stops working as well).

## 0.2.1-alpha

### FIX

1. FIX Virtual display gets no resolution: The program entered all resolutions at once; that crashed the driver and the display never appeared. Now only the resolution needed is entered and the driver is reloaded without administrator prompt; administrator rights are only needed for installing or a crashed driver.

## 0.2.0-alpha

### CHANGE

1. CHANGE New name ds.FullscreenBend: The program is now called ds.FullscreenBend (before: CitrixClamp).

### NEW

1. NEW Manage the virtual display itself: The program installs the driver for the virtual display itself (one administrator prompt) and enters all resolutions needed. On start it connects the display in a matching size below the 4K monitor, on exit it disconnects it. Cathode is no longer needed.
2. NEW Settings window for side and share: Choose left/right and share of width (10–95 %) in the main window and apply with "Apply"; the values are saved. Ctrl+Alt+F11 brings the window to the front, Ctrl+Alt+F12 exits.

## 0.1.0-alpha

### NEW

1. NEW Citrix area through a virtual display (proof of concept): The program shows the picture of the virtual display, on which Citrix runs in full screen, on an adjustable share of the 4K monitor (left or right); maximized local windows only use the rest. The mouse jumps into the Citrix session on entering the area and back at the edge.
