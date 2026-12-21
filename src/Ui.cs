using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Media.Imaging;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Effects;

namespace Shiguang
{
    partial class Widget
    {
        const int White=0xffffff, Clear=-1;
        static readonly FontFamily ChineseFont=new FontFamily("Microsoft YaHei UI, Segoe UI");
        static readonly FontFamily EnglishFont=new FontFamily("Segoe UI, Microsoft YaHei UI");
        FontFamily BodyFont {get{return En?EnglishFont:ChineseFont;}}
        static readonly FontFamily NumberFont=new FontFamily("Segoe UI");
        int Ink {get{return alert?0x60272c:state.Theme==4?0x2f3056:state.Theme==3?0x493f54:state.Theme==1?0x233e3a:0x203852;}}
        int Muted {get{return alert?0x95575a:state.Theme==4?0x68678a:state.Theme==3?0x79667a:state.Theme==1?0x607b73:0x647c93;}}
        static readonly int[] themeAccent={0x1579c0,0x26775a,0x187857,0xb03f6a,0x5652ac};
        int Accent {get{return alert?0xb83e43:themeAccent[state.Theme];}}
        static readonly int[] themePale={0xe3f3ff,0xe2f3e9,0xe1f4ea,0xffe5ee,0xeaeaff};
        int Pale {get{return alert?0xffc4c1:themePale[state.Theme];}}
        static readonly int[] themePaper={0xfffefa,0xfdfff9,0xfafcff,0xfffbfc,0xfcfbff};
        int Paper {get{return alert?0xffe1dd:themePaper[state.Theme];}}
        int Edge {get{return alert?0xf4b5b1:state.Theme==4?0xe7e7f5:state.Theme==3?0xf1e5ec:state.Theme==1?0xdfece3:0xe2eaf1;}}
        static readonly int[] themeWarm={0xffc846,0xffc865,0xea5148,0xe98da8,0xffcd73};
        int Warm {get{return alert?0xef6661:themeWarm[state.Theme];}}
        int HeadInk {get{return alert?0x6f262a:state.Theme==4?(fujiPhase>=2?White:0x23315f):state.Theme==3?(fujiPhase==3?White:0x433750):night&&state.Theme==1?White:state.Theme==1?0x124745:0x123f64;}}
        static readonly Dictionary<long,SolidColorBrush> brushes=new Dictionary<long,SolidColorBrush>();
        static SolidColorBrush B(int rgb,int a=255){
            if(rgb==Clear)return Brushes.Transparent;
            long k=(long)rgb*256+a;
            SolidColorBrush b;
            if(!brushes.TryGetValue(k,out b)){
                b=new SolidColorBrush(Color.FromArgb((byte)a,(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb));b.Freeze();
                brushes.Add(k,b);
            }return b;
        }
        static DropShadowEffect Shadow(double blur,double dist,double opacity){
            return new DropShadowEffect{Color=Color.FromRgb(19,49,76),BlurRadius=blur,ShadowDepth=dist,Direction=270,Opacity=opacity,RenderingBias=RenderingBias.Performance};
        }
        static T At<T>(Canvas p,T obj,double x,double y,double w,double h) where T:FrameworkElement{
            obj.Width=w;obj.Height=h;Canvas.SetLeft(obj,x);Canvas.SetTop(obj,y);p.Children.Add(obj);return obj;
        }
        static Canvas Area(Canvas p,double x,double y,double w,double h){return At(p,new Canvas(),x,y,w,h);}
        static Border RectAt(Canvas p,double x,double y,double w,double h,int color,double radius=0,int alpha=255,int edge=Clear){
            return At(p,new Border{Background=B(color,alpha),CornerRadius=new CornerRadius(radius),BorderBrush=B(edge),BorderThickness=new Thickness(edge==Clear?0:1)},x,y,w,h);
        }
        TextBlock Text(string str,double size,int color,bool bold=false,TextAlignment align=TextAlignment.Left){
            return new TextBlock{Text=str,FontFamily=BodyFont,Foreground=B(color),FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
                TextTrimming=TextTrimming.CharacterEllipsis,TextAlignment=align,VerticalAlignment=VerticalAlignment.Center};
        }
        TextBlock Label(Canvas p,string str,double x,double y,double w,double h,double size,int color,bool bold=false,TextAlignment align=TextAlignment.Left){
            var t=Text(str,size,color,bold,align);
            At(p,new Border{Child=t,IsHitTestVisible=false},x,y,w,h);
            return t;
        }
        static readonly Dictionary<string,string> symbols=new Dictionary<string,string>{
            {"repeat","M2.5,10 V8 Q2.5,5 6,5 H16 M13,2 L16,5 13,8 M17.5,10 V12 Q17.5,15 14,15 H4 M7,12 L4,15 7,18"},
            {"calendar","M4,4 H16 Q18,4 18,6 V16 Q18,18 16,18 H4 Q2,18 2,16 V6 Q2,4 4,4 M6,2 V6 M14,2 V6 M2,9 H18 M6,13 H8 M12,13 H14"},
            {"pin","M8,2 L17,11 M9,3 L5.7,9.3 3,10.1 10,17 10.8,14.3 16,10 M6.5,13.5 L2,18"},
            {"lock","M5,8.5 L15,8.5 Q17,8.5 17,10.5 L17,16 Q17,18 15,18 L5,18 Q3,18 3,16 L3,10.5 Q3,8.5 5,8.5 M6,8 V6 A4,4 0 1 1 14,6 V8 M10,12 V14.5"},
            {"unlock","M5,8.5 L15,8.5 Q17,8.5 17,10.5 L17,16 Q17,18 15,18 L5,18 Q3,18 3,16 L3,10.5 Q3,8.5 5,8.5 M6,8 V6 A4,4 0 1 1 14,5.2 M10,12 V14.5"},
            {"more","M3,10 h0.5 M9.8,10 h0.5 M16.5,10 h0.5"},
            {"left","M12.5,4.5 L7,10 12.5,15.5"},{"right","M7.5,4.5 L13,10 7.5,15.5"},
            {"up","M4,13 L10,7 16,13"},
            {"down","M4,7 L10,13 16,7"},{"plus","M10,3 V17 M3,10 H17"},
            {"check","M3.8,10 L8,14 16.2,5.8"},{"close","M4,4 L16,16 M16,4 L4,16"},
            {"trash","M2.5,5 H17.5 M7,5 V2 H13 V5 M4.3,5 L5.2,17 Q5.2,18 6.3,18 L13.7,18 Q14.8,18 14.8,17 L15.7,5 M8.3,8 V15 M11.7,8 V15"},
            {"clock","M10,2 A8,8 0 1 1 9.99,2 M10,5.6 V10 L13.2,11.9"},
            {"bell","M3,14 Q5,11 5,8 A5,5 0 1 1 15,8 Q15,11 17,14 Z M8,17 Q10,19.2 12,17 M10,2 V3"},
            {"done","M16,9 A7,7 0 1 1 10,3 M7,9 L10,12 17,4"},
            {"minus","M4,10 H16"},
            {"flag","M4,18 V3 Q8,1 11,3 Q14,5 18,3 V12 Q14,14 11,12 Q8,10 4,12"},
            {"star","M10,1 L13,7 19,8 14.5,12.5 15.5,19 10,16 4.5,19 5.5,12.5 1,8 7,7 Z"},
            {"copy","M7,7 H18 V18 H7 Z M4,13 H2 V2 H13 V4"},
            {"edit","M4,12 L13.5,2.5 17.5,6.5 8,16 3,17 Z M11,5 L15,9"}
        };
        static void Glyph(Canvas p,string id,double x,double y,double size,int color,double weight=1.85){
            var g=Geometry.Parse(symbols[id]).Clone(); g.Transform=new ScaleTransform(size/20,size/20);
            var path=new Path{Data=g,Stroke=B(color),StrokeThickness=id=="more"?2.9:weight*size/20,StrokeLineJoin=PenLineJoin.Round,
                StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,IsHitTestVisible=false};
            At(p,path,x,y,size,size);
        }
        static Image Pixel(Canvas c,ImageSource source,double x,double y,double w,double h){
            var im=At(c,new Image{Source=source,Stretch=Stretch.Fill,IsHitTestVisible=false,SnapsToDevicePixels=true},x,y,w,h);
            RenderOptions.SetBitmapScalingMode(im,BitmapScalingMode.NearestNeighbor);return im;
        }
        static readonly ControlTemplate flat=MakeTemplate();
        static ControlTemplate MakeTemplate(){
            var factory=new FrameworkElementFactory(typeof(ContentPresenter));
            return new ControlTemplate(typeof(Button)){VisualTree=factory};
        }
        Button Hit(Canvas p,double x,double y,double w,double h,string tip,Action action,int bg=Clear,double r=8,int alpha=255){
            var c=new Canvas{Width=w,Height=h};
            var baseLayer=RectAt(c,0,0,w,h,bg,r,alpha);
            var wash=RectAt(c,0,0,w,h,Clear,r);wash.IsHitTestVisible=false;
            var b=At(p,new Button{Template=flat,Content=c,Cursor=Cursors.Hand,Padding=new Thickness(0),
                Background=Brushes.Transparent,Focusable=true,FocusVisualStyle=null},x,y,w,h);
            if(!string.IsNullOrWhiteSpace(tip)){
                AutomationProperties.SetName(b,tip);
                b.ToolTip=tip;ToolTipService.SetInitialShowDelay(b,440);
            }
            b.Click+=(s,e)=>{e.Handled=true;action();};
            b.MouseEnter+=(s,e)=>wash.Background=B(bg==Accent?White:Accent,25);
            b.MouseLeave+=(s,e)=>wash.Background=Brushes.Transparent;
            b.GotKeyboardFocus+=(s,e)=>{if(Keyboard.IsKeyDown(Key.Tab)){baseLayer.BorderBrush=B(Accent);baseLayer.BorderThickness=new Thickness(1);}};
            b.LostKeyboardFocus+=(s,e)=>baseLayer.BorderThickness=new Thickness(0);
            return b;
        }
        Button IconButton(Canvas p,double x,double y,double w,double h,string name,int color,string tip,Action action,int bg=Clear,double radius=8,double size=17){
            var b=Hit(p,x,y,w,h,tip,action,bg,radius);Glyph((Canvas)b.Content,name,(w-size)/2,(h-size)/2,size,color);return b;
        }
        Button Word(Canvas p,double x,double y,double w,double h,string text,Action action,int color,int bg=Clear,double size=13,double radius=9,bool bold=true){
            var b=Hit(p,x,y,w,h,"",action,bg,radius);
            AutomationProperties.SetName(b,text);
            Label((Canvas)b.Content,text,0,0,w,h,size,color,bold,TextAlignment.Center);return b;
        }
        void Scroll(Canvas p,Canvas list,double x,double y,double w,double h,double start=0,Action<double> changed=null){
            list.VerticalAlignment=VerticalAlignment.Top;
            var view=At(p,new ScrollViewer{Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,PanningMode=PanningMode.VerticalOnly,Focusable=false},x,y,w,h);
            view.ScrollToVerticalOffset(start);
            if(list.Height<=h)return;
            var track=RectAt(p,x+w-3,y+2,3,h-4,Muted,2,24);track.IsHitTestVisible=false;
            double thumbH=Math.Max(12,(h-4)*h/list.Height);
            var thumb=RectAt(p,x+w-3,y+2,3,thumbH,Muted,2,128);thumb.IsHitTestVisible=false;
            view.ScrollChanged+=(s,e)=>{
                Canvas.SetTop(thumb,y+2+(h-4-thumbH)*view.VerticalOffset/(list.Height-h));
                if(changed!=null)changed(view.VerticalOffset);
            };
            view.PreviewMouseWheel+=(s,e)=>{view.ScrollToVerticalOffset(view.VerticalOffset-Math.Sign(e.Delta)*34);e.Handled=true;};
        }
    }
}
