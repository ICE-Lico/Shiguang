using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Shiguang
{
    partial class State
    {
        // The shortlist references the real cards. It is local like the current pin.
        [DataMember(EmitDefaultValue=false)] long topDate;
        [DataMember(EmitDefaultValue=false)] List<string> top;
        [DataMember(EmitDefaultValue=false)] Dictionary<string,string> topCompleted;
        public List<Entry> TodayTop(DateTime now){
            if(topDate!=now.Date.Ticks){
                top=null;topCompleted=null;topDate=now.Date.Ticks;
            }
            if(top==null)return new List<Entry>();
            return top.Select(id=>Items.FirstOrDefault(i=>i.Id==id&&!i.History)).Where(i=>i!=null).Distinct().Take(3).ToList();
        }
        public bool OnTop(Entry e,DateTime now){return topDate==now.Date.Ticks&&top!=null&&top.Contains(e.Id);}
        public void RemoveTop(Entry e){top?.Remove(e.Id);topCompleted?.Remove(e.Id);}
        public void MarkTopDone(Entry item,string occurrence,DateTime now){
            if(!OnTop(item,now))return;
            if(topCompleted==null)topCompleted=new Dictionary<string,string>();
            topCompleted[item.Id]=occurrence;
        }
        public bool TopDone(Entry item){return item.Done||(topCompleted!=null&&topCompleted.ContainsKey(item.Id));}
        public Entry TopRecord(Entry item){
            string id;
            if(topCompleted!=null&&topCompleted.TryGetValue(item.Id,out id))
                return Items.FirstOrDefault(i=>i.History&&i.Id==id)??item;
            return item;
        }
        public bool AddTop(Entry e,DateTime now,int replace=-1){
            var rows=TodayTop(now);
            if(e.Done||e.History||OnTop(e,now)||!Items.Contains(e))return false;
            top=rows.Select(i=>i.Id).ToList();
            if(rows.Count==3){
                if(replace<0||replace>2)return false;
                topCompleted?.Remove(top[replace]);top[replace]=e.Id;
            }else top.Add(e.Id);
            return true;
        }
        public void ShiftTop(Entry e,int shift){
            if(top==null)return;
            top.RemoveAll(id=>!Items.Any(i=>i.Id==id&&!i.History));
            int n=top.IndexOf(e.Id),to=n+shift;
            if(n<0||to<0||to>=top.Count)return;
            top[n]=top[to];top[to]=e.Id;
        }
    }
    partial class Widget
    {
        void ToggleTop(Entry item){
            if(state.OnTop(item,Now))state.RemoveTop(item);
            else if(!state.AddTop(item,Now)){Panel("replaceTop");return;}
            selected=Now.Date;agendaOffset=0;panel="";Commit();
        }
        void ReplaceTop(){
            var c=Sheet(L("今日重点已满","Today’s top 3 are full"),247);
            Label(c,L("选一件替换，原计划仍留在四象限","Choose one to replace. All tasks stay on the board."),17,46,287,32,En?11:12,Muted);
            int n=0;
            foreach(var item in state.TodayTop(Now)){
                int index=n++;
                var b=Hit(c,16,85+index*48,284,41,item.Text,()=>{
                    state.AddTop(actionItem,Now,index);selected=Now.Date;agendaOffset=0;panel="";Commit();
                },Pale,10);
                Label((Canvas)b.Content,(index+1)+"   "+OneLine(item.Text),12,0,256,41,13,Ink,true);
            }
        }
        void TopAgenda(Canvas body,List<Entry> top){
            // When a recurring task rolls forward, today's completed record
            // has a different ID. Show that occurrence only once, in its original slot.
            var events=state.On(Now).ToList();
            var priorityRecords=top.ToDictionary(i=>i,state.TopRecord);
            var scheduled=events.Where(i=>priorityRecords.Values.All(t=>t.Id!=i.Id)).ToList();
            int complete=top.Count(state.TopDone);
            int y=205;
            Glyph(body,"star",17,y+6,16,Accent);
            Label(body,L("今日重点","Today’s top 3")+"   "+complete+"/"+top.Count,41,y,169,28,13,Ink,true);
            if(complete==3){
                var flower=Area(body,En?174:146,y+6,16,16);
                string[] rows={"  pp  "," pp pp","ppyypp"," pp pp","  pp  "," g g  ","  gg  "};
                for(int j=0;j<rows.Length;j++)for(int k=0;k<rows[j].Length;k++){
                    char ch=rows[j][k];
                    if(ch!=' ')RectAt(flower,k*2,j*2,2,2,ch=='p'?0xe37c9c:ch=='y'?0xffc555:0x378858);
                }
            }
            Label(body,L("定时计划 ","Scheduled  ")+events.Count,208,y,125,28,12,Muted,true,TextAlignment.Right);
            var list=new Canvas{Width=315,Height=top.Count*26+scheduled.Count*29+4};
            int rowY=0;
            foreach(var item in top){
                var row=Area(list,0,rowY,315,25);rowY+=26;
                var done=state.TopDone(item);
                RectAt(row,0,0,315,24,Pale,7);
                if(!item.Done&&done)Glyph(row,"done",6,4,16,Accent);
                else Check(row,-1,-2,item);
                var record=priorityRecords[item];
                string time=record.Timed&&record.Due.Date==Now.Date?record.Due.ToString("HH:mm")+"   ":"";
                var title=Hit(row,29,0,201,25,record.Text,()=>Edit(item,item.Zone));
                var label=Label((Canvas)title.Content,time+OneLine(record.Text),0,0,197,25,12.5,done?Muted:Ink,true);
                if(done)label.TextDecorations=TextDecorations.Strikethrough;
                if(item!=top.First())IconButton(row,232,0,26,24,"up",Muted,L("上移","Move up"),()=>{state.ShiftTop(item,-1);Commit();},Clear,6,13);
                if(item!=top.Last())IconButton(row,260,0,26,24,"down",Muted,L("下移","Move down"),()=>{state.ShiftTop(item,1);Commit();},Clear,6,13);
                IconButton(row,288,0,26,24,"close",Muted,L("移出今日重点","Remove from today"),()=>ToggleTop(item),Clear,6,13);
            }
            rowY+=4;
            foreach(var item in scheduled){
                var row=Area(list,0,rowY,315,29);rowY+=29;
                row.ToolTip=item.Text;row.Background=Brushes.Transparent;
                Glyph(row,item.Done?"done":"clock",5,7,15,item.Done?Muted:Accent);
                Label(row,item.Due.ToString("HH:mm"),29,0,47,29,12.5,Muted,true);
                var label=Label(row,OneLine(item.Text),80,0,233,29,12.5,item.Done?Muted:Ink);
                if(item.Done)label.TextDecorations=TextDecorations.Strikethrough;
            }
            Scroll(body,list,17,233,320,114,agendaOffset,v=>agendaOffset=v);
        }
    }
}
