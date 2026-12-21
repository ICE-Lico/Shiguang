using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Generic;

namespace Shiguang
{
    partial class Widget
    {
        void TestMiniLock(Window behind,System.Drawing.Point body,System.Drawing.Point unlock){
            int tab=state.Tab;
            Tap(226,24);UpdateLayout();Pump();
            Assert(state.Mini&&Height==148&&root.Height==148&&surface.Height==Head&&focusNav==null,
                "fold button reduces the real window and removes bottom pages");
            Assert(WindowFromPoint(new System.Drawing.Point(body.X,body.Y+108))==Native.Handle(behind),
                "mini clock does not intercept the area below it");
            Lock(true);Pump();Shot("miniLocked");
            Assert(state.Locked&&state.Mini&&key.IsVisible&&WindowFromPoint(unlock)==Native.Handle(key),
                "independent unlock button stays visible over a locked mini clock");
            Assert(WindowFromPoint(body)==Native.Handle(behind),"locked mini clock passes clicks through");
            var sample=new Entry{Text="Task strip"};
            state.Items.Add(sample);state.CurrentId=sample.Id;Build();SyncKey();Pump();
            var stripPoint=PointToScreen(new Point(75,Pad+Head+16));
            Assert(Height==180&&WindowFromPoint(new System.Drawing.Point((int)stripPoint.X,(int)stripPoint.Y))==Native.Handle(behind)
                &&WindowFromPoint(unlock)==Native.Handle(key),"locked task strip passes through while the unlock icon remains clickable");
            state.CurrentId=null;state.Items.Remove(sample);Build();SyncKey();Pump();
            var button=(((Viewbox)key.Content).Child as Canvas).Children.OfType<Button>().Single();
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,button));Pump();
            Assert(!state.Locked&&!key.IsVisible&&state.Mini,"mini unlock restores editing without expanding");
            var hit=(Border)surface.InputHitTest(new Point(92,55));
            var twice=new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left){
                RoutedEvent=Mouse.MouseDownEvent
            };
            // Route a real WPF double press in the off-screen fixture, without moving the user's mouse.
            typeof(MouseButtonEventArgs).GetProperty("ClickCount").SetValue(twice,2,null);
            hit.RaiseEvent(twice);Pump();
            Assert(!Compact&&twice.Handled,"double-clicking the scenery expands the clock");
            Assert(state.Tab==tab&&!Compact&&Height==550,"restore previous tab and window size");
            foreach(bool mini in new[]{true,false}){
                SwitchClockView(true);
                var guard=System.Diagnostics.Stopwatch.StartNew();
                while(folding&&guard.ElapsedMilliseconds<2500){Pump();System.Threading.Thread.Sleep(12);}
                Assert(state.Mini==mini&&Height==(mini?148:550)&&!folding&&root.Clip==null&&root.IsHitTestVisible,
                    "animated view change ends with correct geometry and hit testing "+mini);
            }
        }
        static IEnumerable<DependencyObject> ChildrenOf(DependencyObject parent){
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){
                var c=VisualTreeHelper.GetChild(parent,i);
                yield return c;
                foreach(var d in ChildrenOf(c))yield return d;
            }
        }
        void CheckEnglish(string name){
            Shot(name);
            var ui=ChildrenOf(surface).ToList();
            var strings=ui.OfType<TextBlock>().Select(t=>t.Text)
                .Concat(ui.OfType<FrameworkElement>().Where(el=>el.ToolTip is string).Select(el=>(string)el.ToolTip));
            var untranslated=strings.Where(s=>!string.IsNullOrEmpty(s)&&s!="简体中文"&&s.Any(c=>c>=0x4e00&&c<=0x9fff)).ToList();
            Assert(untranslated.Count==0,name+" translated UI and tooltips "+string.Join(", ",untranslated));
        }
        void TestClock15(){
            state.Items.Clear();state.Tab=0;state.Theme=1;panel="";state.Timer=new FocusSession();
            testClock=new DateTime(2026,12,17,17,59,10);selected=lastDate=Now.Date;
            RefreshTime();Build();Tap(226,24);Shot("mini");
            testClock=Now.AddMinutes(1);RefreshTime();Shot("miniNight");
            Assert(Compact&&night&&date.Text.Contains("周四")&&clock.Text=="18:00","mini clock updates at sunset");
            state.Timer.Start(25,Now);testClock=Now.AddMinutes(10);RefreshTime();Shot("miniFocus");
            Assert(Compact&&miniTrack.Visibility==Visibility.Visible&&Math.Abs(miniProgress.Width/miniTrack.Width-.4)<.001,
                "mini focus progress without a second timer");
            var alarm=new Entry{Text="给家里打电话",Zone=1};
            alarm.Schedule(Time.Minute(Now).AddMinutes(1),0,Now);state.Items.Add(alarm);
            Lock(true);testClock=Now.AddMinutes(1);RefreshTime();Shot("miniAlarmLocked");
            Assert(Compact&&alert&&firstAlarm==alarm&&key.IsVisible&&Height==180&&miniCountdown.Text=="14:00","locked reminder keeps small size and unlock key");
            Lock(false);Tap(236,96);
            Assert(!alert&&Compact&&alarm.Due==Time.Minute(Now).AddMinutes(5),"snooze without expanding the mini clock");
            testClock=Now.AddMinutes(5);RefreshTime();Tap(310,94);
            Assert(alarm.Done&&alarm.CompletedAt==Now.Ticks&&!alert&&Compact,"mini completion uses actual time");
            Finish(alarm);Assert(!alarm.Done&&alarm.CompletedAt==0,"reopening a task clears its completion timestamp");
            alarm.Schedule(Now,1,Now);Finish(alarm);
            Assert(state.Items.Single(i=>i.History).CompletedAt==Now.Ticks&&alarm.CompletedAt==0,
                "each recurring occurrence receives its own completion timestamp");
            alarm.Steps=new List<PlanStep>{new PlanStep{Text="准备"}};
            Finish(alarm);
            Assert(editor!=null&&stepDraft!=null&&!Compact&&Height==550,"open full subtask editor from mini reminder");
            CloseSteps(false);Assert(Compact&&Height==180,"subtask dialog returns to mini");
            Panel("settings");Assert(!Compact&&state.Mini,"mini temporarily expands to show settings");
            Tap(245,142);Shot("settingsSwitched");
            Assert(En&&Title=="Shiguang"&&state.Items[0].Text=="给家里打电话","language changes live without modifying task text");
            var db=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","clock15"));
            db.Save(state);var copy=db.Load();
            Assert(copy.Mini&&copy.Language==2&&copy.Timer.Running&&copy.Items.Single(i=>i.History).CompletedAt==Now.Ticks,
                "mode, language, focus and completion times survive restart");
            File.WriteAllText(System.IO.Path.Combine(db.Folder,"plans.json"),"{\"Items\":[{\"Text\":\"old\",\"Done\":true}]}");
            var old=db.Load();
            Assert(!old.Mini&&old.Language==1&&old.Items.Single().CompletedAt==0,
                "legacy profile keeps Chinese and no invented completion times");
            Tap(303,75);Assert(Compact&&Height==180,"closing settings restores preferred mode");
            state.Items.Clear();state.Theme=0;state.Timer=new FocusSession();state.Tab=0;
            testClock=new DateTime(2026,8,14,9,12,32);selected=lastDate=Now.Date;RefreshTime();Build();
            CheckEnglish("miniEN");ToggleMini();
            foreach(int size in new[]{0,2,1}){
                state.Size=size;scale=factors[size];Width=(W+2*Pad)*scale;
                ToggleMini();UpdateLayout();
                // Windows rounds the native outer rectangle to the nearest device pixel.
                double pixels=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M22;
                Assert(Compact&&surface.Height==Head&&Math.Abs(Height-(Head+Pad*2)*scale)*pixels<=1&&
                    Math.Abs(Width-(W+2*Pad)*scale)*pixels<=1,"mini size preset "+size+" at "+Width+" x "+Height);
                ToggleMini();
            }
            string[] names={"Book train tickets","Pack a camera","Pick up a parcel","Sort photos","Read a book"};
            for(int n=0;n<names.Length;n++){
                var item=new Entry{Text=names[n],Zone=n==4?1:n,X=new[]{89,10,75,22,85}[n],Y=new[]{4,15,45,54,68}[n]};
                if(n<3)item.Schedule(Now.Date.AddHours(10+n*4),n==1?3:0,Now.AddHours(-2));
                if(n==1)item.Steps=new List<PlanStep>{new PlanStep{Text="Charge battery",Done=true},new PlanStep{Text="Pack lens"}};
                state.Items.Add(item);
            }
            Build();CheckEnglish("calendarEN");
            Tap(320,26);CheckEnglish("settingsEN");Tap(303,75);
            Tap(62,146);CheckEnglish("monthsEN");Panel("");
            Tap(183,146);Assert(panel=="weekly","calendar opens weekly report");
            CheckEnglish("weekEmptyEN");Panel("");
            Tap(179,500);CheckEnglish("matrixEN");
            Edit(state.Items[1],1);CheckEnglish("editEN");OpenPicker();CheckEnglish("pickerEN");DismissPicker();
            OpenSteps(false);CheckEnglish("stepsEN");CloseSteps(false);CloseEditor();
            Panel("lists");CheckEnglish("listEN");Panel("");
            Tap(291,500);CheckEnglish("focusEN");Tap(278,146);CheckEnglish("emptyBasketEN");Panel("");
            state.Timer.Start(15,Now);testClock=Now.AddMinutes(16);RefreshTime();CheckEnglish("ripeEN");
            Tap(278,146);CheckEnglish("basketEN");Panel("");
            testClock=state.Items[0].Due;RefreshTime();CheckEnglish("alarmEN");Tap(117,95);CheckEnglish("alertsEN");Panel("");
            state.Items.Clear();state.Timer=new FocusSession();state.Tab=0;state.Theme=0;
            Panel("settings");Tap(106,142);Tap(303,75);
            Assert(!En&&Title=="拾光计划","switch back to Chinese");
        }
    }
}
