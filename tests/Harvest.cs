using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Shiguang
{
    partial class Widget
    {
        void TestHarvest(){
            state.Items.Clear();state.Timer=new FocusSession();state.Theme=1;state.Tab=2;panel="";
            testClock=new DateTime(2026,12,20,16,12,31);selected=lastDate=Now.Date;
            RefreshTime();Build();
            Tap(276,146);Assert(panel=="basket","open empty harvest basket");Shot("harvestempty");
            Tap(150,462);Assert(panel==""&&state.Tab==2,"empty basket returns to focus page");

            var db=new LocalStore(Path.Combine(Environment.CurrentDirectory,"build","basket-tests"));
            Directory.CreateDirectory(db.Folder);
            var older=new DateTime(2026,11,29,21,0,0);
            File.WriteAllText(Path.Combine(db.Folder,"plans.json"),
                "{\"Items\":[],\"Timer\":{\"Minutes\":25,\"LastFocus\":25,\"Finished\":true,\"rounds\":2,\"minutesToday\":40,\"statsDay\":"+older.Date.Ticks+"}}");
            var legacy=db.Load();
            Assert(legacy.Timer.TodayCount(older)==2&&legacy.Timer.TodayMinutes(older)==40&&
                legacy.Timer.Harvests.Single().LegacyRounds==2,"migrate 1.3 daily aggregate without inventing timestamps");
            db.Save(legacy);
            var t=state.Timer=db.Load().Timer;
            Assert(t.Harvests.Count==1&&!t.Advance(Now),"old total survives another save exactly once");
            t.Start(45,older);t.Advance(older.AddMinutes(45));
            Assert(t.TodayCount(older)==3&&t.TodayMinutes(older)==85,"new records and legacy total for the same day");

            var evening=new DateTime(2026,12,18,23,33,17);
            t.Start(15,evening);t.Pause(evening.AddMinutes(6));
            db.Save(state);t=state.Timer=db.Load().Timer;
            t.Resume(evening.AddMinutes(12));
            Assert(!t.Advance(evening.AddMinutes(20))&&t.Advance(Now)&&!t.Advance(Now),"resumed focus completes just once on late wake");
            Assert(t.Harvests.Last().At==evening.AddMinutes(21)&&t.Harvests.Last().Minutes==15&&t.TodayCount(Now)==0,
                "late completion recorded at local deadline excluding paused minutes");
            t.Start(25,evening);t.Stop();t.Start(5,evening);t.Advance(Now);
            Assert(t.Harvests.Count==3,"breaks and stopped sessions excluded from basket");
            t.Start(45,evening);db.Save(state);
            t=state.Timer=db.Load().Timer;t.Advance(Now);
            Assert(t.Harvests.Last().At==evening.AddMinutes(45)&&t.TodayMinutes(evening.AddDays(1))==45,
                "cross-midnight deadline and duration restored after restart");
            t.Start(25,Now.Date.AddHours(9));t.Advance(Now);
            t.Start(45,Now.Date.AddHours(10).AddMinutes(33));t.Advance(Now);
            t.Start(15,Now);Build();Tap(276,146);
            testClock=Now.AddMinutes(15);RefreshTime();RefreshTime();Pump();
            Assert(panel=="basket"&&t.Harvests.Count==7&&t.Harvests.Last().At==Now&&t.TodayCount(Now)==3&&t.TodayMinutes(Now)==85,
                "basket stays open when another tomato ripens");
            Shot("harvest");
            db.Save(state);var saved=db.Load().Timer;
            Assert(saved.Harvests.Select(h=>h.LocalTicks).SequenceEqual(t.Harvests.Select(h=>h.LocalTicks))&&
                saved.Harvests.Select(h=>h.Minutes).SequenceEqual(t.Harvests.Select(h=>h.Minutes)),
                "all timestamps and durations persist across restarts");
            Tap(214,61);Assert(choosingMonth,"month filter opens");Shot("harvestmonths");
            Tap(152,274);Assert(!choosingMonth&&basketMonth==new DateTime(2026,11,1),"filter by earlier month");
            Shot("harvestlegacy");Tap(214,61);Tap(152,200);
            Assert(!choosingMonth&&!basketMonth.HasValue,"return to full harvest history");
            Tap(302,62);Assert(panel==""&&state.Timer.Finished,"close basket without disturbing countdown");
            var start=new DateTime(2024,1,1,9,0,0);
            for(int n=0;n<500;n++){
                t.Start(45,start.AddDays(n));t.Advance(Now);
            }
            Tap(276,146);UpdateLayout();Pump();
            var hit=(DependencyObject)surface.InputHitTest(new Point(93,236));
            while(hit!=null&&!(hit is ScrollViewer))hit=VisualTreeHelper.GetParent(hit);
            var view=hit as ScrollViewer;
            Assert(view!=null&&view.ScrollableHeight>0,"long history accepts scrolling on fruit rows");
            view.ScrollToBottom();UpdateLayout();Pump();
            var rows=((Canvas)view.Content).Children.OfType<Canvas>();
            var oldest=start.AddMinutes(45).ToString("yyyy年M月d日  HH:mm:ss");
            Assert(rows.Count()<=11&&rows.Any(row=>row.ToolTip!=null&&row.ToolTip.ToString().Contains(oldest)),
                "oldest harvest reachable with bounded visual count and precise date");
            state.Timer=new FocusSession();state.Tab=state.Theme=0;panel="";
        }
    }
}
