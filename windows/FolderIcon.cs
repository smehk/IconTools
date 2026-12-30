using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

static class FolderIcon {
    const string Legacy = ".icontools.ico";
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)]
    static extern void SHChangeNotify(uint evt,uint flags,string path,IntPtr other);
    static string Contents(string name,bool readOnly){
        return "[.ShellClassInfo]\r\nIconResource="+name+",0\r\n[IconTools]\r\nReadOnly="+(readOnly?"1":"0")+"\r\n";
    }
    public static FileAttributes Validate(string path){
        if(path.Length<=Path.GetPathRoot(path).Length || path.StartsWith(@"\\"))
            throw new IOException("invalid");
        var flags=File.GetAttributes(path);
        if((flags&FileAttributes.Directory)==0 || (flags&FileAttributes.ReparsePoint)!=0)
            throw new IOException("invalid");
        return flags;
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct Settings {
        public uint size,mask;
        public IntPtr view,web;
        public uint webLen;
        public IntPtr version,tip;
        public uint tipLen;
        public IntPtr clsid;
        public uint flags;
        public IntPtr icon;
        public uint length;
        public int index;
        public IntPtr logo;
        public uint logoLen;
    }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int SHGetSetFolderCustomSettings(ref Settings settings,string path,uint flags);
    // A notification alone leaves the old desktop.ini cached in long-lived Shell clients.
    static void Refresh(string path,string filename){
        var s=new Settings{size=(uint)Marshal.SizeOf(typeof(Settings)),mask=0x10,icon=Marshal.StringToHGlobalUni(filename),length=(uint)filename.Length+1};
        try{SHGetSetFolderCustomSettings(ref s,path,2);}
        catch(EntryPointNotFoundException){} // The INI is already published.
        finally{Marshal.FreeHGlobal(s.icon);}
    }
    static void Write(string file,byte[] data){
        using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            try{stream.Write(data,0,data.Length);stream.Flush();}
            catch{stream.Close();File.Delete(file);throw;}
        }
        try{File.SetAttributes(file,FileAttributes.Hidden|FileAttributes.System);}
        catch{File.Delete(file);throw;}
    }
    // Only touch a pair written by this app. Never follow paths supplied by an INI.
    static string Current(string path,ref bool ro){
        var ini=new FileInfo(Path.Combine(path,"desktop.ini"));
        if(!ini.Exists){
            if(File.Exists(Path.Combine(path,Legacy)))throw new IOException("conflict");
            return null;
        }
        if(ini.Length>1024 || (ini.Attributes&FileAttributes.ReparsePoint)!=0)
            throw new IOException("conflict");
        string content=File.ReadAllText(ini.FullName).Replace("\r\n","\n").TrimEnd('\n').Replace("\n","\r\n")+"\r\n";
        var match=Regex.Match(content,@"IconResource=(\.icontools(?:-[a-f0-9]{32})?\.ico),0");
        string name=match.Groups[1].Value;
        ro=content==Contents(name,true);
        if(!match.Success || (!ro && content!=Contents(name,false)))throw new IOException("conflict");
        var file=new FileInfo(Path.Combine(path,name));
        if(!file.Exists || (file.Attributes&FileAttributes.ReparsePoint)!=0 || file.Length>2000000)
            throw new IOException("conflict");
        return file.FullName;
    }
    static string CacheFile(string path){
        using(var sha=SHA256.Create()){
            string key=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(path.TrimEnd('\\').ToUpperInvariant()))).Replace("-","");
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"IconTools","Edits",key+".json");
        }
    }
    // One editable composition per folder, independent of the Windows icon.
    static void SaveEdit(string path,string name,string edit){
        try{
            var cache=CacheFile(path);
            if(name==null || String.IsNullOrEmpty(edit)){File.Delete(cache);return;}
            Directory.CreateDirectory(Path.GetDirectoryName(cache));
            File.WriteAllText(cache,name+"\n"+edit);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public static string Read(string path,out string edit){
        Validate(path);
        edit="";
        bool ro=false;
        string icon=Current(path,ref ro);
        if(icon==null)return "";
        byte[] data=File.ReadAllBytes(icon);
        if(data.Length<166 || BitConverter.ToUInt16(data,4)!=10)return "";
        // The last entry of IconTools ICO files is the original 256 px preview.
        int offset=BitConverter.ToInt32(data,162),size=BitConverter.ToInt32(data,158);
        if(offset<166 || size<8 || size>data.Length-offset || data[offset]!=137)return "";
        try{
            var cache=new FileInfo(CacheFile(path));
            if(cache.Exists && cache.Length<5000000){
                var text=File.ReadAllText(cache.FullName);
                string prefix=Path.GetFileName(icon)+"\n";
                if(text.StartsWith(prefix,StringComparison.Ordinal))edit=text.Substring(prefix.Length);
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        return "data:image/png;base64,"+Convert.ToBase64String(data,offset,size);
    }
    public static void Change(string folder,byte[] icon,string edit){
        string path=Path.GetFullPath(folder);
        var flags=Validate(path);
        string ini=Path.Combine(path,"desktop.ini");
        bool ro=(flags&FileAttributes.ReadOnly)!=0;
        string previous=Current(path,ref ro);
        if(icon==null){
            if(previous==null)throw new IOException("missing");
            File.Delete(ini);File.Delete(previous);
            if(!ro)File.SetAttributes(path,flags&~FileAttributes.ReadOnly);
            SaveEdit(path,null,null);
        }else{
            if(icon.Length<166 || icon.Length>2000000 || BitConverter.ToUInt32(icon,0)!=65536 || BitConverter.ToUInt16(icon,4)!=10)
                throw new InvalidDataException();
            // Explorer caches icon resources by file name. Publish a fresh name,
            // then switch the INI atomically before retiring the previous file.
            string name=".icontools-"+Guid.NewGuid().ToString("N")+".ico";
            string ico=Path.Combine(path,name);
            byte[] contents=Encoding.Unicode.GetBytes("\uFEFF"+Contents(name,ro));
            Write(ico,icon);
            try{
                File.SetAttributes(path,flags|FileAttributes.ReadOnly);
                if(previous==null)Write(ini,contents);
                else{
                    string temp=ico+".tmp";
                    Write(temp,contents);
                    try{File.Replace(temp,ini,null);}
                    catch{File.Delete(temp);throw;}
                }
            }catch{
                File.Delete(ico);
                if((flags&FileAttributes.ReadOnly)==0)File.SetAttributes(path,flags);
                throw;
            }
            Refresh(path,name);
            SaveEdit(path,name,edit);
            if(previous!=null){
                try{File.Delete(previous);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
        SHChangeNotify(0x2000,0x1005,ini,IntPtr.Zero);
        SHChangeNotify(0x800,0x1005,path,IntPtr.Zero);
        SHChangeNotify(0x2000,0x1005,path,IntPtr.Zero);
        SHChangeNotify(0x1000,0x0005,Path.GetDirectoryName(path),IntPtr.Zero);
    }
}
