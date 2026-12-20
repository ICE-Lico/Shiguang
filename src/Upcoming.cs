using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Shiguang
{
    partial class Widget
    {
        enum ListFilter { Pending, Timed, Untimed, Finished }
        ListFilter listFilter;
        string listQuery="";
        double listOffset;
        TextBox listSearch;
        bool showCompleted {
            get{return listFilter==ListFilter.Finished;}
            set{listFilter=value?ListFilter.Finished:ListFilter.Pending;}
        }

        void ResetListSearch(){
            showCompleted=false;
            listQuery="";
            listOffset=0;
        }
        void FocusListSearch(){
            var input=listSearch;
            Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{
                if(input!=null && input==listSearch && input.IsLoaded && editor==null && panel=="lists"){
                    input.Focus();input.SelectAll();
                }
            }));
        }

        static bool ContainsQuery(string text,string term){
            return text!=null&&text.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0;
        }
        static string MatchingStep(Entry item,string term){
            if(term.Length==0||ContainsQuery(item.Text,term)||item.Steps==null)return null;
            var step=item.Steps.FirstOrDefault(s=>s!=null&&ContainsQuery(s.Text,term));
            return step==null?null:"子任务 · "+step.Text;
        }
        static bool MatchesPlan(Entry item,string term){
            return ContainsQuery(item.Text,term)||MatchingStep(item,term)!=null;
        }
        List<Entry> FilterPlans(string term){
            IEnumerable<Entry> items=state.Items.Where(i=>i.Done==showCompleted);
            if(listFilter==ListFilter.Timed)items=items.Where(i=>i.Timed);
            if(listFilter==ListFilter.Untimed)items=items.Where(i=>!i.Timed);
            if(term.Length>0)items=items.Where(i=>MatchesPlan(i,term));
            return showCompleted?items.Reverse().ToList():
                items.OrderBy(i=>i.Timed?i.When:long.MaxValue).ThenBy(i=>i.Zone).ThenBy(i=>i.Y).ToList();
        }

        void Lists(){
            var c=Sheet("计划清单",466);
            var count=Label(c,"",142,10,119,32,12,Muted,false,TextAlignment.Right);
            var field=RectAt(c,15,46,286,36,White,10,255,Edge);
            var lens=RectAt(c,27,57,12,12,Clear,6,255,Muted);
            lens.BorderThickness=new Thickness(1.55);
            var stem=RectAt(c,36,66,6.5,1.6,Muted,1);
            stem.RenderTransform=new RotateTransform(45);
            var input=listSearch=At(c,new TextBox{
                Text=listQuery,MaxLength=100,BorderThickness=new Thickness(0),
                Background=Brushes.Transparent,Foreground=B(Ink),CaretBrush=B(Accent),
                FontSize=13,VerticalContentAlignment=VerticalAlignment.Center
            },47,49,217,30);
            lens.IsHitTestVisible=stem.IsHitTestVisible=false;
            field.MouseLeftButtonDown+=(s,e)=>{input.Focus();e.Handled=true;};
            const string hint="搜索计划或子任务";
            AutomationProperties.SetName(input,hint);
            var placeholder=Label(c,hint,50,47,211,34,13,Muted);
            var clear=IconButton(c,269,50,28,28,"close",Muted,"清空搜索",()=>{input.Clear();input.Focus();},Clear,9,14);
            input.GotKeyboardFocus+=(s,e)=>field.BorderBrush=B(Accent);
            input.LostKeyboardFocus+=(s,e)=>field.BorderBrush=B(Edge);
            input.Unloaded+=(s,e)=>{if(input==listSearch)listSearch=null;};

            var tabs=Area(c,15,91,286,36);
            var results=Area(c,15,139,286,312);
            var labels=new[]{"全部待办","已定时","未定时","已完成"};
            Action<ListFilter> switchTo=null;
            Action drawTabs=()=>{
                tabs.Children.Clear();
                RectAt(tabs,0,0,tabs.Width,tabs.Height,Edge,11);
                for(int k=0;k<labels.Length;k++){
                    var filter=(ListFilter)k;
                    bool on=filter==listFilter;
                    Word(tabs,3+k*70,3,70,30,labels[k],()=>switchTo(filter),on?White:Muted,on?Accent:Clear,12);
                }
            };
            // Preserve the editing control and IME composition while rebuilding only the results.
            Action search=()=>{
                placeholder.Visibility=input.Text.Length==0?Visibility.Visible:Visibility.Collapsed;
                clear.Visibility=input.Text.Length==0?Visibility.Collapsed:Visibility.Visible;
                DrawPlanList(results,count,input,switchTo);
            };
            switchTo=filter=>{
                if(filter==listFilter)return;
                listFilter=filter;listOffset=0;
                drawTabs();search();
            };
            input.TextChanged+=(s,e)=>{
                if(input!=listSearch)return;
                listQuery=input.Text;listOffset=0;search();
            };
            drawTabs();search();
        }
        void DrawPlanList(Canvas host,TextBlock count,TextBox input,Action<ListFilter> switchTo){
            host.Children.Clear();
            string term=listQuery.Trim();
            var items=FilterPlans(term);
            count.Text=(term.Length==0?"共 ":"找到 ")+items.Count+" 项";
            if(items.Count==0){
                if(icons[2]==null)icons[2]=art.Badge(2);
                Pixel(host,icons[2],125,94,36,36);
                var none=new[]{"暂时没有待办计划","暂时没有定时计划","这里收纳没设时间的计划","还没有已完成的计划"};
                string message=term.Length>0?"当前分类没有匹配的计划":none[(int)listFilter];
                Label(host,message,0,140,286,24,14,Ink,true,TextAlignment.Center);
                if(term.Length>0){
                    // A search can narrow a category to zero while another category contains a match.
                    var match=state.Items.FirstOrDefault(i=>!i.Done&&MatchesPlan(i,term))
                        ??state.Items.FirstOrDefault(i=>i.Done&&MatchesPlan(i,term));
                    if(match!=null){
                        var target=match.Done?ListFilter.Finished:ListFilter.Pending;
                        Word(host,61,176,164,33,match.Done?"在已完成中查看":"在全部待办中查看",()=>switchTo(target),Accent,Pale,12.5);
                        return;
                    }
                }
                string tip=term.Length>0?"换个关键词或切换上方分类":
                    showCompleted?"完成的计划会收在这里":"在四象限点 + 添加计划";
                Label(host,tip,0,166,286,22,12,Muted,false,TextAlignment.Center);
                return;
            }
            const int pitch=55;
            var viewport=Area(host,0,0,host.Width,host.Height);
            var list=new Canvas{Width=286,Height=items.Count*pitch};
            listOffset=Limit(listOffset,0,Math.Max(0,list.Height-host.Height));
            var visible=new Dictionary<int,Canvas>();
            // Only render the current viewport and a spare row on each side, even after years of daily repeats.
            Action<double> paint=offset=>{
                if(input!=listSearch||viewport.Parent!=host)return;
                listOffset=offset;
                int first=Math.Max(0,(int)(offset/pitch)-1);
                int end=Math.Min(items.Count,(int)Math.Ceiling((offset+host.Height)/pitch)+1);
                foreach(var k in visible.Keys.Where(i=>i<first||i>=end).ToArray()){
                    list.Children.Remove(visible[k]);visible.Remove(k);
                }
                for(int i=first;i<end;i++){
                    if(visible.ContainsKey(i))continue;
                    Entry item=items[i];
                    string detail=MatchingStep(item,term);
                    var row=visible[i]=Area(list,0,i*pitch,280,pitch);
                    var content=Area(row,0,3,280,pitch-6);
                    if(item.Done)CompletedRow(content,item,detail);
                    else ActivePlanRow(content,item,detail);
                    if(i+1<items.Count)RectAt(row,31,pitch-1,245,1,Edge);
                }
            };
            Scroll(viewport,list,0,0,host.Width,host.Height,listOffset,paint);
            paint(listOffset);
        }

        void ActivePlanRow(Canvas row,Entry item,string match){
            Check(row,0,10,item);
            bool timed=item.Timed;
            var now=Now;
            var due=item.Due;
            int days=(due.Date-now.Date).Days;
            bool late=item.Ring(now);
            int tone=late?ZoneInk(0):timed?Accent:ZoneInk(item.Zone);
            string tip=item.Text+" · 编辑计划";
            if(match!=null)tip+="\n"+match;
            var slot=Hit(row,31,2,75,45,timed?"在日历查看 "+due.ToString("yyyy年M月d日"):tip,()=>{
                if(!timed){Edit(item,item.Zone);return;}
                state.Tab=0;SelectDate(item.Due.Date);Save();
            },!timed?ZoneBg(item.Zone):late?ZoneBg(0):Pale,9);
            var stamp=(Canvas)slot.Content;
            if(timed){
                string date=due.ToString(due.Year==now.Year?"M月d日":"yyyy-MM-dd");
                Label(stamp,due.ToString("HH:mm"),0,1,75,23,14.5,tone,true,TextAlignment.Center);
                Label(stamp,date,0,23,75,19,11.5,late?tone:Ink,false,TextAlignment.Center);
            }else{
                Label(stamp,item.Zone<2?"重要":"不重要",0,2,75,22,13,tone,true,TextAlignment.Center);
                Label(stamp,item.Zone%2==0?"紧急":"不紧急",0,23,75,19,11.5,tone,false,TextAlignment.Center);
            }
            var edit=Hit(row,109,0,171,row.Height,tip,()=>Edit(item,item.Zone));
            var body=(Canvas)edit.Content;
            string when=!timed?"":late?(due<Time.Minute(now)?"已过期":"时间到了"):
                days==0?"今天":days==1?"明天":days+" 天后";
            string subtitle=timed?when+" · "+(item.Repeat>0?Entry.Rules[item.Repeat]:"周"+week[(int)due.DayOfWeek]):"不设时间";
            if(item.HasSteps)subtitle+=" · "+item.StepSummary;
            Label(body,item.Text,5,2,143,23,13,Ink,true);
            Label(body,match??subtitle,5,25,145,20,11.5,match!=null?Accent:timed&&days<=1?tone:Muted,late);
            Glyph(body,"edit",151,17,15,Muted);
        }
    }
}
