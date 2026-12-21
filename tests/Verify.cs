using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace Shiguang
{
    class Verify{
        [STAThread] public static int Main(){
            try{
                var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
                var w=new Widget(new State{Language=1},null);
                w.Test();
                w.Close();app.Shutdown();return 0;
            }catch(Exception ex){Console.WriteLine(ex.ToString());return 1;}
        }
    }
    partial class Widget{
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(System.Drawing.Point p);
        static void Assert(bool v,string test){
            if(!v)throw new Exception("Failed: "+test);
            Console.WriteLine("OK  "+test);
        }
        static void Pump(){
            var dispatcherFrame=new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,(Action)(()=>dispatcherFrame.Continue=false));
            Dispatcher.PushFrame(dispatcherFrame);
        }
        void Shot(string name){
            UpdateLayout();Pump();
            if(root.Children.Count>2 && root.Children[2] is Image)root.Children.RemoveAt(2);
            var img=new RenderTargetBitmap((int)Math.Ceiling(Width),(int)Math.Ceiling(Height),96,96,PixelFormats.Pbgra32);
            img.Render((Visual)Content);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(img));
            using(var file=File.Create(@"build\"+name+".png"))encoder.Save(file);
        }
        bool HasButton(int x,int y){
            UpdateLayout();Pump();
            DependencyObject hit=(DependencyObject)surface.InputHitTest(new Point(x,y));
            while(hit!=null && !(hit is Button))hit=VisualTreeHelper.GetParent(hit);
            return hit!=null;
        }
        void Tap(int x,int y){
            UpdateLayout();Pump();
            DependencyObject hit=(DependencyObject)surface.InputHitTest(new Point(x,y));
            while(hit!=null && !(hit is Button))hit=VisualTreeHelper.GetParent(hit);
            if(hit==null){
                Shot("miss");
                for(var obj=(DependencyObject)surface.InputHitTest(new Point(x,y));obj!=null;obj=VisualTreeHelper.GetParent(obj))Console.WriteLine("hit "+obj);
                throw new Exception("No button at "+x+","+y);
            }
            var b=(Button)hit;
            b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));
        }
        void TestSchedules(){
            state.Items.Clear();state.Tab=1;state.Theme=0;
            testClock=new DateTime(2026,12,18,9,0,0);selected=lastDate=Now.Date;RefreshTime();Build();
            // Real plan editor, persisted weekly rule, and retained text on a mode switch.
            Tap(72,233);editor.Body.Text="周报归档";Tap(210,339);
            Tap(228,405);Assert(editor.Repeat==3,"weekly option selected");
            Shot("weeklyRule");
            Tap(98,256);Tap(208,339);Assert(editor.Repeat==3&&editor.Body.Text=="周报归档","draft retained during mode switches");
            Tap(236,467);
            var weekly=state.Items.Single();
            Assert(weekly.Repeat==3&&weekly.Zone==1&&weekly.Timed,"weekly plan created in upper left");
            Assert(state.On(Now.Date.AddDays(7)).Single().Due==weekly.Due.AddDays(7)&&!state.On(Now.Date.AddDays(6)).Any(),"calendar projects weekly date and time");
            var current=Now;
            Assert(weekly.CardColor(Now)==0xcaf3d7,"new scheduled card is pale green");
            testClock=current.AddMinutes(5);RefreshTime();
            Assert(weekly.CardColor(Now)==0xffe89f&&cardBrushes[weekly].Color==CardTint(weekly,Now),"live color becomes yellow halfway without rebuilding");
            testClock=current.AddMinutes(10);RefreshTime();
            Assert(alert&&firstAlarm==weekly&&weekly.CardColor(Now)==0xffaca6,"scheduled card turns red at due time");
            Snooze(weekly);Assert(!alert&&weekly.Due.Minute==15,"snooze one instance");
            testClock=current.AddMinutes(15);RefreshTime();
            Assert(alert,"snoozed repeat rings again");
            Finish(weekly);
            Assert(!alert&&!weekly.Done&&state.Zone(1).Single()==weekly&&weekly.Due==current.AddDays(7).AddMinutes(10),"weekly completion retains nominal time after snooze");
            Assert(state.On(current).Single().History&&state.On(current).Single().Done,"one completed calendar entry for a finished occurrence");
            Tap(295,147);Tap(252,146);Shot("completed");
            Assert(showCompleted,"completion history under plan lists");
            Panel("");showCompleted=false;
            Edit(weekly,1);Tap(96,253);Tap(242,391);
            Assert(!weekly.Timed && weekly.Repeat==0 && weekly.CardColor(Now)==0xffffff,"remove schedule keeps white card and clears repeat");
            Edit(weekly,1);Tap(233,336);Tap(113,403);Tap(240,465);
            Assert(weekly.Timed&&weekly.Repeat==1,"existing untimed card becomes daily");
            var original=weekly.Due;
            testClock=weekly.Due.AddDays(31).AddMinutes(3);RefreshTime();
            Assert(firstAlarm==weekly && weekly.Due==original.AddDays(31)&&state.Ringing(Now).Count==1,"multi-day suspension coalesces missed occurrences");
            Finish(weekly);
            Assert(weekly.Due==original.AddDays(32)&&!alert,"daily occurrence renews at original hour");
            var wd=new Entry{Text="工作日"};
            var friday=new DateTime(2027,1,29,23,59,0);
            wd.Schedule(friday,2,Now);
            Assert(wd.Next(friday)==friday.AddDays(3)&&!wd.Occurs(friday.Date.AddDays(1))&&wd.Occurs(friday.Date.AddDays(3)),"weekdays skip Saturday and Sunday");
            wd.Schedule(friday.AddDays(1),2,Now);
            Assert(wd.Due==friday.AddDays(3),"weekend first date moves to Monday");
            var month=new Entry{Text="每月核对",Zone=2};
            var jan=new DateTime(2027,1,31,9,30,0);
            month.Schedule(jan,4,Now);
            var tmpState=new State();tmpState.Items.Add(month);
            tmpState.Complete(month,jan);
            Assert(month.Due==new DateTime(2027,2,28,9,30,0),"end of February fallback");
            var disk=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","schedule"));
            disk.Save(tmpState);var next=disk.Load();
            var restored=next.Zone(2).Single();
            next.Complete(restored,restored.Due);
            Assert(restored.Due==new DateTime(2027,3,31,9,30,0)&&next.Items.Count(i=>i.History)==2,"month-end anchor and history survive restart");
            Assert(restored.Occurs(new DateTime(2028,2,29))&&!restored.Occurs(new DateTime(2028,2,28)),"monthly leap day projection");
            restored.Advance(new DateTime(2028,3,12));
            Assert(restored.Due==new DateTime(2028,2,29,9,30,0),"overdue monthly catch-up");
            var legacy=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","legacy"));
            Directory.CreateDirectory(legacy.Folder);
            File.WriteAllText(System.IO.Path.Combine(legacy.Folder,"plans.json"),"{\"Items\":[{\"Text\":\"旧提醒\",\"When\":"+jan.Ticks+"},{\"Text\":\"旧卡片\",\"Zone\":3,\"When\":0}],\"Size\":1,\"Theme\":2}");
            var old=legacy.Load();
            Assert(old.Zone(0).Single().Timed&&old.Zone(0).Single().Due==jan&&old.Zone(3).Single().Text=="旧卡片"&&old.On(jan).Count()==1,"old plans and timed reminders migrate without duplication");
            state.Items.Clear();testClock=new DateTime(2026,12,19,16,8,0);lastDate=selected=Now.Date;
            var names=new[]{"写周报","订车票","整理书架","看展览","跑步","取包裹","回复邮件","修剪花枝"};
            int[] zone={0,0,1,1,2,2,3,3};
            for(int j=0;j<8;j++){
                var a=new Entry{Text=names[j],Zone=zone[j]};
                if(j==0)a.Schedule(Now.AddMinutes(2),1,Now.AddHours(-1));
                if(j==2)a.Schedule(Now.AddDays(1),3,Now);
                if(j==5)a.Schedule(Now.AddHours(3),0,Now.AddHours(-3));
                if(j==7)a.Schedule(Now.Date.AddDays(7).AddHours(10),4,Now.AddDays(-1));
                a.Y=-1;state.Items.Add(a);Arrange(a.Zone,a);
            }
            RefreshTime();Build();Shot("mixed");
            var timed=state.Items[0];dragging=timed;ghost=Area(surface,0,0,60,44);offsetX=5;offsetY=6;
            DropCard(new Point(61,386));
            Assert(timed.Zone==3&&timed.Timed&&timed.Repeat==1,"timed drag retains schedule");
            var many=Enumerable.Range(0,35).Select(i=>new Entry{Text="混合 "+i,When=i%2==0?Now.AddDays(i+1).Ticks:0,Y=i*3}).ToList();
            ArrangeZone(many,many[13]);
            Assert(Separate(many),"crowded timed and untimed cards have no overlaps");
            Tap(295,147);Shot("schedulelist");Panel("");
            state.Tab=0;SelectDate(Now.Date.AddDays(7));Shot("projected");
            Assert(editor==null&&!HasButton(85,421),"calendar projection has no editing target");
        }
        public void Test(){
            Left=-9500;Top=-9600;
            var behind=new Window{Left=Left,Top=Top,Width=600,Height=800,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,ShowActivated=false,Background=Brushes.Blue,WindowStartupLocation=WindowStartupLocation.Manual};
            behind.Show();
            testClock=new DateTime(2026,12,19,16,8,13);
            selected=lastDate=Now.Date;
            Show();
            Build();
            Shot("preview");
            Assert(!HasButton(294,392)&&!HasButton(105,420),"calendar has no plan creation controls");
            Tap(175,504);Shot("blankboard");
            Tap(243,211);Assert(editor!=null&&!editor.Timed&&editor.Zone==0,"new plan starts unscheduled");
            Tap(230,335);Assert(editor.Timed,"optional time toggle");
            Tap(110,253);Assert(!editor.Timed,"turn off timer without saving");
            Tap(230,335);
            editor.Body.Text="去取新书和咖啡豆";Shot("edit");
            Tap(276,333);Tap(276,333);
            Assert(editor.Hour.Text=="16"&&editor.Minute.Text=="38","+10 button twice adds twenty minutes to current selection");
            editor.Day=new DateTime(2026,12,31);ChangeDay(0);
            editor.Hour.Text="23";editor.Minute.Text="55";Tap(276,333);
            Assert(editor.Day==new DateTime(2027,1,1)&&editor.Hour.Text=="00"&&editor.Minute.Text=="05","preserve chosen date and carry into next year");
            editor.Day=Now.Date;ChangeDay(0);
            Tap(160,295);Assert(editor.Picker!=null,"date field opens mini-calendar");
            Shot("picker");
            Tap(300,156);Assert(editor.Browse==new DateTime(2027,1,1),"next month across December");
            Shot("pickerJanuary");
            // 19th Jan 2027 is a Tuesday in the fourth row.
            Tap(96,337);
            Assert(editor.Picker==null && editor.Day==new DateTime(2027,1,19),"pick next month's date");
            Assert(editor.Hour.Text=="00"&&editor.Minute.Text=="05"&&editor.Body.Text=="去取新书和咖啡豆","date selection retains clock and body");
            Tap(160,295);Tap(160,156);Shot("pickeryear");
            Tap(300,156);Tap(133,217);Assert(editor.Browse==new DateTime(2028,2,1),"month and year jumps");
            Tap(96,371);Assert(editor.Day==new DateTime(2028,2,29),"choose leap day");
            Tap(160,295);Tap(54,154);CloseEditor();
            Assert(editor!=null&&editor.Day==new DateTime(2028,2,29)&&editor.Picker==null,"cancel picker without discarding draft");
            Tap(160,295);Tap(277,421);Assert(editor.Day==Now.Date.AddMonths(1),"one month shortcut");
            Tap(160,295);Tap(194,421);Assert(editor.Day==Now.Date.AddDays(7),"next week shortcut");
            Tap(160,295);Tap(125,421);Assert(editor.Day==Now.Date.AddDays(1),"tomorrow shortcut");
            Tap(160,295);Tap(60,421);Assert(editor.Day==Now.Date,"today shortcut");
            Tap(293,293);Assert(editor.Day==Now.Date.AddDays(1),"single day arrow advances");
            Tap(54,291);Assert(editor.Day==Now.Date,"single day arrow goes back");
            editor.Hour.Text="24";Tap(276,333);
            Assert(editor.Hour.Text=="24"&&editor.Error.Text.Length>0,"invalid time not replaced on +10");
            editor.Hour.Text="24";SaveEdit();Assert(editor!=null,"reject invalid hour");
            editor.Hour.Text="16";editor.Minute.Text="01";SaveEdit();Assert(editor!=null,"reject past reminder");
            editor.Minute.Text="09";SaveEdit();Assert(state.Items.Single().Due==new DateTime(2026,12,19,16,9,0),"store selected minute");
            var due=state.Items.Single();
            state.Items.Add(new Entry{Text="整理周末出行清单",Due=Now.Date.AddHours(19.5)});
            state.Items.Add(new Entry{Text="电影开场",Due=Now.Date.AddDays(4).AddHours(20)});
            state.Items.Add(new Entry{Text="图书馆还书",Due=Now.Date.AddDays(9).AddHours(8)});
            state.Tab=0;Build();Shot("upcoming");
            Assert(!HasButton(290,392)&&!HasButton(115,420),"calendar items are display only");
            Tap(175,502);Tap(295,147);Assert(panel=="lists","open pending reminders from matrix");
            Shot("pending");
            Tap(70,312);Assert(panel==""&&selected==Now.Date.AddDays(4),"jump to upcoming reminder's date");
            Tap(175,502);Tap(295,147);Tap(191,257);Assert(editor!=null && editor.Item.Text=="整理周末出行清单","open upcoming reminder for editing");
            CloseEditor();SelectDate(Now);
            testClock=Now.AddMinutes(1);RefreshTime();
            Assert(alert&&firstAlarm==due,"trigger immediately at due minute");Shot("alert");
            Tap(108,94);Shot("alertlist");
            Tap(104,318);Assert(editor==null,"snooze from alert sheet");
            Assert(!alert&&due.Due.Minute==14,"five-minute snooze");
            testClock=Now.AddMinutes(6);RefreshTime();Assert(alert,"resume after missed minute");
            Finish(due);Assert(!alert&&due.Done,"acknowledge");
            state.Theme=1;Build();Shot("day");
            testClock=Now.Date.AddHours(18);RefreshTime();Assert(night,"forest changes at sunset");Shot("night");
            state.Theme=2;Build();Shot("winter");
            Tap(320,26);Assert(panel=="settings","settings button"); Shot("settings");
            Panel("");
            Tap(175,504);Assert(state.Tab==1,"lower navigation");
            state.Items.Clear();Build();
            Assert(ZoneOf(new Point(271,232))==0 && ZoneOf(new Point(75,232))==1 &&
                ZoneOf(new Point(271,387))==2 && ZoneOf(new Point(75,387))==3,"axes follow persisted quadrant meanings");
            Tap(73,234);Assert(editor.Zone==1,"top left is important, not urgent");
            Tap(235,294);Assert(editor.Zone==2,"plan editor bottom right is urgent, not important");
            Tap(95,294);Assert(editor.Zone==3,"plan editor bottom left is neither");
            Tap(235,260);Assert(editor.Zone==0,"plan editor top right is both");
            CloseEditor();
            Tap(243,211);Assert(editor!=null&&!editor.Timed&&editor.Zone==0,"add plan in quadrant");editor.Body.Text="确认车票";Shot("editplan");SaveEdit();
            var a=state.Zone(0).Single();
            string[] plans={"整理照片","每周跑步三次","更新资料","看一部老电影","回复消息"};
            int[] where={1,1,0,3,2};
            for(int i=0;i<plans.Length;i++){Edit(null,where[i]);editor.Body.Text=plans[i];SaveEdit();}
            Shot("board");
            state.Theme=0; Build(); Shot("seaboard");
            var from=state.Zone(0).First();
            dragging=from;ghost=Area(surface,0,0,40,30);offsetX=10;offsetY=10;
            DropCard(new Point(54,395));
            Assert(from.Zone==3 && from.X>0 && from.Y>0,"drag between quadrants with free placement");
            Finish(from);Assert(!state.Zone(3).Contains(from),"archive untimed plan");
            Finish(from);Assert(state.Zone(3).Contains(from),"restore untimed plan");
            Edit(from,3);DeleteConfirm();CloseEditor();Assert(state.Items.Contains(from),"cancel delete");CloseEditor();
            var many=Enumerable.Range(0,28).Select(i=>new Entry{Text="拥挤测试 "+i,X=18,Y=0}).ToList();
            ArrangeZone(many,many[5]);
            Assert(Separate(many),"overlap handling for long lists");
            state.Tab=0;SelectDate(new DateTime(2027,5,31));Shot("sixrows");
            Tap(65,147);Assert(panel=="months","year & month jump");Shot("months");
            SelectDate(new DateTime(2028,2,29));StepMonth(1);Assert(selected.Month==3,"leap day");
            testClock=new DateTime(2026,12,31,23,59,58);selected=lastDate=Now.Date;RefreshTime();
            state.Items.ForEach(i=>i.Done=true);Build();Edit(null,0);ShowMode(true);
            Assert(editor.Day.Year==2027 && editor.Minute.Text=="09","midnight suggestion");
            editor.Body.Text="明年见";SaveEdit();testClock=Now.AddMinutes(11);RefreshTime();
            Assert(alert && firstAlarm.Text=="明年见","new year overdue");
            Edit(null,0);editor.Body.Text="草稿";testClock=Now.AddDays(1);RefreshTime();
            Assert(editor!=null && editor.Body.Text=="草稿","preserve draft at rollover");
            CloseEditor();Finish(firstAlarm);
            Pin();Assert(Topmost,"pin on");Pin();Assert(!Topmost,"pin off");
            Pump();
            var ptbody=PointToScreen(new Point(100,100));
            var ptkey=PointToScreen(new Point(Pad+W-61,Pad+24));
            var pbody=new System.Drawing.Point((int)ptbody.X,(int)ptbody.Y);
            var pkey=new System.Drawing.Point((int)ptkey.X,(int)ptkey.Y);
            Assert(WindowFromPoint(pbody)==Native.Handle(this),"unlocked content receives native pointer");
            Lock(true);Pump();var style=Native.GetWindowLong(Native.Handle(this),-20);
            Assert(WindowFromPoint(pbody)==Native.Handle(behind),"locked content passes pointer to window underneath");
            Assert(WindowFromPoint(pkey)==Native.Handle(key),"lock icon receives native pointer");
            Assert((style&0x80020)==0x80020 && key!=null && key.IsVisible,"locked main window layered+transparent, independent key active");
            Assert((Native.GetWindowLong(Native.Handle(key),-20)&0x20)==0,"key remains interactive");
            Lock(false);Assert((Native.GetWindowLong(Native.Handle(this),-20)&0x20)==0 && !key.IsVisible,"unlock restores hit testing");
            TestMiniLock(behind,pbody,pkey);
            behind.Close();
            var disk=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","sampledata"));
            disk.Save(state);var reload=disk.Load();Assert(reload.Items.Count==state.Items.Count && reload.Items.Last().Text=="明年见"&&reload.Items.Last().Done,"JSON roundtrip");
            disk.Save(state);File.WriteAllText(System.IO.Path.Combine(disk.Folder,"plans.json"),"{}");
            Assert(disk.Load().Items.Count==state.Items.Count,"backup recovery");
            state.Items.Clear();
            testClock=new DateTime(2027,1,31,10,12,15);
            selected=lastDate=Now.Date;Build();
            Tap(321,181);Tap(230,335);editor.Body.Text="月末提醒";Tap(150,294);Tap(270,422);
            Assert(editor.Day==new DateTime(2027,2,28),"end-of-month shortcut clamps to February");
            Tap(276,333);Tap(238,465);
            Assert(editor==null&&state.Items.Single().Due==new DateTime(2027,2,28,10,32,0),"save reminder after choosing next month and incrementing");
            Tap(295,147);Tap(170,202);Assert(editor!=null&&editor.Timed,"edit saved reminder");
            Tap(276,333);Tap(238,465);
            Assert(state.Items.Single().Due==new DateTime(2027,2,28,10,42,0),"edit without resetting a future date");
            Edit(null,0);ShowMode(true);editor.Body.Text="别丢掉我";OpenPicker();
            testClock=new DateTime(2027,2,28,10,43,0);RefreshTime();
            Assert(alert&&editor.Picker!=null&&editor.Body.Text=="别丢掉我","new alert keeps picker and draft");
            DismissPicker();CloseEditor();Finish(firstAlarm);
            Panel("");TestSchedules();TestExtras();TestMatrix();TestHarvest();TestClock15();TestWeekly();TestQuickAdd();TestTransfer();TestFeatures16();TestRepeat17();TestDaySheets();TestFeatures17();
            state.Items.Clear();testClock=new DateTime(2026,12,19,8,2,3);selected=Now.Date;
            RefreshTime();Build();
            Width=(W+Pad*2)*factors[0];Height=(H+Pad*2)*factors[0];Shot("small");
            Width=(W+Pad*2)*factors[2];Height=(H+Pad*2)*factors[2];Shot("large");
        }
    }
}
