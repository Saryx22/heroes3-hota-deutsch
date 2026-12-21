using System;
using System.IO;
using System.Text;

static class Spezialitaeten {
 static readonly Encoding German=Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
 static int Num(byte[] b,int at){return BitConverter.ToInt32(b,at);}
 static byte[] ReplaceBlock(byte[] b,int start,int length,byte[] replacement){
  var result=new byte[checked(b.Length-length+replacement.Length)];
  Array.Copy(b,result,start);
  replacement.CopyTo(result,start);
  Array.Copy(b,start+length,result,start+replacement.Length,b.Length-start-length);
  return result;
 }
 // Only replace complete descriptions. The same effect can have different targets.
 // Positive counts refer to HEROSPEC, negative to HotA.dat. Empty title marks the entire specialty0 template.
 static readonly string[][] descriptions={
  new[]{"1","Bogenschützen und Scharfschützen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Bogenschützen und Scharfschützen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Greife und Königsgreife","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Greife und Königsgreife erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"3","Schwertkämpfer und Kreuzritter","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Schwertkämpfer und Kreuzritter erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"6","Balliste","Angriff und Verteidigung steigen um 30 % je 5 Heldenstufen (aufgerundet).","Angriff und Verteidigung der Balliste steigen um 30 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Kavalleristen und Kämpen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Kavalleristen und Kämpen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"3","Erste Hilfe","Der Trefferpunktebonus, den das Erste-Hilfe-Zelt den Truppen gewährt, steigt pro Heldenstufe um 5 %.","Die Spezialität „Erste Hilfe“ erhöht den Trefferpunktebonus des Erste-Hilfe-Zelts pro Heldenstufe um 5 %."},
  new[]{"1","Segen","Der Schaden gesegneter Truppen steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Segen – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"3","Schwäche","Bonus je nach Kreaturenstufe: +4 auf Stufe 1-2, +6 auf Stufe 3-4, +8 auf Stufe 5-6, +10 auf Stufe 7.","Schwäche senkt den Angriff je nach Kreaturenstufe zusätzlich um 4 (Stufe 1-2), 6 (Stufe 3-4), 8 (Stufe 5-6) oder 10 (Stufe 7)."},
  new[]{"1","Frostring","Der Zauberschaden steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Frostring – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"1","Mönche und Zeloten","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Mönche und Zeloten erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Gebet","Bonus je nach Kreaturenstufe: +3 auf Stufe 1-4, +2 auf Stufe 5-6, +1 auf Stufe 7.","Gebet erhöht Angriff, Verteidigung und Geschwindigkeit je nach Kreaturenstufe zusätzlich um 3 (1-4), 2 (5-6) oder 1 (7)."},
  new[]{"1","Zwerge und Kampfzwerge","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Zwerge und Kampfzwerge erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Dendroidenwachen und Dendroidensoldaten","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Dendroidenwachen und Dendroidensoldaten erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Waldelfen und Großelfen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Waldelfen und Großelfen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Einhörner und Kriegseinhörner","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Einhörner und Kriegseinhörner erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Drachentöter","Bonus je nach Kreaturenstufe: +20 auf Stufe 1-2, +16 auf Stufe 3-4, +12 auf Stufe 5-6, +8 auf Stufe 7.","Drachentöter – Angriffsbonus gegen die betroffenen Gegner je eigener Kreaturenstufe: +20 (1-2), +16 (3-4), +12 (5-6), +8 (7)."},
  new[]{"1","Heilung","Die Wirkung steigt um 10 % je (8 - n) Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Heilung – Mehr geheilte Trefferpunkte\nPro Heldenstufe: 10 % / (8 - Kreaturenstufe)\nBeispiel für Heldenstufe 10 (gerundet)\n1=14% 2=17% 3=20% 4=25% 5=33% 6=50% 7=100%"},
  new[]{"2","Fortuna","Der Zauber erhöht das Glück stets um 3.","Fortuna erhöht das Glück stets um 3."},
  new[]{"1","Eisstrahl","Der Zauberschaden steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Eisstrahl – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"1","Pegasi und Silberpegasi","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Pegasi und Silberpegasi erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Stein-Wasserspeier und Obsidian-Wasserspeier","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Stein-Wasserspeier und Obsidian-Wasserspeier erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"2","Dschinns und Meisterdschinns","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Dschinns und Meisterdschinns erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Steingolems und Eisengolems","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Steingolems und Eisengolems erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Nagas und Nagaköniginnen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Nagas und Nagaköniginnen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Hypnose","Die Wirkung steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Hypnose – Höhere Trefferpunktegrenze\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"1","Magier und Erzmagier","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Magier und Erzmagier erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Blitzstrahl-Salve","Der Zauberschaden steigt um 5 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Blitzstrahl-Salve – Zusätzlicher Schaden\nPro Heldenstufe: 5 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=50% 2=25% 3=17% 4=13% 5=10% 6=8% 7=7%"},
  new[]{"3","Eile","Bonus je nach Kreaturenstufe: +3 auf Stufe 1-4, +2 auf Stufe 5-6, +1 auf Stufe 7.","Eile – Bonus auf Geschwindigkeit je Kreaturenstufe: +3 (1-4), +2 (5-6), +1 (7)."},
  new[]{"1","Höllenhunde und Zerberi","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Höllenhunde und Zerberi erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Efreet und Efreetsultane","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Efreet und Efreetsultane erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Dämonen und gehörnte Dämonen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Dämonen und gehörnte Dämonen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Imps und Vertraute","Geschwindigkeit +1. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet).","Imps und Vertraute erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet)."},
  new[]{"1","Gogs und Magogs","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Gogs und Magogs erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Grottenteufel und Grottenlords","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Grottenteufel und Grottenlords erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Inferno","Der Zauberschaden steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Inferno – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"2","Blutdurst","Bonus je nach Kreaturenstufe: +10 auf Stufe 1-2, +8 auf Stufe 3-4, +6 auf Stufe 5-6, +4 auf Stufe 7.","Blutdurst – Bonus auf Nahkampfangriff je Kreaturenstufe: +10 (1-2), +8 (3-4), +6 (5-6), +4 (7)."},
  new[]{"1","Feuerball","Der Zauberschaden steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Feuerball – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"1","Wandelnde Tote und Zombies","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Wandelnde Tote und Zombies erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Vampire und Vampirlords","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Vampire und Vampirlords erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Liche und Todes-Liche","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Liche und Todes-Liche erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Geister und Gespenster","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Geister und Gespenster erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Schwarze Ritter und Schattenritter","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Schwarze Ritter und Schattenritter erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Skelette und Skelettkrieger","Geschwindigkeit +1. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet).","Skelette und Skelettkrieger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet)."},
  new[]{"1","Kleine Todeswelle","Der Zauberschaden steigt um 10 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Kleine Todeswelle – Zusätzlicher Schaden\nPro Heldenstufe: 10 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"2","Meteorregen","Der Zauberschaden steigt um 5 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Meteorregen – Zusätzlicher Schaden\nPro Heldenstufe: 5 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=50% 2=25% 3=17% 4=13% 5=10% 6=8% 7=7%"},
  new[]{"1","Tote beleben","Die Wirkung steigt um 5 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Tote beleben – Mehr wiederbelebte Trefferpunkte\nPro Heldenstufe: 5 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=50% 2=25% 3=17% 4=13% 5=10% 6=8% 7=7%"},
  new[]{"4","Steinhaut","Bonus je nach Kreaturenstufe: +10 auf Stufe 1-2, +8 auf Stufe 3-4, +6 auf Stufe 5-6, +4 auf Stufe 7.","Steinhaut – Bonus auf Verteidigung je Kreaturenstufe: +10 (1-2), +8 (3-4), +6 (5-6), +4 (7)."},
  new[]{"1","Harpyien und Harpyienhexen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Harpyien und Harpyienhexen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Minotauren und Minotaurenkönige","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Minotauren und Minotaurenkönige erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Betrachter und Augen des Bösen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Betrachter und Augen des Bösen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Manticoren und Scorpicoren","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Manticoren und Scorpicoren erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Troglodyten und Infernotroglodyten","Geschwindigkeit +1. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet).","Troglodyten und Infernotroglodyten erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet)."},
  new[]{"2","Auferstehung","Die Wirkung steigt um 5 % je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Auferstehung – Mehr wiederbelebte Trefferpunkte\nPro Heldenstufe: 5 % / Kreaturenstufe\nBeispiel für Heldenstufe 10 (gerundet)\n1=50% 2=25% 3=17% 4=13% 5=10% 6=8% 7=7%"},
  new[]{"1","Zyklopen und Zyklopenkönige","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Zyklopen und Zyklopenkönige erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"1","Orks und Orkführer","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Orks und Orkführer erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Rocs und Donnervögel","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Rocs und Donnervögel erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Goblins und Hobgoblins","Geschwindigkeit +1. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet).","Goblins und Hobgoblins erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet)."},
  new[]{"3","Oger und Ogermagier","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Oger und Ogermagier erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Wolfsreiter und Wolfskrieger","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Wolfsreiter und Wolfskrieger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Präzision","Bonus je nach Kreaturenstufe: +10 auf Stufe 1-2, +8 auf Stufe 3-4, +6 auf Stufe 5-6, +4 auf Stufe 7.","Präzision – Bonus auf Fernkampfangriff je Kreaturenstufe: +10 (1-2), +8 (3-4), +6 (5-6), +4 (7)."},
  new[]{"1","Basilisken und Riesenbasilisken","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).","Basilisken und Riesenbasilisken erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"1","Gnolle und Gnollplünderer","Geschwindigkeit +1. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet).","Gnolle und Gnollplünderer erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % je Heldenstufe (aufgerundet)."},
  new[]{"1","Echsenmenschen und Echsenkrieger","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet).","Echsenmenschen und Echsenkrieger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"1","Gorgonen und Riesengorgonen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet).","Gorgonen und Riesengorgonen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"1","Schlangenfliegen und Drachenfliegen","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet).","Schlangenfliegen und Drachenfliegen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"1","Wyvern und Wyvernkönige","Geschwindigkeit +1. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet).","Wyvern und Wyvernkönige erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"2","Psi- und Magie-Elementare","+5 Angriff und +5 Verteidigung.","Psi- und Magie-Elementare erhalten +5 Angriff und +5 Verteidigung."},
  new[]{"2","Erdwesen und Magma-Elementare","+3 Angriff, +2 Verteidigung und +5 Schaden.","Erdwesen und Magma-Elementare erhalten +3 Angriff, +2 Verteidigung und +5 Schaden."},
  new[]{"2","Feuerwesen und Energie-Elementare","+3 Angriff, +4 Verteidigung und +2 Schaden.","Feuerwesen und Energie-Elementare erhalten +3 Angriff, +4 Verteidigung und +2 Schaden."},
  new[]{"2","Wasserwesen und Eis-Elementare","+12 Angriff.","Wasserwesen und Eis-Elementare erhalten +12 Angriff."},
  new[]{"1","Feuerwand","Feuerwände verursachen 25 % mehr Schaden.","Feuerwand verursacht 25 % mehr Schaden."},
  new[]{"1","Zertrümmern","Der Strahl senkt die Verteidigung um weitere 10 Punkte.","Zertrümmern senkt die Verteidigung um weitere 10 Punkte."},
  new[]{"1","Feuermagie","Feuerzauber verursachen 50 % mehr Schaden.","Feuermagie – Feuerzauber verursachen 50 % mehr Schaden."},
  new[]{"-1","Sturmvögel und Assiden","Tempo +1. Angriff und Verteidigung steigen um 20% je 4 Heldenstufen (aufgerundet).","Sturmvögel und Assiden erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"-1","Matrosen und Seeleute","Tempo +1. Angriff und Verteidigung steigen um 20% je 2 Heldenstufen (aufgerundet).","Matrosen und Seeleute erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"-1","Piraten, Korsaren und Seebären","Tempo +1. Angriff und Verteidigung steigen um 20% je 3 Heldenstufen (aufgerundet).","Piraten, Korsaren und Seebären erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"-1","Nymphen und Ozeaniden","Tempo +1. Angriff und Verteidigung steigen um 10% pro Heldenstufe.","Nymphen und Ozeaniden erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe."},
  new[]{"-3","Spähen","Alle 6 Heldenstufen wächst die Sichtweite um ein Feld.","Spähen – Alle 6 Heldenstufen wächst die Sichtweite um ein Feld."},
  new[]{"-1","Seehexen und Zauberinnen","Tempo +1. Angriff und Verteidigung steigen um 20% je 5 Heldenstufen (aufgerundet).","Seehexen und Zauberinnen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"-1","Feuerball","Der Schaden steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Feuerball – Zusätzlicher Schaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Vergesslichkeit","Die Zahl der betroffenen Kreaturen steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Vergesslichkeit – Mehr betroffene Kreaturen\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Heilung","Die Wirkung steigt um 10% je (8 - n) Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Heilung – Mehr geheilte Trefferpunkte\r\nPro Heldenstufe: 10 % / (8 - Kreaturenstufe)\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=14% 2=17% 3=20% 4=25% 5=33% 6=50% 7=100%"},
  new[]{"-1","Luftschild","Die Wirkung steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Luftschild – Mehr Schutz vor Fernkampfschaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Nix und Nix-Krieger","Tempo +1. Angriff und Verteidigung steigen um 20% je 6 Heldenstufen (aufgerundet).","Nix und Nix-Krieger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"-1","Halblinge und Halbling-Grenadiere","Tempo +1. Angriff und Verteidigung steigen um 10% pro Heldenstufe.","Halblinge und Halbling-Grenadiere erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe."},
  new[]{"-1","Mechaniker und Ingenieure","Tempo +1. Angriff und Verteidigung steigen um 20% je 2 Heldenstufen (aufgerundet).","Mechaniker und Ingenieure erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"-1","Revolverhelden und Kopfgeldjäger","Tempo +1. Angriff und Verteidigung steigen um 20% je 6 Heldenstufen (aufgerundet).","Revolverhelden und Kopfgeldjäger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"-2","Erste Hilfe","Pro Heldenstufe steigt der Trefferpunktebonus des Erste-Hilfe-Zelts um 5%.","Die Spezialität „Erste Hilfe“ erhöht den Trefferpunktebonus des Erste-Hilfe-Zelts pro Heldenstufe um 5 %."},
  new[]{"-1","Gürteltiere und Leitgürteltiere","Tempo +1. Angriff und Verteidigung steigen um 20% je 3 Heldenstufen (aufgerundet).","Gürteltiere und Leitgürteltiere erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"-1","Automaten und Wächterautomaten","Tempo +1. Angriff und Verteidigung steigen um 20% je 4 Heldenstufen (aufgerundet).","Automaten und Wächterautomaten erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"-1","Sandwürmer und Olgoi-Khorkhoi","Tempo +1. Angriff und Verteidigung steigen um 20% je 5 Heldenstufen (aufgerundet).","Sandwürmer und Olgoi-Khorkhoi erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"-1","Wahnsinn","Der Angriffsbonus steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Wahnsinn – Zusätzlicher Angriffsbonus\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Blitzstrahl","Der Schaden steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Blitzstrahl – Zusätzlicher Schaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Mine","Der Schaden steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Mine – Zusätzlicher Schaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Schwäche","Die Wirkung steigt je nach Kreaturenstufe um 4 (Stufe 1 und 2), 6 (3 und 4), 8 (5 und 6) oder 10 (7).","Schwäche senkt den Angriff je nach Kreaturenstufe zusätzlich um 4 (Stufe 1-2), 6 (Stufe 3-4), 8 (Stufe 5-6) oder 10 (Stufe 7)."},
  new[]{"-1","Automaten und Wächterautomaten","Der Schaden durch die Explosion dieser Einheiten steigt pro Heldenstufe um 5% (aufgerundet).","Automaten und Wächterautomaten verursachen bei ihrer Explosion pro Heldenstufe 5 % mehr Schaden (aufgerundet)."},
  new[]{"-1","Schneeelfen und Stahlelfen","Tempo +1. Angriff und Verteidigung steigen um 20% je 3 Heldenstufen (aufgerundet).","Schneeelfen und Stahlelfen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 3 Heldenstufen (aufgerundet)."},
  new[]{"-1","Bergwidder und Argali","Tempo +1. Angriff und Verteidigung steigen um 20% je 2 Heldenstufen (aufgerundet).","Bergwidder und Argali erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 2 Heldenstufen (aufgerundet)."},
  new[]{"-1","Mammuts und Kriegsmammuts","Tempo +1. Angriff und Verteidigung steigen um 20% je 6 Heldenstufen (aufgerundet).","Mammuts und Kriegsmammuts erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 6 Heldenstufen (aufgerundet)."},
  new[]{"-1","Yetis und Yeti-Runenmeister","Tempo +1. Angriff und Verteidigung steigen um 20% je 4 Heldenstufen (aufgerundet).","Yetis und Yeti-Runenmeister erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet)."},
  new[]{"-1","Kobolde und Koboldaufseher","Tempo +1. Angriff und Verteidigung steigen um 10% pro Heldenstufe.","Kobolde und Koboldaufseher erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe."},
  new[]{"-1","Schamanen und Großschamanen","Tempo +1. Angriff und Verteidigung steigen um 20% je 5 Heldenstufen (aufgerundet).","Schamanen und Großschamanen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 5 Heldenstufen (aufgerundet)."},
  new[]{"-1","Frostring","Der Schaden steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Frostring – Zusätzlicher Schaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Eisstrahl","Der Schaden steigt um 10% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Eisstrahl – Zusätzlicher Schaden\r\nPro Heldenstufe: 10 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=100% 2=50% 3=33% 4=25% 5=20% 6=17% 7=14%"},
  new[]{"-1","Schild","Die Wirkung steigt um 5% je n Heldenstufen. Dabei ist n die Stufe der Zielkreatur.","Schild – Mehr Schutz vor Nahkampfschaden\r\nPro Heldenstufe: 5 % / Kreaturenstufe\r\nBeispiel für Heldenstufe 10 (gerundet)\r\n1=50% 2=25% 3=17% 4=13% 5=10% 6=8% 7=7%"},
  new[]{"-1","Blutdurst","Die Wirkung steigt je nach Kreaturenstufe um 10 (Stufe 1 und 2), 8 (3 und 4), 6 (5 und 6) oder 4 (7).","Blutdurst – Bonus auf Nahkampfangriff je Kreaturenstufe: +10 (1-2), +8 (3-4), +6 (5-6), +4 (7)."},
  new[]{"-1","","# 0\r\nSekundärfähigkeit\r\n# 1 \r\nKreaturen\r\n# 2 \r\nRohstoffe\r\n# 3\r\nZauber\r\n# 4\r\nKreaturen (Spezial)\r\n# 5\r\nTempo\r\n# 6\r\nKreaturenaufwertung\r\n# 7\r\nDrachen\r\n# 8\r\nAutomatenexplosion\r\n# 9\r\nZauberbonus\r\n# 10\r\n\"{%s}\r\n\r\nBeim Wirken von %s steigt der Schaden um %d je n Heldenstufen. Dabei entspricht n der Stufe der Zielkreatur.\"\r\n# 11\r\n\"{Pikeniere und Hellebardenträger}\r\n\r\nErhöht das Tempo dieser Einheiten um 1 und ihren Angriff und ihre Verteidigung um 10% pro Heldenstufe (aufgerundet).\"\r\n# 12\r\n\"{Zentauren und Zentaurenführer}\r\n\r\nErhöht das Tempo dieser Einheiten um 1 und ihren Angriff und ihre Verteidigung um 10% pro Heldenstufe (aufgerundet).\"\r\n# 13\r\n\"{Gremlins und Meistergremlins}\r\n\r\nErhöht das Tempo dieser Einheiten um 1 und ihren Angriff und ihre Verteidigung um 10% pro Heldenstufe (aufgerundet).\"\r\n# 14\r\n\"{Medusen und Medusenköniginnen}\r\n\r\nErhöht das Tempo dieser Einheiten um 1 und ihren Angriff und ihre Verteidigung um 20% je 4 Heldenstufen (aufgerundet).\"\r\n# 15\r\nKreaturenbonus","# 0\r\nSekundärfähigkeit\r\n# 1 \r\nKreaturen\r\n# 2 \r\nRohstoffe\r\n# 3\r\nZauber\r\n# 4\r\nKreaturen (Spezial)\r\n# 5\r\nTempo\r\n# 6\r\nKreaturenaufwertung\r\n# 7\r\nDrachen\r\n# 8\r\nAutomatenexplosion\r\n# 9\r\nZauberbonus\r\n# 10\r\n\"{%s}\r\n\r\n%s – Zusätzlicher Schaden pro Heldenstufe: %d geteilt durch die Stufe der Zielkreatur.\"\r\n# 11\r\n\"{Pikeniere und Hellebardenträger}\r\n\r\nPikeniere und Hellebardenträger erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe (aufgerundet).\"\r\n# 12\r\n\"{Zentauren und Zentaurenführer}\r\n\r\nZentauren und Zentaurenführer erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe (aufgerundet).\"\r\n# 13\r\n\"{Gremlins und Meistergremlins}\r\n\r\nGremlins und Meistergremlins erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 10 % pro Heldenstufe (aufgerundet).\"\r\n# 14\r\n\"{Medusen und Medusenköniginnen}\r\n\r\nMedusen und Medusenköniginnen erhalten +1 Geschwindigkeit. Angriff und Verteidigung steigen um 20 % je 4 Heldenstufen (aufgerundet).\"\r\n# 15\r\nKreaturenbonus"},
 };
 static byte[] Archive(byte[] b){
  int row=-1;
  for(int i=0;i<Num(b,8);i++){
   int pos=92+32*i;
   if(Encoding.ASCII.GetString(b,pos,16).TrimEnd('\0').ToLowerInvariant()=="herospec.txt"){
    if(row!=-1)throw new InvalidDataException();
    row=pos;
   }
  }
  if(row<0||Num(b,row+28)!=0)throw new InvalidDataException("HEROSPEC.TXT fehlt oder ist komprimiert.");
  int start=Num(b,row+16),length=Num(b,row+20);
  string table=German.GetString(b,start,length);
  foreach(var r in descriptions){
   if(int.Parse(r[0])<=0)continue;
   string old="\"{"+r[1]+"}\n\n"+r[2]+"\"";
   if(table.Split(new[]{old},StringSplitOptions.None).Length!=1+int.Parse(r[0]))
    throw new InvalidDataException("Abweichende Spezialität in HEROSPEC.TXT – "+r[1]);
   table=table.Replace(old,"\"{"+r[1]+"}\n\n"+r[3]+"\"");
  }
  byte[] data=German.GetBytes(table),result=ReplaceBlock(b,start,length,data);
  BitConverter.GetBytes(data.Length).CopyTo(result,row+20);
  for(int i=0;i<Num(b,8);i++){
   int p=92+32*i+16;
   if(Num(b,p)>start)BitConverter.GetBytes(Num(b,p)+data.Length-length).CopyTo(result,p);
  }
  return result;
 }
 static byte[] Expansion(byte[] b){
  foreach(var r in descriptions){
   int expected=-int.Parse(r[0]);
   if(expected<=0)continue;
   string title=r[1]==""?"":"{"+r[1]+"}\r\n\r\n";
   byte[] old=German.GetBytes(title+r[2]),data=German.GetBytes(title+r[3]);
   int found=0;
   for(int i=4;i<=b.Length-old.Length;i++){
    if(b[i]!=old[0]||Num(b,i-4)!=old.Length)continue;
    int j=1;while(j<old.Length&&b[i+j]==old[j])j++;
    if(j!=old.Length)continue;
    b=ReplaceBlock(b,i,old.Length,data);
    BitConverter.GetBytes(data.Length).CopyTo(b,i-4);
    found++;
    i+=data.Length-1;
   }
   if(found!=expected)throw new InvalidDataException("Abweichende Spezialität in HotA.dat – "+r[1]);
  }
  return b;
 }
 internal static void Update(string lod,string dat){
  var table=lod==null?null:Archive(File.ReadAllBytes(lod));
  var extra=Expansion(File.ReadAllBytes(dat));
  if(table!=null)File.WriteAllBytes(lod,table);
  File.WriteAllBytes(dat,extra);
 }
}