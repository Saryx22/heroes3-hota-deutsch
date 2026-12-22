# ESD installieren und zurücksetzen

**[ESD 1.2.1 für Windows herunterladen · eine EXE, rund 137 MB](https://github.com/Saryx22/heroes3-hota-deutsch/releases/download/v1.2.1/ESD-1.2.1-Setup.exe)**

Deutschpatch für **Heroes of Might and Magic III Complete** mit **Armageddon’s Blade**, **The Shadow of Death** und **Horn of the Abyss 1.8.1**. Inoffizielles Fanprojekt.

**Neu in 1.2.1** · Die Menügrafiken des klassischen Sprachpakets verwenden wieder die Komprimierung und Typkennungen des HotA-Originals.

**Neu in 1.2** · In allen 16 Piratenszenen haben wir die Betonung des Erzählers überarbeitet und neun Passagen neu eingesprochen. Die Spielzeit der Szenen und die Dialoge der anderen Figuren bleiben unverändert.

Das Setup prüft `HD_HOTA.dll` und `_HD3_Data/Lang/#de.ini` einzeln. Fehlende oder abweichende Dateien überspringt es. Wählt im HD-Launcher Deutsch, um die deutschen HD-Texte zu sehen.

1. [Heroes III Complete](https://www.gog.com/de/game/heroes_of_might_and_magic_3_complete_edition) und [HotA 1.8.1](https://www.gog.com/de/game/heroes_of_might_and_magic_iii_horn_of_the_abyss) auf Englisch installieren. Im Zielordner müssen `Heroes3.exe` und `h3hota.exe` liegen.
2. Spielstände sichern. Spiel, Editor und Launcher schließen. **ESD-1.2.1-Setup.exe** öffnen und das Häkchen für die klassischen Kampagnen gesetzt lassen.
3. **Spiel wählen und starten** anklicken, `h3hota.exe` auswählen und die Installation bestätigen. Danach das Spiel wie gewohnt starten und eine neue Partie beginnen.

Der Installer bezieht einmalig rund **458 MB** von [HoMM3-German 1.10.3](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3) über GitHub. Kein manuelles Entpacken, kein separater Menüpatch. Die [vier bisherigen ZIPs](https://github.com/Saryx22/heroes3-hota-deutsch/releases/tag/v1.0.0) sind weiterhin verfügbar. Für das Setup braucht ihr nur die EXE.

**Was ist auf Deutsch?** Mit dem Häkchen werden die 14 klassischen Kampagnen und 68 Sprachaufnahmen aus dem Sprachpaket eingebunden. ESD ergänzt sechs Kampagnen aus Armageddon’s Blade mit 33 Aufnahmen und fünf HotA-Kampagnen mit 40 vertonten Szenen. Dazu kommen Texte für 230 Karten einschließlich Tutorial, Städte, Helden, Menüs und Hilfen. Die 17 ESD-Stimmen sind synthetisch. In der Vollinstallation wurden zusätzlich vier kurze Passagen der klassischen deutschen Aufnahmen synthetisch nachvertont. Dialogfenster auf der Karte bleiben stumm.

Na ja, sind halt KI-Stimmen. Perfekt sind sie nicht, aber einigermaßen hörbar sollten sie schon sein. 😉

**Grenzen** · Einzelne Beschriftungen, Ereignisse und Hilfetexte können weiterhin englisch sein, ebenso Teile des HD-Mods, des Launchers und der Editoren. Die Übersetzung ist KI-gestützt. Eine vollständige Sichtprüfung aller Missionen steht aus. Der Mehrspielerdialog wurde im Spiel geprüft. Eine Online-Partie, Steam und andere Builds wurden nicht getestet.

**Update von ESD 1.0.0 bis 1.2** · Sichert zuerst eure Spielstände und schließt Spiel, Editor und Launcher. Öffnet ESD 1.2.1, wählt dieselbe `h3hota.exe` und bestätigt die Wiederherstellung. Öffnet das Setup danach erneut und installiert ESD 1.2.1.

**Updates** · Mit **Nach Updates suchen** prüft ihr ESD auf GitHub. Setzt ESD vor Updates von HotA oder dem HD-Mod zurück. Wenn ein Update bereits übersetzte Dateien ersetzt, hält die Wiederherstellung zum Schutz eurer Dateien an. Bei schon installierten Einzelpaketen zuerst die bisherigen Installer in umgekehrter Reihenfolge zum Zurücksetzen verwenden.

**Ton** · Manche überarbeiteten Untertitel weichen vom gesprochenen Wortlaut ab. Wenn die Musik in einer Zwischensequenz die Stimme überdeckt, stellt die Musik im Spiel etwas leiser als die Geräusche. [Änderungen in 1.2.1](https://github.com/Saryx22/heroes3-hota-deutsch/blob/main/CHANGELOG.md)

[Anleitung und Voraussetzungen](https://github.com/Saryx22/heroes3-hota-deutsch/blob/main/ANLEITUNG.md) · [Prüfung](https://github.com/Saryx22/heroes3-hota-deutsch/blob/main/PRUEFUNG.md) · [Quellcode](https://github.com/Saryx22/heroes3-hota-deutsch/tree/main/Setup) · [Quellen und Mitwirkende](https://github.com/Saryx22/heroes3-hota-deutsch/blob/main/QUELLEN.md)

Windows 10/11 x64 mit .NET Framework 4.7.2 oder neuer, Windows-tar und beschreibbarem Spielordner auf NTFS. Die EXE ist nicht digital signiert. SHA-256 der EXE

`5a6c3109f229e775ea2eb155dc009ad60807194fbcd75c87c7a39b0caa61c351`

### Was wird heruntergeladen?

Die EXE enthält die ESD-Daten. Für die erweiterte Installation lädt sie nach Bestätigung das Archiv von heroesiiifan, prüft es und verwendet es lokal. Bei einem Verbindungsfehler könnt ihr [HoMM3DE_RELEASE.7z](https://github.com/heroesiiifan/HoMM3-German/releases/download/v1.10.3/HoMM3DE_RELEASE.7z) selbst neben die EXE legen. Lasst die Datei gepackt. ESD erkennt sie am Namen. Beim späteren Spielen und Zurücksetzen ist keine Verbindung erforderlich.

Ohne das Häkchen läuft die Installation offline. Enthalten sind die ESD-Texte und Stimmen für Armageddon’s Blade und HotA, die zugehörigen Karten und ausgewählte deutsche Spieltexte. Die klassischen Kampagnen und ihre Sprachausgabe bleiben dann englisch.

### Vor dem Start

Plant etwa 4 GB Platz für temporäre Daten und Sicherungen ein. Verwendet eine unveränderte englische Installation im gemeinsamen Spielordner. Die separat vermarktete HD Edition ist ungeeignet. Andere Sprach- oder Grafikpakete können die Änderungen verdecken. Bei einer frischen Installation mit anderem Dateistand bitte Version und Dateinamen im [Fehlerbericht](https://github.com/Saryx22/heroes3-hota-deutsch/issues/new/choose) angeben.

### Sicherung und Updates

Lasst den Ordner Erathia-Sicherung-ESD-1 beim Spiel. Die Wiederherstellung vergleicht Originale und installierte Daten. Bei einer Abweichung bricht sie ab. Nach erfolgreicher Wiederherstellung bleibt die Sicherung unter einem neuen Namen erhalten. Vor einem Update von HotA oder GOG das Setup erneut öffnen und ESD zurücksetzen. Danach die Kompatibilität der neuen Version prüfen.

Die Update-Schaltfläche ruft die öffentliche GitHub-Release-API auf. Sie vergleicht Version und Prüfsumme des Installers. Bei einem neuen Stand könnt ihr die Downloadseite öffnen. Die Schaltfläche verändert weder Spieleinstellungen noch Spieldateien.

## Alternative für bisherige Nutzer der einzelnen ZIPs

Die folgenden Angaben gelten ausschließlich für die ursprünglichen Einzelpakete. Für den Umstieg auf die EXE setzt ihr sie in umgekehrter Installationsreihenfolge zurück. Die bisherigen Downloads bleiben erhalten.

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

## Einzelpakete zurücksetzen

Öffne den jeweiligen Installer erneut, wähle dieselbe Spieldatei und bestätige die Wiederherstellung. **Vor einem HotA-Update zuerst die Pakete aus 1.0.0, danach gegebenenfalls den alten Menüpatch zurücksetzen.** Nach einem Spielupdate keine alten Sicherungen einspielen.

Die Sicherungen heißen Erathia-Sicherung-Kampagnentexte-181, Erathia-Sicherung-Sprachausgabe-181, Erathia-Sicherung-Szenarien-181 und Erathia-Sicherung-Klinge-GOG. Behalte sie im Spielordner. Der Installer prüft sowohl die gesicherten als auch die installierten Dateien und verweigert bei Abweichungen das Überschreiben.

## Was ändern die Einzelpakete?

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
