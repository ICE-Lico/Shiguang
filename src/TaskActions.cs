using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Shiguang
{
    partial class Widget
    {
        Entry actionItem;
        int durationDraft;
        static string OneLine(string title){return (title??"").Replace('\n',' ').Replace('\r',' ').Trim();}
        void OpenActions(Entry item){
            if(item.Done||!state.Items.Contains(item))return;
            actionItem=item;Panel("actions");
        }
        void PinTask(Entry item){
            state.CurrentId=item?.Id;
            panel="";Commit();
        }
        void TaskActions(){
            var item=actionItem;
            bool skip=CanSkip(item);
            var c=Sheet(OneLine(item.Text),skip?385:339);
            var pinned=item==state.Current;
            Action<int,string,string,Action,int> row=(y,icon,label,click,color)=>{
                var b=Hit(c,13,y,290,41,label,click,y==52?Pale:Clear,11);
                var a=(Canvas)b.Content;
                Glyph(a,icon,12,11,18,color);
                Label(a,label,43,0,233,41,13.5,color,true);
            };
            if(state.Timer.InProgress){
                row(52,"clock",L("查看进行中的计时","View running timer"),()=>{
                    state.Mini=false;state.Tab=2;panel="";Commit();
                },Accent);
            }else row(52,"clock",L("为这件事专注","Focus on this task"),()=>OpenDuration(item),Accent);
            row(98,"pin",pinned?L("取消当前任务","Unpin task"):L("设为当前任务","Pin as current task"),()=>PinTask(pinned?null:item),Ink);
            row(144,"edit",L("编辑计划","Edit task"),()=>{Panel("");Edit(item,item.Zone);},Ink);
            row(190,"copy",L("复制计划","Duplicate task"),()=>{
                Panel("");Edit(null,item.Zone);
                editor.Body.Text=item.Text;
                if(item.Estimate>0)editor.Estimate.Text=item.Estimate.ToString();
                editor.Steps=item.CopySteps();
                foreach(var step in editor.Steps)step.Done=false;
                UpdateStepTitle();
            },Ink);
            bool onTop=state.OnTop(item,Now);
            row(236,"star",onTop?L("移出今日重点","Remove from today"):L("加入今日重点","Add to today’s top 3"),()=>ToggleTop(item),Accent);
            if(skip)row(282,"repeat",L("跳过本次","Skip this time"),()=>{panel="";SkipOnce(item);},Muted);
            RectAt(c,23,skip?328:282,270,1,Edge);
            row(skip?333:287,"trash",L("删除计划","Delete task"),()=>{Panel("");Edit(item,item.Zone);DeleteConfirm();},0xb8463b);
        }

        void OpenDuration(Entry item,int suggested=0){
            if(state.Timer.InProgress)return;
            actionItem=item;
            durationDraft=suggested>=1&&suggested<=180?suggested:state.Timer.LastFocus;
            Panel("duration");
        }
        void DurationSheet(){
            var c=Sheet(L("专注时长","Focus duration"),267);
            Word(c,162,11,99,28,L("正计时","Stopwatch"),()=>StartWatch(actionItem),Accent,Pale,12,9);
            Label(c,actionItem==null?L("自由专注","Unlinked session"):OneLine(actionItem.Text),18,46,281,25,13,Muted,true);
            var input=Input(c,97,124,84,45,durationDraft.ToString(),L("专注分钟数","Focus minutes"),3,true);
            Label(c,L("分钟","min"),192,124,72,45,14,Ink,true);
            var note=Label(c,L("可输入 1～180 分钟","Enter 1–180 minutes"),16,173,284,24,12,Muted,false,TextAlignment.Center);
            int x=16;
            foreach(int n in new[]{15,25,45}){
                Word(c,x,78,90,34,n+L(" 分钟"," min"),()=>{input.Text=n.ToString();input.Focus();input.SelectAll();},Accent,Pale,13);
                x+=97;
            }
            Action start=()=>{
                int minutes;
                if(!int.TryParse(input.Text,out minutes)||minutes<1||minutes>180){
                    note.Foreground=B(0xb8463b);input.Focus();input.SelectAll();return;
                }
                if(state.Timer.InProgress)return;
                BeginTimer(minutes,true,actionItem);
            };
            input.TextChanged+=(s,e)=>{int.TryParse(input.Text,out durationDraft);note.Foreground=B(Muted);};
            input.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;start();}};
            Word(c,16,207,284,42,L("开始专注","Start focus"),start,White,Accent,14,12);
            if(!InTest)input.Loaded+=(s,e)=>{input.Focus();input.SelectAll();};
        }

        void Distribution(){
            var c=Sheet(L("专注分布","Focus by task"),415,false,()=>Panel("weekly"));
            DateTime start=reviewMonday??Monday(Now),end=start.AddDays(7);
            var groups=state.Timer.Harvests.Where(h=>h.At>=start&&h.At<end)
                .GroupBy(h=>h.TaskId??"")
                .Select(g=>new{Name=g.OrderByDescending(h=>h.LocalTicks).First().TaskName,
                    Minutes=g.Sum(h=>h.Minutes),Rounds=g.Sum(h=>h.Count)})
                .OrderByDescending(g=>g.Minutes).ToList();
            int total=groups.Sum(g=>g.Minutes);
            Label(c,WeekRange(start),18,44,280,24,13,Muted,true);
            if(total==0)Label(c,L("这一周还没有收获番茄","No tomatoes harvested this week"),10,167,296,43,13,Muted,true,TextAlignment.Center);
            var list=new Canvas{Width=276,Height=groups.Count*58};
            int y=0;
            foreach(var g in groups){
                string name=string.IsNullOrEmpty(g.Name)?L("未关联计划","Unlinked sessions"):OneLine(g.Name);
                var row=Area(list,0,y,276,55);
                row.Background=System.Windows.Media.Brushes.Transparent;
                row.ToolTip=name+"  ·  "+g.Rounds+L(" 轮",g.Rounds==1?" round":" rounds");
                Label(row,name,0,2,189,30,13,Ink,true);
                Label(row,g.Minutes+L(" 分钟"," min"),189,2,86,30,13,Accent,true,TextAlignment.Right);
                RectAt(row,0,37,275,6,Edge,3);
                RectAt(row,0,37,Math.Max(3,275.0*g.Minutes/total),6,Accent,3);
                y+=58;
            }
            Scroll(c,list,18,81,284,265);
            Word(c,16,362,284,36,L("返回每周复盘","Back to weekly review"),()=>Panel("weekly"),Accent,Pale);
        }
    }
}
