# Changelog

## 0.3.2-alpha

### FIX

1. FIX Log zeigt keine Kategorien: Beim ersten Start wird das alte Log ohne Kategorien in log-alt.txt umbenannt; das neue Log enthält nur Zeilen mit Kategorie.
2. FIX Absturz bei „Anwenden“: Mit laufendem Bereich und sichtbarem Rahmen schloss sich das Programm beim Klick auf „Anwenden“. Behoben; zusätzlich beendet ein unerwarteter Fehler das Programm nicht mehr, sondern erscheint als Error im Log und in der Fußzeile.

### CHANGE

1. CHANGE Log farbig wie Vorlage und filterbar: Jede Zeile zeigt Zeit (grau), [KATEGORIE] (farbig) und Text; Zahlen, Größen und Namen in Anführungszeichen sind hervorgehoben. Kategorien lassen sich einzeln an- und abschalten (Verbose ist anfangs aus), dazu ein Suchfeld.
2. CHANGE Hauptfenster frei ziehbar: Breite und Höhe lassen sich ziehen (die bisherige Größe ist die kleinste), der Log nutzt die ganze Fläche; die Größe bleibt nach dem Neustart erhalten.
3. CHANGE Fenstertitel: Klick ins Feld öffnet die Auswahl mit Eingabefeld (* als Platzhalter, Klick in der Liste übernimmt den Titel); „Auswählen …“ entfällt. Der Hinweis erklärt * und dass nur das zuerst gefundene Fenster genommen wird. Passt gerade kein Fenster, steht darunter eine gelbe Warnung (geprüft alle 2 s).

### NEW

1. NEW Knopf „Log leeren“: leert die Anzeige und die Datei log.txt.

## 0.3.1-alpha

### FIX

1. FIX Grenze ziehen: Bereich verschwindet nicht mehr: Nach dem Loslassen bleibt der bisherige Bereich stehen, bis die neue Breite fertig ist; erst dann wird umgeschaltet. Klappt die neue Breite nicht, kommt die alte zurück (Fußzeile „Neue Breite nicht möglich – zurück auf … %“). Während der Umstellung lässt sich die Grenze nicht ziehen.

### CHANGE

1. CHANGE Block „App“: „Fenster“ heißt „Fenstertitel“, ein ✕ leert das Feld. „Jetzt holen“ entfällt – das erledigt jetzt „Anwenden“.
2. CHANGE Maus wechselt nur bei Fokus, keine automatische Pause mehr: Der Zeiger springt nur auf die virtuelle Anzeige, wenn die App dort den Fokus hat und an der Stelle kein anderes Fenster über dem Bereich liegt. Ein Klick in den Bereich gibt der App den Fokus; verliert sie ihn, kommt der Zeiger zurück. Schließen oder Verschieben der App lässt den Bereich stehen.
3. CHANGE Seitenleiste entfernt: Das Fenster ist schmaler; die zuletzt genutzten Konfigurationen stehen im Tab „Einstellungen“ unter „Konfiguration (.fb)“ neben „Laden …“ und „Speichern …“.
4. CHANGE „Beenden“ als rotes Symbol: Unten rechts nur noch ⏻ in Rot, der Text steht im Hinweis.

### NEW

1. NEW „Anwenden“ und „Zurücksetzen“: Änderungen in „Bedienung“ und „Einstellungen“ wirken erst mit dem großen Knopf „Anwenden“ unten rechts; er holt auch die App auf die virtuelle Anzeige. „Zurücksetzen“ verwirft die Änderungen. Das Ziehen der Grenze wirkt weiter sofort.
2. NEW Ladeanimation: Nach dem Loslassen der Grenze, bei „Anwenden“ und bei „Start“ ist der neue Bereich ausgegraut und zeigt einen drehenden Kreis mit Anteil, Auflösung und dem aktuellen Schritt.
3. NEW Tab „Log“: zeigt das Log laufend und farbig (Verbose grau, Info normal, Warning gelb, Error rot); wählbar, ab welcher Kategorie angezeigt wird; „Kopieren“ und „Ordner öffnen“.
4. NEW Laufender Rand an der Statusanzeige: Solange der Bereich läuft, wandert ein grüner Lichtstreifen um die Anzeige oben.
5. NEW Changelog: Klick auf die Versionsnummer zeigt den Changelog.
6. NEW Info-Dialog: Klick auf „ds.FullscreenBend“ zeigt Version, Kurzbeschreibung, determ sense, den verwendeten Treiber und wo Einstellungen und Log liegen.

