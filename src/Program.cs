using System;
using System.IO;
using System.Threading;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms=System.Windows.Forms;

[assembly:AssemblyTitle("拾光计划 · Shiguang")]
[assembly:AssemblyProduct("拾光计划 · Shiguang")]
[assembly:AssemblyDescription("桌面日历与四象限计划 · Desktop calendar and planner")]
[assembly:AssemblyVersion("1.7.0.0")]
[assembly:AssemblyFileVersion("1.7.0.0")]
namespace Shiguang
{
    static class Program
    {
        public static bool English=State.SystemLanguage==2;
        public static string Title {get{return English?"Shiguang":"拾光计划";}}
        public static string InstanceName=@"Local\ShiguangPlanner.Open.90AA43B5";
        public static string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ShiguangPlanner");
        static void Error(Exception ex){
            try{Directory.CreateDirectory(Dir); File.AppendAllText(Path.Combine(Dir,"error.log"),DateTime.Now+"  "+ex+Environment.NewLine);}catch{}
            MessageBox.Show((English?"Please reopen Shiguang. Your saved data is still available.\n\n":"启动或运行遇到问题，请重新打开拾光计划。\n已保存的数据会保留。\n\n")+ex.Message,Title,MessageBoxButton.OK,MessageBoxImage.Error);
        }
        [STAThread] public static void Main(){
            try{
                bool first;
                using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,InstanceName,out first)){
                    if(!first){signal.Set();return;}
                    var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};
                    var store=new LocalStore(Dir);
                    var widget=new Widget(store.Load(),store);
                    var waiter=ThreadPool.RegisterWaitForSingleObject(signal,(obj,timeout)=>{
                        if(!app.Dispatcher.HasShutdownStarted) app.Dispatcher.BeginInvoke(new Action(widget.Reveal));
                    },null,-1,false);
                    try{app.Run(widget);}finally{waiter.Unregister(null);widget.DisposeTray();}
                }
            }catch(Exception ex){Error(ex);}
        }
    }

    static class Native
    {
        const int GWL_EXSTYLE=-20, TRANSPARENT=0x20, TOOL=0x80, NOACTIVATE=0x08000000;
        [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr hwnd,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hwnd,int index,int style);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr insert,int x,int y,int cx,int cy,uint flags);
        internal static IntPtr Handle(Window w){return new WindowInteropHelper(w).Handle;}
        public static void Mode(Window w,bool locked,bool key=false){
            IntPtr h=Handle(w);
            if(h==IntPtr.Zero)return;
            int style=GetWindowLong(h,GWL_EXSTYLE) | TOOL;
            style=locked?style|TRANSPARENT:style&~TRANSPARENT;
            style=locked||key?style|NOACTIVATE:style&~NOACTIVATE;
            SetWindowLong(h,GWL_EXSTYLE,style);
            SetWindowPos(h,IntPtr.Zero,0,0,0,0,0x37);
        }
        public static Rect Work(double x,double y){
            var src=PresentationSource.FromVisual(Application.Current.MainWindow);
            Matrix m=src==null?Matrix.Identity:src.CompositionTarget.TransformToDevice;
            var screen=Forms.Screen.FromPoint(new System.Drawing.Point((int)(x*m.M11),(int)(y*m.M22)));
            var r=screen.WorkingArea;return new Rect(r.X/m.M11,r.Y/m.M22,r.Width/m.M11,r.Height/m.M22);
        }
    }

    partial class Widget:Window
    {
        const double W=352,H=526, Pad=12, Head=124, Foot=474;
        readonly State state;
        readonly LocalStore store;
        readonly Canvas root=new Canvas{Width=W+Pad*2,Height=H+Pad*2};
        readonly Canvas surface=new Canvas{Width=W,Height=H,Clip=new RectangleGeometry(new Rect(0,0,W,H),16,16)};
        readonly DispatcherTimer tick=new DispatcherTimer(DispatcherPriority.Background);
        Forms.NotifyIcon tray;
        System.Drawing.Icon icon;
        Window key;
        double scale=1;
        bool ready,savingError,closing;
        static readonly double[] factors={0.86,1,1.16};
        const string AutoPath=@"Software\Microsoft\Windows\CurrentVersion\Run";
        static bool Auto{
            get{try{using(var key=Registry.CurrentUser.OpenSubKey(AutoPath)) return key!=null && key.GetValue("ShiguangPlanner")!=null;}catch{return false;}}
            set{using(var key=Registry.CurrentUser.CreateSubKey(AutoPath)){
                if(value)key.SetValue("ShiguangPlanner","\""+Assembly.GetExecutingAssembly().Location+"\"");
                else key.DeleteValue("ShiguangPlanner",false);
            }}
        }
        public Widget(State data,LocalStore disk)
        {
            store=disk;state=data;MigrateBoard(data);state.InitTracking(store?.Folder);
            ApplyLanguage(); WindowStyle=WindowStyle.None;
            AllowsTransparency=true; Background=Brushes.Transparent;
            ResizeMode=ResizeMode.NoResize; ShowInTaskbar=false; ShowActivated=false;
            Topmost=data.Always; WindowStartupLocation=WindowStartupLocation.Manual;
            Foreground=Brushes.Black;
            TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(this,TextRenderingMode.Grayscale);
            Content=new Viewbox{Child=root,Stretch=Stretch.Fill};
            PreviewKeyDown+=Keys;
            SourceInitialized+=(s,e)=>{
                Native.Mode(this,state.Locked);
                if(!InTest){CreateTray();SystemEvents.DisplaySettingsChanged+=DisplayChange;SystemEvents.PowerModeChanged+=PowerChanged;RegisterQuick();}
            };
            Loaded+=(s,e)=>{
                ready=true;
                if(!InTest)Resize(false);
                RefreshTime();
                if(!InTest)tick.Start();
                SyncKey();
            };
            IsVisibleChanged+=(s,e)=>{
                if(!ready||closing)return;
                tick.Interval=TimeSpan.FromMilliseconds(IsVisible?166.67:1000);
                SyncKey();
            };
            LocationChanged+=(s,e)=>{if(ready && key!=null && key.IsVisible)PositionKey();};
            Closing+=(s,e)=>{
                closing=true;tick.Stop();StopRoll();
                if(state.Timer.Watch)state.Timer.Pause(Now);
                if(!InTest){DisposeQuick();SystemEvents.DisplaySettingsChanged-=DisplayChange;SystemEvents.PowerModeChanged-=PowerChanged;}
                if(key!=null)key.Close();
                Save();DisposeTray();
            };
            tick.Interval=TimeSpan.FromMilliseconds(166.67);
            tick.Tick+=(s,e)=>RefreshTime();
            night=Time.Night(Now);fujiPhase=FujiTime(Now);alert=state.Ringing(Now).Count>0;
            scale=factors[data.Size]; SetCanvasHeight(data.Mini);
            Width=(W+2*Pad)*scale;Height=root.Height*scale;
            var work=SystemParameters.WorkArea;
            Left=data.Positioned?data.Left:work.Right-Width-12;
            Top=data.Positioned?data.Top:work.Top+18;
            Build();
        }
        void DisplayChange(object sender,EventArgs e){Dispatcher.BeginInvoke(new Action(()=>{if(!closing) Resize(false);}));}
        void Resize(bool anchor){
            double old=Width;
            var work=Native.Work(Left+Width/2,Top+Height/2);
            scale=Math.Min(factors[state.Size], Math.Min(work.Width/(W+Pad*2),work.Height/root.Height));
            Width=(W+2*Pad)*scale; Height=root.Height*scale;
            if(anchor && Left+old*.5>work.X+work.Width*.5) Left+=old-Width;
            Left=Math.Max(work.Left,Math.Min(Left,work.Right-Width));
            Top=Math.Max(work.Top,Math.Min(Top,work.Bottom-Height));
            if(ready) {UpdateLayout();SyncKey();}
        }
        void MoveWindow(){
            if(state.Locked || InTest) return;
            try{DragMove();}catch(InvalidOperationException){}
            Resize(false);Save();
        }
        void Save(){
            if(store==null)return;
            if(ready && WindowState==WindowState.Normal){
                state.Left=Left;state.Top=Top;state.Positioned=true;
            }
            try{state.TrackChanges();store.Save(state);savingError=false;}
            catch(Exception ex){
                if(savingError)return;
                savingError=true;
                MessageBox.Show(L("暂时无法保存。请检查可用空间和文件夹权限。\n","Could not save. Check disk space and folder permissions.\n")+ex.Message,Title);
            }
        }
        void CreateTray(){
            icon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            tray=new Forms.NotifyIcon{Text=Title,Icon=icon};
            var menu=new Forms.ContextMenuStrip();
            var open=menu.Items.Add("",null,(s,e)=>Reveal());
            var quick=menu.Items.Add("",null,(s,e)=>ShowQuick());
            var mini=menu.Items.Add("",null,(s,e)=>{Reveal();ToggleMini();});
            var lockItem=menu.Items.Add("",null,(s,e)=>{if(!IsVisible)Show();Lock(!state.Locked);});
            var pinItem=menu.Items.Add("",null,(s,e)=>Pin());
            var hide=menu.Items.Add("",null,(s,e)=>{if(IsVisible)Hide();else Reveal();});
            menu.Items.Add(new Forms.ToolStripSeparator());
            var exit=menu.Items.Add("",null,(s,e)=>Close());
            menu.Opening+=(s,e)=>{
                open.Text=L("打开拾光计划","Open Shiguang");
                quick.Text=L("快速记录","Quick add");
                mini.Text=state.Mini?L("展开计划","Show planner"):L("迷你时钟","Mini clock");
                mini.Enabled=editor==null&&panel=="";
                exit.Text=L("退出","Quit");
                lockItem.Text=state.Locked?L("解锁编辑","Unlock"):L("锁定并穿透","Lock and click through");
                lockItem.Enabled=editor==null;
                pinItem.Text=PinTip;
                hide.Text=IsVisible?L("隐藏到托盘","Hide to tray"):L("显示窗口","Show window");
            };
            tray.ContextMenuStrip=menu;
            tray.MouseClick+=(s,e)=>{if(e.Button==Forms.MouseButtons.Left)Reveal();};
            tray.BalloonTipClicked+=(s,e)=>Reveal();
            tray.Visible=true;
        }
        public void DisposeTray(){
            if(tray==null)return;
            tray.Visible=false;tray.ContextMenuStrip.Dispose();tray.Dispose();tray=null;
            if(icon!=null)icon.Dispose();
        }
        public void Reveal(){
            if(closing)return;
            if(!IsVisible)Show();
            if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
            if(state.Locked)Lock(false);
            Resize(false);Activate();
        }
        void Pin(){
            state.Always=!state.Always;Topmost=state.Always;
            if(key!=null)key.Topmost=Topmost;
            if(editor==null) Build();
            Save();
        }
        void Lock(bool locked){
            if(editor!=null)return;
            state.Locked=locked; panel="";
            Native.Mode(this,locked);
            Build();SyncKey();Save();
            if(!locked)Activate();
        }
        void PositionKey(){
            double x=Pad+W-76,y=Pad+9;
            key.Width=30*scale;key.Height=30*scale;
            key.Left=Left+x*scale; key.Top=Top+y*scale;
        }
        void SyncKey(){
            if(!ready || closing)return;
            if(!state.Locked || !IsVisible){if(key!=null)key.Hide();return;}
            if(key==null){
                key=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,
                    Background=Brushes.Transparent,AllowsTransparency=true,ShowActivated=false,Owner=this,WindowStartupLocation=WindowStartupLocation.Manual};
                key.SourceInitialized+=(s,e)=>Native.Mode(key,false,true);
            }
            key.Topmost=Topmost;
            var c=new Canvas{Width=30,Height=30};
            IconButton(c,0,0,30,30,"lock",White,L("解锁编辑","Unlock"),()=>Lock(false),Accent,15);
            key.Content=new Viewbox{Child=c};
            PositionKey();
            if(!key.IsVisible)key.Show();
        }
    }
}
