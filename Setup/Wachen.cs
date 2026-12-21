using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;

static class Wachen {
 static readonly Encoding enc=Encoding.GetEncoding(1252);
 static int Num(byte[] b,int at){return BitConverter.ToInt32(b,at);}
 static void Set(byte[] b,int at,int v){BitConverter.GetBytes(v).CopyTo(b,at);}
 static string Hash(byte[] data){
  using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
 }
 static string Name(byte[] b,int at){return Encoding.ASCII.GetString(b,at,16).TrimEnd('\0');}
 static byte[] Read(byte[] b,string name){
  int i=Enumerable.Range(0,Num(b,8)).Select(x=>92+32*x).Single(x=>String.Equals(Name(b,x),name,StringComparison.OrdinalIgnoreCase));
  int p=Num(b,i+16),size=Num(b,i+20),n=Num(b,i+28);
  if(n==0)return new MemoryStream(b,p,size).ToArray();
  using(var stream=new DeflateStream(new MemoryStream(b,p+2,n-6),CompressionMode.Decompress))
  using(var tmp=new MemoryStream()){
   stream.CopyTo(tmp);
   if(tmp.Length!=size)throw new InvalidDataException(name);
   return tmp.ToArray();
  }
 }
 static string Once(string text,string old,string value){
  int at=text.IndexOf(old,StringComparison.Ordinal);
  if(at<0||at!=text.LastIndexOf(old,StringComparison.Ordinal))throw new InvalidDataException(old);
  return text.Replace(old,value);
 }
 static byte[] Banks(byte[] input){
  if(Hash(input)!="5b20f09c4e0fb88fd04d2d49d81348deb0e9e86351a5d87e5a70b6c908188474")throw new InvalidDataException("CrBanks.txt");
  string[] names={"Cyclops Stockpile","Dwarven Treasury","Griffin Conservatory","Imp Cache","Medusa Stores","Naga Bank","Dragon Fly Hive","Shipwreck","Derelict Ship","Crypt","Dragon Utopia"};
  string[] de={"Zyklopenarsenal","Zwergenschatzkammer","Greifenhorst","Imp-Versteck","Medusenlager","Nagabank","Drachenfliegenstock","Schiffswrack","Verlassenes Schiff","Krypta","Drachen-Utopia"};
  string s=enc.GetString(input);
  for(int j=0;j<names.Length;j++)s=Once(s,"\r\n"+names[j]+"\t","\r\n"+de[j]+"\t");
  return enc.GetBytes(s);
 }
 internal static byte[] Update(byte[] b,byte[] lang){
  if(Hash(lang)!="0004afa10a7337099056e6fd776fc2fb40f9f732b6d52133fcc20b962b882972")throw new InvalidDataException("HotA_lng.lod");
  var dir=new SortedDictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
  int count=Num(b,8);
  for(int j=0;j<count;j++){
   var row=new byte[32];Buffer.BlockCopy(b,92+j*32,row,0,32);dir.Add(Name(row,0),row);
  }
  var changes=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
  changes.Add("CrBanks.txt",Banks(Read(lang,"CrBanks.txt")));
  bool full=dir.ContainsKey("advevent.txt");
  string hints=Once(enc.GetString(Read(b,"GENRLTXT.TXT")),"\r\nBewacht von\t","\r\nWachen:\t");
  hints=Once(hints,full?" %s %s bewachen es.":" Doch %s %s bewachen es."," Wachen: %s %s.");
  hints=Once(hints,full?"Ihr erreicht eine Behausung (%s). %s %s halten dort Wache.":"Zu Eurem Leidwesen wird %s von %s %s bewacht.","Ihr erreicht eine Behausung (%s). Wachen: %s %s.");
  changes.Add("GENRLTXT.TXT",enc.GetBytes(hints));
  var eventText=enc.GetString(Read(full?b:lang,"advevent.txt"));
  string previous=full?"Ihr habt einen bewachten Ort entdeckt (%s). Wollt Ihr die Wachen angreifen?":"You have found a %s.  Do you wish to attack the guards?";
  changes.Add("advevent.txt",enc.GetBytes(Once(eventText,previous,"\"{%s}\n\nWollt Ihr die Wachen angreifen?\"")));
  if(!dir.ContainsKey("ARRAYTXT.TXT")){
   var sizes=enc.GetString(Read(lang,"ARRAYTXT.TXT")).Split(new[]{"\r\n"},StringSplitOptions.None);
   var keys=new[]{"1-4","5-9","10-19","20-49","50-99","100-249","250-499","500-999","1000+"};
   var words=new[]{"Wenige","Einige","Ein Rudel","Viele","Eine Horde","Ein Haufen","Ein Trupp","Armee","Eine Legion"};
   int start=Array.IndexOf(sizes,"gArmySizeNames")+1;
   for(int i=0;i<keys.Length;i++){
    int j=start+3*i;
    if(sizes[j]!=keys[i])throw new InvalidDataException("ARRAYTXT.TXT");
    sizes[j+1]=words[i]+" ("+keys[i]+")";
    sizes[j+2]=Char.ToLowerInvariant(words[i][0])+words[i].Substring(1)+" ({"+keys[i]+"})";
   }
   changes.Add("ARRAYTXT.TXT",enc.GetBytes(String.Join("\r\n",sizes)));
  }
  int extra=32*changes.Keys.Count(k=>!dir.ContainsKey(k));
  foreach(var row in dir.Values)Set(row,16,checked(Num(row,16)+extra));
  using(var output=new MemoryStream()){
   output.Write(b,0,92);
   output.Position=92+32*count+extra;
   output.Write(b,92+32*count,b.Length-92-32*count);
   foreach(var edit in changes){
    byte[] row;
    if(!dir.TryGetValue(edit.Key,out row)){
     row=new byte[32];Encoding.ASCII.GetBytes(edit.Key).CopyTo(row,0);Set(row,24,2);dir.Add(edit.Key,row);
    }
    Set(row,16,checked((int)output.Position));Set(row,20,edit.Value.Length);Set(row,28,0);
    output.Write(edit.Value,0,edit.Value.Length);
   }
   output.Position=92;
   foreach(var row in dir.Values)output.Write(row,0,32);
   var result=output.ToArray();Set(result,8,dir.Count);
   foreach(var edit in changes)if(!Read(result,edit.Key).SequenceEqual(edit.Value))throw new InvalidDataException(edit.Key);
   return result;
  }
 }
}
