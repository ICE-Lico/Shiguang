using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class Widget
    {
        void TestWeekly(){
            state.Language=1;ApplyLanguage();
            state.Mini=false;state.Items.Clear();state.Timer=new FocusSession();state.Theme=1;state.Tab=0;panel="";
            testClock=new DateTime(2026,12,20,17,42,0);selected=lastDate=Now.Date;
            DateTime start=Monday(Now);
            Assert(start==new DateTime(2026,12,14)&&Monday(start)==start,"report runs from Monday through Sunday");
            RefreshTime();Build();Tap(177,146);
            Assert(panel=="weekly"&&reviewMonday==null,"calendar opens current weekly review");
            Shot("weeklyEmpty");Panel("");
            var repeated=new Entry{Zone=0,Text="Private task"};
            repeated.Schedule(start.AddHours(9),1,start);
            state.Items.Add(repeated);
            state.Complete(repeated,start.AddHours(9));
            repeated.Schedule(start.AddDays(7),1,start.AddHours(9));
            var prior=new Entry{Zone=3,Text="Prior week"};
            state.Items.Add(prior);state.Complete(prior,start.AddTicks(-1));
            state.Items.Add(new Entry{Zone=0,Text="Unknown completion",Done=true,When=start.Ticks});
            state.Items.Add(new Entry{Zone=0,Text="Next Monday",Done=true,CompletedAt=start.AddDays(7).Ticks});
            var undone=new Entry{Zone=2,Text="Cancelled"};state.Items.Add(undone);
            state.Complete(undone,start);state.Complete(undone,start.AddSeconds(1));
            int[] counts={5,4,3,1};
            for(int z=0;z<4;z++)for(int n=0;n<counts[z];n++){
                var task=new Entry{Zone=z,Text="Private "+z+n};state.Items.Add(task);
                state.Complete(task,start.AddDays(n).AddHours(14));
            }
            int[][] rounds={new[]{45},new[]{45,15},new[]{25},new[]{45,45},new[]{25,25,15},new[]{15},new[]{25,25,25}};
            var t=state.Timer;
            for(int i=0;i<4;i++){
                var date=start.AddDays(-5+i);t.Start(45,date);t.Advance(date.AddHours(1));
            }
            for(int day=0;day<7;day++)for(int j=0;j<rounds[day].Length;j++){
                var end=day==0?start:start.AddDays(day).AddHours(9+j);
                int minutes=rounds[day][j];
                t.Start(minutes,end.AddMinutes(-minutes));t.Advance(end);
            }
            t.Stop();
            var report=new WeekReport(state,start);
            Assert(report.Tasks==14&&report.PriorTasks==1&&report.ByZone.SequenceEqual(new[]{6,4,3,1}),
                "weekly quadrants count recurring history once, skip unknown dates, undone tasks and next Monday");
            Assert(report.Minutes==375&&report.Tomatoes==13&&report.PriorMinutes==180&&report.PriorTomatoes==4&&
                report.Daily.SequenceEqual(new[]{45,60,25,90,65,15,75}),"weekly harvest, midnight boundary, peak day and comparison");
            RefreshTime();Build();Tap(177,146);
            Shot("weekly");
            using(var output=File.Create(@"build\weeklyExport.png"))WriteReport(report,output);
            using(var input=File.OpenRead(@"build\weeklyExport.png")){
                var png=new PngBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames[0];
                Assert(png.PixelWidth==704&&png.PixelHeight==1024,"weekly PNG is rendered at double resolution");
            }
            Tap(52,92);Assert(reviewMonday==start.AddDays(-7),"browse previous report");
            Tap(300,92);Assert(!reviewMonday.HasValue,"next week returns to current report");
            Tap(52,92);Tap(52,92);Tap(234,58);
            Assert(!reviewMonday.HasValue,"jump directly from an older week to current week");
            ChangeLanguage(true);Shot("weeklyEN");
            Assert(WeekRange(new DateTime(2026,12,28))=="Dec 28, 2026 – Jan 3, 2027","localized year boundary");
            using(var output=File.Create(@"build\weeklyExportEN.png"))WriteReport(report,output);
            Tap(304,58);Assert(panel=="","close weekly review");
            state.Items.Clear();state.Timer=new FocusSession();state.Theme=0;ChangeLanguage(false);
        }
    }
}
