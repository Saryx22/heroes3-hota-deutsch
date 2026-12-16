# Installation und Wiederherstellung

[Zurück zum Download](README.md) · [Prüfsummen und Pakete](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v1.0.0)

## Pakete auswählen

| Paket für Windows | Programm | Spiel auswählen |
|---|---|---|
| [HotA · 5 Kampagnen und Menüs](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-HotA-1.8.1-Kampagnen.zip) | Texte.exe | h3hota.exe |
| [HotA · 40 vertonte Szenen](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-HotA-1.8.1-Sprachausgabe.zip) | Stimmen.exe | h3hota.exe |
| [HotA · 69 Einzelkarten und Tutorialkarte](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-HotA-1.8.1-Szenarien.zip) | Szenarien.exe | h3hota.exe |
| [Armageddon’s Blade · 6 Kampagnen, 33 vertonte Szenen und 55 Einzelkarten](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-Armageddons-Klinge.zip) | Klinge.exe | Heroes3.exe |

**Bei gemeinsamer Installation von oben nach unten vorgehen. Klinge.exe kommt zuletzt.** Sichert eure Spielstände und schließt Spiel, Launcher und Editoren. Entpackt jede ZIP in einen eigenen Ordner. Öffnet den passenden Installer, wählt die angegebene Datei im Spielordner und bestätigt. Beginnt eine neue Karte oder Kampagne.

Für Klinge genügt das englische Heroes III Complete von GOG. Die drei HotA-Pakete setzen zusätzlich das englische [HotA 1.8.1](https://h3hota.com/en/download) voraus. Für die offizielle HD Edition sind die Pakete ungeeignet. Vor Updates alle installierten Pakete in umgekehrter Reihenfolge zurücksetzen. Öffnet dafür jeweils denselben Installer erneut.

Alle Installer benötigen Windows, .NET Framework ab 4.7.2 und einen beschreibbaren lokalen NTFS-Ordner. Sie arbeiten offline, sind unsigniert und prüfen die betroffenen Dateien per SHA-256. Quellcode und Bauen.cmd liegen jeder ZIP bei. Steam und Mehrspieler wurden nicht getestet.

**Klinge schon installiert?** Texte.exe prüft die ursprüngliche H3bitmap.lod. Stellt erst mit Klinge.exe die gesicherten Dateien wieder her, installiert die HotA-Texte und danach erneut Klinge. Die Kombination mit aktivierten zusätzlichen HD-Sprachpaketen wie German kann Texte oder Ton überdecken. Nutzt dafür vorzugsweise eine separate, unveränderte Spielkopie. Spieler mit bereits übersetzten Karten sollten keine Dateien von Hand überschreiben.

**Schon auf 1.0.0?** Die ursprünglichen Downloads für Texte und Stimmen sind unverändert. Wer diese bereits benutzt, kann direkt die fehlenden Zusatzpakete installieren. SHA256.txt gilt für die ersten beiden Pakete, SHA256-Zusatzpakete.txt für die neuen.

## Wechsel von einer früheren Ausgabe

| Schon installiert | Vorgehen |
|---|---|
| Kampagnentexte 0.2.0 | Öffne zuerst [Texte.exe aus 0.2.0](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v0.2.0) und stelle die vorherige Fassung wieder her. Dann installiere die Texte aus 1.0.0. |
| Stimmen 0.2.0 | Du kannst sie behalten. Für eine erneute Installation setze sie vorher mit der zugehörigen Stimmen.exe zurück. |
| Menüpatch 0.1.0 | Texte.exe erkennt den installierten Patch automatisch. Du kannst ihn behalten oder zuvor mit der alten Erathia.exe entfernen. |
| Englisches HotA 1.8.1 | Beginne direkt mit 1.0.0. |

Der [ältere Menüpatch](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v0.1.0) ist optional. Er deckt zusätzliche Hilfen und Spieltexte ab und benötigt seinerseits [HoMM3-German v1.10.3](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3). Wer diese Kombination wünscht, installiert zuerst 0.1.0 und anschließend die Kampagnentexte aus 1.0.0. Die benötigten Dateien und Anweisungen zu 0.1.0 stehen im [damaligen Handbuch](https://github.com/Saryx22/heroes3-hota-deutsch/blob/v0.1.0/ANLEITUNG.md).

## Zurücksetzen

Öffne den jeweiligen Installer erneut, wähle dieselbe Spieldatei und bestätige die Wiederherstellung. **Vor einem HotA-Update zuerst die Pakete aus 1.0.0, danach gegebenenfalls den alten Menüpatch zurücksetzen.** Nach einem Spielupdate keine alten Sicherungen einspielen.

Die Sicherungen heißen Erathia-Sicherung-Kampagnentexte-181, Erathia-Sicherung-Sprachausgabe-181, Erathia-Sicherung-Szenarien-181 und Erathia-Sicherung-Klinge-GOG. Behalte sie im Spielordner. Der Installer prüft sowohl die gesicherten als auch die installierten Dateien und verweigert bei Abweichungen das Überschreiben.

## Was wird geändert?

Auf englischer Basis erstellt Texte.exe HotA.dat, Data/HotA_l_ext.lod, Data/HotA_ext.lod und 34 Vorlagen neu. Die große Schrift erhält vier korrigierte Buchstaben. Mit vorhandenem Menüpatch 0.1.0 ändert das Programm nur Data/HotA_l_ext.lod. Die Karten werden aus deiner Installation gelesen und lokal mit den deutschen Texten zusammengesetzt.

Stimmen.exe ändert Data/HotA.snd und Data/HotA_lng.snd. Für 13 Szenen werden vorhandene Geräusche aus der Spielkopie beigemischt. Die Pakete ändern keine Update-Einstellungen.

## Probleme

Bei einer Versionsmeldung prüfe den Dateinamen und die installierte Patchversion. Verwende bei abweichenden Spieldateien eine saubere Kopie der englischen Version. Bei einem Zugriffsfehler schließe alle Spielprogramme und prüfe, ob du im Spielordner schreiben kannst. Bei einer unterbrochenen Installation behalte die Sicherung und arbeite mit einer frischen Kopie weiter.

**Prüfen ohne Installation** geht im jeweiligen entpackten Ordner in der Eingabeaufforderung. Passe den Spielpfad an.

```bat
Texte.exe check "D:\Spiele\Heroes III"
Stimmen.exe check "D:\Spiele\Heroes III"
Szenarien.exe check "D:\Spiele\Heroes III"
Klinge.exe check "D:\Spiele\Heroes III"
```

[Fehler melden](https://github.com/Saryx22/heroes3-hota-deutsch/issues/new/choose) · [Mitwirkende und Quellen](QUELLEN.md)
