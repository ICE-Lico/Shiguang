using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Shiguang
{
    partial class Widget
    {
        // All picker and reminder values belong to a draft until the user saves.
        sealed class DayDraft
        {
            public Entry Original,Value;
            public bool Picker,Months,Delete,Focus;
            public DateTime Browse;
            public string Year,Hour,Minute;
        }
        DayDraft dayDraft;

        void OpenDays(){
            dayDraft=null;
            Panel("days");
        }
        void DaysPanel(){
            var c=Sheet(L("重要日子","Important dates"),412);
            Word(c,187,11,76,29,L("＋ 添加","+ Add"),()=>OpenDayEdit(null),White,Accent,12.5);
            var featured=state.Featured;
            if(featured==null){
                if(icons[0]==null)icons[0]=art.Badge(0);
                Pixel(c,icons[0],125,95,66,66);
                Label(c,L("想记住哪一天？","Which date matters to you?"),8,171,300,34,15,Ink,true,TextAlignment.Center);
                Label(c,L("生日、纪念日，或是毕业倒计时","Birthdays, anniversaries or graduation"),8,205,300,24,12,Muted,false,TextAlignment.Center);
                Word(c,57,250,202,40,L("添加第一个日子","Add your first date"),()=>OpenDayEdit(null),White,Accent);
            }else{
                Label(c,L("点图钉，选一个日子放到迷你时钟","Pin a date for the mini clock"),17,46,283,25,12,Muted);
                var list=new Canvas{Width=277,Height=state.Days.Count*68};
                int y=0;
                foreach(var day in state.Days.OrderByDescending(d=>d==featured)){
                    bool on=day==featured;
                    var date=day.NextDay(Now)??day.DayDate;
                    string when=DateLabel(date,"yyyy.M.d","MMM d, yyyy")+
                        (day.Lunar?"  ·  "+LunarDate.Label(date,En):day.Annual?L("  ·  每年","  ·  Yearly"):"");
                    var name=OneLine(day.Text);
                    var row=Area(list,0,y,277,62);
                    RectAt(row,0,0,277,62,on?Pale:Paper,12,255,on?Clear:Edge);
                    var detail=Hit(row,0,0,238,62,name+"\n"+when+(day.Timed?"\n"+L("提醒 ","Alert ")+
                        DateLabel(day.Due,"yyyy.M.d HH:mm","MMM d, yyyy HH:mm"):""),()=>OpenDayEdit(day));
                    var a=(Canvas)detail.Content;
                    Label(a,name,12,4,121,28,13.5,Ink,true);
                    Label(a,DayCount(day,Now),132,4,104,28,13,Accent,true,TextAlignment.Right);
                    if(day.Timed)Glyph(a,"bell",12,37,13,Muted);
                    Label(a,when,day.Timed?30:12,31,day.Timed?205:223,24,11.5,Muted);
                    bool shown=on&&StripMode>=2;
                    IconButton(row,241,16,30,30,"pin",shown?White:Muted,
                        shown?L("迷你时钟已选","Selected for mini clock"):L("为迷你时钟选择此日","Select for mini clock"),
                        ()=>{
                            state.DayId=day.Id;
                            // Explicitly pinning a date must also reveal it. Preserve
                            // the task strip if it was enabled, as well as rotation.
                            if(StripMode<2)state.MiniMode=StripMode==0?3:2;
                            Commit();
                        },shown?Accent:Edge,15,16);
                    y+=68;
                }
                Scroll(c,list,16,78,284,264);
                Word(c,16,359,284,36,L("设置迷你时钟显示内容","Mini clock display"),()=>Panel("miniOptions"),Accent,Pale,13);
            }
        }
        void OpenDayEdit(Entry item){
            var day=item?.Snapshot()??new Entry{Text="",DayDate=selected.Date};
            dayDraft=new DayDraft{Original=item,Value=day,Focus=item==null,
                Hour=(day.AlertMinute/60).ToString("00"),Minute=(day.AlertMinute%60).ToString("00")};
            Panel("dayEdit");
        }
        void CloseDayEdit(){
            var d=dayDraft;
            if(d!=null&&(d.Delete||d.Picker)){
                if(d.Picker&&d.Months)d.Months=false;
                else d.Picker=d.Delete=false;
                Build();return;
            }
            OpenDays();
        }
        static bool ReadAlert(DayDraft d){
            if(d.Value.AdvanceDays<0)return true;
            int h,m;
            if(!int.TryParse(d.Hour,out h)||h<0||h>23||!int.TryParse(d.Minute,out m)||m<0||m>59)return false;
            d.Value.AlertMinute=h*60+m;
            return true;
        }
        void PrepareDayAlert(DayDraft d){
            var original=d.Original;var day=d.Value;
            // Keep a snoozed or pending notification when only the label or
            // counting convention changes. The preview and save share this rule.
            if(original!=null&&original.DayDate==day.DayDate&&original.Lunar==day.Lunar&&
                original.Annual==day.Annual&&original.AdvanceDays==day.AdvanceDays&&original.AlertMinute==day.AlertMinute){
                day.When=original.When;day.Nominal=original.Nominal;day.Started=original.Started;
            }else day.ScheduleDay(Now);
        }
        void DayEditPanel(){
            var d=dayDraft;var day=d.Value;
            if(d.Picker){DayCalendar(d);return;}
            if(d.Delete){
                var confirm=Sheet(L("删除这个重要日子？","Delete this date?"),163,true,CloseDayEdit);
                Label(confirm,OneLine(day.Text),18,50,280,30,14,Ink,true);
                Word(confirm,16,106,134,40,L("取消","Cancel"),CloseDayEdit,Ink,Edge);
                Word(confirm,160,106,140,40,L("删除","Delete"),()=>{
                    state.Days.Remove(d.Original);
                    if(state.DayId==d.Original.Id)state.DayId=null;
                    dayDraft=null;panel="days";Commit();
                },White,0xb94236);
                return;
            }
            var c=Sheet(d.Original==null?L("添加重要日子","New important date"):L("编辑重要日子","Edit important date"),470,true,CloseDayEdit);
            var title=Input(c,16,46,284,38,day.Text,L("生日、毕业、旅行…","Birthday, graduation, trip…"),64);
            title.TextWrapping=TextWrapping.NoWrap;
            if(d.Focus&&!InTest)title.Loaded+=(s,e)=>title.Focus();
            d.Focus=false;
            RectAt(c,16,92,284,36,Edge,11);
            for(int i=0;i<3;i++){
                int mode=i;bool on=mode==(day.Annual?2:day.CountUp?1:0);
                Word(c,19+i*93,95,92,30,mode==2?L("每年倒数","Yearly"):mode==1?L("正数日","Count up"):L("倒数日","Countdown"),()=>{
                    day.Annual=mode==2;day.CountUp=mode==1;
                    if(mode!=0)day.AutoCount=false;
                    Build();
                },on?White:Muted,on?Accent:Clear,12.5,9);
            }
            var btn=Hit(c,16,138,183,35,L("选择公历日期","Choose Gregorian date"),()=>{
                d.Browse=new DateTime(day.DayDate.Year,day.DayDate.Month,1);d.Months=false;d.Picker=true;Build();
            },Pale,10);
            var cell=(Canvas)btn.Content;
            Glyph(cell,"calendar",11,9,16,Accent);
            Label(cell,DateLabel(day.DayDate,"yyyy年M月d日","MMM d, yyyy"),32,0,126,35,13,Ink,true,TextAlignment.Center);
            Glyph(cell,"down",157,11,13,Accent);
            for(int i=0;i<2;i++){
                bool lunar=i==1,on=lunar==day.Lunar;
                Word(c,204+i*49,138,47,35,lunar?L("农历","Lunar"):L("公历","Solar"),()=>{day.Lunar=lunar;Build();},
                    on?White:Muted,on?Accent:Edge,11.8);
            }
            string lunarLabel=LunarDate.Label(day.DayDate,En);
            var next=day.NextDay(Now);
            string target=day.Annual&&next.HasValue?DateLabel(next.Value,"'下次 'yyyy.M.d","'Next' MMM d, yyyy"):DayCount(day,Now);
            Label(c,day.Lunar?lunarLabel:day.CountUp?L("起始日期","Start date"):L("目标日期","Target date"),18,174,120,23,11.5,Muted);
            Label(c,target,134,174,164,23,11.5,Accent,true,TextAlignment.Right);
            Toggle(c,198,L("包含起始当天","Include the first day"),day.IncludeStart,()=>{day.IncludeStart=!day.IncludeStart;Build();});
            if(!day.CountUp&&!day.Annual)
                Toggle(c,234,L("到达后自动转为正数日","Count up after the date"),day.AutoCount,()=>{day.AutoCount=!day.AutoCount;Build();});
            else Label(c,day.CountUp?L("从所选日期开始累计天数","Counts the days since the selected date"):
                day.Lunar?L("每年按所选农历日期倒数","Repeats yearly on the lunar date"):
                L("每年按所选公历日期倒数","Repeats yearly on the Gregorian date"),18,235,279,31,12,Muted);
            RectAt(c,17,274,282,1,Edge);
            Glyph(c,"bell",17,287,15,Accent);
            Label(c,L("提前提醒","Remind me"),38,279,140,30,12.5,Ink,true);
            int x=16;
            foreach(int lead in new[]{-1,0,1,3,7,30}){
                int w=lead==0?67:lead==30?44:40;
                bool on=day.AdvanceDays==lead;
                string label=lead<0?L("无","Off"):lead==0?L("当天","On date"):lead+L("天","d");
                Word(c,x,312,w,29,label,()=>{day.AdvanceDays=lead;Build();},on?White:Muted,on?Accent:Edge,12);
                x+=w+4;
            }
            var note=Label(c,"",17,383,282,25,11.5,Muted);
            Action<string> error=text=>{note.Text=text;note.Foreground=B(0xac312f);};
            Action preview=()=>{
                note.Text="";note.Foreground=B(Muted);
                if(day.Lunar&&(lunarLabel.Length==0||!next.HasValue)){
                    error(L("此日期超出农历支持范围","Outside the supported lunar calendar."));return;
                }
                if(day.AdvanceDays<0)return;
                if(!ReadAlert(d)){error(L("时间请填 00:00～23:59","Enter a time from 00:00 to 23:59."));return;}
                PrepareDayAlert(d);
                if(day.Ring(Now)){note.Text=L("正在提醒，返回提醒页处理","Active alert. Open Reminders to dismiss it.");return;}
                if(!day.Timed){note.Text=L("提醒时间已过，不再提醒","Reminder has passed. No alert scheduled.");return;}
                bool passed=next.HasValue&&day.Due.Date.AddDays(day.AdvanceDays)>next.Value;
                note.Text=(passed?L("本次已过，下次 ","Passed. Next "):L("提醒时间 ","Alert "))+DateLabel(day.Due,"yyyy.M.d  HH:mm","MMM d, yyyy  HH:mm");
            };
            title.TextChanged+=(s,e)=>{day.Text=title.Text;preview();};
            Action save=()=>{
                if(string.IsNullOrWhiteSpace(day.Text)){error(L("请填写日子名称","Enter a name."));title.Focus();return;}
                if(!ReadAlert(d)||!day.ValidDay()||!next.HasValue){preview();return;}
                day.Text=day.Text.Trim();
                PrepareDayAlert(d);
                if(d.Original==null)state.Days.Add(day);
                else state.Days[state.Days.IndexOf(d.Original)]=day;
                dayDraft=null;panel="days";Commit();
            };
            KeyEventHandler enter=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;save();}};
            title.PreviewKeyDown+=enter;
            if(day.AdvanceDays>=0){
                Label(c,L("提醒时间","Time"),18,348,120,34,12,Muted,true);
                var hour=Input(c,155,348,58,35,d.Hour,L("小时","Hour"),2,true);
                Label(c,":",213,346,28,35,16,Ink,true,TextAlignment.Center);
                var minute=Input(c,241,348,58,35,d.Minute,L("分钟","Minute"),2,true);
                hour.TextChanged+=(s,e)=>{d.Hour=hour.Text;preview();};
                minute.TextChanged+=(s,e)=>{d.Minute=minute.Text;preview();};
                hour.PreviewKeyDown+=enter;minute.PreviewKeyDown+=enter;
            }else Label(c,L("仅记录天数，不发送提醒","Track the days without an alert"),17,349,282,29,12,Muted);
            preview();
            if(d.Original!=null)IconButton(c,16,413,40,40,"trash",0xb8463b,L("删除日子","Delete date"),()=>{d.Delete=true;Build();},0xffe5df);
            Word(c,76,413,89,40,L("取消","Cancel"),CloseDayEdit,Muted,Edge);
            Word(c,173,413,127,40,L("保存","Save"),save,White,Accent);
        }
        void DayCalendar(DayDraft d){
            var c=Sheet(L("选择公历日期","Choose Gregorian date"),368,false,CloseDayEdit);
            Action<int> step=n=>{
                var source=d.Browse;
                int year;
                if(d.Months&&int.TryParse(d.Year,out year)&&year>=1900&&year<=9998)
                    source=new DateTime(year,d.Browse.Month,1);
                var target=source.AddMonths(d.Months?n*12:n);
                if(target.Year<1900||target.Year>9998)return;
                d.Browse=target;d.Year=target.Year.ToString();Build();
            };
            IconButton(c,16,48,34,32,"left",Accent,d.Months?L("上一年","Previous year"):L("上个月","Previous month"),()=>step(-1),Pale);
            IconButton(c,266,48,34,32,"right",Accent,d.Months?L("下一年","Next year"):L("下个月","Next month"),()=>step(1),Pale);
            c.MouseWheel+=(s,e)=>{step(e.Delta>0?-1:1);e.Handled=true;};
            if(d.Months){
                Label(c,L("年份","Year"),72,47,47,34,12.5,Muted,true);
                var year=Input(c,117,46,82,35,d.Year,L("年份","Year"),4,true);
                year.TextChanged+=(s,e)=>d.Year=year.Text;
                var tip=Label(c,L("输入年份，再点选月份","Enter a year and select a month"),16,284,284,26,12,Muted,false,TextAlignment.Center);
                Action<int> jump=m=>{
                    int n;
                    if(!int.TryParse(year.Text,out n)||n<1900||n>9998){
                        tip.Text=L("年份范围为 1900～9998","Enter a year from 1900 to 9998.");
                        tip.Foreground=B(0xac312f);year.Focus();year.SelectAll();return;
                    }
                    d.Browse=new DateTime(n,m,1);d.Months=false;Build();
                };
                year.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;jump(d.Browse.Month);}};
                for(int i=0;i<12;i++){
                    int m=i+1;
                    Word(c,17+i%4*72,102+i/4*59,66,47,DateLabel(new DateTime(2000,m,1),"M月","MMM"),()=>jump(m),Accent,Pale);
                }
                if(!InTest)year.Loaded+=(s,e)=>{year.Focus();year.SelectAll();};
            }else{
                var title=Hit(c,54,46,208,35,L("选择年月","Choose month and year"),()=>{
                    d.Year=d.Browse.Year.ToString();d.Months=true;Build();
                });
                Label((Canvas)title.Content,DateLabel(d.Browse,"yyyy年M月","MMMM yyyy"),0,0,193,35,15,Ink,true,TextAlignment.Center);
                Glyph((Canvas)title.Content,"down",181,11,13,Muted);
                var grid=Area(c,18,91,280,d.Value.Lunar?201:209);
                MonthDays(grid,d.Browse,d.Value.DayDate,date=>{d.Value.DayDate=date;d.Picker=false;Build();});
                if(d.Value.Lunar){
                    var first=d.Browse.AddDays(-Column(d.Browse));
                    var detail=Label(c,L("悬停查看对应的农历日期","Hover over a day for its lunar date"),16,293,284,22,11.5,Muted,false,TextAlignment.Center);
                    int i=0;
                    foreach(var button in grid.Children.OfType<Button>()){
                        var date=first.AddDays(i++);
                        var lunar=LunarDate.Label(date,En);
                        button.MouseEnter+=(s,e)=>detail.Text=DateLabel(date,"yyyy.M.d","MMM d, yyyy")+"  ·  "+
                            (lunar.Length>0?lunar:L("超出农历范围","Out of range"));
                    }
                }
            }
            Word(c,16,317,94,35,L("今天","Today"),()=>{
                d.Value.DayDate=Now.Date;d.Picker=d.Months=false;Build();
            },Accent,Pale);
            Word(c,120,317,180,35,d.Months?L("返回选日期","Back to calendar"):L("选择年月","Choose month and year"),()=>{
                d.Year=d.Browse.Year.ToString();d.Months=!d.Months;Build();
            },Accent,Pale,12.5);
        }
    }
}
