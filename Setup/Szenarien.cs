namespace Szenarien {
// Erathia spricht Deutsch (ESD) | Heroes III Complete und HotA 1.8.1 | .NET Framework 4.7.2+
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


    static string root,backup,dir=Paket.Ordner("Szenarien");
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
    const string Name="Szenarien";
    const string Question="69 HotA-Szenarien und die Tutorialkarte auf Deutsch umstellen?";
    const string Archive="Data/H3ab_bmp.lod", Font="Data/H3bitmap.lod", Sound="Data/Heroes3.snd";
    static string[][] steps;
    static void Define() {
        string path=Data("Auftrag.tsv");
        Verify(path,"73639b5887c6163f11e6d849b99b8eee49f9f24c05ac4a424f0e3997782e052d");
        steps=File.ReadAllLines(path,Encoding.UTF8).Select(x=>x.Split('\t')).ToArray();
        foreach(var f in steps.Where(x=>x[0]=="F")) expected.Add(f[1],f[2]);
    }
    static byte[] Unzip(byte[] b,int at,int len) {
        return Read(new GZipStream(new MemoryStream(b,at,len,false),CompressionMode.Decompress));
    }
    static byte[] Zip(byte[] b) {
        using(var m=new MemoryStream()) {
            using(var z=new GZipStream(m,CompressionMode.Compress,true))z.Write(b,0,b.Length);
            var p=m.ToArray();Check(Unzip(p,0,p.Length).SequenceEqual(b),"Fehler beim Packen.");
            return p;
        }
    }
    static int Num(string v) { return Int32.Parse(v,CultureInfo.InvariantCulture); }
    static byte[] Edit(string name,byte[] b) {
        string[] check=steps.Single(x=>x[0]=="P"&&x[1]==name);
        Check(SHA(b)==check[2],"Ausgangsdaten passen nicht zu "+name);
        using(var m=new MemoryStream()) {
            int p=0;
            foreach(var x in steps.Where(x=>x[0]=="T"&&x[1]==name)) {
                int off=Num(x[2]),old=Num(x[3]);byte[] value=Convert.FromBase64String(x[4]);
                m.Write(b,p,off-p);m.Write(value,0,value.Length);p=off+old;
            }
            m.Write(b,p,b.Length-p);
            byte[] updated=m.ToArray();
            Check(SHA(updated)==check[3],"Fehler bei der Textprüfung von "+name);
            return updated;
        }
    }
    static byte[] Campaign(string key,byte[] original,string[] cmd) {
        int[] lengths=cmd[3].Split(',').Select(Num).ToArray();
        int[] slots=cmd[4].Split(',').Select(Num).ToArray();
        Check(lengths.Length==slots.Length+1&&lengths.Sum()==original.Length,key);
        var parts=new byte[lengths.Length][];
        int off=0;
        for(int i=0;i<parts.Length;i++) {
            byte[] b=Edit(key+"#"+i,Unzip(original,off,lengths[i]));
            off+=lengths[i];
            if(i==0){parts[0]=b;continue;}
            parts[i]=Zip(b);
            Check(Int(parts[0],slots[i-1])==lengths[i],key);
            BitConverter.GetBytes(parts[i].Length).CopyTo(parts[0],slots[i-1]);
        }
        parts[0]=Zip(parts[0]);
        return parts.SelectMany(x=>x).ToArray();
    }
    static void Lod(string file) {
        var b=File.ReadAllBytes(FileAt(file));
        using(var m=new MemoryStream()) {
            m.Write(b,0,b.Length);
            foreach(string[] entry in steps.Where(x=>x[0]=="L"&&x[1]==file)) {
                string key=entry[2];
                int p=92;
                for(;p<92+32*Int(b,8);p+=32)
                    if(String.Equals(Encoding.ASCII.GetString(b,p,16).Split('\0')[0],key,StringComparison.OrdinalIgnoreCase))break;
                Check(p<92+32*Int(b,8),key);
                int pos=Int(b,p+16),size=Int(b,p+20),len=Int(b,p+28);
                byte[] source;
                if(len==0){source=new byte[size];Array.Copy(b,pos,source,0,size);}
                else source=Read(new DeflateStream(new MemoryStream(b,pos+2,len-6,false),CompressionMode.Decompress));
                Check(source.Length==size,key);
                byte[] replacement=entry.Length==5?Campaign(key,source,entry):Edit(entry.Length==4?entry[3]:key,source);
                int address=(int)m.Length;
                m.Position=address;m.Write(replacement,0,replacement.Length);
                m.Position=p+16;m.Write(BitConverter.GetBytes(address),0,4);
                m.Write(BitConverter.GetBytes(replacement.Length),0,4);
                m.Position=p+28;m.Write(new byte[4],0,4);
            }
            result.Add(file,m.ToArray());
        }
    }
    static void Voices() {
        var data=File.ReadAllBytes(FileAt(Sound));
        int size=4+48*Int(data,0);
        var jobs=steps.Where(x=>x[0]=="W").ToDictionary(x=>x[1]);
        Check(jobs.Count==33,"Die Zuordnung der Aufnahmen ist unvollständig.");
        using(var m=new MemoryStream()) {
            m.Write(data,0,size);
            for(int p=4;p<size;p+=48) {
                string tag=Encoding.ASCII.GetString(data,p,40).Split('\0')[0];
                int start=Int(data,p+40),len=Int(data,p+44),next=(int)m.Position;
                string[] f;
                if(jobs.TryGetValue(tag,out f)) {
                    byte[] audio=File.ReadAllBytes(Data(f[2]));
                    Check(SHA(audio)==f[3]&&Int(audio,20)==65537&&Int(audio,24)==22050&&Int(audio,40)==audio.Length-44,tag);
                    len=audio.Length;m.Write(audio,0,len);jobs.Remove(tag);
                } else m.Write(data,start,len);
                BitConverter.GetBytes(next).CopyTo(data,p+40);
                BitConverter.GetBytes(len).CopyTo(data,p+44);
            }
            Check(jobs.Count==0,"Fehlende Aufnahme");
            m.Position=0;m.Write(data,0,size);result.Add(Sound,m.ToArray());
        }
    }
    static void Build() {
        foreach(string name in expected.Keys) {
            if(name==Archive||name==Font)Lod(name);
            else if(name==Sound)Voices();
            else {
                byte[] original=File.ReadAllBytes(FileAt(name));
                result.Add(name,Zip(Edit(name,Unzip(original,0,original.Length))));
            }
        }
    }
}

}