## 0.3.0-alpha

### FIX

1. FIX Virtuelle Anzeige auf der gewählten Seite: Die virtuelle Anzeige hängt jetzt immer außen auf der Seite, die bei „Seite“ gewählt ist (links → links neben dem linkesten Monitor, rechts → rechts neben dem rechtesten), oben bündig. So kann Citrix sie mit dem Monitor daneben kombinieren.

### NEW

1. NEW Grafische Oberfläche: Neues dunkles Hauptfenster mit fester Größe, Tabs „Bedienung“ (Monitorbild, Seite, Anteil, Volle Höhe, App) und „Einstellungen“ (Sprache, Schließen, Rahmen, Explorer, Treiber, Konfiguration, Tastenkürzel), links die zuletzt genutzten Konfigurationen. Start/Stop als grauer Knopf mit farbigem Symbol in der Titelleiste; Hinweise beim Darüberfahren statt Beschreibungszeilen. Änderungen an Seite und Anteil wirken bei laufendem Bereich nach kurzer Pause von selbst – „Übernehmen“ entfällt.
2. NEW Schließen legt in den Infobereich: ✕ versteckt das Fenster, das Programm läuft mit Symbol neben der Uhr weiter (abschaltbar, Voreinstellung on). Doppelklick öffnet das Fenster, Rechtsklick zeigt Status, „Öffnen“, „Start“/„Stop“, Konfigurationen und „Beenden“.
3. NEW Knopf „Beenden“: unauffällig unten rechts in der Fußzeile; beendet das Programm und trennt die virtuelle Anzeige.
4. NEW Eigenes Icon: Icon „Glas mit Tiefe“ für Programm, Fenster, Taskleiste und Infobereich; in der Titelleiste steht „ds.FullscreenBend“.
5. NEW Rahmen um den Bereich: Der eingeblendete Bereich auf dem Monitor bekommt einen Rahmen, wählbar „Dünn“, „Leuchtend“ oder „Aus“ (Voreinstellung „Dünn“); Klicks gehen hindurch.

## 0.2.9-alpha

### FIX

1. FIX Bereich verschwindet, wenn Citrix über Monitor 2 und die virtuelle Anzeige geht: Die automatische Pause prüfte nur die Mitte des Citrix-Fensters. Jetzt pausiert das Programm nur, wenn kein Fenster mit dem eingetragenen Titel die virtuelle Anzeige berührt.

## 0.2.8-alpha

### FIX

1. FIX Citrix kann virtuelle Anzeige und zweiten Monitor nicht kombinieren: Die virtuelle Anzeige hängt jetzt außen an dem anderen realen Monitor (bei Sven links neben Monitor 2, oben bündig), nicht mehr am 4K-Monitor mit dem Programm; so liegen 2 und 3 nebeneinander. Gibt es nur den 4K-Monitor, liegt sie rechts daneben.

## 0.2.7-alpha

### FIX

1. FIX Admin-Abfrage mitten im Betrieb: Kommt der Treiber nach einer Größenänderung nicht zurück, lädt das Programm ihn noch einmal ohne Admin neu (bis ca. 30 s). Scheitert auch das, fragt es nicht selbst: Die Statuszeile meldet „Treiber hängt“, der Knopf „Treiber neu starten“ löst die Admin-Abfrage erst auf Klick aus. Das Log hält den Zustand des Treibers fest.
2. FIX Maus verschwindet, wenn Citrix auf den normalen Monitoren liegt: Liegt die gewählte App nicht auf der virtuellen Anzeige, pausiert das Programm – Bild und Grenze verschwinden, die Maus springt nicht mehr. Kommt die App zurück, geht es weiter. Ohne Fenstertitel keine Pause.

