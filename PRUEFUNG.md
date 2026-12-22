# Prüfung des Ein-Datei-Setups

## 1.2.1 · Menüfix

- Die lokale Testkopie mit elf neu gepackten Menügrafiken beendete 15 manuelle Teststarts ohne Absturz. Geprüft wurden „Neues Spiel“ und „Zurück“.
- Die Vollinstallation von 1.2 wurde mit dem Setup 1.2.1 zurückgesetzt und anschließend auf 1.2.1 aktualisiert. Nur Data/HotA_l_ext.lod änderte sich. Alle 138 Einträge stimmen entpackt mit der Testkopie überein. Typkennungen und Auswahl der komprimierten Einträge sind identisch. Das Setup nutzt die Standardkompression von .NET statt der höchsten zlib-Stufe der Spielprobe. Ein unabhängiger Nachbau mit zlib-Stufe 6 ergab dasselbe Archiv wie das Setup.
- Die Offline-Installation wurde separat geprüft. Nach dem Zurücksetzen beider Varianten stimmten jeweils alle 277 geprüften Ausgangsdateien per SHA-256 überein. Die Installertests liefen über die Kommandozeile.

## 1.2 · Heldenspezialitäten und Erzähler

220 Beschreibungen und Vorlagen mit den Originalen abgeglichen. 141 Texte geändert, 79 beibehalten. Die 25 Formeln wurden mit der englischen Fassung abgeglichen, einschließlich beider Heilungstexte und der Platzhalter der allgemeinen Vorlage. Die geänderten Texte belegen bei 275 Pixeln Breite mit der Spielschrift rechnerisch höchstens vier Zeilen. Alle 168 Beispielwerte wurden separat nachgerechnet. Die längste Zeile der 24 Beispiele misst 247 Pixel. Die dynamische Vorlage hat keine festen Beispielwerte. Beide Installationsvarianten und die Wiederherstellung wurden auf Testkopien geprüft. Kein visueller Test im Spiel.

Alle 16 überarbeiteten Sprachspuren wurden abgehört. Die Dauer blieb gleich. Der Lautheitsunterschied der fertigen Mischungen zu 1.0.11 lag jeweils unter 0,1 LU. Die geschützten Dialogabschnitte in terror6 und terror7 waren im direkten Vergleich identisch.

Beide Setup-Varianten bestanden check, install und restore auf einer englischen Spielkopie. Alle 169 bzw. 274 Dateien stimmten nach Installation und Wiederherstellung mit den Prüfsummen überein. Das klassische deutsche Sprachpaket lag lokal vor. Die 16 Aufnahmen wurden in beiden Varianten byteweise verglichen. Kein Spielstart.

## 1.0.11 · Fragen und Ausrufe

Die Enden aller 140 Sprachaufnahmen wurden abgehört und die Randabstände im Signal geprüft. Bei 13 Szenen mit Hintergrundgeräuschen diente dafür die separate Sprachspur. Die sieben bearbeiteten Passagen wurden zusätzlich in der MP3-Hörprobe kontrolliert.

Beide Installationsvarianten haben check, install und restore an einer englischen Spielkopie bestanden. Die Prüfsummen aller 169 bzw. 274 Dateien stimmten nach Installation und Wiederherstellung. Das klassische deutsche Sprachpaket lag lokal vor. Die sieben bearbeiteten Aufnahmen wurden in beiden Varianten byteweise mit den Freigabedateien verglichen. Kein Spielstart.

## 1.0.10 · Charakterstimmen

Die zehn Charakterszenen und eine Erzählszene wurden gegenüber 1.0.9 überarbeitet. Sieben neu eingesprochene Passagen wurden im Zusammenhang abgehört. Für Jeremy wurde die separate Sprachspur bearbeitet und mit dem bisherigen Hintergrund neu gemischt. Die Länge aller elf Einträge ist unverändert.

