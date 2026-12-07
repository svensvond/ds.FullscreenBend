# ds.FullscreenBend

Version 0.5.13.1-alpha – Deep Subsystem

Runs any app on a virtual display mirrored onto the current desktop: on an adjustable part of a monitor or in a movable window. Next to it there is room for local programs; the mouse moves seamlessly between both.

## Features

- Run full-screen apps (and games) in a window
- Two display modes: area on the side of a monitor or movable window
- Virtual display as main monitor while running, so full-screen games open in the area
- Resolution fixed to the window or following the game; optional ultra low latency output
- Adjustable area: side (left/right) and share of width (10–95 %); movable window of free size or fixed 16:9 / 4:3, optionally always on top
- Drag windows into the area and out of it (off / with Ctrl / automatic)
- Setups saved and loaded as `.fb` files; command line options

## Overview

### Area at the side of a monitor

![Main tab, area at the side of a monitor](docs/img/mode-region.jpg)

The monitor picture shows the real monitors and the virtual display (dashed). Drag the handle to set the share of the width the area takes, and drag the area to the other half to switch sides. Under "Target" you choose the app that is moved onto the virtual display, automatically or with "Move now". The ring at the bottom starts and stops the area.

### Movable window

![Main tab, movable window](docs/img/mode-window.jpg)

With "Movable window" on, the area becomes a window with its own title bar instead of lying at the edge of a monitor. Its size is free or fixed at 16:9 / 4:3. You can drag it on any monitor, either directly or in the monitor picture.

### Settings

![Settings tab](docs/img/settings.jpg)

This tab sets the accent and base colour, frame and language. It also covers the behaviour (close to the notification area, Explorer restart, update check, dragging windows into the area), the virtual display driver (install, restart, remove), setups saved as `.fb` files, and hotkeys.

### Log

![Log tab](docs/img/log.jpg)

The log shows what the program does, coloured by level. You can filter it by level, search it, copy it and open the log folder.

## Technology

C#, .NET 8 (WPF interface), Direct3D 11 / DXGI Desktop Duplication; virtual display driver "Virtual Display Driver" (MIT).

## Quick start

1. `build.cmd`
2. Start `publish\ds.FullscreenBend.exe`; on first use install the driver (administrator prompt).
3. Choose the app under "Target" and start with the ring button, or use the command line: `ds.FullscreenBend.exe -window "Title*" -size 70`.

Details: [docs/Developer.md](docs/Developer.md), [docs/Concept.md](docs/Concept.md).

## License

Copyright 2026 Deep Subsystem. [PolyForm Noncommercial License 1.0.0](LICENSE.txt): free for private and non-profit use; selling it, passing it on for money or offering paid services with it is not allowed. Companies need permission from Deep Subsystem. The virtual display driver has its own MIT license ([driver/LICENSE.txt](driver/LICENSE.txt)).
