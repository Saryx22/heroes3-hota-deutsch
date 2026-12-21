using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;

static partial class Paket {
 // Nur die zehn ESD-Aufnahmen ersetzen. Alle Archivpositionen bleiben erhalten.
 static void Regie(){
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Regie")){
   Check(Hash(s)=="a15cec91c2ca3dbdaed41500f6ab1cb6d1ca8b8507134f2fa249c769026c00bb","Die Regiedaten sind beschädigt.");
   s.Position=0;
   using(var zip=new ZipArchive(s,ZipArchiveMode.Read)){
    var jobs=Encoding.ASCII.GetString(Read(zip.GetEntry("szene.txt").Open())).Split('\n')
     .Select(line=>line.Split(' ')).ToDictionary(x=>x[0],x=>x[1]);
    Check(jobs.Count==10,"Unvollständige Regiedaten.");
    foreach(string file in new[]{"Data/Heroes3.snd","Data/HotA_lng.snd"}){
     string path=At(stage,file);
     byte[] b=File.ReadAllBytes(path);
     for(int pos=4;pos<4+48*Num(b,0);pos+=48){
      string k=Encoding.ASCII.GetString(b,pos,40).Split('\0')[0].ToLowerInvariant();
      if(!jobs.ContainsKey(k))continue;
      int start=Num(b,pos+40),len=Num(b,pos+44);
      var sound=Read(zip.GetEntry(k+".wav").Open());
      Check(sound.Length==len && Hash(new MemoryStream(b,start,len))==jobs[k],"Unerwartete Aufnahme "+k);
      Buffer.BlockCopy(sound,0,b,start,len);jobs.Remove(k);
     }
     File.WriteAllBytes(path,b);
    }
    Check(jobs.Count==0,"Fehlende Aufnahme.");
   }
  }
 }
}
