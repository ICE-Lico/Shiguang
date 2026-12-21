using System;
using System.Windows;
using System.Windows.Threading;
using System.Reflection;
using System.IO;
using System.Windows.Interop;
using System.Windows.Controls;

public static class Smoke{
    static readonly BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object Value(object o,string field){return o.GetType().GetField(field,Any).GetValue(o);}
    // Exercise the installed code paths with a private data directory. Never
    // open the browser or touch the clipboard during verification.
    static void BackupRoundTrip(Window window,string folder){
        var widget=window.GetType();
        var state=Value(window,"state");
        var model=state.GetType();
        var items=(System.Collections.IList)Value(state,"Items");
        var row=Activator.CreateInstance(widget.Assembly.GetType("Shiguang.Entry"));
        row.GetType().GetField("Text").SetValue(row,"Local backup test");
        items.Add(row);
        widget.GetMethod("OpenTransfer",Any).Invoke(window,null);
        widget.GetMethod("ExportTransfer",Any).Invoke(window,new object[]{false});
        var file=(string)Value(window,"sharedFile");
        if(file==null||Path.GetDirectoryName(file)!=Path.Combine(folder,"Backups")||!File.Exists(file))
            throw new Exception("Local export not found");
        var packet=widget.Assembly.GetType("Shiguang.TransferData");
        var data=packet.GetMethod("Read").Invoke(null,new object[]{file});
        var remote=Activator.CreateInstance(model);
        model.GetMethod("LoadData").Invoke(remote,new[]{data});
        var edit=((System.Collections.IList)Value(remote,"Items"))[0];
        edit.GetType().GetField("Text").SetValue(edit,"Merged task");
        var merge=model.GetMethod("PreviewImport").Invoke(state,new[]{model.GetMethod("DataCopy").Invoke(remote,null)});
        widget.GetField("transfer",Any).SetValue(window,merge);
        var apply=widget.GetMethod("CommitTransfer",Any);
        apply.Invoke(window,new object[]{false});
        var backups=Directory.GetFiles(Path.GetDirectoryName(file),"BeforeMerge-*.json");
        var store=Value(window,"store");
        Func<string> onDisk=()=>{
            var copy=store.GetType().GetMethod("Load").Invoke(store,null);
            return (string)Value(((System.Collections.IList)Value(copy,"Items"))[0],"Text");
        };
        if(backups.Length!=1||onDisk()!="Merged task")throw new Exception("Backup or merge failed");
        var before=packet.GetMethod("Read").Invoke(null,new object[]{backups[0]});
        if((string)Value(((System.Collections.IList)Value(before,"Items"))[0],"Text")!="Local backup test")
            throw new Exception("Pre-merge contents are incorrect");
        apply.Invoke(window,new object[]{true});
        if(onDisk()!="Local backup test")throw new Exception("Undo failed on disk");
        Console.WriteLine("OK  EXE local export, pre-merge backup, merge and undo on disk");
    }
    [STAThread] public static int Main(string[] args){
        int result=1;
        var path=Path.GetFullPath(args[0]);
        var program=Assembly.LoadFrom(path).GetType("Shiguang.Program",true);
        string folder=Path.GetFullPath("build\\smoke\\"+Guid.NewGuid().ToString("N"));
        program.GetField("Dir",BindingFlags.Static|BindingFlags.Public).SetValue(null,folder);
        var name=program.GetField("InstanceName",BindingFlags.Static|BindingFlags.Public);
        if(name!=null)name.SetValue(null,@"Local\ShiguangSmoke."+Guid.NewGuid().ToString("N"));
        var dispatcher=Dispatcher.CurrentDispatcher;
        dispatcher.BeginInvoke(DispatcherPriority.Send,new Action(()=>{
            var window=Application.Current.MainWindow;
            window.Opacity=0; // Never flash a development build over the user's desktop.
            var stop=new DispatcherTimer();
            stop.Interval=TimeSpan.FromMilliseconds(1700);
            stop.Tick+=delegate{
                stop.Stop();
                try{
                    var hw=new WindowInteropHelper(window).Handle;
                    var icon=(System.Drawing.Icon)Value(window,"icon");
                    var tray=(System.Windows.Forms.NotifyIcon)Value(window,"tray");
                    var frame=(int)Value(window,"frame");
                    var time=((TextBlock)Value(window,"clock")).Text;
                    if(hw==IntPtr.Zero || !tray.Visible||icon.Width<1||frame<2||time.Length!=5)
                        throw new Exception("Initialization failed");
                    Console.WriteLine("OK  EXE startup, tray icon, dispatch and animation ("+frame+" frames)");
                    window.Hide();
                    if(window.IsVisible)throw new Exception("Hide failed");
                    window.Show();
                    if(!window.IsVisible)throw new Exception("Show failed");
                    Console.WriteLine("OK  hidden and restored");
                    BackupRoundTrip(window,folder);
                    result=0;
                }catch(Exception ex){Console.WriteLine(ex.ToString());result=1;}
                finally{window.Close();}
            };
            stop.Start();
        }));
        program.GetMethod("Main",BindingFlags.Static|BindingFlags.Public).Invoke(null,null);
        if(!File.Exists(Path.Combine(folder,"plans.json")))return 2;
        Console.WriteLine("OK  clean shutdown and local save");
        return result;
    }
}
