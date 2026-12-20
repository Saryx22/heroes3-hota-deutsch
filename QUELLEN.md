# Mitwirkende und Quellen

Erathia spricht Deutsch ist ein unabhängiges Fanprojekt für Heroes III Complete und HotA 1.8.1. Es besteht keine offizielle Verbindung zu Ubisoft, den ursprünglichen Entwicklern oder der HotA Crew.

- Heroes of Might and Magic III von New World Computing und 3DO. Die Rechte am Spiel liegen bei den jeweiligen Rechteinhabern. [Heroes III Complete bei GOG](https://www.gog.com/en/game/heroes_of_might_and_magic_3_complete_edition)
- [HotA Crew](https://h3hota.com/) und [Heroes III HD Mod](https://sites.google.com/site/heroes3hd/) für die Erweiterung und den technischen Unterbau. Der Screenshot demonstriert die installierte Oberfläche bei der Versionskontrolle. Spielgrafik und Marken bleiben Eigentum der jeweiligen Rechteinhaber.
- [HoMM3-German v1.10.3](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3) von heroesiiifan und [Mitwirkenden](https://github.com/heroesiiifan/HoMM3-German/blob/HEAD/CREDITS.md). Der frühere Menüpatch 0.1.0 bezieht sich auf dieses separat herunterzuladende Paket. Danke insbesondere an die Übersetzer der früheren Fanprojekte, Darktobas, Libavi sowie [victorwss](https://github.com/victorwss/homm3-hota-translate) für die Arbeit an der Sprachunterstützung.
- [Lizenzangaben des Basispakets](https://github.com/heroesiiifan/HoMM3-German#lizenz). Die dortige CC0-Erklärung betrifft die neu entstandenen Übersetzungen dieses Projekts. Für andere Inhalte gelten die jeweiligen Rechte.
- Die ergänzenden Übersetzungen, Menügestaltung und der Installer wurden mit KI-Unterstützung entwickelt. Für Texte kamen unter anderem TranslateGemma und OPUS-MT zum Einsatz. Die zwei separaten Hörproben wurden mit Qwen3-TTS und eigens entworfenen Stimmen erstellt.

## Kampagnentexte und Sprachausgabe

Für 1.0.5 wurden neun kurze Passagen mit Qwen3-TTS Base nachvertont. Vier Fabrikpassagen und Kilgor basieren auf den bisherigen synthetischen ESD-Stimmen. Bei Catherine, Yog und zwei Passagen von Gelu dienten Ausschnitte der klassischen deutschen Aufnahmen als Stimmvorlage. Die Vollinstallation setzt diese vier synthetischen Ergänzungen in die lokal aus HoMM3-German eingebundenen Szenen ein. Die Offlineinstallation lässt die klassischen Kampagnen auf Englisch.

Für 1.0.4 wurden die 17 Stimmen mit [Qwen3-TTS VoiceDesign](https://huggingface.co/Qwen/Qwen3-TTS-12Hz-1.7B-VoiceDesign) entworfen. Als Referenzen für die weiteren Sätze mit [Qwen3-TTS Base](https://huggingface.co/Qwen/Qwen3-TTS-12Hz-1.7B-Base) dienten diese synthetischen Hörproben. Die 68 klassischen Aufnahmen werden wie bisher erst bei der Installation aus HoMM3-German eingebunden.

- Geschichten, Figuren und englische Vorlagen stammen aus den fünf Kampagnen der HotA Crew. Die frühere Fassung 0.2.0 griff auf Arbeit aus HoMM3-German zurück. Besonderer Dank gilt Darktobas für die Kampagnenarbeit und heroesiiifan für das Sprachpaket. Die [Frage zur Zuordnung einzelner Beiträge](https://github.com/heroesiiifan/HoMM3-German/issues/11) ist noch offen. Für die Kampagnen als Ganzes wird keine CC0-Freigabe behauptet.
- Für 1.0.0 wurden 190 Felder an der englischen Vorlage neu bearbeitet. 179 Texte änderten sich. Elf kurze Titel blieben erhalten. Frühere Übersetzungen und die vertrauten deutschen Spielbegriffe haben die Entwicklung mitgeprägt. Die eigenständige Installation benötigt das andere Sprachpaket nicht. Die Herkunft einzelner Formulierungen lässt sich nicht durchgehend trennen.
- Die deutschen Rollen wurden mit [Qwen3-TTS](https://github.com/QwenLM/Qwen3-TTS) anhand von Rollenbeschreibungen gestaltet und synthetisch gesprochen. Bei 13 Szenen ergänzt der Installer die vorhandenen Geräusche aus der lokalen Installation.
- Dieses unabhängige Projekt hat keine offizielle Freigabe der HotA Crew. Die Kampagnenzusätze enthalten keine Originalaufnahmen, Musik, Karten oder Spielarchive. Die Installer setzen die Änderungen auf der Spielkopie des Nutzers ein.

Für Rückfragen zu einer Quelle oder einem Inhalt bitte ein [Issue eröffnen](https://github.com/Saryx22/heroes3-hota-deutsch/issues/new/choose).

## Zusatzpakete zu 1.0.0

Die Vorlagen zu Armageddon’s Blade stammen von New World Computing und 3DO. Die zusätzlichen HotA-Karten stammen von den jeweiligen Kartenautoren und der HotA Crew. Die englischen Dateien werden lokal beim Spieler vorausgesetzt. ESD liefert für Karten und Kampagnen Änderungen an Textfeldern. Die 33 zusätzlichen Aufnahmen entstanden mit Qwen3-TTS und synthetisch gestalteten Stimmen. Es sind keine Aufnahmen aus offiziellen Ausgaben oder aus dem früheren Fanpaket enthalten.

Die Texte wurden anhand der englischen Vorlagen mit TranslateGemma, OPUS-MT und redaktioneller Überarbeitung erstellt. Bezeichnungen orientieren sich auch an den deutschen Spieltabellen, den oben genannten Vorarbeiten der Gemeinschaft und der bisherigen lokalen Fassung. Dies ist keine Erklärung über eine Freigabe fremder Werke. Zu den historischen Ausgaben siehe [Armageddon’s Blade bei der OGDB](https://ogdb.eu/index.php?section=title&titleid=1905) und [die deutschsprachige Übersicht zum Spiel](https://de.wikipedia.org/wiki/Heroes_of_Might_and_Magic_III).


## Ein-Datei-Setup

Das Setup verbindet die ESD-Module mit einer optionalen, separat bezogenen Quelle. [HoMM3-German v1.10.3](https://github.com/heroesiiifan/HoMM3-German/releases/tag/v1.10.3) liefert unter anderem die klassische deutsche Sprachausgabe, Kampagnen, Spieltexte und die Grundlage der erweiterten HotA-Oberfläche. Der Download erfolgt mit Zustimmung direkt vom Projekt. Die EXE enthält Referenzen auf diese Daten sowie Änderungen an Texten und Darstellungen. Die früheren Originalaufnahmen und die Spracharchive sind nicht in die EXE eingebettet. Die Mitwirkenden sind in den [Credits des Sprachprojekts](https://github.com/heroesiiifan/HoMM3-German/blob/HEAD/CREDITS.md) aufgeführt. Die Einbindung ist keine offizielle Freigabe.

## Mehrspieler ab 1.0.6

Der Lobby-Hinweis stammt von baratorch. Die überarbeiteten deutschen Texte basieren auf den englischen und deutschen Sprachdateien des HD-Mods. ESD enthält die geänderten Texte und prüft die lokal vorhandenen Dateien. Die Online-Lobby gehört zu HoMM3 HD+ und wird unabhängig von der HotA Crew betrieben.
