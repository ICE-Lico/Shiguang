using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class Widget
    {
        void QuickShot(string name){
            quickWindow.UpdateLayout();Pump();
            var img=new RenderTargetBitmap((int)quickWindow.Width,(int)quickWindow.Height,96,96,PixelFormats.Pbgra32);
            img.Render((Visual)quickWindow.Content);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(img));
            using(var file=File.Create(@"build\"+name+".png"))encoder.Save(file);
        }
        void TestQuickAdd(){
            var now=new DateTime(2026,12,19,16,8,13); // Saturday
            Action<string,string,int,int,int,int> check=(input,title,days,h,m,repeat)=>{
                var parse=QuickTime.Parse(input,now);
                Assert(parse!=null&&parse.Title==title&&parse.Due==now.Date.AddDays(days).AddHours(h).AddMinutes(m)
                    &&parse.Repeat==repeat,"quick add parses "+input);
            };
            check("明早9点开会","开会",1,9,0,0);
            check("30分钟后拿快递","拿快递",0,16,38,0);
            check("每天晚上10点背单词","背单词",0,22,0,1);
            check("下周一下午3点交报告","交报告",2,15,0,0);
            check("每周五下午5点健身","健身",6,17,0,3);
            check("Meeting tomorrow at 9am","Meeting",1,9,0,0);
            check("Pick up parcel in 30 minutes","Pick up parcel",0,16,38,0);
            check("Study English every day at 10pm","Study English",0,22,0,1);
            check("Submit report next Monday at 3pm","Submit report",2,15,0,0);
            check("Gym every Friday at 5pm","Gym",6,17,0,3);
            check("工作日十一点半吃饭","吃饭",2,11,30,2);
            check("Review every weekday at 12:05 PM","Review",2,12,5,2);
            check("Tomorrow at 12am, launch","launch",1,0,0,0);
            check("明早7:30晨跑","晨跑",1,7,30,0);
            check("明早八点钟买一点水果","买一点水果",1,8,0,0);
            check("今晚12点关灯","关灯",1,0,0,0);
            foreach(string raw in new[]{"No deadline","明早9点","明天25点开会","明天9:99出门","Study tomorrow 3",
                "明早9点开会明晚6点聚餐","Book in 10 minutes at desk","30分钟后","明早9点或10点开会",
                "Tomorrow at 4pm or 5pm call Pat","Gym every other Friday at 5pm"})
                Assert(QuickTime.Parse(raw,now)==null,"quick add preserves "+raw);

            state.Items.Clear();state.Tab=1;state.Theme=3;state.Mini=false;state.Locked=false;
            testClock=now;selected=lastDate=Now.Date;state.Language=1;ApplyLanguage();
            RefreshTime();OpenHotkeySettings();Shot("hotkey");
            Assert(quickSource==null&&QuickName=="Ctrl + Alt + Q"&&SupportedQuick(0x64a)&&
                !SupportedQuick(0x24a)&&!SupportedQuick(0x37b),"default shortcut and key validation without system registration");
            Tap(288,167);Assert(state.QuickDisabled,"disable global shortcut");
            Tap(288,167);Assert(!state.QuickDisabled,"enable global shortcut");
            Panel("");Edit(null,1);editor.Body.Text="正在编辑的计划";
            Func<Canvas> card=()=>((Canvas)((Viewbox)quickWindow.Content).Child).Children.OfType<Canvas>().Single();
            Func<TextBox> box=()=>card().Children.OfType<TextBox>().Single();
            Func<Canvas> body=()=>card().Children.OfType<Canvas>().Single();
            Action<Button> click=b=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));
            Action<Canvas,double> press=(p,x)=>click(p.Children.OfType<Button>().Single(i=>Canvas.GetLeft(i)==x));
            Action<Key> keyDown=k=>box().RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,PresentationSource.FromVisual(quickWindow),
                Environment.TickCount,k){RoutedEvent=Keyboard.PreviewKeyDownEvent});
            ShowQuick();box().Text="每周五下午5点健身";QuickShot("quick");
            quickWindow.Close();ShowQuick();
            Assert(box().Text=="每周五下午5点健身","quick draft survives hiding");
            keyDown(Key.Enter);
            Assert(quickWindow==null&&editor!=null&&editor.Body.Text=="正在编辑的计划"&&
                state.Items.Single().Text=="健身"&&state.Items.Single().Repeat==3,"quick save preserves planner editor");
            CloseEditor();ChangeLanguage(true);OpenHotkeySettings();Shot("hotkeyEN");Panel("");
            ShowQuick();box().Text="Gym every Friday at 5pm";QuickShot("quickEN");
            press(body(),174);press(card(),282);
            Assert(!state.Items.Last().Timed&&state.Items.Last().Text=="Gym every Friday at 5pm","remove detected time to save verbatim");
            ShowQuick();box().Text="Practice";press(body(),210);QuickShot("quickZoneEN");
            var choice=body().Children.OfType<Button>().First(b=>Canvas.GetTop(b)==39&&Canvas.GetLeft(b)==191);
            click(choice);
            press(body(),0);press(body(),214);QuickShot("quickEditEN");
            click(body().Children.OfType<Button>().Single(b=>Canvas.GetTop(b)==39&&Canvas.GetLeft(b)==0));
            Func<Canvas> calendar=()=>body().Children.OfType<Canvas>().Single();
            press(calendar(),171);QuickShot("quickCalendarEN");
            click(calendar().Children.OfType<Canvas>().Single().Children.OfType<Button>()
                .First(b=>System.Windows.Automation.AutomationProperties.GetName(b)=="Jan 19, 2027"));
            Assert(quickDraft.Day==new DateTime(2027,1,19),"quick calendar crosses year boundary");
            body().Children.OfType<TextBox>().Last().Text="24:61";press(card(),282);
            Assert(quickWindow!=null&&state.Items.Count==2,"invalid time keeps the quick draft");
            body().Children.OfType<TextBox>().Last().Text="18:47";press(card(),282);
            var last=state.Items.Last();
            Assert(last.Zone==0&&last.Due==new DateTime(2027,1,19,18,47,0)&&last.Repeat==1,"manual time, repeat and quadrant");
            ShowQuick();box().Text="Cancel";keyDown(Key.Escape);
            Assert(quickDraft==null&&quickWindow==null&&state.Items.Count==3,"cancel discards the draft");
            Action<string> replace=text=>{box().SelectAll();box().SelectedText=text;};
            Action manualTime=()=>{
                ShowQuick();box().Text="明早9点开会";press(body(),0);
                body().Children.OfType<TextBox>().Single().Text="10:00";
            };
            manualTime();press(body(),214);replace("");
            Assert(!quickDraft.Manual&&!quickDraft.Timed&&quickDraft.Repeat==0,"clearing quick input discards manual time");
            box().Text="后天下午3点取快递";keyDown(Key.Enter);
            Assert(state.Items.Last().Text=="取快递"&&state.Items.Last().Due==now.Date.AddDays(2).AddHours(15),
                "typing after clearing uses the new reminder");
            manualTime();replace("后天下午3点取快递");keyDown(Key.Enter);
            Assert(state.Items.Last().Text=="取快递"&&state.Items.Last().Due==now.Date.AddDays(2).AddHours(15),
                "replacing the selection with a different time overrides the manual correction");
            manualTime();replace("明早9点讨论活动");keyDown(Key.Enter);
            Assert(state.Items.Last().Text=="讨论活动"&&state.Items.Last().Due==now.Date.AddDays(1).AddHours(10),
                "title-only edits preserve a manual correction");
            manualTime();press(body(),214);replace("Gym every Friday at 5pm");keyDown(Key.Enter);
            Assert(state.Items.Last().Text=="Gym"&&state.Items.Last().Due==now.Date.AddDays(6).AddHours(17)&&state.Items.Last().Repeat==3,
                "pasting a different recurring phrase replaces both the time and repeat rule");
            Hide();state.Mini=true;state.Locked=true;
            bool handled=false;quickId=0x5351;
            QuickMessage(IntPtr.Zero,0x312,new IntPtr(quickId),IntPtr.Zero,ref handled);
            quickId=0;Pump();
            Assert(handled&&quickWindow!=null,"simulated WM_HOTKEY dispatch opens the independent quick window");
            box().Text="Read in 5 minutes";press(card(),282);
            Assert(!IsVisible&&state.Mini&&state.Locked&&state.Items.Last().Text=="Read","quick add preserves hidden, mini and lock modes");
            state.Mini=state.Locked=false;state.Theme=0;state.Tab=0;state.Items.Clear();ChangeLanguage(false);Show();Pump();
        }
    }
}
