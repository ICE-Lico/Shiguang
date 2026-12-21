using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class Widget
    {
        void TestFeatures17(){
            state.Items.Clear();state.Days.Clear();state.CurrentId=null;state.DayId=null;
            state.Tab=1;state.Theme=4;state.Mini=false;state.HideCurrent=false;
            testClock=new DateTime(2027,8,12,10,0,0);selected=lastDate=Now.Date;
            var a=new Entry{Text="Sketch the sky",Zone=1,Estimate=20};
            var b=new Entry{Text="Finish the map",Zone=2,Estimate=40};
            var c=new Entry{Text="Meeting"};
            var d=new Entry{Text="Pencil study",Zone=3};
            c.Schedule(Now.AddMinutes(37),1,Now);
            state.Items.AddRange(new[]{a,b,c,d});RefreshTime();ChangeLanguage(true);
            OpenActions(a);Tap(110,360);
            Assert(state.OnTop(a,Now)&&panel=="","task menu adds a real card to today");
            ToggleTop(b);ToggleTop(c);OpenActions(d);Tap(110,360);CheckEnglish("replaceTopEN");
            Assert(panel=="replaceTop"&&state.TodayTop(Now).Count==3,"replacement needed before adding fourth priority");
            Tap(110,322);
            Assert(state.TodayTop(Now).SequenceEqual(new[]{a,d,c})&&state.Items.Contains(b),"replace a priority without losing original card");
            Tap(54,503);Tap(288,369);
            Assert(state.TodayTop(Now).SequenceEqual(new[]{d,a,c}),"move a priority down");
            CheckEnglish("top3EN");
            Assert(Weight(a,Now,30)>PickWeight(a,Now,30),"priority boosts dice weight");
            OpenPick();RollPick(0,false,true);CheckEnglish("gapEN");
            Assert(useGap&&budget==32&&picked==a,"fit uses 37 minus five and excludes unknown durations");
            a.Estimate=33;RollPick(0,false,true);CheckEnglish("gapEmptyEN");
            Assert(picked==null,"no fitting task recommends a small step");
            RollPick(5,false);Assert(picked==d||picked==c,"manual dice allows unknown durations");
            a.Estimate=20;OpenDuration(a,45);Tap(142,378);CheckEnglish("conflictEN");
            Assert(panel=="timerConflict"&&!state.Timer.InProgress,"warn before countdown overlaps a reminder");
            Tap(220,358);
            Assert(state.Timer.Minutes==32&&state.Timer.TaskId==a.Id&&state.Timer.Running,"conflict action shortens focus without losing its link");
            state.Timer.Stop();BeginTimer(45,true,a);Tap(170,310);
            Assert(state.Timer.Minutes==45&&state.Timer.Running,"conflict action keeps full length on request");
            state.Timer.Stop();state.Tab=0;Panel("");
            Finish(c);Finish(a);Finish(d);CheckEnglish("topCompleteEN");
            Assert(state.TodayTop(Now).All(state.TopDone)&&!c.Done&&c.Due.Date==Now.Date.AddDays(1),"recurring priority completes today and renews tomorrow");
            Assert(ChildrenOf(surface).OfType<TextBlock>().Count(t=>t.Text.Contains("Meeting"))==1,"one calendar row for completed recurring priority");
            var profile=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","profile17"));
            profile.Save(state);var saved=profile.Load();
            Assert(saved.TodayTop(Now).Count==3&&saved.TodayTop(Now).All(saved.TopDone)&&saved.TopRecord(saved.TodayTop(Now).Last()).History,"daily priority order and progress survive restart");
            testClock=Now.AddDays(1);RefreshTime();
            Assert(state.TodayTop(Now).Count==0&&state.Items.Contains(b)&&state.Items.Contains(c),"midnight clears only the shortlist");
            state.Items.Clear();state.Items.Add(b);
            TestMini17(b);
            TestStopwatch17(b,profile);
            TestGarden17();
            state.Mini=false;state.Theme=0;state.Tab=0;state.GardenStyle=0;state.Timer=new FocusSession();
            state.Items.Clear();state.Days.Clear();panel="";ChangeLanguage(false);
        }

        void TestMini17(Entry task){
            var day=new Entry{Text="Perseid meteor shower",DayDate=Now.Date.AddDays(42),AutoCount=true};
            state.Days.Add(day);state.CurrentId=task.Id;
            Panel("miniOptions");CheckEnglish("miniOptionsEN");Panel("");
            state.MiniMode=4;state.Mini=true;Build();
            Assert(TaskLine&&Alternate&&!showDateNow&&Height==180,"rotate starts on the task");
            testClock=Now.AddSeconds(10);RefreshTime();
            Assert(showDateNow&&Height==180,"alternate switches to date after ten seconds");
            state.Timer.Start(25,Now);
            for(int i=0;i<=4;i++){
                state.MiniMode=i;Build();
                Assert(miniCountdown!=null&&miniCountdown.Text=="25:00"&&scene.Height==124&&Height==(i==2||i==3?212:180),
                    "unlinked countdown keeps full scenery under mini option "+i);
            }
            state.MiniMode=3;state.Timer.Start(25,Now,task);Build();CheckEnglish("miniBothEN");
            Tap(331,137);
            Assert(state.Current==null&&miniCountdown.Text=="25:00","unpin leaves countdown visible");
            state.HideCurrent=true;state.MiniMode=0;Build();testClock=Now.AddSeconds(3);RefreshTime();
            Assert(miniCountdown.Text=="24:57"&&Height==180,"1.6 hide-current preference never hides the timer");
            state.Timer.Start(5,Now);state.Timer.Pause(Now);Build();
            Assert(miniCountdown.Text.EndsWith("05:00")&&miniCountdown.Text.StartsWith("Ⅱ"),"paused break in the timer strip");
            state.Timer.Stop();Build();Assert(Height==148,"clock-only shrinks after session");
            state.HideCurrent=false;state.MiniMode=3;state.Mini=false;state.Tab=2;state.CurrentId=task.Id;Build();
        }

        void TestStopwatch17(Entry task,LocalStore profile){
            var timer=state.Timer=new FocusSession();
            timer.StartWatch();System.Threading.Thread.Sleep(60);timer.Advance(Now);timer.EndWatch(Now);
            Assert(!timer.Finished&&!timer.InProgress&&timer.Harvests.Count==0,"short live stopwatch run uses system uptime");
            long ticks=0;timer.ActiveTicks=()=>ticks;
            Action<int> pass=seconds=>{ticks+=TimeSpan.TicksPerSecond*seconds;testClock=Now.AddSeconds(seconds);RefreshTime();};
            timer.Select(25);Build();Tap(220,182);Tap(100,433);
            Assert(timer.Watch&&timer.Running&&timer.TaskId==task.Id,"start linked stopwatch from focus tab");
            testClock=Now.AddHours(1);RefreshTime();
            Assert(timer.WatchSeconds==0&&timer.Harvests.Count==0,"adjusting the system clock does not earn tomatoes");
            pass(1499);ToggleMini();Lock(true);pass(1);CheckEnglish("miniWatchEN");
            Assert(timer.Running&&timer.Harvests.Single().At==Now&&key.IsVisible&&miniCountdown.Text=="00:25:00"&&Height==212,
                "25-minute harvest keeps stopwatch, date and unlock key visible");
            PauseOnSuspend(Now);pass(1800);
            Assert(timer.Paused&&timer.WatchSeconds==1500&&miniCountdown.Text.EndsWith("00:25:00"),"suspend and idle time do not advance stopwatch");
            Lock(false);Tap(82,140);Tap(112,430);
            Assert(!state.Mini&&state.Tab==2&&timer.Running,"strip opens the paused session and resumes");
            pass(43*60+31);CheckEnglish("watchEN");
            Assert(timer.TodayCount(Now)==2&&timer.Harvests.Last().At==Now.AddMinutes(-18).AddSeconds(-31),"delayed tick credits exact lap time");
            profile.Save(state);var saved=profile.Load();
            Assert(saved.Timer.Paused&&saved.Timer.WatchSeconds==4111&&saved.MiniMode==3&&saved.Days.Count==1,"restart preserves elapsed time paused, date and mode");
            Tap(270,430);Tap(270,430);CheckEnglish("watchEndEN");
            Assert(timer.Finished&&timer.TodayCount(Now)==2&&timer.TodayMinutes(Now)==68&&timer.Harvests.Last().Partial&&
                timer.Harvests.Last().TaskId==task.Id,"68m31s yields two tomatoes and 18 additional minutes");
            Tap(280,147);CheckEnglish("basket17EN");Panel("");
            string file=System.IO.Path.Combine(profile.Folder,Guid.NewGuid().ToString("N")+".json");
            try{
                state.DataCopy().Write(file);
                var incoming=TransferData.Read(file);
                var target=new State();var merge=target.PreviewImport(incoming);
                Assert(merge.Fruits==2&&merge.PartialMinutes==18&&merge.Conflicts.Count==0,"import preview distinguishes partial time");
                target.LoadData(merge.Build());
                Assert(target.Items.Count==1&&target.Days.Single().DayDate==state.Featured.DayDate&&target.Timer.TodayMinutes(Now)==68&&
                    !target.PreviewImport(incoming).Changed,"date and stopwatch backup merge is idempotent");
                var legacy=new State();legacy.Items.Add(new Entry{Text="Legacy task"});
                var data=legacy.DataCopy();data.Format="Shiguang/1";
                Assert(target.PreviewImport(data).Added==1,"previous portable format still imports");
            }finally{if(File.Exists(file))File.Delete(file);}
            timer.StartWatch();pass(59);timer.EndWatch(Now);
            Assert(!timer.Finished&&timer.Harvests.Count==3,"59 seconds creates no phantom fruit");
            timer.StartWatch();pass(1500);timer.EndWatch(Now);
            Assert(timer.TodayCount(Now)==3&&timer.TodayMinutes(Now)==93&&timer.Harvests.Count==4,"exact lap leaves no extra record");
            timer.StartWatch();pass(61);timer.EndWatch(Now);Build();
            Assert(timer.TodayCount(Now)==3&&timer.TodayMinutes(Now)==94&&plantStage==0,"one minute counts toward garden growth only");
            var report=new WeekReport(state,Monday(Now));
            Assert(report.Minutes==94&&report.Tomatoes==3,"weekly totals include remainder minutes only once");
            gardenMonth=FirstDay(Now);CountGrowth();
            Assert(growth[Now.Day-1]==94&&gardenFruit==3,"garden totals include remainder minutes only once");
            state.Items.Clear();
            var anniversary=state.Featured;
            anniversary.AdvanceDays=1;
            anniversary.DayDate=Now.Date.AddDays(1);
            anniversary.AlertMinute=Now.Hour*60+Now.Minute+4;
            anniversary.ScheduleDay(Now);state.Mini=true;Build();
            Assert(NextReminder(Now)==anniversary,"important-date reminders affect time available for focus");
            pass(240);
            Assert(alert&&firstAlarm==anniversary&&Compact,"important-date alarm also rings on mini clock");
            Tap(310,95);
            Assert(!alert&&!anniversary.Timed&&state.Featured==anniversary&&state.Items.Count==0,"acknowledgement keeps important date out of completed tasks");
            state.Mini=false;
        }

        void TestGarden17(){
            testClock=new DateTime(2027,8,31,21,12,8);selected=lastDate=Now.Date;
            state.Timer=new FocusSession();state.Items.Clear();state.Days.Clear();state.CurrentId=null;
            state.Theme=4;state.GardenStyle=0;state.Tab=2;
            var task=new Entry{Text="Draw the moon"};
            state.Items.Add(task);state.Complete(task,Now);
            var first=FirstDay(Now);
            int[] times={175,10,25,90,180,0,70,120,190,50,0,15,120,70,200,45,25,60,90,180,120,30,170,110,20,90,0,25,190,130,80};
            for(int i=0;i<times.Length;i++){
                var start=first.AddDays(i).AddHours(9);
                int remaining=times[i];
                while(remaining>0){
                    int length=Math.Min(40,remaining);
                    state.Timer.Start(length,start,task,true);
                    state.Timer.Advance(start.AddMinutes(length));
                    remaining-=length;start=start.AddMinutes(50);
                }
            }
            state.Timer.Select(25);RefreshTime();ChangeLanguage(false);
            Tap(277,145);Tap(162,464);Shot("garden");
            Assert(panel=="garden"&&IslandStyle==4&&growth.SequenceEqual(times)&&gardenFruit==state.Timer.Harvests.Count,
                "basket opens matching garden from historical harvests");
            ChangeLanguage(true);CheckEnglish("garden-en");
            Tap(218,61);CheckEnglish("gardenThemesEN");Tap(148,372);
            Assert(panel=="garden"&&IslandStyle==3&&state.Theme==4,"separate island theme leaves clock intact");
            foreach(bool english in new[]{false,true}){
                ChangeLanguage(english);
                string path=english?@"build\postcard-en.png":@"build\postcard.png";
                using(var file=File.Create(path))WritePostcard(file);
                using(var file=File.OpenRead(path)){
                    var png=BitmapFrame.Create(file,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
                    Assert(png.PixelWidth==1032&&png.PixelHeight==1242,"high-resolution monthly postcard "+(english?"EN":"ZH"));
                }
            }
            GardenMonth(-1);
            Assert(gardenMonth==first.AddMonths(-1)&&growth.All(v=>v==0),"month navigation clears and recomputes growth");
            GardenMonth(1);GardenMonth(1);
            Assert(gardenMonth==first&&growth.SequenceEqual(times),"garden stops at current month");
            for(int theme=0;theme<5;theme++){
                foreach(var month in new[]{first,new DateTime(2027,2,1),new DateTime(2028,2,1),new DateTime(2028,4,1)}){
                    var spots=PixelArt.GardenSpots(theme,month);
                    if(spots.Length!=DateTime.DaysInMonth(month.Year,month.Month))throw new Exception("Incorrect number of garden plots");
                    for(int n=0;n<spots.Length;n++)
                        if(PlotAt(new Point(spots[n].X*284,spots[n].Y*218),spots)!=n)throw new Exception("Unreachable garden day");
                    if(PlotAt(new Point(0,0),spots)!=-1)throw new Exception("False hit in water");
                }
                state.GardenStyle=theme+1;Build();Shot("gardenTheme"+theme);
                Assert(gardenImage.Source.Width>0,"all days selectable in 28, 29, 30, 31-day months, theme "+theme);
            }
            var plots=PixelArt.GardenSpots(IslandStyle,gardenMonth);
            var plant=plots.Last();
            Assert(!OpenGardenDay(new Point(0,0),plots)&&panel=="garden"&&
                OpenGardenDay(new Point(plant.X*284,plant.Y*218),plots)&&panel=="gardenDay"&&gardenDate==Now.Date,
                "water is inert and selecting the last flower opens August 31");
            CheckEnglish("gardenDayEN");
            Assert(ChildrenOf(surface).OfType<TextBlock>().Any(t=>t.Text=="Draw the moon"),"garden day includes completed task");
            Tap(160,441);Tap(220,60);Tap(165,142);
            Assert(panel=="garden"&&state.GardenStyle==0,"switch back to clock theme");
        }
    }
}
