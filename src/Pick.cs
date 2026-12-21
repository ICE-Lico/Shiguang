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
        DispatcherTimer roll;
        Entry Choose(int minutes,Entry previous){
            var items=state.Items.Where(i=>!i.Done&&!i.History&&(minutes==0||i.Estimate<=minutes)).ToList();
            if(items.Count==0)return null;
            if(items.Count>1)items.Remove(previous);
            var now=Now;
            double r=dice.NextDouble()*items.Sum(i=>PickWeight(i,now,minutes));
            foreach(var i in items)if((r-=PickWeight(i,now,minutes))<=0)return i;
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
        void RollPick(int minutes,bool? animate=null){
            StopRoll();budget=minutes;
            picked=Choose(minutes,picked);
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
            var c=Sheet(L("帮我选一件","Pick a task"),346);
            Label(c,L("现在有多少时间？","How much time do you have?"),17,43,280,24,12,Muted,true);
            int x=16;
            foreach(int n in new[]{5,15,30,60,0}){
                var on=budget==n;
                Word(c,x,71,n==0?68:50,31,n==0?L("随缘","Any"):n+L(" 分"," min"),()=>RollPick(n),
                    on?White:Muted,on?Accent:Edge,11.5,9);
                x+=54;
            }
            pickBody=Area(c,16,110,284,220);
            DrawPick();
        }
        void DrawPick(){
            var item=picked;
            var c=pickBody;c.Children.Clear();
            if(item==null){
                Die(c,122,31,40,1);
                Label(c,state.Items.Any(i=>!i.Done)?L("没有这么短的计划，试试随缘？","No tasks fit. Try Any."):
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
            Word(c,0,132,137,37,L("换一件","Roll again"),()=>RollPick(budget),Ink,Edge,13,10);
            Word(c,146,132,138,37,L("设为当前","Pin task"),()=>PinTask(item),Accent,Pale,13,10);
            if(state.Timer.InProgress)
                Word(c,0,180,284,40,L("查看计划","View task"),()=>{Panel("");Edit(item,item.Zone);},White,Accent);
            else
                Word(c,0,180,284,40,L("开始专注","Start focus"),()=>OpenDuration(item,budget>0?budget:item.Estimate),White,Accent);
        }
    }
}
