using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class Widget
    {
        Canvas Sheet(string title,double height,bool editing=false){
            var cover=Area(surface,0,0,W,H);
            KeyboardNavigation.SetTabNavigation(cover,KeyboardNavigationMode.Cycle);
            var dark=RectAt(cover,0,0,W,H,0x112b46,0,89);
            Action close=()=>{if(editing)CloseEditor();else Panel("");};
            if(!editing)dark.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;close();};
            var c=Area(cover,18,Math.Min((H-height)*.57,H-height-16),W-36,height);
            var card=RectAt(c,0,0,c.Width,height,Paper,17);card.Effect=Shadow(21,5,.24);
            Label(c,title,18,9,239,34,16,Ink,true);
            IconButton(c,c.Width-45,10,29,29,"close",Muted,"关闭",close,Clear,9,15);
            return c;
        }
        void Toggle(Canvas c,int y,string name,bool on,Action click){
            var b=Hit(c,12,y,292,44,name,click);
            var a=(Canvas)b.Content;
            Label(a,name,7,0,189,44,13,Ink,true);
            RectAt(a,246,11,39,22,on?Accent:0xced9e2,12);
            RectAt(a,on?265:249,14,16,16,White,8).Effect=Shadow(2,.8,.14);
        }
        void Settings(){
            var c=Sheet("外观与设置",366);
            Label(c,"主题",18,47,80,22,12,Muted,true);
            for(int j=0;j<3;++j){
                int i=j;bool on=state.Theme==i;
                var b=Hit(c,15+97*i,73,92,67,themes[i],()=>{state.Theme=i;Commit();},on?Pale:Edge,11);
                var a=(Canvas)b.Content;
                var img=Pixel(a,art.Image(i,0,night),4,4,84,35);
                img.Clip=new RectangleGeometry(new Rect(0,0,84,35),8,8);
                if(on){var border=RectAt(a,0,0,92,67,Clear,11,255,Accent);
                    border.BorderThickness=new Thickness(1.5);border.IsHitTestVisible=false;}
                Label(a,themes[i],0,39,92,26,12,on?Accent:Ink,on,TextAlignment.Center);
            }
            Label(c,"窗口大小",18,148,111,24,12,Muted,true);
            RectAt(c,16,176,284,37,Edge,11);
            for(int j=0;j<3;++j){
                int i=j;bool on=state.Size==i;
                Word(c,19+93*i,179,92,31,sizes[i],()=>{state.Size=i;Resize(true);Commit();},on?White:Muted,on?Accent:Clear,12.5,9,on);
            }
            Toggle(c,220,"始终置顶",state.Always,Pin);
            Toggle(c,262,"登录 Windows 时启动",Auto,()=>{
                try{Auto=!Auto;Build();}catch(Exception ex){MessageBox.Show("无法更改启动设置。\n"+ex.Message,Title);}
            });
            RectAt(c,18,310,c.Width-36,1,Edge);
            Word(c,16,320,139,33,"隐藏到托盘",()=>{Panel("");Hide();},Accent,Pale);
            Word(c,162,320,138,33,"退出程序",()=>Close(),Muted,Edge);
        }
        void AlertPanel(){
            var due=state.Ringing(Now);
            const int pitch=105;
            var c=Sheet("到时提醒 · "+due.Count,Math.Min(405,79+due.Count*pitch));
            var list=new Canvas{Width=280,Height=due.Count*pitch};
            for(int i=0;i<due.Count;i++){
                var item=due[i];int y=i*pitch;
                var row=Hit(list,0,y,207,52,item.Text+" · 在计划页查看",()=>{state.Tab=1;panel="";Build();Edit(item,item.Zone);});
                Label((Canvas)row.Content,item.Text,4,0,182,26,14,Ink,true);
                Glyph((Canvas)row.Content,"right",186,6,14,Muted);
                Label((Canvas)row.Content,item.Due.ToString("M月d日  HH:mm")+(item.Repeat>0?"  ·  "+Entry.Rules[item.Repeat]:""),4,26,191,20,12,Muted);
                Word(list,212,y+8,64,32,"完成",()=>Finish(item),White,Accent,12.5);
                Label(list,"延后",4,y+55,39,30,12,Muted,true);
                int x=41;
                foreach(int delay in new[]{5,15,30,60}){
                    Word(list,x,y+55,55,30,delay==60?"1 小时":delay+" 分",()=>Snooze(item,delay),Accent,Pale,12);
                    x+=60;
                }
                RectAt(list,2,y+95,272,1,Edge);
            }
            Scroll(c,list,16,53,285,c.Height-68);
        }
        class EditState
        {
            public Entry Item;
            public List<PlanStep> Steps;
            public TextBlock StepCaption;
            public bool Timed,Confirming;
            public TextBox Body,Hour,Minute;
            public Canvas Layer,ConfirmLayer,Picker,Card,Options,Footer,Frequency,Modes;
            public int Repeat;
            public long Initial;
            public Button DateButton;
            public DateTime Browse;
            public DateTime Day;
            public TextBlock DayLabel,Error;
            public int Zone;
            public double X,Y;
        }
        EditState editor;
        void CloseEditor(){
            if(stepDraft!=null){CloseSteps(false);return;}
            if(editor!=null && editor.Picker!=null){DismissPicker();return;}
            if(editor!=null && editor.Confirming){
                editor.Layer.Children.Remove(editor.ConfirmLayer);editor.Confirming=false;
                editor.Body.Focus();return;
            }
            editor=null;Build();
        }
        void RebuildUnderEditor(){
            var sheet=editor.Layer;
            Build();surface.Children.Add(sheet);
        }
        TextBox Input(Canvas c,double x,double y,double w,double h,string value,string hint,int limit,bool numeric=false){
            var b=RectAt(c,x,y,w,h,alert?0xfff0ed:White,10,255,Edge);
            var t=At(c,new TextBox{
                Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=B(Ink),
                FontSize=numeric?19:14,FontWeight=numeric?FontWeights.SemiBold:FontWeights.Normal,
                VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(1,1,1,1),
                HorizontalContentAlignment=numeric?HorizontalAlignment.Center:HorizontalAlignment.Left,
                MaxLength=limit,Text=value,TextWrapping=numeric?TextWrapping.NoWrap:TextWrapping.Wrap,
                VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,CaretBrush=B(Accent),
                SelectionBrush=B(Accent)
            },x+(numeric?2:9),y+3,w-(numeric?4:18),h-6);
            System.Windows.Automation.AutomationProperties.SetName(t,hint);
            var ph=Label(c,hint,x+12,y,w-20,h,13,Muted);
            ph.Visibility=t.Text.Length==0&&!numeric?Visibility.Visible:Visibility.Collapsed;
            t.TextChanged+=(s,e)=>{ph.Visibility=t.Text.Length==0&&!numeric?Visibility.Visible:Visibility.Collapsed;};
            t.GotKeyboardFocus+=(s,e)=>{b.BorderBrush=B(Accent);if(numeric)t.SelectAll();};
            t.LostKeyboardFocus+=(s,e)=>b.BorderBrush=B(Edge);
            if(numeric){
                InputMethod.SetIsInputMethodEnabled(t,false);
                t.PreviewTextInput+=(s,e)=>e.Handled=e.Text.Any(ch=>ch<'0'||ch>'9');
                t.PreviewMouseLeftButtonDown+=(s,e)=>{if(!t.IsKeyboardFocusWithin){e.Handled=true;t.Focus();}};
            }
            return t;
        }
        void Edit(Entry item,int zone,double x=0,double y=-1){
            if(item!=null&&item.History)return;
            if(state.Tab!=1){state.Tab=1;panel="";Build();}
            bool timed=item!=null&&item.Timed;
            DateTime d=timed?item.Due:Time.Suggest(selected>=Now.Date?selected:Now.Date,Now);
            var ed=editor=new EditState{Item=item,Timed=timed,Zone=zone,Day=d.Date,X=x,Y=y,Repeat=timed?item.Repeat:0,Initial=timed?item.When:0};
            var c=ed.Card=Sheet(item==null?"添加计划":"编辑计划",332,true);
            ed.Layer=(Canvas)c.Parent;
            ed.Steps=item==null?new List<PlanStep>():item.CopySteps();
            var steps=Hit(c,151,9,111,29,"拆成小步骤",()=>OpenSteps(false),Pale,9);
            Glyph((Canvas)steps.Content,"done",8,7,15,Accent);
            ed.StepCaption=Label((Canvas)steps.Content,"",27,0,82,29,12,Accent,true);
            UpdateStepTitle();
            ed.Body=Input(c,17,46,282,55,item==null?"":item.Text,"写下要做的事…",90);
            Label(c,"所在象限",18,105,116,24,12,Muted,true);
            var area=Area(c,16,131,284,68);
            Action render=null;render=()=>{
                area.Children.Clear();
                for(int j=0;j<4;j++){
                    int idx=j;
                    bool on=idx==ed.Zone;
                    var b=Word(area,ZoneColumn(idx)*146,idx/2*35,138,30,zones[idx],()=>{ed.Zone=idx;render();},
                        on?White:ZoneInk(idx),on?ZoneInk(idx):ZoneBg(idx),12.5);
                    if(on)Glyph((Canvas)b.Content,"check",7,8,13,White,2.4);
                }
            };render();
            ed.Modes=Area(c,17,205,282,36);
            var options=ed.Options=Area(c,0,248,316,145);
            RectAt(options,17,1,282,36,Pale,9);
            IconButton(options,19,1,36,36,"left",Accent,"前一天",()=>ChangeDay(-1));
            IconButton(options,261,1,36,36,"right",Accent,"后一天",()=>ChangeDay(1));
            ed.DateButton=Hit(options,55,1,206,36,"打开日历选择提醒日期",OpenPicker);
            var dateArea=(Canvas)ed.DateButton.Content;
            Glyph(dateArea,"calendar",8,9,17,Accent);
            ed.DayLabel=Label(dateArea,"",25,0,157,36,13.5,Ink,true,TextAlignment.Center);
            Glyph(dateArea,"down",182,11,14,Accent,2.1);
            Label(options,"提醒时间",18,43,75,39,12,Muted,true);
            ed.Hour=Input(options,94,44,52,36,d.ToString("HH"),"小时",2,true);
            Label(options,":",147,40,17,39,20,Ink,true,TextAlignment.Center);
            ed.Minute=Input(options,165,44,52,36,d.ToString("mm"),"分钟",2,true);
            Word(options,227,46,72,32,"+10 分",()=>AddMinutes(10),Accent,Pale,12);
            ed.Hour.TextChanged+=(s,args)=>DraftHint();
            ed.Minute.TextChanged+=(s,args)=>DraftHint();
            ed.Hour.MouseWheel+=(s,e)=>AdjustNumber(ed.Hour,24,e.Delta);
            ed.Minute.MouseWheel+=(s,e)=>AdjustNumber(ed.Minute,60,e.Delta);
            Label(options,"重复提醒",18,82,108,24,12,Muted,true);
            ed.Frequency=Area(options,16,107,284,31);
            var footer=ed.Footer=Area(c,0,0,316,80);
            ed.Error=Label(footer,"",17,0,282,23,11.5,Muted);
            if(item!=null)IconButton(footer,17,25,39,38,"trash",0xb8463b,"删除计划",DeleteConfirm,0xffe5df,10,17);
            Word(footer,77,25,85,38,"取消",CloseEditor,Muted,Edge,13,10);
            Word(footer,171,25,128,38,"保存",SaveEdit,White,Accent,13,10);
            ChangeDay(0);ShowMode(timed);
            if(!InTest)Dispatcher.BeginInvoke(new Action(()=>{if(editor==ed && stepDraft==null){ed.Body.Focus();ed.Body.CaretIndex=ed.Body.Text.Length;}}),DispatcherPriority.Input);
        }
        void ShowMode(bool timed){
            var e=editor;
            e.Timed=timed;
            int height=timed?474:327;
            e.Card.Height=height;
            e.Card.Children.OfType<Border>().First().Height=height;
            Canvas.SetTop(e.Card,Math.Min((H-height)*.57,H-height-16));
            Canvas.SetTop(e.Footer,height-80);
            e.Options.Visibility=timed?Visibility.Visible:Visibility.Collapsed;
            var area=e.Modes;
            area.Children.Clear();
            RectAt(area,0,0,282,36,Edge,11);
            for(int n=0;n<2;n++){
                bool isTime=n==1,on=isTime==timed;
                var btn=Word(area,n*139+3,3,137,30,isTime?"定时提醒":"不设时间",()=>ShowMode(isTime),
                    on?Ink:Muted,on?White:Clear,12.5,9,on);
                if(isTime)Glyph((Canvas)btn.Content,"clock",16,7,16,on?Accent:Muted);
                else RectAt((Canvas)btn.Content,17,9,12,12,White,4,255,Muted);
            }
            ShowRepeat(e.Repeat);
        }
        void ShowRepeat(int repeat){
            var e=editor;e.Repeat=repeat;
            var c=e.Frequency;c.Children.Clear();
            int x=0;
            for(int n=0;n<Entry.Rules.Length;n++){
                int k=n,width=new[]{56,47,71,47,47}[n];
                Word(c,x,0,width,30,Entry.Rules[n],()=>ShowRepeat(k),k==repeat?White:Ink,k==repeat?Accent:Pale,12,8,k==repeat);
                x+=width+4;
            }
            DraftHint();
        }
        void DraftHint(){
            var e=editor;if(e==null||e.Error==null)return;
            e.Error.Foreground=B(Muted);e.Error.Text="";
            if(!e.Timed)return;
            if(e.Repeat==2&&Entry.Weekday(e.Day)!=e.Day){
                e.Error.Text="首个提醒顺延至 "+Entry.Weekday(e.Day).ToString("M月d日")+" 周一";
            }else if(e.Repeat==3)e.Error.Text="每周"+week[(int)e.Day.DayOfWeek]+"提醒";
            else if(e.Repeat==4){
                int day=e.Item!=null&&e.Item.Repeat==4&&e.Day==e.Item.Due.Date?e.Item.MonthDay:e.Day.Day;
                e.Error.Text="每月 "+day+" 日提醒"+(day>28?"，当月没有这一天时取月末":"");
            }else if(e.Repeat!=0)e.Error.Text="完成本次后，自动安排下一次";
        }
        void InvalidDraft(string message){editor.Error.Foreground=B(0xac312f);editor.Error.Text=message;}
        void ChangeDay(int change){
            var e=editor;
            if(e.Day.AddDays(change).Year<1900||e.Day.AddDays(change).Year>9998)return;
            e.Day=e.Day.AddDays(change);
            DraftHint();
            e.DayLabel.Text=e.Day.ToString("yyyy年M月d日")+"  周"+week[(int)e.Day.DayOfWeek];
        }
        bool ReadDraftTime(out DateTime time){
            var e=editor;
            int hour,minute;
            time=e.Day.Date;
            if(!int.TryParse(e.Hour.Text,out hour)||!int.TryParse(e.Minute.Text,out minute)
                ||hour<0||minute<0||hour>23||minute>59){
                InvalidDraft("时间请填 00:00 到 23:59");
                return false;
            }
            time=time.AddHours(hour).AddMinutes(minute);
            return true;
        }
        void AddMinutes(int amount){
            DateTime draft;
            if(!ReadDraftTime(out draft))return;
            DateTime next=draft.AddMinutes(amount);
            if(next.Year>9998){InvalidDraft("已到可选日期上限");return;}
            editor.Day=next.Date;
            ChangeDay(0);
            editor.Hour.Text=next.ToString("HH");
            editor.Minute.Text=next.ToString("mm");
        }
        void AdjustNumber(TextBox t,int max,int delta){
            int n;if(int.TryParse(t.Text,out n))t.Text=((n+max+Math.Sign(delta))%max).ToString("00");
        }
        void SaveEdit(){
            var e=editor;if(e==null||e.Confirming||e.Picker!=null||stepDraft!=null)return;
            string title=e.Body.Text.Trim();
            if(title.Length==0){InvalidDraft("请先写下内容");e.Body.Focus();return;}
            var item=e.Item??new Entry();
            if(e.Timed){
                DateTime d;
                if(!ReadDraftTime(out d))return;
                if(d.Ticks!=e.Initial||item.Repeat!=e.Repeat){
                    if(e.Repeat==2)d=Entry.Weekday(d);
                    if(d.Year>9998||d<=Now){InvalidDraft("请选一个还没到的时间");return;}
                    int originalDay=item.MonthDay;
                    bool keepDay=item.Repeat==4&&e.Repeat==4&&item.Due.Date==d.Date;
                    item.Schedule(d,e.Repeat,Now);
                    if(keepDay&&originalDay>0)item.MonthDay=originalDay;
                }
                selected=item.Due.Date;agendaOffset=0;
            }else item.Untime();
            item.Text=title;
            item.Steps=e.Steps.Count==0?null:e.Steps;
            if(e.Item==null)state.Items.Add(item);
            bool move=e.Item==null||e.Zone!=item.Zone;
            int before=item.Zone;
            item.Zone=e.Zone;
            if(move){
                item.X=e.Y<0?0:e.X-CardWidth(item)/2;
                item.Y=e.Y<0?-1:Math.Max(0,e.Y-1-CardH/2);
            }
            if(!item.Done)Arrange(item.Zone,item);
            if(before!=item.Zone)Arrange(before);
            editor=null;if(panel!="lists")panel="";Commit();
        }
        void DeleteConfirm(){
            var ed=editor;
            ed.Confirming=true;
            var layer=ed.ConfirmLayer=Area(ed.Layer,0,0,W,H);
            RectAt(layer,0,0,W,H,0x102538,0,88);
            RectAt(layer,38,188,276,149,Paper,14).Effect=Shadow(15,3,.2);
            Label(layer,ed.Item.Repeat>0?"删除计划并停止后续提醒？":"删除这条计划？",56,204,231,28,15,Ink,true);
            Label(layer,ed.Item.Text,56,236,240,25,12.5,Muted);
            Word(layer,56,281,111,35,"取消",CloseEditor,Ink,Edge);
            Word(layer,179,281,115,35,"删除",()=>{state.Items.Remove(ed.Item);editor=null;Commit();},White,0xb94236);
        }
    }
}
