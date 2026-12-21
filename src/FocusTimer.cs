using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    [DataContract] sealed partial class Harvest
    {
        // Keep the local wall clock as seen at harvest, even after a timezone change.
        [DataMember] public string Id=Guid.NewGuid().ToString("N");
        [DataMember(EmitDefaultValue=false)] public string TaskId, TaskName;
        [DataMember] public long LocalTicks;
        [DataMember] public int Minutes;
        [DataMember(EmitDefaultValue=false)] public int LegacyRounds;
        public DateTime At {get{return new DateTime(LocalTicks);}}
        public int Count {get{return Partial?0:LegacyRounds>0?LegacyRounds:1;}}
    }

    [DataContract] sealed partial class FocusSession
    {
        public const int DefaultMinutes=25;
        [DataMember] public int Minutes=DefaultMinutes;
        [DataMember] public int LastFocus=DefaultMinutes;
        // Save an instant instead of decrementing a counter. Suspension, restarts
        // and late dispatcher ticks don't extend the session.
        [DataMember] long endUtc;
        [DataMember] long pausedTicks;
        [DataMember] public bool Finished;
        [DataMember] List<Harvest> harvests=new List<Harvest>();
        public IReadOnlyList<Harvest> Harvests {get{return harvests;}}
        // v1.3 kept only the last day's totals. Preserve those as a single
        // dated summary, without pretending to know individual completion times.
        [DataMember(EmitDefaultValue=false)] long statsDay;
        [DataMember(EmitDefaultValue=false)] int rounds,minutesToday;
        public bool Running {get{return Watch?watchActive&&lastStamp.HasValue:endUtc>0;}}
        public bool Paused {get{return Watch?watchActive&&!lastStamp.HasValue:pausedTicks>0;}}
        public bool InProgress {get{return Running||Paused;}}
        // v1.5 stored every 5-minute session as a break. A custom five-minute
        // focus period explicitly opts into work, including across a restart.
        [DataMember(EmitDefaultValue=false)] bool fiveMinuteWork;
        [DataMember(EmitDefaultValue=false)] public string TaskId, TaskName;
        public bool Rest {get{return !Watch&&Minutes==5&&!fiveMinuteWork;}}
        public DateTime EndsAt {get{return new DateTime(endUtc,DateTimeKind.Utc).ToLocalTime();}}
        long Duration {get{return Minutes*TimeSpan.TicksPerMinute;}}
        public int TodayCount(DateTime now){return harvests.Where(h=>h.At.Date==now.Date).Sum(h=>h.Count);}
        public int TodayMinutes(DateTime now){return harvests.Where(h=>h.At.Date==now.Date).Sum(h=>h.Minutes);}
        static bool WorkPeriod(int n){return n>=1&&n<=180;}

        [OnDeserialized] void Normalize(StreamingContext context){
            if(harvests==null)harvests=new List<Harvest>();
            if(statsDay>0&&rounds>0)
                harvests.Add(new Harvest{Id=null,LocalTicks=statsDay,Minutes=minutesToday,LegacyRounds=rounds});
            statsDay=rounds=minutesToday=0;
            harvests.RemoveAll(h=>h==null||h.LocalTicks<=0||h.LocalTicks>DateTime.MaxValue.Ticks||
                (h.LegacyRounds==0?!WorkPeriod(h.Minutes):h.LegacyRounds<1||h.Minutes<1));
            if(!WorkPeriod(LastFocus))LastFocus=DefaultMinutes;
            if(!WorkPeriod(Minutes)&&!Rest){Minutes=LastFocus;Stop();}
            if(endUtc<0||endUtc>DateTime.MaxValue.Ticks||pausedTicks<0||pausedTicks>Duration)Stop();
            if(Finished)pausedTicks=endUtc=0;
            NormalizeWatch();
            if(Running)pausedTicks=0;
        }
        long Left(DateTime now){
            if(Finished)return 0;
            if(Running)return Math.Max(0,Math.Min(Duration,endUtc-now.ToUniversalTime().Ticks));
            return Paused?pausedTicks:Duration;
        }
        public int RemainingSeconds(DateTime now){
            return (int)((Left(now)+TimeSpan.TicksPerSecond-1)/TimeSpan.TicksPerSecond);
        }
        public double Fraction(DateTime now){return Watch?(elapsed%Interval)/(double)Interval:1-Left(now)/(double)Duration;}
        public void Select(int minutes,bool work=false){
            if(!WorkPeriod(minutes))throw new ArgumentOutOfRangeException("minutes");
            Stop();
            Minutes=minutes;fiveMinuteWork=work&&minutes==5;
            if(!Rest)LastFocus=minutes;
        }
        public void Start(int minutes,DateTime now,Entry task=null,bool work=false){
            Select(minutes,work);
            if(!Rest&&task!=null){TaskId=task.Id;TaskName=task.Text;}
            endUtc=now.ToUniversalTime().Ticks+Duration;
        }
        public void Pause(DateTime now){
            if(!Running||Advance(now))return;
            if(Watch){lastStamp=null;return;}
            pausedTicks=Left(now);endUtc=0;
        }
        public void Resume(DateTime now){
            if(!Paused)return;
            if(Watch){lastStamp=Stamp();return;}
            endUtc=now.ToUniversalTime().Ticks+pausedTicks;pausedTicks=0;
        }
        public void Stop(){endUtc=pausedTicks=elapsed=0;lastStamp=null;Watch=watchActive=Finished=false;TaskId=TaskName=null;}
        public bool Advance(DateTime now){
            if(Watch){AdvanceWatch(now);return false;}
            if(!Running||Left(now)>0)return false;
            if(!Rest)harvests.Add(new Harvest{LocalTicks=EndsAt.Ticks,Minutes=Minutes,TaskId=TaskId,TaskName=TaskName});
            endUtc=0;Finished=true;
            return true;
        }
    }

    partial class Widget
    {
        Canvas focusArea;
        TextBlock focusText,focusStatus;
        Border focusProgress;
        Image focusPlant;
        int plantStage=-1,shownSeconds=-1;
        readonly BitmapSource[] plantFrames=new BitmapSource[24];
        static readonly int[] focusLengths={15,25,45,0,5};
        static readonly string[] growthZh={"小苗刚发芽","又长出两片叶子","番茄开花了","结出小青果","番茄快熟了"};
        static readonly string[] growthEn={"A little sprout peeks out","Two new leaves unfurl","The first flowers open","A tiny green tomato appears","Almost ripe!"};

        string FocusBadge(DateTime now){
            var t=state.Timer;
            if(t.Finished)return L("完成","Done");
            return t.InProgress?FocusDigits(t.Watch?t.WatchSeconds:t.RemainingSeconds(now)):L("专注","Focus");
        }
        static string FocusDigits(int seconds){
            return (seconds/60).ToString("00")+":"+(seconds%60).ToString("00");
        }
        void RefreshFocus(DateTime now){
            int before=state.Timer.Harvests.Count;
            bool completed=state.Timer.Advance(now);
            bool picked=state.Timer.Watch&&state.Timer.Harvests.Count!=before;
            if(picked)Save();
            if(completed){
                Save();
                // A simultaneous plan reminder owns the red banner and its notification.
                if(tray!=null && (!IsActive||state.Tab!=2||!IsVisible||state.Mini) &&
                    !state.Records.Any(i=>i.Ring(now))){
                    string message=state.Timer.Rest?L("休息结束，可以开始下一轮了。","Break over. Ready for another round?"):
                        L("完成 "+state.Timer.Minutes+" 分钟专注，番茄熟了。","You focused for "+state.Timer.Minutes+" minutes. Your tomato is ripe!");
                    tray.ShowBalloonTip(5000,Title+L(" · 番茄专注"," · Focus"),message,System.Windows.Forms.ToolTipIcon.Info);
                }
            }
            if((completed||picked)&&editor==null&&
                (Compact||panel=="weekly"||panel=="basket"||panel=="distribution"||panel=="actions"||panel=="pick"||panel=="garden"||panel=="gardenDay")){
                Build();if(state.Locked)SyncKey();return;
            }
            if(state.Tab!=2||focusArea==null||focusArea.Parent!=surface)return;
            if(completed||picked)DrawFocus(now);
            else if(IsVisible||InTest)UpdateFocus(now);
        }
        void FocusPage(){
            focusArea=Area(surface,0,Head,W,Foot-Head);
            DrawFocus(Now);
        }
        void DrawFocus(DateTime now){
            var t=state.Timer;var p=focusArea;
            p.Children.Clear();
            Label(p,L("番茄专注","Focus"),17,5,76,34,17,Ink,true);
            int rounds=t.TodayCount(now),minutes=t.TodayMinutes(now);
            string today=L("今日 "+rounds+" 轮  ·  "+minutes+" 分钟","Today  "+rounds+(rounds==1?" round":" rounds")+" · "+minutes+" min");
            Label(p,today,En?71:92,7,En?164:143,32,12,Muted,true,TextAlignment.Center);
            BasketButton(p);
            if(!t.InProgress){
                RectAt(p,68,43,216,29,Edge,10);
                Word(p,71,45,104,25,L("倒计时","Countdown"),()=>{t.Select(t.LastFocus,true);Commit();},t.Watch?Muted:Accent,t.Watch?Clear:White,12);
                Word(p,177,45,104,25,L("正计时","Stopwatch"),()=>{t.SelectWatch();Commit();},t.Watch?Accent:Muted,t.Watch?White:Clear,12);
            }
            focusPlant=t.InProgress?Pixel(p,null,100,36,152,104):Pixel(p,null,123,71,106,73);
            focusText=Label(p,"",20,138,W-40,56,44,Ink,true,TextAlignment.Center);
            focusText.FontFamily=NumberFont;
            if(t.Watch)focusText.FontSize=39;
            focusText.FontWeight=FontWeights.Bold;
            focusStatus=Label(p,"",8,196,W-16,23,12.5,t.Finished?Accent:Muted,true,TextAlignment.Center);
            RectAt(p,73,226,206,5,Edge,2.5);
            focusProgress=RectAt(p,73,226,0,5,Accent,2.5);
            shownSeconds=-1;
            UpdateFocus(now);

            if(t.Watch){
                int sec=t.WatchSeconds;
                if(!t.InProgress){
                    Label(p,t.Finished?L("已收获 "+sec/1500+" 颗番茄，共 "+sec/60+" 分钟",sec/1500+" harvested  ·  "+sec/60+" min logged"):
                        L("每满 25 分钟自动收获一颗番茄","One tomato every 25 minutes"),15,244,322,37,13,Muted,true,TextAlignment.Center);
                    Word(p,18,290,316,42,t.Finished?L("开始新一轮","Start again"):L("开始正计时","Start stopwatch"),()=>StartWatch(state.Current),White,Accent,14,12);
                }else{
                    RectAt(p,18,248,316,29,Pale,9);
                    Label(p,(t.Paused?L("暂停中","Paused"):L("正计时","Stopwatch"))+"  ·  "+L("本轮已收获 "+sec/1500+" 颗",sec/1500+" harvested this session"),18,248,316,29,12,Accent,true,TextAlignment.Center);
                    RunningButtons(Area(p,18,290,316,42),false);
                }
                return;
            }
            if(t.InProgress){
                RectAt(p,18,248,316,29,Pale,9);
                string label;
                if(t.Paused){
                    int percent=(int)(100*t.Fraction(now));
                    label=L("已过 "+percent+"%",percent+"% complete");
                }else{
                    bool tomorrow=t.EndsAt.Date>now.Date;
                    string end=t.EndsAt.ToString("HH:mm");
                    label=L((tomorrow?"明天 ":"")+end+" 结束",(tomorrow?"Ends tomorrow at ":"Ends at ")+end);
                }
                Label(p,(t.Rest?L("休息 ","Break "):L("专注 ","Focus "))+t.Minutes+L(" 分钟"," min")+"    ·    "+label,
                    18,248,316,29,12,Accent,true,TextAlignment.Center);
                RunningButtons(Area(p,18,290,316,42),false);
            }else{
                RectAt(p,18,244,316,36,Edge,11);
                int x=21;
                foreach(int length in focusLengths){
                    bool custom=length==0;
                    bool selected=custom?!t.Rest&&(t.Minutes==5||!focusLengths.Contains(t.Minutes)):
                        length==5?t.Rest:length==t.Minutes;
                    int width=custom?74:length==5?83:51;
                    string label=length==5?L("休息 5 分","5 min break"):
                        custom&&!selected?L("自定义","Custom"):custom&&t.Minutes==5?L("专注 5 分","Focus 5m"):
                        (custom?t.Minutes:length)+L(" 分"," min");
                    Word(p,x,247,width,30,label,()=>{
                        if(custom){OpenDuration(state.Current);return;}
                        t.Select(length);Commit();
                    },selected?Accent:Muted,selected?White:Clear,12,9,selected);
                    x+=width;
                }
                if(t.Finished){
                    Word(p,18,290,152,42,t.Rest?L("再休息 5 分钟","5 more minutes"):L("再来一轮","Another round"),()=>BeginTimer(t.Minutes,!t.Rest),Accent,Pale,13,12);
                    Word(p,180,290,154,42,t.Rest?L("专注 "+t.LastFocus+" 分钟","Focus for "+t.LastFocus+" min"):L("休息 5 分钟","Take a 5 min break"),
                        ()=>BeginTimer(t.Rest?t.LastFocus:5,t.Rest),White,Accent,13,12);
                }else Word(p,18,290,316,42,t.Rest?L("开始休息","Start break"):L("开始专注","Start focus"),()=>BeginTimer(t.Minutes,!t.Rest),White,Accent,14,12);
            }
        }
        void RunningButtons(Canvas row,bool confirm){
            var t=state.Timer;
            row.Children.Clear();
            Word(row,0,0,190,42,confirm?L("返回","Go back"):t.Paused?L("继续","Resume"):L("暂停","Pause"),()=>{
                if(confirm){RunningButtons(row,false);return;}
                if(t.Paused)t.Resume(Now);else t.Pause(Now);Commit();
            },White,Accent,14,12);
            Word(row,200,0,116,42,confirm?L("确认结束","End now"):L("结束","End"),()=>{
                if(!confirm){RunningButtons(row,true);return;}
                if(t.Watch)t.EndWatch(Now);
                else if(!t.Advance(Now))t.Stop();
                Commit();
            },confirm?0xab3634:Ink,confirm?0xffdfdc:Edge,13,12);
        }
        void UpdateFocus(DateTime now){
            var t=state.Timer;
            int seconds=t.Watch?t.WatchSeconds:t.RemainingSeconds(now);
            if(shownSeconds!=seconds){
                shownSeconds=seconds;
                double progress=t.Fraction(now);
                focusText.Text=t.Watch?WatchDigits(seconds):FocusDigits(seconds);
                focusProgress.Width=206*progress;
                bool ripe=t.Finished&&(!t.Watch||seconds>=1500);
                int stage=t.Rest?6:ripe?5:Math.Min(4,(int)(progress*5));
                if(stage!=plantStage){plantStage=stage;Array.Clear(plantFrames,0,plantFrames.Length);}
                if(t.Watch&&t.Finished)focusStatus.Text=L("专注已记录","Session logged");
                else if(t.Finished)focusStatus.Text=t.Rest?L("休息结束","Break complete"):L("专注完成，番茄熟了","Your tomato is ripe!");
                else if(t.Rest)focusStatus.Text=t.Paused?L("休息已暂停","Break paused"):L("让眼睛也休息一会儿","Give your eyes a rest");
                else if(t.Paused)focusStatus.Text=L("专注已暂停","Focus paused");
                else if(!t.Running)focusStatus.Text=L("专注一轮，等番茄成熟","Focus for a round to grow a tomato");
                else focusStatus.Text=(En?growthEn:growthZh)[stage];
                string task=t.InProgress||t.Finished?t.TaskName:state.Current?.Text;
                if(!t.Rest&&!string.IsNullOrEmpty(task)){
                    focusStatus.Text=(t.Paused?L("暂停","Paused"):t.Finished?(t.Watch?L("已记录","Logged"):L("已收获","Harvested")):L("专注","Focus"))+"  ·  "+OneLine(task);
                    var holder=(Border)focusStatus.Parent;
                    holder.Background=System.Windows.Media.Brushes.Transparent;
                    holder.IsHitTestVisible=true;holder.ToolTip=task;
                }
            }
            int index=t.Paused?0:frame/2;
            focusPlant.Source=plantFrames[index]??(plantFrames[index]=art.TomatoPlant(plantStage,index));
        }
    }
}
