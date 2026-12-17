using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly:System.Reflection.AssemblyVersion("0.2.1.0")]
[assembly:System.Reflection.AssemblyCompany("smehk")]
[assembly:System.Reflection.AssemblyProduct("IconTools")]

static class FolderIcon {
    const string Prefix = "[.ShellClassInfo]\r\nIconResource=";
    const string Name = ".icontools.ico";
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)]
    static extern void SHChangeNotify(uint evt,uint flags,string path,IntPtr other);
    static string Contents(bool readOnly){
        return Prefix+Name+",0\r\n[IconTools]\r\nReadOnly="+(readOnly?"1":"0")+"\r\n";
    }
    static void Write(string file,byte[] data){
        using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            try{stream.Write(data,0,data.Length);stream.Flush();}
            catch{stream.Close();File.Delete(file);throw;}
        }
        File.SetAttributes(file,FileAttributes.Hidden|FileAttributes.System);
    }
    public static void Change(string folder,byte[] icon){
        string path=Path.GetFullPath(folder);
        var flags=File.GetAttributes(path);
        if((flags&FileAttributes.ReparsePoint)!=0 || path.Length<=Path.GetPathRoot(path).Length || path.StartsWith(@"\\"))
            throw new IOException("invalid");
        string ini=Path.Combine(path,"desktop.ini"),ico=Path.Combine(path,Name);
        bool ro=(flags&FileAttributes.ReadOnly)!=0;
        bool existing=File.Exists(ini);
        if(existing || File.Exists(ico)){
            foreach(string file in new[]{ini,ico}){
                if(!File.Exists(file) || (File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)
                    throw new IOException("conflict");
            }
            if(new FileInfo(ini).Length>512)throw new IOException("conflict");
            string current=File.ReadAllText(ini);
            ro=current==Contents(true);
            if(current!=Contents(ro))throw new IOException("conflict");
        }
        if(icon==null){
            if(!existing)throw new IOException("missing");
            File.Delete(ini);File.Delete(ico);
            if(!ro)File.SetAttributes(path,flags&~FileAttributes.ReadOnly);
        }else{
            if(icon.Length<166 || icon.Length>2000000 || BitConverter.ToUInt32(icon,0)!=65536 || BitConverter.ToUInt16(icon,4)!=10)
                throw new InvalidDataException();
            if(existing){
                string temp=ico+"."+Guid.NewGuid().ToString("N");
                Write(temp,icon);
                try{File.Replace(temp,ico,null);}finally{if(File.Exists(temp))File.Delete(temp);}
            }else{
                Write(ico,icon);
                try{
                    string text=Contents(ro);
                    Write(ini,Encoding.Unicode.GetBytes("\uFEFF"+text));
                    try{File.SetAttributes(path,flags|FileAttributes.ReadOnly);}
                    catch{File.Delete(ini);throw;}
                }catch{File.Delete(ico);throw;}
            }
        }
        SHChangeNotify(0x2000,0x0005,path,IntPtr.Zero);
        SHChangeNotify(0x1000,0x0005,Path.GetDirectoryName(path),IntPtr.Zero);
    }
}

