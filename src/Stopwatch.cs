using System;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Shiguang
{
    sealed partial class Harvest
    {
        [DataMember(EmitDefaultValue=false)] public bool Partial;
    }

    sealed partial class FocusSession
    {
        // Persist elapsed time, never the time spent outside the app. The
        // running anchor is in-memory only, so a restored watch starts paused.
        [DataMember(EmitDefaultValue=false)] public bool Watch;
        [DataMember(EmitDefaultValue=false)] bool watchActive;
        [DataMember(EmitDefaultValue=false)] long elapsed;
        // Windows reports active uptime in 100 ns units, excluding suspend.
        // Wall time is used only to label a harvest, never to measure effort.
        [DllImport("kernel32.dll")]
        static extern bool QueryUnbiasedInterruptTime(out long ticks);
        internal Func<long> ActiveTicks {get;set;}
        long? lastStamp;
        long Stamp(){
            if(ActiveTicks!=null)return ActiveTicks();
            long ticks;
            if(QueryUnbiasedInterruptTime(out ticks))return ticks;
            return lastStamp??0;
        }
        const long Interval=25*TimeSpan.TicksPerMinute;
        public int WatchSeconds {get{return (int)(elapsed/TimeSpan.TicksPerSecond);}}
        public void SelectWatch(){Stop();Watch=true;}
        public void StartWatch(Entry task=null){
            SelectWatch();watchActive=true;lastStamp=Stamp();
            if(task!=null){TaskId=task.Id;TaskName=task.Text;}
        }
        void NormalizeWatch(){
            if(!Watch){watchActive=false;elapsed=0;return;}
            endUtc=pausedTicks=0;
            if(elapsed<0||elapsed>TimeSpan.TicksPerDay*365L)Stop();
            if(Finished)watchActive=false;
        }
        void AdvanceWatch(DateTime now){
            if(!Running)return;
            long stamp=Stamp();
            long next=elapsed+Math.Max(0,stamp-lastStamp.Value);
            lastStamp=stamp;
            for(long k=elapsed/Interval+1;k<=next/Interval;k++){
                var end=now.ToUniversalTime().AddTicks(k*Interval-next).ToLocalTime();
                harvests.Add(new Harvest{LocalTicks=end.Ticks,Minutes=25,TaskId=TaskId,TaskName=TaskName});
            }
            elapsed=next;
        }
        public void EndWatch(DateTime now){
            if(!Watch||!watchActive)return;
            AdvanceWatch(now);
            int remainder=(int)((elapsed%Interval)/TimeSpan.TicksPerMinute);
            if(remainder>0)harvests.Add(new Harvest{LocalTicks=now.Ticks,Minutes=remainder,Partial=true,TaskId=TaskId,TaskName=TaskName});
            watchActive=false;lastStamp=null;Finished=elapsed>=TimeSpan.TicksPerMinute;
            if(!Finished)SelectWatch();
        }
    }

    partial class Widget
    {
        static string WatchDigits(int seconds){
            return (seconds/3600).ToString("00")+":"+((seconds/60)%60).ToString("00")+":"+(seconds%60).ToString("00");
        }
        void PowerChanged(object sender,PowerModeChangedEventArgs e){
            if(e.Mode!=PowerModes.Suspend||closing)return;
            var stamp=DateTime.Now;
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Send,new Action(()=>{
                if(!closing)PauseOnSuspend(stamp);
            }));
        }
        void PauseOnSuspend(DateTime stamp){
            if(!state.Timer.Watch||!state.Timer.Running)return;
            state.Timer.Pause(stamp);Save();
            if(editor==null)Build();
        }
        void StartWatch(Entry item){
            if(state.Timer.InProgress)return;
            if(item!=null&&!item.Done&&state.Items.Contains(item))state.CurrentId=item.Id;
            state.Timer.StartWatch(item);
            panel="";state.Tab=2;Commit();
        }
        Entry NextReminder(DateTime now){
            return state.Records.Where(e=>!e.Done&&!e.History&&e.When>now.Ticks).OrderBy(e=>e.When).FirstOrDefault();
        }
        static int RoomUntil(DateTime now,Entry next){
            return next==null?0:Math.Max(0,(int)Math.Floor((next.Due-now).TotalMinutes)-5);
        }
        Entry pendingTask;
        int pendingMinutes;
        void BeginTimer(int minutes,bool work,Entry task=null){
            if(state.Timer.InProgress)return;
            var now=Now;
            var next=NextReminder(now);
            pendingTask=task??state.Current;pendingMinutes=minutes;
            if(work&&next!=null&&next.Due<now.AddMinutes(minutes)){
                Panel("timerConflict");return;
            }
            StartCountdown(minutes,work);
        }
        void StartCountdown(int minutes,bool work){
            if(state.Timer.InProgress)return;
            var task=pendingTask;
            if(task!=null&&!task.Done&&state.Items.Contains(task))state.CurrentId=task.Id;
            state.Timer.Start(minutes,Now,task,work);
            pendingTask=null;panel="";state.Tab=2;Commit();
        }
        void TimerConflict(){
            var now=Now;var next=NextReminder(now);
            if(next!=null&&next.Due>=now.AddMinutes(pendingMinutes))next=null;
            int room=RoomUntil(now,next);
            var c=Sheet(L("专注期间有提醒","Reminder during focus"),227);
            if(next!=null){
                string at=DateLabel(next.Due,next.Due.Date==now.Date?"HH:mm":"M/d HH:mm",next.Due.Date==now.Date?"HH:mm":"MMM d HH:mm");
                Label(c,at+"  ·  "+OneLine(next.Text),18,53,280,30,14,Ink,true);
                Label(c,L("预留 5 分钟，最多还可专注 "+room+" 分钟","With a 5 min buffer you have "+room+" min."),18,85,282,25,12,Muted);
            }else Label(c,L("提醒时间已变，可以按原时长开始。","No reminder now overlaps this session."),18,57,281,40,13,Muted,true);
            Word(c,16,120,284,39,L("仍然专注 "+pendingMinutes+" 分钟","Start "+pendingMinutes+" min anyway"),()=>StartCountdown(pendingMinutes,true),Accent,Pale,13);
            if(room>0)Word(c,16,168,284,40,L("改为 "+room+" 分钟","Focus for "+room+" min"),()=>{
                var time=Now;var limit=RoomUntil(time,NextReminder(time));
                if(limit<1){Build();return;}
                StartCountdown(Math.Min(room,limit),true);
            },White,Accent);
            else Word(c,16,168,284,40,L("暂不开始","Cancel"),()=>Panel(""),Ink,Edge);
        }
    }
}
