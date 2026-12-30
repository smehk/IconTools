// Run from an isolated copy of dist/app with the fixtures prepared by run.ps1.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

class FolderRegression {
    static WebView2 view;
    static string folder;
    static Type host;
    static Task<string> JS(string expression){return view.ExecuteScriptAsync(expression);}
    static async Task Wait(string check){
        for(int i=0;i<120;i++){
            if(view.CoreWebView2!=null && await JS("!!("+check+")")=="true")return;
            await Task.Delay(80);
        }
        throw new Exception(check);
    }
    static string Shell(){
        return (string)host.GetMethod("Preview",BindingFlags.NonPublic|BindingFlags.Static)
            .Invoke(null,new object[]{folder});
    }
    static async Task Apply(string button,string result){
        await JS("$('"+button+"').click()");
        await Wait("$('confirmFolder').open");
        await JS("$('confirmWrite').click()");
        await Wait("$('folderStatus').className==='"+result+"'");
        await JS("$('returnEditor').click()");
        await Task.Delay(250);
    }
    static void Check(bool state,string message){if(!state)throw new Exception(message);}
    static async Task Verify(){
        const string ready="document.querySelector('#logos button[title$=svg]')";
        await Wait(ready);
        await Wait("document.querySelector('#logos button[title$=exe]') && document.querySelector('#logos button[title$=png]')");
        await Wait("draft.alone && draft.size===100");
        await JS("$('logos').querySelector('button[title$=exe]').click();$('palette').children[3].click();$('slider').value=58;$('slider').dispatchEvent(new Event('input'))");
        await Apply("next","done");
        string first=Shell();
        Check(first.Length>0,"Shell returned no icon");
        await JS("setTimeout(()=>location.reload(),10)");
        await Task.Delay(450);
        await Wait(ready);
        await Wait("draft.size===58 && draft.color==='#b384ff' && draft.img && !draft.alone");
        await JS("$('logos').querySelector('button[title$=svg]').click();$('palette').children[4].click()");
        await Apply("next","done");
        string second=Shell();
        Check(second!=first,"Stale application icon");
        await JS("$('palette').children[2].click()");
        await Apply("next","done");
        string third=Shell();
        Check(third!=second && third!=first,"Stale folder color");
        Check(Directory.GetFiles(folder,"*.ico").Length==1,"Unexpected extra icon");
        await Apply("undoFolder","done");
        Check(Directory.GetFiles(folder,"*.ico").Length==0,"Restore failed");
        var ini=Path.Combine(folder,"desktop.ini");
        File.WriteAllText(ini,"keep");
        await Apply("next","conflict");
        Check(File.ReadAllText(ini)=="keep","Foreign INI changed");
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        folder=Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory,Guid.NewGuid().ToString("N"))).FullName;
        var nested=Directory.CreateDirectory(Path.Combine(folder,@"apps\bin")).FullName;
        File.Copy("IconTools.exe",Path.Combine(nested,"App.exe"));
        File.Copy("music.svg",Path.Combine(nested,"music.svg"));
        File.Copy("logo.png",Path.Combine(folder,"logo.png"));
        File.Copy("original.ico",Path.Combine(folder,".icontools.ico"));
        File.WriteAllText(Path.Combine(folder,"desktop.ini"),"[.ShellClassInfo]\r\nIconResource=.icontools.ico,0\r\n[IconTools]\r\nReadOnly=0\r\n",Encoding.Unicode);
        host=Assembly.LoadFrom("IconTools.exe").GetType("IconTools");
        var form=(Form)Activator.CreateInstance(host,BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{new string[]{folder}},null);
        form.ShowInTaskbar=false;form.Opacity=0;
        form.Shown+=async delegate{
            try{view=(WebView2)form.Controls[0];await Verify();Console.WriteLine("PASS");}
            catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
            form.Close();
        };
        Application.Run(form);
    }
}