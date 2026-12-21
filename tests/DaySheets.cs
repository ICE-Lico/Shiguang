using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace Shiguang
{
    partial class Widget
    {
        void TestDaySheets(){
            testClock=new DateTime(2027,2,5,18,34,0);
            selected=lastDate=Now.Date;
            state.Items.Clear();state.Days.Clear();state.DayId=null;state.Tab=0;
            state.Mini=false;state.Locked=false;state.Theme=4;state.Timer=new FocusSession();
            ChangeLanguage(false);RefreshTime();OpenDays();Shot("daysEmpty");
            Func<Button[]> buttons=()=>{UpdateLayout();Pump();return ChildrenOf(surface).OfType<Button>().ToArray();};
            Action<string> click=name=>{
                var b=buttons().LastOrDefault(i=>AutomationProperties.GetName(i)==name);
                if(b==null)throw new Exception("Day button not found: "+name);
                b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));Pump();
            };
            Func<string,TextBox> input=name=>{
                UpdateLayout();Pump();
                return ChildrenOf(surface).OfType<TextBox>().Last(i=>AutomationProperties.GetName(i)==name);
            };
            click("添加第一个日子");
            click("保存");
            Assert(panel=="dayEdit"&&state.Days.Count==0,"important date requires a name");
            input("生日、毕业、旅行…").Text="Spring Festival";
            click("每年倒数");click("农历");click("选择公历日期");Shot("dayCalendar");
            click("选择年月");input("年份").Text="1770";click("2月");
            Assert(dayDraft.Months,"invalid year keeps date picker open");
            input("年份").Text="2026";Shot("dayYear");click("2月");
            click("2026年2月17日");
            Assert(dayDraft.Value.DayDate==new DateTime(2026,2,17)&&LunarDate.Label(dayDraft.Value.DayDate,false)=="农历正月初一",
                "jump to year and month, select Gregorian day and show corresponding lunar date");
            click("3天");input("小时").Text="26";click("保存");
            Assert(state.Days.Count==0&&dayDraft.Hour=="26","invalid reminder hour does not commit");
            input("小时").Text="10";input("分钟").Text="45";Shot("dayEntry");
            Build();
            Assert(input("分钟").Text=="45"&&input("生日、毕业、旅行…").Text=="Spring Festival",
                "important date and alarm draft survive redraw");
            click("保存");
            var festival=state.Days.Single();
            Assert(festival.Special&&festival.Annual&&festival.Lunar&&festival.AdvanceDays==3&&
                festival.Due==LunarDate.From(2028,1,1).Value.AddDays(-3).AddHours(10).AddMinutes(45)&&state.Featured==festival,
                "passed annual alert advances to next lunar year");
            click("＋ 添加");input("生日、毕业、旅行…").Text="Graduation";
            click("到达后自动转为正数日");dayDraft.Value.DayDate=Now.Date.AddDays(60);
            click("7天");click("保存");
            var graduation=state.Days.Last();
            Assert(graduation.AutoCount&&graduation.Due==Now.Date.AddDays(53).AddHours(9),"countdown can become count-up with advance reminder");
            click("＋ 添加");input("生日、毕业、旅行…").Text="Learning to paint";
            click("正数日");click("包含起始当天");dayDraft.Value.DayDate=Now.Date.AddDays(-37);
            click("当天");click("保存");
            var paint=state.Days.Last();
            Assert(paint.CountUp&&paint.IncludeStart&&!paint.Timed&&DayCount(paint,Now).Contains("38"),
                "past count-up includes first day without retroactive reminders");
            click("为迷你时钟选择此日");
            Assert(state.Featured==paint&&state.DayId==paint.Id&&DateLine,"pin reveals the intended date in mini mode without changing its value");
            Shot("importantDates");
            ChangeLanguage(true);CheckEnglish("importantDatesEN");
            OpenDayEdit(graduation);CheckEnglish("dayEntryEN");
            click("Choose Gregorian date");CheckEnglish("dayCalendarEN");
            click("Choose month and year");CheckEnglish("dayYearEN");
            CloseDayEdit();CloseDayEdit();
            input("Birthday, graduation, trip…").Text="Discarded";
            click("Delete date");click("Cancel");click("Cancel");
            Assert(state.Days.Contains(graduation)&&graduation.Text=="Graduation","cancel deletion and edit preserve original");
            OpenDayEdit(paint);click("Delete date");click("Delete");
            Assert(state.Days.Count==2&&!state.Days.Contains(paint)&&state.Featured==festival,"delete selected date with confirmation safely falls back");
            festival.Postpone(Now,15);OpenDayEdit(festival);
            click("Include the first day");click("Save");
            Assert(state.Featured.Due==Time.Minute(Now).AddMinutes(15),"display changes preserve snoozed anniversary reminders");
            OpenDayEdit(state.Featured);input("Birthday, graduation, trip…").Text="New year";
            testClock=Now.AddMinutes(16);RefreshTime();
            Assert(panel=="dayEdit"&&input("Birthday, graduation, trip…").Text=="New year"&&alert,
                "arrival of a reminder preserves important-date draft");
            click("Save");
            Assert(state.Featured.Text=="New year"&&state.Featured.Ring(Now),"renaming a date does not clear an active reminder");
            state.Days.Clear();state.DayId=null;state.Theme=0;Panel("");ChangeLanguage(false);
        }
    }
}
