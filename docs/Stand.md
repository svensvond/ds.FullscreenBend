# Stand

## Aktueller Stand

0.3.2-alpha – ds.FullscreenBend: eine beliebige App auf einer eigenen virtuellen Anzeige, gespiegelt auf einen einstellbaren Teil des 4K-Monitors.

- 0.3.2 gebaut (nicht angesehen, nicht live getestet): Absturz bei „Anwenden“ behoben, unerwartete Fehler beenden das Programm nicht mehr; Log wie Vorlage mit Kategorie-Chips, Suche und „Log leeren“, altes Log → log-alt.txt; Fenster frei ziehbar; Fenstertitel per Klick ins Feld, gelbe Warnung ohne passendes Fenster.
- 0.3.1 gebaut, nicht live getestet.

Als Nächstes:
- Sven testet 0.3.2 (Tests.md c, e, n zuerst) und 0.3.1 (b, f, o) – 15 Tests warten auf Abnahme.
- Danach: mehr Bedienung über Tray (Plan „Später“).

## Eingang


## Offene Fragen

1. CHANGE Treiber-Ordner flacher (Punkt i)
   - Soll der Treiber nach driver\25.7.23\ (vier Dateien + Zip) umziehen?
   Antwort:


## Details (0.3.3)

### FIX

e) FIX Fenster lassen sich nicht mehr in den virtuellen Bereich ziehen (Concept 2.1, Plan 0.3.3 e)
   - Status: in Arbeit
   - Was: Anfangs konnte man ein Fenster in den Bereich ziehen und es landete auf der virtuellen Anzeige; seit der Maus-Steuerung nach Fokus (0.3.1) geht das nicht mehr. Ursache im Code bestätigt: Beim Ziehen hat das gezogene Fenster den Fokus, liegt aber noch nicht auf der virtuellen Anzeige und verdeckt den Bereich, daher springt die Maus nicht. Künftig springt die Maus, sobald ein gezogenes Fenster mit der Maus in den Bereich kommt; das Fenster folgt auf die virtuelle Anzeige.

### CHANGE

a) CHANGE Alle Aktionen in die Fußzeile, Knöpfe mit Symbolen (Concept 2.1, Plan 0.3.3 a)
   - Status: baubereit
   - Mockup: http://127.0.0.1:8779/app-hq3.html (Fußzeile)
   - Was: Start/Stop wandert aus der Titelleiste in die Fußzeile zu Anwenden, Zurücksetzen und Beenden. Alle Knöpfe nur als Symbole im gleichen Stil, Text im Hinweis.
   - Entschieden: Runde 1 (footer.html, mit Beschriftungen) verworfen. Start/Stop ist ein Knopf, das Symbol wechselt nur zwischen ▶ und ■ (kein Pause-Zustand). Anordnung 2 aus Runde 2 (footer2.html): Beenden links, rechts Zurücksetzen, Anwenden, Trennstrich, Start/Stop. Der Beenden-Knopf wird neu gestaltet: abgesetzt, unauffällig, rot erst beim Darüberfahren. Runden 3 und 4 (footer3.html, footer4.html) verworfen: keine runden Knöpfe, keine Symbole mit Kreis, kein Leuchten beim Darüberfahren. Ganz andere Symbole als bisher. Runden 5 und 6 (footer5.html, footer6.html) aufgegangen in Punkt c: Knöpfe in der Akzentfarbe im Stil von ds.HQ (dunkle Fläche, Rahmen und Symbol in der Akzentfarbe).

b) CHANGE Ladeanimation bleibt, bis alles wirklich fertig ist (Concept 2.1, Plan 0.3.3 b)
   - Status: in Arbeit
   - Was: Heute verschwindet die Ladeanimation, sobald der neue Bereich angelegt ist; danach lädt der Explorer noch weiter und die App wird erst noch auf die virtuelle Anzeige gesetzt. Künftig bleibt sie stehen, bis
     - der Explorer fertig neu gestartet ist (nur wenn „Explorer neu starten“ an ist) und
     - die App auf der virtuellen Anzeige liegt und sie ausfüllt (nur wenn ein Fenstertitel eingetragen ist),
     - höchstens so lange, wie heute auf das Fenster gewartet wird; der Schritt steht jeweils in der Animation.

