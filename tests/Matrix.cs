using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Shiguang
{
    partial class Widget
    {
        static bool Separate(IEnumerable<Entry> plans){
            var boxes=plans.Select(e=>new Rect(e.X,e.Y,CardWidth(e),CardH)).ToList();
            return boxes.All(r=>r.Top>=0 && r.Left>=0 && r.Right<=ListW) &&
                boxes.Select((r,i)=>!boxes.Skip(i+1).Any(b=>r.IntersectsWith(b))).All(ok=>ok);
        }
        Point PositionOnBoard(Entry item,double x,double y){
            return new Point(ZoneX(item.Zone)+ListX+x,ZoneY(item.Zone)+ListY+1+y-matrixOffsets[item.Zone]);
        }
        Canvas PlanAt(Point p){
            UpdateLayout();Pump();
            DependencyObject node=(DependencyObject)surface.InputHitTest(p);
            while(node!=null){
                var c=node as Canvas;
                if(c!=null&&c.Height==CardH&&c.ToolTip is string)return c;
                node=VisualTreeHelper.GetParent(node);
            }
            throw new Exception("No task card at "+p);
        }
        void TestMatrix(){
            state.Items.Clear();state.Tab=1;state.Theme=1;state.Timer=new FocusSession();panel="";
            Array.Clear(matrixOffsets,0,4);
            testClock=new DateTime(2026,12,20,9,20,11);selected=lastDate=Now.Date;
            var a=new Entry{Text="筹备春游",Zone=0,X=7,Y=58};
            var b=new Entry{Text="核对发票",Zone=0,X=91,Y=4};
            b.Schedule(Now.AddMinutes(35),1,Now.AddHours(-3));
            state.Items.AddRange(new[]{a,b});
            RefreshTime();Build();UpdateLayout();Pump();
            Assert(CardTitle("写周报修改稿")=="写周报"&&CardTitle("茶")=="茶"&&CardTitle("明🍅日记")=="明🍅日","compact captions keep three Unicode text elements");
            var p=PositionOnBoard(a,a.X+28,a.Y+10);
            var card=PlanAt(p);
            Assert(card.ToolTip.ToString().Contains(a.Text)&&CardH<=22&&CardWidth(a)<ListW/2,"compact card retains full tooltip");
            BeginDrag(card,a,p);var drop=PositionOnBoard(a,31,14);
            Drag(drop);Shot("drag");
            Assert(ghost!=null&&guides!=null&&Canvas.GetLeft(ghost)==drop.X-28&&Canvas.GetTop(ghost)==drop.Y-10,"drag preview follows pointer with original grip");
            DropCard(drop);
            Assert(a.X==3&&a.Y==4&&b.X==91&&b.Y==4&&Separate(state.Items),"independent placement near positive y axis, same row");
            Assert(ghost==null&&guides==null&&dragging==null,"capture and guides cleared on release");
            p=PositionOnBoard(a,a.X+28,a.Y+10);BeginDrag(PlanAt(p),a,p);
            drop=p+new Vector(12.5,0);Drag(drop);DropCard(drop);
            Assert(a.X==15.5&&a.Y==4&&b.X==91&&b.Y==4,"subpixel horizontal movement with unchanged importance");
            p=PositionOnBoard(a,a.X+24,a.Y+12);BeginDrag(PlanAt(p),a,p);
            drop=p+new Vector(0,27.25);Drag(drop);DropCard(drop);
            Assert(a.X==15.5&&a.Y==31.25&&b.X==91&&b.Y==4,"vertical movement with unchanged urgency");
            p=PositionOnBoard(a,a.X+24,a.Y+12);BeginDrag(PlanAt(p),a,p);
            Drag(new Point(2,208));DropCard(new Point(10,80));
            Assert(a.X==15.5&&a.Y==31.25&&a.Zone==0&&guides==null,"outside drop cancels without changing coordinates");
            BeginDrag(PlanAt(p),a,p);Drag(new Point(29,347));Build();
            Assert(dragging==null&&guides==null&&a.Zone==0,"interrupted drag cleans up capture and overlays");
            var db=new LocalStore(System.IO.Path.Combine(Environment.CurrentDirectory,"build","matrix-tests"));
            db.Save(state);var copy=db.Load();
            ArrangeZone(copy.Zone(0),null);
            Assert(copy.Items.First().X==15.5&&copy.Items.First().Y==31.25&&copy.Items.Last().X==91,"coordinates persist on disk and reopen");
            p=PositionOnBoard(a,a.X+24,a.Y+12);BeginDrag(PlanAt(p),a,p);DropCard(p);
            Assert(editor!=null&&editor.Item==a&&editor.Body.Text==a.Text,"one click edits full title");CloseEditor();
            Edit(null,0,149,1);editor.Body.Text="办证件";SaveEdit();
            Entry last=state.Items.Last();
            Assert(last.Y==0&&last.X==ListW-CardWidth(last)&&Separate(state.Items)&&a.X==15.5&&a.Y==31.25,"place at chosen edge and only displace overlapping neighbour");
            state.Items.Clear();
            foreach(string title in new[]{"写文档","送快递","订车票","归还书籍","回消息","去跑步","读论文","交作业"}){
                var i=new Entry{Zone=0,Y=-1,Text=title,Steps=Enumerable.Range(0,12).Select(k=>new PlanStep{Text=k.ToString(),Done=k<10}).ToList()};
                if(state.Items.Count%3==0)i.Schedule(Now.AddHours(1),0,Now);
                state.Items.Add(i);Arrange(0,i);
            }
            Build();Shot("dense");
            Assert(Separate(state.Items)&&state.Items.Max(i=>i.Y)<=LastVisibleY&&matrixOffsets[0]==0,"eight full checklist cards fit one quadrant without scrolling");
            for(int i=0;i<5;i++){var e=new Entry{Zone=0,Text="任务 "+i,Y=-1};state.Items.Add(e);Arrange(0,e);}
            Build();UpdateLayout();Pump();last=state.Items.Last();
            p=PositionOnBoard(last,last.X+23,last.Y+10);
            Assert(matrixOffsets[0]>0&&PlanAt(p).ToolTip.ToString().Contains(last.Text),"overflow scrolls to a new card");
            BeginDrag(PlanAt(p),last,p);drop=p+new Vector(15,0);Drag(drop);DropCard(drop);
            Assert(last.X==15&&last.Y>LastVisibleY&&Separate(state.Items),"drag in scrolled quadrant uses content coordinates");
            p=PositionOnBoard(last,last.X+23,last.Y+10);
            BeginDrag(PlanAt(p),last,p);drop=new Point(91,397);Drag(drop);DropCard(drop);
            Assert(last.Zone==3&&last.X==54&&last.Y==43,"drag from scrolled source to unscrolled quadrant");
            File.WriteAllText(System.IO.Path.Combine(db.Folder,"plans.json"),"{\"Items\":["+
                string.Join(",",Enumerable.Range(0,8).Select(k=>"{\"Text\":\"旧任务"+k+"\",\"Zone\":0,\"Y\":"+(k*48)+"}"))+"]}");
            State old=db.Load();Assert(!old.FreeLayout,"old single-column data is recognized");
            MigrateBoard(old);
            Assert(old.FreeLayout&&old.Items.Count==8&&Separate(old.Items)&&old.Items.Max(i=>i.Y)<=LastVisibleY,
                "old overflow uses empty horizontal space after upgrade");
            old.Items.Last().Y=152;db.Save(old);var again=db.Load();MigrateBoard(again);
            Assert(again.Items.Last().Y==152,"migration does not repack user positions on subsequent loads");
            var shortNames=new[]{"买菜","剪辑","复习"}.Select(s=>new Entry{Text=s,Y=-1}).ToList();
            ArrangeZone(shortNames,null);
            Assert(Separate(shortNames)&&shortNames.All(i=>i.Y==0),"three two-character plans can share a row");
            state.Items.Clear();state.Items.AddRange(shortNames);
            a=shortNames[0];a.Steps=new List<PlanStep>{new PlanStep{Text="带上购物袋"}};
            Arrange(0,a);Build();
            p=PositionOnBoard(a,a.X+9,a.Y+10);BeginDrag(PlanAt(p),a,p);
            drop=p+new Vector(27,41);Drag(drop);DropCard(drop);
            Assert(!a.Done&&editor==null&&a.X==27&&a.Y==41,"drag from completion circle does not finish the plan");
            p=PositionOnBoard(a,a.X+CardWidth(a)-9,a.Y+10);BeginDrag(PlanAt(p),a,p);DropCard(p);
            Assert(stepDraft!=null&&stepDraft.Direct,"mouse release over count opens checklist");CloseSteps(false);
            p=PositionOnBoard(a,a.X+9,a.Y+10);BeginDrag(PlanAt(p),a,p);DropCard(p);
            Assert(stepDraft!=null&&!a.Done,"click on circle still protects unfinished checklist");CloseSteps(false);
            var random=new Random(888);
            var group=Enumerable.Range(0,9).Select(j=>new Entry{Text="任务"+j,Y=-1,Steps=j%2==0?a.Steps:null}).ToList();
            ArrangeZone(group,null);
            for(int n=0;n<300;n++){
                var chosen=group[random.Next(group.Count)];
                double x=chosen.X=random.NextDouble()*(ListW-CardWidth(chosen));
                double y=chosen.Y=random.NextDouble()*LastVisibleY;
                ArrangeZone(group,chosen);
                var spots=group.Select(BoundsOf).ToArray();
                ArrangeZone(group,null);
                if(chosen.X!=x || chosen.Y!=y || !Separate(group) || !spots.SequenceEqual(group.Select(BoundsOf)))
                    throw new Exception("Unstable layout at drop "+n);
            }
            Assert(true,"300 fractional drops retain exact targets and remain stable on redraw");
            state.Items.Clear();state.Tab=0;Array.Clear(matrixOffsets,0,4);Build();
        }
    }
}
