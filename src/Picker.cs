using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Shiguang
{
    partial class Widget
    {
        void OpenPicker(){
            var e=editor;
            if(e==null||e.Picker!=null||e.Confirming)return;
            e.Browse=new DateTime(e.Day.Year,e.Day.Month,1);
            e.Card.Visibility=Visibility.Hidden;
            var overlay=e.Picker=Area(e.Layer,0,0,W,H);
            KeyboardNavigation.SetTabNavigation(overlay,KeyboardNavigationMode.Cycle);
            var shade=RectAt(overlay,0,0,W,H,0x112b46,0,91);
            shade.MouseLeftButtonDown+=(s,args)=>{args.Handled=true;DismissPicker();};
            // Cover the edit sheet without replacing it, including any unsaved text and time.
            var card=Area(overlay,18,100,316,352);
            RectAt(card,0,0,316,352,Paper,17).Effect=Shadow(18,4,.23);
            Label(card,L("选择提醒日期","Reminder date"),17,7,175,31,15.5,Ink,true);
            IconButton(card,272,8,29,29,"close",Muted,L("关闭日历","Close calendar"),DismissPicker,Clear,9,15);
            var area=Area(card,0,41,316,252);
            bool months=false;
            Action draw=null;
            Action<int> flip=n=>{
                var target=e.Browse.AddMonths(months?n*12:n);
                if(target.Year<1900 || target.Year>9998)return;
                e.Browse=target;draw();
            };
            draw=()=>{
                area.Children.Clear();
                IconButton(area,16,1,35,32,"left",Accent,months?L("上一年","Previous year"):L("上个月","Previous month"),()=>flip(-1),Pale,10);
                IconButton(area,265,1,35,32,"right",Accent,months?L("下一年","Next year"):L("下个月","Next month"),()=>flip(1),Pale,10);
                var title=Hit(area,67,0,182,34,months?L("返回日历","Back to calendar"):L("选择年月","Choose month and year"),()=>{months=!months;draw();});
                var content=(Canvas)title.Content;
                Label(content,DateLabel(e.Browse,months?"yyyy 年":"yyyy年M月",months?"yyyy":"MMMM yyyy"),0,0,170,34,16,Ink,true,TextAlignment.Center);
                Glyph(content,"down",months?124:En?155:140,11,13,Muted);
                if(months){
                    for(int j=0;j<12;j++){
                        int month=j+1;
                        bool on=e.Browse.Month==month;
                        Word(area,17+j%4*72,56+j/4*60,66,48,DateLabel(new DateTime(e.Browse.Year,month,1),"M月","MMM"),()=>{
                            e.Browse=new DateTime(e.Browse.Year,month,1);months=false;draw();
                        },on?White:Ink,on?Accent:Pale);
                    }
                }else MonthDays(Area(area,18,43,280,205),e.Browse,e.Day,PickDay);
                if(!InTest)Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{
                    if(e.Picker==overlay && title.IsLoaded)title.Focus();
                }));
            };
            area.Background=System.Windows.Media.Brushes.Transparent;
            area.MouseWheel+=(s,args)=>{flip(args.Delta>0?-1:1);args.Handled=true;};
            draw();
            RectAt(card,17,295,282,1,Edge);
            Word(card,15,306,En?49:59,32,L("今天","Today"),()=>PickDay(Now.Date),Accent,Pale,12);
            Word(card,En?70:80,306,En?75:59,32,L("明天","Tomorrow"),()=>PickDay(Now.Date.AddDays(1)),Accent,Pale,12);
            Word(card,En?151:145,306,En?63:69,32,L("一周后","In a week"),()=>PickDay(Now.Date.AddDays(7)),Accent,Pale,12);
            Word(card,220,306,81,32,L("一个月后","In a month"),()=>PickDay(Now.Date.AddMonths(1)),Accent,Pale,12);
        }
        void PickDay(DateTime day){
            editor.Day=day.Date;
            ChangeDay(0);
            DismissPicker();
        }
        void DismissPicker(){
            var e=editor;
            if(e==null || e.Picker==null)return;
            e.Layer.Children.Remove(e.Picker);
            e.Picker=null;e.Card.Visibility=Visibility.Visible;
            if(!InTest)e.DateButton.Focus();
        }
    }
}