class IconTools : Form {
    readonly WebView2 view=new WebView2();
    const string Settings=@"HKEY_CURRENT_USER\Software\IconTools";
    string language, target;
    string T(string en,string fr,string es){return language=="fr"?fr:language=="es"?es:en;}
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main(string[] args){
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.Run(new IconTools(args));
    }
    IconTools(string[] args){
        language=Registry.GetValue(Settings,"Language","en") as string;
        if(language!="fr" && language!="es")language="en";
        if(args.Length==1)target=Path.GetFullPath(args[0]);
        Text="IconTools";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        var area=Screen.FromPoint(Cursor.Position).WorkingArea;
        FormBorderStyle=FormBorderStyle.None;
        double scale;
        using(var graphics=Graphics.FromHwnd(IntPtr.Zero))scale=graphics.DpiX/96.0;
        ClientSize=new Size(Math.Min((int)(904*scale),area.Width-20),Math.Min((int)(726*scale),area.Height-20));
        MinimumSize=new Size(500,420);
        BackColor=Color.FromArgb(16,19,26);
        view.DefaultBackgroundColor=BackColor;
        view.Dock=DockStyle.Fill;
        Controls.Add(view);
        Shown+=LoadEditor;
    }
    async void LoadEditor(object sender,EventArgs e){
        try{
            string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"IconTools","WebView");
            var env=await CoreWebView2Environment.CreateAsync(null,data);
            await view.EnsureCoreWebView2Async(env);
            var core=view.CoreWebView2;
            string page=new Uri(Path.Combine(Application.StartupPath,"index.html")).AbsoluteUri+"?lang="+language;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.IsZoomControlEnabled=false;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.NavigationStarting+=(s,a)=>{a.Cancel=a.Uri!=page;};
            core.NewWindowRequested+=(s,a)=>{a.Handled=true;};
            core.WebMessageReceived+=(s,a)=>{
                if(a.Source!=page)return;
                string msg=a.TryGetWebMessageAsString();
                BeginInvoke(new Action(()=>HandleRequest(msg)));
            };
            core.DownloadStarting+=(s,a)=>{
                a.Handled=true;
                var defer=a.GetDeferral();
                BeginInvoke(new Action(()=>{
                    try{
                        string name=Path.GetFileName(a.ResultFilePath);
                        using(var save=new SaveFileDialog{FileName=name,Filter="IconTools|*"+Path.GetExtension(name),OverwritePrompt=true}){
                            if(save.ShowDialog(this)==DialogResult.OK)a.ResultFilePath=save.FileName;
                            else a.Cancel=true;
                        }
                    }finally{defer.Complete();}
                }));
            };
            core.Navigate(page);
        }catch{
            MessageBox.Show(this,T("Cannot open IconTools. Check Microsoft Edge WebView2 Runtime.","Ouverture impossible. Vérifie Microsoft Edge WebView2 Runtime.","No se pudo abrir IconTools. Comprueba Microsoft Edge WebView2 Runtime."));
            Close();
        }
    }
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr window,int msg,IntPtr w,IntPtr l);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
    [ComImport,Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ImageFactory {
        void GetImage(Size size,uint flags,out IntPtr bitmap);
    }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode,PreserveSig=false)]
    static extern void SHCreateItemFromParsingName(string path,IntPtr context,ref Guid id,out ImageFactory factory);
    static string Preview(string path){
        ImageFactory factory=null;
        IntPtr bitmap=IntPtr.Zero;
        try{
            var id=typeof(ImageFactory).GUID;
            SHCreateItemFromParsingName(path,IntPtr.Zero,ref id,out factory);
            factory.GetImage(new Size(256,256),4,out bitmap);
            using(var source=Image.FromHbitmap(bitmap))
            using(var output=new MemoryStream()){
                var area=new Rectangle(0,0,source.Width,source.Height);
                var bits=source.LockBits(area,System.Drawing.Imaging.ImageLockMode.ReadOnly,source.PixelFormat);
                try{
                    if(Image.GetPixelFormatSize(source.PixelFormat)!=32)return "";
                    using(var image=new Bitmap(source.Width,source.Height,bits.Stride,System.Drawing.Imaging.PixelFormat.Format32bppPArgb,bits.Scan0))
                        image.Save(output,System.Drawing.Imaging.ImageFormat.Png);
                }finally{source.UnlockBits(bits);}
                return "data:image/png;base64,"+Convert.ToBase64String(output.ToArray());
            }
        }catch{return "";}
        finally{if(bitmap!=IntPtr.Zero)DeleteObject(bitmap);if(factory!=null)Marshal.ReleaseComObject(factory);}
    }
    string pending;
    byte[] pendingIcon;
    void Reply(string message){view.CoreWebView2.PostWebMessageAsString(message);}
    void HandleRequest(string msg){
        try{
            if(msg=="close"){Close();return;}
            if(msg=="minimize"){WindowState=FormWindowState.Minimized;return;}
            if(msg=="drag"){ReleaseCapture();SendMessage(Handle,0xA1,(IntPtr)2,IntPtr.Zero);return;}
            if(msg=="cancel"){pending=null;pendingIcon=null;return;}
            if(msg=="protection"){
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("windowsdefender://ransomwareprotection"){UseShellExecute=true});
                return;
            }
            if(msg=="language:en"||msg=="language:fr"||msg=="language:es"){
                language=msg.Substring(9);
                Registry.SetValue(Settings,"Language",language);return;
            }
            if(msg=="confirm"){
                if(pending==null)return;
                if(!Directory.Exists(pending)){Reply("invalid");return;}
                FolderIcon.Change(pending,pendingIcon);
                pending=null;pendingIcon=null;Reply("done");return;
            }
            bool restore=msg=="restore";
            if(!restore&&!msg.StartsWith("folder:"))return;
            string folder=target;
            if(folder==null){
                using(var picker=new FolderBrowserDialog()){
                    picker.ShowNewFolderButton=false;
                    picker.Description=T("Choose a local folder","Choisis un dossier local","Elige una carpeta local");
                    if(picker.ShowDialog(this)!=DialogResult.OK)return;
                    folder=picker.SelectedPath;
                }
            }
            pendingIcon=restore?null:Convert.FromBase64String(msg.Substring(7));
            pending=folder;
            Reply((restore?"restore":"preview")+"\n"+folder+"\n"+Preview(folder)+"\n"+
                (restore?Preview(Application.StartupPath):"")+"\n"+Application.ExecutablePath);
        }catch(UnauthorizedAccessException){Reply("protected");}
        catch(IOException ex){
            if(ex.Message=="conflict"||ex.Message=="missing"||ex.Message=="invalid")Reply(ex.Message);
            else{
                int code=ex.HResult&65535;
                Reply(code==5||code==2||code==3?"protected":"error");
            }
        }catch{Reply("error");}
    }
}
