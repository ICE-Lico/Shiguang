using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Shiguang
{
    partial class Widget
    {
        bool CanSkip(Entry item){
            return item!=null&&!item.Special&&!item.Done&&!item.History&&item.Repeat>0&&
                item.Next(item.Due>Now?item.Due:Now).HasValue;
        }
        void SkipOnce(Entry item){
            if(!CanSkip(item)||!state.Items.Contains(item))return;
            int count;
            var next=item.Next(item.Due>Now?item.Due:Now,out count);
            if(!next.HasValue)return;
            if(item.Id==state.CurrentId)state.CurrentId=null;
            state.RemoveTop(item);
            item.MoveTo(next.Value,count,Now);
            if(panel=="actions")panel="";
            Commit();
        }

        string Rule(Entry item){return item.Cycle.HasValue?CycleText(item.Cycle.Value):Rule(item.Repeat);}
        string CycleText(RepeatRule rule){
            int unit=Math.Min(RepeatRule.Year,rule.Unit),n=rule.Every;
            string en=new[]{"day","week","month","year"}[unit];
            string zh=new[]{"天","周","个月","年"}[unit];
            string label=L((rule.After?"完成后 ":"每 ")+n+" "+zh,
                (rule.After?"After ":"Every ")+n+" "+en+(n==1?"":"s"));
            if(rule.Unit==RepeatRule.Lunar)label+=" · "+L("农历","Lunar ")+(rule.LunarMonth<0?L("闰","leap "):"")+Math.Abs(rule.LunarMonth)+"/"+rule.AnchorDay;
            if(rule.WeekMask>0){
                int mask=rule.WeekMask;
                label+=" · "+string.Join(En?" ":"",Enumerable.Range(0,7).Where(i=>(mask&(1<<i))!=0).Select(i=>week[(i+1)%7]));
            }
            if(rule.Remaining>0)label+=" · "+L("余 "+rule.Remaining+" 次",rule.Remaining+" left");
            if(rule.Until>0)label+=" · "+L("至 ","Until ")+new DateTime(rule.Until).ToString("yyyy-MM-dd");
            return label;
        }

        void CloseCycleExtra(){
            var ed=editor;
            if(ed==null||ed.CycleExtra==null)return;
            ed.Picker.Children.Remove(ed.CycleExtra);
            ed.CycleExtra=null;
        }
        Canvas CycleExtra(string title,double height){
            var cover=editor.CycleExtra=Area(editor.Picker,0,0,W,H);
            KeyboardNavigation.SetTabNavigation(cover,KeyboardNavigationMode.Cycle);
            var shade=RectAt(cover,0,0,W,H,0x112b46,0,112);
            shade.MouseLeftButtonDown+=(s,args)=>{args.Handled=true;CloseCycleExtra();};
            var c=Area(cover,18,(H-height)/2,316,height);
            RectAt(c,0,0,316,height,Paper,17).Effect=Shadow(18,4,.23);
            Label(c,title,17,7,235,34,15.5,Ink,true);
            IconButton(c,272,9,29,29,"close",Muted,L("关闭","Close"),CloseCycleExtra);
            return c;
        }
        void RepeatEndDate(DateTime current,Action<DateTime> pick){
            var c=CycleExtra(L("重复到哪一天？","Repeat through"),340);
            var month=new DateTime(current.Year,current.Month,1);
            var area=Area(c,16,49,284,277);
            Action refresh=null;
            Action<int> flip=amount=>{
                var target=month.AddMonths(amount);
                if(target.Year<1900||target.Year>9998)return;
                month=target;refresh();
            };
            refresh=()=>{
                area.Children.Clear();
                IconButton(area,0,0,29,31,"left",Accent,L("上个月","Previous month"),()=>flip(-1),Pale);
                IconButton(area,255,0,29,31,"right",Accent,L("下个月","Next month"),()=>flip(1),Pale);
                Label(area,DateLabel(month,"yyyy年M月","MMMM yyyy"),33,0,218,31,15,Ink,true,TextAlignment.Center);
                Action<DateTime> choose=day=>{CloseCycleExtra();pick(day);};
                MonthDays(Area(area,0,37,284,199),month,current,choose);
                int x=0;
                foreach(int length in new[]{1,3,12}){
                    int offset=length;
                    string s=length==12?L("一年后","+1 year"):length+L(" 个月后",length==1?" month":" months");
                    Word(area,x,244,91,32,s,()=>{
                        if(editor.Day.Year<9998)choose(editor.Day.AddMonths(offset));
                    },Accent,Pale,12);x+=96;
                }
            };
            area.MouseWheel+=(s,args)=>{flip(args.Delta>0?-1:1);args.Handled=true;};
            refresh();
        }
        void ConfirmSkip(Entry item){
            var next=item.Next(item.Due>Now?item.Due:Now);
            if(!next.HasValue)return;
            var c=CycleExtra(L("跳过本次提醒？","Skip this occurrence?"),175);
            Label(c,L("未保存的编辑会被丢弃，不计为完成。","Unsaved changes will be lost. No completion."),17,45,282,24,12,Muted);
            Label(c,DateLabel(next.Value,"'下次提醒  'yyyy年M月d日 HH:mm","'Next  'MMM d, yyyy HH:mm"),17,71,282,26,13,Ink,true);
            Word(c,16,117,119,38,L("返回","Back"),CloseCycleExtra,Ink,Edge);
            Word(c,142,117,158,38,L("确认跳过","Skip this time"),()=>{
                if(!CanSkip(item)){CloseCycleExtra();return;}
                editor=null;SkipOnce(item);
            },White,Accent);
        }
        void OpenRepeat(){
            var ed=editor;
            if(ed==null||ed.Picker!=null)return;
            var original=ed.Cycle;
            var draft=original??new RepeatRule{Every=1,
                Unit=ed.Repeat==4?RepeatRule.Month:ed.Repeat>=2?RepeatRule.Week:RepeatRule.Day,
                WeekMask=ed.Repeat==2?31:0};
            if(!original.HasValue||ed.Day!=ed.CycleDay)draft.Anchor(ed.Day);
            int unit=Math.Min(RepeatRule.Year,draft.Unit);
            int mask=draft.WeekMask>0?draft.WeekMask:1<<Column(ed.Day);
            bool after=draft.After,lunar=draft.Unit==RepeatRule.Lunar;
            int end=draft.Until>0?1:draft.Remaining>0?2:0;
            var limit=draft.Until>0?new DateTime(draft.Until):ed.Day.Year<9998?ed.Day.AddMonths(1):ed.Day;
            var moon=new RepeatRule{Unit=RepeatRule.Lunar};moon.Anchor(ed.Day);
            if(lunar)moon=draft;
            int lm=moon.LunarMonth,ld=moon.AnchorDay;
            bool leap=lm<0;

            ed.Card.Visibility=Visibility.Hidden;
            var overlay=ed.Picker=Area(ed.Layer,0,0,W,H);
            KeyboardNavigation.SetTabNavigation(overlay,KeyboardNavigationMode.Cycle);
            var shade=RectAt(overlay,0,0,W,H,0x112b46,0,91);
            shade.MouseLeftButtonDown+=(s,args)=>{args.Handled=true;DismissPicker();};
            var c=Area(overlay,18,40,316,446);
            RectAt(c,0,0,316,446,Paper,17).Effect=Shadow(17,4,.22);
            Label(c,L("自定义重复","Custom repeat"),17,8,234,32,16,Ink,true);
            IconButton(c,271,9,29,29,"close",Muted,L("取消","Cancel"),DismissPicker);
            Label(c,L("间隔","Every"),16,52,44,33,12.5,Ink,true);
            var every=Input(c,57,51,47,35,draft.Every.ToString(),L("间隔","Interval"),3,true);
            every.FontSize=15;
            var detail=Area(c,0,0,316,380);
            var counts=Area(c,16,294,282,36);
            var count=Input(counts,0,0,58,35,(draft.Remaining>0?draft.Remaining:10).ToString(),L("次数","Occurrences"),4,true);
            count.FontSize=15;
            Label(counts,L("次，含本次和跳过的周期","times, including now and skips"),68,0,214,35,12,Muted);
            var birthday=Area(c,16,178,284,36);
            Label(birthday,L("月","Month"),0,0,44,34,12,Ink,true);
            var monthBox=Input(birthday,43,0,42,35,Math.Abs(lm).ToString(),L("农历月","Lunar month"),2,true);
            Label(birthday,L("日","Day"),96,0,31,34,12,Ink,true);
            var dayBox=Input(birthday,126,0,42,35,ld.ToString(),L("农历日","Lunar day"),2,true);
            monthBox.FontSize=dayBox.FontSize=15;

            var preview=Area(c,16,342,284,45);
            RectAt(preview,0,0,284,45,Pale,10);
            var firstLabel=Label(preview,"",10,1,264,22,12,Accent,true,TextAlignment.Center);
            var secondLabel=Label(preview,"",7,21,270,21,11.5,Muted,false,TextAlignment.Center);
            Action refresh=null,draw=null;
            RepeatRule rule=new RepeatRule();
            DateTime? first=null;
            refresh=()=>{
                first=null;
                firstLabel.Foreground=B(0xb8463b);secondLabel.Text="";
                rule=new RepeatRule{Unit=lunar?RepeatRule.Lunar:unit,After=!lunar&&after};
                if(rule.After&&draft.After)rule.Sequence=draft.Sequence;
                if(!int.TryParse(every.Text,out rule.Every)||rule.Every<1||rule.Every>999){
                    firstLabel.Text=L("请输入 1～999 的间隔","Enter an interval of 1–999");return;
                }
                if(end==1)rule.Until=limit.Ticks;
                if(end==2&&(!int.TryParse(count.Text,out rule.Remaining)||rule.Remaining<1||rule.Remaining>9999)){
                    firstLabel.Text=L("次数请填 1～9999","Enter 1–9999 occurrences");return;
                }
                if(unit==RepeatRule.Week&&!after){
                    if(mask==0){firstLabel.Text=L("请至少选择一天","Select at least one weekday");return;}
                    rule.WeekMask=mask;
                }
                if(lunar){
                    int m,d;
                    if(!int.TryParse(monthBox.Text,out m)||m<1||m>12||!int.TryParse(dayBox.Text,out d)||d<1||d>30){
                        firstLabel.Text=L("请填农历 1～12 月、1～30 日","Use months 1–12 and days 1–30");return;
                    }
                    rule.LunarMonth=leap?-m:m;rule.AnchorDay=d;
                }else{
                    rule.Anchor(ed.Day);
                    if(rule.Unit==draft.Unit&&draft.AnchorDay>0&&!rule.After)rule.AnchorDay=draft.AnchorDay;
                }
                first=rule.First(ed.Day);
                if(!first.HasValue){
                    firstLabel.Text=L("此日期范围内没有提醒","No reminder within this range");
                    if(lunar)secondLabel.Text=L("请检查截止日期和农历年份（1901～2100）","Check the end date and lunar year (1901–2100)");
                    return;
                }
                firstLabel.Foreground=B(Accent);
                firstLabel.Text=DateLabel(first.Value,"'本次  'yyyy.M.d","'First  'MMM d, yyyy");
                if(lunar)firstLabel.Text+="  ·  "+LunarDate.Label(first.Value,En);
                int used;
                var next=rule.Following(first.Value,first.Value,out used);
                secondLabel.Text=rule.After?L("按完成日推算，保留原提醒时分","From completion day, same reminder time"):
                    next.HasValue?DateLabel(next.Value,"'下次  'yyyy.M.d","'Next  'MMM d, yyyy"):L("本次为最后一次","Final occurrence");
            };
            Action<Canvas,int,int,int,string[],int,Action<int>> tabs=(p,x,y,w,names,chosen,choose)=>{
                double step=(double)(w+4)/names.Length;
                for(int i=0;i<names.Length;i++){
                    int n=i;bool on=chosen==i;
                    Word(p,x+step*i,y,step-4,33,names[i],()=>{choose(n);draw();},
                        on?White:Ink,on?Accent:Edge,En&&names.Length==4?11.5:12,9,on);
                }
            };
            draw=()=>{
                var p=detail;p.Children.Clear();
                tabs(p,110,52,190,En?new[]{"Day","Week","Month","Year"}:new[]{"天","周","月","年"},unit,
                    n=>{unit=n;if(n!=RepeatRule.Year)lunar=false;});
                if(unit==RepeatRule.Week&&!after){
                    for(int j=0;j<7;j++){
                        int bit=1<<j;
                        bool on=(mask&bit)!=0;
                        Word(p,16+41*j,98,37,33,week[(j+1)%7],()=>{mask^=bit;draw();},
                            on?White:Ink,on?Accent:Edge,12,10,on);
                    }
                }else if(unit==RepeatRule.Year){
                    tabs(p,16,98,284,new[]{L("公历","Gregorian"),L("农历","Chinese lunar")},lunar?1:0,n=>lunar=n==1);
                }else{
                    var note=unit==RepeatRule.Month?L("当月没有对应日期时，在月末提醒","Shorter months use their last day."):
                        after?L("完成后才安排下一次，不会堆积提醒","The next reminder waits until you finish."):
                        L("漏掉多次提醒时，只保留最近一次","Missed reminders roll up to the latest one.");
                    Label(p,note,18,98,282,33,12,Muted);
                }
                RectAt(p,18,143,280,1,Edge);
                birthday.Visibility=lunar?Visibility.Visible:Visibility.Collapsed;
                if(lunar){
                    Label(p,L("农历日期 · 无闰月按同月，缺日取月末","Lunar date · Falls back to regular month"),18,148,284,26,12,Muted,true);
                    Word(p,197,178,103,34,L("闰月","Leap month"),()=>{leap=!leap;draw();},leap?White:Muted,leap?Accent:Edge,12);
                }else{
                    Label(p,L("重复依据","Repeat from"),18,148,281,26,12,Muted,true);
                    tabs(p,16,178,284,new[]{L("按计划日期","Scheduled date"),L("按完成日期","Completion date")},after?1:0,n=>after=n==1);
                }
                Label(p,L("结束条件","Ends"),18,218,280,26,12,Muted,true);
                tabs(p,16,247,284,new[]{L("永不结束","Never"),L("指定日期","On date"),L("限定次数","After count")},end,n=>end=n);
                counts.Visibility=end==2?Visibility.Visible:Visibility.Collapsed;
                if(end==0)Label(p,L("一直重复，直到手动取消","Repeats until you turn it off."),18,292,280,36,12,Muted);
                if(end==1)Word(p,16,294,284,35,DateLabel(limit,"'重复至  'yyyy年M月d日","'Through  'MMM d, yyyy"),
                    ()=>RepeatEndDate(limit,d=>{limit=d;draw();}),Accent,Pale,13);
                refresh();
            };
            foreach(var number in new[]{every,count,monthBox,dayBox})number.TextChanged+=(s,args)=>refresh();
            bool skip=CanSkip(ed.Item);
            Word(c,16,396,116,36,skip?L("跳过本次","Skip this time"):L("取消","Cancel"),
                ()=>{if(skip)ConfirmSkip(ed.Item);else DismissPicker();},Muted,Edge,12.5);
            Action apply=()=>{
                refresh();if(!first.HasValue)return;
                ed.Day=ed.CycleDay=first.Value;
                ed.Cycle=rule;DismissPicker();ShowRepeat(Entry.Custom);ChangeDay(0);
            };
            Word(c,140,396,160,36,L("应用并返回","Apply"),apply,White,Accent,13);
            overlay.PreviewKeyDown+=(s,args)=>{
                if(args.Key==Key.Enter&&ed.CycleExtra==null&&args.OriginalSource is TextBox){args.Handled=true;apply();}
            };
            draw();
            if(!InTest)every.Focus();
        }
    }
}
