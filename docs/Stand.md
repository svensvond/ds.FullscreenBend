# Status

## Current state

0.3.8-alpha – ds.FullscreenBend: any app on a virtual display of its own, mirrored onto an adjustable part of the 4K monitor.

- 0.3.6 and 0.3.7 committed locally (not pushed); publish\ holds 0.3.7.
- 0.3.8 built (compiles without errors or warnings; not tested live): logo wiggles once on opening the main window and the info dialog, info logo also on mouse-over. Not in publish\ yet – the program was running again.

Next:
- Exit the program, run build.cmd; Sven tests 0.3.3–0.3.8 – 18 tests wait for acceptance.
- 0.3.9: info dialog without description – ready to build. Taskbar stays in front after a click on it (0.3.6 fix does not work) – cause to find. Open questions on the log: what "no line break" means (cut off with …, horizontal scrolling or something else)? Chip "Details" called "Verbose" in German too? Which Windows snap feature turns on when dragging into the area, and how to switch it off?
- Then: check whether the taskbar below the area is reachable enough with "Full height"; more control via the tray (Plan "Later").

## Inbox


## Open questions

1. CHANGE Log lines without line break (point b)
   - Tab "Log": Since 0.3.5 long lines wrap at the window width (continuation indented). What is meant? A no wrapping, a line cut off with "…" (full text as tooltip); B no wrapping, horizontal scrolling; C something else (e.g. a line in the log split up wrongly – which one?)
   Answer:

2. CHANGE Level chip "Details" called "Verbose" (point c)
   - Tab "Log", chip left: The German chip says "Details", the lines say [VERBOSE]. Should the chip say "Verbose" in German too?
   Answer:

3. FIX Which Windows snap feature turns on (point d)
   - Dragging a window over the mirrored area: which Windows 11 feature turns on? A the bar with the layouts at the top edge ("Snap layouts"); B the outline when touching an edge (window would be maximized/halved); C both.
   Answer:

4. FIX How to switch off the snap feature (point d)
   - How should it be switched off? 1 only while a window is dragged into the area, the Windows setting restored at once afterwards (briefly affects all windows); 2 keep the cursor a few pixels away from the edges of the virtual display while dragging (no Windows setting touched, helps only if the edge triggers it).
   Answer:

## Details (0.3.9)

### FIX

a) FIX Taskbar stays in front after one click on it (Concept 2.1, Plan 0.3.9 a)
   - Status: open
   - What: With "Full height", once the Windows taskbar of the main monitor was clicked it stays over the area for good – even after a click into the area. 0.3.6 d) was meant to fix exactly this and does not work (seen in 0.3.7).
   - Next: reproduce with log level Verbose on, check whether the click into the area and the focus change arrive at all, then fix.

### CHANGE

b) CHANGE Log lines without line break (Concept 2.1, Plan 0.3.9 b)
   - What: Long log lines should not wrap (details in the open question).

c) CHANGE Level chip "Details" called "Verbose" (Concept 2.1, Plan 0.3.9 c)
   - What: Chip name matches the level in the lines.

e) CHANGE Info dialog without description (Concept 2.1, Plan 0.3.9 e)
   - Status: ready to build
   - What: The short description under name and version ("Eine beliebige App läuft …") is removed from the info dialog.

d) FIX Windows snap feature turns on when dragging into the area (Concept 2.1, Plan 0.3.9 d)
   - What: When a window is dragged over the mirrored area, a Windows 11 window arrangement feature (snap) turns on. It should not while dragging into the area.
