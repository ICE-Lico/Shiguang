using System;
using System.Collections.Generic;
using System.Linq;
namespace Shiguang
{
    partial class Widget
    {
        void TestExtras(){
            state.Items.Clear();state.Theme=1;state.Tab=1;panel="";
            testClock=new DateTime(2026,12,21,10,0,0);selected=lastDate=Now.Date;
            RefreshTime();Build();
            Tap(67,236);editor.Body.Text="周末露营";Tap(230,137);
            Assert(stepDraft!=null&&!stepDraft.Direct,"checklist editor opens from main draft");
            stepDraft.Input.Text="收好帐篷";Tap(295,162);
            AppendSteps("带上防潮垫\r\n装好手电筒\n\n准备晚餐");
            Tap(47,208);
            Assert(stepDraft.Items.Count==4&&stepDraft.Items[0].Done,"multiple lines and individual step");
            Shot("addsteps");Tap(208,441);
            Assert(editor.Steps.Count==4&&state.Items.Count==0,"changes stay in draft");
            Tap(240,389);
            var plan=state.Items.Single();
            Assert(plan.StepSummary=="1/4"&&!plan.Timed,"save untimed checklist");
            Tap(144,207);Assert(stepDraft!=null&&stepDraft.Direct,"progress chip opens quick checklist");
            Tap(48,250);Shot("quicksteps");Tap(260,440);
            Assert(plan.StepSummary=="2/4","save progress without completing plan");
            Tap(144,207);Tap(48,291);Tap(65,443);
            Assert(plan.StepSummary=="2/4","cancel keeps original steps");
            Tap(30,208);Assert(stepDraft!=null&&!plan.Done,"protect unfinished steps");
            Tap(150,437);Assert(plan.Done&&plan.StepsDone==4,"finish whole plan explicitly");
            Finish(plan);
            plan.Steps[0].Done=plan.Steps[1].Done=false;
            plan.Schedule(Now.AddHours(1),1,Now);Build();
            Finish(plan);CloseSteps(true,true);
            var snapshot=state.Items.Single(i=>i.History);
            Assert(plan.StepsDone==0&&snapshot.StepsDone==4&&plan.Due.Date==Now.Date.AddDays(1),"recurring steps reset with archive");
            plan.Steps[2].Done=true;plan.Steps[0].Text="整理背包";
            Assert(snapshot.Steps[0].Text=="收好帐篷","independent history snapshot");
            state.Items.Add(new Entry{Text="写报告",Zone=0,Steps=new List<PlanStep>{new PlanStep{Text="整理数据",Done=true},new PlanStep{Text="绘制图表"}}});
            var report=state.Items.Last();
            var timed=new Entry{Text="取快递",Zone=2};
            timed.Schedule(Now.AddHours(3),0,Now.AddHours(-3));state.Items.Add(timed);
            state.Items.Add(new Entry{Text="选张新壁纸",Zone=3});
            Build();Shot("checkboard");
            Tap(292,149);listSearch.Text="整理";Pump();Shot("findplans");
            Assert(FilterPlans(listQuery).Count==2,"step matches in timed and untimed plans");
            Tap(209,144);Assert(FilterPlans(listQuery).Single()==report,"filter active search");
            Tap(192,202);editor.Body.Text="写本周报告";SaveEdit();
            Assert(panel=="lists"&&listQuery=="整理"&&report.Text=="写本周报告","editing keeps filter and query");
            Tap(280,144);listSearch.Text="帐篷";
            Assert(showCompleted&&FilterPlans(listQuery).Single()==snapshot,"search completed step snapshot");
            Panel("");Panel("lists");
            Assert(!showCompleted&&listQuery==""&&FilterPlans("").Count==4,"reopening list resets filters");
            Panel("");
            foreach(int minutes in new[]{15,30,60}){
                testClock=timed.Due;RefreshTime();Tap(102,91);Tap(minutes==15?164:minutes==30?223:283,318);
                Assert(!alert&&timed.Due==Now.AddMinutes(minutes),"alert delay "+minutes);
            }
            Tap(290,497);Assert(state.Tab==2,"focus page in navigation");Shot("timernew");
            Tap(55,383);Tap(175,430);
            Assert(state.Timer.Running&&state.Timer.Minutes==15,"choose 15 minute session");
            testClock=Now.AddMinutes(7);RefreshTime();Shot("timermiddle");
            Tap(112,430);testClock=Now.AddMinutes(2);RefreshTime();
            Assert(state.Timer.Paused&&state.Timer.RemainingSeconds(Now)==480,"pause freezes countdown");
            Tap(115,430);Tap(65,500);testClock=Now.AddMinutes(7);RefreshTime();
            Assert(state.Tab==0&&focusNav.Text=="01:00","live badge while on calendar");Shot("timerbadge");
            var db=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","extras"));
            db.Save(state);var roundtrip=db.Load();
            Assert(roundtrip.Timer.Running&&roundtrip.Timer.RemainingSeconds(Now)==60&&roundtrip.Items.First().StepSummary=="1/4","restart restores timer and steps");
            testClock=Now.AddMinutes(1);RefreshTime();RefreshTime();
            Assert(state.Timer.Finished&&state.Timer.TodayCount(Now)==1&&state.Timer.TodayMinutes(Now)==15,"finish counted once");
            Tap(292,495);Shot("timerdone");
            Tap(251,430);Assert(state.Timer.Running&&state.Timer.Rest,"start short break");
            testClock=Now.AddMinutes(5);RefreshTime();Shot("timerrest");
            Assert(state.Timer.TodayCount(Now)==1&&state.Timer.Finished,"break excluded from focus minutes");
            Tap(252,430);Tap(281,430);Tap(281,430);
            Assert(!state.Timer.InProgress&&!state.Timer.Finished,"two-step stop without awarding focus");
            testClock=new DateTime(2026,12,21,23,53,0);RefreshTime();
            state.Timer.Start(25,Now);testClock=Now.AddMinutes(26);RefreshTime();
            Assert(state.Timer.TodayMinutes(Now)==25,"midnight focus counted on completion day");
            var finished=new Entry{Done=true,Steps=new List<PlanStep>{new PlanStep{Text="复核",Done=true}}};
            finished.Schedule(Now.AddDays(1),0,Now);
            Assert(!finished.Done&&finished.StepsDone==0,"new date for archived plan starts fresh");
            state.Timer=new FocusSession();state.Tab=0;state.Theme=0;panel="";
        }
    }
}
