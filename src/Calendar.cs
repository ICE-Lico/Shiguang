using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace Shiguang
{
    partial class Widget
    {
        double agendaOffset;
        int browseYear;
        void SelectDate(DateTime day){
            selected=day.Date;agendaOffset=0;panel="";Build();
        }
        void StepMonth(int amount){
            if(amount<0 && selected.Year<=1900 && selected.Month==1)return;
            if(amount>0 && selected.Year>=9998 && selected.Month==12)return;
            var day=selected.AddMonths(amount);
            SelectDate(day.Year==Now.Year && day.Month==Now.Month?Now:day);
        }
        static int Column(DateTime d){return ((int)d.DayOfWeek+6)%7;}
        void CalendarPage(){
            var body=Area(surface,0,Head,W,Foot-Head);
            var top=state.TodayTop(Now);
            bool priority=selected==Now.Date&&top.Count>0;
            var cal=Area(body,0,0,W,priority?203:246); cal.Background=Brushes.Transparent;
            cal.MouseWheel+=(s,e)=>{StepMonth(e.Delta>0?-1:1);e.Handled=true;};
            var title=Hit(cal,10,6,135,32,L("选择年月","Choose month and year"),()=>{browseYear=selected.Year;Panel("months");});
            var titleC=(Canvas)title.Content;
            var monthTitle=Label(titleC,DateLabel(selected,"yyyy年M月","MMM yyyy"),7,0,107,32,17.5,Ink,true);
            monthTitle.Measure(new Size(107,32));
            Glyph(titleC,"down",13+monthTitle.DesiredSize.Width,10,13,Muted,2.2);
            IconButton(cal,118,9,28,26,"flag",Accent,L("重要日子","Important dates"),OpenDays,Pale,9,15);
            var report=Hit(cal,151,9,64,26,L("查看周报","Weekly report"),OpenWeekly,Pale,9);
            var badge=(Canvas)report.Content;
            RectAt(badge,8,13,3,6,Accent,1);
            RectAt(badge,13,7,3,12,Accent,1);
            RectAt(badge,18,10,3,9,Accent,1);
            Label(badge,L("周报","Week"),23,0,36,26,12,Accent,true,TextAlignment.Center);
            Word(cal,221,9,48,26,L("今天","Today"),()=>SelectDate(Now),Accent,Pale,12,9);
            IconButton(cal,277,6,30,32,"left",Ink,L("上个月","Previous month"),()=>StepMonth(-1));
            IconButton(cal,308,6,30,32,"right",Ink,L("下个月","Next month"),()=>StepMonth(1));
            MonthDays(Area(cal,15,42,322,priority?158:200),selected,selected,SelectDate);
            if(priority){TopAgenda(body,top);return;}
            RectAt(body,17,247,W-34,1,Edge);
            var dayItems=state.On(selected).ToList();
            string dayText=selected==Now.Date?L("今日计划","Today's tasks"):DateLabel(selected,"M月d日'的计划'","'Tasks for' MMM d");
            Glyph(body,"calendar",17,258,17,Accent);
            Label(body,dayText,40,250,165,32,14,Ink,true);
            if(dayItems.Count==0){
                if(icons[2]==null)icons[2]=art.Badge(2);
                Pixel(body,icons[2],93,297,29,29);
                Label(body,selected==Now.Date?L("今天没有定时计划","Nothing scheduled today"):L("这天没有定时计划","Nothing scheduled"),133,283,185,58,12.5,Muted);
            }else{
                int done=dayItems.Count(i=>i.Done);
                Label(body,done+" / "+dayItems.Count+L(" 已完成"," done"),196,251,137,30,12,Muted,true,TextAlignment.Right);
                var list=new Canvas{Width=W-22,Height=dayItems.Count*32};
                for(int n=0;n<dayItems.Count;++n){
                    var item=dayItems[n];int y=n*32;
                    bool late=item.Ring(Now);
                    int tone=item.Done?Muted:late?0xae3533:Accent;
                    var row=Area(list,1,y,325,32);
                    row.Background=Brushes.Transparent;
                    row.ToolTip=item.Text+(item.Repeat>0?" · "+Rule(item):"");
                    if(item.Done)Glyph(row,"done",6,8,16,Muted);
                    else if(late)Glyph(row,"bell",6,8,16,tone);
                    else RectAt(row,10,12,8,8,Accent,4);
                    Label(row,item.Due.ToString("HH:mm"),30,0,53,32,13.7,tone,true);
                    var text=Label(row,item.Text,84,0,item.Repeat>0?211:235,32,13,item.Done?Muted:Ink);
                    if(item.Done)text.TextDecorations=TextDecorations.Strikethrough;
                    if(item.Repeat>0)Glyph(row,"repeat",302,8,15,tone);
                }
                Scroll(body,list,10,281,W-20,65,agendaOffset,v=>agendaOffset=v);
            }
        }
        void MonthDays(Canvas grid,DateTime month,DateTime chosen,Action<DateTime> choose){
            var start=new DateTime(month.Year,month.Month,1);
            var first=start.AddDays(-Column(start));
            var markers=state.Items.Where(i=>i.Timed&&!i.Done).ToArray();
            double col=grid.Width/7;
            int rows=(Column(start)+DateTime.DaysInMonth(start.Year,start.Month)>35)?6:5;
            double pitch=(grid.Height-23)/rows;
            for(int i=0;i<7;i++){
                Label(grid,week[(i+1)%7],i*col,0,col,20,11.8,i>=5?Accent:Muted,true,TextAlignment.Center);
            }
            for(int i=0;i<rows*7;i++){
                DateTime day=first.AddDays(i);
                bool on=day==chosen,today=day==Now.Date,same=day.Month==month.Month;
                int count=markers.Count(entry=>entry.Occurs(day));
                var b=Hit(grid,i%7*col,23+i/7*pitch,col,pitch,"",()=>{if(day.Year>=1900 && day.Year<=9998) choose(day);});
                string hint=DateLabel(day,"yyyy年M月d日","MMM d, yyyy");
                if(count>0)hint+=L("，"+count+" 条提醒",", "+count+(count==1?" reminder":" reminders"));
                System.Windows.Automation.AutomationProperties.SetName(b,hint);
                var cell=(Canvas)b.Content;
                double dim=Math.Min(pitch-1,rows==6?28:31), cy=(pitch-dim)/2;
                if(on || today){
                    var box=RectAt(cell,(col-dim)/2,cy,dim,dim,on?Warm:Pale,dim*.4);
                    if(today&&!on){box.BorderBrush=B(Accent);box.BorderThickness=new Thickness(1);}
                }
                int textColor=on?(state.Theme==2||alert?White:0x453617):!same? (alert?0xba8581:0xacbbc8):i%7>=5?Accent:Ink;
                Label(cell,day.Day.ToString(),0,count>0?-2.3:-.6,col,pitch,on?15.5:14.3,textColor,on||today,TextAlignment.Center);
                if(count>0){
                    int dots=Math.Min(3,count);
                    for(int d=0;d<dots;d++)
                        RectAt(cell,col/2-(dots*5-2)/2.0+d*5,pitch/2+7.3,3.2,3.2,on?textColor:Accent,2);
                }
            }
        }
        void Check(Canvas p,double x,double y,Entry item){
            var b=Hit(p,x,y,29,29,item.Done?L("恢复","Restore"):L("标为完成","Mark as done"),()=>Finish(item));
            var c=(Canvas)b.Content;
            var circle=RectAt(c,7,7,15,15,item.Done?Accent:Clear,8,255,item.Done?Accent:Muted);
            if(item.Done)Glyph(c,"check",8,8,13,White,2.5);
        }
        void MonthPanel(){
            var c=Sheet(L("选择年月","Choose month and year"),251);
            IconButton(c,26,58,34,31,"left",Ink,L("上一年","Previous year"),()=>{browseYear=Math.Max(1900,browseYear-1);Build();},Pale);
            Label(c,browseYear+L(" 年",""),65,56,c.Width-130,33,17,Ink,true,TextAlignment.Center);
            IconButton(c,c.Width-60,58,34,31,"right",Ink,L("下一年","Next year"),()=>{browseYear=Math.Min(9998,browseYear+1);Build();},Pale);
            for(int i=0;i<12;++i){
                int m=i+1;
                bool on=selected.Year==browseYear && selected.Month==m;
                Word(c,18+(i%4)*71,103+i/4*44,65,36,DateLabel(new DateTime(browseYear,m,1),"M月","MMM"),()=>{
                    SelectDate(new DateTime(browseYear,m,Math.Min(selected.Day,DateTime.DaysInMonth(browseYear,m))));
                },on?White:Ink,on?Accent:Pale);
            }
        }
    }
}
