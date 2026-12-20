using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

static partial class Paket {
 const string Hinweis="Die Online-Lobby gehört zu HoMM3 HD+. Die HotA Crew ist {weder} für die Entwicklung {noch} für den Support der Lobby zuständig. Bei Zugangsproblemen postet bitte keine Beschwerden im HotA-Discord oder auf anderen Seiten des Projekts.\n\nHotA ist nicht auf Gewinn ausgerichtet. In 16 Jahren hat die HotA Crew nie Spenden angenommen. Wer die Lobby unterstützt, unterstützt den Entwickler von HoMM3 HD+, nicht HotA.\n\n";
 static readonly Dictionary<string,string[]> HD = new Dictionary<string,string[]> {
  {"HD_HOTA.dll",new[]{"8532b6c9950ccfd3a3c617a145576e3f87deff24766c6ebf3b0a3f5352431f6b","b3d4da4530eb5aad33df63b44f689fa6c2238e3bd88388e5f9d43286a2483169"}},
  {"_HD3_Data/Lang/#de.ini",new[]{"ae67f924ce7a521c26b838f3a1b297f91c4d2afa6e7e6826309587db505e580d","d79497ab39f1b718e6f4627a5a88f44bdd29387d1049f582127fc0bff9a13ec3"}}
 };
 static readonly Dictionary<string,string> Wortlaut = new Dictionary<string,string> {
  {"IDC_S_FILTER","Skalierfilter:"},
  {"IDC_BTN_OK","OK"},
  {"IDC_BTN_CANCEL","Abbrechen"},
  {"IDC_BTN_DEFAULT","Standard"},
  {"IDC_CHK_AF","Kartenkorrektur:"},
  {"CreateHdExeHelp","Verwendet für GameRanger die Schaltfläche [HD-EXE erstellen]. Das hilft auch, wenn [Start] oder die Verknüpfung nicht funktioniert."},
  {"IDC_BTN_RECOMMENDED","Empfohlene Grafikoptionen"},
  {"IDC_S_DONATE","Spende für das HoMM3-HD-Projekt"},
  {"IDC_BTN_UNINSTALL","HoMM3 HD deinstallieren"},
  {"RoadType","Straßentyp"},
  {"FixGameplayBugs","Spielfehler beheben"},
  {"WaitNetOk","Uhr erst nach Bestätigung mit OK starten"},
  {"WaitPlayersPassword","Noch nicht alle Spieler haben ihr Passwort eingegeben.\r\nBitte warten ..."},
  {"WrongPassword","Das Spiel kann nicht starten. Mindestens ein Passwort ist falsch."},
  {"RemoveProtection","Passwortschutz entfernen"},
  {"ApplyQBattleResult","Kampfergebnis übernehmen"},
  {"QuickFinishBattle","Kampf per {Schnellkampf} beenden?"},
  {"ReplayableQC","Wiederholbarer Schnellkampf"},
  {"Crash Message","Ein schwerwiegender Fehler ist aufgetreten.\r\nEin Fehlerbericht wurde als HD_CRASH_LOG.TXT gespeichert.\r\nBitte sendet ihn an baratorch@gmail.com."},
  {"Town.Recruit","%s rekrutieren"},
  {"Town.BuyAllAvailable","Alle verfügbaren Truppen rekrutieren {([Strg] ohne Bestätigung, [Alt] ohne aufgewertete Einheiten)}"},
  {"SwapMgr.TransferOne","%s übertragen {([Alt] alle bis auf eine Einheit übertragen)}"},
  {"SwapMgr.TransferOneAlt","Alle bis auf eine Einheit übertragen: %s"},
  {"SwapMgr.TransferArmy","Alle Truppen übertragen"},
  {"SwapMgr.TransferArts","Alle Artefakte übertragen {([Strg] nur angelegte, [Umschalt] nur aus dem Rucksack)}"},
  {"SwapMgr.TransferArtsCtrl","Angelegte Artefakte übertragen"},
  {"SwapMgr.TransferArtsShift","Artefakte aus dem Rucksack übertragen"},
  {"SwapMgr.ExchangeArts","Artefakte tauschen {([Strg] nur angelegte, [Umschalt] nur aus dem Rucksack)}"},
  {"SwapMgr.ExchangeArtsCtrl","Angelegte Artefakte tauschen"},
  {"SwapMgr.ExchangeArtsShift","Artefakte aus dem Rucksack tauschen"},
  {"Update.Available","HoMM3 HD %s ist verfügbar. Jetzt herunterladen (%d KB) und installieren?"},
  {"OneInstance","Das Programm läuft bereits."},
  {"NoJoined","Warte auf die anderen Spieler ..."},
  {"RMG.UnknownError","Beim Erstellen der Karte ist ein Fehler aufgetreten.\r\n\r\nBitte sendet die Datei HD_CRASH_LOG.TXT zur Fehlersuche an baratorch@gmail.com."},
  {"SecondSkills","Sekundärfertigkeiten"},
  {"BikFailed","Das Bink-Video konnte nicht abgespielt werden.\r\n\r\nPrüft die Spielinstallation und die verwendete Version von binkw32.dll."},
  {"PvPNeutralCombat","PvP-Kampf gegen neutrale Truppen"},
  {"SimTurnInterrupted","Gleichzeitige Züge unterbrochen"},
  {"SimTurnSoftLanding","Gleichzeitige Züge unterbrochen.\r\nEuer aktueller Zug wird rückgängig gemacht."},
  {"SimTurnOption","Gleichzeitige Züge {bis (Monat, Woche, Tag)}"},
  {"SimTurnLoad","Ab dem nächsten Tag sind gleichzeitige Züge möglich."},
  {"QuestLog.ShowOnMap","Klicken, um das Ziel auf der Karte anzuzeigen"},
  {"QuestLog.Days","{Verbleibende Tage: %d}"},
  {"LC_GameRoom","SPIELRAUM"},
  {"LC_EnRoomL","ENGLISCHER CHATRAUM"},
  {"LC_RuRoomL","RUSSISCHER CHATRAUM"},
  {"LC_PlRoomL","POLNISCHER CHATRAUM"},
  {"LC_CanntConnect","Verbindung zum Server fehlgeschlagen."},
  {"LC_ServerWillStop","Die Server werden in %d Min. heruntergefahren."},
  {"LC_CanntResume","Das Spiel kann nicht fortgesetzt werden."},
  {"LC_Reconnecting","Verbindung zum Server wird wiederhergestellt ..."},
  {"LC_NeedUpdate","Ihr benötigt HoMM3 HD ab Version %s.\r\n\r\nMöchtet Ihr das Update herunterladen?"},
  {"LC_WrongPassword","Name oder Passwort falsch."},
  {"LC_YouBanned","Der Serveradministrator hat Euch für die Lobby gesperrt."},
  {"LC_Login","{Anmeldung}"},
  {"LC_Password","Passwort:"},
  {"LC_BtnLogin","ANMELDEN"},
  {"LC_BtnRegister","KONTO ERSTELLEN"},
  {"LC_PasswordLen","Das Passwort muss mindestens vier Zeichen lang sein."},
  {"LC_RegFailedName","Dieser Name ist bereits vergeben."},
  {"LC_RegFailedEmail","Diese E-Mail-Adresse ist bereits registriert."},
  {"LC_RegFailedUnk","Die Registrierung ist aus unbekanntem Grund fehlgeschlagen."},
  {"LC_RegSuccess","Registrierung erfolgreich."},
  {"LC_HostNew","{Neues Spiel erstellen}"},
  {"LC_Descr","Spielbeschreibung:"},
  {"LC_Ranked","Ranglistenspiel"},
  {"LC_HostName","GASTGEBER"},
  {"LC_BtnDescrL","SPIELBESCHREIBUNG"},
  {"LC_BtnWin","SIEGE"},
  {"LC_BtnLose","NIEDERLAGEN"},
  {"LC_BtnClose","SCHLIESSEN"},
  {"LC_Host","Gastgeber"},
  {"LC_BtnAdmitDefeat","AUFGEBEN"},
  {"LC_ConfirmDraw","Euer Gegner bietet Euch ein Remis an.\r\n\r\nNehmt Ihr das Angebot an?"},
  {"LC_NotAgreeDraw","Euer Gegner lehnt das Remis ab."},
  {"LC_RezWarn","Für die Online-Lobby benötigt Ihr eine Spielauflösung von mindestens 830 x 664 Pixeln."},
  {"LC_CS_RA_MAD","Ihr seid jetzt Administrator. Neue Chaträume und Werkzeuge stehen Euch zur Verfügung. Mehr dazu mit /help."},
  {"LC_CS_RA_UPG","Ihr wurdet zum Administrator befördert."},
  {"LC_CS_RM_DOW","Ihr wurdet zum Moderator zurückgestuft."},
  {"LC_CS_RM_MAD","Ihr seid jetzt Moderator. Neue Chaträume und Werkzeuge stehen Euch zur Verfügung. Mehr dazu mit /help."},
  {"LC_CS_RM_REM","Ihr seid kein Moderator mehr."},
  {"LC_CS_RA_REM","Ihr seid kein Administrator mehr."},
  {"LC_CS_RO_MAD","Ihr habt jetzt nur noch Leserechte."},
  {"LC_CS_RO_REM","Ihr dürft wieder schreiben."},
  {"LC_CS_CC_MAD","Bitte beachtet die Verhaltensregeln der Online-Lobby. Bei Verstößen kann Euch das Schreibrecht entzogen werden.\r\n\r\nDie Regeln findet Ihr unter https://sites.google.com/view/hota-lobby-en/rules_conduct"},
  {"LC_NameSpace1","Der Name darf nicht mit einem Leerzeichen beginnen."},
  {"LC_NameSpace2","Der Name darf nicht mit einem Leerzeichen enden."},
  {"LC_OpenPrivate","PRIVATEN CHAT ÖFFNEN"},
  {"LC_AddToBlacklist","BLOCKIEREN"},
  {"LC_RemoveFromFriends","AUS FREUNDESLISTE ENTFERNEN"},
  {"LC_RemoveFromBlacklist","BLOCKIERUNG AUFHEBEN"},
  {"LC_LobbyRules","Diese Regeln gelten für öffentliche Chaträume und öffentliche Beiträge wie Nachrichten, Spielbeschreibungen und Spielernamen. Sie betreffen weder private Nachrichten noch das Verhalten im Spiel.\r\n\r\nVerboten sind:\r\n1. Obszöne Ausdrücke, Belästigungen, Drohungen und Provokationen gegenüber anderen Spielern.\r\n2. Sinnlose oder themenfremde Beiträge, übermäßig viele Nachrichten und übertriebene Textformatierung.\r\n3. Andere Sprachen als die des jeweiligen Chatraums. Bei Bedarf ist Englisch in allen Chaträumen erlaubt.\r\n4. Werbung.\r\n5. Gefährliche Links und Verweise auf anstößige, provozierende oder obszöne Inhalte, etwa Pornografie oder verstörende Bilder.\r\n6. Die Arbeit der Administration öffentlich zu beurteilen oder zu behindern.\r\n\r\nBei Verstößen kann die Administration nach eigenem Ermessen folgende Maßnahmen ergreifen, um ein angenehmes Miteinander zu gewährleisten:\r\n- Bereits veröffentlichte Nachrichten oder Spielbeschreibungen zensieren.\r\n- Das Schreibrecht entziehen. Betroffene können weder Nachrichten senden noch Spielbeschreibungen ändern.\r\n- Einzelne Konten sperren.\r\n- Den Zugang zur Lobby vollständig sperren."},
  {"LC_PlayerCrash","Bei Spieler {%s} ist ein kritischer Fehler aufgetreten."},
  {"LC_BtnOfferInterrupt","UNTERBRECHUNG VORSCHLAGEN"},
  {"LC_OfferInterrupt","Möchtet Ihr vorschlagen, die Partie zu unterbrechen?"},
  {"LC_ConfirmInterrupt","Euer Gegner möchte die Partie unterbrechen.\r\n\r\nSeid Ihr einverstanden?"},
  {"LC_NotAgreeInterrupt","Euer Gegner lehnt die Unterbrechung ab."},
  {"LC_BtnMainMenu","ZUM HAUPTMENÜ"},
  {"LC_BtnQuit","SPIEL BEENDEN"},
  {"LC_ReloginKick","Ihr könnt mit demselben Konto nicht zweimal gleichzeitig angemeldet sein."},
  {"LC_FinishRankedTitle","{Ranglistenspiel beenden}"},
  {"LC_Reconnecting2","Verbindung wiederhergestellt. Warte auf Serverdaten ..."},
  {"LC_Reconnecting3","Serverdaten empfangen. Warte auf die Daten der Spieler ..."},
  {"LC_Reconnecting4","Daten von %s empfangen."},
  {"LC_Reconnecting5","Bitte bleibt im Spiel! Sobald die Verbindung wieder steht, geht die Partie weiter."},
  {"LC_Reconnecting6","Noch einen Moment, gleich geht es weiter."},
  {"TournamentRules","Turnierregeln"},
  {"MSG_CANT_ENTER","Die {Turnierregeln} verbieten Euch hier den Zutritt."},
  {"MSG_CANT_DIG","Nach den Turnierregeln dürft Ihr erst ab dem zweiten Monat nach dem Gral graben."},
  {"MSG_RED_RUSH","{Turnierregeln}\r\n\r\nDenkt an die Regel für den frühen Angriff von Rot!"},
  {"MSG_HIT_RUN","{Turnierregeln}\r\n\r\nDas ist nicht erlaubt, weil Ihr in der ersten Runde gezaubert habt."},
  {"MSG_HIT_RUN_STATBAR","{Turnierregeln:} Nicht erlaubt, da Ihr in Runde 1 gezaubert habt."},
  {"MSG_CANT_BUILD","Die {Turnierregeln} verbieten den Bau dieses Gebäudes."},
  {"MSG_CANT_UPGR","Nach den {Turnierregeln} dürft Ihr diese Kreatur nicht aufwerten."},
  {"MSG_CANT_RECRUIT","Nach den {Turnierregeln} dürft Ihr diese Kreatur nicht rekrutieren."},
  {"MSG_NO_CAST_ON_SM_MAPS","Die {Turnierregeln} verbieten den Einsatz von {%s}\r\nauf Karten der Größen {S} und {M}."},
  {"MSG_NO_SCROLL_CAST_WO_GM","Nach den {Turnierregeln} benötigt Ihr für den Zauber\r\n{%s} von einer Schriftrolle\r\neine Magiergilde der Stufe %d."},
  {"MSG_NO_SCROLL_CAST_WO_GM_M200","{Turnierregeln} m-200:\r\nFür Zauber der Stufe %d benötigt Ihr eine Magiergilde der Stufe %d\r\noder zwei Magiergilden der Stufe 3."},
  {"MSG_CLEAR","Leeren"},
  {"MSG_RND_VS_RND","{Zufall} gegen {Zufall}"},
  {"MSG_HW_RULES","Turnierregeln"},
  {"MSG_HIDE_HW_OPT","PvP-Optionen ausblenden"},
  {"MSG_REBUILD_GM","Magiergilde neu bauen"},
  {"MSG_LEVEL","Stufe:"},
  {"MSG_BAN_OBJECTS","Objekte ausschließen:"},
  {"MSG_2ND_LEVEL","Immer Stufe 2 bauen"},
  {"MSG_2ND_STACK","Immer zweiter Trupp"},
  {"MSG_WAITING","{Warten}"},
  {"MO_SimTurnThrough","Gleichzeitige Züge bis  "},
  {"MO_MonthWeakDay","   (Monat, Woche, Tag)"},
  {"LCS_PrivateSound","Ton bei privaten Nachrichten"},
  {"LCS_FromFriendsOnly","Private Nachrichten nur von Freunden und im Spiel von Gegnern"},
  {"LC_ReadOnly","Nur Leserechte"},
  {"LC_Leaver","Spielabbrecher"},
  {"LC_Cheater","Betrüger"},
  {"LC_CheaterLeaver","Betrüger, Spielabbrecher"},
  {"LC_LeaverReadOnly","Spielabbrecher, nur Leserechte"},
  {"LC_CheaterReadOnly","Betrüger, nur Leserechte"},
  {"LC_CheaterLeaverReadOnly","Betrüger, Spielabbrecher, nur Leserechte"},
  {"LC_Donor","Gesegneter Wohltäter"},
  {"LC_TopDonor","König der Wohltäter"},
  {"LC_ActiveTopDonor","Gesegneter König der Wohltäter"},
  {"LC_Support","Kundendienst"},
  {"LC_Creator","HotA-Entwickler"},
  {"LC_Baratorch","Entwickler der Online-Lobby"},
  {"LC_H_HasBlackMark","%s ist mit einem schwarzen Zeichen als Betrüger markiert.\r\n\r\nMöchtet Ihr wirklich beitreten?"},
  {"LC_H_HasGrayMark","%s ist mit einem grauen Zeichen als Spielabbrecher markiert.\r\n\r\nMöchtet Ihr wirklich beitreten?"},
  {"LC_J_HasBlackMark","%sSpieler %s ist mit einem schwarzen Zeichen als Betrüger markiert."},
  {"LC_J_HasGrayMark","%sSpieler %s ist mit einem grauen Zeichen als Spielabbrecher markiert."},
  {"LC_NameCensored","Der Name %s ist unzulässig.\r\n\r\nBitte wählt einen anderen Namen."},
  {"LC_LoginCensored","Euer Kontoname ist unzulässig.\r\nBitte wählt einen anderen Namen."},
  {"LC_RenameLogin","UMBENENNEN UND ANMELDEN"},
  {"ProtectSaves","Spielstände mit Passwort schützen"},
  {"MSG_REBUILD_LIB","Bibliothek neu bauen"},
  {"SpellConfirm","%s schadet allen Kreaturen!\r\nMöchtet Ihr den Zauber wirklich wirken?"},
  {"LC_Donate2","SONDERSTATUS ERHALTEN"},
  {"LC_RoomsOpenClosed","GESCHLOSSENE PRIVATCHATS ÖFFNEN"},
  {"LC_RoomsSortByDate","Privatchats nach der letzten Nachricht sortieren"},
  {"LC_RoomsSortByName","Privatchats nach Namen sortieren"},
  {"LC_RankedRules","RANGLISTENREGELN"},
  {"LC_RulebreakerLeaver","Regelbrecher, Spielabbrecher"},
  {"LC_RulebreakerReadOnly","Regelbrecher, nur Leserechte"},
  {"LC_RulebreakerLeaverReadOnly","Regelbrecher, Spielabbrecher, nur Leserechte"},
  {"LC_H_HasLightBlackMark","%s ist mit einem grauen Zeichen als Regelbrecher markiert.\r\n\r\nMöchtet Ihr wirklich beitreten?"},
  {"LC_J_HasLightBlackMark","%sSpieler %s ist mit einem grauen Zeichen als Regelbrecher markiert."},
  {"LC_J_CannotRanked","Ihr könnt keinem Ranglistenspiel beitreten."},
  {"LC_NameChars","Erlaubt sind die Buchstaben A bis Z und a bis z, die Ziffern 0 bis 9,\r\nUnterstrich (_), Bindestrich (-) und Punkt (.)."},
  {"LC_NamePeriod","Der Name darf nicht mit einem Punkt enden."},
  {"LC_GamesHistory","SPIELVERLAUF"},
  {"LC_WaitReconnect","Der Lobbyserver hat die Verbindung zu %s verloren. Er wartet auf die Rückkehr von %s. Die Partie läuft bis zu %u Minuten weiter ..."},
  {"LC_WaitReconnectRanked","Der Lobbyserver hat im {Ranglistenspiel} die Verbindung zu %s verloren. Er wartet auf die Rückkehr von %s. Die Partie läuft bis zu %u Minuten weiter ..."},
  {"LC_OfferDrawLimit","Ihr könnt pro Zug höchstens zweimal ein Remis anbieten."},
  {"LC_OfferDrawWaiting","Ihr könnt nur ein Remis anbieten, wenn Ihr am Zug seid."},
  {"LC_EndSimTurn","GLEICHZEITIGE ZÜGE\r\nBEENDEN"},
  {"LC_EndSimTurnConfirm","Möchtet Ihr die gleichzeitigen Züge vorzeitig beenden?"},
  {"LC_BtnLeaveWin","SIEG BEANSPRUCHEN"},
  {"LC_DeclareVictoryAsk","Möchtet Ihr den Sieg für Euch beanspruchen?"},
  {"LC_DeclareDrawAsk","Möchtet Ihr die Partie als Remis werten?"},
  {"LC_LeaveLeaveAsk","Möchtet Ihr die Partie ohne Wertung verlassen?\r\n\r\n(Ihr könnt später einen Spielstand laden und weiterspielen.)"},
 };
 static string Mehrspieler(Dictionary<string,string> before){
  var enc=Encoding.GetEncoding(1252);
  var result=new StringBuilder();
  foreach(var pair in HD){
   var n=pair.Key;
   var path=At(game,n);
   string label=n=="HD_HOTA.dll"?"Lobby-Hinweis":"HD-Sprachdatei";
   if(!File.Exists(path)){result.Append("\n"+label+" fehlt. Übersprungen.");continue;}
   byte[] data=File.ReadAllBytes(path);
   string h=Hash(data);
   if(h==pair.Value[1])continue;
   if(h!=pair.Value[0]){result.Append("\n"+label+" weicht ab. Übersprungen.");continue;}
   if(n=="HD_HOTA.dll"){
    var bytes=enc.GetBytes(Hinweis);
    Check(bytes.Length<=467,"Lobby-Hinweis zu lang.");
    Array.Clear(data,2098839,467);
    bytes.CopyTo(data,2098839);
   }else{
    data=enc.GetBytes(Regex.Replace(enc.GetString(data),"^(<([^>]+)>\\s*=\\s*\")([^\"]*)\"",m=>{
     string v;
     return Wortlaut.TryGetValue(m.Groups[2].Value,out v)?m.Groups[1].Value+v+"\"":m.Value;
    },RegexOptions.Multiline));
   }
   Check(Hash(data)==pair.Value[1],"HD-Sprachprüfung fehlgeschlagen.");
   string target=At(stage,n);
   Directory.CreateDirectory(Path.GetDirectoryName(target));
   File.WriteAllBytes(target,data);
   before.Add(n,h);
  }
  return result.ToString();
 }
}
