using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly:System.Reflection.AssemblyVersion("0.3.0.0")]
[assembly:System.Reflection.AssemblyCompany("smehk")]
[assembly:System.Reflection.AssemblyProduct("IconTools")]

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
    string pendingEdit;
    System.Threading.CancellationTokenSource search;
    string ChooseFolder(){
        using(var picker=new FolderBrowserDialog()){
            picker.ShowNewFolderButton=false;
            picker.Description=T("Choose a local folder","Choisis un dossier local","Elige una carpeta local");
            return picker.ShowDialog(this)==DialogResult.OK?picker.SelectedPath:null;
        }
    }
    void Search(string folder,bool loadEdit){
        FolderIcon.Validate(folder);
        target=folder;
        if(search!=null)search.Cancel();
        search=new System.Threading.CancellationTokenSource();
        var token=search.Token;
        string edit="",image="";
        try{image=FolderIcon.Read(folder,out edit);}
        catch(IOException){}catch(UnauthorizedAccessException){}
        Reply("selected\n"+folder+"\n"+(loadEdit?image:"")+"\n"+(loadEdit?edit:""));
        Action<string> send=delegate(string value){
            if(token.IsCancellationRequested || !IsHandleCreated)return;
            try{BeginInvoke(new Action(()=>{
                if(!token.IsCancellationRequested && !IsDisposed)Reply(value);
            }));}catch(InvalidOperationException){}
        };
        var thread=new System.Threading.Thread(new System.Threading.ThreadStart(delegate{
            try{FolderSearch.Run(folder,token,Preview,send);}
            catch(Exception){send("partial");}
        }));
        thread.IsBackground=true;
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.Start();
    }
    protected override void OnFormClosed(FormClosedEventArgs e){
        if(search!=null)search.Cancel();
        base.OnFormClosed(e);
    }
    string pending;
    byte[] pendingIcon;
    void Reply(string message){view.CoreWebView2.PostWebMessageAsString(message);}
    void HandleRequest(string msg){
        try{
            if(msg=="close"){Close();return;}
            if(msg=="minimize"){WindowState=FormWindowState.Minimized;return;}
            if(msg=="drag"){ReleaseCapture();SendMessage(Handle,0xA1,(IntPtr)2,IntPtr.Zero);return;}
            if(msg=="cancel"){pending=null;pendingIcon=null;pendingEdit=null;return;}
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
                FolderIcon.Change(pending,pendingIcon,pendingEdit);
                pending=null;pendingIcon=null;pendingEdit=null;Reply("done");return;
            }
            if(msg=="scan"){
                if(target!=null)Search(target,true);
                return;
            }
            if(msg=="pick"){
                string selected=ChooseFolder();
                if(selected!=null)Search(selected,true);
                return;
            }
            if(msg=="rescan"){
                if(target!=null)Search(target,false);
                return;
            }
            bool restore=msg=="restore";
            if(!restore&&!msg.StartsWith("folder:"))return;
            string folder=target;
            if(folder==null){
                folder=ChooseFolder();
                if(folder==null)return;
                Search(folder,false);
            }
            FolderIcon.Validate(folder);
            string[] parts=msg.Split('\n');
            pendingIcon=restore?null:Convert.FromBase64String(parts[0].Substring(7));
            pendingEdit=parts.Length==2?parts[1]:null;
            string before="",unused;
            try{before=FolderIcon.Read(folder,out unused);}
            catch(IOException ex){if(ex.Message!="conflict")throw;}
            if(before=="")before=Preview(folder);
            pending=folder;
            Reply((restore?"restore":"preview")+"\n"+folder+"\n"+before+"\n"+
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
