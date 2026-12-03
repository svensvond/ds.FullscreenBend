# ds.FullscreenBend

Version 0.3.2-alpha – determ sense

Eine beliebige App (z. B. eine Citrix-Sitzung im Vollbild) läuft auf einer virtuellen Anzeige; ds.FullscreenBend zeigt deren Bild auf einem einstellbaren Teil des Hauptmonitors. Daneben bleibt Platz für lokale Programme, die Maus wechselt nahtlos zwischen beiden.

## Funktionen

- Grafische Oberfläche mit Tabs „Bedienung“, „Einstellungen“ und „Log“ (farbig, nach Kategorie und Text filterbar, leerbar), Monitorbild; Fenster frei ziehbar; Änderungen wirken mit „Anwenden“, „Zurücksetzen“ verwirft sie; Info und Changelog per Klick auf Name bzw. Version; Symbol im Infobereich mit Menü.
- Eigene virtuelle Anzeige: Treiber im Programm installieren, neu starten und deinstallieren; die Anzeige hängt außen auf der gewählten Seite und wird beim Start verbunden, beim Stop/Beenden getrennt.
- Start/Stop in der Titelleiste; per Kommandozeile oder .fb-Datei startet der Bereich sofort.
- Maus wechselt nur, wenn die App auf der virtuellen Anzeige den Fokus hat; ein Klick in den Bereich gibt ihn ihr.
- Seite (links/rechts) und Anteil der Breite (10–95 %); die Grenze lässt sich auch direkt am Bildschirm an einer Lasche ziehen. Während eine neue Größe aufgebaut wird, ist der Bereich ausgegraut mit Ladeanimation.
- Schalter „Volle Höhe“: Bereich endet über der Taskleiste oder verdeckt sie.
- Rahmen um den Bereich: Dünn, Leuchtend oder Aus.
- Option „Explorer neu starten“ nach Start und jeder Größenänderung.
- Fenster per Titel (mit `*`) auf die virtuelle Anzeige holen – per Auswahl (Klick ins Feld) oder Kommandozeile; Warnung, wenn gerade kein Fenster passt.
- Einrichtung als `.fb`-Datei speichern und laden (zuletzt genutzte in den Einstellungen, auch per Doppelklick).
- Schließen (✕) legt das Programm wahlweise in den Infobereich; Beenden über das rote ⏻ unten rechts.
- Oberfläche Deutsch / English / System.

## Technik

C#, .NET 8 (WPF-Oberfläche), Direct3D 11 / DXGI Desktop Duplication; virtueller Anzeigetreiber „Virtual Display Driver“ (MIT).

## Schnellstart

1. `build.cmd`
2. `publish\ds.FullscreenBend.exe` starten, „Start“ drücken, bei Bedarf (Treiber-Installation) Admin-Abfrage bestätigen.
3. Fenster wählen oder per Kommandozeile: `ds.FullscreenBend.exe -window "Titel*" -size 70`. Beenden: rotes ⏻ unten rechts, Tray-Menü oder Strg+Alt+F12.

Details: [docs/Developer.md](docs/Developer.md), [docs/Concept.md](docs/Concept.md).
