// User-facing texts in German and English. Language "System" follows the Windows UI language (German, else English).
// Depends on: nothing.

using System.Globalization;

namespace ds.FullscreenBend;

internal enum AppLanguage
{
    System,
    German,
    English
}

internal static class Texts
{
    private static readonly Dictionary<string, (string German, string English)> Entries = new()
    {
        ["VirtualMonitor"] = ("VIRTUELLER MONITOR", "VIRTUAL MONITOR"),
        ["Side"] = ("Seite", "Side"),
        ["Left"] = ("links", "left"),
        ["Right"] = ("rechts", "right"),
        ["Share"] = ("Anteil der Breite", "Share of width"),
        ["TaskbarOverlap"] = ("Volle Höhe", "Full height"),
        ["FullHeightOnTip"] = ("on – volle Höhe, die Taskleiste wird im Bereich überdeckt", "on – full height, the taskbar is covered in the area"),
        ["FullHeightOffTip"] = ("off – der Bereich endet über der Taskleiste", "off – the area ends above the taskbar"),
        ["On"] = ("on", "on"),
        ["Off"] = ("off", "off"),
        ["Window"] = ("Fenstertitel", "Window title"),
        ["WindowTip"] = ("Titel des Fensters; * steht für beliebigen Text. Passen mehrere Fenster, wird nur das zuerst gefundene genommen. Klick ins Feld öffnet die Auswahl; „Anwenden“ holt das Fenster auf die virtuelle Anzeige.",
            "Window title; * stands for any text. If several windows match, only the first one found is taken. Click into the field to choose; \"Apply\" moves the window onto the virtual display."),
        ["WindowNotFound"] = ("⚠ Kein Fenster „{0}“ gefunden.", "⚠ No window \"{0}\" found."),
        ["ClearLog"] = ("Log leeren", "Clear log"),
        ["ClearLogTip"] = ("Leert die Anzeige und die Datei log.txt.", "Clears the view and the file log.txt."),
        ["SearchLog"] = ("Suchen …", "Search …"),
        ["ClearTitle"] = ("Feld leeren", "Clear"),
        ["App"] = ("APP", "APP"),
        ["Apply"] = ("Anwenden", "Apply"),
        ["ApplyTip"] = ("Übernimmt die Änderungen beider Tabs und holt die App auf die virtuelle Anzeige.",
            "Applies the changes of both tabs and moves the app onto the virtual display."),
        ["Reset"] = ("Zurücksetzen", "Reset"),
        ["ResetTip"] = ("Verwirft die Änderungen und zeigt wieder den angewendeten Stand.", "Discards the changes and shows the applied state again."),
        ["TabLog"] = ("Log", "Log"),
        ["CopyLog"] = ("Kopieren", "Copy"),
        ["OpenLogFolder"] = ("Ordner öffnen", "Open folder"),
        ["InfoTip"] = ("Info", "About"),
        ["ChangelogTip"] = ("Changelog", "Changelog"),
        ["InfoDescription"] = ("Eine beliebige App läuft auf einer eigenen virtuellen Anzeige; ihr Bild erscheint auf einem einstellbaren Teil des Hauptmonitors.",
            "Any app runs on a virtual display of its own; its picture appears on an adjustable part of the main monitor."),
        ["InfoDriver"] = ("Treiber", "Driver"),
        ["InfoSettings"] = ("Einstellungen", "Settings"),
        ["InfoLog"] = ("Log", "Log"),
        ["ChangelogMissing"] = ("Kein Changelog im Programm enthalten.", "No changelog included in the program."),
        ["RestartExplorer"] = ("Explorer neu starten", "Restart Explorer"),
        ["RestartExplorerTip"] = ("Startet Explorer nach „Start“ und jeder Größenänderung neu.", "Restarts Explorer after \"Start\" and every size change."),
        ["CloseMinimizes"] = ("Schließen (✕) minimiert", "Close (✕) minimizes"),
        ["CloseMinimizesTip"] = ("on – ✕ legt das Programm in den Infobereich neben der Uhr; off – ✕ beendet das Programm.",
            "on – ✕ puts the program into the notification area next to the clock; off – ✕ exits the program."),
        ["Frame"] = ("Rahmen", "Frame"),
        ["FrameTip"] = ("Rahmen um den eingeblendeten Bereich auf dem Monitor.", "Frame around the mirrored area on the monitor."),
        ["FrameThin"] = ("Dünn", "Thin"),
        ["FrameGlow"] = ("Leuchtend", "Glowing"),
        ["FrameOff"] = ("Aus", "Off"),
        ["General"] = ("ALLGEMEIN", "GENERAL"),
        ["Hotkeys"] = ("TASTENKÜRZEL", "HOTKEYS"),
        ["HotkeyShow"] = ("Fenster holen", "Show window"),
        ["HotkeyQuit"] = ("Beenden", "Exit"),
        ["TabUse"] = ("Bedienung", "Operation"),
        ["TabSettings"] = ("Einstellungen", "Settings"),
        ["ConfigTip"] = ("Speichert Seite, Anteil, Volle Höhe und Fenstertitel.", "Saves side, share, full height and window title."),
        ["Quit"] = ("Beenden", "Exit"),
        ["QuitTip"] = ("Beenden – beendet das Programm und trennt die virtuelle Anzeige.", "Exit – exits the program and disconnects the virtual display."),
        ["Minimize"] = ("Minimieren", "Minimize"),
        ["Close"] = ("Schließen", "Close"),
        ["Open"] = ("Öffnen", "Open"),
        ["LoadConfigMenu"] = ("Konfiguration laden", "Load configuration"),
        ["Status"] = ("Status", "Status"),
        ["PillActive"] = ("Aktiv · {0} % {1} · {2} × {3}", "Active · {0} % {1} · {2} × {3}"),
        ["PillBusy"] = ("Wird aufgebaut …", "Setting up …"),
        ["PillStopped"] = ("Gestoppt", "Stopped"),
        ["LegendArea"] = ("eingeblendeter Bereich", "mirrored area"),
        ["LegendVirtual"] = ("virtuelle Anzeige", "virtual display"),
        ["LegendTaskbar"] = ("Taskleiste", "taskbar"),
        ["MonitorVirtual"] = ("virtuell", "virtual"),
        ["Start"] = ("Start", "Start"),
        ["Stop"] = ("Stop", "Stop"),
        ["Language"] = ("Sprache", "Language"),
        ["LanguageSystem"] = ("System", "System"),
        ["Config"] = ("KONFIGURATION (.FB)", "CONFIGURATION (.FB)"),
        ["Load"] = ("Laden …", "Load …"),
        ["Save"] = ("Speichern …", "Save …"),
        ["Driver"] = ("TREIBER „VIRTUAL DISPLAY DRIVER“", "DRIVER \"VIRTUAL DISPLAY DRIVER\""),
        ["DriverInstalled"] = ("● installiert", "● installed"),
        ["DriverMissing"] = ("○ nicht installiert", "○ not installed"),
        ["DriverError"] = ("● Fehler", "● error"),
        ["Install"] = ("Installieren", "Install"),
        ["Uninstall"] = ("Treiber deinstallieren", "Uninstall driver"),
        ["UninstallConfirm"] = ("Treiber deinstallieren? Die virtuelle Anzeige wird getrennt. Andere Programme mit diesem Treiber (z. B. Cathode) funktionieren danach nicht mehr.",
            "Uninstall the driver? The virtual display is disconnected. Other programs using this driver (e.g. Cathode) stop working."),
        ["PickTitle"] = ("Fenster auswählen", "Choose window"),
        ["PickPattern"] = ("Fenstertitel (* als Platzhalter):", "Window title (* as wildcard):"),
        ["PickWindows"] = ("Offene Fenster (Klick übernimmt den Titel):", "Open windows (click takes the title):"),
        ["Ok"] = ("OK", "OK"),
        ["Cancel"] = ("Abbrechen", "Cancel"),
        ["ConfigFilter"] = ("FullscreenBend-Konfiguration (*.fb)|*.fb", "FullscreenBend configuration (*.fb)|*.fb"),
        ["StatusActive"] = ("Aktiv: {0} % {1}, virtuelle Anzeige {2} × {3}.", "Active: {0} % {1}, virtual display {2} × {3}."),
        ["StatusReload"] = ("Treiber wird mit {0} × {1} neu geladen …", "Reloading driver with {0} × {1} …"),
        ["StatusInstall"] = ("Treiber wird eingerichtet (Windows fragt nach Administratorrechten) …", "Setting up the driver (Windows asks for administrator rights) …"),
        ["StatusRestart"] = ("Treiber wird neu gestartet (Windows fragt nach Administratorrechten) …", "Restarting the driver (Windows asks for administrator rights) …"),
        ["StatusSetupFailed"] = ("Einrichtung des Treibers abgebrochen oder fehlgeschlagen (Details in log.txt).", "Driver setup cancelled or failed (details in log.txt)."),
        ["StatusNoMode"] = ("Die virtuelle Anzeige bietet {0} × {1} nicht an (Details in log.txt).", "The virtual display does not offer {0} × {1} (details in log.txt)."),
        ["StatusError"] = ("Fehler: {0}", "Error: {0}"),
        ["StatusWindowWait"] = ("Warte auf Fenster „{0}“ …", "Waiting for window \"{0}\" …"),
        ["StatusWindowMoved"] = ("Fenster „{0}“ auf die virtuelle Anzeige gelegt.", "Window \"{0}\" moved to the virtual display."),
        ["StatusWindowMissing"] = ("Kein Fenster „{0}“ gefunden.", "No window \"{0}\" found."),
        ["StatusUninstalled"] = ("Treiber deinstalliert. „Start“ installiert ihn wieder.", "Driver uninstalled. \"Start\" installs it again."),
        ["RestartDriver"] = ("Treiber neu starten", "Restart driver"),
        ["StatusDriverStuck"] = ("Treiber hängt – „Treiber neu starten“ startet ihn neu (Windows fragt nach Administratorrechten).",
            "Driver is stuck – \"Restart driver\" restarts it (Windows asks for administrator rights)."),
        ["StatusApplying"] = ("Wird angewendet …", "Applying …"),
        ["StatusFallback"] = ("Neue Breite nicht möglich – zurück auf {0} %.", "New width not possible – back to {0} %."),
        ["StatusExplorer"] =("Explorer wird neu gestartet …", "Restarting Explorer …"),
        ["StatusInstalled"] =("Treiber eingerichtet.", "Driver set up."),
        ["StatusReady"] = ("Bereit – „Start“ baut den virtuellen Bereich auf.", "Ready – \"Start\" sets up the virtual area."),
        ["StatusStopped"] = ("Gestoppt – virtuelle Anzeige getrennt.", "Stopped – virtual display disconnected."),
        ["StatusSaved"] = ("Angewendet; Seite, Anteil und App wirken beim nächsten „Start“.", "Applied; side, share and app take effect on the next \"Start\"."),
        ["StatusUninstallFailed"] = ("Deinstallation abgebrochen oder fehlgeschlagen (Details in log.txt).", "Uninstall cancelled or failed (details in log.txt)."),
        ["StatusConfigLoaded"] = ("Konfiguration geladen: {0}", "Configuration loaded: {0}"),
        ["StatusConfigSaved"] = ("Konfiguration gespeichert: {0}", "Configuration saved: {0}"),
        ["StatusConfigError"] = ("Konfiguration nicht lesbar: {0}", "Configuration not readable: {0}")
    };

    public static AppLanguage Language { get; set; } = AppLanguage.System;

    public static bool IsGerman => Language == AppLanguage.German
        || (Language == AppLanguage.System && CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de");

    public static string Get(string key, params object[] args)
    {
        if (!Entries.TryGetValue(key, out var entry))
            return key;

        var text = IsGerman ? entry.German : entry.English;
        return args.Length == 0 ? text : string.Format(text, args);
    }
}
