# Installation und Hilfe

[Zum Download und zur Kurzanleitung](README.md)

## Was brauche ich?

- Einen beschreibbaren Spielordner mit Heroes of Might and Magic III Complete und dem englischen HotA 1.8.1. Der Patch ist für die englische Installation des HotA-Teams gebaut. Andere Builds, Steam und Mehrspieler wurden nicht getestet.
- Windows mit .NET Framework 4.7.2 oder neuer. Der Installer verwendet das Windows-Programm tar.exe für das 7z-Archiv. Das Entpacken kann etwas dauern und erfordert ungefähr 1 GB freien Arbeitsspeicher.
- [HoMM3-German v1.10.3 von heroesiiifan](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3). Lade dort HoMM3DE_RELEASE.7z herunter (rund 458 MB). Kopiere keine Dateien aus diesem älteren Paket in dein Spiel.

Der Menüpatch arbeitet offline. Er öffnet ausschließlich das ausgewählte Archiv und lokale Dateien. Die EXE ist nicht digital signiert. Quellcode, Bauanleitung und die SHA-256-Prüfsumme der Download-ZIP im Release ermöglichen eine eigene Kontrolle.

## Kampagnen und Sprachausgabe 0.2.0

Die beiden [Zusätze](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v0.2.0) für HotA 1.8.1 sind ein öffentlicher Test. Beide ZIPs enthalten ihren jeweiligen Quellcode, eine Lies mich.txt und Bauen.cmd. Entpacke jede ZIP vollständig in einen eigenen Ordner. Die Programme laufen offline und sind unsigniert. Sichere vorab deine Spielstände.

- **Texte.exe** braucht den installierten [Menüpatch 0.1.0](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v0.1.0/HotA-Deutsch-1.8.1.zip). Die deutschen Texte werden in die lokal vorhandenen Kampagnen eingesetzt. Das Programm ändert nur Data/HotA_l_ext.lod. Ältere Spielstände können bisherige Texte enthalten.
- **Stimmen.exe** braucht unveränderte englische HotA-Tonarchive und funktioniert eigenständig. Das Programm ändert nur Data/HotA.snd und Data/HotA_lng.snd. Die Untertitel kommen aus dem Textpaket.
- **Rückgängig machen** · Öffne den jeweiligen Installer erneut. Die Sicherungen heißen Erathia-Sicherung-Kampagnentexte-181 und Erathia-Sicherung-Sprachausgabe-181. Vor einem Update erst die installierten Zusätze und dann den Menüpatch zurücksetzen. Nach einem Update keine alten Sicherungen einspielen.

Die zugehörigen Prüfsummen stehen im Release. Für eine Prüfung vor der Installation kannst du im jeweiligen entpackten Ordner in der Eingabeaufforderung `Texte.exe check "D:\Spiele\Heroes III"` oder `Stimmen.exe check "D:\Spiele\Heroes III"` aufrufen. Passe den Spielpfad an.

## Wenn etwas nicht klappt

**Die 7z-Datei lässt sich nicht öffnen.** Entpacke sie mit [7-Zip](https://www.7-zip.org/). Wähle im Installer die innere Datei `_out/HoMM3DE_HotA.zip` aus. Sie bleibt gezippt. Du kannst diese Datei auch direkt neben Erathia.exe ablegen.

**Die Datei passt nicht zur erwarteten Version.** Prüfe zuerst den angezeigten Dateinamen. Das Basispaket muss genau v1.10.3 sein. Bei bereits übersetzten, modifizierten oder aktualisierten Spieldateien verwende eine frische englische Kopie von HotA 1.8.1. Der Installer lehnt abweichende Eingaben ab. Verwende keine alten Sicherungen in einem aktualisierten Spiel.

**Zugriff verweigert.** Schließe alle Spielprogramme. Nutze eine separate Kopie in einem beschreibbaren Ordner auf einem lokalen NTFS-Laufwerk. Lass die Dateien im entpackten Patchordner zusammen.

**Wo liegt die Sicherung?** Im Spielordner unter `Erathia-Sicherung-181`. Die Wiederherstellung prüft Originale und installierte Dateien vor dem Zurücksetzen. Danach erhält der Sicherungsordner einen individuellen Zusatz. Bei einer unterbrochenen Installation behalte die Sicherung und arbeite mit einer frischen Kopie weiter.

## Technik des Menüpatches

Der Installer prüft die SHA-256-Werte von 38 Eingabedateien, dem Basispaket und den fünf Patchdaten. Er baut 37 Dateien lokal auf. Dazu gehören HotA.dat, zwei Spracharchive und 34 Vorlagen. Beim Ersetzen legt er Rückfallkopien an. Tritt ein Fehler auf, versucht er, die bereits ersetzten Dateien zurückzusetzen. Spielprogramme, Spielstände, Karten und Update-Einstellungen werden nicht verändert.

Die Datei `Daten/Deutsch.txt` enthält ergänzende Texte in UTF-8. `Quellen.txt` benennt lokale Datenquellen. `Ziele.tsv` beschreibt pro Ziel Name, Typ, SHA-256 und eine Liste von Anweisungen. Drei Zahlen stehen für Quelle, Start und Länge. Quelle −1 verweist auf eine Textzeile, −2 schreibt eine 32-Bit-Länge. Die anderen Nummern beziehen sich auf die Quellenliste, jeweils ab null. `Schriftzug.gz` enthält die neu gestalteten Menüflächen. Die Rahmendaten liest der Installer aus dem Spiel. Die Quelldateien müssen ihre Zeilenenden behalten.

### Selbst bauen

Öffne unter Windows die Eingabeaufforderung im entpackten Quellcode und führe `Bauen.cmd` aus. Der Windows-Compiler erstellt Erathia.exe. Belasse den Ordner Daten neben der EXE.

### Vorab prüfen, ohne zu installieren

```bat
Erathia.exe check "D:\Spiele\Heroes III" "D:\Downloads\HoMM3DE_RELEASE.7z"
```

Der Befehl erzeugt die deutschen Zieldaten im Speicher und prüft die Ergebnisse. Das Spiel bleibt unverändert. Bei einem Fehler endet das Programm mit dem Rückgabewert 1.
