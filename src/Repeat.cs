using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Shiguang
{
    // A regular month always has its familiar number (1..12). Only the
    // framework's conversion functions see the inserted leap-month index.
    static class LunarDate
    {
        static readonly ChineseLunisolarCalendar cal=new ChineseLunisolarCalendar();
        static readonly string[] months={"正","二","三","四","五","六","七","八","九","十","冬","腊"};
        public static bool Try(DateTime solar,out int year,out int month,out int day,out bool leap){
            year=month=day=0;leap=false;
            if(solar<cal.MinSupportedDateTime||solar>cal.MaxSupportedDateTime)return false;
            year=cal.GetYear(solar);month=cal.GetMonth(solar);day=cal.GetDayOfMonth(solar);
            int extra=cal.GetLeapMonth(year);
            leap=month==extra;
            if(extra>0&&month>=extra)month--;
            return true;
        }
        public static DateTime? From(int year,int month,int day,bool leap=false){
            if(year<1901||year>2100||month<1||month>12||day<1||day>30)return null;
            int extra=cal.GetLeapMonth(year);
            if(extra>0&&(month>=extra||(leap&&extra==month+1)))month++;
            int target=Math.Min(day,cal.GetDaysInMonth(year,month));
            return cal.ToDateTime(year,month,target,0,0,0,0);
        }
        public static string Label(DateTime solar,bool en){
            int y,m,d;bool leap;
            if(!Try(solar,out y,out m,out d,out leap))return "";
            if(en)return "Lunar "+(leap?"leap ":"")+m+"/"+d;
            string dd=d==10?"初十":d==20?"二十":d==30?"三十":
                (d<10?"初":d<20?"十":"廿")+"〇一二三四五六七八九"[d%10];
            return "农历"+(leap?"闰":"")+months[m-1]+"月"+dd;
        }
    }

    // Keep an immutable-by-copy rule in snapshots and import previews.
    // Remaining includes the current occurrence. Zero means unlimited.
    [DataContract] struct RepeatRule
    {
        public const int Day=0,Week=1,Month=2,Year=3,Lunar=4;
        [DataMember] public int Unit,Every;
        [DataMember(EmitDefaultValue=false)] public int WeekMask,Remaining;
        [DataMember(EmitDefaultValue=false)] public bool After;
        // Finishing early can make the next reminder fall on the original
        // due date again. A per-series index keeps those rounds distinct.
        [DataMember(EmitDefaultValue=false)] public int Sequence;
        [DataMember(EmitDefaultValue=false)] public long Until;
        // AnchorDay survives 31 -> 28 -> 31 and LunarMonth is negative for a leap birthday.
        [DataMember(EmitDefaultValue=false)] public int AnchorDay,LunarMonth;
        public bool Valid(){
            return Unit>=Day&&Unit<=Lunar&&Every>=1&&Every<=999&&Remaining>=0&&Remaining<=9999&&
                Until>=0&&Until<=DateTime.MaxValue.Ticks&&Until%TimeSpan.TicksPerDay==0&&
                (Remaining==0||Until==0)&&(After?Sequence>=0&&Sequence<int.MaxValue:Sequence==0)&&
                (Unit==Week&&!After?WeekMask>=1&&WeekMask<=127:WeekMask==0)&&
                (Unit==Lunar?!After&&LunarMonth>=-12&&LunarMonth<=12&&LunarMonth!=0&&AnchorDay>=1&&AnchorDay<=30:
                    LunarMonth==0&&AnchorDay>=0&&AnchorDay<=31);
        }
        public void Anchor(DateTime date){
            LunarMonth=0;
            if(Unit==Lunar){
                int y,m;bool leap;
                LunarDate.Try(date,out y,out m,out AnchorDay,out leap);
                LunarMonth=leap?-m:m;
            }else AnchorDay=(Unit==Month||Unit==Year)&&!After?date.Day:0;
        }
        static int MonFirst(DateTime date){return ((int)date.DayOfWeek+6)%7;}
        public DateTime? First(DateTime day){
            if(!Valid())return null;
            if(WeekMask!=0){
                int delta=0;
                while((WeekMask&(1<<((MonFirst(day)+delta)%7)))==0)delta++;
                if((DateTime.MaxValue.Date-day.Date).Days<delta)return null;
                day=day.AddDays(delta);
            }
            if(Unit==Lunar){
                int y,m,d;bool leap;
                if(!LunarDate.Try(day,out y,out m,out d,out leap))return null;
                var next=LunarDate.From(y,Math.Abs(LunarMonth),AnchorDay,LunarMonth<0);
                if(next<day.Date)next=LunarDate.From(y+1,Math.Abs(LunarMonth),AnchorDay,LunarMonth<0);
                if(!next.HasValue)return null;
                day=next.Value.Add(day.TimeOfDay);
            }
            if(day.Year>9998||(Until>0&&day.Date.Ticks>Until))return null;
            return day;
        }
        // Occurrence n is computed from the original calendar day even
        // after short months, leap years, snoozes or a prolonged shutdown.
        DateTime? At(DateTime start,int n){
            if(n==0)return start;
            if(Remaining!=0&&n>=Remaining)return null;
            long step=(long)Every*n;
            DateTime date;
            if(Unit==Day||Unit==Week){
                long days=step;
                if(Unit==Week){
                    if(After)days*=7;
                    else{
                        // Count the remaining selected weekdays in the first
                        // week, then jump whole cycles from Monday to Monday.
                        int col=MonFirst(start),perWeek=0,before=0;
                        for(int d=0;d<7;d++)if((WeekMask&(1<<d))!=0){
                            perWeek++;if(d<=col)before++;
                        }
                        int k=before+n-1,slot=k%perWeek;
                        int weekday=0;
                        for(;weekday<7;weekday++){
                            if((WeekMask&(1<<weekday))==0)continue;
                            if(slot==0)break;
                            slot--;
                        }
                        days=(long)(k/perWeek)*Every*7+weekday-col;
                    }
                }
                if(days<1||days>(DateTime.MaxValue.Date-start.Date).Days)return null;
                date=start.Date.AddDays(days);
            }else if(Unit==Lunar){
                int current,m,d;bool leap;
                if(!LunarDate.Try(start,out current,out m,out d,out leap)||step>2100-current)return null;
                var lunar=LunarDate.From(current+(int)step,Math.Abs(LunarMonth),AnchorDay,LunarMonth<0);
                if(!lunar.HasValue)return null;
                date=lunar.Value;
            }else{
                if(Unit==Year)step*=12;
                long month=(start.Year-1)*12+start.Month-1+step;
                if(month>=9998*12)return null;
                int y=(int)(month/12)+1,m=(int)(month%12)+1;
                int d=After||AnchorDay==0?start.Day:AnchorDay;
                date=new DateTime(y,m,Math.Min(d,DateTime.DaysInMonth(y,m)));
            }
            if(date.Year>9998||(Until>0&&date.Ticks>Until))return null;
            return date.Add(start.TimeOfDay);
        }
        // Bound the search logarithmically. The calendar may ask about a day
        // thousands of years away, even for a daily reminder.
        public int Latest(DateTime start,DateTime cutoff){
            if(After||cutoff<=start)return 0;
            int lo=0,hi=1;
            while(At(start,hi)<=cutoff){lo=hi;hi*=2;}
            while(lo+1<hi){
                int mid=lo+(hi-lo)/2;
                if(At(start,mid)<=cutoff)lo=mid;else hi=mid;
            }
            return lo;
        }
        public DateTime? Following(DateTime start,DateTime after,out int count){
            count=Latest(start,after)+1;
            return At(After?after.Date.Add(start.TimeOfDay):start,count);
        }
        public DateTime? CatchUp(DateTime start,DateTime now,out int count){
            count=Latest(start,now);
            return count==0?(DateTime?)null:At(start,count);
        }
        public bool Projects(DateTime start,DateTime day){
            if(After||day<=start.Date||(Until>0&&day.Ticks>Until))return false;
            var time=day.Date.Add(start.TimeOfDay);
            return At(start,Latest(start,time))==time;
        }
    }
}
