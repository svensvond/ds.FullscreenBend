# Konzept – ds.FullscreenBend

## 1. Ziel

Eine beliebige App (Ausgangsfall: Citrix-Sitzung im Vollbild) soll nur einen festgelegten Teil des Hauptmonitors belegen und diesen für einen ganzen Monitor halten. Daneben bleibt lokal Platz zum Arbeiten. Bei Citrix funktioniert so Fenster-Teilen (Andocken) in der Sitzung weiter.

## 2. Kernbereiche

### 2.1 Virtueller Bereich

- Unabhängig von Citrix: funktioniert für jede App. Ausgangsfall Citrix muss im Vollbild laufen, nur dort bietet der Desktop Viewer „virtuelle Monitore“.
- Weg: Ein virtueller Anzeigetreiber („Virtual Display Driver“, signiert, wie in Cathode 1.0.6) stellt Windows eine zusätzliche Anzeige bereit, so groß wie der virtuelle Bereich (z. B. 2688 × 2160 = 70 % der 4K-Breite). Die App läuft darauf ganz normal, auch im Vollbild.
- Ein randloses Fenster zeigt das Bild der virtuellen Anzeige auf dem eingestellten Anteil des 4K-Monitors (links/rechts einstellbar). Lokale Fenster nutzen den Rest; maximierte lokale Fenster füllen nur den Rest.
- Apps kommen auf die virtuelle Anzeige, indem man sie in den virtuellen Bereich zieht oder per Fenstertitel (Einstellungsfenster, Kommandozeile).
- Maus: Hat die App auf der virtuellen Anzeige den Fokus und fährt die Maus in den sichtbaren Bereich, springt sie an die entsprechende Stelle der virtuellen Anzeige; die App bekommt echte Eingaben, die Tastatur folgt dem angeklickten Fenster. Am Rand zur lokalen Seite springt sie zurück. Ohne Fokus bleibt der Zeiger lokal; ein Klick in den Bereich gibt der App den Fokus. Liegt ein anderes Fenster über dem Bereich, springt die Maus dort nicht. Keine automatische Pause: Schließen oder Verschieben der App lässt den Bereich stehen.
- Bildaufnahme über die Grafikkarte, volle Auflösung, nur bei Änderung. Den Mauszeiger zeichnet das Fenster selbst.
- Verworfen: Monitor-Abfragen im Citrix-Prozess abfangen (Eingriff in Citrix); Fenster nach dem Wechsel ins Vollbild per Programm verkleinern (funktioniert nicht).
- Andere Monitore bleiben unverändert.
- Die virtuelle Anzeige verwaltet das Programm selbst: Treiber installieren, verbinden, Auflösung passend zum Anteil setzen, anordnen. Kein Cathode nötig.
- Technik: C#-Tool, .NET 8.
- Die virtuelle Anzeige hängt außen auf der gewählten Seite (links/rechts), oben bündig, damit Citrix sie mit dem Monitor daneben kombinieren kann; für den Nutzer ist sie kein eigener Monitor.
- Ein Rahmen markiert den eingeblendeten Bereich (Dünn / Leuchtend / Aus).
- Bedienung: grafisches Hauptfenster (WPF, dunkel, angelehnt an den YouTube Manager) mit eigenem Icon, frei ziehbar (Mindestgröße). Tabs „Bedienung“ (Monitorbild, Seite, Anteil, Volle Höhe, App mit Fenstertitel), „Einstellungen“ (Sprache, Schließen minimiert, Rahmen, Explorer, Treiber, .fb mit zuletzt genutzten, Tastenkürzel) und „Log“ (Zeit, [KATEGORIE] farbig, Werte hervorgehoben; Kategorien einzeln filterbar, Suche, „Log leeren“); Fenster frei ziehbar, Größe wird gemerkt; Fenstertitel per Klick ins Feld wählbar, gelbe Warnung, wenn kein Fenster passt; Start/Stop und Status (mit laufendem Rand, solange aktiv) in der Titelleiste, Klick auf den Namen zeigt Info, auf die Version den Changelog; Fußzeile mit „Zurücksetzen“, „Anwenden“ und rotem ⏻. Änderungen in beiden Tabs wirken erst mit „Anwenden“ (holt auch die App); das Ziehen der Grenze wirkt sofort. Während eine neue Größe angewendet wird, bleibt der alte Bereich stehen, der neue ist ausgegraut mit Ladeanimation; scheitert sie, kommt die alte zurück. ✕ legt das Programm in den Infobereich (abschaltbar); Tray-Menü: Öffnen, Start/Stop, Konfigurationen, Beenden. Strg+Alt+F11 holt das Fenster, Strg+Alt+F12 beendet.

## 3. Umgebung (vorgefunden 03.12.2026)

- Monitore: links 2560×1440, rechts (Haupt) 3840×2160.
- Citrix Workspace App 25.8.10, neuer Desktop Viewer; das Vollbild-Fenster liegt aktuell über beiden Monitoren.
- Alle Citrix-Programme sind 32 Bit. Zwei sind beteiligt:
  - Desktop Viewer (.NET 8): legt Größe und Lage des Vollbild-Fensters fest; fragt Monitore, Monitor-Infos und Bildschirmmaße ab. Kennt eine eigene Monitor-Auswahl für Vollbild (eigenes Layout).
  - Sitzungs-Engine (WFICA32): meldet dem Server die Monitore der Sitzung; fragt Monitore, Monitor-Infos, Bildschirmmaße, Anzeige-Einstellungen, Anzeige-Topologie und Arbeitsbereich ab.
- Visual Studio 2026 Community mit C++-Werkzeugen vorhanden.
- Virtual Display Driver über Cathode 1.0.6 installiert; Citrix im gespiegelten Bild sichtbar (getestet von Sven).
