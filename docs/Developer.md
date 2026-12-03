# Developer

## Voraussetzungen

- .NET SDK 10 (baut das Ziel `net8.0-windows`), systemweit installiert.
- Treiber „Virtual Display Driver“ 25.7.23 liegt im Projekt unter `driver\VirtualDisplayDriver-25.7.23\files\` (von GitHub, SHA-256 der Zip geprüft, Signatur SignPath Foundation); wird nach `publish\driver\` kopiert.

## Bauen und Starten

- `build.cmd` → `src\build.ps1` → `dotnet build`, Ausgabe nach `publish\`.
- Start: `publish\ds.FullscreenBend.exe` (Hauptfenster WPF + Symbol im Infobereich); Bereich erst nach „Start“, mit Kommandozeile/.fb sofort. ✕ versteckt das Fenster nur (Einstellung, Voreinstellung an) – beenden über „Beenden“, Tray-Menü oder Strg+Alt+F12; Strg+Alt+F11 holt das Fenster. Vor dem Bauen: läuft das Programm gestoppt, kann es hart beendet werden; läuft der Bereich, erst „Beenden“ (sonst bleibt die virtuelle Anzeige verbunden).
- Kommandozeile: `ds.FullscreenBend.exe ["<Datei>.fb"] [-window "<Titel*>"] [-size <Prozent>]` (auch `/window`, `/size`). Erst die Datei, dann überschreiben `-window`/`-size`.
- Nur eine Instanz je Benutzersitzung (Mutex `Local\ds.FullscreenBend`); ein zweiter Start reicht seine Argumente per Named Pipe `ds.FullscreenBend.<SessionId>` an die laufende Instanz und endet.
- Einstellungen und Log: `%LOCALAPPDATA%\ds.FullscreenBend\settings.json` (Sprache, Explorer, Schließen minimiert, Rahmen, zuletzt genutzte .fb-Dateien (10), aktuelle Konfiguration; geschrieben bei „Anwenden“, „Start“, .fb laden und Ziehen der Grenze), `log.txt` (Zeile: Zeit, Kategorie Verbose/Info/Warning/Error, Text; ein Log ohne Kategorien wird beim Start einmalig nach `log-alt.txt` verschoben; „Log leeren“ leert die Datei). In `settings.json` steht auch die Fenstergröße.
- Unerwartete Fehler im UI-Thread fängt `DispatcherUnhandledException`: Eintrag als Error im Log und in der Fußzeile, das Programm läuft weiter.
- Changelog: `docs\Changelog.md` wird beim Bauen als Ressource `Changelog.md` ins Programm eingebettet (Klick auf die Version).
- `.fb`-Datei: JSON mit `side` (left/right), `percent`, `taskbarOverlap`, `windowTitle`. Dateiendung wird bei jedem Start unter `HKCU\Software\Classes` (ProgId `ds.FullscreenBend.Config`) angemeldet.
- Admin-Teil (startet das Programm selbst per UAC): `--setup <Breite> <Höhe>` (Einstellungsdatei schreiben, Gerät installieren oder neu starten), `--uninstall` (nur Gerät `Root\MttVDD` entfernen).

## Ablauf

- Größe: Breite = Anteil der Hauptmonitorbreite, auf Vielfache von 8 gerundet; Höhe = Monitorhöhe, ohne „Volle Höhe“ die Höhe des Arbeitsbereichs (spart die Taskleiste aus, auch wenn Explorer sie gerade beiseitegeschoben hat und ihre Position außerhalb meldet); Taskleistenposition nur als Rückfall.
- Treiber: Hat die virtuelle Anzeige die Auflösung nicht, wird `vdd_settings.xml` aus der Sicherung `*.before-fullscreenbend` plus genau dieser Auflösung geschrieben (Pfad aus `HKLM\SOFTWARE\MikeTheTech\VirtualDisplayDriver\VDDPATH`, sonst `C:\VirtualDisplayDriver`; Datei für Benutzer schreibbar) und per Pipe `\\.\pipe\MTTVirtualDisplayPipe` mit `RELOAD_DRIVER` neu geladen (ohne Admin). Kommt die Auflösung nicht (15 s), ein zweites Mal neu laden; scheitert auch das, Zustand des Geräts ins Log und „Treiber hängt“ + Knopf „Treiber neu starten“ (Admin-Teil erst auf Klick). Admin-Teil automatisch nur, wenn das Gerät gar nicht installiert ist.
- Verbinden: Adaptername „Virtual Display Driver“ per `ChangeDisplaySettingsEx` (NORESET, dann global übernehmen) außen an alle realen Monitore auf der gewählten Seite setzen (links neben den linkesten / rechts neben den rechtesten, oben bündig) – sonst lehnt Citrix z. B. 2 + 3 ab; Maus erreicht sie nur über den Spiegelbereich; beim Beenden trennen. Der Gerätename (DISPLAYn) wechselt nach jedem Neuladen.
- Fenster: Spiegelfenster + Grenze (6 px, Lasche) als App-Bar; Rahmen als klick-durchlässiges Fenster mit Alpha je Pixel (`UpdateLayeredWindow`), dem Spiegelfenster untergeordnet; „Volle Höhe“ an: Spiegelfenster wird nur dann wieder über die Taskleiste gesetzt, wenn sie in der Z-Reihenfolge davor liegt (Prüfung je Sekunde, höchstens 5× in 30 s) – ständiges Setzen ließ Explorer voll auslasten. Grenze ziehen → halbdurchsichtige Vorschau (klick-durchlässig) mit Prozent und Größe, beim Loslassen neue Breite übernehmen; Maus-Wechsel ruht währenddessen. Beim Anwenden bleiben die alten Fenster (Maus-Wechsel ausgesetzt, Grenze gesperrt) unter einer klick-durchlässigen, ausgegrauten Fläche mit Ladeanimation über dem neuen Bereich; ersetzt wird erst, wenn die neue Größe steht. Scheitert eine neue Breite, wird die vorige noch einmal angewendet (nicht bei hängendem Treiber). Nach Explorer-Neustart (TaskbarCreated) meldet sich das Spiegelfenster neu als App-Bar an.
- Maus-Wechsel (Low-Level-Hook): springt nur, wenn das Vordergrundfenster die virtuelle Anzeige mit mind. 64 × 64 px berührt und an der Stelle das Spiegelfenster oben liegt (`WindowFromPoint`); Klick auf das Spiegelfenster ohne diesen Fokus → Zeiger an die passende Stelle, Klick per `SendInput` dort wiederholen (eigene eingespielte Klicks werden ignoriert); verliert die App den Fokus, kommt der Zeiger bei der nächsten Bewegung zurück. Keine automatische Pause mehr.
- Fenster per Titel: erstes sichtbares Fenster, dessen Titel zum Muster passt (`*` beliebig, ohne Groß/Klein), wird auf die virtuelle Anzeige gesetzt und maximiert (Fenster ohne Titelleiste, z. B. Citrix-Vollbild: nur auf die Anzeigegröße gesetzt); nach 1,5 s geprüft und bis zu 3× nachgesetzt; beim Übernehmen bis 60 s abgewartet.
- Explorer neu starten (Option, Voreinstellung an): nach Start und jeder Größenänderung alle explorer.exe der Sitzung beenden, auf `Shell_TrayWnd` warten (6 s), sonst explorer.exe starten; erst danach Spiegelfenster/App-Bar anlegen.

## Struktur

- `src\ds.FullscreenBend\` – C#-Programm (x64, PerMonitorV2): Hauptfenster WPF, Spiegel-/Grenz-/Rahmenfenster und Fensterauswahl WinForms, alles in der WPF-Nachrichtenschleife. `System.IO` als globales Using im Projekt (WPF nimmt es aus den impliziten Usings).
  - `Program.cs` Start, Admin-Teil, Einzelinstanz; `CommandLine.cs` Kommandozeile und Pipe zur laufenden Instanz.
  - `MainWindow.xaml` + `.xaml.cs` Hauptfenster (Anwenden/Zurücksetzen, Log-Tab mit Filter, Statusrand, Fenstertitel-Warnung alle 2 s, Fenstergröße), Hotkeys; `InfoWindows.cs` Info-Dialog und Changelog; `MainWindow.Diagram.cs` Monitorbild; `Theme.xaml` Farben und Stile; `TrayIcon.cs` Symbol im Infobereich; `WindowPickerDialog.cs` Fensterauswahl; `Texts.cs` Texte Deutsch/Englisch.
  - `Assets\app.svg` Icon-Vorlage, `Assets\app.ico` (16–256 px, aus der SVG per Edge headless gerendert).
  - `AppSettings.cs` Programm-Einstellungen; `BendConfig.cs` Konfiguration (.fb); `FileAssociation.cs` Dateiendung; `Log.cs` Log mit Kategorien.
  - `BendController.cs` Ablauf; `VirtualDisplay.cs` verbinden/trennen; `DriverConfig.cs` Einstellungsdatei, Neuladen; `DriverSetup.cs` Admin-Teil; `NativeSetup.cs` SetupAPI.
  - `DisplayLayout.cs` Geometrie; `MirrorWindow.cs` Spiegelfenster, App-Bar; `SplitterWindow.cs` Grenze mit Lasche; `SplitterPreview.cs` Vorschau beim Ziehen; `BusyOverlay.cs` ausgegraute Fläche mit Ladeanimation; `FrameWindow.cs` Rahmen; `ExplorerRestart.cs` Explorer-Neustart; `DesktopMirror.cs` Aufnahme (DXGI Desktop Duplication) und Darstellung (D3D11);
    `PointerShape.cs` Zeigerbild; `MouseRouter.cs` Maus-Wechsel per Low-Level-Hook; `WindowFinder.cs` Fenster suchen/verschieben; `Native.cs` Win32.
- Pakete (NuGet → `packages\`): Vortice.Direct3D11, Vortice.DXGI, Vortice.D3DCompiler.

## Fallstricke

- `ChangeDisplaySettingsEx` direkt mit `CDS_UPDATEREGISTRY` schlägt beim Verbinden fehl (−1); nur NORESET + globales Übernehmen funktioniert.
- Zu viele Auflösungen in `vdd_settings.xml` (86 getestet) lassen den Treiber abstürzen (Gerätefehler nach dem Start); bis zu 3 zusätzliche gehen.
- Deinstallieren des Geräts trifft auch Cathode (derselbe Treiber).
- Stürzt das Programm ab, bleibt die virtuelle Anzeige verbunden (wird beim nächsten Start neu gesetzt).
- Zeiger, die Pixel invertieren (z. B. Textcursor), erscheinen schwarz.
