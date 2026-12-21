using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Shiguang
{
    partial class Widget
    {
        // Coordinates are relative to each quadrant. Overflow scrolls down,
        // so a card below the fold counts as the bottom of that quadrant.
        static double PickWeight(Entry item,DateTime now,int budget){
            double right=Limit(item.X/(ListW-CardWidth(item)),0,1);
            double up=1-Limit(item.Y/LastVisibleY,0,1);
            double urgency=(ZoneColumn(item.Zone)+right)/2;
            double importance=(1-item.Zone/2+up)/2;
            long since=item.CreatedAt>0?item.CreatedAt:item.Started;
            double age=since<=0?0:Limit((now.Ticks-since)/(double)TimeSpan.TicksPerDay,0,14);
            double due=item.Timed?Limit(1-(item.Due-now).TotalHours/24,0,1):0;
            double score=1+3*importance+2*urgency+4*due+age/7;
            return budget>0&&item.Estimate==0?score*.45:score;
        }
        readonly Random dice=new Random();
        Entry picked;
        int budget;
        bool useGap;
        double Weight(Entry e,DateTime now,int minutes){
            return PickWeight(e,now,minutes)*(state.OnTop(e,now)&&!state.TopDone(e)?1.65:1);
        }
        DispatcherTimer roll;
        Entry Choose(int minutes,Entry previous){
            var items=state.Items.Where(i=>!i.Done&&!i.History&&(minutes==0||i.Estimate<=minutes)&&(!useGap||i.Estimate>0)).ToList();
            if(items.Count==0)return null;
            if(items.Count>1)items.Remove(previous);
            var now=Now;
            double r=dice.NextDouble()*items.Sum(i=>Weight(i,now,minutes));
            foreach(var i in items)if((r-=Weight(i,now,minutes))<=0)return i;
            return items.Last();
        }
        // A stepped outline and the same pip layout at both sprite sizes.
        void Die(Canvas c,double x,double y,double size,int value){
            double u=size/20;
            Action<int,int,int,int,int> pixels=(a,b,w,h,color)=>RectAt(c,x+a*u,y+b*u,w*u,h*u,color);
            pixels(4,0,12,20,Accent);pixels(2,1,16,18,Accent);pixels(1,2,18,16,Accent);pixels(0,4,20,12,Accent);
            pixels(4,2,12,16,Warm);pixels(2,4,16,12,Warm);
            pixels(4,2,12,14,White);pixels(2,4,16,10,White);
            pixels(3,3,14,12,White);
            Action<int,int> pip=(a,b)=>pixels(a,b,3,3,Accent);
            if(value%2==1)pixels(8,7,4,4,Accent);
            if(value>=2){pip(4,4);pip(13,11);}
            if(value>=4){pip(13,4);pip(4,11);}
            if(value==6){pixels(4,8,3,2,Accent);pixels(13,8,3,2,Accent);}
        }
        void StopRoll(){
            if(roll==null)return;
            roll.Stop();roll=null;
        }
        void OpenPick(){
            panel="pick";RollPick(0);
        }
        Canvas pickBody;
        void RollPick(int minutes,bool? animate=null,bool fit=false){
            StopRoll();useGap=fit;
            if(fit){var now=Now;minutes=RoomUntil(now,NextReminder(now));}
            budget=minutes;
            picked=fit&&minutes<1?null:Choose(minutes,picked);
            Build();
            if(picked==null||!(animate??(!InTest&&SystemParameters.ClientAreaAnimation)))return;
            var body=pickBody;
            int tick=0;
            roll=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(64)};
            Action step=()=>{
                if(panel!="pick"||pickBody!=body||tick==6){
                    StopRoll();if(panel=="pick")DrawPick();return;
                }
                body.Children.Clear();
                Die(body,112,38+Math.Abs(3-tick)*3,60,1+tick++);
            };
            roll.Tick+=(s,e)=>step();
            step();roll.Start();
        }
        void PickSheet(){
            var now=Now;var next=NextReminder(now);
            bool offer=next!=null&&next.Due<=now.AddDays(1);
            int extra=offer?45:0;
            var c=Sheet(L("帮我选一件","Pick a task"),346+extra);
            if(offer){
                string prefix=(next.Due.Date>now.Date?L("明天 ","Tomorrow "):"")+next.Due.ToString("HH:mm")+"   ";
                Label(c,prefix+OneLine(next.Text),17,41,280,25,12,Muted,true);
                int gap=RoomUntil(now,next);
                if(gap>0)Word(c,16,70,284,34,L("刚好来得及 · "+gap+" 分钟  (预留 5 分钟)","Fits my time · "+gap+" min  (5 min buffer)"),
                    ()=>RollPick(0,null,true),useGap?White:Accent,useGap?Accent:Pale,12);
                else Label(c,L("马上有提醒，先处理一个小步骤吧","A reminder is close. Try a subtask."),17,70,282,32,12,Accent,true);
            }else Label(c,L("现在有多少时间？","How much time do you have?"),17,43,280,24,12,Muted,true);
            int x=16;
            foreach(int n in new[]{5,15,30,60,0}){
                var on=!useGap&&budget==n;
                Word(c,x,71+extra,n==0?68:50,31,n==0?L("随缘","Any"):n+L(" 分"," min"),()=>RollPick(n),
                    on?White:Muted,on?Accent:Edge,11.5,9);
                x+=54;
            }
            pickBody=Area(c,16,110+extra,284,220);
            DrawPick();
        }
        void DrawPick(){
            var item=picked;
            var c=pickBody;c.Children.Clear();
            if(item==null){
                Die(c,122,31,40,1);
                Label(c,state.Items.Any(i=>!i.Done)?L("没有合适的估时，先做个小步骤吧","No estimate fits. Try a subtask."):
                    L("计划都做完啦，休息一下吧","All clear! Enjoy a break."),0,84,284,32,13,Muted,true,TextAlignment.Center);
                Word(c,0,181,284,39,L("回到计划","Back to tasks"),()=>Panel(""),Accent,Pale);
                return;
            }
            RectAt(c,0,3,284,119,Pale,14);
            Die(c,122,10,40,5);
            var name=Label(c,OneLine(item.Text),11,50,262,32,16,Ink,true,TextAlignment.Center);
            var holder=(Border)name.Parent;holder.IsHitTestVisible=true;
            holder.Background=System.Windows.Media.Brushes.Transparent;holder.ToolTip=item.Text;
            string time=item.Estimate>0?item.Estimate+L(" 分钟"," min"):L("未估时","No estimate");
            Label(c,zones[item.Zone]+"  ·  "+time,6,81,272,25,12,Accent,true,TextAlignment.Center);
            Word(c,0,132,137,37,L("换一件","Roll again"),()=>RollPick(budget,null,useGap),Ink,Edge,13,10);
            Word(c,146,132,138,37,L("设为当前","Pin task"),()=>PinTask(item),Accent,Pale,13,10);
            if(state.Timer.InProgress)
                Word(c,0,180,284,40,L("查看计划","View task"),()=>{Panel("");Edit(item,item.Zone);},White,Accent);
            else
                Word(c,0,180,284,40,L("开始专注","Start focus"),()=>OpenDuration(item,useGap?item.Estimate:budget>0?budget:item.Estimate),White,Accent);
        }
    }
}
