using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Shiguang
{
    partial class Widget
    {
        Image gardenImage;
        DateTime gardenMonth,gardenDate;
        int[] growth;
        int gardenFruit;
        int IslandStyle {get{return state.GardenStyle==0?state.Theme:state.GardenStyle-1;}}
        static DateTime FirstDay(DateTime date){return new DateTime(date.Year,date.Month,1);}
        void OpenGarden(){
            gardenMonth=basketMonth??FirstDay(Now);
            Panel("garden");
        }
        void GardenMonth(int change){
            if(change<0&&gardenMonth.Year<=1900&&gardenMonth.Month==1||change>0&&gardenMonth>=FirstDay(Now))return;
            gardenMonth=gardenMonth.AddMonths(change);Build();
        }
        void CountGrowth(){
            growth=new int[DateTime.DaysInMonth(gardenMonth.Year,gardenMonth.Month)];
            gardenFruit=0;
            foreach(var h in state.Timer.Harvests){
                if(MonthOf(h)!=gardenMonth)continue;
                growth[h.At.Day-1]+=h.Minutes;
                gardenFruit+=h.Count;
            }
        }
        void AnimateGarden(){
            if(gardenImage!=null&&panel=="garden"&&frame%2==0&&SystemParameters.ClientAreaAnimation)
                gardenImage.Source=art.Garden(IslandStyle,gardenMonth,growth,frame);
        }
        static int PlotAt(Point position,Point[] plots){
            double best=13*13;int index=-1;
            for(int n=0;n<plots.Length;n++){
                double x=position.X-plots[n].X*284,y=position.Y-plots[n].Y*218;
                if(x*x+y*y<best){index=n;best=x*x+y*y;}
            }
            return index;
        }
        bool OpenGardenDay(Point point,Point[] plots){
            int index=PlotAt(point,plots);
            if(index<0)return false;
            gardenDate=gardenMonth.AddDays(index);Panel("gardenDay");return true;
        }
        void GardenPanel(){
            CountGrowth();
            var c=Sheet(L("时光花园","Focus Garden"),469,false,()=>Panel("basket"));
            var theme=Hit(c,153,11,110,29,L("选择花园主题","Choose a garden"),()=>Panel("gardenTheme"),Pale,9);
            var bar=(Canvas)theme.Content;
            Label(bar,themes[IslandStyle],4,0,85,29,12,Accent,true,TextAlignment.Center);
            Glyph(bar,"down",87,8,13,Accent);
            IconButton(c,16,48,34,28,"left",Accent,L("上个月","Previous month"),()=>GardenMonth(-1),Pale,8);
            if(gardenMonth<FirstDay(Now))
                IconButton(c,266,48,34,28,"right",Accent,L("下个月","Next month"),()=>GardenMonth(1),Pale,8);
            else Glyph(c,"right",275,54,16,Edge);
            var month=Hit(c,58,47,200,30,L("回到本月","Return to this month"),()=>{gardenMonth=FirstDay(Now);Build();});
            Label((Canvas)month.Content,DateLabel(gardenMonth,"yyyy 年 M 月","MMMM yyyy"),0,0,200,30,14,Ink,true,TextAlignment.Center);
            var garden=Area(c,16,85,284,218);garden.Background=Brushes.Transparent;
            garden.Clip=new RectangleGeometry(new Rect(0,0,284,218),12,12);
            gardenImage=Pixel(garden,art.Garden(IslandStyle,gardenMonth,growth,frame),0,0,284,218);
            var plots=PixelArt.GardenSpots(IslandStyle,gardenMonth);
            var mark=RectAt(garden,0,0,22,22,White,11,34,White);
            mark.BorderThickness=new Thickness(1.5);mark.Effect=Shadow(2,1,.45);mark.IsHitTestVisible=false;
            mark.Visibility=Visibility.Collapsed;
            string instruction=L("点岛上的花草，回顾那一天","Select a plant to look back at that day");
            var hint=Label(c,instruction,12,306,292,29,12,Muted,true,TextAlignment.Center);
            Action<int> highlight=index=>{
                garden.Cursor=index<0?Cursors.Arrow:Cursors.Hand;
                mark.Visibility=index<0?Visibility.Collapsed:Visibility.Visible;
                if(index<0){hint.Text=instruction;return;}
                Canvas.SetLeft(mark,plots[index].X*284-11);Canvas.SetTop(mark,plots[index].Y*218-11);
                hint.Text=DateLabel(gardenMonth.AddDays(index),"M月d日","MMM d")+"    ·    "+growth[index]+L(" 分钟"," min");
            };
            garden.MouseMove+=(s,e)=>highlight(PlotAt(e.GetPosition(garden),plots));
            garden.MouseLeave+=(s,e)=>highlight(-1);
            garden.MouseLeftButtonUp+=(s,e)=>e.Handled=OpenGardenDay(e.GetPosition(garden),plots);
            GardenStats(c,338,Accent,Pale,Ink);
            Word(c,16,414,104,39,L("收获记录","Harvests"),()=>Panel("basket"),Accent,Pale,13,11);
            Word(c,129,414,171,39,L("导出月度明信片","Save postcard"),SavePostcard,White,Accent,13,11);
        }
        void GardenStats(Canvas c,int y,int accent,int paper,int ink){
            RectAt(c,16,y,284,64,paper,12);
            var labels=En?new[]{"Focus (min)","Tomatoes","Days in bloom"}:new[]{"专注分钟","番茄收获","开花天数"};
            int[] values={growth.Sum(),gardenFruit,growth.Count(i=>i>=60)};
            for(int i=0;i<3;i++){
                int x=17+94*i;
                if(i>0)RectAt(c,x,y+15,1,34,accent,0,44);
                Label(c,labels[i],x,y+5,94,22,11.8,accent,true,TextAlignment.Center);
                Label(c,values[i].ToString(),x,y+25,94,33,19,ink,true,TextAlignment.Center).FontFamily=NumberFont;
            }
        }
        void GardenTheme(){
            var c=Sheet(L("花园主题","Garden theme"),400,false,()=>Panel("garden"));
            Word(c,16,50,284,41,L("跟随时钟主题","Match the clock theme")+(state.GardenStyle==0?"   ✓":""),()=>{
                state.GardenStyle=0;panel="garden";Commit();
            },state.GardenStyle==0?White:Accent,state.GardenStyle==0?Accent:Pale);
            for(int i=0;i<5;i++){
                int style=i;
                var b=Hit(c,16,101+57*i,284,52,themes[i],()=>{state.GardenStyle=style+1;panel="garden";Commit();},state.GardenStyle==i+1?Pale:Clear,10);
                var a=(Canvas)b.Content;
                var pic=Pixel(a,art.Garden(i,gardenMonth,growth,0),9,3,60,46);
                pic.Clip=new RectangleGeometry(new Rect(0,0,60,46),6,6);
                Label(a,themes[i],86,0,154,52,14,Ink,true);
                if(state.GardenStyle==i+1)Glyph(a,"check",250,17,17,Accent);
            }
        }
        void GardenDay(){
            var c=Sheet(DateLabel(gardenDate,"yyyy年M月d日","MMMM d, yyyy"),418,false,()=>Panel("garden"));
            var fruits=state.Timer.Harvests.Where(h=>h.At.Date==gardenDate).OrderBy(h=>h.LocalTicks).ToList();
            var tasks=state.Items.Where(t=>t.Done&&t.CompletedAt>0&&new DateTime(t.CompletedAt).Date==gardenDate).OrderBy(t=>t.CompletedAt).ToList();
            RectAt(c,16,47,284,45,Pale,11);
            Label(c,HarvestTotal(fruits),19,47,278,45,14,Accent,true,TextAlignment.Center);
            var list=new Canvas{Width=279,Height=70+Math.Max(1,fruits.Count)*37+Math.Max(1,tasks.Count)*33};
            Label(list,L("专注记录","Focus log"),3,1,262,32,13,Muted,true);
            int y=35;
            foreach(var h in fruits){BasketFruit(Area(list,0,y,279,37),h);y+=37;}
            if(fruits.Count==0){Label(list,L("这天没有专注记录","No focus time recorded"),4,y,270,37,13,Muted);y+=37;}
            Label(list,L("完成的计划","Completed tasks")+"  ·  "+tasks.Count,3,y,271,33,13,Muted,true);y+=35;
            if(tasks.Count==0)Label(list,L("这天没有已完成的计划","No tasks completed"),4,y,270,33,13,Muted);
            foreach(var task in tasks){
                var row=Area(list,0,y,275,33);row.Background=Brushes.Transparent;row.ToolTip=task.Text;
                Glyph(row,"done",6,8,16,Accent);
                Label(row,OneLine(task.Text),31,0,241,33,13,Ink);y+=33;
            }
            Scroll(c,list,17,103,284,250);
            Word(c,16,364,284,37,L("返回时光花园","Back to the garden"),()=>Panel("garden"),Accent,Pale);
        }

        void SavePostcard(){
            var dialog=new SaveFileDialog{Filter="PNG (*.png)|*.png",FileName="Shiguang-"+gardenMonth.ToString("yyyy-MM")+".png",DefaultExt=".png",AddExtension=true};
            try{
                if(dialog.ShowDialog(this)!=true||panel!="garden")return;
                if(!string.Equals(System.IO.Path.GetExtension(dialog.FileName),".png",StringComparison.OrdinalIgnoreCase)){
                    MessageBox.Show(this,L("请使用 .png 扩展名。","Please use a .png file name."),Title);return;
                }
                using(var buffer=new MemoryStream()){
                    WritePostcard(buffer);File.WriteAllBytes(dialog.FileName,buffer.ToArray());
                }
            }catch(Exception){MessageBox.Show(this,L("无法保存图片，请换个位置重试。","Choose a different folder and try again."),Title);}
        }
        // Compose a print separately from the window. Never include task names.
        void WritePostcard(Stream stream){
            int theme=IslandStyle;
            int ink=new[]{0x1f4762,0x204f41,0x26435c,0x563c53,0x38335a}[theme];
            int accent=new[]{0x13689c,0x286148,0x236879,0x8d3859,0x51459b}[theme];
            int tint=new[]{0xe0f5ff,0xe2f2de,0xe2f1fa,0xffe7ed,0xeceaff}[theme];
            var page=new Canvas{Width=344,Height=414,Background=B(tint)};
            var card=Area(page,14,14,316,386);
            RectAt(card,0,0,316,386,0xfffefb,10);
            var title=DateLabel(gardenMonth,"yyyy 年 M 月","MMMM yyyy");
            Label(card,title,16,10,196,32,19,ink,true);
            Label(card,themes[theme]+"   /   "+L("时光花园","Focus Garden"),17,38,220,22,11.5,accent,true);
            RectAt(card,258,14,41,41,tint,6);
            Pixel(card,art.BasketBadge(),262,18,33,33);
            var island=Pixel(card,art.Garden(theme,gardenMonth,growth,0),16,68,284,218);
            island.Clip=new RectangleGeometry(new Rect(0,0,284,218),6,6);
            GardenStats(card,296,accent,tint,ink);
            Label(card,L("拾光计划","Shiguang")+"    ·    "+gardenMonth.ToString("yyyy.MM"),15,360,286,25,10,accent,true,TextAlignment.Center);
            page.Measure(new Size(344,414));page.Arrange(new Rect(0,0,344,414));page.UpdateLayout();
            var image=new RenderTargetBitmap(1032,1242,288,288,PixelFormats.Pbgra32);
            image.Render(page);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));png.Save(stream);
        }
    }
}
