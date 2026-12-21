using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Shiguang
{
    partial class State
    {
        [DataMember(EmitDefaultValue=false)] public bool QuickDisabled;
        // Low byte is a virtual key, the next byte the Win32 modifiers. Zero uses the default.
        [DataMember(EmitDefaultValue=false)] public int QuickShortcut;
    }

    partial class Widget
    {
        [DllImport("user32.dll",SetLastError=true)]
        static extern bool RegisterHotKey(IntPtr handle,int id,uint modifiers,uint vk);
        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr handle,int id);
        const int DefaultQuick=0x351; // Ctrl+Alt+Q
        int quickId;
        HwndSource quickSource;
        bool hotkeyConflict;
        static bool SupportedQuick(int code){
            int mods=code>>8, key=code&255;
            return (mods==3||mods==5||mods==6||mods==7)&&
                ((key>=65&&key<=90)||(key>=48&&key<=57)||(key>=112&&key<=122));
        }
        int QuickCode {get{return SupportedQuick(state.QuickShortcut)?state.QuickShortcut:DefaultQuick;}}
        string QuickName {
            get{
                int code=QuickCode,k=code&255;
                return ((code&512)!=0?"Ctrl + ":"")+((code&256)!=0?"Alt + ":"")+((code&1024)!=0?"Shift + ":"")+
                    (k>=112?"F"+(k-111):((char)k).ToString());
            }
        }
        string QuickConflict {get{return L("快捷键已被占用，请换一组。","Shortcut unavailable. Try another.");}}
        void RegisterQuick(){
            // Verification hosts never take a system shortcut.
            if(InTest||Assembly.GetEntryAssembly()!=typeof(Widget).Assembly)return;
            quickSource=HwndSource.FromHwnd(Native.Handle(this));
            quickSource.AddHook(QuickMessage);
            hotkeyConflict=!state.QuickDisabled&&!BindQuick(QuickCode);
            if(hotkeyConflict&&tray!=null)
                tray.ShowBalloonTip(4500,Title+" · "+QuickName,QuickConflict,System.Windows.Forms.ToolTipIcon.Info);
        }
        IntPtr QuickMessage(IntPtr hwnd,int msg,IntPtr id,IntPtr param,ref bool handled){
            if(msg==0x312&&quickId!=0&&id==new IntPtr(quickId)){
                handled=true;
                Dispatcher.BeginInvoke(new Action(ShowQuick));
            }
            return IntPtr.Zero;
        }
        bool BindQuick(int code){
            if(quickSource==null)return true;
            if(quickId!=0&&code==QuickCode)return true;
            // Acquire the replacement before releasing the old key.
            int next=quickId==0x5351?0x5352:0x5351;
            if(code!=0&&!RegisterHotKey(quickSource.Handle,next,(uint)(code>>8)|0x4000,(uint)(code&255)))return false;
            if(quickId!=0)UnregisterHotKey(quickSource.Handle,quickId);
            quickId=code==0?0:next;
            return true;
        }
        void DisposeQuick(){
            if(quickSource!=null){
                BindQuick(0);quickSource.RemoveHook(QuickMessage);quickSource=null;
            }
            if(quickWindow!=null)quickWindow.Close();
        }
        void OpenHotkeySettings(){Panel("hotkey");}
        void HotkeySettings(){
            var c=Sheet(L("快速记录","Quick add"),338,false,()=>Panel("settings"));
            Toggle(c,45,L("启用全局快捷键","Global shortcut"),!state.QuickDisabled,()=>{
                if(!BindQuick(state.QuickDisabled?QuickCode:0)){hotkeyConflict=true;Build();return;}
                state.QuickDisabled=!state.QuickDisabled;
                hotkeyConflict=false;Commit();
            });
            var hint=Label(c,"",12,142,292,26,12,Muted,false,TextAlignment.Center);
            Action<string,bool> message=(s,error)=>{hint.Foreground=B(error?0xb34144:Muted);hint.Text=s;};
            message(hotkeyConflict?QuickConflict:L("点击上方按钮，更换快捷键","Click the shortcut above to change it."),hotkeyConflict);
            Button capture=null;
            capture=Word(c,16,95,284,44,QuickName,()=>{
                capture.Focus();
                message(L("按两枚修饰键和字母、数字或 F1–F11","Press two modifiers + A–Z, 0–9 or F1–F11."),false);
            },Accent,Pale,15,10);
            Action<int> set=code=>{
                if(!state.QuickDisabled&&!BindQuick(code)){
                    message(QuickConflict,true);return;
                }
                hotkeyConflict=false;
                state.QuickShortcut=code;
                Commit();
            };
            capture.PreviewKeyDown+=(s,e)=>{
                var k=e.Key==Key.System?e.SystemKey:e.Key;
                if(k==Key.Tab||k==Key.Escape)return;
                e.Handled=true;
                if(k==Key.LeftCtrl||k==Key.RightCtrl||k==Key.LeftAlt||k==Key.RightAlt||k==Key.LeftShift||k==Key.RightShift)return;
                int code=((int)Keyboard.Modifiers<<8)|KeyInterop.VirtualKeyFromKey(k);
                if(!SupportedQuick(code)){message(L("请使用组合键，例如 Ctrl + Shift + J","Try a shortcut like Ctrl + Shift + J."),true);return;}
                set(code);
            };
            RectAt(c,17,176,282,87,Edge,11);
            Label(c,L("试试输入","Try typing"),29,182,258,23,12,Muted,true);
            Label(c,L("明早9点开会","Meeting tomorrow at 9am"),29,205,258,23,13,Ink);
            Label(c,L("每周五下午5点健身","Gym every Friday at 5pm"),29,228,258,23,13,Ink);
            Word(c,16,282,132,37,L("恢复默认","Reset shortcut"),()=>set(DefaultQuick),Accent,Pale,12.5,10);
            Word(c,158,282,142,37,L("试一试","Try quick add"),ShowQuick,White,Accent,12.5,10);
        }

        // Keep only the draft while another window is active. The separate
        // tool window never changes the planner's lock, visibility or size.
        sealed class QuickDraft
        {
            public string Input="",Clock="";
            public DateTime Day;
            public int Zone=1,Repeat;
            public bool Manual,Ignore,EditTime,EditZone;
            public QuickTime.Intent Parsed;
            string timePhrase;
            public string Title {get{return Ignore||Parsed==null?Input.Trim():Parsed.Title;}}
            public bool Timed {get{return Day!=DateTime.MinValue;}}
            public DateTime ReminderDay {get{return Repeat==2?Entry.Weekday(Day):Day;}}
            public void Read(string input,DateTime now){
                Input=input;
                if(string.IsNullOrWhiteSpace(input))Manual=Ignore=false;
                Parsed=Ignore?null:QuickTime.Parse(input,now);
                // Keep a manual correction while editing only the title. A new
                // time phrase supersedes it, even in a single paste operation.
                if(Manual&&(Parsed==null||string.Equals(timePhrase,Parsed.Phrase,StringComparison.OrdinalIgnoreCase)))return;
                Manual=false;
                timePhrase=Parsed?.Phrase;
                Repeat=Parsed==null?0:Parsed.Repeat;
                if(Parsed==null){Day=DateTime.MinValue;Clock="";EditTime=false;return;}
                Set(Parsed.Due);
            }
            public void Set(DateTime when){
                Day=when.Date;
                Clock=when.ToString("HH:mm",CultureInfo.InvariantCulture);
            }
            public void Untime(){
                Manual=EditTime=false;Ignore=true;Parsed=null;timePhrase=null;Day=DateTime.MinValue;Clock="";Repeat=0;
            }
            public bool Due(out DateTime when){
                if(!DateTime.TryParseExact(Clock.Trim(),"H:mm",CultureInfo.InvariantCulture,
                    DateTimeStyles.NoCurrentDateDefault,out when))return false;
                when=ReminderDay.Add(when.TimeOfDay);
                return when.Year>=1900&&when.Year<=9998;
            }
        }
        Window quickWindow;
        QuickDraft quickDraft;
        void ShowQuick(){
            if(closing)return;
            if(quickWindow!=null){quickWindow.Activate();return;}
            var d=quickDraft??(quickDraft=new QuickDraft());
            var w=quickWindow=new Window{
                WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,
                ShowInTaskbar=false,Topmost=true,Background=Brushes.Transparent,FontFamily=BodyFont,
                WindowStartupLocation=WindowStartupLocation.Manual,Title=Title+" · "+L("快速记录","Quick add")
            };
            bool dismissing=false;
            w.Closing+=(s,e)=>dismissing=true;
            w.Closed+=(s,e)=>{if(quickWindow==w)quickWindow=null;};
            w.Deactivated+=(s,e)=>{
                if(!dismissing)Dispatcher.BeginInvoke(new Action(()=>{
                    if(!dismissing&&!w.IsActive&&w.IsVisible)w.Close();
                }));
            };
            const int width=408;
            var page=new Canvas{Width=width+24};
            w.Content=new Viewbox{Child=page};
            var card=Area(page,12,12,width,0);
            var frame=RectAt(card,0,0,width,0,Paper,18,255,Edge);frame.Effect=Shadow(10,3,.25);
            var smallIcon=art.Badge(1);
            Pixel(card,smallIcon,18,13,22,22);
            Label(card,L("快速记录","Quick add"),48,6,170,36,15,Ink,true);
            if(!state.QuickDisabled&&!hotkeyConflict)
                Label(card,QuickName,220,6,132,36,11,Muted,true,TextAlignment.Right);
            Action cancel=()=>{quickDraft=null;w.Close();};
            IconButton(card,362,9,30,30,"close",Muted,L("取消","Cancel"),cancel);
            var input=Input(card,17,47,374,42,d.Input,L("要做什么？试试「明早9点开会」","Try “Meeting tomorrow at 9am”"),90);
            input.TextWrapping=TextWrapping.NoWrap;
            var body=Area(card,17,98,374,100);
            var hint=Label(card,"",19,0,254,34,12,Muted);
            var submit=Word(card,282,0,109,34,L("添加计划","Add task"),()=>SaveQuick(d,w,hint),White,Accent,13,10);

            var native=PresentationSource.FromVisual(this);
            var transform=native==null?Matrix.Identity:native.CompositionTarget.TransformFromDevice;
            var cursor=System.Windows.Forms.Cursor.Position;
            var pt=transform.Transform(new Point(cursor.X,cursor.Y));
            var work=InTest?new Rect(-9500,-9000,600,600):Native.Work(pt.X,pt.Y);
            DateTime? month=null;
            ((Border)hint.Parent).IsHitTestVisible=true;
            Action draw=null,refresh=null;
            draw=()=>{
                body.Children.Clear();
                if(!d.EditTime)month=null;
                var p=body;
                var time=Hit(p,0,0,d.Timed?174:202,32,L("编辑提醒","Edit reminder"),()=>{
                    if(!d.Timed){d.Manual=true;d.Set(Time.Minute(Now).AddMinutes(30));}
                    d.EditTime=!d.EditTime;d.EditZone=false;draw();
                },Pale,9);
                Glyph((Canvas)time.Content,"clock",8,8,16,Accent);
                var caption=Label((Canvas)time.Content,"",29,0,time.Width-30,32,12,Accent,true);
                refresh=()=>{
                    DateTime due;
                    caption.Text=!d.Timed?L("添加提醒","Add reminder"):!d.Due(out due)?L("修改时间","Edit time"):
                        DateLabel(due,"M月d日 HH:mm","MMM d, HH:mm")+(d.Repeat==0?"":" · "+Rule(d.Repeat));
                    time.ToolTip=caption.Text;
                    hint.Foreground=B(Muted);
                    hint.Text=d.Parsed!=null?L("将保存为  ","Save as  ")+d.Title:L("回车保存 · Esc 取消","Enter to save · Esc to cancel");
                    ((Border)hint.Parent).ToolTip=hint.Text;
                };
                if(d.Timed)IconButton(p,174,1,28,30,"close",Muted,L("保留原文，不设时间","Keep original text without a reminder"),()=>{
                    d.Untime();draw();if(!InTest)input.Focus();
                },Clear,8,14);
                var zone=Hit(p,210,0,164,32,zones[d.Zone],()=>{
                    d.EditZone=!d.EditZone;d.EditTime=false;draw();
                },ZoneBg(d.Zone),9);
                RectAt((Canvas)zone.Content,11,13,7,7,dots[d.Zone],4);
                Label((Canvas)zone.Content,zones[d.Zone],26,0,119,32,12,ZoneInk(d.Zone),true);
                Glyph((Canvas)zone.Content,d.EditZone?"up":"down",140,9,14,ZoneInk(d.Zone));
                int y=39;
                if(d.EditZone){
                    for(int i=0;i<4;i++){
                        int z=i;
                        Word(p,ZoneColumn(z)*191,y+z/2*34,183,30,zones[z],()=>{
                            d.Zone=z;d.EditZone=false;draw();if(!InTest)input.Focus();
                        },ZoneInk(z),ZoneBg(z),12,9);
                    }
                    y+=68;
                }else if(d.EditTime){
                    var date=Hit(p,0,y,125,34,L("选择提醒日期","Choose reminder date"),()=>{
                        month=month.HasValue?(DateTime?)null:new DateTime(d.ReminderDay.Year,d.ReminderDay.Month,1);
                        draw();
                    },month.HasValue?Pale:Edge,9);
                    Glyph((Canvas)date.Content,"calendar",9,9,16,Accent);
                    Label((Canvas)date.Content,d.ReminderDay.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),32,0,90,34,13,Ink,true);
                    var clock=Input(p,131,y,77,34,d.Clock,"HH:mm",5);
                    clock.TextWrapping=TextWrapping.NoWrap;
                    InputMethod.SetIsInputMethodEnabled(clock,false);
                    clock.GotKeyboardFocus+=(s,e)=>clock.SelectAll();
                    clock.TextChanged+=(s,e)=>{d.Manual=true;d.Clock=clock.Text;refresh();};
                    var repeat=Hit(p,214,y,160,34,L("切换重复频率","Cycle repeat options"),()=>{
                        d.Manual=true;d.Repeat=(d.Repeat+1)%5;draw();
                    },Edge,9);
                    Glyph((Canvas)repeat.Content,"repeat",12,9,16,Accent);
                    Label((Canvas)repeat.Content,Rule(d.Repeat),37,0,114,34,12,Ink,true);
                    y+=41;
                    if(month.HasValue){
                        DateTime current=month.Value;
                        Action<int> move=n=>{
                            var next=current.AddMonths(n);
                            if(next.Year>=1900&&next.Year<=9998){month=next;draw();}
                        };
                        Action<DateTime> choose=day=>{d.Manual=true;d.Day=day.Date;month=null;draw();};
                        var cal=Area(p,0,y,374,242);
                        IconButton(cal,0,0,31,31,"left",Accent,L("上个月","Previous month"),()=>move(-1),Pale);
                        Label(cal,DateLabel(current,"yyyy年M月","MMMM yyyy"),32,0,138,31,14,Ink,true,TextAlignment.Center);
                        IconButton(cal,171,0,31,31,"right",Accent,L("下个月","Next month"),()=>move(1),Pale);
                        Word(cal,214,0,69,31,L("今天","Today"),()=>choose(Now),Accent,Pale,12);
                        Word(cal,289,0,85,31,L("明天","Tomorrow"),()=>choose(Now.AddDays(1)),Accent,Pale,12);
                        MonthDays(Area(cal,8,37,358,205),current,d.ReminderDay,choose);
                        y+=242;
                    }
                }
                body.Height=y;
                Canvas.SetTop(submit,98+y+5);Canvas.SetTop((Border)hint.Parent,98+y+5);
                refresh();
                frame.Height=card.Height=98+y+55;page.Height=card.Height+24;
                double zoom=Math.Min(1,Math.Min(work.Width/page.Width,work.Height/Math.Max(320,page.Height)));
                w.Width=page.Width*zoom;w.Height=page.Height*zoom;
                w.Left=work.Left+(work.Width-w.Width)/2;
                w.Top=work.Top+Math.Min((work.Height-320*zoom)*.38,work.Height-w.Height);
            };
            input.TextChanged+=(s,e)=>{
                bool timed=d.Timed;
                var day=d.Day;
                d.Read(input.Text,Now);
                if(day!=d.Day)month=null;
                if(d.EditTime||timed!=d.Timed)draw();else refresh();
            };
            w.PreviewKeyDown+=(s,e)=>{
                if(e.Key==Key.Escape){e.Handled=true;cancel();}
                if(e.Key==Key.Enter&&!(e.OriginalSource is Button)){
                    e.Handled=true;SaveQuick(d,w,hint);
                }
            };
            draw();
            w.ShowActivated=!InTest;
            if(InTest){w.Opacity=0;w.Topmost=false;}
            w.Show();
            if(!InTest){w.Activate();input.Focus();input.CaretIndex=input.Text.Length;}
        }
        void SaveQuick(QuickDraft d,Window window,TextBlock feedback){
            feedback.Foreground=B(0xb34144);
            if(d.Title.Length==0){feedback.Text=L("请先写下内容","Enter a task first.");return;}
            var item=new Entry{Text=d.Title,Zone=d.Zone,Y=-1};
            if(d.Timed){
                DateTime when;
                if(!d.Due(out when)){feedback.Text=L("请按 09:30 的格式填写时间","Use a time like 09:30.");return;}
                if(when<=Now){feedback.Text=L("请选择未来的时间","Choose a future time.");return;}
                item.Schedule(when,d.Repeat,Now);
            }
            state.Items.Add(item);Arrange(item.Zone,item);
            // Do not rebuild the editor or a pending import under the user's hands.
            if(editor!=null||panel!="")Save();else Commit();
            if(savingError){
                state.Items.Remove(item);if(editor==null&&panel=="")Build();
                feedback.Text=L("暂时无法写入文件","Could not save to disk.");return;
            }
            quickDraft=null;window.Close();
        }
    }
}
