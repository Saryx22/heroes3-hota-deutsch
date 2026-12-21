using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Collections.Generic;

// Rows: mode, file, LOD entry (or -), member number, start, old length,
// new bytes (base64), SHA-256 before/after, compressed member lengths, size slots.
static partial class Paket {
 static byte[] Korrigieren(byte[] b, string[][] changes) {
  string label=changes[0][1]+" / "+changes[0][2]+" / "+changes[0][3];
  Check(Hash(b)==changes[0][7],"Abweichende Textquelle: "+label);
  int end=0;
  using(var output=new MemoryStream()){
   foreach(var x in changes){
    int p=int.Parse(x[4]), count=int.Parse(x[5]);
    Check(p>=end && count>=0 && p<=b.Length-count,"Textposition: "+label);
    output.Write(b,end,p-end);
    byte[] replacement=Convert.FromBase64String(x[6]);
    output.Write(replacement,0,replacement.Length);
    end=p+count;
   }
   output.Write(b,end,b.Length-end);
   byte[] result=output.ToArray();
   Check(Hash(result)==changes[0][8],"Textprüfung: "+label);
   return result;
  }
 }
 static int[] Liste(string s){return s.Split(',').Select(int.Parse).ToArray();}
 static byte[] Redaktion(byte[] input,string[][] edits){
  if(edits[0][9]=="-")return Korrigieren(input,edits);
  int[] lengths=Liste(edits[0][9]);
  int[] slots=edits[0][10]=="-"?new int[0]:Liste(edits[0][10]);
  // A standalone map has no member offsets. GZipStream may encode the
  // same bytes at a different size. Korrigieren checks both raw hashes.
  if(lengths.Length==1 && slots.Length==0 && edits[0][2]=="-" &&
     edits[0][1].StartsWith("Maps/",StringComparison.OrdinalIgnoreCase) &&
     edits.All(x=>x[3]=="0")) lengths[0]=input.Length;
  Check(lengths.Sum()==input.Length && slots.Length==lengths.Length-1,"Kampagnengrößen: "+edits[0][1]);
  var groups=edits.GroupBy(x=>int.Parse(x[3])).ToDictionary(g=>g.Key,g=>g.ToArray());
  var pieces=new byte[lengths.Length][];
  int offset=0;
  for(int j=0;j<lengths.Length;j++){
   var raw=Block(input,offset,lengths[j]);
   offset+=lengths[j];
   if(groups.ContainsKey(j)){
    raw=Korrigieren(raw,groups[j]);groups.Remove(j);
   }
   if(j==0 && slots.Length!=0){pieces[j]=raw;continue;}
   pieces[j]=PackBlock(raw);
   Check(Block(pieces[j],0,pieces[j].Length).SequenceEqual(raw),"Fehler beim Packen der Karte.");
   if(j>0){
    int p=slots[j-1];
    Check(Num(pieces[0],p)==lengths[j] &&
      String.Equals(Encoding.ASCII.GetString(pieces[0],p-4,4),".h3m",StringComparison.OrdinalIgnoreCase),
      "Falsche Mission in "+edits[0][2]);
    Put(pieces[0],p,pieces[j].Length);
   }
  }
  Check(groups.Count==0,"Fehlende Mission.");
  if(slots.Length!=0)pieces[0]=PackBlock(pieces[0]);
  using(var dest=new MemoryStream()){
   foreach(var block in pieces)dest.Write(block,0,block.Length);
   return dest.ToArray();
  }
 }
 static void Lektorat(string mode) {
  string[][] plan;
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Lektorat"))
  using(var rd=new StreamReader(s,Encoding.UTF8)){
   plan=rd.ReadToEnd().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)
    .Select(x=>x.TrimEnd('\r').Split('\t')).Where(x=>x[0]==mode).ToArray();
  }
  Check(plan.Length>0 && plan.All(x=>x.Length==11),"Unvollständiges Lektorat.");
  foreach(var file in plan.GroupBy(x=>x[1])){
   string path=At(stage,file.Key);
   byte[] b=File.ReadAllBytes(path);
   if(file.First()[2]=="-"){File.WriteAllBytes(path,Redaktion(b,file.ToArray()));continue;}
   var index=file.GroupBy(x=>x[2]).ToDictionary(g=>g.Key,g=>g.ToArray(),StringComparer.OrdinalIgnoreCase);
   using(var output=new MemoryStream()){
    output.Write(b,0,b.Length);
    for(int p=92;p<92+32*Num(b,8);p+=32){
     string key=Encoding.ASCII.GetString(b,p,16).Split('\0')[0];
     if(!index.ContainsKey(key))continue;
     int pos=Num(b,p+16),size=Num(b,p+20),len=Num(b,p+28);
     byte[] data=len==0?Read(new MemoryStream(b,pos,size)):Read(new System.IO.Compression.DeflateStream(
      new MemoryStream(b,pos+2,len-6),System.IO.Compression.CompressionMode.Decompress));
     Check(data.Length==size,key);
     var result=Redaktion(data,index[key]);
     Put(b,p+16,checked((int)output.Position));Put(b,p+20,result.Length);Put(b,p+28,0);
     output.Write(result,0,result.Length);
     index.Remove(key);
    }
    Check(index.Count==0,"Fehlende Sprachdatei: "+file.Key);
    output.Position=0;output.Write(b,0,92+32*Num(b,8));
    File.WriteAllBytes(path,output.ToArray());
   }
  }
 }
}
