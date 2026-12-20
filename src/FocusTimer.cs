using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    [DataContract] sealed class Harvest
    {
        // Keep the local wall clock as seen at harvest, even after a timezone change.
        [DataMember] public long LocalTicks;
        [DataMember] public int Minutes;
        [DataMember(EmitDefaultValue=false)] public int LegacyRounds;
        public DateTime At {get{return new DateTime(LocalTicks);}}
        public int Count {get{return LegacyRounds>0?LegacyRounds:1;}}
    }

    [DataContract] sealed class FocusSession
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
        public bool Running {get{return endUtc>0;}}
        public bool Paused {get{return pausedTicks>0;}}
        public bool InProgress {get{return Running||Paused;}}
        public bool Rest {get{return Minutes==5;}}
        public DateTime EndsAt {get{return new DateTime(endUtc,DateTimeKind.Utc).ToLocalTime();}}
        long Duration {get{return Minutes*TimeSpan.TicksPerMinute;}}
        public int TodayCount(DateTime now){return harvests.Where(h=>h.At.Date==now.Date).Sum(h=>h.Count);}
        public int TodayMinutes(DateTime now){return harvests.Where(h=>h.At.Date==now.Date).Sum(h=>h.Minutes);}
        static bool WorkPeriod(int n){return n==15||n==25||n==45;}

        [OnDeserialized] void Normalize(StreamingContext context){
            if(harvests==null)harvests=new List<Harvest>();
            if(statsDay>0&&rounds>0)
                harvests.Add(new Harvest{LocalTicks=statsDay,Minutes=minutesToday,LegacyRounds=rounds});
            statsDay=rounds=minutesToday=0;
            harvests.RemoveAll(h=>h==null||h.LocalTicks<=0||h.LocalTicks>DateTime.MaxValue.Ticks||
                (h.LegacyRounds==0?!WorkPeriod(h.Minutes):h.LegacyRounds<1||h.Minutes<1));
            if(!WorkPeriod(LastFocus))LastFocus=DefaultMinutes;
            if(!WorkPeriod(Minutes)&&!Rest){Minutes=LastFocus;Stop();}
            if(endUtc<0||endUtc>DateTime.MaxValue.Ticks||pausedTicks<0||pausedTicks>Duration)Stop();
            if(Finished)pausedTicks=endUtc=0;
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
        public double Fraction(DateTime now){return 1-Left(now)/(double)Duration;}
        public void Select(int minutes){
            if(!WorkPeriod(minutes)&&minutes!=5)throw new ArgumentOutOfRangeException("minutes");
            Stop();
            Minutes=minutes;
            if(!Rest)LastFocus=minutes;
        }
        public void Start(int minutes,DateTime now){
            Select(minutes);
            endUtc=now.ToUniversalTime().Ticks+Duration;
        }
        public void Pause(DateTime now){
            if(!Running||Advance(now))return;
            pausedTicks=Left(now);endUtc=0;
        }
        public void Resume(DateTime now){
            if(!Paused)return;
            endUtc=now.ToUniversalTime().Ticks+pausedTicks;pausedTicks=0;
        }
        public void Stop(){endUtc=pausedTicks=0;Finished=false;}
        public bool Advance(DateTime now){
            if(!Running||Left(now)>0)return false;
            if(!Rest)harvests.Add(new Harvest{LocalTicks=EndsAt.Ticks,Minutes=Minutes});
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
        static readonly int[] focusLengths={15,25,45,5};

        string FocusBadge(DateTime now){
            var t=state.Timer;
            if(t.Finished)return "完成";
            return t.InProgress?FocusDigits(t.RemainingSeconds(now)):"专注";
        }
        static string FocusDigits(int seconds){
            return (seconds/60).ToString("00")+":"+(seconds%60).ToString("00");
        }
        void RefreshFocus(DateTime now){
            bool completed=state.Timer.Advance(now);
            if(completed){
                Save();
                // A simultaneous plan reminder owns the red banner and its notification.
                if(tray!=null && (!IsActive||state.Tab!=2||!IsVisible) &&
                    !state.Items.Any(i=>i.Ring(now))){
                    string message=state.Timer.Rest?"休息结束，可以开始下一轮了。":
                        "完成 "+state.Timer.Minutes+" 分钟专注，番茄熟了。";
                    tray.ShowBalloonTip(5000,Title+" · 番茄专注",message,System.Windows.Forms.ToolTipIcon.Info);
                }
            }
            if(state.Tab!=2||focusArea==null||focusArea.Parent!=surface)return;
            if(completed&&panel=="basket")Build();
            else if(completed)DrawFocus(now);
            else if(IsVisible||InTest)UpdateFocus(now);
        }
        void FocusPage(){
            focusArea=Area(surface,0,Head,W,Foot-Head);
            DrawFocus(Now);
        }
        void DrawFocus(DateTime now){
            var t=state.Timer;var p=focusArea;
            p.Children.Clear();
            Label(p,"番茄专注",17,5,76,34,17,Ink,true);
            Label(p,"今日 "+t.TodayCount(now)+" 轮  ·  "+t.TodayMinutes(now)+" 分钟",
                92,7,143,32,12,Muted,true,TextAlignment.Center);
            BasketButton(p);
            focusPlant=Pixel(p,null,100,36,152,104);
            focusText=Label(p,"",20,138,W-40,56,44,Ink,true,TextAlignment.Center);
            focusText.FontFamily=NumberFont;
            focusText.FontWeight=FontWeights.Bold;
            focusStatus=Label(p,"",8,196,W-16,23,12.5,t.Finished?Accent:Muted,true,TextAlignment.Center);
            RectAt(p,73,226,206,5,Edge,2.5);
            focusProgress=RectAt(p,73,226,0,5,Accent,2.5);
            shownSeconds=-1;
            UpdateFocus(now);

            if(t.InProgress){
                RectAt(p,18,248,316,29,Pale,9);
                string label=t.Paused?"已过 "+(int)(100*t.Fraction(now))+"%":
                    (t.EndsAt.Date>now.Date?"明天 ":"")+t.EndsAt.ToString("HH:mm")+" 结束";
                Label(p,(t.Rest?"休息 ": "专注 ")+t.Minutes+" 分钟    ·    "+label,
                    18,248,316,29,12,Accent,true,TextAlignment.Center);
                RunningButtons(Area(p,18,290,316,42),false);
            }else{
                RectAt(p,18,244,316,36,Edge,11);
                for(int i=0;i<focusLengths.Length;i++){
                    int length=focusLengths[i];bool selected=length==t.Minutes;
                    Word(p,21+i*77,247,i==3?79:76,30,length==5?"休息 5 分":length+" 分钟",
                        ()=>{t.Select(length);Commit();},selected?Accent:Muted,selected?White:Clear,12,9,selected);
                }
                if(t.Finished){
                    Word(p,18,290,152,42,t.Rest?"再休息 5 分钟":"再来一轮",()=>BeginTimer(t.Minutes),Accent,Pale,13,12);
                    Word(p,180,290,154,42,t.Rest?"专注 "+t.LastFocus+" 分钟":"休息 5 分钟",
                        ()=>BeginTimer(t.Rest?t.LastFocus:5),White,Accent,13,12);
                }else Word(p,18,290,316,42,t.Rest?"开始休息":"开始专注",()=>BeginTimer(t.Minutes),White,Accent,14,12);
            }
        }
        void BeginTimer(int minutes){state.Timer.Start(minutes,Now);Commit();}
        void RunningButtons(Canvas row,bool confirm){
            var t=state.Timer;
            row.Children.Clear();
            Word(row,0,0,190,42,confirm?"返回":t.Paused?"继续":"暂停",()=>{
                if(confirm){RunningButtons(row,false);return;}
                if(t.Paused)t.Resume(Now);else t.Pause(Now);Commit();
            },White,Accent,14,12);
            Word(row,200,0,116,42,confirm?"确认结束":"结束",()=>{
                if(!confirm){RunningButtons(row,true);return;}
                if(!t.Advance(Now))t.Stop();
                Commit();
            },confirm?0xab3634:Ink,confirm?0xffdfdc:Edge,13,12);
        }
        void UpdateFocus(DateTime now){
            var t=state.Timer;
            int seconds=t.RemainingSeconds(now);
            if(shownSeconds!=seconds){
                shownSeconds=seconds;
                double progress=t.Fraction(now);
                focusText.Text=FocusDigits(seconds);
                focusProgress.Width=206*progress;
                int stage=t.Rest?6:t.Finished?5:Math.Min(4,(int)(progress*5));
                if(stage!=plantStage){plantStage=stage;Array.Clear(plantFrames,0,plantFrames.Length);}
                if(t.Finished)focusStatus.Text=t.Rest?"休息结束":"专注完成，番茄熟了";
                else if(t.Rest)focusStatus.Text=t.Paused?"休息已暂停":"让眼睛也休息一会儿";
                else if(t.Paused)focusStatus.Text="专注已暂停";
                else if(!t.Running)focusStatus.Text="专注一轮，等番茄成熟";
                else focusStatus.Text=new[]{"小苗刚发芽","又长出两片叶子","番茄开花了","结出小青果","番茄快熟了"}[stage];
            }
            int index=t.Paused?0:frame/2;
            focusPlant.Source=plantFrames[index]??(plantFrames[index]=art.TomatoPlant(plantStage,index));
        }
    }
}
