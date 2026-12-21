using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Shiguang
{
    partial class Widget
    {
        void TestCopiedProfile(string folder){
            var a=new LocalStore(Path.Combine(folder,"computerA"));
            var b=new LocalStore(Path.Combine(folder,"computerB"));
            var left=new State();left.InitTracking(a.Folder);
            left.Items.Add(new Entry{Text="共享计划"});left.TrackChanges();a.Save(left);
            Directory.CreateDirectory(b.Folder);
            File.Copy(Path.Combine(a.Folder,"plans.json"),Path.Combine(b.Folder,"plans.json"));
            left=a.Load();left.InitTracking(a.Folder);
            var right=b.Load();right.InitTracking(b.Folder);
            left.Items[0].Text="A";left.TrackChanges();
            right.Items[0].Text="B1";right.TrackChanges();b.Save(right);
            right=b.Load();right.InitTracking(b.Folder);right.Items[0].Text="B2";right.TrackChanges();
            Assert(left.DataCopy().Versions.Single().Value.Writers.Count==1&&
                right.DataCopy().Versions.Single().Value.Writers.Count==2,"restarts reuse the same installation ID");
            Assert(left.PreviewImport(right.DataCopy()).Conflicts.Count==1&&right.PreviewImport(left.DataCopy()).Conflicts.Count==1,
                "copying plans.json cannot hide divergent edits even with unequal edit counts");
            var blocked=new State();blocked.InitTracking(Path.Combine(a.Folder,"plans.json"));
            blocked.Items.Add(new Entry{Text="只读目录"});blocked.DataCopy().Check();
            Assert(blocked.Items.Count==1,"unwritable installation ID falls back to a session ID");
        }
        void TestRepeatImport(DateTime now){
            var a=new State();var b=new State();var task=new Entry{Text="每日打卡"};
            task.Schedule(now,1,now.AddHours(-1));a.Items.Add(task);b.LoadData(a.DataCopy());
            a.Complete(task,now.AddSeconds(10));
            var delayed=b.Items.Single();delayed.Postpone(now,5);
            b.Complete(delayed,now.AddMinutes(6));
            var plan=b.PreviewImport(a.DataCopy());
            Assert(plan.Added==0&&plan.Conflicts.Count==0,"same recurring completion matches despite snooze and different completion times");
            b.LoadData(plan.Build());a.LoadData(a.PreviewImport(b.DataCopy()).Build());
            Assert(b.Items.Single(i=>i.History).CompletedAt==now.AddSeconds(10).Ticks&&a.Items.Count==2&&
                !a.PreviewImport(b.DataCopy()).Changed&&!b.PreviewImport(a.DataCopy()).Changed,
                "same occurrence converges on the earliest completion and is counted once");
            var next=a.Items.Single(i=>!i.History);a.Complete(next,now.AddDays(1));
            b.LoadData(b.PreviewImport(a.DataCopy()).Build());
            Assert(b.Items.Count(i=>i.History)==2,"different recurring slots retain separate completion records");
        }
        void TestTransfer(){
            var now=new DateTime(2026,12,18,10,0,0);
            var folder=Path.Combine(Environment.CurrentDirectory,"build","transfer-tests",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            TestCopiedProfile(folder);TestRepeatImport(now);
            var file=Path.Combine(folder,"export.json");
            var a=new State{Language=2,Theme=3};
            var first=new Entry{Text="备份计划",Estimate=2,Steps=new List<PlanStep>{new PlanStep{Text="清单"}}};
            var second=new Entry{Text=first.Text};
            a.Items.Add(first);a.Items.Add(second);
            a.Timer.Start(5,now,first,true);a.Timer.Advance(now.AddMinutes(5));
            a.InitTracking();
            a.DataCopy().Write(file);
            var source=TransferData.Read(file);
            var b=new State{Language=1,Theme=1,Mini=true,CurrentId=first.Id};
            b.Timer.Start(31,now,first);b.InitTracking();
            var plan=b.PreviewImport(source);
            Assert(plan.Added==2&&plan.Fruits==1&&b.Items.Count==0,"preview counts same-title tasks separately without modifying local data");
            b.LoadData(plan.Build());
            Assert(b.Language==1&&b.Mini&&b.Theme==1&&b.CurrentId==first.Id&&b.Timer.Running&&
                b.Timer.RemainingSeconds(now)==31*60&&b.Timer.Harvests.Single().TaskName==first.Text,
                "import preserves local preferences, selection and live timer, including 5-minute work history");
            Assert(!b.PreviewImport(source).Changed,"duplicate tasks and harvests are skipped");

            first.Steps[0].Done=true;b.Items.Single(x=>x.Id==second.Id).X=0.4;
            plan=b.PreviewImport(a.DataCopy());
            Assert(plan.Updated==1&&plan.Conflicts.Count==0,"independent edits merge without conflict");
            b.LoadData(plan.Build());
            Assert(b.Items.Single(x=>x.Id==first.Id).Steps.Single().Done&&b.Items.Single(x=>x.Id==second.Id).X==0.4&&
                !b.PreviewImport(source).Changed,"older backups cannot revert either side");
            var storeTest=new LocalStore(folder);b.TrackChanges();storeTest.Save(b);
            b=storeTest.Load();b.InitTracking();
            Assert(!b.PreviewImport(a.DataCopy()).Changed,"task versions survive restart and normalization");

            first.Text="导入版";b.Items.Single(x=>x.Id==first.Id).Text="本机版";
            plan=b.PreviewImport(a.DataCopy());
            Assert(plan.Conflicts.Count==1,"concurrent edits identified");
            for(int j=1;j<=3;j++){
                plan.Conflicts.Single().Choice=j;
                var data=plan.Build();
                Assert(data.Items.Count==(j==3?3:2)&&data.Items.Single(x=>x.Id==first.Id).Text==(j==2?"导入版":"本机版"),
                    "resolve conflict, option "+j);
            }
            b.LoadData(plan.Build());
            Assert(!b.PreviewImport(a.DataCopy()).Changed&&b.Items.Count(x=>x.Text==first.Text)==1,
                "keep-both resolution is idempotent");
            a.LoadData(a.PreviewImport(b.DataCopy()).Build());
            a.Items.RemoveAll(i=>i.Id==first.Id);
            plan=b.PreviewImport(a.DataCopy());
            Assert(plan.Removed==1&&plan.Conflicts.Count==0,"one-sided deletion tracked");
            b.LoadData(plan.Build());
            Assert(!b.PreviewImport(source).Changed&&b.Items.All(i=>i.Id!=first.Id),"old backup cannot resurrect deleted tasks");
            a.Items.RemoveAll(i=>i.Id==second.Id);
            b.Items.Single(i=>i.Id==second.Id).Text="编辑";
            plan=b.PreviewImport(a.DataCopy());
            Assert(plan.Conflicts.Single().Incoming==null,"delete vs edit requires a choice");
            plan.Conflicts.Single().Choice=1;
            Assert(plan.Build().Items.Any(i=>i.Id==second.Id),"keep edited task despite incoming deletion");
            plan.Conflicts.Single().Choice=2;
            Assert(plan.Build().Items.All(i=>i.Id!=second.Id),"accept deletion despite local edits");
            b.Items.Add(new Entry{Text="快捷添加"});
            Assert(!plan.Current(b),"changes while reviewing invalidate preview");
            plan=b.PreviewImport(a.DataCopy());b.Timer.Advance(now.AddHours(1));
            Assert(!plan.Current(b),"new harvest during preview invalidates preview");

            var old=new State();old.Items.Add(new Entry{Id=null,Text="旧版"});old.Items.Add(new Entry{Id=null,Text="旧版"});
            old.Timer.SetHarvests(new List<Harvest>{new Harvest{Id=null,Minutes=25,LocalTicks=now.Ticks}});
            var legacy=old.DataCopy();string fruitId=legacy.Harvests[0].Id;
            old.Items.ForEach(e=>e.Id=null);old.Timer.Harvests[0].Id=null;old.InitTracking();
            Assert(old.Items[0].Id!=old.Items[1].Id&&legacy.Items[0].Id==old.Items[0].Id&&
                fruitId==old.Timer.Harvests[0].Id,"stable distinct legacy identifiers");
            var bad=TransferData.Read(file);bad.Items.Add(bad.Items[0]);
            bool invalid=false;
            try{b.PreviewImport(bad);}catch(InvalidDataException){invalid=true;}
            Assert(invalid,"duplicate task IDs rejected");
            invalid=false;
            try{TransferData.Read(Path.Combine(folder,"plans.json"));}catch(InvalidDataException){invalid=true;}
            Assert(invalid,"raw profiles do not count as portable JSON");
            invalid=false;bad=TransferData.Read(file);bad.Items[0].When=-1;
            try{b.PreviewImport(bad);}catch(InvalidDataException){invalid=true;}
            Assert(invalid,"invalid dates are rejected before application");
            invalid=false;
            try{b.DataCopy().Write(file);}catch(IOException){invalid=true;}
            Assert(invalid&&TransferData.Read(file).Items.Count==2,"existing export never overwritten");

            state.Timer=new FocusSession();state.Items.Clear();state.Language=1;state.Theme=0;
            state.Tab=1;state.Mini=false;state.Locked=false;state.CurrentId=null;
            testClock=now;selected=lastDate=now.Date;ApplyLanguage();state.LoadData(new State().DataCopy());
            var card=new Entry{Text="整理旅行照片",Zone=1};state.Items.Add(card);
            var other=new State();other.LoadData(state.DataCopy());
            card.Text="整理旅行照片，挑选封面";other.Items[0].Text="整理照片，发给家人";
            var missed=new Entry{Text="写明信片"};
            missed.Schedule(now.AddDays(-5),1,now.AddDays(-6));other.Items.Add(missed);
            OpenTransfer();Shot("transfer");
            ChangeLanguage(true);Shot("transferEN");
            transfer=state.PreviewImport(other.DataCopy());Build();Shot("mergeEN");
            ChangeLanguage(false);Shot("merge");
            Tap(264,362);Tap(236,438);
            Assert(transferApplied&&state.Items.Count==3&&Separate(state.Zone(1).ToList()),"preview resolves conflict and separates overlapping cards");
            Assert(state.Items.Single(i=>i.Id==missed.Id).Due==now,"overdue repeats advance before saving the undo checkpoint");
            testClock=now.AddSeconds(1);RefreshTime();
            Assert(panel=="transfer"&&transferApplied,"imported reminder preserves the undo screen");
            Tap(150,375);
            Assert(!transferApplied&&state.Items.Count==1&&state.Items[0].Text==card.Text,"undo restores pre-import state");
            state.Tab=0;state.LoadData(new State().DataCopy());Panel("");
        }
    }
}
