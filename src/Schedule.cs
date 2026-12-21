using System;
using System.Runtime.Serialization;

namespace Shiguang
{
    partial class Entry
    {
        // Repeat codes are persisted. Nominal is the regular time before any snoozes.
        [DataMember] public int Repeat;
        [DataMember] public long Nominal,Started;
        [DataMember] public int MonthDay;
        [DataMember] public bool History;
        public const int Custom=5;
        [DataMember(EmitDefaultValue=false)] public RepeatRule? Cycle;
        public static readonly string[] Rules={"不重复","每天","周一至五","每周","每月","自定义"};
        public bool ValidRepeat(){return Repeat==Custom?Cycle.HasValue&&Cycle.Value.Valid():
            Repeat>=0&&Repeat<Custom&&!Cycle.HasValue;}
        public static DateTime Weekday(DateTime d){
            if(d.DayOfWeek==DayOfWeek.Saturday)return d.AddDays(2);
            if(d.DayOfWeek==DayOfWeek.Sunday)return d.AddDays(1);
            return d;
        }
        public void Schedule(DateTime due,int rule,DateTime now,RepeatRule? cycle=null){
            if(rule==Custom){
                var first=cycle?.First(due);
                if(!first.HasValue)throw new ArgumentException("cycle");
                due=first.Value;
            }
            Cycle=rule==Custom?cycle:null;
            if(rule==2)due=Weekday(due);
            if(Done)SetSteps(false);
            Due=due;Repeat=rule;MonthDay=due.Day;Nominal=When;Started=now.Ticks;Done=false;CompletedAt=0;
        }
        public void Untime(){When=Nominal=Started=0;Repeat=MonthDay=0;Cycle=null;}
        DateTime BaseTime {get{return Nominal>0?new DateTime(Nominal):Due;}}
        DateTime InMonth(DateTime d){
            int day=Math.Min(MonthDay>0?MonthDay:BaseTime.Day,DateTime.DaysInMonth(d.Year,d.Month));
            return new DateTime(d.Year,d.Month,day).Add(BaseTime.TimeOfDay);
        }
        public DateTime? Next(DateTime after){
            int count;return Next(after,out count);
        }
        public DateTime? Next(DateTime after,out int count){
            count=1;
            if(Repeat==0||Done||!Timed||after.Year>9998)return null;
            if(Repeat==Custom)return Cycle.Value.Following(BaseTime,after,out count);
            DateTime next=after.Date.Add(BaseTime.TimeOfDay);
            if(next<=after)next=next.AddDays(1);
            switch(Repeat){
                case 2: next=Weekday(next);break;
                case 3: next=next.AddDays(((int)BaseTime.DayOfWeek-(int)next.DayOfWeek+7)%7);break;
                case 4:
                    next=InMonth(after);
                    if(next<=after)next=InMonth(after.AddMonths(1));
                    break;
            }
            if(next.Year>9998)return null;
            return next;
        }
        public void MoveTo(DateTime next,int count,DateTime started){
            if(Cycle.HasValue){
                var rule=Cycle.Value;
                if(rule.Remaining>0)rule.Remaining-=count;
                if(rule.After)rule.Sequence++;
                Cycle=rule;
            }
            SetSteps(false);Started=started.Ticks;Nominal=next.Ticks;Due=next;
        }
        public bool Advance(DateTime now){
            if(!Ring(now)||Repeat==0)return false;
            if(Repeat==Custom){
                int count;
                var target=Cycle.Value.CatchUp(BaseTime,now,out count);
                if(!target.HasValue||target.Value<=Due)return false;
                MoveTo(target.Value,count,Due);
                return true;
            }
            // Coalesce missed periods into the most recent due occurrence.
            var latest=now.Date.Add(BaseTime.TimeOfDay);
            if(latest>now)latest=latest.AddDays(-1);
            switch(Repeat){
                case 2:
                    if(latest.DayOfWeek==DayOfWeek.Saturday)latest=latest.AddDays(-1);
                    else if(latest.DayOfWeek==DayOfWeek.Sunday)latest=latest.AddDays(-2);
                    break;
                case 3: latest=latest.AddDays(-(((int)latest.DayOfWeek-(int)BaseTime.DayOfWeek+7)%7));break;
                case 4:
                    latest=InMonth(now);
                    if(latest>now)latest=InMonth(now.AddMonths(-1));
                    break;
            }
            if(latest<=Due)return false;
            MoveTo(latest,1,Due);
            return true;
        }
        public bool Occurs(DateTime day){
            if(!Timed)return false;
            if(day==Due.Date)return true;
            if(day<Due.Date||Done||Repeat==0)return false;
            switch(Repeat){
                case 1:return true;
                case 2:return day.DayOfWeek!=DayOfWeek.Saturday && day.DayOfWeek!=DayOfWeek.Sunday;
                case 3:return day.DayOfWeek==BaseTime.DayOfWeek;
                case 4:return InMonth(day).Date==day;
                case Custom:return Cycle.Value.Projects(BaseTime,day);
            }
            return false;
        }
        public Entry ForDay(DateTime day){
            if(!Occurs(day))return null;
            if(day==Due.Date)return this;
            var preview=(Entry)MemberwiseClone();
            preview.Due=day.Add(BaseTime.TimeOfDay);
            return preview;
        }
        const int Mint=0xcaf3d7, Honey=0xffe89f, Rose=0xffaca6;
        static int Mix(int a,int b,double t){
            int rgb=0;
            for(int i=0;i<24;i+=8){
                int x=(a>>i)&255,y=(b>>i)&255;
                rgb|=((int)Math.Round(x+(y-x)*t))<<i;
            }
            return rgb;
        }
        public int CardColor(DateTime now){
            if(!Timed)return 0xffffff;
            if(now>=Due)return Rose;
            long start=Started>0&&Started<When?Started:When-TimeSpan.TicksPerDay;
            double t=Math.Max(0,(double)(now.Ticks-start)/(When-start));
            return t<.5?Mix(Mint,Honey,t*2):Mix(Honey,Rose,t*2-1);
        }
    }
}
