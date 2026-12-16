using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly:System.Reflection.AssemblyVersion("0.2.0.0")]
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
            throw new IOException();
        string ini=Path.Combine(path,"desktop.ini"),ico=Path.Combine(path,Name);
        bool ro=(flags&FileAttributes.ReadOnly)!=0;
        bool existing=File.Exists(ini);
        if(existing || File.Exists(ico)){
            foreach(string file in new[]{ini,ico}){
                if(!File.Exists(file) || (File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)
                    throw new IOException();
            }
            if(new FileInfo(ini).Length>512)throw new IOException();
            string current=File.ReadAllText(ini);
            ro=current==Contents(true);
            if(current!=Contents(ro))throw new IOException();
        }
        if(icon==null){
            if(!existing)throw new IOException();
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
        if(args.Length==1 && Directory.Exists(args[0]))target=args[0];
        Text="IconTools";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        var area=Screen.FromPoint(Cursor.Position).WorkingArea;
        ClientSize=new Size(Math.Min(1010,area.Width-60),Math.Min(790,area.Height-80));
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
    void HandleRequest(string msg){
        try{
            if(msg=="language:en"||msg=="language:fr"||msg=="language:es"){
                language=msg.Substring(9);
                Registry.SetValue(Settings,"Language",language);return;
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
            string question=restore?T("Restore the original icon?","Restaurer l’icône d’origine ?","¿Restaurar el icono original?"):
                T("Apply the icon to this folder?","Appliquer l’icône à ce dossier ?","¿Aplicar el icono a esta carpeta?");
            if(MessageBox.Show(this,question+"\n\n"+folder,"IconTools",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            FolderIcon.Change(folder,restore?null:Convert.FromBase64String(msg.Substring(7)));
            MessageBox.Show(this,T("Icon updated. Refresh Explorer if needed.","Icône mise à jour. Actualise l’Explorateur si nécessaire.","Icono actualizado. Actualiza el Explorador si hace falta."),"IconTools");
        }catch{
            MessageBox.Show(this,T("Cannot modify this folder. Check permissions and existing desktop.ini settings.","Modification impossible. Vérifie les droits et le fichier desktop.ini existant.","No se pudo modificar la carpeta. Comprueba los permisos y el archivo desktop.ini."),"IconTools",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}
