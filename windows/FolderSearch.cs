using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Text.RegularExpressions;

static class FolderSearch {
    static readonly Dictionary<string,string> Formats=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
        {".exe","app"},{".ico","x-icon"},{".png","png"},{".jpg","jpeg"},{".jpeg","jpeg"},
        {".webp","webp"},{".gif","gif"},{".bmp","bmp"},{".svg","svg+xml"}
    };
    static int Rank(FileInfo f,string root){
        string stem=Path.GetFileNameWithoutExtension(f.Name).ToLowerInvariant();
        string type=Formats[f.Extension];
        if(type=="app" && Regex.IsMatch(stem,"^(unins|uninstall|setup|update|crash|repair|helper)"))return 8;
        if(stem==root)return 0;
        if(type=="app")return 1;
        if(type=="x-icon")return 2;
        if(Regex.IsMatch(stem,"logo|icon|cover|avatar|brand|favicon|banner|folder"))return 3;
        return 4;
    }
    // Breadth first, bounded even when the selected directory contains a whole library.
    public static void Run(string path,CancellationToken cancel,Func<string,string> shell,Action<string> send){
        FolderIcon.Validate(path);
        var root=new DirectoryInfo(path);
        var dirs=new Queue<DirectoryInfo>();
        dirs.Enqueue(root);
        var candidates=new List<FileInfo>();
        var watch=Stopwatch.StartNew();
        int visited=0;
        bool partial=false;
        while(dirs.Count>0){
            if(cancel.IsCancellationRequested)return;
            if(visited>=50000 || watch.ElapsedMilliseconds>6000){partial=true;break;}
            var dir=dirs.Dequeue();
            try{
                if((dir.Attributes&FileAttributes.ReparsePoint)!=0)continue;
                foreach(var entry in dir.EnumerateFileSystemInfos()){
                    if(cancel.IsCancellationRequested)return;
                    if(++visited>=50000 || watch.ElapsedMilliseconds>6000){partial=true;break;}
                    if((entry.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Offline|FileAttributes.System))!=0)continue;
                    var child=entry as DirectoryInfo;
                    if(child!=null){
                        if(child.Name!=".git")dirs.Enqueue(child);
                        continue;
                    }
                    var file=entry as FileInfo;
                    if(file==null || !Formats.ContainsKey(file.Extension) || file.Name.StartsWith(".icontools",StringComparison.OrdinalIgnoreCase))continue;
                    if(file.Length>0)candidates.Add(file);
                }
            }catch(UnauthorizedAccessException){partial=true;}catch(IOException){partial=true;}
        }
        string rootName=root.Name.ToLowerInvariant();
        var seen=new HashSet<string>();
        int count=0,attempts=0;
        long budget=32*1024*1024;
        foreach(var file in candidates.OrderBy(f=>Rank(f,rootName)).ThenBy(f=>f.FullName.Length)){
            if(cancel.IsCancellationRequested)return;
            if(count>=32 || ++attempts>100){partial=true;break;}
            try{
                file.Refresh();
                if(!file.Exists || (file.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)continue;
                string type=Formats[file.Extension],uri;
                if(type=="app")uri=shell(file.FullName);
                else{
                    if(file.Length>8*1024*1024 || file.Length>budget){partial=true;continue;}
                    budget-=file.Length;
                    uri="data:image/"+type+";base64,"+Convert.ToBase64String(File.ReadAllBytes(file.FullName));
                }
                if(String.IsNullOrEmpty(uri) || !seen.Add(uri))continue;
                send("candidate\n"+file.FullName.Substring(root.FullName.TrimEnd('\\').Length+1)+"\n"+uri);
                count++;
            }catch(IOException){partial=true;}catch(UnauthorizedAccessException){partial=true;}
        }
        send(partial?"partial":"complete");
    }
}