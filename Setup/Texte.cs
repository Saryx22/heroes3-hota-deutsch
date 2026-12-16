namespace Texte {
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
    static string root,backup,dir=Paket.Ordner("Texte");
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
    const string Name="Kampagnentexte";
    const string Blank="54965747b0d19e7dbbdecbff274dec48f3e667bf575a928baea96fd151502996";
    const string FontPath="Data/HotA_ext.lod";
    const string GOG="Data/H3bitmap.lod";
    static bool integrated;
    static string Question {get {return integrated?
        "Die fünf HotA-Kampagnen mit deutschen Texten, Menüschaltflächen und Spielbegriffen installieren? Der Ton bleibt unverändert.":
        "Die fünf HotA-Kampagnen und 13 Hilfekorrekturen zum Menüpatch 0.1.0 hinzufügen? Der Ton bleibt unverändert.";}}
    static void Define() {
        Normal(backup);
        Normal(Saved(Patch));
        Normal(FileAt(Patch));
        Normal(FileAt(MainLod));
        if(Directory.Exists(backup)) {
            Normal(Saved("Stand.tsv"));
            Check(File.Exists(Saved(Patch)) && File.Exists(Saved("Stand.tsv")),"Sicherung unvollständig.");
        }
        var initial=SHA(File.ReadAllBytes(Directory.Exists(backup)?Saved(Patch):FileAt(Patch)));
        integrated=initial==Blank;
        Check(integrated||initial==BaseHash,"Erwartet wird englisches HotA 1.8.1 oder der Menüpatch 0.1.0. Ältere Kampagnentexte zuerst mit ihrem bisherigen Installer zurücksetzen.");
        expected.Add(Patch,initial);
        if(!integrated)return;
        expected.Add(FontPath,Blank);
        Verify(Data("Grunddaten.tsv"),"22f968ec47b506b68f68fb9d76c8e4fc69f9cc7857e68f5ff394f284b0c59455");
        foreach(var line in File.ReadAllLines(Data("Grunddaten.tsv"))) {
            var f=line.Split('\t');
            if(f[0]=="file")expected.Add(f[1],f[3]);
        }
        Check(expected.Count==37,"Grunddaten unvollständig.");
    }
    static void Standalone(Dictionary<string,byte[]> src,List<Entry> entries) {
        Normal(FileAt(GOG));
        var g=File.ReadAllBytes(FileAt(GOG));
        Check(SHA(g)=="774cbfa7cfed6713ec80c48f8619a258dac14260e4f85faeebb29c053950a5a8","Andere Fassung von H3bitmap.lod. Bitte Heroes III Complete von GOG verwenden.");
        var fonts=new List<Entry>();
        byte[] big=null;
        for(int i=0;i<Int(g,8);i++){
            int a=92+32*i;
            if(Encoding.ASCII.GetString(g,a,16).Split('\0')[0].ToLowerInvariant()!="bigfont.fnt")continue;
            int p=Int(g,a+16),size=Int(g,a+28);
            big=Read(new DeflateStream(new MemoryStream(g,p+2,size-6),CompressionMode.Decompress));
        }
        Check(big!=null,"Große Schrift fehlt.");
        var z=File.ReadAllBytes(Data("Ergaenzungen.gz"));
        Check(SHA(z)=="14a41af4c222855f7dc6c159353f2b41bc6684780f89e3ac369246adc286fa84","Ergaenzungen.gz prüfen.");
        var raw=Read(new GZipStream(new MemoryStream(z),CompressionMode.Decompress));
        int index=0;
        var lines=File.ReadAllBytes(Data("Grunddaten.tsv"));
        Check(SHA(lines)=="22f968ec47b506b68f68fb9d76c8e4fc69f9cc7857e68f5ff394f284b0c59455","Grunddaten.tsv prüfen.");
        foreach(var line in Encoding.UTF8.GetString(lines).Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)) {
            var f=line.Split('\t');string n=f[1];
            byte[] b=f[0]=="font"?big:f[0]=="file"?File.ReadAllBytes(FileAt(n)):src[n.ToLowerInvariant()];
            Check(SHA(b)==f[3],n);
            using(var target=new MemoryStream()) {
                int pos=0;
                foreach(var e in f[5].Split(' ')){
                    int[] a=e.Split(',').Select(x=>int.Parse(x)).ToArray();
                    Check(a[2]==index,n);target.Write(b,pos,a[0]-pos);pos=a[0]+a[1];
                    target.Write(raw,index,a[3]);index+=a[3];
                }
                target.Write(b,pos,b.Length-pos);
                byte[] v=target.ToArray();Check(SHA(v)==f[4],n);
                if(f[0]=="file")result.Add(n,v);
                else (f[0]=="font"?fonts:entries).Add(new Entry{name=n,type=int.Parse(f[2]),bytes=v});
            }
        }
        Check(index==raw.Length && entries.Count==28 && fonts.Count==1,"Paket unvollständig.");
        fonts.Add(new Entry{name="rmg.txt",type=0,bytes=result["HotA_RMGTemplates/Default Random Map.h3t"]});
        result.Add(FontPath,Lod(fonts));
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
    static string Decode(string s) {
        var t=new StringBuilder();
        for(int i=0;i<s.Length;i++) {
            if(s[i]!='\\') t.Append(s[i]);
            else { char c=s[++i]; t.Append(c=='t'?'\t':c=='r'?'\r':c=='n'?'\n':c); }
        }
        return t.ToString();
    }
    static byte[] Pack(byte[] b) {
        using(var m=new MemoryStream()) {
            using(var zip=new GZipStream(m,CompressionLevel.Optimal,true))zip.Write(b,0,b.Length);
            var x=m.ToArray();
            Check(Read(new GZipStream(new MemoryStream(x),CompressionMode.Decompress)).SequenceEqual(b),"Fehler beim Packen.");
            return x;
        }
    }
    static void Build() {
        var path=Data("Kampagnen.tsv");
        Verify(path,"89d2d5abc376e32246769cf3aa4892f32b4f139c79b5ee77526df4650b8ba811");
        var code=Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var src=new Dictionary<string,byte[]>();
        ReadLod(File.ReadAllBytes(FileAt(MainLod)),"",src);
        var b=File.ReadAllBytes(FileAt(Patch));
        var entries=new List<Entry>();
        if(integrated)Standalone(src,entries);
        else {
        var basis=new Dictionary<string,byte[]>();
        ReadLod(b,"",basis);
        {
            string key="editor.txt";
            byte[] data=basis[key];
            Check(SHA(data)=="3079a565d15c5d80054f89ca746148d2752b0f8231afff15f0a7bf110f3d278b",key);
            string s=code.GetString(data);
            s=s.Remove(18129,370).Insert(18129,"\"\"\"Auf dieser Karte gibt es Grenztore (%s), aber kein Zelt des Schl\u00fcsselmeisters der Farbe %s.\"\"\nEin Besuch im passenden Zelt \u00f6ffnet die Grenztore dieser Farbe. Ohne das Zelt bleiben sie verschlossen.\n\"");
            s=s.Remove(17742,385).Insert(17742,"\"\"\"Auf dieser Karte gibt es Grenzwachen (%s), aber kein Zelt des Schl\u00fcsselmeisters der Farbe %s.\"\"\nNach dem Besuch im passenden Zelt verschwindet die Grenzwache, sobald der Held sie aufsucht. Ohne das Zelt bleibt der Weg versperrt.\n\"");
            s=s.Remove(17409,331).Insert(17409,"\"\"\"Auf dieser Karte gibt es Zelte des Schl\u00fcsselmeisters (%s), aber weder Grenzwachen noch Grenztore der Farbe %s.\"\"\nEin Besuch im Zelt \u00f6ffnet den Weg durch Grenzwachen und Grenztore derselben Farbe. Ohne sie hat das Zelt keine Wirkung.\n\"");
            basis[key]=code.GetBytes(s);
            Check(SHA(basis[key])=="0f9e7ad50b8af49eee74f467645c09fa67c41f51cf09aa0d35874a6f8d530ca2",key);
        }
        {
            string key="help.txt";
            byte[] data=basis[key];
            Check(SHA(data)=="d0255c8db370b7f7b3b1edd5275c361ca1fa0ffc2edf0b86fe13c2fab95a4b14",key);
            string s=code.GetString(data);
            s=s.Remove(35023,19).Insert(35023,"IP-Adresse eingeben");
            s=s.Remove(34850,48).Insert(34850,"Hier klicken, um den Namen zu aktivieren oder zu deaktivieren.");
            s=s.Remove(11206,38).Insert(11206,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(11149,38).Insert(11149,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(11092,38).Insert(11092,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(11035,38).Insert(11035,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(10978,38).Insert(10978,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(10921,38).Insert(10921,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(10864,38).Insert(10864,"Hier klicken, um diese Farbe zu spielen.");
            s=s.Remove(10807,38).Insert(10807,"Hier klicken, um diese Farbe zu spielen.");
            basis[key]=code.GetBytes(s);
            Check(SHA(basis[key])=="c0fbf748d715045dea88efef8144fb30c179c669d065bd053e4851910afe0143",key);
        }
        for(int i=0;i<Int(b,8);i++) {
            int k=92+32*i;
            var id=Encoding.ASCII.GetString(b,k,16).Split('\0')[0];
            entries.Add(new Entry{name=id,type=Int(b,k+24),bytes=basis[id.ToLowerInvariant()]});
        }
        }
        var rows=File.ReadAllLines(path).Select(line=>line.Split('\t')).ToArray();
        int ix=0, maps=0, texts=0, camps=0;
        while(ix<rows.Length) {
            var head=rows[ix++];string name=head[1];
            byte[] data=src[name];
            Check(head[0]=="C"&&SHA(data)==head[3],"Unerwartete Kampagne "+name);
            var members=head[2].Split(',').Select(x=>int.Parse(x)).ToArray();
            var parts=new List<byte[]>(); var slots=new Dictionary<int,int>();
            int pos=0;
            for(int j=0;j<members.Length;j++) {
                var part=rows[ix++];
                byte[] original=Read(new GZipStream(new MemoryStream(data,pos,members[j]),CompressionMode.Decompress));
                pos+=members[j];
                Check(part[0]=="P"&&int.Parse(part[1])==j&&SHA(original)==part[2],name);
                using(var m=new MemoryStream()) using(var w=new BinaryWriter(m)) {
                    int off=0;
                    while(ix<rows.Length&&(rows[ix][0]=="T"||rows[ix][0]=="M")) {
                        var f=rows[ix++]; int at=int.Parse(f[1]), val=int.Parse(f[2]);
                        w.Write(original,off,at-off);off=at+4;
                        if(f[0]=="M") {
                            Check(j==0&&Int(original,at)==members[val],"Verweis auf falsche Karte");
                            slots.Add(val,(int)m.Position);w.Write(0);
                        } else {
                            Check(Int(original,at)==val,"Textlänge");off+=val;
                            var bytes=code.GetBytes(Decode(f[3]));
                            w.Write(bytes.Length);w.Write(bytes);texts++;
                        }
                    }
                    w.Write(original,off,original.Length-off);
                    var final=m.ToArray();
                    Check(SHA(final)==part[3],"Abweichender Inhalt in "+name);
                    if(j==0)parts.Add(final);
                    else {
                        byte[] packed=Pack(final);
                        BitConverter.GetBytes(packed.Length).CopyTo(parts[0],slots[j]);
                        parts.Add(packed); maps++;
                    }
                }
            }
            Check(pos==data.Length&&slots.Count==parts.Count-1,name);
            parts[0]=Pack(parts[0]);
            using(var m=new MemoryStream()) {
                foreach(var a in parts)m.Write(a,0,a.Length);
                int type=0;string fileName=null;
                var lng=File.ReadAllBytes(FileAt(MainLod));
                for(int k=92;k<92+32*Int(lng,8);k+=32)
                    if(Encoding.ASCII.GetString(lng,k,16).Split('\0')[0].ToLowerInvariant()==name) { type=Int(lng,k+24); fileName=Encoding.ASCII.GetString(lng,k,16).Split('\0')[0]; }
                entries.Add(new Entry{name=fileName,type=type,bytes=m.ToArray()});
            }
            camps++;
        }
        Check(camps==5&&maps==26&&texts==2275,"Kampagnen unvollständig.");
        result.Add(Patch,Lod(entries.OrderBy(x=>x.name,StringComparer.OrdinalIgnoreCase).ToList()));
    }
}

}