Offline- und Vollinstallation wurden mit check, install und restore an einer englischen Spielkopie geprüft. Alle 169 bzw. 274 Dateien stimmten nach Installation und Wiederherstellung mit den jeweiligen Prüfsummen überein. Das klassische deutsche Sprachpaket lag lokal vor. Die installierten Tonarchive wurden mit dem persönlichen Spielordner verglichen. Kein neuer Spielstart.

## 1.0.9 · Mehr Ausdruck für den Erzähler

Alle 16 bearbeiteten Aufnahmen (ROGER1–4, TERROR1–7, HORN1–5) wurden mit 1.0.8 verglichen. Die Länge ist jeweils bis auf das Sample identisch. Jede Szene wurde auszugsweise angehört. Den Wortlaut haben wir zusätzlich per Spracherkennung abgeglichen. In TERROR6 und TERROR7 wurden die geschützten Dialogabschnitte bytegenau verglichen. Die übrigen Einträge in HotA.snd blieben gleich. Die Abweichung im Effektivpegel lag unter 0,05 dB, die Spitzen bei vierfacher Überabtastung unter −1,3 dBTP.

Offline- und Vollversion wurden an einer separaten englischen Spielkopie mit check, install und restore geprüft. Die Dateiprüfsummen wurden nach Installation und Wiederherstellung verglichen. Kein neuer Spielstart.

## 1.0.8 · Ortsnamen und Textüberarbeitung

Die Zweitlektüre umfasste 24.530 erfasste Textpaare einschließlich Wiederholungen und Varianten. 2.613 Felder wurden überarbeitet. Bei 230 Karten und den Kampagnen wurden die entpackten Daten mit dem erwarteten Stand verglichen. Alle 9.326 erfassten Tabellenfelder stimmen mit den vorgesehenen Texten überein.

Die neuen Korrekturschritte wurden mit .NET Framework in beiden Varianten auf separaten Dateikopien ausgeführt. Die Prüfung umfasst 153 Zieldateien der Vollversion und 79 der Offlineversion. Die Größenprüfung für einzeln komprimierte Karten berücksichtigt unterschiedliche GZip-Größen bei identischem Inhalt. Die SHA-256-Prüfung der entpackten Daten vor und nach der Änderung bleibt aktiv.

Für 1.0.8 gab es keinen neuen Spielstart, Hörtest oder vollständigen Installations- und Wiederherstellungslauf. Die folgenden Tests früherer Versionen sind separat aufgeführt.

## Stufenaufstieg in HotA 1.0.7

- Das veröffentlichte Setup wurde in zwei getrennten Testordnern installiert und zurückgesetzt. Die Vollinstallation verwendete das lokal vorliegende HoMM3-German-Archiv. Alle 274 verwalteten Dateien der Vollinstallation und 168 der Offlineinstallation stimmten nach der Rücknahme bytegenau mit den Ausgangsdateien überein.
- Gegenüber 1.0.6 änderte sich in beiden Fällen nur das Archiv HotA_l_ext.lod. Von 137 Einträgen der Vollfassung und 50 der Offlinefassung änderte sich jeweils ausschließlich eine Zeile in GENRLTXT.TXT. Die Auswahlzeile enthält keine variablen Namen oder Stufen mehr.
- Die Prüfung erfolgte an den installierten Dateien. Eine Sichtprüfung des korrigierten Dialogs beim Stufenaufstieg im Spiel steht aus.

## Mehrspieler und Installation 1.0.6

