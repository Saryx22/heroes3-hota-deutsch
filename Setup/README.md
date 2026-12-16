# ESD-Setup für Windows x64

Einstiegspunkt ist Paket.cs. Die übrigen C#-Dateien enthalten die einzelnen Installationsschritte. Die in der veröffentlichten EXE eingebetteten Übersetzungsdaten und synthetischen Aufnahmen heißen Inhalt. Um die Daten für einen lokalen Neubau zu übernehmen, legt die geprüfte EXE in diesen Ordner. Führt in Windows PowerShell die folgenden Befehle aus.

Die Schriftanpassungen und die Trennstellen der Kreaturennamen stehen in `Schrift.tsv` für die Offline-Installation und in `SchriftPlus.tsv` für die Installation mit dem klassischen Sprachpaket. Beide Dateien enthalten die Änderungen für die jeweilige Ausgangsfassung.

~~~powershell
$exe = Get-Item -LiteralPath .\ESD-1.0.4-Setup.exe
if ((Get-FileHash -LiteralPath $exe.FullName).Hash -ne "3fd67269c9b6990fdd7781ee6b64e1c869ec82a3c6ff17bf9ed3b170690c346a") { throw "Andere EXE" }
$assembly = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe.FullName))
$resource = $assembly.GetManifestResourceStream("Inhalt")
$target = [IO.File]::Open((Join-Path $PWD 'Inhalt.zip'), [IO.FileMode]::CreateNew)
try { $resource.CopyTo($target) } finally { $target.Dispose(); $resource.Dispose() }
.\Bauen.cmd
~~~

Bauen.cmd verwendet den Windows-Compiler für .NET Framework. Die Versionsprüfung vergleicht die veröffentlichte Binärdatei, deshalb kann ein eigener Build als abweichend erscheinen.

Der Prüfmodus für eine unveränderte Spielkopie läuft ohne Ersetzen der Spieldateien. Er benötigt temporären Speicher.

~~~powershell
.\Erathia.exe check "D:\Spiele\Heroes III" auto | Out-String
~~~

Ohne das Argument auto wird der reduzierte Offline-Modus geprüft. Alternativ dient der vollständige Pfad zu HoMM3DE_RELEASE.7z als drittes Argument. Bei der erweiterten Installation muss die Prüfsumme des Archivs e0eb968d32d193614849dd8e3e22db7b7a627673f1cff7d0f510f746e43e40d7 lauten.