c) CHANGE Ganzes Fenster im Design von ds.HQ (Concept 2.1, Plan 0.3.3 c)
   - Status: baubereit
   - Mockup: http://127.0.0.1:8779/app-hq3.html
   - Was: Kopf, Reiter, Karten, Schalter, Log-Filter und Knöpfe wie in ds.HQ: dunkles Blau, Programmname zweifarbig, Zustand groß in Grün mit Angaben dahinter, aktiver Reiter in Akzentfarbe gefüllt, Filter als Pillen, Knöpfe mit Rahmen und Symbol in Akzentfarbe.
   - Entschieden: Knopfform abgerundetes Quadrat (app-hq.html, Form 2). Runde 1 (app-hq.html) noch zu weit weg: nah am Original ds.HQ bleiben, mehr Richtung Web.
   - Entschieden: Runde 2 (app-hq2.html) mit dem bisherigen Design mischen: eigene Titelleiste wie bisher (Logo, Name, Version, Zustand, eigene Fensterknöpfe), kein Windows-Rahmen.
   - Entschieden: zusätzlich Vorlage Glas-Design: mehr Transparenz (Fenster durchscheinend mit Unschärfe, Flächen halbtransparent), mehr Rundung (Flächen, Reiter und Auswahlen als Pillen). Durchscheinen mit Unschärfe über die Windows-11-Fensterhintergründe – Vermutung, wird vor dem Bau geprüft.
   - Entschieden: Runde 3 (app-hq3.html) passt. Die Zustands-Pille zeigt nur „AKTIV“ bzw. „Gestoppt“, ohne Seite, Anteil und Größe; statt des umlaufenden Rands läuft eine kleine grüne Herzschlag-Linie vor „AKTIV“ (status-badge.html, Vorschlag 5).
   - Entschieden: Versionsnummer raus aus der Titelleiste. Sie steht im Info-Fenster (Klick auf Logo oder Namen), von dort öffnet „Changelog“ die Änderungen.
   - Entschieden: Zustands-Pille rechts vor den Fensterknöpfen.
   - Entschieden: „Log leeren“ als Symbol-Knopf (Liste mit Kreuz), Text im Hinweis.
   - Entschieden: Reiterwechsel animiert: die gefüllte Pille gleitet zum neuen Reiter, der Inhalt blendet mit leichtem Schieben ein.

g) CHANGE Auswahl des Fenstertitels als Dialog im neuen Design (Concept 2.1, Plan 0.3.3 g)
   - Status: baubereit
   - Mockup: http://127.0.0.1:8779/app-hq3.html (Klick ins Feld „Fenstertitel“)
   - Was: Klick ins Feld öffnet einen Dialog im Design von Punkt c. Man kann sofort tippen; die Liste darunter zeigt die offenen Fenster, gefiltert nach der Eingabe, ein Klick übernimmt einen Titel. Enter bestätigt, Esc bricht ab.

h) CHANGE Alle Dokumente des Projekts auf Englisch (Plan 0.3.3 h)
   - Status: baubereit
   - Was: README und alle Dateien unter docs auf Englisch übersetzen und künftig auf Englisch führen; Programmtexte bleiben Deutsch/Englisch.

i) CHANGE Treiber-Ordner flacher (Plan 0.3.3 i)
   - Was: Heute liegt der Treiber unter driver\VirtualDisplayDriver-25.7.23\files\VirtualDisplayDriver\ (Ordner je Version, darin die heruntergeladene Zip und der entpackte Inhalt in zwei weiteren Ebenen). Vorschlag: driver\25.7.23\ mit den vier Treiberdateien und der Zip daneben.

### NEW

d) NEW Akzent- und Grundfarbe in den Einstellungen wählbar (Concept 2.1, Plan 0.3.3 d)
   - Status: baubereit
   - Mockup: http://127.0.0.1:8779/app-hq3.html (Reiter Einstellungen)
   - Was: Einstellungen → Allgemein → Akzentfarbe und Grundfarbe (Hintergrund, Flächen, Linien), Auswahl aus Farbfeldern; wirkt sofort auf das ganze Fenster.
   - Entschieden: Akzentfarbe Standard Orange, Grundfarbe Standard Graphit. Das Programm-Symbol ist ebenfalls in der Akzentfarbe: in der Titelleiste, in der Taskleiste und im Infobereich (die Datei-Ansicht der .exe bleibt fest).
