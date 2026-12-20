using System;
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
        static readonly string[] zones={"重要且紧急","重要不紧急","紧急不重要","不重要不紧急"};
        static readonly int[] back={0xffede7,0xe3f2ff,0xfff3d5,0xe9f4e9};
        static readonly int[] tones={0xb54b38,0x276b9c,0x926215,0x41735d};
        static readonly int[] dots={0xf07b62,0x4f9ee0,0xf2ae34,0x64ad83};
        int ZoneInk(int i){return alert?0x923839:tones[i];}
        int ZoneBg(int i){return alert?i%3==0?0xffcac5:0xffd2ca:back[i];}
        // Persisted zone numbers describe importance and urgency, independent of screen position.
        static int ZoneColumn(int zone){return 1-zone%2;}
        const double AxisX=W/2, AxisY=Head+181, QuadY=Head+40, QuadH=130, QuadW=160;
        const double ListX=6, ListY=29, ListW=147;
        double ZoneX(int i){return 10+172*ZoneColumn(i);}
        double ZoneY(int i){return QuadY+152*(i/2);}
        readonly Border[] zoneBG=new Border[4];
        readonly double[] matrixOffsets=new double[4];
        Entry dragging;
        Canvas ghost,origin;
        Point anchor;
        double offsetX,offsetY;
        const double CardH=28, ListH=96, Pitch=32, CardGap=Pitch-CardH;
        static double Limit(double x,double lo,double hi){return Math.Max(lo,Math.Min(hi,x));}
        static double CardHeight(Entry item){return item.Timed?44:CardH;}
        static double CardEnd(Entry item){return item.Y+CardHeight(item)+CardGap;}
        double NextCardY(Entry item){
            return state.Zone(item.Zone).Where(a=>a!=item).Select(CardEnd).DefaultIfEmpty(0).Max();
        }
        static double CardWidth(Entry i){
            var text=Text(i.Text,12.5,0);text.Measure(new Size(200,30));
            if(i.HasSteps)return 143;
            return Limit(Math.Ceiling(text.DesiredSize.Width)+41,i.Timed?(i.Repeat!=0?125:111):76,143);
        }
        static void ArrangeZone(IEnumerable<Entry> items,Entry priority){
            // Even the two narrowest cards cannot sit side by side. Reserve the
            // drop first, then fit the others in the nearest open vertical gap.
            var ordered=items.OrderBy(a=>a==priority?0:1).ThenBy(a=>a.Y).ToList();
            var placed=new List<Entry>(ordered.Count);
            double extent=ordered.Sum(a=>CardHeight(a)+CardGap);
            foreach(var i in ordered){
                i.X=Limit(double.IsNaN(i.X)?0:i.X,0,ListW-CardWidth(i));
                double h=CardHeight(i),end=placed.Count==0?0:CardEnd(placed[placed.Count-1]);
                double maxY=(i==priority?extent-h-CardGap:end)+ListH-h-2;
                double target=Limit(i.Y,0,maxY);
                if(target>=end){
                    i.Y=target;
                    placed.Add(i);
                    continue;
                }
                int slot=placed.Count;
                double best=end,start=0;
                for(int k=0;k<placed.Count;k++){
                    double last=placed[k].Y-h-CardGap;
                    if(last>=start){
                        double candidate=Limit(target,start,last);
                        if(Math.Abs(candidate-target)<Math.Abs(best-target)){best=candidate;slot=k;}
                        if(last>=target)break;
                    }
                    start=CardEnd(placed[k]);
                }
                i.Y=best;
                placed.Insert(slot,i);
            }
            // After moving or removing a card, never leave a completely blank
            // viewport between neighbours, even when old coordinates are sparse.
            double next=0;
            foreach(var item in placed){
                item.Y=Math.Min(item.Y,next+ListH-CardHeight(item)-2);
                next=CardEnd(item);
            }
        }
        void Arrange(int i,Entry item=null){
            ArrangeZone(state.Zone(i),item);
            if(item!=null&&!item.Done){
                matrixOffsets[i]=Limit(matrixOffsets[i],item.Y+CardHeight(item)+2-ListH,item.Y);
            }
        }
        void Axes(){
            const double top=Head+27;
            RectAt(surface,AxisX-.8,top,1.6,Foot-24-top,Muted,1,185);
            RectAt(surface,54,AxisY-.8,W-101,1.6,Muted,1,185);
            Glyph(surface,"up",AxisX-9,top-6,18,Muted,2.3);
            Glyph(surface,"right",W-59,AxisY-9,18,Muted,2.3);
            RectAt(surface,AxisX-3,AxisY-3,6,6,Muted,3);
            Label(surface,"重要",AxisX-32,Head+3,64,22,12,Ink,true,TextAlignment.Center);
            Label(surface,"不重要",AxisX-35,Foot-23,70,21,11,Muted,false,TextAlignment.Center);
            Label(surface,"不紧急",8,AxisY-11,44,22,11,Muted,false,TextAlignment.Center);
            Label(surface,"紧急",W-44,AxisY-11,35,22,12,Ink,true,TextAlignment.Center);
        }
        void MatrixPage(){
            Label(surface,"四象限",16,Head+3,80,34,17,Ink,true);
            Axes();
            int count=state.Items.Count(i=>i.Done);
            var lists=Hit(surface,265,Head+7,75,28,"搜索计划 (Ctrl+F) · 已完成 "+count+" 项",()=>Panel("lists"),Pale,9);
            Glyph((Canvas)lists.Content,"done",12,6,16,Accent);
            Label((Canvas)lists.Content,"清单",34,0,35,28,12.5,Accent,true);
            for(int idx=0;idx<4;++idx){
                int z=idx;
                var quad=Area(surface,ZoneX(z),ZoneY(z),QuadW,QuadH);
                var bg=zoneBG[z]=RectAt(quad,0,0,QuadW,QuadH,ZoneBg(z));
                bg.CornerRadius=new CornerRadius(z==1?15:6,z==0?15:6,z==2?15:6,z==3?15:6);
                RectAt(quad,10,12,7,7,alert?Accent:dots[z],3.5);
                Label(quad,zones[z],23,0,106,30,12.6,ZoneInk(z),true);
                IconButton(quad,128,1,28,28,"plus",ZoneInk(z),"添加计划",()=>Edit(null,z),Clear,9,16);
                var entries=state.Zone(z).ToList();
                if(entries.Count==0){
                    matrixOffsets[z]=0;
                    var prompt=Hit(quad,ListX,ListY,ListW,ListH,"在此添加计划",()=>Edit(null,z));
                    var c=(Canvas)prompt.Content;
                    Glyph(c,"plus",64,23,19,ZoneInk(z),1.6);
                    Label(c,"添加计划",0,45,147,20,11.5,ZoneInk(z),false,TextAlignment.Center);
                    c.Opacity=.62;
                }else{
                    ArrangeZone(entries,null);
                    double contentH=Math.Max(ListH,entries.Max(i=>i.Y+CardHeight(i))+2);
                    matrixOffsets[z]=Limit(matrixOffsets[z],0,contentH-ListH);
                    var list=new Canvas{Width=ListW,Height=contentH,Background=Brushes.Transparent};
                    list.MouseLeftButtonDown+=(s,e)=>{
                        if(e.ClickCount==2){Point at=e.GetPosition(list);Edit(null,z,at.X-50,at.Y-15);}
                    };
                    foreach(Entry it in entries){
                        var card=Card(list,it.X,it.Y+1,it,false);
                        card.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;BeginDrag(card,it,e.GetPosition(surface));};
                        card.MouseMove+=(s,e)=>{if(dragging==it && e.LeftButton==MouseButtonState.Pressed)Drag(e.GetPosition(surface));};
                        card.MouseLeftButtonUp+=(s,e)=>{if(dragging==it){e.Handled=true;DropCard(e.GetPosition(surface));}};
                        card.LostMouseCapture+=(s,e)=>{if(dragging==it&&origin==card)ResetDrag();};
                    }
                    Scroll(quad,list,ListX,ListY,151,ListH,matrixOffsets[z],v=>matrixOffsets[z]=v);
                }
            }
        }
        // Each live timed card has one mutable brush, also used for its drag image.
        // A colour changing as the deadline approaches never enters the theme cache.
        readonly Dictionary<Entry,SolidColorBrush> cardBrushes=new Dictionary<Entry,SolidColorBrush>();
        void ClearCards(){
            cardBrushes.Clear();
            Array.Clear(zoneBG,0,zoneBG.Length);
        }
        static Color CardTint(Entry item,DateTime now){
            int rgb=item.CardColor(now);
            return Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb);
        }
        void RefreshCards(DateTime now){
            foreach(var pair in cardBrushes){
                var tint=CardTint(pair.Key,now);
                if(pair.Value.Color!=tint)pair.Value.Color=tint;
            }
        }
        static string CardTime(DateTime due,DateTime now){
            int days=(due.Date-now.Date).Days;
            return (days==0?"今天":days==1?"明天":due.ToString("M/d"))+due.ToString(" HH:mm");
        }
        Canvas Card(Canvas parent,double x,double y,Entry i,bool floats){
            var c=Area(parent,x,y,CardWidth(i),CardHeight(i));
            var bg=RectAt(c,0,0,c.Width,c.Height,White,8);
            bg.Effect=Shadow(floats?9:2,floats?3:1,floats?.24:.10);
            double checkY=(c.Height-CardH)/2;
            if(!floats){
                Check(c,0,checkY,i);
                c.Cursor=Cursors.Hand;
                c.ToolTip=i.Text+(i.Timed?i.Due.ToString("\nyyyy年M月d日  HH:mm"):"")+
                    (i.Repeat!=0?"  ·  "+Entry.Rules[i.Repeat]:"")+"\n单击编辑，拖动调整位置";
                ToolTipService.SetInitialShowDelay(c,600);
            }else RectAt(c,7,checkY+7,15,15,Clear,8,255,Muted);
            double titleW=c.Width-35;
            if(i.HasSteps){
                double chipW=i.Steps.Count>9?43:34;
                titleW-=chipW+2;
                var chip=Hit(c,c.Width-chipW-4,i.Timed?2:3,chipW,21,"勾选子任务",()=>{
                    Edit(i,i.Zone);OpenSteps(true);
                },i.Timed?White:Pale,7,i.Timed?184:255);
                if(floats)chip.IsHitTestVisible=false;
                var a=(Canvas)chip.Content;
                Label(a,i.StepSummary,0,-1,chipW,19,10.5,Accent,true,TextAlignment.Center);
                RectAt(a,4,17,chipW-8,2,Accent,1,51);
                RectAt(a,4,17,(chipW-8)*i.StepsDone/(double)i.Steps.Count,2,Accent,1);
            }
            Label(c,i.Text,29,i.Timed?2:0,titleW,i.Timed?21:CardH,12.5,Ink);
            if(i.Timed){
                var now=Now;
                SolidColorBrush brush;
                if(!cardBrushes.TryGetValue(i,out brush))
                    cardBrushes[i]=brush=new SolidColorBrush(CardTint(i,now));
                bg.Background=brush;
                bool repeat=i.Repeat!=0;
                if(repeat)Glyph(c,"repeat",29,26,12,Ink);
                double left=repeat?44:29;
                Label(c,CardTime(i.Due,now),left,22,c.Width-left-4,19,11.3,Ink,true).Opacity=.82;
            }
            return c;
        }
        void BeginDrag(Canvas card,Entry i,Point p){
            anchor=p;dragging=i;origin=card;
            Point abs=card.TranslatePoint(new Point(0,0),surface);
            offsetX=p.X-abs.X;offsetY=p.Y-abs.Y;
            Mouse.Capture(card);
        }
        int ZoneOf(Point p){
            if(p.Y<QuadY-4||p.Y>=Foot-18||p.X<0||p.X>W)return -1;
            return (p.X<AxisX?1:0)+(p.Y<AxisY?0:2);
        }
        void Drag(Point pt){
            if(ghost==null && (pt-anchor).Length<4)return;
            if(ghost==null){origin.Opacity=.27;ghost=Card(surface,0,0,dragging,true);ghost.IsHitTestVisible=false;}
            Canvas.SetLeft(ghost,pt.X-offsetX);Canvas.SetTop(ghost,pt.Y-offsetY);
            for(int i=0;i<4;i++){
                zoneBG[i].BorderBrush=B(ZoneInk(i));
                zoneBG[i].BorderThickness=new Thickness(ZoneOf(pt)==i?1.5:0);
            }
        }
        void DropCard(Point p){
            Entry item=dragging;
            bool moved=ghost!=null;int to=ZoneOf(p);
            ResetDrag();
            if(!moved){Edit(item,item.Zone);return;}
            if(to<0)return;
            int source=item.Zone;item.Zone=to;
            item.X=p.X-offsetX-ZoneX(to)-ListX;
            item.Y=Limit(p.Y-offsetY-ZoneY(to)-ListY-1,0,ListH-CardHeight(item)-2)+matrixOffsets[to];
            Arrange(to,item);if(source!=to)Arrange(source);
            Commit();
        }
        void ResetDrag(){
            if(dragging==null)return;
            dragging=null;
            if(ghost!=null)surface.Children.Remove(ghost);
            if(origin!=null){origin.Opacity=1;origin.ReleaseMouseCapture();}
            ghost=null;origin=null;
            foreach(Border q in zoneBG)if(q!=null)q.BorderThickness=new Thickness(0);
        }
        void CompletedRow(Canvas row,Entry item,string matchedDetail=null){
            double w=row.Width;
            string detail=zones[item.Zone]+(item.HasSteps?"  "+item.StepSummary:"");
            if(item.Timed)detail+="  ·  "+item.Due.ToString(item.Due.Year==Now.Year?"M/d HH:mm":"yyyy/M/d HH:mm");
            Canvas body;
            if(item.History){
                Glyph(row,"repeat",6,16,17,Muted);
                body=Area(row,32,0,w-64,row.Height);
                body.Background=Brushes.Transparent;
                body.ToolTip=item.Text+"\n重复计划的完成记录";
                IconButton(row,w-32,8,32,32,"trash",Muted,"删除这次完成记录",()=>{
                    row.Children.Clear();
                    Label(row,item.Text,4,3,w-123,23,13,Ink,true);
                    Label(row,"只删除这次完成记录？",4,25,w-123,19,11.5,Muted);
                    Word(row,w-116,8,54,33,"取消",()=>{row.Children.Clear();CompletedRow(row,item,matchedDetail);},Ink,Edge,12);
                    Word(row,w-57,8,54,33,"删除",()=>{state.Items.Remove(item);Commit();},White,0xb94236,12);
                },Clear,8,15);
            }else{
                Check(row,0,10,item);
                var edit=Hit(row,32,0,w-32,row.Height,item.Text+" · 编辑计划",()=>Edit(item,item.Zone));
                body=(Canvas)edit.Content;
                Glyph(body,"edit",body.Width-23,17,15,Muted);
            }
            Label(body,item.Text,2,3,w-70,23,13,Ink,true);
            Label(body,matchedDetail??detail,2,25,w-70,19,11.5,ZoneInk(item.Zone));
        }
    }
}
