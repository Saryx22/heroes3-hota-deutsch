# ESD-Setup für Windows x64

Seit 1.2.1 verpackt MenueArchiv.cs in der Vollinstallation elf Menügrafiken als zlib-Daten mit den ursprünglichen Typkennungen. Das Setup vergleicht alle entpackten Inhalte vor dem Einspielen.

Einstiegspunkt ist Paket.cs. Die übrigen C#-Dateien enthalten die einzelnen Installationsschritte. Die in der veröffentlichten EXE eingebetteten Übersetzungsdaten und synthetischen Aufnahmen heißen Inhalt. Um die Daten für einen lokalen Neubau zu übernehmen, legt die geprüfte EXE in diesen Ordner. Führt in Windows PowerShell die folgenden Befehle aus.

Die Schriftanpassungen und die Trennstellen der Kreaturennamen stehen in `Schrift.tsv` für die Offline-Installation und in `SchriftPlus.tsv` für die Installation mit dem klassischen Sprachpaket. Beide Dateien enthalten die Änderungen für die jeweilige Ausgangsfassung.

Seit 1.0.6 enthält `Mehrspieler.cs` die Änderungen am Lobby-Hinweis und an der deutschen HD-Sprachdatei. Pro Datei müssen die SHA-256-Prüfsummen vor und nach der Änderung stimmen. Das Setup liefert keine HD-Mod-DLL mit.

Seit 1.0.7 kürzt `Stufenaufstieg.cs` die Auswahlzeile in `GENRLTXT.TXT` nach dem Lektorat. Der Schritt prüft die Ausgangsfassung anhand der SHA-256-Prüfsumme und passt die Länge des Eintrags im LOD-Verzeichnis an.

Seit 1.0.8 ergänzt Wachen.cs die deutschen Ortsnamen und Wachenhinweise. Die weiteren Textschritte sind in Paket.cs in der Reihenfolge der Anwendung aufgeführt. Einzelkarten werden anhand ihrer entpackten Prüfsummen geprüft, da die Größe der GZip-Datei von der Laufzeit abhängen kann.

Für 1.2 werden zusätzlich die elf bearbeiteten Tonspuren aus der Ressource `Regie` benötigt. `Regie.cs` prüft die Ausgangsaufnahmen nach allen vorherigen Änderungen und ersetzt nur die betreffenden Einträge in den beiden Tonarchiven. Die Jeremy-Korrektur steckt in der Ressource `Inhalt` der Version 1.2. Die Pegeltabelle, Stimmen und Prüfsummen müssen aus derselben Version stammen.

Für den aktuellen Build verwendet ihr die Ressourcen aus dem oben genannten Setup. `Bauen.cmd` bindet zusätzlich `Lektorat.tsv` ein. Die Zeilen V und O ändern die Texte der Voll- bzw. Offlineinstallation. A ersetzt nach der Pegelanpassung vier kurze Abschnitte in drei Fabrik-Szenen. Anschließend ersetzt F in der Vollinstallation fünf Abschnitte in Heroes3.snd. K ersetzt in der Offlineinstallation nur den Abschnitt von Kilgor. Mot bleibt in beiden Varianten unverändert. Das fertige Änderungsverzeichnis liegt im Repository. Belasst es beim Bauen im selben Ordner wie die C#-Dateien.

`Lektorat.cs` prüft die SHA-256-Werte der Ausgangs- und Zielblöcke. Bei Kampagnen werden die komprimierten Missionsgrößen im Kopf neu eingetragen. Alle Änderungen erfolgen im temporären Arbeitsordner vor der bestehenden Sicherungs- und Installationsroutine. Ein neuer Build lässt sich mit `check` an einer unveränderten englischen Testkopie prüfen.

~~~powershell
$exe = Get-Item -LiteralPath .\ESD-1.2.1-Setup.exe
if ((Get-FileHash -LiteralPath $exe.FullName).Hash -ne "80f02729c205bf47ef63f9700a5e8d7683a56218dbf2c47a9fdd32bbe2d8a74e") { throw "Andere EXE" }
$assembly = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe.FullName))
$resource = $assembly.GetManifestResourceStream("Inhalt")
$target = [IO.File]::Open((Join-Path $PWD 'Inhalt.zip'), [IO.FileMode]::CreateNew)
try { $resource.CopyTo($target) } finally { $target.Dispose(); $resource.Dispose() }
$resource = $assembly.GetManifestResourceStream("Regie")
$target = [IO.File]::Open((Join-Path $PWD 'Regie.zip'), [IO.FileMode]::CreateNew)
try { $resource.CopyTo($target) } finally { $target.Dispose(); $resource.Dispose() }
.\Bauen.cmd
~~~

Bauen.cmd verwendet den Windows-Compiler für .NET Framework. Die Versionsprüfung vergleicht die veröffentlichte Binärdatei, deshalb kann ein eigener Build als abweichend erscheinen.

Der Prüfmodus für eine unveränderte Spielkopie läuft ohne Ersetzen der Spieldateien. Er benötigt temporären Speicher.

~~~powershell
.\Erathia.exe check "D:\Spiele\Heroes III" auto | Out-String
~~~

Ohne das Argument auto wird der reduzierte Offline-Modus geprüft. Alternativ dient der vollständige Pfad zu HoMM3DE_RELEASE.7z als drittes Argument. Bei der erweiterten Installation muss die Prüfsumme des Archivs e0eb968d32d193614849dd8e3e22db7b7a627673f1cff7d0f510f746e43e40d7 lauten.
