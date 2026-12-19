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
