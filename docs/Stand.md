# Status

## Current state

0.4.10.0-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of a monitor or into a movable window.

- 0.4.9 committed locally (not pushed); 0.4.10.0 built (no errors or warnings), in publish (05.12.), starts; not tested live.
- 0.4.10: new start/stop button ("Taste" or "Leuchtscheibe", in the settings) with a running line while setting up and a green glow while running; only "Gestoppt" when stopped; footer bar only with version and company; messages as toasts; "Bereich" instead of "Streifen".

Next:
- Sven tests u, m, gg, hh (and the open older ones).
- Open: program file icon, title bar text, configurable hotkeys, Explorer restart on resizing, automatic moving.

## Inbox

## Open questions

1. CHANGE Movable window: Explorer restart after resizing (point a)
   - After letting go of a new window size the virtual display is reloaded and – with "Explorer neu starten" on – Explorer restarts, which takes the most time. Leave out the Explorer restart for size changes of the movable window (only at Start), or keep it?
   Answer:

2. FIX "Automatisch verschieben" does not take effect (point d)
   - Today the switch only takes effect with Apply (✓), and a window taken out with "Herauslösen" or dragged out stays outside on purpose. Should switching it on act at once (without Apply) and pull the app in right away, also after "Herauslösen"?
   Answer:

3. FIX Movable window: title bar text (point g)
   - Which app goes in brackets: the one chosen in the settings even if it is not running, only an app actually running on the virtual display, or nothing in brackets when none runs?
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

7. FIX Target choice: pattern "notepad*" (point af)
   - Should a pattern with * also match the program name (e.g. "notepad*" → notepad.exe), both in the dialog and when moving automatically, as well as the window title?
   Answer:

8. NEW Own license for FullscreenBend (point ah)
   - May a company use it at work for free (e.g. a trader on his work PC)? A yes – only selling, paid passing on and paid services are forbidden; B no – only private and non-profit use, companies need your permission.
   Answer:

9. NEW Own license for FullscreenBend (point ah)
   - Should the source code be readable by others? A yes, public repository, no selling (ready-made text: "PolyForm Noncommercial 1.0.0", fits B in the question above); B no, only the program, as freeware with our own short terms.
   Answer:

10. NEW Own license for FullscreenBend (point ah)
   - May others pass the program on for free (unchanged, with license file), e.g. upload it to a download site, or only you distribute it?
   Answer:

11. NEW License for FullscreenBend (Concept 1 Approach)
   - Correct the info window entry for the driver from "MikeTheTech, MIT" to "Copyright (c) 2024 Virtual Display, MIT"? (The license file itself is shipped since 0.4.10.)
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

g) FIX Movable window: title bar text (Concept 2.1, Plan 0.4.7 b)
   - What: the title bar says "Borderlands", although that app was never started; it should read "FullscreenBend: <resolution> (<app>)", e.g. "FullscreenBend: 1920 × 1080 (Notepad)".
   - Decided: format as above; not urgent.

x) FIX Program file: icon looks ugly (Concept 2.1, Plan 0.4.7 s)
   - What: the icon of the program file (.exe) still looks ugly.

af) FIX Target choice: pattern "notepad*" finds nothing (Concept 2.1, Plan 0.4.7 aa)
   - What: in the dialog "Fenster oder Programm wählen" "notepad*" shows no hit, although "notepad.exe" can be chosen.
   - Cause: a text with * is only compared with the whole window title (from its start); Notepad's title is e.g. "Unbenannt – Editor", the program name is not looked at. Without * name, title and program are searched anywhere.

### CHANGE

ae) CHANGE No "Bereit" message (Concept 2.1, Plan 0.4.7 z)
   - Status: in progress
   - What: at program start the message "Bereit – „Start“ baut den virtuellen Bereich auf." appears; it is not needed, neither at start nor elsewhere.
   - Decided: the message is dropped; at start no toast appears (only "Treiber fehlt" when the driver is missing).

ac) CHANGE System bar: ring button K7, larger (Concept 2.1, Plan 0.4.7 x)
   - Status: in progress
   - Mockup: http://127.0.0.1:8779/start-k7.html (earlier: system-button.html, K7)
   - What: instead of "Taste"/"Leuchtscheibe" (0.4.10) the ring button K7 – a large ring with the power symbol, the state and values below; the 0.4.10 button is much too small.
   - Decided: K7 instead of K4/K10; ring 88 px as in the mockup; the setting "Startknopf" goes away (assumed at "los", the question was still open).

ag) CHANGE Footer: only Exit on "Start", floating OK/Verwerfen in the settings (Concept 2.1, Plan 0.4.7 ab)
   - Status: in progress
   - Mockup: http://127.0.0.1:8779/floating-actions.html
   - What: the footer with Exit, Reset and Apply is not needed on the main screen; there only an Exit button. In the settings floating buttons "OK" and "Verwerfen" instead.
   - Decided: E3 – "Beenden" at the far left of the footer bar before the version; S2 – floating capsule at the bottom centre with "n Änderung(en) nicht übernommen", "Verwerfen" and "OK", only while something has changed; it also appears on "Start" for changes there (assumed at "los", the question was still open).

### NEW

ad) NEW Info: copyright line (Concept 2.1, Plan 0.4.7 y)
   - Status: in progress
   - What: the info dialog shows "© 2026 Deep Subsystem" (small, muted, at the bottom).

ah) NEW Own license for FullscreenBend (Concept 1, Plan 0.4.7 ad)
   - What: a license file of our own (LICENSE.txt in the repository and next to the program), named in README and the info dialog.
   - Decided: nobody may earn money with the program – no selling, no paid passing on, no paid service built on it. Open source licenses (MIT, Apache, GPL) drop out, since they all allow that.

m) NEW Configurable hotkeys (Concept 2.1, Plan 0.4.7 h)
   - What: the hotkeys (today fixed: Ctrl+Alt+F11 "Fenster holen", Ctrl+Alt+F12 "Beenden") can be changed in the settings.
