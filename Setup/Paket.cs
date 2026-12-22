using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

static partial class Paket {
 const string Titel="Erathia spricht Deutsch  •  1.2.1", Stand="1.2.1", Asset="ESD-1.2.1-Setup.exe";
 const string Quelle="https://github.com/heroesiiifan/HoMM3-German/releases/download/v1.10.3/HoMM3DE_RELEASE.7z";
 const string Releases="https://github.com/Saryx22/heroes3-hota-deutsch/releases/latest";
 const string PaketHash="e0eb968d32d193614849dd8e3e22db7b7a627673f1cff7d0f510f746e43e40d7";
 static string temp,game,stage,backup;
 static Action<string> status=Console.WriteLine;
 internal static string Ordner(string n){return Path.Combine(temp,"D",n);}
 static void Check(bool ok,string msg){if(!ok)throw new InvalidDataException(msg);}
 static string Hash(Stream s){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant();}
 static string Hash(byte[] b){using(var m=new MemoryStream(b))return Hash(m);}
 static string Hash(string path){using(var f=File.OpenRead(path))return Hash(f);}
 static void Normal(string file){
  for(string p=file;!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p))
   if(File.Exists(p)||Directory.Exists(p))Check((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Verknüpfung im Spielpfad: "+p);
 }
 static string At(string folder,string n){
  string p=Path.GetFullPath(Path.Combine(folder,n));
  Check(p.StartsWith(folder.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase),"Ungültiger Pfad.");
  Normal(p);return p;
 }
 static void Copy(string from,string to){Directory.CreateDirectory(Path.GetDirectoryName(to));File.Copy(from,to);File.SetAttributes(to,FileAttributes.Normal);}
 static string[][] Rows(string name){return File.ReadAllLines(Ordner(name),Encoding.UTF8).Select(x=>x.Split('\t')).ToArray();}
 static byte[] Read(Stream s){using(s)using(var m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}}
 static int Num(byte[] b,int at){return BitConverter.ToInt32(b,at);}
 static void Put(byte[] b,int k,int n){BitConverter.GetBytes(n).CopyTo(b,k);}
 static void Unpack(){
  status("ESD-Daten prüfen ...");
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Inhalt")){
   Check(Hash(s)=="66a4dcd4bf7ec27fe036b023133ead52fe30e3232bbb74441cf0a676c8182a9e","ESD ist beschädigt. Bitte erneut herunterladen.");s.Position=0;
   using(var zip=new ZipArchive(s,ZipArchiveMode.Read)){
    foreach(var e in zip.Entries){
     string p=At(Path.Combine(temp,"D"),e.FullName);Directory.CreateDirectory(Path.GetDirectoryName(p));e.ExtractToFile(p);
    }
   }
  }
 }
 static WebClient Client(){
  var c=new WebClient();c.Headers["User-Agent"]="Erathia-spricht-Deutsch/1.2.1";return c;
 }
 static string Online(){
  using(var c=Client()){
   string json=c.DownloadString("https://api.github.com/repos/Saryx22/heroes3-hota-deutsch/releases/latest");
   var m=Regex.Match(json,"\"tag_name\"\\s*:\\s*\"v?([0-9.]+)\"");
   Check(m.Success,"Die Versionsnummer ist nicht verfügbar.");
   var v=new Version(m.Groups[1].Value);
   if(v<new Version(Stand))return "Diese Version ist neuer als die letzte GitHub-Veröffentlichung.";
   if(v>new Version(Stand))return "ESD "+v+" ist verfügbar.";
   var asset=Regex.Match(json,"\"name\"\\s*:\\s*\""+Regex.Escape(Asset)+"\"[^{}]*",RegexOptions.Singleline);
   var dig=Regex.Match(json,"\"name\"\\s*:\\s*\""+Regex.Escape(Asset)+"\".*?\"digest\"\\s*:\\s*\"sha256:([a-f0-9]{64})\"",RegexOptions.Singleline);
   if(asset.Success&&dig.Success&&dig.Groups[1].Value!=Hash(Assembly.GetExecutingAssembly().Location))return "Für ESD "+Stand+" liegt ein anderer Installer vor.";
   Check(asset.Success&&dig.Success,"Der aktuelle Installer ist auf GitHub nicht eindeutig zu erkennen.");
   return "";
  }
 }
 static string Archive(string supplied){
  string archive=Path.Combine(temp,"Sprache.7z");
  if(File.Exists(supplied))Copy(supplied,archive);
  else {
   Check(supplied=="auto","HoMM3DE_RELEASE.7z nicht gefunden.");
   status("HoMM3-German 1.10.3 von GitHub laden (458 MB) ...");
   using(var client=Client())client.DownloadFile(Quelle,archive);
  }
  status("Spracharchiv prüfen und entpacken ...");
  Check(Hash(archive)==PaketHash,"Das Spracharchiv ist unvollständig oder hat eine andere Version.");
  string tar=Path.Combine(Environment.SystemDirectory,"tar.exe");
  Check(File.Exists(tar),"Für das Spracharchiv wird tar.exe aus Windows benötigt.");
  using(var p=Process.Start(new ProcessStartInfo(tar,"-xf Sprache.7z _out/HoMM3DE_HD.zip _out/HoMM3DE_HotA.zip"){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=temp})){
   p.WaitForExit();Check(p.ExitCode==0,"Windows konnte das Archiv nicht entpacken.");
  }
  string hd=Path.Combine(temp,"_out","HoMM3DE_HD.zip");
  Check(Hash(hd)=="3fa5b3e9e27c12cb2198569fd909df0ac0e5dbb9d813e990254b9b806219ee4c","Die HD-Sprachdateien passen nicht.");
  return hd;
 }
 static byte[] Edit(byte[] b,IEnumerable<string[]> ops,byte[] source){
  using(var m=new MemoryStream()){
   int last=0;
   foreach(var op in ops){
    int i=int.Parse(op[2]),length=int.Parse(op[3]);m.Write(b,last,i-last);last=i+length;
    string s=op[4];
    if(source!=null&&!s.StartsWith("-")){
     int off=int.Parse(s);m.Write(source,off,4+Num(source,off));
    }else{
     byte[] t=Convert.FromBase64String(source==null?s:s.Substring(1));m.Write(t,0,t.Length);
    }
   }
   m.Write(b,last,b.Length-last);return m.ToArray();
  }
 }
 static Dictionary<string,byte[]> Eintraege(byte[] b){
  var all=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
  for(int p=92;p<92+32*Num(b,8);p+=32){
   string name=Encoding.ASCII.GetString(b,p,16).Split('\0')[0];
   int at=Num(b,p+16),size=Num(b,p+20),len=Num(b,p+28);
   byte[] val=len==0?Read(new MemoryStream(b,at,size)):Read(new DeflateStream(new MemoryStream(b,at+2,len-6),CompressionMode.Decompress));
   Check(val.Length==size,name);all.Add(name,val);
  }
  return all;
 }
 static void Menue(){
  string path=At(stage,"Data/HotA_l_ext.lod");
  byte[] b=File.ReadAllBytes(path);
  var active=Eintraege(b);
  var types=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
  for(int p=92;p<92+32*Num(b,8);p+=32)types.Add(Encoding.ASCII.GetString(b,p,16).Split('\0')[0],Num(b,p+24));
  var src=Eintraege(File.ReadAllBytes(At(stage,"Data/HotA_lng.lod")));
  using(var zip=ZipFile.OpenRead(Path.Combine(temp,"_out","HoMM3DE_HotA.zip"))){
   var paket=Eintraege(Read(zip.GetEntry("HotA_l_ext.lod").Open()));
   foreach(var x in Rows("Bilder.tsv")){
    byte[] data=(x[0]=="D"?paket:src)[x[2]];
    Check(Hash(data)==x[3],x[1]);
    if(x[0]=="S"){
     var code=Encoding.GetEncoding(1252);var sep=new[]{"\r\n"};
     var lines=code.GetString(data).Split(sep,StringSplitOptions.None);
     var old=code.GetString(paket[x[2]]).Split(sep,StringSplitOptions.None);
     foreach(var pair in x[5].Split(',')){
      var indices=pair.Split('-');
      lines[int.Parse(indices[0])]=indices[1].StartsWith("!")?code.GetString(Convert.FromBase64String(indices[1].Substring(1))):old[int.Parse(indices[1])];
     }
     data=code.GetBytes(String.Join("\r\n",lines));
    }else{
     var xor=Convert.FromBase64String(x[5]);Check(data.Length==xor.Length,x[1]);
     for(int i=0;i<xor.Length;i++)xor[i]^=data[i];data=xor;
    }
    Check(Hash(data)==x[4],x[1]);active.Add(x[1].ToUpperInvariant(),data);
    types.Add(x[1],0);
   }
  }
  using(var m=new MemoryStream())using(var w=new BinaryWriter(m)){
   w.Write(0x444f4c);w.Write(200);w.Write(active.Count);w.Write(new byte[80]);
   int pos=92+32*active.Count;
   var list=active.OrderBy(k=>k.Key,StringComparer.OrdinalIgnoreCase).ToArray();
   foreach(var entry in list){
    w.Write(Encoding.ASCII.GetBytes(entry.Key.PadRight(16,'\0')));w.Write(pos);w.Write(entry.Value.Length);w.Write(types[entry.Key]);w.Write(0);
    pos+=entry.Value.Length;
   }
   foreach(var entry in list)w.Write(entry.Value);
   byte[] result=m.ToArray();var check=Eintraege(result);
   foreach(var entry in list)Check(check[entry.Key].SequenceEqual(entry.Value),entry.Key);
   File.WriteAllBytes(path,result);
  }
 }

