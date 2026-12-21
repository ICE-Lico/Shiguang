using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Shiguang
{
    // Recognize one complete time at an edge of the input. The textbox always
    // retains the original text; only the preview and the saved title are split.
    static class QuickTime
    {
        const string ZhDay=@"(?:今天|明天|后天|今晚|明晚|今早|明早|每天|每日|(?:每个)?工作日|(?:每|下|本|这)?(?:周|星期)[一二三四五六日天])";
        const string EnDay=@"(?:today|tonight|tomorrow|every\s+(?:day|weekday)|(?:(?:every|next|this)\s+)?(?:mon|tues?|wed(?:nes)?|thu(?:rs)?|fri|sat(?:ur)?|sun)(?:day)?)";
        const string ZhRelative=@"(?<![0-9.])(?:(?<n>[0-9]{1,4})(?<u>分钟|小时|天)|(?<half>半小时))后";
        const string EnRelative=@"\bin\s+(?<n>[0-9]{1,4})\s*(?<u>min(?:ute)?s?|hours?|hrs?|days?)\b";
        const string ZhHour=@"(?:[0-9]{1,2}|十[一二]|[一二三四五六七八九两十])";
        const string ZhClock=@"(?<day>"+ZhDay+@")\s*(?<part>凌晨|早上|上午|中午|下午|傍晚|晚上)?\s*(?<h>"+ZhHour+@")(?:(?:点|时)(?:(?<halfMin>半)|(?<min>[0-9]{1,2})分?|钟)?|[:：](?<min>[0-9]{2}))(?![0-9])";
        const string EnClock=@"\b(?<day>"+EnDay+@")\s+(?:at\s+)?(?<h>[0-9]{1,2})(?::(?<min>[0-9]{2}))?\s*(?<part>am|pm)?\b";
        static readonly Regex pattern=new Regex(ZhRelative+"|"+EnRelative+"|"+ZhClock+"|"+EnClock,
            RegexOptions.IgnoreCase|RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(100));
        static readonly Regex ambiguous=new Regex(@"[0-9]{1,2}(?:点|时|[:：][0-9]{2})|\b[0-9]{1,2}\s*(?:am|pm)\b|^(?:或|[一二三四五六七八九十]+(?:分|刻)|or\b)",
            RegexOptions.IgnoreCase|RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(100));

        internal sealed class Intent
        {
            public DateTime Due;
            public int Repeat;
            public string Title,Phrase;
        }
        static int Number(string digits){
            if(digits.Length==0)return 0;
            int value;
            if(int.TryParse(digits,NumberStyles.None,CultureInfo.InvariantCulture,out value))return value;
            if(digits=="两")return 2;
            if(digits=="十一")return 11;
            if(digits=="十二")return 12;
            return "〇一二三四五六七八九十".IndexOf(digits,StringComparison.Ordinal);
        }
        static int WeekIndex(string token){
            int zh="日一二三四五六天".IndexOf(token[token.Length-1]);
            if(zh>=0)return zh%7;
            var name=token.Substring(token.LastIndexOf(' ')+1);
            for(int d=0;d<7;d++){
                var label=((DayOfWeek)d).ToString().ToLowerInvariant();
                if(name==label||name==label.Substring(0,3)||name=="tues"&&d==2||name=="thurs"&&d==4)return d;
            }
            return -1;
        }
        public static Intent Parse(string text,DateTime now){
            if(string.IsNullOrWhiteSpace(text)||text.Length>180||now.Year>9997)return null;
            try{return Recognize(text.Trim(),now);}
            catch(RegexMatchTimeoutException){return null;}
        }
        static Intent Recognize(string text,DateTime now){
            var m=pattern.Match(text);
            if(!m.Success||(m.Index!=0&&m.Index+m.Length!=text.Length)||m.NextMatch().Success)return null;
            string name=text.Remove(m.Index,m.Length).Trim();
            name=(m.Index==0?name.TrimStart(',', '，','、'):name.TrimEnd(',', '，','、')).Trim();
            if(name.Length==0||ambiguous.IsMatch(name))return null;
            if(m.Index!=0&&(name.EndsWith("every other",StringComparison.OrdinalIgnoreCase)||
                name.EndsWith("小时")&&m.Groups["n"].Success||name.EndsWith("下")&&m.Value.StartsWith("下")))return null;

            if(m.Groups["n"].Success||m.Groups["half"].Success){
                string u=m.Groups["u"].Value.ToLowerInvariant();
                int amount=m.Groups["half"].Success?30:Number(m.Groups["n"].Value);
                int minutes=amount*(u=="小时"||u.StartsWith("h")?60:u=="天"||u.StartsWith("d")?1440:1);
                if(minutes<=0||minutes>365*1440)return null;
                return new Intent{Title=name,Phrase=m.Value.Trim(),Due=Time.Minute(now).AddMinutes(minutes)};
            }

            string day=Regex.Replace(m.Groups["day"].Value.ToLowerInvariant(),@"\s+"," ");
            string period=m.Groups["part"].Value.ToLowerInvariant();
            int h=Number(m.Groups["h"].Value),min=m.Groups["halfMin"].Success?30:Number(m.Groups["min"].Value);
            if(h<0||h>23||min<0||min>59)return null;
            if(period==""&&(day=="明早"||day=="今早"))period="上午";
            if(period==""&&(day=="今晚"||day=="明晚"||day=="tonight"))period="晚上";
            if((day=="今晚"||day=="明晚"||day=="今早"||day=="明早")&&m.Groups["part"].Success)return null;
            if(period=="pm"||period=="am"){
                if(h<1||h>12)return null;
                h=h%12+(period=="pm"?12:0);
                if(day=="tonight"&&period=="am")h+=24;
            }else if(period=="晚上"||period=="下午"||period=="傍晚"||period=="中午"){
                if(h<1)return null;
                if(h<12&&!(period=="中午"&&h>=10))h+=12;
                else if(h==12&&period=="晚上")h=24;
            }else if(period=="上午"||period=="早上"||period=="凌晨"){
                if(h>12||h==12&&period!="凌晨")return null;
                if(period=="凌晨"&&h==12)h=0;
            }else if(!m.Groups["min"].Success&&day[0]<128)return null; // "tomorrow 3" is ambiguous.

            var due=now.Date.AddHours(h).AddMinutes(min);
            int repeat=0;
            switch(day){
                case "今天":case "今早":case "今晚":case "today":case "tonight": break;
                case "明天":case "明早":case "明晚":case "tomorrow": due=due.AddDays(1);break;
                case "后天":due=due.AddDays(2);break;
                case "每日":case "每天":case "every day":
                case "工作日":case "每个工作日":case "every weekday":
                    repeat=(day.Contains("工作日")||day=="every weekday")?2:1;
                    if(due<=now)due=due.AddDays(1);
                    if(repeat==2)due=Entry.Weekday(due);
                    break;
                default:
                    int index=WeekIndex(day);
                    if(index<0)return null;
                    if(day.StartsWith("每")||day.StartsWith("every "))repeat=3;
                    int delta=(index+6)%7-((int)now.DayOfWeek+6)%7;
                    due=due.AddDays(delta);
                    if(day.StartsWith("下")||day.StartsWith("next ")||
                        due<=now&&!day.StartsWith("本")&&!day.StartsWith("这")&&!day.StartsWith("this "))due=due.AddDays(7);
                    break;
            }
            return new Intent{Title=name,Phrase=m.Value.Trim(),Due=due,Repeat=repeat};
        }
    }
}
