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
        double ZoneX(int i){return 10+172*ZoneColumn(i);}
        double ZoneY(int i){return QuadY+152*(i/2);}
        readonly Border[] zoneBG=new Border[4];
        readonly double[] matrixOffsets=new double[4];
        Entry dragging;
        Canvas ghost,origin;
        Point anchor;
        double offsetX,offsetY;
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
                    Glyph(c,"plus",66,23,19,ZoneInk(z),1.6);
                    Label(c,"添加计划",0,45,ListW,20,11.5,ZoneInk(z),false,TextAlignment.Center);
                    c.Opacity=.62;
                }else{
                    ArrangeZone(entries,null);
                    double contentH=Math.Max(ListH,entries.Max(i=>i.Y+CardH)+2);
                    matrixOffsets[z]=Limit(matrixOffsets[z],0,contentH-ListH);
                    var list=new Canvas{Width=ListW,Height=contentH,HorizontalAlignment=HorizontalAlignment.Left,Background=Brushes.Transparent};
                    list.MouseLeftButtonDown+=(s,e)=>{
                        if(e.ClickCount==2){Point at=e.GetPosition(list);Edit(null,z,at.X,at.Y);}
                    };
                    foreach(Entry it in entries){
                        var card=Card(list,it.X,it.Y+1,it,false);
                        card.PreviewMouseLeftButtonDown+=(s,e)=>{e.Handled=true;BeginDrag(card,it,e.GetPosition(surface));};
                        card.MouseMove+=(s,e)=>{if(dragging==it && e.LeftButton==MouseButtonState.Pressed)Drag(e.GetPosition(surface));};
                        card.MouseLeftButtonUp+=(s,e)=>{if(dragging==it){e.Handled=true;DropCard(e.GetPosition(surface));}};
                        card.LostMouseCapture+=(s,e)=>{if(dragging==it&&origin==card)ResetDrag();};
                    }
                    Scroll(quad,list,ListX,ListY,ListW+3,ListH,matrixOffsets[z],v=>matrixOffsets[z]=v);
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
        const double CheckW=18, StepWidth=23;
        static string CardTitle(string text){
            var it=System.Globalization.StringInfo.GetTextElementEnumerator(text.Replace('\n',' ').Replace('\r',' ').Trim());
            string name="";
            for(int n=0;n<3 && it.MoveNext();n++)name+=it.GetTextElement();
            return name;
        }
        void CardLabel(Canvas c,string text,double x,double w,double size,int color,bool counter){
            var caption=Text(text,size,color,counter,TextAlignment.Center);
            caption.TextTrimming=TextTrimming.None;
            if(counter)caption.FontFamily=NumberFont;
            // Scale down only unusually wide text, e.g. a two-digit progress count.
            At(c,new Viewbox{Child=caption,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,IsHitTestVisible=false},
                x,0,w,CardH);
        }
        Canvas Card(Canvas parent,double x,double y,Entry i,bool floats){
            var c=Area(parent,x,y,CardWidth(i),CardH);
            c.Background=Brushes.Transparent;
            var bg=RectAt(c,0,0,c.Width,CardH,White,7);
            bg.Effect=Shadow(floats?9:2,floats?3:1,floats?.24:.10);
            if(i.Timed){
                SolidColorBrush brush;
                if(!cardBrushes.TryGetValue(i,out brush))
                    cardBrushes[i]=brush=new SolidColorBrush(CardTint(i,Now));
                bg.Background=brush;
            }
            string tip=i.Text+(i.Timed?i.Due.ToString("\nyyyy年M月d日  HH:mm"):"")+
                (i.Repeat!=0?"  ·  "+Entry.Rules[i.Repeat]:"")+(i.HasSteps?"\n子任务  "+i.StepSummary:"");
            if(!floats){
                c.Cursor=Cursors.Hand;
                c.ToolTip=tip+"\n单击编辑，拖动调整位置";
                ToolTipService.SetInitialShowDelay(c,360);
                Hit(c,0,0,CheckW,CardH,"完成「"+i.Text+"」",()=>Finish(i),Clear,7);
            }
            RectAt(c,4,5,12,12,Clear,6,255,Muted).IsHitTestVisible=false;
            CardLabel(c,CardTitle(i.Text),CheckW,c.Width-(i.HasSteps?StepWidth+1:5)-CheckW,11.5,Ink,false);
            if(i.HasSteps){
                double left=c.Width-StepWidth;
                if(!floats)Hit(c,left,0,StepWidth,CardH,tip+"\n勾选子任务",()=>QuickSteps(i),Clear,6);
                RectAt(c,left,3,StepWidth-2,16,i.Timed?White:Pale,5,i.Timed?162:255).IsHitTestVisible=false;
                CardLabel(c,i.StepSummary,left,StepWidth-2,10.5,Accent,true);
            }
            return c;
        }
        void QuickSteps(Entry i){Edit(i,i.Zone);OpenSteps(true);}
        void BeginDrag(Canvas card,Entry i,Point p){
            anchor=p;dragging=i;origin=card;
            Point abs=card.TranslatePoint(new Point(0,0),surface);
            offsetX=p.X-abs.X;offsetY=p.Y-abs.Y;
            if(!Mouse.Capture(card))ResetDrag();
        }
        int ZoneOf(Point p){
            if(p.Y<QuadY-4||p.Y>=Foot-18||p.X<0||p.X>W)return -1;
            return (p.X<AxisX?1:0)+(p.Y<AxisY?0:2);
        }
        Point DropPosition(Entry item,int z,Point p){
            double x=p.X-offsetX-ZoneX(z)-ListX;
            double y=p.Y-offsetY-ZoneY(z)-ListY-1;
            return new Point(Limit(x,0,ListW-CardWidth(item)),Limit(y,0,LastVisibleY)+matrixOffsets[z]);
        }
        Canvas guides;
        System.Windows.Shapes.Line xGuide,yGuide;
        Border xMark,yMark;
        System.Windows.Shapes.Line Guide(){
            var line=new System.Windows.Shapes.Line{Stroke=B(Ink,166),StrokeThickness=1.2,
                StrokeDashArray=new DoubleCollection{2,2}};
            guides.Children.Add(line);
            return line;
        }
        void Drag(Point pt){
            if(ghost==null && (pt-anchor).Length<4)return;
            if(ghost==null){
                origin.Opacity=.24;
                guides=Area(surface,0,0,W,H);guides.IsHitTestVisible=false;
                xGuide=Guide();yGuide=Guide();
                xMark=RectAt(guides,0,AxisY-3,6,6,Ink,3);
                yMark=RectAt(guides,AxisX-3,0,6,6,Ink,3);
                RectAt(guides,10,Head+4,133,31,Paper,7);
                Label(guides,dragging.Text,16,Head+4,125,31,13,Ink,true);
                ghost=Card(surface,0,0,dragging,true);ghost.IsHitTestVisible=false;
            }
            int to=ZoneOf(pt);
            for(int i=0;i<4;i++){
                zoneBG[i].BorderBrush=B(ZoneInk(i));
                zoneBG[i].BorderThickness=new Thickness(to==i?1.5:0);
            }
            guides.Visibility=to<0?Visibility.Hidden:Visibility.Visible;
            ghost.Opacity=to<0?.5:1;
            if(to<0){Canvas.SetLeft(ghost,pt.X-offsetX);Canvas.SetTop(ghost,pt.Y-offsetY);return;}
            Point at=DropPosition(dragging,to,pt);
            double x=ZoneX(to)+ListX+at.X,y=ZoneY(to)+ListY+1+at.Y-matrixOffsets[to];
            Canvas.SetLeft(ghost,x);Canvas.SetTop(ghost,y);
            double midX=x+ghost.Width/2,midY=y+CardH/2;
            xGuide.X1=xGuide.X2=midX;xGuide.Y1=AxisY;xGuide.Y2=midY;
            yGuide.X1=AxisX;yGuide.X2=midX;yGuide.Y1=yGuide.Y2=midY;
            Canvas.SetLeft(xMark,midX-3);Canvas.SetTop(yMark,midY-3);
        }
        void DropCard(Point p){
            Entry item=dragging;
            bool moved=ghost!=null;int to=ZoneOf(p);
            ResetDrag();
            if(!moved){
                if(offsetX<CheckW)Finish(item);
                else if(item.HasSteps&&offsetX>=CardWidth(item)-StepWidth)QuickSteps(item);
                else Edit(item,item.Zone);
                return;
            }
            if(to<0)return;
            Point target=DropPosition(item,to,p);
            int source=item.Zone;item.Zone=to;
            item.X=target.X;item.Y=target.Y;
            Arrange(to,item);if(source!=to)Arrange(source);
            Commit();
        }
        void ResetDrag(){
            if(dragging==null)return;
            dragging=null;
            if(ghost!=null)surface.Children.Remove(ghost);
            if(guides!=null)surface.Children.Remove(guides);
            if(origin!=null){origin.Opacity=1;origin.ReleaseMouseCapture();}
            ghost=null;origin=null;guides=null;xGuide=yGuide=null;xMark=yMark=null;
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