- In zwei Testkopien zuerst ESD 1.0.5 mit dem neuen Setup zurückgesetzt. Dann 1.0.6 installiert und wieder entfernt. Die Vollinstallation verwendete das lokal vorliegende HoMM3-German-Archiv.
- Vollinstallation mit 272 bisherigen und zwei HD-Dateien. Offlineinstallation mit 167 bisherigen Dateien und der deutschen HD-Sprachdatei. Eine abweichende HD-DLL blieb im Offline-Test unverändert. Die bisherigen Dateien entsprachen nach der Installation bytegenau 1.0.5. Nach dem Zurücksetzen stimmten alle geprüften Dateien mit dem jeweiligen Ausgangsstand überein.
- 383 HD-Texteinträge mit der englischen Vorlage auf Schlüssel, Platzhalter und ausgeglichene Klammern abgeglichen. 179 Einträge geändert, davon 107 in der Lobby. Fehlende, bereits übersetzte und individuell geänderte HD-Dateien separat geprüft.
- Deutschen Lobby-Hinweis im Mehrspielerdialog einer Testkopie kontrolliert. Kein Online-Spiel und keine vollständige Sichtprüfung aller Serverdialoge.

## Nachprüfung zu 1.0.5

- Im englisch-deutschen Register wurden 12.755 Felder einzeln und 22.094 in Textpaaren geprüft. Gleichlautende Einträge wurden gemeinsam gelesen. Gegenüber 1.0.4 änderten sich 16.707 Felder der Vollfassung und 6.318 der Offlinefassung. Die beiden Mengen überschneiden sich.
- 7.318 gespeicherte Textpositionen in den Kampagnenarchiven beider Varianten wurden abgeglichen. Dazu zählen Mehrfachvorkommen. Ausgewählte Fristen, Aufträge, Kosten und Belohnungen wurden gegen die Kartendaten geprüft.
- 140 längere Aufnahmen der Vollfassung wurden automatisch transkribiert und zugeordnet. Zwei Szenen teilen sich eine Aufnahme. Die neun nachvertonten Passagen wurden separat abgehört. Die Laufzeit der Szenen blieb gleich. Automatische Mitschriften können gerade bei Namen abweichen.
- Der Wechsel von 1.0.4 über die Wiederherstellung mit dem neuen Installer wurde mit beiden Varianten geprüft. In der Vollfassung wurden 272 Dateien wiederhergestellt, in der Offlinefassung 167. Der automatische Download und die Archivprüfung funktionierten. Nach dem Update stimmten pro Variante alle 273 geprüften Dateien mit der jeweiligen getesteten Fassung überein.
- Das Setup-Fenster und die Umschaltung der Varianten wurden geprüft. Die Installationsläufe nutzten die Kommandozeile. In Grafikmodus 6 erreichten sowohl die englische Kontrollkopie als auch die deutsche Vollfassung die Szenarioauswahl. „Lufthoheit“ startete mit deutschem Dialog und spielbarer Karte. Ein früherer Absturz bei „Neues Spiel“ ließ sich dabei nicht reproduzieren. Die Ursache ist offen. Im Fenstermodus mit Grafikmodus 2 gelangen bei früheren Tests auch Kampagnenstarts.
- Keine vollständige Durchspiel- oder Hörprüfung aller Missionen. Mehrspieler, Steam und andere Spielversionen sind ungeprüft.

## Nachprüfung zu 1.0.4

