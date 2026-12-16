namespace Hota {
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
    static string root,backup,dir=Paket.Ordner("Hota");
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
    const string Name="HotA-Spieltexte";
    const string Question="Die Oberfläche von HotA 1.8.1 und Hinweise zu Helden, Tavernen und Zufallskarten ergänzen? Erfordert Texte.exe 1.0.0 auf englischer Basis.";
    static string[][] steps;
    static void Define() {
        string path=Data("Auftrag.tsv");
        Verify(path,"f7fd539844fe3959ff5634f7823dbaa7abf828c543dd0047d9845c5fa355d05b");
        steps=File.ReadAllLines(path,Encoding.UTF8).Select(x=>x.Split('\t')).ToArray();
        foreach(var f in steps.Where(x=>x[0]=="F")) expected.Add(f[1],f[2]);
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
    static void ReadLod(byte[] b,string prefix,Dictionary<string,byte[]> sources) {
        Check(Encoding.ASCII.GetString(b,0,3)=="LOD","Ungültiges Spracharchiv");
        for(int i=0;i<Int(b,8);i++) {
            int k=92+32*i, pos=Int(b,k+16), len=Int(b,k+20), packed=Int(b,k+28);
            var key=prefix+Encoding.ASCII.GetString(b,k,16).Split('\0')[0].ToLowerInvariant();
            if(packed>0) sources[key]=Read(new DeflateStream(new MemoryStream(b,pos+2,packed-6),CompressionMode.Decompress));
            else sources[key]=Read(new MemoryStream(b,pos,len));
            Check(sources[key].Length==len,key);
        }
    }
    sealed class Entry { public string name; public int type; public byte[] bytes; }
    // Unkomprimierte Einträge halten das Ergebnis unabhängig von der zlib-Version.
    static byte[] Lod(List<Entry> entries) {
        using(var m=new MemoryStream()) using(var w=new BinaryWriter(m)) {
            w.Write(0x444f4c); w.Write(200); w.Write(entries.Count); w.Write(new byte[80]);
            int at=92+32*entries.Count;
            foreach(var e in entries) {
                w.Write(Encoding.ASCII.GetBytes(e.name.PadRight(16,'\0')));
                w.Write(at); w.Write(e.bytes.Length); w.Write(e.type); w.Write(0); at+=e.bytes.Length;
            }
            foreach(var e in entries) w.Write(e.bytes);
            var check=new Dictionary<string,byte[]>(); ReadLod(m.ToArray(),"",check);
            foreach(var e in entries) Check(check[e.name.ToLowerInvariant()].SequenceEqual(e.bytes),e.name);
            return m.ToArray();
        }
    }
    static void Build() {
        var baseline=new Dictionary<string,byte[]>();
        ReadLod(File.ReadAllBytes(FileAt(MainLod)),"",baseline);
        var b=File.ReadAllBytes(FileAt(Patch));
        var active=new Dictionary<string,byte[]>();
        ReadLod(b,"",active);
        var entries=new Dictionary<string,Entry>();
        for(int p=92;p<92+32*Int(b,8);p+=32){
            string name=Encoding.ASCII.GetString(b,p,16).Split('\0')[0];
            string id=name.ToLowerInvariant();
            entries.Add(id,new Entry{name=name,type=Int(b,p+24),bytes=active[id]});
        }
        foreach(var row in steps.Where(s=>s[0]=="L" && s[1]==Patch)){
            string id=row[2].ToLowerInvariant();
            byte[] data=active.ContainsKey(id)?active[id]:baseline[id];
            entries[id]=new Entry{name=id.ToUpperInvariant(),type=Num(row[4]),bytes=Edit(row[3],data)};
        }
        result.Add(Patch,Lod(entries.Values.OrderBy(e=>e.name,StringComparer.OrdinalIgnoreCase).ToList()));
        result.Add("HotA.dat",Edit("HotA.dat",File.ReadAllBytes(FileAt("HotA.dat"))));
    }
}

}
