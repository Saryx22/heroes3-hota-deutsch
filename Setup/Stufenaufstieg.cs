using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

static class Stufenaufstieg {
 static string Hash(byte[] data){
  using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
 }
 static int Num(byte[] b,int at){return BitConverter.ToInt32(b,at);}
 internal static byte[] Update(byte[] b){
  int row=-1;
  for(int i=0;i<Num(b,8);i++){
   int pos=92+32*i;
   if(Encoding.ASCII.GetString(b,pos,16).TrimEnd('\0').ToUpperInvariant()=="GENRLTXT.TXT"){
    if(row!=-1)throw new InvalidDataException();
    row=pos;
   }
  }
  if(row<0||Num(b,row+28)!=0)throw new InvalidDataException();
  int start=Num(b,row+16),length=Num(b,row+20);
  var enc=Encoding.GetEncoding(1252);
  byte[] text=new byte[length];Array.Copy(b,start,text,0,length);
  var h=Hash(text);
  string old;
  if(h=="a87f3002887509cc32b59883db5db404c457d9d8e40197cbe4d5008e4db342d2")old="Wählt „%s %s“ oder „%s %s“.";
  else if(h=="dfed13f9a8d4c314f580ff18703630151d07eb60ea58f212a40a187eea2b63db")old="Euer Held kann %s %s oder %s %s erlernen.";
  else throw new InvalidDataException("Unbekannte Textfassung.");
  string s=enc.GetString(text);
  int at=s.IndexOf(old,StringComparison.Ordinal);
  if(at<0||at!=s.LastIndexOf(old,StringComparison.Ordinal))throw new InvalidDataException();
  var replacement=enc.GetBytes("Wählt eine Fertigkeit aus.");
  var result=(byte[])b.Clone();
  int delta=old.Length-replacement.Length;
  Buffer.BlockCopy(replacement,0,result,start+at,replacement.Length);
  Buffer.BlockCopy(text,at+old.Length,result,start+at+replacement.Length,length-at-old.Length);
  Array.Clear(result,start+length-delta,delta);
  BitConverter.GetBytes(length-delta).CopyTo(result,row+20);
  return result;
 }
#if EINZEL
 [STAThread] static int Main(string[] args){
  try{
   string dir=AppDomain.CurrentDomain.BaseDirectory;
   if(!File.Exists(Path.Combine(dir,"h3hota.exe")))dir=Path.Combine(dir,"Spiel");
   string file=Path.Combine(dir,"Data","HotA_l_ext.lod");
   if(!File.Exists(Path.Combine(dir,"h3hota.exe"))||!File.Exists(file))throw new Exception("Bitte die Datei in den Ordner neben „1 - Spielauswahl und Einstellungen.cmd“ kopieren.");
   if(Directory.Exists(Path.Combine(dir,"Erathia-Sicherung-ESD-1")))throw new Exception("Diese Installation wird vom ESD-Setup verwaltet. Bitte das vollständige Setup verwenden.");
   var b=File.ReadAllBytes(file);
   string h=Hash(b);
   const string target="2d6fffc41f33652cbdf70131a65810491d783cbe768de3c3aa1ab282502eeaf5";
   if(h==target){if(args.Length==0)MessageBox.Show("Die Korrektur ist bereits aktiv.");return 0;}
   if(h!="eaa129e723d3141dbf77a99ad1551716bacba382eb627c26bef83994c7ea6fd5"&&h!="183e849c6d75464efb56951411eae207e17a05e6955ecf7f9f8b9db306255efa")throw new Exception("Abweichende Spieldatei. Keine Änderung.");
   var result=Wachen.Update(h.StartsWith("eaa1")?Update(b):b,File.ReadAllBytes(Path.Combine(dir,"Data","HotA_lng.lod")));
   if(Hash(result)!=target)throw new InvalidDataException();
   if(args.Length==0 && MessageBox.Show("Ist das Spiel geschlossen? Texte für bewachte Orte und den Stufenaufstieg korrigieren?\n\n"+dir,"HotA 1.8.1",MessageBoxButtons.OKCancel)!=DialogResult.OK)return 0;
   string backup=file+".vor-Greifenhorst.bak";
   if(!File.Exists(backup))File.Copy(file,backup);
   if(Hash(File.ReadAllBytes(backup))!=h)throw new Exception("Die Sicherung weicht ab.");
   string tmp=file+Guid.NewGuid().ToString("N")+".tmp";
   try{
    File.WriteAllBytes(tmp,result);
    if(Hash(File.ReadAllBytes(tmp))!=target||Hash(File.ReadAllBytes(file))!=h)throw new InvalidDataException();
    File.Replace(tmp,file,null);
    if(Hash(File.ReadAllBytes(file))!=target)throw new InvalidDataException();
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
   if(args.Length==0)MessageBox.Show("Texte korrigiert. Die vorherige Datei wurde gesichert.");
   return 0;
  }catch(Exception e){if(args.Length==0)MessageBox.Show(e.Message,"HotA 1.8.1");return 1;}
 }
#endif
}
