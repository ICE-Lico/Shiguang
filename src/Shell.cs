using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media.Animation;
using System.Collections.Generic;

namespace Shiguang
{
    partial class Widget
    {
        static readonly string[] week={"日","一","二","三","四","五","六"};
        readonly PixelArt art=new PixelArt();
        readonly BitmapSource[] frames=new BitmapSource[48];
        readonly BitmapSource[] icons=new BitmapSource[3];
        int cached=-1, frame;
        DateTime Now { get {return testClock??DateTime.Now;} }
        DateTime? testClock=null;
        bool InTest { get{return store==null;} }
        DateTime selected=DateTime.Today,lastDate=DateTime.Today;
        Image scene;
        TextBlock clock,seconds,date,focusNav;
        Border focusDot;
        bool night,alert;
        int ringing=-1;
        string panel="";
        Entry firstAlarm;
        BitmapSource Frame(){
            int which=state.Theme==1 && night?3:state.Theme;
            if(cached!=which) {Array.Clear(frames,0,frames.Length);cached=which;}
            return frames[frame]??(frames[frame]=art.Image(state.Theme,frame,night));
        }
        void RefreshTime(){
            DateTime now=Now;
            RefreshFocus(now);
            bool evening=Time.Night(now);
            bool redraw=evening!=night && state.Theme==1;
            night=evening;
            if(now.Date!=lastDate){
                if(selected.Date==lastDate)selected=now.Date;
                lastDate=now.Date;redraw=true;
            }
            if(now.Ticks/TimeSpan.TicksPerSecond!=previousSecond || redraw || ringing<0){
                previousSecond=now.Ticks/TimeSpan.TicksPerSecond;
                bool advanced=state.Advance(now);
                if(advanced)Save();
                int count=state.Items.Count(i=>i.Ring(now));
                if(count!=ringing||advanced){
                    bool incoming=advanced||count>Math.Max(0,ringing);
                    ringing=count;
                    if(incoming){
                        if(!IsVisible && !InTest)Show();
                        if(editor==null)panel="";
                        if(tray!=null && !IsActive)tray.ShowBalloonTip(7000,Title+" · 时间到了",state.Ringing(now).First().Text, System.Windows.Forms.ToolTipIcon.Info);
                    }
                    redraw=true;
                }
                if(redraw){
                    if(editor!=null) RebuildUnderEditor();
                    else Build();
                    if(state.Locked)SyncKey();
                }
                if(state.Tab==1)RefreshCards(now);
                SetTime(now);
            }
            if((IsVisible||InTest)&&scene!=null){
                frame=(frame+1)%48;scene.Source=Frame();
            }
        }
        long previousSecond=-1;
        void SetTime(DateTime t){
            if(focusNav!=null){
                focusNav.Text=FocusBadge(t);
                focusDot.Visibility=state.Timer.Finished?Visibility.Visible:Visibility.Collapsed;
            }
            clock.Text=t.ToString("HH:mm");
            seconds.Text=":"+t.ToString("ss");
            date.Text=t.ToString("yyyy年M月d日")+"  周"+week[(int)t.DayOfWeek];
        }
        void Build(){
            ResetDrag();ClearCards();
            DateTime now=Now;
            var due=state.Ringing(now);
            if(ringing>due.Count)ringing=due.Count;
            bool showAlarm=due.Count!=0;
            ImageSource previous=null;
            if(showAlarm!=alert && ready && IsVisible && editor==null && root.IsArrangeValid && SystemParameters.ClientAreaAnimation){
                var shot=new RenderTargetBitmap((int)root.Width,(int)root.Height,96,96,PixelFormats.Pbgra32);
                shot.Render(root);shot.Freeze();previous=shot;
            }
            alert=showAlarm;firstAlarm=due.FirstOrDefault();
            root.Children.Clear(); surface.Children.Clear();
            var rim=RectAt(root,Pad-6,Pad-6,W+12,H+12,White,22);
            rim.Background=new LinearGradientBrush(B(alert?0xff7675:White,204).Color,B(alert?0xca4848:0xd9efff,141).Color,65);
            rim.BorderThickness=new Thickness(1);rim.BorderBrush=B(White,200);rim.Effect=Shadow(9,2,0.28);
            At(root,surface,Pad,Pad,W,H);surface.Background=B(Paper);
            Header();
            if(state.Tab==0)CalendarPage();else if(state.Tab==1)MatrixPage();else FocusPage();
            BottomBar();
            if(panel=="settings")Settings();
            if(panel=="months")MonthPanel();
            if(panel=="lists")Lists();
            if(panel=="alerts")AlertPanel();
            if(panel=="basket")Basket();

            SetTime(now);
            if(previous!=null){
                var blend=At(root,new Image{Source=previous,IsHitTestVisible=false},0,0,root.Width,root.Height);
                var fade=new DoubleAnimation(1,0,TimeSpan.FromMilliseconds(alert?640:400)){
                    EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}
                };
                fade.Completed+=(s,e)=>{if(blend.Parent==root)root.Children.Remove(blend);};
                blend.BeginAnimation(OpacityProperty,fade);
            }
        }
        void Header(){
            var header=Area(surface,0,0,W,Head);
            header.Background=B(Pale);
            scene=Pixel(header,Frame(),0,0,W,Head);
            if(alert)RectAt(header,0,0,W,Head,0xff7a76,0,night&&state.Theme==1?200:139);
            var drag=RectAt(header,0,0,W,Head,Clear);
            drag.Cursor=Cursors.SizeAll;
            drag.MouseLeftButtonDown+=(s,e)=>{e.Handled=true; MoveWindow();};
            clock=Label(header,"",16,3,113,50,36,HeadInk,true);
            clock.FontFamily=NumberFont;clock.FontWeight=FontWeights.Bold;
            seconds=Label(header,"",111,16,55,32,21,HeadInk,true);
            seconds.Opacity=.85;
            date=Label(header,"",18,46,165,19,12.5,HeadInk,true);
            RectAt(header,W-109,9,94,30,White,15,205);
            IconButton(header,W-107,9,30,30,"pin",state.Always?White:0x274962,state.Always?"取消置顶":"始终置顶",Pin,state.Always?Accent:Clear,15);
            if(!state.Locked)IconButton(header,W-76,9,30,30,"unlock",0x274962,"锁定后可点击下方应用",()=>Lock(true),Clear,15);
            IconButton(header,W-45,9,30,30,"more",0x274962,"主题与设置",()=>Panel("settings"),Clear,15);
            if(alert){
                var notice=Hit(header,10,75,W-20,41,"查看到时提醒",()=>Panel("alerts"),0xb53c43,12,247);
                var n=(Canvas)notice.Content;
                Glyph(n,"bell",10,11,18,White);
                int count=state.Items.Count(i=>i.Ring(Now));
                string when=count>1?count+" 条提醒":(firstAlarm.Due.Date==Now.Date?"":firstAlarm.Due.ToString("M/d "))+firstAlarm.Due.ToString("HH:mm");
                Label(n,when+"  "+firstAlarm.Text,35,0,157,41,13,White,true);
                Word(header,207,82,69,27,"稍后 5 分",()=>Snooze(firstAlarm),White,0xca5355,12,8);
                Word(header,281,82,52,27,"完成",()=>Finish(firstAlarm),0xa53538,White,12,8);
            }
        }
        void BottomBar(){
            RectAt(surface,0,Foot,W,H-Foot,alert?0xfda9a6:state.Theme==1?0xf0f6ed:0xeff6fb);
            RectAt(surface,0,Foot,W,1,Edge);
            for(int i=0;i<3;i++){
                int tab=i;bool active=state.Tab==i;
                var b=Hit(surface,8+i*113,Foot+7,110,38,"",()=>{state.Tab=tab;panel="";Build();Save();},active?Paper:Clear,12);
                string name=i==0?"日历":i==1?"计划":"专注";
                System.Windows.Automation.AutomationProperties.SetName(b,name);
                var c=(Canvas)b.Content;
                if(active)((Border)c.Children[0]).Effect=Shadow(4,1,.14);
                if(i<2 && icons[i]==null)icons[i]=art.Badge(i);
                if(i==2&&tomatoBadge==null)tomatoBadge=art.TomatoBadge();
                Pixel(c,i==2?tomatoBadge:icons[i],i==2?16:22,8,22,22).Opacity=active?1:.8;
                var caption=Label(c,name,i==2?41:52,0,55,38,14,active?Ink:Muted,true);
                if(i==2)focusNav=caption;
                if(i==2)focusDot=RectAt(c,93,8,7,7,0xd84746,4);
                if(alert&&i==0)RectAt(c,93,8,7,7,0xd84746,4);
            }
        }
        BitmapSource tomatoBadge;
        void Panel(string name){
            if(name=="lists"&&panel!=name)ResetListSearch();
            panel=name;Build();
        }
        void Keys(object sender,KeyEventArgs e){
            if(state.Locked){e.Handled=true;return;}
            if(e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control && editor==null && (panel==""||panel=="lists")){
                state.Tab=1;if(panel!="lists"){Panel("lists");Save();}FocusListSearch();e.Handled=true;return;
            }
            if(e.Key==Key.Escape){
                if(editor!=null)CloseEditor();
                else if(panel!="")Panel("");
                else if(dragging!=null)Build();
                e.Handled=true;
            }else if(e.Key==Key.Enter && editor!=null && !editor.Confirming && editor.Picker==null && stepDraft==null && !(e.OriginalSource is Button)){
                SaveEdit();e.Handled=true;
            }
        }
        void Commit(){
            if(state.Ringing(Now).Count==0 && panel=="alerts")panel="";
            Build(); Save(); if(state.Locked)SyncKey();
        }
        void Snooze(Entry entry,int minutes=5){
            entry.Postpone(Now,minutes);selected=entry.Due.Date;Commit();
        }
        void Finish(Entry entry){
            if(!entry.Done&&entry.HasSteps&&entry.StepsDone<entry.Steps.Count){
                if(panel=="alerts")panel="";
                Edit(entry,entry.Zone);OpenSteps(true);return;
            }
            state.Complete(entry,Now);
            Arrange(entry.Zone,entry.Done?null:entry);
            Commit();
        }
    }
}
