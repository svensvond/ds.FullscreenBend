# ds.FullscreenBend

Version 0.5.5.0-alpha – Deep Subsystem

Runs any app on a virtual display mirrored onto the current desktop: on an adjustable part of a monitor or in a movable window. Next to it there is room for local programs; the mouse moves seamlessly between both.

## Features

- Run full-screen apps (and games) in a window
- Two display modes: area on the side of a monitor or movable window
- Virtual display as main monitor while running, so full-screen games open in the area
- Adjustable area: side (left/right) and share of width (10–95 %); movable window of free size or fixed 16:9 / 4:3, optionally always on top
- Drag windows into the area and out of it (off / with Ctrl / automatic)
- Setups saved and loaded as `.fb` files; command line options

## Technology

C#, .NET 8 (WPF interface), Direct3D 11 / DXGI Desktop Duplication; virtual display driver "Virtual Display Driver" (MIT).

## Quick start

1. `build.cmd`
2. Start `publish\ds.FullscreenBend.exe`; on first use install the driver (administrator prompt).
3. Choose the app under "Target" and start with the ring button, or use the command line: `ds.FullscreenBend.exe -window "Title*" -size 70`.

Details: [docs/Developer.md](docs/Developer.md), [docs/Concept.md](docs/Concept.md).

## License

Copyright 2026 Deep Subsystem. [PolyForm Noncommercial License 1.0.0](LICENSE.txt): free for private and non-profit use; selling it, passing it on for money or offering paid services with it is not allowed. Companies need permission from Deep Subsystem. The virtual display driver has its own MIT license ([driver/LICENSE.txt](driver/LICENSE.txt)).