### CHANGE

1. CHANGE Virtuelle Anzeige außen rechts: Sie liegt jetzt rechts neben dem äußersten Monitor (oben bündig) statt darunter, so kann Citrix sie zusammen mit einem physischen Monitor nutzen. Für den Nutzer bleibt sie kein eigener Monitor: Die Maus erreicht sie nur über den eingeblendeten Bereich und bewegt sich durchgängig, auch während der Pause.

## 0.2.6-alpha

### FIX

1. FIX Ziehen der Grenze zeigt nur einen Rahmen: Beim Ziehen zeigt jetzt eine halbdurchsichtige Fläche den neuen Bereich mit Angabe wie „70 % · 2688 × 2112“; das Bild bleibt bis zum Loslassen, wie es ist.
2. FIX Schalter „Volle Höhe“ wirkt nicht: Nach „on“ meldete Windows die beiseitegeschobene Taskleiste außerhalb des Bildschirms, daher blieb es beim Zurückschalten bei voller Höhe. Die Höhe richtet sich jetzt nach dem freien Arbeitsbereich des Monitors; das Log nennt die Schalterstellung.

### NEW

1. NEW App nach dem Ziehen der Grenze wieder im Vollbild: Nach jeder Größenänderung wird die App wieder auf die ganze virtuelle Anzeige gelegt und kurz danach nachgeprüft; Vollbild-Fenster (z. B. Citrix) behalten ihren Vollbild-Modus.
2. NEW Option „Explorer neu starten“: Kippschalter im Einstellungsfenster, Voreinstellung on. Explorer wird nach jedem „Start“ und jeder Größenänderung neu gestartet (Taskleiste kurz weg, offene Ordnerfenster schließen sich); der Bereich meldet sich danach wieder bei der Taskleiste an.

## 0.2.5-alpha

### FIX

1. FIX „Volle Höhe“ wirkt sofort: Umlegen des Schalters wirkt bei laufendem Bereich sofort, ohne „Übernehmen“ (Bild ca. 2–3 s weg); die App auf der virtuellen Anzeige wird auf die neue Höhe maximiert.

### NEW

1. NEW App sofort nach Auswahl übernehmen: Nach der Auswahl im Dialog „Auswählen …“ liegt die App sofort auf der virtuellen Anzeige, ohne „Übernehmen“.

## 0.2.4-alpha

### CHANGE

1. CHANGE Schalter heißt „Volle Höhe“: Der Schalter „Taskleiste überdecken“ heißt jetzt „Volle Höhe“ (englisch „Full height“). „off“: Bereich endet über der Taskleiste; „on“: volle Höhe über der Taskleiste.

### NEW

1. NEW Letzte Einstellungen automatisch speichern: Seite, Anteil, „Volle Höhe“, Fenstertitel und Sprache werden bei jeder Änderung sofort gespeichert und stehen beim nächsten Programmstart wieder da.

## 0.2.3-alpha

### FIX

1. FIX Explorer voll ausgelastet: Mit „Taskleiste überdecken“ an drängte sich das Programm ständig über die Taskleiste, Explorer lastete voll aus und Windows hing. Jetzt legt es sich nur noch darüber, wenn die Taskleiste wirklich davor liegt, und gibt nach wiederholten Versuchen auf.

### NEW

1. NEW Start/Stop-Knopf: „Stop“ entfernt Bereich und Grenze und trennt die virtuelle Anzeige, das Programm läuft weiter; „Start“ baut alles wieder auf. Beim Programmstart passiert erst nach „Start“ etwas – mit Kommandozeile oder .fb-Datei sofort. „Übernehmen“ im gestoppten Zustand speichert nur.

