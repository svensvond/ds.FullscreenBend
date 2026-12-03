# Tests

a) Einrichten, virtuelle Anzeige, Treiber hängt (0.2.0, 0.2.1, 0.2.3, 0.2.7, 0.2.8, 0.3.0, 0.3.1)
   - Wo: `publish\ds.FullscreenBend.exe` starten, Tab „Bedienung“, „Start“ in der Titelleiste.
   - Tun: Seite „links“, „Start“; in den Windows-Anzeigeeinstellungen nachsehen; in Citrix „Benutzerdefiniertes Layout“ 2 + 3 wählen. Dann Seite „rechts“ und „Anwenden“, wieder nachsehen, in Citrix 1 + 3 wählen. Anteil mehrmals ändern; „Beenden“.
   - Erwartet: Bei „links“ liegt die virtuelle Anzeige links neben Monitor 2, bei „rechts“ rechts neben Monitor 1, jeweils oben bündig; das Monitorbild im Tab zeigt dieselbe Lage. Citrix nimmt die Kombination an. Keine Admin-Abfrage beim Ändern. Kommt der Treiber einmal nicht zurück: Fußzeile „Treiber hängt …“, ↻ in „Einstellungen“ → „Treiber“ startet ihn neu (Abfrage erst auf Klick). Nach „Beenden“ ist die Anzeige weg.
   - Von mir geprüft: Bauen ohne Fehler; Monitorbild zeigt die virtuelle Anzeige links neben 2. Verbinden auf der Seite nicht live.
   Ergebnis:

b) Spiegelbild, Maus-Wechsel bei Fokus (0.1.0, 0.2.0, 0.2.7, 0.2.9, 0.3.1)
   - Wo: Programm läuft; Citrix im Vollbild auf die virtuelle Anzeige (Monitor 3) legen.
   - Tun: Ein lokales Fenster anklicken, dann die Maus über den Bereich bewegen. In den Bereich klicken, in Citrix tippen, Maus in den lokalen Teil, zum rechten Rand des 4K-Monitors und zum linken Monitor. Ein lokales Fenster teilweise über den Bereich schieben und mit Citrix-Fokus die Maus über diese Stelle bewegen. Alt+Tab zu einem lokalen Programm. Citrix auf Monitor 1/2 verschieben, dann schließen.
   - Erwartet: Ohne Citrix-Fokus bleibt der Zeiger normal über dem Bereich (kein Sprung). Der erste Klick in den Bereich gibt Citrix den Fokus und landet an der richtigen Stelle; danach wechselt die Maus nahtlos, Bild scharf und flüssig, Zeiger im Bild sichtbar. Über einem fremden Fenster im Bereich springt der Zeiger nicht. Nach Alt+Tab kommt der Zeiger bei der nächsten Bewegung zurück. Verschieben oder Schließen von Citrix lässt Bereich, Rahmen und Grenze stehen (keine Pause mehr).
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

c) Oberfläche, Start/Stop, Anwenden/Zurücksetzen, Fenstergröße (0.2.0, 0.2.2, 0.2.3, 0.2.4, 0.3.0, 0.3.1, 0.3.2)
   - Wo: Hauptfenster „ds.FullscreenBend“.
   - Tun: Programm starten; alle drei Tabs ansehen. Seite „rechts“, Anteil 60 %, in „Einstellungen“ Rahmen „Leuchtend“ – dann „Zurücksetzen“; dasselbe noch einmal und „Anwenden“ – auch mit laufendem Bereich und Rahmen „Dünn“. Fenster am Rand größer ziehen. Programm beenden und neu starten. „Start“, „Stop“, „Start“; Maus über Beschriftungen und das rote ⏻ halten.
   - Erwartet: Dunkles Fenster ohne Seitenleiste, Version 0.3.2-alpha; lässt sich größer ziehen (nicht kleiner als zu Beginn), Größe bleibt nach Neustart. „Anwenden“ schließt das Programm nie. Änderungen wirken erst mit „Anwenden“ (großer blauer Knopf unten rechts); „Zurücksetzen“ ist nur bei Änderungen aktiv und stellt den angewendeten Stand wieder her. Angewendete Werte bleiben nach Neustart erhalten. Bei laufendem Bereich holt „Anwenden“ auch die App. Status oben „Gestoppt“ / „Aktiv · 60 % rechts · …“ mit grünem Lichtstreifen, der um die Anzeige läuft, solange der Bereich läuft. „Beenden“ ist nur ein rotes ⏻ mit Hinweis.
   - Von mir geprüft: Bauen ohne Fehler; Tabs „Bedienung“, „Einstellungen“, „Log“ per Screenshot geprüft. Anwenden, Start/Stop und Lichtstreifen nicht live.
   Ergebnis:

