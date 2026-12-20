using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Shiguang
{
    [DataContract] class PlanStep {
        [DataMember] public string Text;
        [DataMember] public bool Done;
        public PlanStep Clone(){return new PlanStep{Text=Text,Done=Done};}
    }
    partial class Entry {
        [DataMember(EmitDefaultValue=false)] public List<PlanStep> Steps;
        public bool HasSteps {get{return Steps!=null&&Steps.Count>0;}}
        public int StepsDone {get{return HasSteps?Steps.Count(s=>s.Done):0;}}
        public string StepSummary {get{return HasSteps?StepsDone+"/"+Steps.Count:"";}}
        public List<PlanStep> CopySteps(){return HasSteps?Steps.Select(s=>s.Clone()).ToList():new List<PlanStep>();}
        public void SetSteps(bool done){if(HasSteps)foreach(var step in Steps)step.Done=done;}
    }
    partial class Widget
    {
        class StepDraft {
            internal List<PlanStep> Items;
            internal Canvas Layer, Rows;
            internal TextBox Input;
            internal Border Progress;
            internal TextBlock Summary;
            internal ScrollViewer List;
            internal bool Direct;
        }
        StepDraft stepDraft;
        void UpdateStepTitle(){
            var steps=editor.Steps;
            editor.StepCaption.Text=steps.Count==0?"添加子任务":"子任务 "+steps.Count(s=>s.Done)+"/"+steps.Count;
        }
        void OpenSteps(bool direct){
            var ed=editor;
            if(ed==null||stepDraft!=null)return;
            ed.Card.Visibility=Visibility.Hidden;
            var d=stepDraft=new StepDraft{Direct=direct,Items=ed.Steps.Select(s=>s.Clone()).ToList()};
            var c=d.Layer=Area(ed.Layer,18,51,316,424);
            KeyboardNavigation.SetTabNavigation(c,KeyboardNavigationMode.Cycle);
            RectAt(c,0,0,316,424,Paper,17).Effect=Shadow(17,4,.22);
            Label(c,"子任务",17,9,100,31,16,Ink,true);
            d.Summary=Label(c,"",121,9,139,31,12,Accent,true,TextAlignment.Right);
            IconButton(c,271,10,30,30,"close",Muted,"取消更改",()=>CloseSteps(false));
            string title=ed.Body.Text.Trim();
            Label(c,title.Length>0?title:"把计划拆成几步",17,44,282,24,13,Muted,true);
            RectAt(c,17,73,282,5,Edge,3);
            d.Progress=RectAt(c,17,73,0,5,Accent,3);
            d.Input=Input(c,17,92,235,36,"","输入步骤，可粘贴多行",90);
            d.Input.TextWrapping=TextWrapping.NoWrap;
            d.Input.PreviewKeyDown+=(s,e)=>{
                if(e.Key==Key.Enter){e.Handled=true;AppendSteps(d.Input.Text);}
            };
            DataObject.AddPastingHandler(d.Input,(s,e)=>{
                string pasted=e.DataObject.GetData(DataFormats.UnicodeText) as string;
                if(pasted==null||pasted.IndexOfAny(new[]{'\r','\n'})<0)return;
                e.CancelCommand();
                AppendSteps(d.Input.Text.Remove(d.Input.SelectionStart,d.Input.SelectionLength).Insert(d.Input.SelectionStart,pasted));
            });
            IconButton(c,261,92,38,36,"plus",White,"添加一步",()=>AppendSteps(d.Input.Text),Accent,10,18);
            d.Rows=Area(c,15,139,288,207);
            if(direct){
                Word(c,17,369,63,38,"取消",()=>CloseSteps(false),Muted,Edge,12);
                Word(c,87,369,97,38,"完成整项",()=>CloseSteps(true,true),Accent,Pale,13);
                Word(c,191,369,108,38,"保存进度",()=>CloseSteps(true),White,Accent,13);
            }else{
                Word(c,17,369,113,38,"取消",()=>CloseSteps(false),Muted,Edge);
                Word(c,137,369,162,38,"确定并返回计划",()=>CloseSteps(true),White,Accent);
            }
            DrawSteps();
            if(!direct)StepInputFocus(d);
        }
        void StepInputFocus(StepDraft d){
            if(!InTest)Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{
                if(stepDraft==d)d.Input.Focus();
            }));
        }
        void AppendSteps(string value){
            var d=stepDraft;
            foreach(string part in value.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries)){
                string t=part.Trim();
                if(t.Length>0)d.Items.Add(new PlanStep{Text=t});
            }
            d.Input.Clear();
            DrawSteps(double.PositiveInfinity);
            StepInputFocus(d);
        }
        void UpdateProgress(StepDraft d){
            int done=d.Items.Count(i=>i.Done),count=d.Items.Count;
            d.Progress.Width=count>0?282.0*done/count:0;
            d.Summary.Text=count>0?done+" / "+count+" 已完成":"";
        }
        void DrawSteps(double offset=0){
            var d=stepDraft;
            d.Rows.Children.Clear();
            UpdateProgress(d);
            if(d.Items.Count==0){
                Glyph(d.Rows,"done",128,57,32,Accent);
                Label(d.Rows,"每行一个步骤，按回车添加",0,94,d.Rows.Width,29,12.5,Muted,true,TextAlignment.Center);
                Label(d.Rows,"重复计划每次都会重新开始",0,121,d.Rows.Width,21,11.5,Muted,false,TextAlignment.Center);
                return;
            }
            var list=new Canvas{Width=281,Height=d.Items.Count*41};
            for(int i=0;i<d.Items.Count;i++){
                PlanStep step=d.Items[i];int y=i*41;
                var row=Area(list,0,y,281,40);
                Canvas mark=null;
                var box=Input(row,31,3,218,34,step.Text,"空白步骤不保存",Math.Max(90,step.Text.Length));
                box.TextWrapping=TextWrapping.NoWrap;
                box.FontSize=12.5;
                box.TextChanged+=(s,e)=>step.Text=box.Text;
                box.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;StepInputFocus(d);}};
                Action update=()=>{
                    mark.Children.RemoveRange(2,mark.Children.Count-2);
                    RectAt(mark,6,11,17,17,step.Done?Accent:Clear,6,255,step.Done?Accent:Muted);
                    if(step.Done)Glyph(mark,"check",7,12,15,White,2.2);
                    box.TextDecorations=step.Done?TextDecorations.Strikethrough:null;
                    box.Foreground=B(step.Done?Muted:Ink);
                    UpdateProgress(d);
                };
                mark=(Canvas)Hit(row,0,0,29,40,"切换步骤状态",()=>{step.Done=!step.Done;update();}).Content;
                update();
                IconButton(row,251,4,29,32,"close",Muted,"移除步骤",()=>{
                    double y0=d.List.VerticalOffset;d.Items.Remove(step);DrawSteps(y0);
                },Clear,9,13);
            }
            Scroll(d.Rows,list,0,0,288,207,Math.Min(offset,Math.Max(0,list.Height-207)));
            d.List=(ScrollViewer)d.Rows.Children[0];
        }
        void CloseSteps(bool save,bool finish=false){
            var d=stepDraft;var ed=editor;
            if(d==null||ed==null)return;
            if(save){
                if(!string.IsNullOrWhiteSpace(d.Input.Text))d.Items.Add(new PlanStep{Text=d.Input.Text});
                foreach(var step in d.Items)step.Text=step.Text.Trim();
                d.Items.RemoveAll(i=>i.Text.Length==0);
                ed.Steps=d.Items;
            }
            stepDraft=null;
            ed.Layer.Children.Remove(d.Layer);
            if(d.Direct){
                var item=ed.Item;editor=null;
                if(!save){Build();return;}
                item.Steps=d.Items.Count>0?d.Items:null;
                if(finish){state.Complete(item,Now);Arrange(item.Zone,item.Done?null:item);}
                Commit();return;
            }
            ed.Card.Visibility=Visibility.Visible;
            UpdateStepTitle();
            if(!InTest)ed.Body.Focus();
        }
    }
}
