using System;
using System.IO;
using System.Linq;
using System.Windows.Automation;
using System.Windows.Controls;

namespace Shiguang
{
    partial class Widget
    {
        static Entry RepeatSample(DateTime first,RepeatRule cycle){
            var item=new Entry{Text="Recurring"};
            if(cycle.Unit>=RepeatRule.Month&&cycle.AnchorDay==0)cycle.Anchor(first);
            item.Schedule(first,Entry.Custom,first.AddHours(-1),cycle);
            return item;
        }
        void TestRepeatRules(){
            var start=new DateTime(2028,1,3,9,20,0); // Monday.
            var data=new State{Language=1};
            var daily=RepeatSample(start,new RepeatRule{Unit=RepeatRule.Day,Every=3,Remaining=4});
            data.Items.Add(daily);
            Assert(daily.Next(start)==start.AddDays(3)&&daily.Next(start.AddDays(7))==start.AddDays(9)&&
                daily.Next(start.AddDays(9))==null,"every-third-day recurrence, finite count includes first");
            Assert(!daily.Occurs(start.Date.AddDays(1))&&daily.Occurs(start.Date.AddDays(9))&&
                !daily.Occurs(start.Date.AddDays(12)),"calendar respects finite custom repeats");
            Assert(daily.Advance(start.AddDays(7))&&daily.Due==start.AddDays(6)&&daily.Cycle.Value.Remaining==2&&
                !daily.Advance(start.AddDays(7)),"missed occurrences consume count once");
            daily.Postpone(daily.Due,60);
            data.AddTop(daily,start.AddDays(6));
            data.Complete(daily,daily.Due);
            Assert(data.TopDone(daily)&&daily.Due==start.AddDays(9)&&daily.Cycle.Value.Remaining==1&&
                data.Items.Single(i=>i.History).Cycle.Value.Remaining==2,"snooze preserves cadence and the recurring history snapshot");
            data.Complete(daily,daily.Due);
            Assert(daily.Done&&data.Items.Count(i=>i.Done)==2,"last scheduled round closes the card with no duplicate");
            var closed=RepeatSample(start,new RepeatRule{Every=2,Until=start.Date.AddDays(5).Ticks});
            closed.Advance(start.AddDays(1000));
            Assert(closed.Due==start.AddDays(4)&&closed.Next(closed.Due)==null,"an expired series keeps only its final due reminder");

            var weekly=RepeatSample(start.AddDays(1),new RepeatRule{Unit=RepeatRule.Week,Every=2,WeekMask=21});
            Assert(weekly.Due==start.AddDays(2)&&weekly.Next(weekly.Due)==start.AddDays(4)&&
                weekly.Next(start.AddDays(4))==start.AddDays(14)&&weekly.Next(start.AddDays(14))==start.AddDays(16),
                "first date rolls forward to Wednesday and preserves Monday-based alternate weeks");
            bool schedule=true;
            for(int n=2;n<366;n++){
                var d=start.Date.AddDays(n);
                bool active=(n/7)%2==0&&(n%7==0||n%7==2||n%7==4);
                schedule&=weekly.Occurs(d)==active;
            }
            Assert(schedule,"multi-day weekly projection matches all 364 dates across a year");
            weekly.Advance(start.AddDays(24));
            Assert(weekly.Due==start.AddDays(18)&&weekly.Next(weekly.Due)==start.AddDays(28),"alternate weeks catch up to last selected day");
            var relative=RepeatSample(start,new RepeatRule{Every=3,After=true,Remaining=2});
            Assert(!relative.Occurs(start.Date.AddDays(3))&&!relative.Advance(start.AddDays(60)),
                "completion-based tasks never auto-advance or promise future dates");
            data.Items.Add(relative);data.Complete(relative,start.AddDays(2).AddHours(8));
            Assert(relative.Due==start.AddDays(5)&&relative.Cycle.Value.Remaining==1,
                "completion date sets interval and retains the original reminder time");
            var early=RepeatSample(start.AddDays(9),new RepeatRule{Unit=RepeatRule.Week,Every=2,After=true});
            data.Complete(early,start);
            Assert(early.Due==start.AddDays(14),"early completion anchors to the real completion date");
            var earlyState=new State();
            var exactEarly=RepeatSample(start.AddDays(3),new RepeatRule{Every=3,After=true});
            earlyState.Items.Add(exactEarly);earlyState.Complete(exactEarly,start);
            Assert(exactEarly.Due==start.AddDays(3)&&earlyState.On(start).Single().History&&
                earlyState.On(exactEarly.Due).Count()==1,"early completion does not duplicate the scheduled date");
            earlyState.Complete(exactEarly,exactEarly.Due);
            Assert(earlyState.Items.Count(t=>t.History)==2,"consecutive rounds with matching due dates count separately");
            var monthly=RepeatSample(new DateTime(2028,1,31,18,0,0),new RepeatRule{Every=1,Unit=RepeatRule.Month});
            data.Complete(monthly,monthly.Due);
            Assert(monthly.Due==new DateTime(2028,2,29,18,0,0)&&monthly.Next(monthly.Due)==new DateTime(2028,3,31,18,0,0),
                "custom month-end recovers original 31st");
            var leap=RepeatSample(new DateTime(2028,2,29,8,0,0),new RepeatRule{Every=1,Unit=RepeatRule.Year});
            Assert(leap.Next(leap.Due)==new DateTime(2029,2,28,8,0,0)&&leap.Occurs(new DateTime(2032,2,29)),
                "annual Gregorian date resumes February 29");

            var festival=LunarDate.From(2026,8,15).Value;
            var lunar=RepeatSample(festival.AddHours(10),new RepeatRule{Unit=RepeatRule.Lunar,Every=1});
            Assert(LunarDate.Label(festival,false)=="农历八月十五"&&LunarDate.Label(festival,true)=="Lunar 8/15"&&
                lunar.Next(lunar.Due)==LunarDate.From(2027,8,15).Value.AddHours(10),
                "lunar birthdays and bilingual labels");
            var extra=LunarDate.From(2025,6,20,true).Value;
            Assert(LunarDate.Label(extra,false)=="农历闰六月二十"&&
                LunarDate.From(2026,6,20,true)==LunarDate.From(2026,6,20),"leap lunar months fall back to regular month when absent");
            bool exact=true;
            for(DateTime date=new DateTime(1902,1,1);date.Year<2100;date=date.AddDays(29)){
                int y,m,d;bool isLeap;
                exact&=LunarDate.Try(date,out y,out m,out d,out isLeap)&&LunarDate.From(y,m,d,isLeap)==date;
            }
            Assert(exact&&LunarDate.Label(new DateTime(1800,1,1),false)==""&&LunarDate.From(2101,1,1)==null,
                "lunar round-trip across the supported calendar and clean out-of-range behavior");
            var max=RepeatSample(new DateTime(9998,12,31),new RepeatRule{Every=999});
            Assert(!max.Next(max.Due).HasValue&&!max.Advance(DateTime.MaxValue),"custom date arithmetic stops at the calendar boundary");
            var tmp=new LocalStore(Path.Combine(Environment.CurrentDirectory,"build","custom-repeat"));
            var archive=new State();archive.Items.AddRange(new[]{weekly,relative,lunar,monthly});
            archive.InitTracking();tmp.Save(archive);
            var restored=tmp.Load();restored.InitTracking();
            Assert(!restored.PreviewImport(archive.DataCopy()).Changed&&restored.Items[2].Next(lunar.Due)==lunar.Next(lunar.Due),
                "custom repeat intervals, weekdays and lunar dates persist through local save and export");
            var spec=archive.Items[0].Cycle.Value;spec.Every=3;archive.Items[0].Cycle=spec;
            Assert(restored.PreviewImport(archive.DataCopy()).Updated==1,"changing only the recurrence is an importable edit");
            spec.WeekMask=0;archive.Items[0].Cycle=spec;
            bool invalid=false;try{archive.DataCopy().Check();}catch(InvalidDataException){invalid=true;}
            Assert(invalid,"empty custom weekday mask rejected on import");
            relative.Untime();Assert(!relative.Cycle.HasValue&&relative.Repeat==0,"removing a reminder clears its custom recurrence");
        }

