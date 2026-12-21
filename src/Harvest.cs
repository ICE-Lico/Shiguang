using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class Widget
    {
        BitmapSource basketBadge;
        DateTime? basketMonth;
        bool choosingMonth;

        void BasketButton(Canvas p){
            var button=Hit(p,238,8,97,29,L("查看番茄菜篮","Open tomato basket"),()=>{
                basketMonth=null;choosingMonth=false;Panel("basket");
            },Pale,10);
            var c=(Canvas)button.Content;
            if(basketBadge==null)basketBadge=art.BasketBadge();
            Pixel(c,basketBadge,6,4,20,20);
            Label(c,L("番茄菜篮","Basket"),30,0,51,29,12,Accent,true);
            Glyph(c,"right",80,8,13,Accent);
        }
        static DateTime MonthOf(Harvest h){return new DateTime(h.At.Year,h.At.Month,1);}
        void Basket(){
            var c=Sheet(L("番茄菜篮","Tomato basket"),458);
            var history=state.Timer.Harvests;
            bool filter=basketMonth.HasValue&&!choosingMonth;
            var items=filter?history.Where(h=>MonthOf(h)==basketMonth.Value).ToList():history;
            int count=items.Sum(h=>h.Count);
            RectAt(c,15,49,286,84,Pale,13);
            Pixel(c,art.TomatoBasket(count),18,51,96,80);
            BasketTotal(c,112,82,L(filter?"该月收获":"累计收获","Tomatoes"),count,L("颗",""));
            RectAt(c,196,67,1,48,Accent,0,48);
            BasketTotal(c,198,101,L(filter?"该月专注":"累计专注","Focus time"),items.Sum(h=>h.Minutes),L("分钟","min"));
            Word(c,16,history.Count==0?364:406,284,37,L("时光花园","Focus Garden")+"   ›",OpenGarden,White,Accent,13,11);
            if(history.Count==0){
                Pixel(c,art.TomatoPlant(0,2),82,148,152,104);
                Label(c,L("等第一颗番茄成熟","Your first tomato awaits"),0,264,316,27,15,Ink,true,TextAlignment.Center);
                Label(c,L("完成一轮专注，菜篮会记下时间和时长","Finish a focus round to see it here."),0,294,316,22,12.5,Muted,false,TextAlignment.Center);
                Word(c,86,406,144,34,L("返回专注","Back to focus"),()=>Panel(""),Muted,Clear,13,11);
                return;
            }

            var month=Hit(c,146,11,119,29,L("按收获月份筛选","Filter by month"),()=>{choosingMonth=!choosingMonth;Build();},Pale,9);
            var title=(Canvas)month.Content;
            Glyph(title,"calendar",8,7,15,Accent);
            string period=choosingMonth?L("选择月份","Pick month"):BasketPeriod(basketMonth);
            Label(title,period,23,0,78,29,12,Accent,true,TextAlignment.Center);
            Glyph(title,choosingMonth?"up":"down",99,8,13,Accent);

            var lines=new List<Action<Canvas>>();
            if(choosingMonth){
                lines.Add(row=>BasketChoice(row,null,history));
                foreach(var m in history.GroupBy(MonthOf).OrderByDescending(g=>g.Key))
                    lines.Add(row=>BasketChoice(row,m.Key,m));
            }else{
                foreach(var day in items.OrderByDescending(h=>h.LocalTicks).GroupBy(h=>h.At.Date)){
                    lines.Add(row=>BasketDay(row,day));
                    foreach(var fruit in day)lines.Add(row=>BasketFruit(row,fruit));
                }
            }
            BasketScroll(c,lines);
        }
        void BasketTotal(Canvas c,int x,int width,string label,int value,string unit){
            Label(c,label,x,62,width,21,12,Muted,true,TextAlignment.Center);
            Label(c,value+(unit.Length>0?" "+unit:""),x,84,width,34,value>9999?14:17,Ink,true,TextAlignment.Center);
        }
        string BasketPeriod(DateTime? key){
            return key.HasValue?DateLabel(key.Value,"yyyy年M月","MMM yyyy"):L("全部月份","All months");
        }
        void BasketChoice(Canvas row,DateTime? key,IEnumerable<Harvest> records){
            bool on=basketMonth==key;
            string title=BasketPeriod(key);
            var b=Hit(row,0,1,280,35,title,()=>{
                basketMonth=key;choosingMonth=false;Build();
            },on?Pale:Clear,9);
            var p=(Canvas)b.Content;
            Label(p,title,10,0,90,35,13,on?Accent:Ink,true);
            Label(p,HarvestTotal(records),100,0,150,35,12,Muted,false,TextAlignment.Right);
            if(on)Glyph(p,"check",257,10,15,Accent);
        }
        string HarvestTotal(IEnumerable<Harvest> records){
            return HarvestTotal(records.Sum(h=>h.Count),records.Sum(h=>h.Minutes));
        }
        string HarvestTotal(int count,int minutes){
            return count+L(" 颗  ·  ",count==1?" round · ":" rounds · ")+minutes+L(" 分钟"," min");
        }
        void BasketDay(Canvas row,IGrouping<DateTime,Harvest> day){
            var d=day.Key;
            string caption=DateLabel(d,"yyyy年M月d日","MMM d, yyyy")+"  "+(d==Now.Date?L("今天","Today"):L("周","")+week[(int)d.DayOfWeek]);
            RectAt(row,0,3,280,31,Edge,9);
            Label(row,caption,9,3,146,31,12,Ink,true);
            Label(row,HarvestTotal(day),152,3,119,31,12,Muted,true,TextAlignment.Right);
        }
        void BasketFruit(Canvas row,Harvest h){
            if(h.LegacyRounds>0){
                Label(row,L("旧版汇总 · 无单次时间","Legacy total · no times"),9,0,144,37,12,Muted);
                Label(row,HarvestTotal(h.Count,h.Minutes),149,0,122,37,12,Muted,true,TextAlignment.Right);
                return;
            }
            // Keep the exact date available if the day heading has scrolled out of view.
            row.Background=System.Windows.Media.Brushes.Transparent;
            row.ToolTip=DateLabel(h.At,"yyyy年M月d日  HH:mm:ss","'Harvested' MMM d, yyyy  HH:mm:ss")+
                L(" 收获  ·  专注 "," · ")+h.Minutes+L(" 分钟"," min of focus");
            if(h.Partial){
                row.ToolTip=DateLabel(h.At,"yyyy年M月d日  HH:mm:ss","MMM d, yyyy  HH:mm:ss")+L(" · 正计时余下 "," · Stopwatch remainder ")+h.Minutes+L(" 分钟"," min");
                Glyph(row,"clock",11,10,17,Accent);
            }else{
                if(tomatoBadge==null)tomatoBadge=art.TomatoBadge();
                Pixel(row,tomatoBadge,10,9,19,19);
            }
            Label(row,h.At.ToString("HH:mm"),39,0,56,37,15,Ink,true).FontFamily=NumberFont;
            if(!string.IsNullOrWhiteSpace(h.TaskName)){
                row.ToolTip+="\n"+h.TaskName;
                Label(row,OneLine(h.TaskName),88,0,110,37,12,Ink);
            }else{
                Label(row,h.Partial?L("余时","Extra"):L("收获","Done"),86,0,34,37,12,Muted);
                RectAt(row,126,16,66,5,Edge,3);
                RectAt(row,126,16,66*Math.Min(1,h.Minutes/45.0),5,Accent,3);
            }
            Label(row,h.Minutes+L(" 分钟"," min"),196,0,75,37,13,Ink,true,TextAlignment.Right);
        }
        void BasketScroll(Canvas c,List<Action<Canvas>> lines){
            // A full history can span years. Only keep visible rows and one spare on each side.
            const int pitch=37,height=251;
            var list=new Canvas{Width=286,Height=lines.Count*pitch,Background=System.Windows.Media.Brushes.Transparent};
            var visible=new Dictionary<int,Canvas>();
            Action<double> paint=offset=>{
                int first=Math.Max(0,(int)(offset/pitch)-1);
                int end=Math.Min(lines.Count,(int)Math.Ceiling((offset+height)/pitch)+1);
                foreach(int k in visible.Keys.Where(i=>i<first||i>=end).ToArray()){
                    list.Children.Remove(visible[k]);visible.Remove(k);
                }
                for(int i=first;i<end;i++){
                    if(visible.ContainsKey(i))continue;
                    var row=visible[i]=Area(list,0,i*pitch,280,pitch);
                    lines[i](row);
                }
            };
            Scroll(c,list,18,145,286,height,0,paint);
            paint(0);
        }
    }
}
