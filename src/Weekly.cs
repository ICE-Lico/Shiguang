using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Shiguang
{
    partial class Widget
    {
        // The report is derived from local timestamps on demand. A null selection
        // follows the current week, even if the report is open when Monday starts.
        DateTime? reviewMonday;
        static DateTime Monday(DateTime day){return day.Date.AddDays(-Column(day));}

        sealed class WeekReport
        {
            public readonly DateTime Start;
            public readonly int[] Daily=new int[7],ByZone=new int[4];
            public int Minutes,Tomatoes,Tasks,PriorMinutes,PriorTomatoes,PriorTasks;

            public WeekReport(State data,DateTime start){
                Start=start;
                long first=start.Ticks,prior=first-7*TimeSpan.TicksPerDay,last=first+7*TimeSpan.TicksPerDay;
                foreach(var item in data.Items){
                    // Older installs have no completion timestamp. Never substitute
                    // the scheduled day, which may be far from the actual completion.
                    if(!item.Done||item.CompletedAt<=0||item.CompletedAt<prior||item.CompletedAt>=last)continue;
                    if(item.CompletedAt<first)PriorTasks++;
                    else{Tasks++;ByZone[item.Zone]++;}
                }
                foreach(var fruit in data.Timer.Harvests){
                    long t=fruit.LocalTicks;
                    if(t<prior||t>=last)continue;
                    if(t<first){
                        PriorMinutes+=fruit.Minutes;
                        PriorTomatoes+=fruit.Count;
                    }else{
                        Minutes+=fruit.Minutes;
                        Tomatoes+=fruit.Count;
                        Daily[(int)((t-first)/TimeSpan.TicksPerDay)]+=fruit.Minutes;
                    }
                }
            }
        }

        void OpenWeekly(){reviewMonday=null;Panel("weekly");}
        string WeekRange(DateTime start){
            DateTime end=start.AddDays(6);
            bool crossYear=start.Year!=end.Year,crossMonth=start.Month!=end.Month;
            string left=DateLabel(start,"yyyy.M.d",crossYear?"MMM d, yyyy":"MMM d");
            string right=DateLabel(end,crossYear?"yyyy.M.d":"M.d",crossMonth?"MMM d, yyyy":"d, yyyy");
            return left+" – "+right;
        }
        string WeekChange(int delta){
            if(delta==0)return L("与上周持平","No change");
            string value=delta.ToString("+0;-0",CultureInfo.InvariantCulture);
            return L("比上周 "+value,value+" vs last wk");
        }
        void Weekly(){
            var c=Sheet(L("每周复盘","Weekly review"),470);
            DateTime current=Monday(Now);
            if(reviewMonday>=current)reviewMonday=null;
            var report=new WeekReport(state,reviewMonday??current);
            bool latest=report.Start==current;
            Word(c,latest?176:142,11,latest?86:42,29,L(latest?"专注分布":"分布",latest?"By task":"Split"),()=>Panel("distribution"),Accent,Pale,12);
            if(!latest)Word(c,184,11,79,29,L("回到本周","This week"),OpenWeekly,Accent,Pale,12);
            if(report.Start.Year>1900||report.Start.DayOfYear>1)
                IconButton(c,16,45,36,30,"left",Accent,L("上一周","Previous week"),()=>{
                    reviewMonday=report.Start.AddDays(-7);Build();
                },Pale,9);
            if(!latest)
                IconButton(c,264,45,36,30,"right",Accent,L("下一周","Next week"),()=>{
                    reviewMonday=report.Start.AddDays(7);Build();
                },Pale,9);
            else Glyph(c,"right",274,52,16,Edge);
            Label(c,WeekRange(report.Start),53,44,210,32,13.5,Ink,true,TextAlignment.Center);
            ReviewBody(Area(c,16,85,284,327),report);
            Word(c,16,421,284,35,L("导出周报 PNG","Save as PNG"),()=>SaveReport(report),White,Accent,13,11);
        }
        void ReviewBody(Canvas p,WeekReport report){
            RectAt(p,0,0,284,86,Pale,13);
            var tree=Pixel(p,art.WeeklyTree(report.Minutes),3,2,92,80);
            tree.IsHitTestVisible=true;
            tree.ToolTip=L("累计专注 90 分钟成树，180 分钟开花，300 分钟结果",
                "This week’s tree grows at 90 min, blooms at 180 and bears fruit at 300.");
            RectAt(p,185,16,1,54,Accent,0,54);
            ReviewMetric(p,91,L("专注分钟","Focus (min)"),report.Minutes,report.PriorMinutes);
            ReviewMetric(p,186,L("收获番茄","Tomatoes"),report.Tomatoes,report.PriorTomatoes);
            DailyChart(p,report);
            Label(p,L("已完成计划","Completed tasks")+"  ·  "+report.Tasks,1,222,165,28,13.5,Ink,true);
            Label(p,WeekChange(report.Tasks-report.PriorTasks),166,222,117,28,11.5,Muted,true,TextAlignment.Right);
            for(int i=0;i<4;i++){
                int x=ZoneColumn(i)*145,y=254+(i/2)*36;
                RectAt(p,x,y,139,31,back[i],8);
                int count=report.ByZone[i],right=count<10?116:count<100?110:103;
                var label=Text(zones[i],En?11.5:12,tones[i],true);
                label.TextTrimming=TextTrimming.None;
                var fit=new Viewbox{Child=label,StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Left};
                At(p,new Border{Child=fit,IsHitTestVisible=false},x+9,y,right-9,31);
                Label(p,count.ToString(),x+right,y,131-right,31,count>=100?10:14,tones[i],true,TextAlignment.Right).FontFamily=NumberFont;
            }
        }
        void ReviewMetric(Canvas p,int x,string title,int value,int prior){
            Label(p,title,x,7,94,21,12,Muted,true,TextAlignment.Center);
            Label(p,value.ToString(),x,25,94,34,25,Ink,true,TextAlignment.Center).FontFamily=NumberFont;
            Label(p,WeekChange(value-prior),x,57,94,21,11,Accent,true,TextAlignment.Center);
        }
        void DailyChart(Canvas p,WeekReport report){
            int max=report.Daily.Max(),ties=report.Daily.Count(n=>n==max);
            Label(p,L("每日专注 · 分钟","Daily focus (min)"),1,93,128,27,13,Ink,true);
            if(max>0){
                string best=ties==1?L("周","")+week[(Array.IndexOf(report.Daily,max)+1)%7]
                    :L(ties+" 天并列",ties+" days tied");
                Label(p,L("最专注  ","Peak  ")+best,123,93,160,27,12,Accent,true,TextAlignment.Right);
            }else Label(p,L("这周还没有收获","No harvest"),128,93,155,27,12,Muted,true,TextAlignment.Right);
            for(int i=0;i<7;i++){
                int x=2+40*i,minutes=report.Daily[i];
                bool peak=minutes>0&&minutes==max;
                double height=minutes==0?0:Math.Max(3,60.0*minutes/max);
                int bar=peak?0xf2a534:Accent;
                RectAt(p,x+10,139,20,60,Edge,6,132);
                if(minutes>0)RectAt(p,x+10,199-height,20,height,bar,6,peak?255:196);
                Label(p,minutes.ToString(),x,119,40,20,11.5,minutes==0?Muted:Ink,true,TextAlignment.Center).FontFamily=NumberFont;
                Label(p,week[(i+1)%7],x,199,40,22,11.5,peak?Ink:Muted,peak,TextAlignment.Center);
            }
        }

        void SaveReport(WeekReport report){
            var dialog=new SaveFileDialog{
                Title=L("保存每周复盘","Save weekly review"),
                Filter=L("PNG 图片 (*.png)|*.png","PNG image (*.png)|*.png"),
                DefaultExt=".png",AddExtension=true,OverwritePrompt=true,
                FileName="Shiguang-"+report.Start.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)+".png"
            };
            try{
                if(dialog.ShowDialog(this)!=true)return;
                if(!string.Equals(System.IO.Path.GetExtension(dialog.FileName),".png",StringComparison.OrdinalIgnoreCase)){
                    MessageBox.Show(this,L("请使用 .png 扩展名。","Please use a .png file name."),Title);
                    return;
                }
                using(var png=new MemoryStream()){
                    WriteReport(report,png);
                    File.WriteAllBytes(dialog.FileName,png.ToArray());
                }
            }catch(Exception ex){
                MessageBox.Show(this,L("保存周报失败，请换一个文件夹再试。\n","Could not save the report. Try another folder.\n")+ex.Message,Title);
            }
        }
        void WriteReport(WeekReport report,Stream output){
            // Render a standalone, shareable poster, never a screenshot of the
            // underlying desktop or calendar. The data model contains totals only.
            const int width=352,height=512;
            var canvas=new Canvas{Width=width,Height=height,Background=B(Pale)};
            Pixel(canvas,art.Image(state.Theme,0,night,fujiPhase),0,0,width,124);
            RectAt(canvas,13,12,107,30,Paper,15,243);
            Pixel(canvas,art.Badge(0),21,18,18,18);
            Label(canvas,L("拾光计划","Shiguang"),45,12,73,30,13,Ink,true);
            var card=Area(canvas,18,107,316,387);
            RectAt(card,0,0,316,387,Paper,16).Effect=Shadow(9,2,.15);
            Label(card,L("每周复盘","Weekly review"),16,6,123,35,15.5,Ink,true);
            Label(card,WeekRange(report.Start),132,6,168,35,12,Muted,true,TextAlignment.Right);
            ReviewBody(Area(card,16,45,284,327),report);
            canvas.Measure(new Size(width,height));
            canvas.Arrange(new Rect(0,0,width,height));
            canvas.UpdateLayout();
            var render=new RenderTargetBitmap(width*2,height*2,192,192,PixelFormats.Pbgra32);
            render.Render(canvas);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(render));
            png.Save(output);
        }
    }
}
