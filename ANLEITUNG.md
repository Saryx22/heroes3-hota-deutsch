# Installation und Wiederherstellung

[Zurück zum Download](README.md) · [Prüfsummen und Pakete](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v1.0.0)

## Voraussetzungen

- Windows, .NET Framework 4.7.2 oder neuer, beschreibbarer lokaler NTFS-Ordner.
- Heroes III Complete von GOG mit englischem HotA 1.8.1. Die Installer prüfen die benötigten Dateiversionen per SHA-256. Steam und Mehrspieler wurden nicht getestet.
- Für die eigenständige Installation genügen [Kampagnen und Menüs](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-HotA-1.8.1-Kampagnen.zip) und auf Wunsch [Stimmen](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.0.0/ESD-1.0.0-HotA-1.8.1-Sprachausgabe.zip). Die Sprachausgabe funktioniert auch allein.

Schließe alle Spielprogramme und sichere deine Spielstände. Entpacke jede ZIP vollständig in einen eigenen Ordner. Wähle in **Texte.exe** bzw. **Stimmen.exe** die **h3hota.exe** der gewünschten Installation aus. Die Programme arbeiten offline und sind unsigniert. Du findest den Quellcode und Bauen.cmd jeweils in der ZIP.

## Wechsel von einer früheren Ausgabe

| Schon installiert | Vorgehen |
|---|---|
| Kampagnentexte 0.2.0 | Öffne zuerst [Texte.exe aus 0.2.0](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v0.2.0) und stelle die vorherige Fassung wieder her. Dann installiere die Texte aus 1.0.0. |
| Stimmen 0.2.0 | Du kannst sie behalten. Für eine erneute Installation setze sie vorher mit der zugehörigen Stimmen.exe zurück. |
| Menüpatch 0.1.0 | Texte.exe erkennt den installierten Patch automatisch. Du kannst ihn behalten oder zuvor mit der alten Erathia.exe entfernen. |
| Englisches HotA 1.8.1 | Beginne direkt mit 1.0.0. |

Der [ältere Menüpatch](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v0.1.0) ist optional. Er deckt zusätzliche Hilfen und Spieltexte ab und benötigt seinerseits [HoMM3-German v1.10.3](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3). Wer diese Kombination wünscht, installiert zuerst 0.1.0 und anschließend die Kampagnentexte aus 1.0.0. Die benötigten Dateien und Anweisungen zu 0.1.0 stehen im [damaligen Handbuch](https://github.com/Saryx22/heroes3-hota-deutsch/blob/v0.1.0/ANLEITUNG.md).

## Zurücksetzen

Öffne den jeweiligen Installer erneut, wähle dieselbe h3hota.exe und bestätige die Wiederherstellung. **Vor einem HotA-Update zuerst die Pakete aus 1.0.0, danach gegebenenfalls den alten Menüpatch zurücksetzen.** Nach einem Spielupdate keine alten Sicherungen einspielen.

Die Sicherungen heißen Erathia-Sicherung-Kampagnentexte-181 und Erathia-Sicherung-Sprachausgabe-181. Behalte sie im Spielordner. Der Installer prüft sowohl die gesicherten als auch die installierten Dateien und verweigert bei Abweichungen das Überschreiben.

## Was wird geändert?

Auf englischer Basis erstellt Texte.exe HotA.dat, Data/HotA_l_ext.lod, Data/HotA_ext.lod und 34 Vorlagen neu. Die große Schrift erhält vier korrigierte Buchstaben. Mit vorhandenem Menüpatch 0.1.0 ändert das Programm nur Data/HotA_l_ext.lod. Die Karten werden aus deiner Installation gelesen und lokal mit den deutschen Texten zusammengesetzt.

Stimmen.exe ändert Data/HotA.snd und Data/HotA_lng.snd. Für 13 Szenen werden vorhandene Geräusche aus der Spielkopie beigemischt. Die Pakete ändern keine Update-Einstellungen.

## Probleme

Bei einer Versionsmeldung prüfe den Dateinamen und die installierte Patchversion. Verwende bei abweichenden Spieldateien eine saubere Kopie der englischen Version. Bei einem Zugriffsfehler schließe alle Spielprogramme und prüfe, ob du im Spielordner schreiben kannst. Bei einer unterbrochenen Installation behalte die Sicherung und arbeite mit einer frischen Kopie weiter.

**Prüfen ohne Installation** geht im jeweiligen entpackten Ordner in der Eingabeaufforderung. Passe den Spielpfad an.

```bat
Texte.exe check "D:\Spiele\Heroes III"
Stimmen.exe check "D:\Spiele\Heroes III"
```

[Fehler melden](https://github.com/Saryx22/heroes3-hota-deutsch/issues/new/choose) · [Mitwirkende und Quellen](QUELLEN.md)
