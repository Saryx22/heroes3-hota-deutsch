using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Security.Cryptography;

internal static class Ton {
 static string Hash(byte[] b){
  using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();
 }
 static void Check(bool ok,string s){if(!ok)throw new InvalidDataException("Tonprüfung fehlgeschlagen. "+s);}
 static byte[] Aussteuern(byte[] wave,double gain,bool classic,double ceiling){
  short[] samples;
  if(classic){
   samples=Stimmen.Zusatz.Background(wave);
  }else{
   Check(BitConverter.ToInt32(wave,20)==65537&&BitConverter.ToInt32(wave,24)==22050&&BitConverter.ToInt32(wave,40)==wave.Length-44,"WAV");
   samples=new short[(wave.Length-44)/2];Buffer.BlockCopy(wave,44,samples,0,wave.Length-44);
  }
  // 3 ms windows, short look-ahead and gradual release. No change to tempo or pitch.
  const int block=66;
  int count=(samples.Length+block-1)/block;
  double[] g=Enumerable.Repeat(gain,count+1).ToArray();
  for(int j=0;j<count;j++){
   int peak=1;
   for(int i=j*block;i<Math.Min((j+1)*block,samples.Length);i++)peak=Math.Max(peak,Math.Abs((int)samples[i]));
   double safe=32200.0/peak;
   g[j]=Math.Min(g[j],safe);g[j+1]=Math.Min(g[j+1],safe);
  }
  for(int j=count-1;j>=0;j--)g[j]=Math.Min(g[j],g[j+1]*1.17);
  for(int j=1;j<=count;j++)g[j]=Math.Min(g[j],g[j-1]*1.047);
  int start=classic?4851:0,end=classic?7700:0;
  int n=samples.Length+start+end;
  using(var m=new MemoryStream())using(var w=new BinaryWriter(m)){
   w.Write(0x46464952);w.Write(36+2*n);w.Write(0x45564157);w.Write(0x20746d66);
   w.Write(16);w.Write(65537);w.Write(22050);w.Write(44100);w.Write(1048578);
   w.Write(0x61746164);w.Write(2*n);w.Write(new byte[2*start]);
   for(int i=0;i<samples.Length;i++){
    int j=i/block;
    double factor=g[j]+(g[j+1]-g[j])*(i%block)/block;
    double x=samples[i]*factor/32768.0;
    if(Math.Abs(x)>ceiling*.80)x=Math.Sign(x)*ceiling*(.80+.20*Math.Tanh((Math.Abs(x)/ceiling-.80)*5));
    // Preserve the dynamics of the original German recordings before peak protection.
    if(classic)x*=1.12;
    w.Write((short)Math.Round(32768*x));
   }
   w.Write(new byte[2*end]);return m.ToArray();
  }
 }
 static void Reserve(byte[] wave,string edits){
  if(edits=="-")return;
  int n=(wave.Length-44)/2;
  var g=Enumerable.Repeat(1.0,(n+131)/132+1).ToArray();
  foreach(var pair in edits.Split(' ')){
   var fields=pair.Split(',');int at=int.Parse(fields[0]);
   double value=int.Parse(fields[1])/10000.0;
   g[at]=Math.Min(g[at],value);g[at+1]=Math.Min(g[at+1],value);
  }
  for(int i=g.Length-2;i>=0;i--)g[i]=Math.Min(g[i],g[i+1]+.085);
  for(int i=1;i<g.Length;i++)g[i]=Math.Min(g[i],g[i-1]+.055);
  for(int i=0;i<n;i++){
   int j=i/132,off=44+2*i;
   double gain=g[j]+(g[j+1]-g[j])*(i%132)/132;
   short sample=(short)Math.Round(BitConverter.ToInt16(wave,off)*gain);
   wave[off]=(byte)sample;wave[off+1]=(byte)(sample>>8);
  }
 }


 internal static void Mischen(string dir,string file,bool full){
  var table=File.ReadAllLines(file,Encoding.UTF8).Select(l=>l.Split('\t')).Where(r=>full||r[1]!="K").ToDictionary(r=>r[0],r=>r,StringComparer.OrdinalIgnoreCase);
  Check(table.Count==(full?140:72),"Anzahl");
  foreach(string name in new[]{"Heroes3.snd","HotA.snd","HotA_lng.snd"}){
   string path=Path.Combine(dir,name);var b=File.ReadAllBytes(path);
   int n=BitConverter.ToInt32(b,0);
   using(var m=new MemoryStream()){
    m.Write(b,0,4+48*n);
    for(int p=4;p<4+48*n;p+=48){
     string key=Encoding.ASCII.GetString(b,p,40).Split('\0')[0];
     int off=BitConverter.ToInt32(b,p+40),size=BitConverter.ToInt32(b,p+44);
     BitConverter.GetBytes((int)m.Position).CopyTo(b,p+40);string[] row;
     if(!table.TryGetValue(key,out row)){m.Write(b,off,size);continue;}
     var source=new byte[size];Buffer.BlockCopy(b,off,source,0,size);
     Check(Hash(source)==row[2],key);
     var output=Aussteuern(source,double.Parse(row[3],CultureInfo.InvariantCulture),row[1]=="K",double.Parse(row[5],CultureInfo.InvariantCulture));
     Reserve(output,row[6]);Check(Hash(output)==row[4],key);
     BitConverter.GetBytes(output.Length).CopyTo(b,p+44);m.Write(output,0,output.Length);table.Remove(key);
    }
    m.Position=0;m.Write(b,0,4+48*n);File.WriteAllBytes(path,m.ToArray());
   }
  }
  Check(table.Count==0,"Fehlende Aufnahme");
 }
}
