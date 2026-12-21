using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Shiguang
{
    // A day has a calendar anchor independent of its optional reminder.
    // The same record ID and edit history are used for manual backup/merge.
    partial class Entry
    {
        [DataMember(EmitDefaultValue=false)] long dayTicks;
        [DataMember(EmitDefaultValue=false)] public bool CountUp,IncludeStart,Annual,Lunar,AutoCount;
        [DataMember(EmitDefaultValue=false)] int leadCode,minuteCode;
        public DateTime DayDate {get{return new DateTime(dayTicks);}set{dayTicks=value.Date.Ticks;}}
        public bool Special {get{return dayTicks!=0;}}
        public int AdvanceDays {get{return leadCode-1;}set{leadCode=value+1;}}
        public int AlertMinute {get{return minuteCode==0?540:minuteCode-1;}set{minuteCode=value+1;}}
        public bool ValidDay(){
            if(!Special)return true;
            return dayTicks>=new DateTime(1900,1,1).Ticks&&dayTicks<new DateTime(9999,1,1).Ticks&&
                dayTicks%TimeSpan.TicksPerDay==0&&!Done&&!History&&Repeat==0&&
                When>=0&&When<=DateTime.MaxValue.Ticks&&AdvanceDays>=-1&&AdvanceDays<=366&&
                AlertMinute>=0&&AlertMinute<1440&&(!Lunar||LunarDate.Label(DayDate,false).Length>0);
        }
        public bool SameDayAs(Entry other){
            return dayTicks==other.dayTicks&&CountUp==other.CountUp&&IncludeStart==other.IncludeStart&&
                Annual==other.Annual&&Lunar==other.Lunar&&AutoCount==other.AutoCount&&
                AlertMinute==other.AlertMinute&&AdvanceDays==other.AdvanceDays;
        }
        public DateTime? NextDay(DateTime now){
            if(!Annual||DayDate>=now.Date)return DayDate;
            if(Lunar){
                int y,m,d,y2,m2,d2;bool leap,leap2;
                if(!LunarDate.Try(DayDate,out y,out m,out d,out leap)||
                    !LunarDate.Try(now,out y2,out m2,out d2,out leap2))return null;
                var date=LunarDate.From(y2,m,d,leap);
                return date<now.Date?LunarDate.From(y2+1,m,d,leap):date;
            }
            int year=now.Year;
            var target=new DateTime(year,DayDate.Month,Math.Min(DayDate.Day,DateTime.DaysInMonth(year,DayDate.Month)));
            if(target>=now.Date)return target;
            if(++year>9998)return null;
            return new DateTime(year,DayDate.Month,Math.Min(DayDate.Day,DateTime.DaysInMonth(year,DayDate.Month)));
        }
        public void ScheduleDay(DateTime now){
            Untime();
            if(AdvanceDays<0)return;
            var next=NextDay(now);
            while(next!=null){
                DateTime alarm=next.Value.AddDays(-AdvanceDays).AddMinutes(AlertMinute);
                if(alarm>now){Due=alarm;Nominal=When;Started=now.Ticks;break;}
                if(!Annual||next.Value.Year>=9998)break;
                next=NextDay(next.Value.AddDays(1));
            }
        }
    }
    partial class State
    {
        [DataMember] public List<Entry> Days=new List<Entry>();
        [DataMember(EmitDefaultValue=false)] public string DayId;
        [DataMember(EmitDefaultValue=false)] public int MiniMode,GardenStyle;
        public IEnumerable<Entry> Records {get{return Items.Concat(Days);}}
        public Entry Featured {get{return Days.FirstOrDefault(e=>e.Id==DayId)??Days.FirstOrDefault();}}
        void ValidateDays(){
            if(Days==null)Days=new List<Entry>();
            Days.RemoveAll(e=>e==null||string.IsNullOrWhiteSpace(e.Text)||!e.Special||!e.ValidDay());
            if(MiniMode<0||MiniMode>4)MiniMode=0;
            if(GardenStyle<0||GardenStyle>5)GardenStyle=0;
        }
    }

    partial class Widget
    {
        string DayCount(Entry day,DateTime now){
            var date=day.CountUp?day.DayDate:day.NextDay(now);
            if(!date.HasValue)return L("超出农历范围","Out of range");
            int distance=(date.Value-now.Date).Days;
            if(distance==0&&(!day.CountUp||!day.IncludeStart))return L("就是今天","Today");
            if(distance<0&&!day.AutoCount&&!day.CountUp)return L("已到期","Passed");
            int days=Math.Abs(distance)+(day.IncludeStart?1:0);
            string span=days+(days==1?" day":" days");
            return distance>0?L("还有 "+days+" 天",span+" left"):L("已过 "+days+" 天",span+" since");
        }
    }
}
