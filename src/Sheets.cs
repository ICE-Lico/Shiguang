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
        Canvas Sheet(string title,double height,bool editing=false,Action onClose=null){
            var cover=Area(surface,0,0,W,H);
            KeyboardNavigation.SetTabNavigation(cover,KeyboardNavigationMode.Cycle);
            var dark=RectAt(cover,0,0,W,H,0x112b46,0,89);
            Action close=()=>{if(onClose!=null)onClose();else if(editing)CloseEditor();else Panel("");};
            if(!editing)dark.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;close();};
            var c=Area(cover,18,Math.Min((H-height)*.57,H-height-16),W-36,height);
            var card=RectAt(c,0,0,c.Width,height,Paper,17);card.Effect=Shadow(21,5,.24);
            Label(c,title,18,9,239,34,16,Ink,true);
            IconButton(c,c.Width-45,10,29,29,"close",Muted,L("关闭","Close"),close,Clear,9,15);
            return c;
        }
        void Toggle(Canvas c,int y,string name,bool on,Action click){
            var b=Hit(c,12,y,292,36,name,click);
            var a=(Canvas)b.Content;
            Label(a,name,7,0,228,36,12.5,Ink,true);
            RectAt(a,246,8,39,20,on?Accent:0xced9e2,11);
            RectAt(a,on?266:249,10,16,16,White,8).Effect=Shadow(2,.8,.14);
        }
        void Settings(){
            var c=Sheet(L("外观与设置","Settings"),438);
            Label(c,L("语言","Language"),18,43,155,20,12,Muted,true);
            RectAt(c,16,64,284,36,Edge,11);
            for(int j=0;j<2;++j){
                bool english=j==1,on=En==english;
                Word(c,19+139*j,67,138,30,english?"English":"简体中文",()=>ChangeLanguage(english),
                    on?White:Muted,on?Accent:Clear,12.5,9,on);
            }
            Label(c,L("主题","Theme"),18,105,80,21,12,Muted,true);
            Label(c,themes[state.Theme],98,105,201,21,12,Accent,true,TextAlignment.Right);
            for(int j=0;j<5;++j){
                int i=j;bool on=state.Theme==i;
                var b=Hit(c,16+57*i,127,55,54,themes[i],()=>{state.Theme=i;Commit();},on?Pale:Edge,9);
                var a=(Canvas)b.Content;
                var img=Pixel(a,ThemeFrame(i,0),3,3,49,27);
                img.Clip=new RectangleGeometry(new Rect(0,0,49,27),6,6);
                if(on){var border=RectAt(a,0,0,55,54,Clear,9,255,Accent);
                    border.BorderThickness=new Thickness(1.5);border.IsHitTestVisible=false;}
                Label(a,En?new[]{"Sea","Forest","Snow","Fuji","Stars"}[i]:i==4?"天文台":themes[i],0,30,55,23,En?11:11,on?Accent:Ink,on,TextAlignment.Center);
            }
            Label(c,L("窗口大小","Size"),18,189,63,33,12.5,Ink,true);
            RectAt(c,83,189,217,33,Edge,10);
            for(int j=0;j<3;++j){
                int i=j;bool on=state.Size==i;
                Word(c,86+71*i,192,69,27,sizes[i],()=>{state.Size=i;Resize(true);Commit();},on?White:Muted,on?Accent:Clear,12,8,on);
            }
            Toggle(c,226,L("始终置顶","Always on top"),state.Always,Pin);
            Word(c,16,264,284,32,L("迷你时钟 · 下方显示内容","Mini clock display"),()=>Panel("miniOptions"),Accent,Pale,12.5);

            Toggle(c,298,L("登录 Windows 时启动","Start with Windows"),Auto,()=>{
                try{Auto=!Auto;Build();}catch(Exception ex){MessageBox.Show(L("无法更改启动设置。\n","Could not change startup settings.\n")+ex.Message,Title);}
            });
            Word(c,16,341,139,34,L("快记快捷键","Quick add shortcut"),OpenHotkeySettings,Accent,Pale,12.5);
            Word(c,162,341,138,34,L("备份与导入","Back up & import"),OpenTransfer,Accent,Pale,12.5);
            RectAt(c,18,383,c.Width-36,1,Edge);
            Word(c,16,391,139,33,L("隐藏到托盘","Hide to tray"),()=>{Panel("");Hide();},Ink,Edge);
            Word(c,162,391,138,33,L("退出程序","Quit"),()=>Close(),Muted,Edge);
        }
        void AlertPanel(){
            var due=state.Ringing(Now);
            const int pitch=105;
            var c=Sheet(L("到时提醒 · ","Reminders · ")+due.Count,Math.Min(405,79+due.Count*pitch));
            var list=new Canvas{Width=280,Height=due.Count*pitch};
            for(int i=0;i<due.Count;i++){
                var item=due[i];int y=i*pitch;
                var row=Hit(list,0,y,207,52,item.Text+(item.Special?L(" · 查看重要日子"," · View important date"):L(" · 在计划页查看"," · Open task")),()=>{
                    if(item.Special){OpenDayEdit(item);return;}
                    state.Tab=1;panel="";Build();Edit(item,item.Zone);
                });
                Label((Canvas)row.Content,item.Text,4,0,182,26,14,Ink,true);
                Glyph((Canvas)row.Content,"right",186,6,14,Muted);
                Label((Canvas)row.Content,DateLabel(item.Due,"M月d日  HH:mm","MMM d  HH:mm")+(item.Repeat>0?"  ·  "+Rule(item.Repeat):""),4,26,191,20,12,Muted);
                bool skip=CanSkip(item);
                Word(list,212,y+(skip?0:8),64,skip?24:32,item.Special?L("知道了","Got it"):L("完成","Done"),()=>Finish(item),White,Accent,12.5);
                if(skip)Word(list,212,y+27,64,24,L("跳过","Skip"),()=>SkipOnce(item),Accent,Pale,12);
                Label(list,L("延后","Snooze"),4,y+55,En?48:39,30,En?11.5:12,Muted,true);
                int x=En?54:41;
                foreach(int delay in new[]{5,15,30,60}){
                    Word(list,x,y+55,En?51:55,30,delay==60?L("1 小时","1 hr"):delay+L(" 分"," min"),()=>Snooze(item,delay),Accent,Pale,12);
                    x+=En?56:60;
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
            public TextBox Body,Hour,Minute,Estimate;
            public Canvas Layer,ConfirmLayer,Picker,Card,Options,Footer,Frequency,Modes;
            public int Repeat;
            public RepeatRule? Cycle;
            public DateTime CycleDay;
            public Canvas CycleExtra;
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
            if(editor!=null&&editor.CycleExtra!=null){CloseCycleExtra();return;}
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
            bool switchPage=state.Tab!=1||Compact;
            bool timed=item!=null&&item.Timed;
            DateTime d=timed?item.Due:Time.Suggest(selected>=Now.Date?selected:Now.Date,Now);
            var ed=editor=new EditState{Item=item,Timed=timed,Zone=zone,Day=d.Date,X=x,Y=y,Repeat=timed?item.Repeat:0,Initial=timed?item.When:0};
            if(switchPage){state.Tab=1;panel="";Build();}
            var c=ed.Card=Sheet(item==null?L("添加计划","New task"):L("编辑计划","Edit task"),332,true);
            ed.Layer=(Canvas)c.Parent;
            ed.Cycle=item?.Cycle;ed.CycleDay=ed.Day;
            ed.Steps=item==null?new List<PlanStep>():item.CopySteps();
            var steps=Hit(c,151,9,111,29,L("拆成小步骤","Edit subtasks"),()=>OpenSteps(false),Pale,9);
            Glyph((Canvas)steps.Content,"done",8,7,15,Accent);
            ed.StepCaption=Label((Canvas)steps.Content,"",27,0,82,29,En?11.5:12,Accent,true);
            UpdateStepTitle();
            ed.Body=Input(c,17,46,282,55,item==null?"":item.Text,L("写下要做的事…","What needs doing?"),90);
            Label(c,L("所在象限","Quadrant"),18,105,116,24,12,Muted,true);
            Label(c,L("预计用时","Estimate"),143,103,68,26,11.5,Muted,true,TextAlignment.Right);
            ed.Estimate=Input(c,216,103,51,26,item!=null&&item.Estimate>0?item.Estimate.ToString():"",L("可选","Optional"),4,true);
            ed.Estimate.FontSize=12;
            ed.Estimate.TextChanged+=(s,e)=>DraftHint();
            Label(c,L("分","min"),273,103,29,26,11.5,Muted);
            var area=Area(c,16,131,284,68);
            Action render=null;render=()=>{
                area.Children.Clear();
                for(int j=0;j<4;j++){
                    int idx=j;
                    bool on=idx==ed.Zone;
                    var b=Word(area,ZoneColumn(idx)*146,idx/2*35,138,30,zones[idx],()=>{ed.Zone=idx;render();},
                        on?White:ZoneInk(idx),on?ZoneInk(idx):ZoneBg(idx),En?11.5:12.5);
                    if(on&&!En)Glyph((Canvas)b.Content,"check",7,8,13,White,2.4);
                }
            };render();
            ed.Modes=Area(c,17,205,282,36);
            var options=ed.Options=Area(c,0,248,316,145);
            RectAt(options,17,1,282,36,Pale,9);
            IconButton(options,19,1,36,36,"left",Accent,L("前一天","Previous day"),()=>ChangeDay(-1));
            IconButton(options,261,1,36,36,"right",Accent,L("后一天","Next day"),()=>ChangeDay(1));
            ed.DateButton=Hit(options,55,1,206,36,L("打开日历选择提醒日期","Choose reminder date"),OpenPicker);
            var dateArea=(Canvas)ed.DateButton.Content;
            Glyph(dateArea,"calendar",8,9,17,Accent);
            ed.DayLabel=Label(dateArea,"",25,0,157,36,13.5,Ink,true,TextAlignment.Center);
            Glyph(dateArea,"down",182,11,14,Accent,2.1);
            Label(options,L("提醒时间","Time"),18,43,75,39,12,Muted,true);
            ed.Hour=Input(options,94,44,52,36,d.ToString("HH"),L("小时","Hour"),2,true);
            Label(options,":",147,40,17,39,20,Ink,true,TextAlignment.Center);
            ed.Minute=Input(options,165,44,52,36,d.ToString("mm"),L("分钟","Minute"),2,true);
            Word(options,227,46,72,32,L("+10 分","+10 min"),()=>AddMinutes(10),Accent,Pale,12);
            ed.Hour.TextChanged+=(s,args)=>DraftHint();
            ed.Minute.TextChanged+=(s,args)=>DraftHint();
            ed.Hour.MouseWheel+=(s,e)=>AdjustNumber(ed.Hour,24,e.Delta);
            ed.Minute.MouseWheel+=(s,e)=>AdjustNumber(ed.Minute,60,e.Delta);
            ed.Frequency=Area(options,16,81,284,57);
            var footer=ed.Footer=Area(c,0,0,316,80);
            ed.Error=Label(footer,"",17,0,282,23,11.5,Muted);
            if(item!=null)IconButton(footer,17,25,39,38,"trash",0xb8463b,L("删除计划","Delete task"),DeleteConfirm,0xffe5df,10,17);
            Word(footer,77,25,85,38,L("取消","Cancel"),CloseEditor,Muted,Edge,13,10);
            Word(footer,171,25,128,38,L("保存","Save"),SaveEdit,White,Accent,13,10);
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
                var btn=Word(area,n*139+3,3,137,30,isTime?L("定时提醒","Remind me"):L("不设时间","No time"),()=>ShowMode(isTime),
                    on?Ink:Muted,on?White:Clear,12.5,9,on);
                if(isTime)Glyph((Canvas)btn.Content,"clock",En?10:16,7,16,on?Accent:Muted);
                else RectAt((Canvas)btn.Content,17,9,12,12,White,4,255,Muted);
            }
            ShowRepeat(e.Repeat);
        }
        void ShowRepeat(int repeat){
            var e=editor;e.Repeat=repeat;
            var c=e.Frequency;c.Children.Clear();
            Label(c,L("重复提醒","Repeat"),2,0,131,24,12,Muted,true);
            bool custom=repeat==Entry.Custom;
            Word(c,179,0,105,23,L("自定义…","Custom…"),OpenRepeat,custom?White:Accent,custom?Accent:Pale,12,8);
            int x=0;
            var widths=En?new[]{43,42,69,54,60}:new[]{56,47,71,47,47};
            for(int n=0;n<widths.Length;n++){
                int k=n,width=widths[n];
                Word(c,x,26,width,30,Rule(n),()=>ShowRepeat(k),k==repeat?White:Ink,k==repeat?Accent:Pale,En?11.5:12,8,k==repeat);
                x+=width+4;
            }
            DraftHint();
        }
        void DraftHint(){
            var e=editor;if(e==null||e.Error==null)return;
            e.Error.Foreground=B(Muted);e.Error.Text="";
            if(!e.Timed)return;
            if(e.Repeat==Entry.Custom&&e.Cycle.HasValue){
                var cycle=e.Cycle.Value;
                if(e.Day!=e.CycleDay){cycle.Anchor(e.Day);e.CycleDay=e.Day;e.Cycle=cycle;}
                var first=cycle.First(e.Day);
                if(!first.HasValue)InvalidDraft(L("请检查自定义重复的日期范围","Check the custom repeat dates."));
                else e.Error.Text=first.Value.Date!=e.Day.Date?DateLabel(first.Value,"'首次提醒 'yyyy.M.d","'First reminder on' MMM d, yyyy"):CycleText(cycle);
            }else if(e.Repeat==2&&Entry.Weekday(e.Day)!=e.Day){
                e.Error.Text=DateLabel(Entry.Weekday(e.Day),"'首个提醒顺延至 'M月d日' 周一'","'First reminder on' ddd, MMM d");
            }else if(e.Repeat==3)e.Error.Text=L("每周"+week[(int)e.Day.DayOfWeek]+"提醒","Every "+e.Day.DayOfWeek);
            else if(e.Repeat==4){
                int day=e.Item!=null&&e.Item.Repeat==4&&e.Day==e.Item.Due.Date?e.Item.MonthDay:e.Day.Day;
                e.Error.Text=L("每月 "+day+" 日提醒"+(day>28?"，当月没有这一天时取月末":""),
                    "Monthly on day "+day+(day>28?" or the last day if earlier":""));
            }else if(e.Repeat!=0)e.Error.Text=L("完成本次后，自动安排下一次","The next reminder is set when you finish this one.");
        }
        void InvalidDraft(string message){editor.Error.Foreground=B(0xac312f);editor.Error.Text=message;}
        void ChangeDay(int change){
            var e=editor;
            if(e.Day.AddDays(change).Year<1900||e.Day.AddDays(change).Year>9998)return;
            e.Day=e.Day.AddDays(change);
            DraftHint();
            e.DayLabel.Text=DateLabel(e.Day,"yyyy年M月d日","ddd, MMM d, yyyy")+L("  周"+week[(int)e.Day.DayOfWeek],"");
        }
        bool ReadDraftTime(out DateTime time){
            var e=editor;
            int hour,minute;
            time=e.Day.Date;
            if(!int.TryParse(e.Hour.Text,out hour)||!int.TryParse(e.Minute.Text,out minute)
                ||hour<0||minute<0||hour>23||minute>59){
                InvalidDraft(L("时间请填 00:00 到 23:59","Enter a time from 00:00 to 23:59."));
                return false;
            }
            time=time.AddHours(hour).AddMinutes(minute);
            return true;
        }
        void AddMinutes(int amount){
            DateTime draft;
            if(!ReadDraftTime(out draft))return;
            DateTime next=draft.AddMinutes(amount);
            if(next.Year>9998){InvalidDraft(L("已到可选日期上限","This is the latest available date."));return;}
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
            if(title.Length==0){InvalidDraft(L("请先写下内容","Add a task name first."));e.Body.Focus();return;}
            int estimate=0;
            if(!string.IsNullOrWhiteSpace(e.Estimate.Text)&&
               (!int.TryParse(e.Estimate.Text,out estimate)||estimate<1||estimate>1440)){
                InvalidDraft(L("预计用时请填 1～1440 分钟，或留空","Enter 1–1440 minutes or leave blank."));e.Estimate.Focus();return;
            }
            var item=e.Item??new Entry();
            if(e.Timed){
                DateTime d;
                if(!ReadDraftTime(out d))return;
                if(d.Ticks!=e.Initial||item.Repeat!=e.Repeat||(e.Repeat==Entry.Custom&&!Nullable.Equals(item.Cycle,e.Cycle))){
                    if(e.Repeat==Entry.Custom){
                        var first=e.Cycle?.First(d);
                        if(!first.HasValue){InvalidDraft(L("请检查自定义重复的日期范围","Check the custom repeat dates."));return;}
                        d=first.Value;
                    }
                    if(e.Repeat==2)d=Entry.Weekday(d);
                    if(d.Year>9998||d<=Now){InvalidDraft(L("请选一个还没到的时间","Choose a date and time in the future."));return;}
                    int originalDay=item.MonthDay;
                    bool keepDay=item.Repeat==4&&e.Repeat==4&&item.Due.Date==d.Date;
                    item.Schedule(d,e.Repeat,Now,e.Cycle);
                    if(keepDay&&originalDay>0)item.MonthDay=originalDay;
                }
                selected=item.Due.Date;agendaOffset=0;
            }else item.Untime();
            item.Text=title;item.Estimate=estimate;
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
            Label(layer,ed.Item.Repeat>0?L("删除计划并停止后续提醒？","Delete task and stop reminders?"):L("删除这条计划？","Delete this task?"),56,204,240,28,En?13.5:15,Ink,true);
            Label(layer,ed.Item.Text,56,236,240,25,12.5,Muted);
            Word(layer,56,281,111,35,L("取消","Cancel"),CloseEditor,Ink,Edge);
            Word(layer,179,281,115,35,L("删除","Delete"),()=>{state.Items.Remove(ed.Item);editor=null;Commit();},White,0xb94236);
        }
    }
}
