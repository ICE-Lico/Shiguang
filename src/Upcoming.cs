using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Shiguang
{
    partial class Widget
    {
        bool showCompleted;
        void Lists(){
            var now=Now;
            var items=state.Items.Where(i=>i.Timed && !i.Done).OrderBy(i=>i.When).ToList();
            var c=Sheet("计划清单",386);
            int done=state.Items.Count(i=>i.Done);
            RectAt(c,15,51,286,36,Edge,11);
            Word(c,18,54,139,30,"待提醒  "+items.Count,()=>{showCompleted=false;Build();},
                showCompleted?Muted:White,showCompleted?Clear:Accent);
            Word(c,159,54,139,30,"已完成  "+done,()=>{showCompleted=true;Build();},
                showCompleted?White:Muted,showCompleted?Accent:Clear);
            if(showCompleted){CompletedRows(c,95,275);return;}
            if(items.Count==0){
                if(icons[2]==null)icons[2]=art.Badge(2);
                Pixel(c,icons[2],(c.Width-36)/2,164,36,36);
                Label(c,"暂时没有待提醒的计划",0,210,c.Width,24,14,Ink,true,TextAlignment.Center);
                Label(c,"在四象限添加计划时可开启定时提醒",0,236,c.Width,22,12,Muted,false,TextAlignment.Center);
                return;
            }
            const int pitch=55;
            var list=new Canvas{Width=285,Height=items.Count*pitch};
            for(int i=0;i<items.Count;i++){
                var item=items[i];
                var due=item.Due;
                int y=i*pitch,days=(due.Date-now.Date).Days;
                bool late=item.Ring(now);
                string date=due.ToString(due.Year==now.Year?"M月d日":"yyyy-MM-dd");
                string when=late?(due<Time.Minute(now)?"已过期":"时间到了"):
                    days==0?"今天":days==1?"明天":days+" 天后";
                int color=late?ZoneInk(0):days<=1?Accent:Muted;

                var jump=Hit(list,1,y+4,81,46,"查看 "+due.ToString("yyyy年M月d日")+" 的提醒",
                    ()=>{state.Tab=0;SelectDate(item.Due.Date);Save();},late?ZoneBg(0):Pale,10);
                var stamp=(Canvas)jump.Content;
                Label(stamp,due.ToString("HH:mm"),0,1,81,24,15,late?color:Accent,true,TextAlignment.Center);
                Label(stamp,date,0,23,81,20,11.5,late?color:Ink,false,TextAlignment.Center);

                var edit=Hit(list,86,y+3,193,48,item.Text+" · 编辑计划",()=>Edit(item,item.Zone));
                var row=(Canvas)edit.Content;
                Label(row,item.Text,6,1,162,24,13.5,Ink,true);
                Label(row,when+"  ·  "+(item.Repeat>0?Entry.Rules[item.Repeat]:"周"+week[(int)due.DayOfWeek]),6,24,162,21,12,color,late||days<=1);
                Glyph(row,"edit",172,16,15,Muted);
                if(i+1<items.Count)RectAt(list,89,y+pitch-1,184,1,Edge);
            }
            Scroll(c,list,15,95,286,275);
        }
    }
}
