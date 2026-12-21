using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Shiguang
{
    partial class Widget
    {
        TransferPlan transfer;
        string sharedFile;
        int clashIndex;
        bool transferApplied,transferCopied,localExport;

        void OpenTransfer(){
            transfer=null;sharedFile=null;transferApplied=transferCopied=localExport=false;clashIndex=0;
            Panel("transfer");
        }
        void TransferPanel(){
            var c=Sheet(L("微信与备份","Share & backup"),410,false,()=>{
                transfer=null;sharedFile=null;Panel("settings");
            });
            if(transfer!=null){MergePanel(c);return;}
            RectAt(c,16,52,284,75,Pale,13);
            if(basketBadge==null)basketBadge=art.BasketBadge();
            Pixel(c,basketBadge,29,68,42,42);
            int count=state.Items.Count,fruits=state.Timer.Harvests.Sum(h=>h.Count);
            Label(c,count+L(" 条计划",count==1?" task":" tasks")+"  ·  "+fruits+L(" 颗番茄",fruits==1?" tomato":" tomatoes"),
                81,62,212,28,14,Ink,true);
            Label(c,L("含已完成计划、子任务和 "+state.Days.Count+" 个重要日子","Incl. subtasks & "+state.Days.Count+" important dates"),81,90,214,25,11.5,Muted);
            if(sharedFile==null){
                Label(c,L("通过微信发送","Send via WeChat"),18,141,280,29,14,Ink,true);
                Label(c,L("JSON 明文含计划原文，请只发给可信的人。","Plain text. Share only with people you trust."),18,172,284,22,11.8,Muted);
                Label(c,L("复制文件后，在文件传输助手粘贴并发送。","Paste in File Transfer Assistant and send."),18,194,284,22,12,Muted);
                Word(c,16,226,284,38,L("复制文件并打开微信文件传输助手","Copy file & open WeChat File Transfer"),()=>ExportTransfer(true),White,0x198354,13,11);
            }else{
                Label(c,localExport?L("已保存到本机","Saved locally"):transferCopied?L("已复制文件，尚未发送","File copied · not sent"):L("已导出，未能复制","Saved but could not copy"),18,141,280,29,14,Ink,true);
                Label(c,System.IO.Path.GetFileName(sharedFile),18,172,284,22,12,Muted);
                Label(c,localExport?L("含计划原文，请妥善保管。","Keep this plain-text backup private."):L("可粘贴到微信，或从文件夹拖入会话。","Paste or drag the file into a trusted chat."),18,194,284,22,12,Muted);
                Word(c,16,226,136,38,transferCopied?L("再次复制","Copy again"):L("复制文件","Copy file"),CopyTransfer,White,Accent,13,11);
                Word(c,160,226,140,38,L("查看文件","Show file"),ShowTransferFile,Accent,Pale,13,11);
            }
            RectAt(c,16,284,284,1,Edge);
            Label(c,L("本地 JSON 备份","Local JSON backup"),18,294,280,28,14,Ink,true);
            Label(c,L("先预览差异，不覆盖本机设置或正在进行的专注。","Preview changes. Settings and timer stay local."),18,321,285,23,11.6,Muted);
            Word(c,16,354,136,38,L("仅导出","Export only"),()=>ExportTransfer(false),Accent,Pale,13,11);
            Word(c,160,354,140,38,L("导入备份","Import backup"),ReadTransfer,Accent,Pale,13,11);
        }
        string TransferFolder {get{return System.IO.Path.Combine(store.Folder,"Backups");}}
        void ExportTransfer(bool share){
            if(InTest)return;
            try{
                Directory.CreateDirectory(TransferFolder);
                var file=System.IO.Path.Combine(TransferFolder,"Shiguang-"+Now.ToString("yyyyMMdd-HHmmss-fff")+".json");
                var snapshot=state.DataCopy();
                store.Save(state);
                snapshot.Write(file);
                sharedFile=file;localExport=!share;transferCopied=false;
            }catch(Exception){
                MessageBox.Show(this,L("导出失败，请检查存储空间和文件夹权限。","Could not export. Check disk space and folder permissions."),Title);
                return;
            }
            if(!share){Build();return;}
            CopyTransfer();
            // Only open the official helper. The user chooses the recipient
            // and confirms the transfer. No personal data is passed to the URL.
            try{Process.Start(new ProcessStartInfo("https://filehelper.weixin.qq.com/"){UseShellExecute=true});}
            catch(Exception){MessageBox.Show(this,L("无法打开网页，请在微信中手动发送。","Could not open the web page. Send the file from WeChat instead."),Title);}
        }
        void CopyTransfer(){
            if(InTest)return;
            localExport=false;
            try{
                if(!File.Exists(sharedFile))throw new FileNotFoundException();
                Clipboard.SetFileDropList(new StringCollection{sharedFile});transferCopied=true;
            }catch(Exception){transferCopied=false;}
            Build();
        }
        void ShowTransferFile(){
            if(InTest)return;
            string explorer=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe");
            try{Process.Start(explorer,"/select,\""+sharedFile+"\"");}
            catch(Exception){MessageBox.Show(this,sharedFile,Title);}
        }
        void ReadTransfer(){
            if(InTest)return;
            var dialog=new OpenFileDialog{Title=L("打开拾光备份","Open a Shiguang backup"),Filter=L("拾光备份 (*.json)|*.json","Shiguang backup (*.json)|*.json")};
            try{
                if(dialog.ShowDialog(this)!=true||panel!="transfer")return;
                transfer=state.PreviewImport(TransferData.Read(dialog.FileName));
                transferApplied=false;clashIndex=0;Build();
            }catch(Exception){
                transfer=null;
                MessageBox.Show(this,L("请选用拾光导出的完整 JSON 备份。无法读取此文件，未合并任何内容。","Choose an intact Shiguang JSON export. The file could not be read and no changes were applied."),Title);
            }
        }
        void MergePanel(Canvas c){
            var t=transfer;
            if(transferApplied){
                Label(c,L("合并完成","Merged"),20,89,276,36,18,Accent,true,TextAlignment.Center);
                Label(c,L("本机设置与正在进行的专注保持不变。","Your settings and timer were preserved."),15,146,286,25,12,Muted,false,TextAlignment.Center);
                Label(c,L("已在 Backups 文件夹保留合并前的备份。","A pre-merge copy is in the Backups folder."),15,171,286,25,12,Muted,false,TextAlignment.Center);
                Word(c,16,294,284,38,L("撤销这次合并","Undo this merge"),()=>CommitTransfer(true),Muted,Edge,13);
                Word(c,16,346,284,38,L("完成","Done"),()=>{transfer=null;Panel("");},White,Accent,13);
                return;
            }
            Label(c,L("导入预览","Preview"),18,51,153,25,14,Ink,true);
            Label(c,L("新增番茄 ","New tomatoes  ")+t.Fruits+(t.PartialMinutes>0?" +"+t.PartialMinutes+L("分","m"):""),125,51,173,25,12,Accent,true,TextAlignment.Right);
            int[] numbers={t.Added,t.Updated,t.Removed,t.Conflicts.Count};
            var labels=En?new[]{"New","Updated","Deleted","Conflicts"}:new[]{"新增","更新","删除","冲突"};
            for(int k=0;k<4;k++){
                int x=16+72*k,ink=k>=2&&numbers[k]>0?0xb04b32:Accent;
                RectAt(c,x,82,68,55,Pale,10);
                Label(c,labels[k],x,85,68,21,11.5,Muted,false,TextAlignment.Center);
                Label(c,numbers[k].ToString(),x,104,68,29,16,ink,true,TextAlignment.Center);
            }
            if(t.Conflicts.Count>0)ClashPanel(c,t);
            else{
                bool metadataOnly=t.Changed&&t.Added+t.Updated+t.Removed+t.Fruits+t.PartialMinutes==0;
                string status=metadataOnly?L("仅同步版本记录","Version history only"):t.Changed?L("可以合并","Ready to merge"):L("已是最新","Already up to date");
                Label(c,status,18,186,280,30,16,Ink,true,TextAlignment.Center);
                Label(c,L("本机已有或更新的计划 ","Already current  ")+t.Same,18,222,280,22,12.5,Muted,false,TextAlignment.Center);
            }
            Label(c,L("合并前自动备份，保留本机设置和计时。","Backs up first. Settings and timer stay local."),18,318,285,26,12,Muted,false,TextAlignment.Center);
            Word(c,16,354,102,38,L("取消","Cancel"),OpenTransfer,Muted,Edge,13,11);
            bool ready=t.Conflicts.All(v=>v.Choice!=0);
            if(!t.Changed)Word(c,126,354,174,38,L("返回","Back"),OpenTransfer,White,Accent,13,11);
            else Word(c,126,354,174,38,ready?L("确认合并","Merge"):L("下一处待处理","Next unresolved"),()=>{
                if(ready)CommitTransfer(false);
                else{clashIndex=t.Conflicts.FindIndex(v=>v.Choice==0);Build();}
            },White,Accent,13,11);
        }
        void ClashPanel(Canvas c,TransferPlan t){
            int n=t.Conflicts.Count;
            var clash=t.Conflicts[clashIndex];
            IconButton(c,16,146,34,27,"left",Accent,L("上一处","Previous"),()=>{clashIndex=(clashIndex+n-1)%n;Build();},Pale);
            Label(c,L("冲突 ","Conflict ")+(clashIndex+1)+" / "+n,50,146,216,27,12.5,Ink,true,TextAlignment.Center);
            IconButton(c,266,146,34,27,"right",Accent,L("下一处","Next"),()=>{clashIndex=(clashIndex+1)%n;Build();},Pale);
            for(int k=0;k<2;k++){
                Entry task=k==0?clash.Local:clash.Incoming;
                long utc=(k==0?t.Before:t.Source).Versions[clash.Id].Utc;
                int y=176+k*48;
                string stamp=utc==0?"":new DateTime(utc,DateTimeKind.Utc).ToLocalTime().ToString("MM/dd HH:mm");
                string name=k==0?L("本机","Local"):L("导入","Incoming");
                string title=task==null?L("已删除","Deleted"):task.Text;
                string detail=task==null?"":zones[task.Zone]+(task.Timed?"  "+task.Due.ToString("MM/dd HH:mm"):"")+
                    (task.Done?L("  已完成","  Done"):task.HasSteps?"  "+task.StepSummary:"");
                var row=Area(c,16,y,284,46);row.Background=B(Paper);
                row.ToolTip=title+"\n"+detail;
                if(task!=null){
                    if(task.Repeat>0)row.ToolTip+="  "+Rule(task);
                    if(task.Estimate>0)row.ToolTip+="\n"+L("预计 ","Estimate  ")+task.Estimate+L(" 分钟"," min");
                    if(!task.Done)row.ToolTip+="\nX "+task.X.ToString("0.#")+"   Y "+task.Y.ToString("0.#");
                }
                if(task!=null&&task.HasSteps)row.ToolTip+="\n"+string.Join("\n",task.Steps.Select(i=>(i.Done?"✓ ":"○ ")+i.Text));
                Entry other=k==0?clash.Incoming:clash.Local;
                if(task!=null&&other!=null&&task.Text==other.Text&&task.Zone==other.Zone&&task.Done==other.Done&&task.When==other.When){
                    if(task.Repeat!=other.Repeat||!Nullable.Equals(task.Cycle,other.Cycle))detail=Rule(task);
                    else if(task.Estimate!=other.Estimate)detail=task.Estimate>0?L("预计 ","Estimate  ")+task.Estimate+L(" 分钟"," min"):L("未估时","No estimate");
                    else if(task.X!=other.X||task.Y!=other.Y)detail=zones[task.Zone]+"  X "+task.X.ToString("0.#")+"  Y "+task.Y.ToString("0.#");
                    else if(task.HasSteps||other.HasSteps)detail=L("子任务 ","Subtasks  ")+task.StepSummary+L("  ·  悬停查看","  ·  Hover for details");
                }
                if(task!=null&&task.Special){
                    detail=task.DayDate.ToString("yyyy-MM-dd")+" · "+DayCount(task,Now);
                    row.ToolTip=title+"\n"+detail+(task.Annual?L(" · 每年"," · Yearly"):"")+(task.Lunar?" · "+LunarDate.Label(task.DayDate,En):"")+
                        (task.Timed?"\n"+L("提醒 ","Reminder ")+task.Due.ToString("yyyy-MM-dd HH:mm"):"");
                }
                Label(row,name,0,0,75,23,12,Accent,true);
                Label(row,OneLine(title),75,0,209,23,13,Ink,true);
                Label(row,stamp,0,22,81,20,10.5,Muted);
                Label(row,detail,83,22,201,20,11,Muted);
            }
            var actions=En?new[]{"Keep local","Use file","Keep both"}:new[]{"保留本机","采用导入","两份都留"};
            int cols=clash.Local==null||clash.Incoming==null?2:3;
            for(int j=0;j<cols;j++){
                int choice=j+1,width=288/cols;bool on=clash.Choice==choice;
                Word(c,16+j*width,280,width-4,32,actions[j],()=>{clash.Choice=choice;Build();},
                    on?White:Accent,on?Accent:Pale,12);
            }
        }
        int undoGeneration,undoFruits;
        string undoCurrent;
        void CommitTransfer(bool undo){
            var t=transfer;
            if(undo){
                state.TrackChanges();
                if(undoGeneration!=state.Changes||state.Timer.Harvests.Count!=undoFruits){
                    MessageBox.Show(this,L("合并后数据已变动，无法直接撤销。请查看合并前备份。","Data has changed since the merge. Use the pre-merge backup."),Title);
                    return;
                }
            }else if(!t.Current(state)){
                transfer=state.PreviewImport(t.Source);clashIndex=0;Build();
                MessageBox.Show(this,L("本机数据有更新，请重新预览。","Local data changed. Review the updated preview."),Title);
                return;
            }
            var prior=state.DataCopy();
            string priorCurrent=state.CurrentId;
            try{
                var target=undo?t.Before:t.Build();
                if(!undo&&!InTest){
                    Directory.CreateDirectory(TransferFolder);
                    prior.Write(System.IO.Path.Combine(TransferFolder,"BeforeMerge-"+Now.ToString("yyyyMMdd-HHmmss-fff")+".json"));
                }
                state.LoadData(target);
                if(undo)state.CurrentId=undoCurrent;
                else{
                    undoCurrent=priorCurrent;
                    if(state.Current==null)state.CurrentId=null;
                    state.Advance(Now);
                    // Resolve collisions now so drawing the matrix won't turn
                    // layout adjustments into a new edit that blocks undo.
                    for(int z=0;z<4;z++)ArrangeZone(state.Zone(z),null);
                    state.TrackChanges();
                }
                if(!InTest)store.Save(state);
            }catch(Exception){
                state.LoadData(prior);state.CurrentId=priorCurrent;
                MessageBox.Show(this,L("合并失败，本机数据已保留。请检查磁盘空间。","Merge failed. Local data was kept. Check disk space."),Title);
                OpenTransfer();return;
            }
            if(undo){OpenTransfer();return;}
            transferApplied=true;undoGeneration=state.Changes;undoFruits=state.Timer.Harvests.Count;Build();
        }
    }
}