## 0.2.2-alpha

### FIX

1. FIX Taskleiste überdeckt den virtuellen Bereich: Neuer Kippschalter „Taskbar overlapping“ (Voreinstellung aus). Aus: Der Bereich endet über der Taskleiste, die virtuelle Anzeige ist entsprechend niedriger. An: Der Bereich hat volle Höhe und verdeckt die Taskleiste in seinem Teil.

### CHANGE

1. CHANGE Texte ohne Citrix: Das Programm funktioniert mit jeder App; die Seitenwahl heißt „Virtueller Monitor: links / rechts“ bzw. „virtual-monitor: left / right“.

### NEW

1. NEW Fenster per Titel auf die virtuelle Anzeige: Ein Titelmuster mit `*` holt das erste passende Fenster maximiert auf die virtuelle Anzeige; Fenster, die erst noch erscheinen, werden bis zu einer Minute abgewartet. Auswahl über einen Dialog mit Liste und Filter oder per Kommandozeile `ds.FullscreenBend.exe -window "adz*" -size 70`; läuft das Programm schon, übernimmt die laufende Instanz.
2. NEW Grenze am Bildschirm ziehen: Am inneren Rand des Bereichs sitzt eine Begrenzung mit Lasche; ziehen und loslassen übernimmt den neuen Anteil (Bild ca. 2–3 s weg). Auf der Begrenzung springt die Maus nicht.
3. NEW Sprache wählbar: Deutsch / English / System im Einstellungsfenster, wirkt sofort.
4. NEW Konfiguration als .fb-Datei: Seite, Anteil, Taskbar overlapping und Fenstertitel speichern und laden – über „Laden …“/„Speichern …“, die Kommandozeile oder Doppelklick auf die Datei.
5. NEW Treiber installieren und deinstallieren: Knöpfe im Einstellungsfenster mit Statusanzeige; Deinstallieren entfernt nur das Gerät (Cathode funktioniert danach ebenfalls nicht mehr).

## 0.2.1-alpha

### FIX

1. FIX Virtuelle Anzeige bekommt keine Auflösung: Das Programm trug alle Auflösungen auf einmal ein; damit stürzte der Treiber ab und die Anzeige erschien nie. Jetzt wird nur die gerade nötige Auflösung eingetragen und der Treiber ohne Admin-Abfrage neu geladen; Adminrechte braucht es nur noch für die Installation oder einen abgestürzten Treiber.

## 0.2.0-alpha

### CHANGE

1. CHANGE Neuer Name ds.FullscreenBend: Das Programm heißt jetzt ds.FullscreenBend (vorher CitrixClamp).

### NEW

1. NEW Virtuelle Anzeige selbst verwalten: Das Programm installiert den Treiber für die virtuelle Anzeige selbst (einmal Admin-Abfrage) und trägt alle nötigen Auflösungen ein. Beim Start verbindet es die Anzeige in passender Größe unter dem 4K-Monitor, beim Beenden trennt es sie wieder. Cathode wird nicht mehr gebraucht.
2. NEW Einstellungsfenster für Seite und Anteil: Links/rechts und Anteil der Breite (10–95 %) im Hauptfenster wählen und mit „Übernehmen“ anwenden; die Werte bleiben gespeichert. Strg+Alt+F11 holt das Fenster nach vorn, Strg+Alt+F12 beendet.

## 0.1.0-alpha

### NEW

1. NEW Citrix-Bereich über virtuelle Anzeige (Proof of Concept): Das Programm zeigt das Bild der virtuellen Anzeige, auf der Citrix im Vollbild läuft, auf einem einstellbaren Anteil des 4K-Monitors (links oder rechts); maximierte lokale Fenster belegen nur den Rest. Die Maus springt beim Betreten des Bereichs in die Citrix-Sitzung und am Rand zurück.