- Die Offline- und die Vollinstallation mit lokalem Spracharchiv wurden jeweils frisch und nach dem Zurücksetzen von 1.0.3 getestet. Die beiden Installationswege ergaben pro Variante dieselben 273 Dateien. Nach der Wiederherstellung entsprachen alle Prüfsummen wieder der englischen Grundlage.
- Gegenüber 1.0.3 änderten sich ausschließlich die drei Tonarchive. In beiden Varianten wurden genau 72 Einträge für Armageddon’s Blade und HotA erneuert. Alle übrigen Einträge blieben bytegleich, einschließlich der 68 klassischen deutschen Aufnahmen in der Vollversion.
- Auch der Wechsel von der ersten Vollinstallation der Version 1.0.4 über die Wiederherstellung zur korrigierten Fassung wurde geprüft. Alle 273 Dateien stimmen mit einer frischen Vollinstallation überein.
- Die Sprachausgabe für 73 Szenen wurde in 241 Abschnitten vorbereitet. Wortlaut und Rollen wurden mit automatischer Spracherkennung und Stimmvergleich geprüft. Die Prüfung umfasst die Zuordnung der 17 synthetischen Stimmen, Pausen, Pegel und überabgetastete Spitzen. Zwei Wege der Fabrik-Kampagne verwenden dieselbe Schlussaufnahme.
- Zwei Erkennungsmodelle (Whisper und Wav2Vec2) prüften den Wortlaut der 241 ausgewählten Abschnitte. Nach der Abmischung wurden alle 72 fertigen Aufnahmen noch einmal mit Whisper abgeglichen.
- Der Sprachpegel der 72 ESD-Aufnahmen stieg gegenüber 1.0.3 um 0,95 bis 0,98 dB, was einer Anhebung um rund 12 % entspricht. Für die 13 Szenen mit lokalen Hintergrundgeräuschen wurde der Sprachanteil zum Vergleich getrennt gemessen. Die höchste mit vierfacher Abtastrate gemessene Spitze lag bei −1,26 dBTP.
- Die Spracherkennung ist bei Eigennamen und kurzen Rufen unsicher. Ein vollständiger Hörtest im Spiel und ein Durchlauf aller Missionen stehen aus. Der automatische Abruf des klassischen Spracharchivs wurde für 1.0.4 nicht erneut getestet.

## Nachprüfung zu 1.0.3

- Die Offline-Installation und die vollständige Installation mit lokal vorliegendem Spracharchiv wurden getrennt geprüft. Der automatische Abruf des Spracharchivs wurde für diese Version nicht erneut getestet.
- In beiden Varianten wurde 1.0.2 mit dem neuen Setup zurückgesetzt und anschließend 1.0.3 installiert. Die 273 geprüften Dateien stimmten jeweils mit einer Neuinstallation von 1.0.3 überein. Nach der Wiederherstellung stimmten alle 273 Prüfsummen wieder mit der englischen Ausgangsfassung überein.
- Das Setup lehnte eine doppelte Installation und die Wiederherstellung über einer nachträglich veränderten Datei ab.
- Der Vergleich der entpackten Inhalte mit 1.0.2 ergab nur die vorgesehenen Schriftänderungen und acht geänderte Kreaturennamen in Einzahl und Mehrzahl. Karten, Ton und Spielwerte blieben gleich.
- Die Sichtprüfung in der persönlichen Spielkopie beschränkte sich auf den Spielanfang. Ein vollständiger Spieldurchlauf steht aus.

## Nachprüfung zu 1.0.2

- Die vollständige Installation mit lokalem Spracharchiv und die Offline-Variante wurden getrennt installiert und wieder zurückgesetzt. Alle 273 erfassten Eingabedateien hatten danach wieder die ursprünglichen Prüfsummen. Eine doppelte Installation und die Wiederherstellung über einer veränderten Datei wurden abgewiesen.
- Für „Catherines Vorstoß“ wurden die Texte mit der englischen Vorlage verglichen. Die geänderte Mission enthält nach dem Entpacken in beiden Varianten dieselben Daten. Die weiteren Missionen der Kampagne sind unverändert. Der Test umfasst auch den Vergleich von Kartendaten, Spielwerten und Tondateien mit den Referenzen.
- Auf einer separat wiederhergestellten portablen Fassung mit denselben Sprachaufnahmen wurden „Piraten unter Palmen“, „Catherines Vorstoß“ und „Heimkehr“ angespielt. Bei gleicher Reglerstellung für Musik und Effekte waren die Stimmen in den Stichproben verständlich. Beim Überspringen in „Heimkehr“ und „Piraten unter Palmen“ verstummte die Stimme sofort. Das neue erste Ereignis von „Catherines Vorstoß“ passte ins Textfenster. Zwischen der klassischen deutschen Stimme und der synthetischen Stimme Catherines ist ein Klangunterschied hörbar.
- Der Test im Spiel ist eine Stichprobe. Die portable Fassung enthält zusätzliche Anpassungen. Der automatische Download wurde zuletzt mit 1.0.1 getestet.

