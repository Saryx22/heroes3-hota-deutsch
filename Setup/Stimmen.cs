namespace Stimmen {
// Erathia spricht Deutsch (ESD) | Zusatz für HotA 1.8.1 | .NET Framework 4.7.2+
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

static partial class Zusatz {
    const string Title="Erathia spricht Deutsch (ESD) | "+Name+" 1.0.0";
    const string MainLod="Data/HotA_lng.lod";
    const string MainHash="0004afa10a7337099056e6fd776fc2fb40f9f732b6d52133fcc20b962b882972";
    const string Patch="Data/HotA_l_ext.lod";
    const string BaseHash="81432c1b15a39bdb73d99beceb0c508727612f7b7a645a9afc083896e7780c6d";
    static string root,backup,dir=Paket.Ordner("Stimmen");
    static Dictionary<string,byte[]> result=new Dictionary<string,byte[]>();
    static Dictionary<string,string> expected=new Dictionary<string,string>();
    static string FileAt(string name) { return Path.Combine(root,name); }
    static string Saved(string name) { return Path.Combine(backup,name); }
    static string Data(string name) { return Path.Combine(dir,name); }
    static string SHA(byte[] bytes) {
        using (var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
    }
    static void Check(bool ok,string msg) { if(!ok) throw new InvalidDataException(msg); }
    static void Verify(string file,string digest) {
        Check(File.Exists(file) && SHA(File.ReadAllBytes(file))==digest, "Datei fehlt oder passt nicht zur erwarteten Version.\n"+file);
    }
    static void Normal(string path) {
        for(string p=path;!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p))
            if(File.Exists(p)||Directory.Exists(p))
                Check((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Verknüpfungen werden nicht verändert.\n"+p);
    }
    static byte[] Read(Stream s) {
        using(s) using(var b=new MemoryStream()) { s.CopyTo(b); return b.ToArray(); }
    }
    static int Int(byte[] b,int at) { return BitConverter.ToInt32(b,at); }
    static void Change(bool undo) {
        string index=Saved("Stand.tsv");
        Normal(index);
        var before=new Dictionary<string,string>(expected);
        if(undo) {
            Check(File.Exists(index),"Keine vollständige Sicherung gefunden.");
            foreach(var row in File.ReadAllLines(index)) {
                var f=row.Split('\t'); string n=f[0];
                Check(expected.ContainsKey(n),"Falsche Sicherung");
                Verify(Saved(n),expected[n]); result.Add(n,File.ReadAllBytes(Saved(n)));
                before[n]=f[1];
            }
        }
        Check(result.Count==expected.Count&&result.Keys.All(k=>expected.ContainsKey(k)),"Daten unvollständig.");
        foreach(string n in before.Keys) Verify(FileAt(n),before[n]);
        if(!undo) {
            Check(!Directory.Exists(backup),"Sicherung existiert bereits.");
            Directory.CreateDirectory(backup);
            var info=new List<string>();
            foreach(string n in result.Keys) {
                Directory.CreateDirectory(Path.GetDirectoryName(Saved(n)));
                File.Copy(FileAt(n),Saved(n)); Verify(Saved(n),expected[n]);
                info.Add(n+"\t"+SHA(result[n]));
            }
            File.WriteAllLines(index,info);
        }
        string temp=FileAt(".Erathia-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        var done=new Stack<string>();
        try {
            foreach(var item in result) {
                string n=item.Key, next=Path.Combine(temp,Path.GetFileName(n));
                File.WriteAllBytes(next,item.Value); Verify(next,SHA(item.Value));
                Verify(FileAt(n),before[n]);
                File.Replace(next,FileAt(n),next+".bak");
                done.Push(n); Verify(FileAt(n),SHA(item.Value));
            }
            if(undo) Directory.Move(backup,backup+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
        } catch {
            while(done.Count!=0) {
                var n=done.Peek();
                File.Replace(Path.Combine(temp,Path.GetFileName(n))+".bak",FileAt(n),null);
                done.Pop(); Verify(FileAt(n),before[n]);
            }
            if(!undo) Directory.Move(backup,backup+"-Fehlversuch-"+Guid.NewGuid().ToString("N").Substring(0,8));
            throw;
        }
        foreach(string n in done) File.Delete(Path.Combine(temp,Path.GetFileName(n))+".bak");
        Directory.Delete(temp);
    }
    [STAThread] internal static int Run(string[] args) {
        bool gui=args.Length==0;
        try {
            if(gui) {
                Application.EnableVisualStyles();
                using(var f=new OpenFileDialog{Title=Title+" | Bitte h3hota.exe auswählen",Filter="h3hota.exe|h3hota.exe",FileName="h3hota.exe",RestoreDirectory=true}) {
                    if(f.ShowDialog()!=DialogResult.OK)return 0;
                    root=Path.GetDirectoryName(f.FileName);
                }
            } else {
                Check(args.Length==2 && new[]{"install","check","restore"}.Contains(args[0]),"check/install/restore Spielordner");
                root=Path.GetFullPath(args[1]);
            }
            backup=FileAt("Erathia-Sicherung-"+Name+"-181");
            bool undo=gui?Directory.Exists(backup):args[0]=="restore";
            Check(File.Exists(FileAt("h3hota.exe")),"h3hota.exe fehlt.");
            Define();
            foreach(string n in expected.Keys) { Normal(FileAt(n));Normal(Saved(n)); }
            Verify(FileAt(MainLod),MainHash);
            if(!undo) {
                Check(!Directory.Exists(backup),"Sicherung vorhanden. Zuerst wiederherstellen.");
                foreach(var k in expected.Keys) Verify(FileAt(k),expected[k]);
                Build();
                Console.WriteLine(Name+" geprüft.");
                if(!gui&&args[0]=="check")return 0;
            }
            string prompt=undo?"Sicherung für "+Name+" wiederherstellen?":Question;
            if(gui&&MessageBox.Show(prompt+"\n\n"+root+"\n\nBitte Spiel, Editor und Launcher schließen.",Title,
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return 0;
            Change(undo);
            string msg=undo?"Vorheriger Stand wiederhergestellt. Die Sicherung bleibt als Archiv erhalten.":Name+" installiert. Zum Zurücksetzen diesen Installer erneut starten.";
            Console.WriteLine(msg); if(gui)MessageBox.Show(msg,Title); return 0;
        } catch(Exception e) {
            Console.Error.WriteLine(e.Message);
            if(gui)MessageBox.Show(e.Message+"\n\nBitte beachte die Anleitung im Paket.",Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return 1;
        }
    }
}
static partial class Zusatz {
    const string Name="Sprachausgabe";
    const string Question="Die deutsche KI-Vertonung für 40 Szenen der fünf HotA-Kampagnen installieren? Die Untertitel bleiben unverändert.";
    const string Pirates="Data/HotA.snd", Other="Data/HotA_lng.snd";
    static void Define() {
        expected.Add(Pirates,"bf3606a7d7ae5e9722bdb6a5b8e59253ee7d5c367f82929d85c46426a051086e");
        expected.Add(Other,"67df3918cfe4151f350f152cf6c8340b5d656614740306bcfafe6027b590239e");
    }
    static readonly int[] Steps={7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,80,88,97,107,118,130,143,157,173,190,209,230,253,279,307,337,371,408,449,494,544,598,658,724,796,876,963,1060,1166,1282,1411,1552,1707,1878,2066,2272,2499,2749,3024,3327,3660,4026,4428,4871,5358,5894,6484,7132,7845,8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,22385,24623,27086,29794,32767};
    static readonly int[] Move={-1,-1,-1,-1,2,4,6,8};
    // Die vorhandenen IMA-ADPCM-Geräusche stammen nur aus der lokalen Installation.
    internal static short[] Background(byte[] wave) {
        Check(Int(wave,20)==65553&&Int(wave,24)==22050&&Int(wave,52)==0x61746164,"Unbekanntes Tonformat");
        int block=BitConverter.ToUInt16(wave,32),end=60+Int(wave,56),j=0;
        var samples=new short[Int(wave,48)];
        for(int p=60;p<end&&j<samples.Length;p+=block) {
            int v=BitConverter.ToInt16(wave,p),ix=wave[p+2];samples[j++]=(short)v;
            for(int i=0;i<2*(Math.Min(p+block,end)-p-4)&&j<samples.Length;i++) {
                int nibble=(wave[p+4+i/2]>>((i&1)*4))&15;
                int step=Steps[ix],delta=step>>3;
                if((nibble&1)!=0)delta+=step>>2;
                if((nibble&2)!=0)delta+=step>>1;
                if((nibble&4)!=0)delta+=step;
                v=Math.Min(32767,Math.Max(-32768,v+((nibble&8)!=0?-delta:delta)));
                ix=Math.Min(88,Math.Max(0,ix+Move[nibble&7]));samples[j++]=(short)v;
            }
        }
        Check(j==samples.Length,"Unvollständige Geräuschspur");return samples;
    }
    static byte[] Mix(byte[] original,byte[] speech,double gain) {
        var fx=Background(original);int n=speech.Length/4,len=Math.Min(fx.Length,n);
        using(var m=new MemoryStream())using(var w=new BinaryWriter(m)) {
            w.Write(0x46464952);w.Write(36+n*2);w.Write(0x45564157);w.Write(0x20746d66);
            w.Write(16);w.Write(65537);w.Write(22050);w.Write(44100);w.Write(1048578);
            w.Write(0x61746164);w.Write(n*2);
            for(int i=0;i<n;i++) {
                double x=Int(speech,4*i)/1073741824.0;
                if(i<len)x+=(fx[i]/32768.0)*gain*Math.Min(1.0,(len-i-1)/22049.0);
                if(Math.Abs(x)>.72)x=Math.Sign(x)*(.72+.216*Math.Tanh((Math.Abs(x)-.72)/.216));
                w.Write((short)Math.Floor(32768*x));
            }
            return m.ToArray();
        }
    }
    static void Build() {
        string path=Data("Stimmen.tsv");
        Verify(path,"60c586564a591bfd52461621cf73880bc286d75b7cc8fce3179c96a90ae1b5ec");
        var jobs=File.ReadAllLines(path).Select(s=>s.Split('\t')).ToDictionary(f=>f[1]);
        Check(jobs.Count==39,"Unvollständige Stimmenliste");
        foreach(var file in new[]{Pirates,Other}) {
            byte[] data=File.ReadAllBytes(FileAt(file));
            int count=Int(data,0), size=4+count*48, changed=0;
            using(var m=new MemoryStream()) {
                var idx=new byte[size];Array.Copy(data,idx,size);m.Write(idx,0,size);
                for(int k=4;k<size;k+=48) {
                    string tag=Encoding.ASCII.GetString(data,k,40).Split('\0')[0];
                    int p=Int(data,k+40),len=Int(data,k+44);
                    byte[] samples=new byte[len];Array.Copy(data,p,samples,0,len);
                    string[] f;
                    if(jobs.TryGetValue(tag,out f)) {
                        var raw=File.ReadAllBytes(Data(f[2]));
                        Check(SHA(raw)==f[3],"Tondatei fehlerhaft "+f[2]);
                        samples=f[2].EndsWith(".pcm")?Mix(samples,raw,0.75*double.Parse(f[4],CultureInfo.InvariantCulture)):raw;
                        Check(Int(samples,20)==65537&&Int(samples,24)==22050&&Int(samples,40)==samples.Length-44,tag);
                        changed++;jobs.Remove(tag);
                    }
                    BitConverter.GetBytes((int)m.Position).CopyTo(idx,k+40);
                    BitConverter.GetBytes(samples.Length).CopyTo(idx,k+44);
                    m.Write(samples,0,samples.Length);
                }
                Check(changed==(file==Pirates?16:23),"Tonarchiv passt nicht.");
                m.Position=0;m.Write(idx,0,size);
                result.Add(file,m.ToArray());
            }
        }
        Check(jobs.Count==0,"Fehlende Aufnahme");
    }
}

}