        void TestRepeat17(){
            TestRepeatRules();
            var now=new DateTime(2028,1,3,9,0,0);
            testClock=now;selected=lastDate=now.Date;
            state.Timer=new FocusSession();state.Items.Clear();state.Days.Clear();
            state.Locked=false;state.Mini=false;state.Tab=1;state.Theme=3;panel="";
            ChangeLanguage(false);RefreshTime();Build();
            Edit(null,0);editor.Body.Text="练习发音";ShowMode(true);
            Tap(259,371);
            Assert(editor.Picker!=null,"editor opens custom repeat without losing the draft");
            Func<string,TextBox> number=name=>ChildrenOf(editor.Picker).OfType<TextBox>().Single(t=>AutomationProperties.GetName(t)==name);
            Tap(198,107);Tap(133,155);Tap(215,155);
            Tap(268,303);
            number("间隔").Text="2";number("次数").Text="4";
            Shot("repeatWeeks");
            Tap(260,452);Shot("repeatCustom");
            Assert(editor.Repeat==Entry.Custom&&editor.Cycle.Value.Every==2&&editor.Cycle.Value.WeekMask==21,
                "weekday selection and interval return to the open plan");
            Tap(243,463);
            var task=state.Items.Single();
            Assert(task.Due==now.AddMinutes(10)&&task.Cycle.Value.Remaining==4,"save custom repeat from editor");
            state.AddTop(task,now);state.CurrentId=task.Id;
            testClock=task.Due;RefreshTime();Panel("alerts");Shot("repeatAlert");Tap(271,287);
            Assert(task.Due==now.AddMinutes(10).AddDays(2)&&task.Cycle.Value.Remaining==3&&
                !alert&&!task.Done&&state.Items.Count==1&&state.Current==null&&!state.OnTop(task,Now),
                "skip from reminder advances once without a completed entry or stale pin");
            Edit(task,task.Zone);OpenRepeat();Tap(89,453);
            Assert(editor.CycleExtra!=null,"draft changes are protected before skipping from the repeat sheet");
            CloseEditor();CloseEditor();CloseEditor();
            Assert(editor==null&&task.Cycle.Value.Remaining==3,"escape sequence leaves the live recurrence intact");
            task.Text="Practice";ChangeLanguage(true);
            Edit(task,task.Zone);OpenRepeat();CheckEnglish("repeatWeeksEN");
            Tap(174,303);Tap(142,352);CheckEnglish("repeatEndEN");
            Assert(editor.CycleExtra!=null,"repeat end date opens a small calendar");
            CloseEditor();
            Tap(294,110);Tap(242,151);CheckEnglish("repeatLunarEN");
            number("Lunar month").Text="8";number("Lunar day").Text="15";
            Tap(237,447);Tap(242,467);
            Assert(editor!=null,"a first reminder beyond the end date stays editable");
            Tap(80,303);Tap(240,448);
            Assert(editor.Cycle.Value.Unit==RepeatRule.Lunar&&LunarDate.Label(editor.Day,false)=="农历八月十五","direct lunar date entry selects next matching birthday");
            SaveEdit();Assert(task.Repeat==Entry.Custom&&task.Cycle.Value.LunarMonth==8,"annual lunar recurrence saves");
            Edit(task,task.Zone);OpenRepeat();Tap(149,105);Tap(246,234);CheckEnglish("repeatAfterEN");
            Tap(236,448);Tap(116,405);SaveEdit();
            Assert(task.Repeat==1&&!task.Cycle.HasValue,"switching back to a preset drops the custom rule");
            state.Items.Clear();state.CurrentId=null;state.Theme=0;state.Tab=0;panel="";ChangeLanguage(false);
        }
    }
}
