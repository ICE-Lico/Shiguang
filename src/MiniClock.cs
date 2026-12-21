using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Shiguang
{
    partial class Widget
    {
        bool Compact {get{return state.Mini&&panel.Length==0&&editor==null;}}
        bool folding;
        const double StripH=32;
        // Mode 0 keeps the 1.6 preference, including previously hidden pins.
        int StripMode {get{return state.MiniMode==0&&state.HideCurrent?1:state.MiniMode;}}
        bool TaskLine {get{return state.Timer.InProgress||((StripMode==0||StripMode>=3)&&state.Current!=null);}}
        bool DateLine {get{return StripMode>=2&&state.Featured!=null&&(StripMode!=4||!state.Timer.InProgress);}}
        bool Alternate {get{return StripMode==4&&TaskLine&&DateLine;}}
        bool showDateNow;
        double MiniHeight {get{return Head+(TaskLine?StripH:0)+(DateLine&&!Alternate?StripH:0);}}
        TextBlock miniCountdown;
        Canvas miniTrack;
        Border miniProgress;
        string PinTip {get{return state.Always?L("取消置顶","Unpin"):L("始终置顶","Always on top");}}
        string FoldTip {get{return state.Mini?L("展开计划","Show planner"):L("折叠为迷你时钟","Show mini clock");}}

        void SetCanvasHeight(bool mini){
            double height=mini?MiniHeight:H;
            root.Height=height+Pad*2;
            surface.Clip=new RectangleGeometry(new Rect(0,0,W,height),16,16);
        }

        void StopFold(){
            if(!folding)return;
            root.Clip=null;root.IsHitTestVisible=true;folding=false;
        }

        // Reveal or clip the existing surface, without rescaling the artwork or
        // moving the lower edge of a native window on every frame.
        void ToggleMini(){SwitchClockView(!InTest&&IsVisible&&SystemParameters.ClientAreaAnimation);}
        void SwitchClockView(bool animate){
            if(state.Locked||folding||editor!=null||panel!="")return;
            state.Mini=!state.Mini;
            if(!animate){Commit();return;}
            if(state.Mini)Save();else Commit();
            var small=new Rect(0,0,W+Pad*2,MiniHeight+2*Pad);
            var full=new Rect(0,0,W+Pad*2,H+2*Pad);
            var clip=new RectangleGeometry(state.Mini?full:small,20,20);
            var anim=new RectAnimation(clip.Rect,state.Mini?small:full,TimeSpan.FromMilliseconds(185)){
                EasingFunction=new CubicEase{EasingMode=EasingMode.EaseInOut}
            };
            folding=true;root.Clip=clip;root.IsHitTestVisible=false;
            anim.Completed+=(s,e)=>{
                if(root.Clip!=clip||closing)return;
                StopFold();
                if(state.Mini)Build();
            };
            clip.BeginAnimation(RectangleGeometry.RectProperty,anim);
        }

        void SceneGestures(Border sceneHit){
            sceneHit.Cursor=Cursors.SizeAll;
            sceneHit.ToolTip=L("拖动移动窗口，双击切换迷你时钟","Drag to move · Double-click to switch views");
            ToolTipService.SetInitialShowDelay(sceneHit,1400);
            Point start=new Point();
            sceneHit.MouseLeftButtonDown+=(s,e)=>{
                e.Handled=true;
                if(e.ClickCount==2){ToggleMini();return;}
                start=e.GetPosition(sceneHit);
                sceneHit.CaptureMouse();
            };
            sceneHit.MouseLeftButtonUp+=(s,e)=>{if(sceneHit.IsMouseCaptured)sceneHit.ReleaseMouseCapture();};
            sceneHit.MouseMove+=(s,e)=>{
                if(!sceneHit.IsMouseCaptured)return;
                var delta=e.GetPosition(sceneHit)-start;
                if(Math.Abs(delta.X)<SystemParameters.MinimumHorizontalDragDistance &&
                   Math.Abs(delta.Y)<SystemParameters.MinimumVerticalDragDistance)return;
                sceneHit.ReleaseMouseCapture();
                if(e.LeftButton==MouseButtonState.Pressed)MoveWindow();
            };
        }

        void ClockTools(Canvas header){
            if(Compact){
                // The clock scene keeps its full 124 px. Progress lives in the rim below it.
                showDateNow=Alternate&&Now.Second/10%2==1;
                if(TaskLine&&!showDateNow)DrawTaskStrip();
                if(DateLine&&(!Alternate||showDateNow))DrawDateStrip(Head+(TaskLine&&!Alternate?StripH:0));
                miniTrack=Area(root,Pad+18,Pad+MiniHeight+1,W-36,3);
                miniTrack.IsHitTestVisible=false;
                RectAt(miniTrack,0,0,miniTrack.Width,3,White,2,205);
                miniProgress=RectAt(miniTrack,0,0,0,3,Accent,2);
            }
            if(state.Locked){
                // The actual clickable target is an independent native window.
                // Mirror it here so the icon never disappears during a repaint.
                RectAt(header,W-76,9,30,30,Accent,15);
                Glyph(header,"lock",W-69.5,15.5,17,White);
                return;
            }
            var bar=Area(header,W-140,9,125,30);
            RectAt(bar,0,0,125,30,White,15,215);
            IconButton(bar,2,0,30,30,Compact?"down":"up",0x274962,FoldTip,ToggleMini,Clear,15);
            IconButton(bar,33,0,30,30,"pin",state.Always?White:0x274962,PinTip,Pin,state.Always?Accent:Clear,15);
            IconButton(bar,64,0,30,30,"unlock",0x274962,L("锁定后可点击下方应用","Lock and click through"),()=>Lock(true),Clear,15);
            IconButton(bar,95,0,30,30,"more",0x274962,L("主题与设置","Themes and settings"),()=>Panel("settings"),Clear,15);
            if(!Compact)return;
            Action update=()=>{
                double opacity=header.IsMouseOver||bar.IsKeyboardFocusWithin?1:0;
                bar.IsHitTestVisible=opacity>0;
                if(!SystemParameters.ClientAreaAnimation||InTest)bar.Opacity=opacity;
                else bar.BeginAnimation(OpacityProperty,new DoubleAnimation(opacity,TimeSpan.FromMilliseconds(130)));
            };
            bar.Opacity=header.IsMouseOver?1:0;
            bar.IsHitTestVisible=header.IsMouseOver;
            header.MouseEnter+=(s,e)=>update();header.MouseLeave+=(s,e)=>update();
            bar.IsKeyboardFocusWithinChanged+=(s,e)=>update();
        }

        void MiniOptions(){
            var c=Sheet(L("迷你时钟","Mini clock"),373,false,()=>Panel("settings"));
            Label(c,L("选择风景下方显示的内容","What appears below the scenery"),18,46,281,28,13,Muted,true);
            string[] labels=En?new[]{"Current task","Clock only","Important date","Current task and date","Alternate every 10 seconds"}:
                new[]{"当前任务","仅时钟","重要日子","当前任务和重要日子","每 10 秒轮播"};
            for(int j=0;j<labels.Length;j++){
                int i=j;bool on=StripMode==i;
                var b=Hit(c,16,82+40*i,284,36,labels[i],()=>{
                    state.MiniMode=i;state.HideCurrent=false;Commit();
                },on?Pale:Clear,10);
                var row=(Canvas)b.Content;
                Label(row,labels[i],11,0,247,36,13,on?Accent:Ink,true);
                if(on)Glyph(row,"check",255,10,16,Accent);
            }
            Label(c,L("专注、休息和暂停时始终显示计时。","Active and paused timers always show."),18,286,282,24,12,Muted);
            Word(c,16,318,138,37,L("重要日子","Important dates"),OpenDays,Accent,Pale,12);
            Word(c,162,318,138,37,L("完成","Done"),()=>Panel(""),White,Accent);
        }
        void DrawDateStrip(double y){
            var item=state.Featured;
            var strip=Area(surface,0,y,W,StripH);
            RectAt(strip,0,0,W,1,Edge);
            var btn=Hit(strip,6,2,W-12,28,item.Text,OpenDays);
            var c=(Canvas)btn.Content;
            Glyph(c,"flag",7,6,16,Accent);
            Label(c,OneLine(item.Text),28,0,181,28,12.5,Ink,true);
            Label(c,DayCount(item,Now),209,0,122,28,12.5,Accent,true,TextAlignment.Right);
        }
        void DrawTaskStrip(){
            var timer=state.Timer;
            bool active=timer.InProgress;
            var task=state.Current;
            bool linked=task!=null&&(!active||(!timer.Rest&&task.Id==timer.TaskId))&&(StripMode==0||StripMode>=3);
            string title=linked?task.Text:timer.Rest?L("休息","Break"):timer.Watch?L("正计时","Stopwatch"):L("番茄专注","Focus");
            var strip=Area(surface,0,Head,W,StripH);
            RectAt(strip,0,0,W,1,Edge);
            var btn=Hit(strip,7,2,W-(linked?45:14),28,title+(active?L(" · 查看计时"," · Show timer"):L(" · 计划操作"," · Task options")),()=>{
                if(active){state.Tab=2;state.Mini=false;Commit();}else OpenActions(task);
            });
            var c=(Canvas)btn.Content;
            if(active){
                if(tomatoBadge==null)tomatoBadge=art.TomatoBadge();
                if(timer.Rest)Glyph(c,"clock",6,5,18,Accent);
                else Pixel(c,tomatoBadge,5,4,20,20);
            }else Glyph(c,"pin",6,6,16,Accent);
            Label(c,OneLine(title),29,0,active?(linked?162:190):271,28,12.5,Ink,true);
            miniCountdown=Label(c,"",linked?189:215,0,112,28,15,Accent,true,TextAlignment.Right);
            miniCountdown.FontFamily=NumberFont;
            if(linked)IconButton(strip,W-34,2,27,28,"close",Muted,L("取消当前任务","Unpin task"),()=>PinTask(null),Clear,10,14);
        }
        void UpdateMiniProgress(DateTime now){
            if(miniTrack==null)return;
            var timer=state.Timer;
            miniTrack.Visibility=timer.InProgress?Visibility.Visible:Visibility.Collapsed;
            if(!timer.InProgress)return;
            if(miniCountdown!=null)miniCountdown.Text=(timer.Paused?"Ⅱ  ":"")+(timer.Watch?WatchDigits(timer.WatchSeconds):FocusDigits(timer.RemainingSeconds(now)));
            miniProgress.Width=miniTrack.Width*timer.Fraction(now);
            miniProgress.Background=B(timer.Paused?Muted:timer.Rest?0x288473:0xd75542);
        }
    }
}