- Beim Offline-Update von 1.0.1 über die Wiederherstellung auf 1.0.2 entsprach das Ergebnis der frischen Offline-Installation. Gegenüber 1.0.1 unterschied sich unter den geprüften Spieldateien nur `Data/H3ab_bmp.lod`.

## Nachprüfung zu 1.0.1

- Bei der erweiterten Installation wurden die 60 Missionen aus Restoration of Erathia und The Shadow of Death, die 27 Missionen aus Armageddon’s Blade und die 26 HotA-Missionen mit ihren englischen Vorlagen abgeglichen. Der Vergleich berücksichtigt variable Textlängen und neu gepackte Missionsblöcke. Zusätzlich wurden 230 Einzelkarten einschließlich Tutorial auf Änderungen außerhalb von Textfeldern untersucht.
- Die erweiterte Installation aus einer lokalen Kopie des Sprachpakets und die mit automatischem Download lieferten dieselben Prüfsummen für alle 273 erfassten Dateien. Beide Varianten und der reduzierte Offline-Modus ließen sich auf den englischen Ausgangsstand zurücksetzen.
- Getestet wurden ein Pfad mit Leerzeichen, Umlaut und kaufmännischem Und, ein falsches Archiv, eine doppelte Installation und ein Wiederherstellungsversuch mit einer nachträglich veränderten Spieldatei.
- Verglichen wurden 141 vertonte Szenen mit 140 unterschiedlichen Aufnahmen. Eine Szene verwendet in zwei Handlungsverläufen dieselbe Aufnahme. Die Lautstärke der Sprachdateien und der zugeordneten Musik wurde getrennt gemessen. Die höchste geschätzte Spitze der Sprachdateien lag bei vierfacher Abtastung unter −1 dBTP. Die tatsächliche Mischung im laufenden Spiel hängt von den Einstellungen und der Wiedergabe ab.
- Die Grundlage war eine englische GOG-Fassung von Heroes III Complete mit englischem HotA 1.8.1. Andere Dateistände und eine separate Neuinstallation über GOG Galaxy sind nicht bestätigt.

Die Tests liefen auf separaten englischen Spielkopien. Die erweiterte Installation überprüft 273 Eingabedateien, darunter ein unverändertes Spracharchiv. Sie sichert 272 Dateien. Die Offline-Variante ohne Sprachpaket sichert 167 Dateien.

- Direktdownload von HoMM3-German 1.10.3, lokale Archivübergabe und Abgleich per SHA-256 geprüft.
- Beide Varianten installiert und zurückgesetzt. Fehlerproben mit einem falschen Spracharchiv, wiederholter Installation und nachträglich veränderten Zieldaten durchgeführt.
- Die Sprachzuordnung der 68 klassischen Aufnahmen und der 33 neuen Aufnahmen für Armageddon’s Blade geprüft. Die beiden HotA-Tonarchive mit der Arbeitsfassung verglichen.
- 230 Karten einschließlich Tutorial entpackt. Die HotA-Kampagnen missionenweise verglichen. In der erweiterten Fassung wurden die 137 Einträge des lokalen HotA-Spracharchivs erfasst und die enthaltenen Menübilder mit der Arbeitsfassung verglichen.
- Bei Kreaturen, Zaubern, Artefakten und Heldenklassen wurden die Spalten außerhalb der gewählten Textfelder mit der englischen Grundlage verglichen.

Die Tests betreffen die Daten und die Installationslogik. Beim damaligen Test von 1.0.1 gelang der Start über die Fernsteuerung nicht. Der spätere Spieltest über den Launcher ist oben unter 1.0.2 beschrieben. Kein Sichttest sämtlicher Dialoge, Launcher-Funktionen, Karten und Übergänge. Vom Karteneditor und HD-Mod können weitere englische Anzeigen stammen.

## Bisherige Einzelpakete zu ESD 1.0.0

