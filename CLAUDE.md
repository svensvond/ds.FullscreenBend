# ds.FullscreenBend – project rules

- All documents (README.md, docs\*.md, this file) are in English (Sven, 04.12.2026); the chat stays German. Program texts stay German/English (`Texts.cs`).
- Section names in docs\Stand.md: "Current state", "Inbox", "Open questions" (each question ends with "Answer:"), "Details (<version>)". Item lines: Status, Mockup, What, Decided, Where, Test. Plan marks: [open] / [waiting for decision] / [waiting for mockup] / [ready to build] / [in progress] / [built – test]. Tests.md: each test ends with "Result:" for Sven.
- Version: `src\Directory.Build.props` (Version, InformationalVersion with suffix `-alpha`).
- Git: branches main, dev, feature/<name>; commit locally only, never push.
- Build: `build.cmd` (see docs\Developer.md). The running program may be closed before a build.
- Mockups: `tmp\mockup`, served at http://127.0.0.1:8779.
