using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Text;

static partial class Paket {
 // LOD stores zlib streams. DeflateStream supplies only the raw DEFLATE payload.
 static byte[] PackMenuImage(byte[] pixels){
  uint a=1,b=0;
  foreach(byte v in pixels){a=(a+v)%65521;b=(b+a)%65521;}
  using(var s=new MemoryStream()){
   s.WriteByte(0x78);s.WriteByte(0x9c);
   using(var d=new DeflateStream(s,CompressionLevel.Optimal,true))d.Write(pixels,0,pixels.Length);
   s.WriteByte((byte)(b>>8));s.WriteByte((byte)b);
   s.WriteByte((byte)(a>>8));s.WriteByte((byte)a);
   return s.ToArray();
  }
 }
 static void PackMenu(string path,string source){
  byte[] input=File.ReadAllBytes(path),original=File.ReadAllBytes(source);
  var images=Eintraege(input);
  var reference=Eintraege(original);
  var pending=new HashSet<string>(new[]{
   "GTBACK.def","GTCAMPN.def","GTMULTI.def","GTSINGL.def","GTTUTOR.def",
   "MMENUCR.def","MMENUHS.def","MMENULG.def","MMENUNG.def","MMENUQT.def","NEWGAME.pcx"
  },StringComparer.OrdinalIgnoreCase);
  var headers=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
  for(int p=92;p<92+32*reference.Count;p+=32)
   headers.Add(Encoding.ASCII.GetString(original,p,16).Split('\0')[0],p);
  byte[] result;
  using(var output=new MemoryStream()){
   int end=92+32*images.Count;
   output.Write(input,0,end);
   using(var writer=new BinaryWriter(output,Encoding.ASCII,true)){
    for(int p=92;p<end;p+=32){
     string name=Encoding.ASCII.GetString(input,p,16).Split('\0')[0];
     int start=Num(input,p+16),size=Num(input,p+20),type=Num(input,p+24),packed=Num(input,p+28);
     long pos=output.Position;
     if(pending.Remove(name)){
      int header=headers[name];
      byte[] raw=images[name];
      Check(Num(original,header+28)>0 && raw.Length==reference[name].Length &&
            raw.Take(128).SequenceEqual(reference[name].Take(128)),"Unerwartetes Menübild "+name);
      type=Num(original,header+24);
      byte[] data=PackMenuImage(raw);
      packed=data.Length;
      output.Write(data,0,packed);
     }else output.Write(input,start,packed==0?size:packed);
     output.Position=p+16;
     writer.Write(checked((int)pos));writer.Write(size);writer.Write(type);writer.Write(packed);
     output.Position=output.Length;
    }
   }
   Check(pending.Count==0,"Menügrafiken fehlen.");
   result=output.ToArray();
  }
  var check=Eintraege(result);
  foreach(var item in images)Check(check[item.Key].SequenceEqual(item.Value),item.Key);
  File.WriteAllBytes(path,result);
 }
}