Getestet wurden die vier entpackten ZIPs auf einer separaten Kopie der benötigten englischen GOG- und HotA-Dateien unter Windows. Die Prüfsummen der beiden früheren ZIPs entsprachen den bestehenden Downloads.

## Was wurde geprüft?

- Installation in der Reihenfolge Texte, Stimmen, Szenarien, Klinge. Anschließend Wiederherstellung in umgekehrter Reihenfolge. Die 168 erfassten Spiel- und Referenzdateien hatten danach wieder dieselben SHA-256-Werte wie vorher.
- 55 Einzelkarten aus Armageddon’s Blade sowie 69 HotA-Szenarien und eine Tutorialkarte. Die entpackten Daten außerhalb der bearbeiteten Zeichenketten und ihrer Längenfelder stimmten byteweise mit der Vorlage überein. Das gilt auch für die 27 eingebetteten Missionen von Armageddon’s Blade. Die Kampagnenköpfe enthalten zusätzlich die neuen Größen der gepackten Missionen.
- 952 geänderte Felder in sechs Kampagnen von Armageddon’s Blade, 1.126 auf den 55 Einzelkarten und 3.178 auf den 70 HotA-Kartendateien. Die Zahlen zählen Felder einschließlich Wiederholungen und kurzer Bezeichnungen. Sie messen keinen prozentualen Übersetzungsgrad.
- Die beiden gemeinsam genutzten Tabellen für Artefakte und Kreaturen erhielten ausgewählte deutsche Namen. Die übrigen Spalten einschließlich Kosten und Werte blieben unverändert. Die große Schrift erhielt vier ergänzte Zeichen.
- Von 1.115 Einträgen in Heroes3.snd wurden nur die 33 Aufnahmen für Armageddon’s Blade ersetzt. Die anderen 1.082 blieben identisch. Die neuen Aufnahmen laufen zusammen knapp zwölf Minuten. Alle 33 sind mono mit 22.050 Hz. Die HotA-Tonarchive wurden mit dem bisherigen Stand verglichen.
- Beide neuen Installer verweigerten eine doppelte Installation und die Wiederherstellung bei einer nachträglich veränderten Karte. Nach Rücknahme der absichtlichen Änderung funktionierte die Wiederherstellung.

## Beispiele aus dem Textabgleich

| Stelle | Im Spiel hinterlegte Bedingung |
|---|---|
| Dracons Prüfung am Kristalldrachen | 56 Spieltage, also zwei Monate |
| Land der Titanen, beide Varianten | 112 Spieltage, also vier Monate |
| Mutare und der Seher | 13 Schwefel, 17 Kristalle, 13 Edelsteine |
| Schwert des Höllenfeuers | 20 Holz, 20 Erz, je 10 Quecksilber, Schwefel, Kristalle und Edelsteine sowie 5.000 Gold |
| Eratos Goldener Bogen | 50 Edelsteine |
| Wiederaufbau der Elfenhäuser | 40 Holz und 10.000 Gold |
| Dienst der Engel | 50 Edelsteine und 40.000 Gold |

An diesen Stellen wurden widersprüchliche Angaben im Text korrigiert. Die Spielregeln bleiben unverändert. Wiederkehrende Namen wurden mit einem gemeinsamen Verzeichnis abgeglichen. Die Bezeichnung „Armageddons Klinge“ folgt dem gesprochenen Text. Grammatische Formen können sich unterscheiden.

## Was bleibt offen?

Kein vollständiger Durchlauf aller Missionen, keine Sichtprüfung jedes Textfensters und kein Hörtest aller 141 Szenen im laufenden Spiel. Die automatische Suche nach Textfeldern kann kurze Hinweise auslassen. Einzelne Formulierungen, Anreden, Namen und KI-Aussprachen können abweichen. Die Installationsprüfung ist kein Test von Steam, Mehrspieler, anderen Mods, fremden Sprachpaketen oder späteren HotA-Versionen.