d) Volle Höhe, Explorer-Last (0.2.2–0.2.6, 0.3.1)
   - Wo: Tab „Bedienung“, Schalter „Volle Höhe“.
   - Tun: Schalter aus, „Start“; dann Schalter an + „Anwenden“, wieder aus + „Anwenden“, wieder an + „Anwenden“; Task-Manager offen lassen, eine Minute arbeiten, Windows-Taste drücken.
   - Erwartet: Jedes „Anwenden“ baut den Bereich neu auf (ausgegraut mit Ladeanimation), die App passt sich der neuen Höhe an; Explorer bleibt ruhig. Aus: Bereich endet über der Taskleiste. An: Bereich volle Höhe und über der Taskleiste; nach der Windows-Taste kehrt der Bereich binnen einer Sekunde nach vorn zurück.
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

e) Fenster per Titel (0.2.2, 0.2.5, 0.3.1, 0.3.2)
   - Wo: Tab „Bedienung“ → „App“; PowerShell.
   - Tun: Maus über das Feld halten; ins Feld klicken, im Dialog „editor*“ tippen, einen Eintrag der Liste anklicken, OK, „Anwenden“. Einen Titel eintragen, zu dem kein Fenster offen ist; dann das Fenster öffnen. ✕ neben dem Feld. Bei laufendem Programm `publish\ds.FullscreenBend.exe -window "adz*" -size 70`; Programm beenden und denselben Befehl erneut.
   - Erwartet: Hinweis erklärt * und „nur das zuerst gefundene“. Klick ins Feld öffnet die Auswahl (kein Knopf „Auswählen …“ mehr); Tippen filtert die Liste, Klick in der Liste setzt den Titel ins Eingabefeld. Nach „Anwenden“ liegt das Fenster auf der virtuellen Anzeige. Ohne passendes Fenster gelbe Warnung unter dem Feld, sie verschwindet binnen 2 s, wenn das Fenster aufgeht. Der Befehl stellt 70 % ein und holt das erste passende Fenster.
   - Von mir geprüft: Bauen ohne Fehler; nicht angesehen, nicht live.
   Ergebnis:

f) Grenze ziehen, Ladeanimation (0.2.2, 0.2.6, 0.3.1)
   - Wo: Innerer Rand des virtuellen Bereichs; Citrix im Vollbild auf der virtuellen Anzeige.
   - Tun: Lasche ziehen, loslassen; gleich danach erneut versuchen zu ziehen; das Ganze mehrmals schnell hintereinander.
   - Erwartet: Beim Ziehen blaue Vorschau mit „Prozent · Breite × Höhe“. Nach dem Loslassen bleibt der alte Bereich sichtbar, der neue Bereich ist ausgegraut mit drehendem Kreis, Anteil, Auflösung und dem aktuellen Schritt; die Lasche lässt sich solange nicht ziehen. Danach Bereich mit neuem Anteil, Citrix füllt ihn aus; Regler und Monitorbild folgen. Der Bereich verschwindet nie ganz; klappt eine Breite nicht, kommt die alte zurück (Fußzeile nennt es).
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

g) Sprache (0.2.2, 0.3.0, 0.3.1)
   - Wo: Tab „Einstellungen“ → „Sprache“.
   - Tun: English wählen + „Apply“, dann Deutsch + „Anwenden“, dann System + „Anwenden“; Programm neu starten.
   - Erwartet: Alle Texte wechseln mit „Anwenden“, auch Tabs, Tray-Menü und Tastenkürzel (Ctrl/Strg); Auswahl bleibt nach Neustart.
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

h) Konfigurationen (.fb) (0.2.2, 0.3.0, 0.3.1)
   - Wo: Tab „Einstellungen“ → „Konfiguration (.fb)“; Explorer.
   - Tun: Werte einstellen, „Speichern …“; Werte ändern, eine Datei in der Liste anklicken; „Laden …“ mit einer anderen Datei; Programm beenden, Doppelklick auf eine Datei.
   - Erwartet: Gespeicherte und geladene Dateien stehen als Liste über „Laden …“/„Speichern …“ (zuletzt genutzte zuerst, Name ohne Endung, Pfad beim Darüberfahren). Klick stellt Seite, Anteil, Volle Höhe und Fenstertitel wieder her und wendet sie sofort an. Doppelklick startet das Programm mit der Datei.
   - Von mir geprüft: Bauen ohne Fehler; Liste per Screenshot geprüft; nicht live.
   Ergebnis:

i) Treiber (0.2.2, 0.3.0)
   - Wo: Tab „Einstellungen“ → „Treiber“.
   - Tun: Papierkorb, Hinweis bestätigen, Admin-Abfrage bestätigen; danach „Installieren“, Admin-Abfrage bestätigen; ↻ drücken.
   - Erwartet: Installiert: „● installiert“ mit ↻ und Papierkorb; nicht installiert: „○ nicht installiert“ nur mit „Installieren“. ↻ startet den Treiber neu (Admin-Abfrage). Danach baut „Start“ den Bereich wieder auf.
   - Von mir geprüft: Bauen ohne Fehler; Anzeige „installiert“ mit beiden Symbolen per Screenshot geprüft; Aktionen nicht live (brauchen Admin).
   Ergebnis:

