namespace Alt {
// Erathia spricht Deutsch | Windows, .NET Framework 4.7.2+
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

static class Erathia {
    const string Title = "Heroes III | HotA Deutsch 1.8.1";
    const string Language = "Data/HotA_lng.lod";
    const string Labels = "Data/HotA_l_ext.lod";
    const string Fonts = "Data/HotA_ext.lod";
    const string Package = "HoMM3DE_HotA.zip";
    const string ZipHash = "616e7306a9be432eb27a42f96398c55505566b8727244cb7e8663b9549e3c862";
    static string root, backup, dir = Paket.Ordner("Alt");
    static Dictionary<string,string> expected = new Dictionary<string,string>();
    static Dictionary<string,byte[]> result = new Dictionary<string,byte[]>();
    static string FileAt(string name) { return Path.Combine(root,name); }
    static string Saved(string name) { return Path.Combine(backup,name); }
    static string Data(string name) { return Path.Combine(dir,"Daten",name); }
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
    static string Decode(string s) {
        var t=new StringBuilder();
        for(int i=0;i<s.Length;i++) {
            if(s[i]!='\\') t.Append(s[i]);
            else { char c=s[++i]; t.Append(c=='t'?'\t':c=='r'?'\r':c=='n'?'\n':c); }
        }
        return t.ToString();
    }
    static void Build(string zip) {
        Verify(zip,ZipHash);
        var dict=new Dictionary<string,byte[]>();
        foreach(var k in expected.Keys) dict[k]=File.ReadAllBytes(FileAt(k));
        ReadLod(dict[Language],"en/",dict);
        using(var arc=ZipFile.OpenRead(zip)) {
            dict["zip/HotA.dat"]=Read(arc.GetEntry("HotA.dat").Open());
            ReadLod(Read(arc.GetEntry("HotA_l_ext.lod").Open()),"alt/",dict);
            ReadLod(Read(arc.GetEntry("HotA_ext.lod").Open()),"font/",dict);
        }
        var code=Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var words=File.ReadAllLines(Data("Deutsch.txt")).Select(x=>code.GetBytes(Decode(x))).ToArray();
        var sources=new List<string>();
        using(var img=new BinaryReader(new GZipStream(File.OpenRead(Data("Schriftzug.gz")),CompressionMode.Decompress))) {
            foreach(var line in File.ReadAllLines(Data("Quellen.txt"))) {
                string[] f=line.Split('\t'); sources.Add(f[0]);
                if(f[0].StartsWith("neu/")) dict.Add(f[0],img.ReadBytes(int.Parse(f[1])));
            }
        }
        var text=new List<Entry>(); var fonts=new List<Entry>();
        foreach(var line in File.ReadAllLines(Data("Ziele.tsv"))) {
            string[] f=line.Split('\t'); string key=f[0]; byte[] b;
            using(var m=new MemoryStream()) using(var w=new BinaryWriter(m)) {
                foreach(string step in f[3].Split(' ')) {
                    var q=step.Split(','); int id=int.Parse(q[0]), p=int.Parse(q[1]), len=int.Parse(q[2]);
                    if(id==-2) w.Write(p);
                    else if(id==-1) w.Write(words[p]);
                    else w.Write(dict[sources[id]],p,len);
                }
                b=m.ToArray();
            }
            Check(SHA(b)==f[2],"Abweichung beim Aufbau von "+key);
            if(key.StartsWith("texte/")||key.StartsWith("fonts/")) {
                var list=key.StartsWith("texte/")?text:fonts;
                list.Add(new Entry{name=key.Substring(6),type=int.Parse(f[1]),bytes=b});
            } else {
                Check(expected.ContainsKey(key)&&key!=Language,key);
                result.Add(key,b);
                if(key=="HotA_RMGTemplates/Default Random Map.h3t") dict.Add("vorlage",b);
            }
        }
        result.Add(Labels,Lod(text)); result.Add(Fonts,Lod(fonts));
        Check(result.Count==expected.Count-1,"Unvollständiger Patch");
    }
    static void PackageInput(string path) {
        if(!path.EndsWith(".7z",StringComparison.OrdinalIgnoreCase)) { Build(path); return; }
        Console.WriteLine("Sprachpaket wird lokal geprüft und entpackt. Bitte warten ...");
        Verify(path,"e0eb968d32d193614849dd8e3e22db7b7a627673f1cff7d0f510f746e43e40d7");
        string tar=Path.Combine(Environment.SystemDirectory,"tar.exe");
        string help="Bitte HoMM3DE_RELEASE.7z mit 7-Zip entpacken und die Datei _out\\HoMM3DE_HotA.zip auswählen.";
        Check(File.Exists(tar),help);
        string temp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Erathia-"+Guid.NewGuid().ToString("N"))).FullName;
        string folder=Path.Combine(temp,"_out"), file=Path.Combine(folder,Package);
        try {
            var cmd=new System.Diagnostics.ProcessStartInfo(tar,"-xf \""+Path.GetFullPath(path)+"\" _out/"+Package);
            cmd.UseShellExecute=false; cmd.WorkingDirectory=temp; cmd.CreateNoWindow=true;
            using(var app=System.Diagnostics.Process.Start(cmd)) {
                app.WaitForExit(); Check(app.ExitCode==0&&File.Exists(file),help);
            }
            Build(file);
        } finally {
            if(File.Exists(file)) File.Delete(file);
            if(Directory.Exists(folder))Directory.Delete(folder);
            Directory.Delete(temp);
        }
    }
    static void Load() {
        Verify(Data("Ziele.tsv"),"4da946d53c15ac1640c98a0733cbba48fa843472b045325dbe1a31d228ef0d5d");
        Verify(Data("Quellen.txt"),"09e2e5abee848d2c88dbb856a7725eae2a3b5d4298644e20e7ab9a8ef2cffb77");
        Verify(Data("Deutsch.txt"),"969bd6ccc0e660489ee9ea25b2e659693d2f412b174049547bc98c3a7778e93d");
        Verify(Data("Eingang.tsv"),"3b7671f3e2b1c5bf401e635ab5356b32a063b87fe951923fe1b2fadd5b2c9225");
        Verify(Data("Schriftzug.gz"),"9e1a8f1a9011a46ec560e0b1ee9d154b565a44d49d979d0ab34478e140fd2aef");
        foreach(string row in File.ReadAllLines(Data("Eingang.tsv"))) {
            var v=row.Split('\t'); expected.Add(v[0],v[1]); Normal(FileAt(v[0])); Normal(Saved(v[0]));
        }
        Check(File.Exists(FileAt("h3hota.exe")),"Bitte den Ordner mit h3hota.exe wählen.");
    }
    static void Change(bool undo) {
        string index=Saved("Stand.tsv");
        Normal(index);
        var before=new Dictionary<string,string>(expected);
        if(undo) {
            Check(File.Exists(index),"Keine abgeschlossene Sicherung gefunden.");
            var lines=File.ReadAllLines(index);
            foreach(var row in lines) {
                var f=row.Split('\t'); string n=f[0];
                Check(expected.ContainsKey(n)&&n!=Language,"Fehler in der Sicherung.");
                Verify(Saved(n),expected[n]); result.Add(n,File.ReadAllBytes(Saved(n)));
                before[n]=f[1];
            }
            Check(result.Count==expected.Count-1,"Unvollständige Sicherung");
        }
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
    static string Pick(string title,string name) {
        using(var f=new OpenFileDialog{Title=title,Filter=name+"|"+name,FileName=name,RestoreDirectory=true})
            return f.ShowDialog()==DialogResult.OK?f.FileName:null;
    }
    [STAThread] internal static int Run(string[] args) {
        bool gui=args.Length==0;
        try {
            Application.EnableVisualStyles();
            if(gui) {
                string game=Pick("HotA 1.8.1 auswählen (Spiel und Launcher vorher schließen)","h3hota.exe");
                if(game==null)return 0;
                root=Path.GetDirectoryName(game);
            } else {
                Check(args.Length>=2 && new[]{"install","check","restore"}.Contains(args[0]),"check/install/restore Spielordner [ZIP]");
                root=Path.GetFullPath(args[1]);
            }
            backup=FileAt("Erathia-Sicherung-181");
            bool undo=gui?Directory.Exists(backup):args[0]=="restore";
            Load();
            if(!undo) {
                Check(!Directory.Exists(backup),"Sicherung vorhanden. Zuerst wiederherstellen.");
                foreach(var k in expected.Keys) Verify(FileAt(k),expected[k]);
                var zip=args.Length>2?args[2]:Path.Combine(dir,Package);
                if(gui&&!File.Exists(zip)) {
                    using(var f=new OpenFileDialog{Title="Sprachpaket von heroesiiifan auswählen",Filter="HoMM3-German 1.10.3|HoMM3DE_RELEASE.7z;HoMM3DE_HotA.zip",RestoreDirectory=true})
                        zip=f.ShowDialog()==DialogResult.OK?f.FileName:null;
                }
                if(zip==null)return 0;
                PackageInput(zip);
                Console.WriteLine("Geprüft. "+result.Count+" Zieldateien.");
                if(!gui&&args[0]=="check")return 0;
            }
            if(gui&&MessageBox.Show((undo?"Englische Fassung wiederherstellen?":"Deutschen Textpatch installieren und Originale sichern?")+
                "\n\n"+root+"\n\nSpiel, Editor und Launcher bitte vorher schließen.",Title,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return 0;
            Change(undo);
            string msg=undo?"Englische Fassung wiederhergestellt. Die Sicherung bleibt als Archiv erhalten.":"Deutsche Texte installiert. Starte HotA wie gewohnt. Zum Rückgängigmachen den Installer erneut öffnen.";
            Console.WriteLine(msg); if(gui)MessageBox.Show(msg,Title); return 0;
        } catch(Exception e) {
            Console.Error.WriteLine(e.Message);
            if(gui)MessageBox.Show(e.Message+"\n\nDetails und Hilfe findest du in der Anleitung.",Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return 1;
        }
    }
}

}