 static void Schild(){
  var rows=Rows("Felder.tsv");
  foreach(var x in rows.Where(r=>r[0]=="F")){
   string path=At(stage,x[1]);var b=Read(new GZipStream(File.OpenRead(path),CompressionMode.Decompress));
   Check(Hash(b)==x[2],x[1]);b=Edit(b,rows.Where(r=>r[0]=="T"&&r[1]==x[1]),null);
   Check(Hash(b)==x[3],x[1]);
   using(var t=new GZipStream(File.Create(path),CompressionMode.Compress))t.Write(b,0,b.Length);
  }
 }
 static byte[] Block(byte[] data,int pos,int size){
  return Read(new GZipStream(new MemoryStream(data,pos,size,false),CompressionMode.Decompress));
 }
 static byte[] PackBlock(byte[] data){
  using(var m=new MemoryStream()){
   using(var z=new GZipStream(m,CompressionMode.Compress,true))z.Write(data,0,data.Length);
   return m.ToArray();
  }
 }
 // Keep map data and campaign settings from the English installation.
 // Only length-prefixed text fields come from the verified language archive.
 static byte[] Kampagne(string[] entry,byte[] original,byte[] language){
  var index=Rows("Kampagnenimport.tsv").Where(r=>r[0]==entry[1]&&r[1]==entry[2]);
  int a=0,b=0,j=0;
  string error="Kampagnendaten stimmen nicht überein. "+entry[2];
  byte[] header=null;
  var maps=new List<byte[]>();
  foreach(var row in index){
   Check(int.Parse(row[2])==j++,error);
   int n=int.Parse(row[3]),m=int.Parse(row[4]);
   var src=Block(original,a,n);a+=n;
   var de=Block(language,b,m);b+=m;
   Check(Hash(src)==row[5],error);
   byte[] output;
   using(var buf=new MemoryStream()){
    int pos=0;
    foreach(var item in row[8].Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)){
     var edit=item.Split(',').Select(int.Parse).ToArray();
     int start=edit[0],count=edit[1],offset=edit[2],size=4+Num(de,offset);
     Check(start>=pos&&count==4+Num(src,start)&&count>=4&&size>=4,error);
     buf.Write(src,pos,start-pos);buf.Write(de,offset,size);pos=start+count;
    }
    buf.Write(src,pos,src.Length-pos);output=buf.ToArray();
   }
   Check(Hash(output)==row[6],error);
   if(header==null){header=output;continue;}
   int slot=int.Parse(row[7]);
   Check(Num(header,slot)==n&&String.Equals(Encoding.ASCII.GetString(header,slot-4,4),".h3m",StringComparison.OrdinalIgnoreCase),error);
   var compressed=PackBlock(output);
   Put(header,slot,compressed.Length);maps.Add(compressed);
  }
  Check(a==original.Length&&b==language.Length&&maps.Count>0,error);
  using(var result=new MemoryStream()){
   var data=PackBlock(header);result.Write(data,0,data.Length);
   foreach(var map in maps)result.Write(map,0,map.Length);
   return result.ToArray();
  }
 }


 static byte[] Import(string[] row,byte[] source,byte[] archive,int p){
  if(row[0]=="L"&&!row[2].EndsWith(".h3c",StringComparison.OrdinalIgnoreCase))return source;
  int off=Num(archive,p+16),len=Num(archive,p+20),packed=Num(archive,p+28);
  byte[] b=packed==0?Read(new MemoryStream(archive,off,len)):Read(new DeflateStream(new MemoryStream(archive,off+2,packed-6),CompressionMode.Decompress));
  if(row[0]=="L")return Kampagne(row,b,source);
  Check(Hash(b)==row[4],row[2]);
  using(var m=new MemoryStream()){
   int last=0;
   foreach(string s in row[6].Split(' ')){
    string[] pair=s.Split(',');
    if(pair[2].StartsWith("!")){
     int index=int.Parse(pair[0]);byte[] value=Convert.FromBase64String(pair[2].Substring(1));
     m.Write(b,last,index-last);m.Write(value,0,value.Length);last=index+int.Parse(pair[1]);continue;
    }
    int[] u=pair.Select(int.Parse).ToArray();
    m.Write(b,last,u[0]-last);m.Write(source,u[2],u[3]);last=u[0]+u[1];
   }
   m.Write(b,last,b.Length-last);byte[] dest=m.ToArray();Check(Hash(dest)==row[5],row[2]);return dest;
  }
 }

 static void TexteEinsetzen(string[][] phase,ZipArchive z){
   string file;byte[] b;
   foreach(var group in phase.Where(x=>x[0]=="L"||x[0]=="I").GroupBy(x=>x[1])){
    file=At(stage,group.Key);b=File.ReadAllBytes(file);
    var wanted=group.ToDictionary(x=>x[2],x=>x,StringComparer.OrdinalIgnoreCase);
    using(var m=new MemoryStream()){
     m.Write(b,0,b.Length);
     for(int p=92;p<92+Num(b,8)*32;p+=32){
      string n=Encoding.ASCII.GetString(b,p,16).Split('\0')[0];string[] src;
      if(!wanted.TryGetValue(n,out src))continue;
      byte[] t=Import(src,src[3]=="-"?null:Read(z.GetEntry(src[3]).Open()),b,p);Put(b,p+16,(int)m.Position);Put(b,p+20,t.Length);Put(b,p+28,0);
      m.Write(t,0,t.Length);wanted.Remove(n);
     }
     Check(wanted.Count==0,"Fehlender Kampagneneintrag.");
     m.Position=0;m.Write(b,0,92+Num(b,8)*32);File.WriteAllBytes(file,m.ToArray());
    }
   }
 }
 static void Extras(string hd){
  var rows=Rows("Extra.tsv").Concat(Rows("Felder.tsv").Where(r=>r[0]=="I")).ToArray();
  var add=Rows("Zusatz.tsv");var h=add.Single(x=>x[0]=="P");
  string file=At(stage,"HotA.dat");var b=File.ReadAllBytes(file);
  Check(Hash(b)==h[2],"Abweichende HotA-Texte.");
  b=Edit(b,add.Where(x=>x[0]=="T"),null);
  Check(Hash(b)==h[3],"Heldenprüfung fehlgeschlagen.");File.WriteAllBytes(file,b);
  using(var z=ZipFile.OpenRead(hd)){
   status("Klassische Kampagnen und deutsche Spieltexte ergänzen ...");
   TexteEinsetzen(rows,z);TexteEinsetzen(Rows("Nachtrag.tsv"),z);
   status("68 klassische Sprachaufnahmen zuordnen ...");
   file=At(stage,"Data/Heroes3.snd");b=File.ReadAllBytes(file);
   var voices=rows.Where(x=>x[0]=="W").ToDictionary(x=>x[1],x=>x[2],StringComparer.OrdinalIgnoreCase);
   using(var m=new MemoryStream()){
    int size=4+48*Num(b,0);m.Write(b,0,size);
    for(int p=4;p<size;p+=48){
     string tag=Encoding.ASCII.GetString(b,p,40).Split('\0')[0],src;
     int pos=Num(b,p+40),len=Num(b,p+44);Put(b,p+40,(int)m.Position);
     if(voices.TryGetValue(tag,out src)){
      var audio=Read(z.GetEntry(src).Open());Check(Encoding.ASCII.GetString(audio,0,4)=="RIFF",tag);
      Put(b,p+44,audio.Length);m.Write(audio,0,audio.Length);voices.Remove(tag);
     }else m.Write(b,pos,len);
    }
    Check(voices.Count==0,"Unvollständige Sprachzuordnung.");
    m.Position=0;m.Write(b,0,size);File.WriteAllBytes(file,m.ToArray());
   }
   status("105 klassische Karten bearbeiten ...");
   foreach(var x in rows.Where(x=>x[0]=="M")){
    file=At(stage,x[1]);b=Read(new GZipStream(File.OpenRead(file),CompressionMode.Decompress));
    Check(Hash(b)==x[3],x[1]);var reference=Read(new GZipStream(z.GetEntry(x[2]).Open(),CompressionMode.Decompress));
    b=Edit(b,rows.Where(r=>r[0]=="T"&&r[1]==x[1]),reference);
    Check(Hash(b)==x[4],x[1]);
    using(var t=new GZipStream(File.Create(file),CompressionMode.Compress))t.Write(b,0,b.Length);
    Check(Hash(Read(new GZipStream(File.OpenRead(file),CompressionMode.Decompress)))==x[4],x[1]);
   }
  }
 }
 static void Step(Func<string[],int> run,string name,params string[] extra){
  status(name+" ...");var err=new StringWriter();var prev=Console.Error;
  try{Console.SetError(err);int rc=run(new[]{"install",stage}.Concat(extra).ToArray());Check(rc==0,name+"\n"+err.ToString());}
  finally{Console.SetError(prev);}
  GC.Collect();GC.WaitForPendingFinalizers();
 }
 static void Prepare(bool plus,string supplied){

  string hd=null;
  if(plus){
   hd=Archive(supplied);
   Step(Alt.Erathia.Run,"Deutsche HotA-Oberfläche erstellen",Path.Combine(temp,"_out","HoMM3DE_HotA.zip"));
  }
  Step(Texte.Zusatz.Run,"HotA-Kampagnen");
  Step(Stimmen.Zusatz.Run,"HotA-Stimmen");
  Step(Szenarien.Zusatz.Run,"HotA-Einzelkarten");
  Step(Klinge.Zusatz.Run,"Armageddons Klinge");
  Step(Klassik.Zusatz.Run,"Klassische Spieltexte");
  Schild();
  if(plus){Extras(hd);Menue();}else Step(Hota.Zusatz.Run,"HotA-Spieltexte");
  status("Zauber, Hinweise und Spielbegriffe prüfen ...");
  if(plus){using(var z=ZipFile.OpenRead(hd))TexteEinsetzen(Rows("WortePlus.tsv"),z);}
  else TexteEinsetzen(Rows("Worte.tsv"),null);
  status("Kreaturennamen und Heldenschrift anpassen ...");
  var layout=Rows(plus?"SchriftPlus.tsv":"Schrift.tsv");
  TexteEinsetzen(layout,null);
  var entry=layout.Single(x=>x[0]=="P");
  string path=At(stage,entry[1]);
  CheckHash(path,entry[2]);
  var updated=Edit(File.ReadAllBytes(path),layout.Where(x=>x[0]=="T"),null);
  Check(Hash(updated)==entry[3],"Prüfung der Kreaturennamen fehlgeschlagen.");
  File.WriteAllBytes(path,updated);
  status("Missionsziele, Dialoge und Hilfetexte abgleichen ...");
  Lektorat(plus?"V":"O");
  status("Sprachlautstärke auf die Szenen abstimmen ...");
  Ton.Mischen(Path.Combine(stage,"Data"),Ordner("Pegel.tsv"),plus);
  Lektorat("A");
  Lektorat(plus?"F":"K");
  Lektorat(plus?"X":"Y");
  Lektorat(plus?"P":"Q");
  string hotaText=At(stage,"Data/HotA_l_ext.lod");
  byte[] stufe=Stufenaufstieg.Update(File.ReadAllBytes(hotaText));
  File.WriteAllBytes(hotaText,Wachen.Update(stufe,File.ReadAllBytes(At(stage,"Data/HotA_lng.lod"))));
  Lektorat(plus?"R":"S");
  if(plus) Lektorat("T");
  Lektorat("U");
  Lektorat(plus?"Z":"I");
  Lektorat("B");
  Lektorat(plus?"C":"E");
  Regie();
  Spezialitaeten.Update(plus?hotaText:null,At(stage,"HotA.dat"));
  if(plus)PackMenu(hotaText,At(stage,"Data/HotA_lng.lod"));
 }
 static void CheckHash(string path,string expected){
  Check(File.Exists(path)&&Hash(path)==expected,"Datei fehlt oder wurde verändert:\n"+path+"\nBitte die englische GOG-Fassung mit HotA 1.8.1 verwenden. Ältere Patches zuerst zurücksetzen.");
 }
 static void Change(bool undo,Dictionary<string,string> before,Dictionary<string,string> after){
  status(undo?"Wiederherstellung vorbereiten ...":"Originale sichern ...");
  string transaction=At(game,".ESD-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(transaction);
  var done=new Stack<string>();bool keep=false;
  try{
   int k=0;
   foreach(var n in before.Keys){
    CheckHash(At(game,n),before[n]);
    var next=Path.Combine(transaction,(k++).ToString());
    Copy(At(undo?backup:stage,n),next);CheckHash(next,after[n]);
   }
   if(!undo){
    var save=Path.Combine(transaction,"Sicherung");Directory.CreateDirectory(save);
    foreach(var n in before.Keys){var dest=At(save,n);Copy(At(game,n),dest);CheckHash(dest,before[n]);}
    File.WriteAllLines(Path.Combine(save,"ESD.tsv"),before.Select(x=>x.Key+"\t"+x.Value+"\t"+after[x.Key]),Encoding.UTF8);
    Directory.Move(save,backup);
   }
   try{
    status(undo?"Englische Fassung wiederherstellen ...":"Deutsche Fassung einsetzen ...");
    foreach(var n in before.Keys){
     string dest=At(game,n);CheckHash(dest,before[n]);
     var next=Path.Combine(transaction,done.Count.ToString());CheckHash(next,after[n]);
     File.Replace(next,dest,next+".bak");done.Push(n);CheckHash(dest,after[n]);
    }
    if(undo)Directory.Move(backup,backup+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
   }catch{
    keep=true;
    while(done.Count>0){
     string n=done.Pop();File.Replace(Path.Combine(transaction,done.Count+".bak"),At(game,n),null);CheckHash(At(game,n),before[n]);
    }
    if(!undo)Directory.Move(backup,backup+"-Versuch-"+Guid.NewGuid().ToString("N").Substring(0,8));
    keep=false;throw;
   }
  }finally{if(!keep)Clean(transaction);}
 }
 static void Clean(string dir){
  try{
   if(!Directory.Exists(dir))return;
   Normal(dir);
   foreach(string f in Directory.GetFiles(dir)){Normal(f);File.Delete(f);}
   foreach(string child in Directory.GetDirectories(dir))Clean(child);
   Directory.Delete(dir);
  }catch(Exception e){Console.Error.WriteLine("Arbeitsordner blieb erhalten: "+dir+" "+e.Message);}
 }
 static string Do(string operation,string folder,string supplied){
  game=Path.GetFullPath(folder);Normal(game);backup=At(game,"Erathia-Sicherung-ESD-1");
  bool undo=operation=="restore",plus=supplied!=null;
  Check(File.Exists(At(game,"h3hota.exe"))&&File.Exists(At(game,"Heroes3.exe")),"Bitte den gemeinsamen Spielordner von Heroes III Complete und HotA wählen.");
  Check(Directory.Exists(backup)==undo,"Die Sicherung fehlt oder ist bereits vorhanden. Bitte die Installation erneut öffnen.");
  temp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"ESD-"+Guid.NewGuid().ToString("N"))).FullName;
  stage=Path.Combine(temp,"Spiel");
  try{
   Unpack();var input=Rows("Eingaben.tsv").ToDictionary(x=>x[1]);
   var before=new Dictionary<string,string>();var after=new Dictionary<string,string>();
   string info="";
   if(undo){
    foreach(var item in HD)input.Add(item.Key,new[]{"H",item.Key,item.Value[0]});
    var saved=File.ReadAllLines(At(backup,"ESD.tsv"),Encoding.UTF8);
    foreach(string row in saved){
     var x=row.Split('\t');Check(x.Length==3&&input.ContainsKey(x[0])&&input[x[0]][2]==x[1]&&input[x[0]][0]!="R","Unpassende Sicherung.");
     if(HD.ContainsKey(x[0]))Check(x[2]==HD[x[0]][1],"Ungültige HD-Sicherung.");
     before.Add(x[0],x[2]);after.Add(x[0],x[1]);CheckHash(At(backup,x[0]),x[1]);
    }
    int count=before.Keys.Count(n=>!HD.ContainsKey(n));
    Check(count==167||count==272,"Unvollständige Sicherung.");
    Check(input.Values.Where(x=>x[0]=="B").All(x=>before.ContainsKey(x[1])),"Unvollständige Sicherung.");
   }else{
    status("Spielversion und Ausgangsdateien prüfen ...");
    foreach(var x in input.Values){
     if(x[0]=="X"&&!plus)continue;
     string n=x[1];CheckHash(At(game,n),x[2]);Copy(At(game,n),At(stage,n));
     if(x[0]!="R")before.Add(n,x[2]);
    }
    foreach(string n in new[]{"Heroes3.exe","h3hota.exe"})Copy(At(game,n),At(stage,n));
    Prepare(plus,supplied);
    info=Mehrspieler(before);
    foreach(string n in before.Keys)after.Add(n,Hash(At(stage,n)));
    if(operation=="check")return "Dateien und Patch geprüft. Das Spiel blieb unverändert."+info;
   }
   Change(undo,before,after);
   return undo?"Vorheriger Stand wiederhergestellt. Die Sicherung bleibt als Archiv erhalten.":"Installation abgeschlossen. Startet das Spiel wie gewohnt und beginnt eine neue Partie. Zum Zurücksetzen diese Datei erneut öffnen."+info;
  }finally{Clean(temp);}
 }
 static string Local(){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"HoMM3DE_RELEASE.7z");}
 [STAThread] static int Main(string[] args){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  if(args.Length>0){
   try{
    if(args.Length==1&&args[0]=="version"){Console.WriteLine(Online());return 0;}
    Check((args.Length==2||args.Length==3)&&new[]{"check","install","restore"}.Contains(args[0]),"check/install/restore Spielordner [auto|Archiv]");
    Console.WriteLine(Do(args[0],args[1],args.Length==3?args[2]:null));return 0;
   }catch(Exception ex){Console.Error.WriteLine(ex.ToString());return 1;}
  }
  Application.EnableVisualStyles();
  var f=new Form{Text=Titel,ClientSize=new Size(576,326),Font=new Font("Segoe UI",10),StartPosition=FormStartPosition.CenterScreen,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog,AutoScaleMode=AutoScaleMode.Font};
  var title=new Label{Text="Erathia spricht Deutsch",Font=new Font("Segoe UI",19,FontStyle.Bold),AutoSize=true,Location=new Point(20,15)};
  var note=new Label{Text="Heroes III Complete (GOG) und HotA 1.8.1 auf Englisch\nSpiel und Launcher schließen, dann h3hota.exe auswählen.",Location=new Point(24,66),Size=new Size(530,50)};
  var full=new CheckBox{Checked=true,Text="Klassische Kampagnen, Stimmen und weitere Texte ergänzen",Location=new Point(24,120),Size=new Size(535,30)};
  var desc=new Label{Location=new Point(44,154),Size=new Size(505,51),Text=File.Exists(Local())?"HoMM3-German 1.10.3 wird aus der Datei neben ESD gelesen.":"Mit dem Start erlaubst du den einmaligen Download von HoMM3-German 1.10.3 (458 MB) von GitHub."};
  full.CheckedChanged+=(s,e)=>desc.Visible=full.Checked;
  var go=new Button{Text="Spiel wählen und starten",Location=new Point(24,212),Size=new Size(276,44)};
  var upd=new Button{Text="Nach Updates suchen",Location=new Point(313,212),Size=new Size(235,44)};
  var log=new Label{Location=new Point(24,269),Size=new Size(531,51),Text="ESD sichert die Originale. Zum Zurücksetzen erneut öffnen."};
  f.Controls.AddRange(new Control[]{title,note,full,desc,go,upd,log});bool busy=false;
  f.FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
  status=t=>f.BeginInvoke((Action)(()=>log.Text=t));
  Action<bool> running=v=>{busy=v;go.Enabled=full.Enabled=upd.Enabled=!v;f.UseWaitCursor=v;};
  upd.Click+=async(s,e)=>{
   running(true);log.Text="ESD-Version bei GitHub prüfen ...";
   try{
    string r=await Task.Run(()=>Online());log.Text=r==""?"ESD ist aktuell.":r;
    if(r!=""&&MessageBox.Show(f,r+"\nDownloadseite öffnen?",Titel,MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(Releases);
   }catch{log.Text="Updateprüfung nicht möglich. Die Installation bleibt verfügbar.";}
   finally{running(false);}
  };
  go.Click+=async(s,e)=>{
   using(var pick=new OpenFileDialog{Title="h3hota.exe auswählen",Filter="Horn of the Abyss|h3hota.exe",FileName="h3hota.exe",RestoreDirectory=true}){
    if(pick.ShowDialog(f)!=DialogResult.OK)return;
    string folder=Path.GetDirectoryName(pick.FileName);bool undo=Directory.Exists(Path.Combine(folder,"Erathia-Sicherung-ESD-1"));
    bool plus=full.Checked;
    string msg=undo?"ESD entfernen und vorherigen Stand wiederherstellen?\n\nFür ein Update danach das neue Setup erneut öffnen.":(plus?"Deutsche Fassung mit HoMM3-German installieren?":"Nur die ESD-Basispakete offline installieren?");
    if(MessageBox.Show(f,msg+"\n\n"+folder,Titel,MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
    running(true);
    try{
     string supplied=plus?(File.Exists(Local())?Local():"auto"):null;
     string result=await Task.Run(()=>Do(undo?"restore":"install",folder,supplied));
     MessageBox.Show(f,result,Titel);busy=false;f.Close();
    }catch(Exception ex){running(false);log.Text="Vorgang angehalten.";MessageBox.Show(f,ex.Message,Titel,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
   }
  };
  Application.Run(f);return 0;
 }
}
