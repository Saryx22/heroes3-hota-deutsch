# Technische Prüfung der Zusatzpakete zu ESD 1.0.0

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

Kein vollständiger Durchlauf aller Missionen, keine Sichtprüfung jedes Textfensters und kein erneuter Live-Test des Überspringens der Sprachausgabe. Die automatische Suche nach Textfeldern kann kurze Hinweise auslassen. Einzelne Formulierungen, Anreden, Namen und KI-Aussprachen können abweichen. Die Installationsprüfung ist kein Test von Steam, Mehrspieler, anderen Mods, fremden Sprachpaketen oder späteren HotA-Versionen.