j) Explorer neu starten (0.2.6, 0.3.1)
   - Wo: Tab „Einstellungen“, Schalter „Explorer neu starten“ (Voreinstellung on).
   - Tun: Schalter on + „Anwenden“, „Start“; Grenze ziehen; „Volle Höhe“ umlegen + „Anwenden“; dann Schalter off + „Anwenden“ und Grenze erneut ziehen.
   - Erwartet: Bei on nach „Start“ und jeder Größenänderung Fußzeile „Explorer wird neu gestartet …“, Taskleiste kurz weg und wieder da. Bei off kein Neustart.
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

k) Schließen, Infobereich, Beenden (0.3.0, 0.3.1)
   - Wo: ✕ in der Titelleiste; Symbol im Infobereich neben der Uhr; rotes ⏻ unten rechts.
   - Tun: „Start“, dann ✕; Rechtsklick auf das Symbol, Menü ansehen, „Stop“/„Start“, eine Konfiguration; Doppelklick aufs Symbol; in „Einstellungen“ „Schließen (✕) minimiert“ off + „Anwenden“, ✕; Programm neu starten, „Beenden“.
   - Erwartet: Mit on verschwindet das Fenster, der Bereich läuft weiter, das Symbol bleibt. Menü: Status, „Öffnen“, „Start“/„Stop“, „Konfiguration laden“ mit den Dateien, „Beenden“ – alle wirken. Doppelklick holt das Fenster. Mit off beendet ✕ das Programm. Das rote ⏻ (Hinweis „Beenden – …“) beendet das Programm samt virtueller Anzeige; das Symbol verschwindet.
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

l) Icon (0.3.0)
   - Wo: Titelleiste, Taskleiste, Infobereich, Explorer (`publish\ds.FullscreenBend.exe`).
   - Tun: Programm starten, Icons ansehen.
   - Erwartet: Überall das Icon A2 „Glas mit Tiefe“ (Monitor mit hellem Bereich und Biegepfeil), scharf auch klein.
   - Von mir geprüft: Icon-Datei 16–256 px erzeugt; Titelleiste per Screenshot geprüft.
   Ergebnis:

m) Rahmen um den Bereich (0.3.0, 0.3.1)
   - Wo: Tab „Einstellungen“ → „Rahmen“; 4K-Monitor.
   - Tun: „Start“; „Dünn“, „Leuchtend“, „Aus“ nacheinander wählen, jeweils „Anwenden“; in den Bereich klicken.
   - Erwartet: Dünn: blaue 2-px-Linie um den Bereich; Leuchtend: türkiser Rand mit Leuchten nach innen; Aus: kein Rahmen – wirkt mit „Anwenden“. Klicks gehen durch den Rahmen.
   - Von mir geprüft: Bauen ohne Fehler; nicht live.
   Ergebnis:

n) Tab „Log“ (0.3.1, 0.3.2)
   - Wo: Tab „Log“; Ordner mit log.txt.
   - Tun: 0.3.2 zum ersten Mal starten, Ordner öffnen; „Start“, Grenze ziehen; Chips Verbose/Info/Warning/Error an- und abschalten; im Suchfeld „Explorer“ tippen; „Kopieren“ und in einen Editor einfügen; „Log leeren“.
   - Erwartet: Im Ordner liegt log-alt.txt, das neue Log beginnt leer. Zeilen wie in der Vorlage: Zeit grau, [KATEGORIE] farbig (Verbose grau, Info grün, Warning gelb, Error rot), Text normal, Zahlen grün und Namen in „…“ hellblau. Neue Zeilen erscheinen sofort unten. Chips und Suche filtern sofort; Verbose ist anfangs aus. „Kopieren“ übernimmt die angezeigten Zeilen, „Log leeren“ leert Anzeige und log.txt.
   - Von mir geprüft: Bauen ohne Fehler; 0.3.1-Ansicht per Screenshot, 0.3.2 nicht angesehen.
   Ergebnis:

o) Info-Dialog und Changelog (0.3.1)
   - Wo: Titelleiste: „ds.FullscreenBend“ und Versionsnummer.
   - Tun: Auf den Namen klicken, Dialog ansehen, mit Esc schließen; auf die Version klicken, scrollen, mit ✕ schließen.
   - Erwartet: Info: Icon, Name, Version, Kurzbeschreibung, © determ sense, Treiber „Virtual Display Driver 25.7.23 (MikeTheTech, MIT)“, Pfade von Einstellungen und Log. Changelog: Versionen mit Überschriften, Tags FIX rot, CHANGE gelb, NEW grün; neueste Version oben.
   - Von mir geprüft: Bauen ohne Fehler; Dialoge nicht angesehen.
   Ergebnis:
