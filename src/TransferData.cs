using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Shiguang
{
    partial class Entry
    {
        internal Entry Snapshot(){
            var e=(Entry)MemberwiseClone();
            if(Steps!=null)e.Steps=CopySteps();
            return e;
        }
        internal bool Matches(Entry e,bool ignoreStart=false){
            if(e==null||!SameDayAs(e)||Text!=e.Text||When!=e.When||Zone!=e.Zone||Done!=e.Done||X!=e.X||Y!=e.Y||
                CompletedAt!=e.CompletedAt||History!=e.History||(!ignoreStart&&Started!=e.Started)||Repeat!=e.Repeat||
                !Nullable.Equals(Cycle,e.Cycle)||Estimate!=e.Estimate||
                (Nominal==0?When:Nominal)!=(e.Nominal==0?e.When:e.Nominal)||
                (MonthDay==0?Due.Day:MonthDay)!=(e.MonthDay==0?e.Due.Day:e.MonthDay)||
                (Steps?.Count??0)!=(e.Steps?.Count??0))return false;
            if(HasSteps)for(int i=0;i<Steps.Count;i++){
                if(Steps[i].Text!=e.Steps[i].Text||Steps[i].Done!=e.Steps[i].Done)return false;
            }
            return true;
        }
    }

    // Keep causal versions per task, including deletions. Computer clocks need
    // not agree. The timestamp is for display only, never for deciding a winner.
    [DataContract] sealed class TaskVersion
    {
        [DataMember] public Dictionary<string,long> Writers=new Dictionary<string,long>();
        [DataMember] public long Utc;
        [DataMember(EmitDefaultValue=false)] public bool Deleted;

        long Count(string key){long n;return Writers.TryGetValue(key,out n)?n:0;}
        public bool Includes(TaskVersion other){return other.Writers.All(w=>Count(w.Key)>=w.Value);}
        public TaskVersion Join(TaskVersion other,string writer,bool deleted){
            var v=new TaskVersion{Writers=new Dictionary<string,long>(Writers),Deleted=deleted,Utc=Utc};
            if(other!=null){
                foreach(var p in other.Writers)v.Writers[p.Key]=Math.Max(v.Count(p.Key),p.Value);
                v.Utc=Math.Max(Utc,other.Utc);
            }
            if(writer!=null){
                v.Writers[writer]=v.Count(writer)+1;
                v.Utc=DateTime.UtcNow.Ticks;
            }
            return v;
        }
    }

    sealed partial class FocusSession
    {
        internal void SetHarvests(List<Harvest> data){harvests=data;}
    }

    partial class State
    {
        string writer;
        [DataMember] Dictionary<string,TaskVersion> versions;
        Dictionary<string,Entry> tracked;
        internal int Changes {get;private set;}

        // The writer belongs to the local installation. Copying plans.json
        // must not cause two machines to advance the same version counter.
        static string LocalWriter(string folder){
            string id=Guid.NewGuid().ToString("N");
            try{
                Directory.CreateDirectory(folder);
                string file=Path.Combine(folder,"writer.id");
                Guid saved;
                if(File.Exists(file)&&new FileInfo(file).Length==32&&
                    Guid.TryParseExact(File.ReadAllText(file),"N",out saved)&&saved!=Guid.Empty)return saved.ToString("N");
                File.WriteAllText(file,id);
            }catch(UnauthorizedAccessException){}catch(IOException){}
            // A read-only folder must not prevent opening the app. Use a
            // separate session ID until the profile becomes writable again.
            return id;
        }
        static string StableId(string record,int n=0){
            var bytes=Encoding.UTF8.GetBytes(record+"#"+n.ToString(System.Globalization.CultureInfo.InvariantCulture));
            using(var hash=System.Security.Cryptography.SHA256.Create())
                return new Guid(hash.ComputeHash(bytes).Take(16).ToArray()).ToString("N");
        }
        // The nominal slot is shared across devices even when one snoozed.
        string RecordOccurrence(Entry item,DateTime now){
            long slot=item.Nominal>0?item.Nominal:item.When;
            bool onFinish=item.Cycle?.After==true;
            var culture=System.Globalization.CultureInfo.InvariantCulture;
            string index=onFinish?":"+item.Cycle.Value.Sequence.ToString(culture):"";
            string id=StableId("repeat:"+item.Id+":"+slot.ToString(culture)+index);
            if(Items.Any(e=>e.Id==id))return id;
            Items.Add(new Entry{Id=id,Text=item.Text,Zone=item.Zone,Due=onFinish?Time.Minute(now):item.Due,Nominal=slot,Repeat=item.Repeat,Cycle=item.Cycle,
                Done=true,History=true,CompletedAt=now.Ticks,Steps=item.CopySteps()});
            return id;
        }
        static string UniqueId<T>(string id,HashSet<string> seen,T record){
            if(!string.IsNullOrEmpty(id)&&seen.Add(id))return id;
            // Include subtasks and coordinates as well as title and time.
            // Only pre-1.6 data or a duplicate ID needs this extra work.
            using(var stream=new MemoryStream()){
                new DataContractJsonSerializer(typeof(T)).WriteObject(stream,record);
                string s=Encoding.UTF8.GetString(stream.GetBuffer(),0,(int)stream.Length);
                int i=0;
                do{id=StableId(s,i++);}while(!seen.Add(id));
            }
            return id;
        }
        public void InitTracking(string profileFolder=null){
            if(profileFolder!=null)writer=LocalWriter(profileFolder);
            if(string.IsNullOrEmpty(writer))writer=Guid.NewGuid().ToString("N");
            if(versions==null)versions=new Dictionary<string,TaskVersion>();
            var seen=new HashSet<string>();
            tracked=new Dictionary<string,Entry>();
            foreach(var task in Records){
                task.Id=UniqueId(task.Id,seen,task);
                if(!versions.ContainsKey(task.Id)){
                    var initial=new TaskVersion();
                    initial.Writers[task.Id]=1;
                    versions[task.Id]=initial;
                }
                tracked[task.Id]=task.Snapshot();
            }
            seen.Clear();
            foreach(var h in Timer.Harvests)
                h.Id=UniqueId(h.Id,seen,h);
            Changes++;
        }
        public void TrackChanges(){
            if(tracked==null){InitTracking();return;}
            var live=new HashSet<string>();
            foreach(var task in Records){
                if(string.IsNullOrEmpty(task.Id)||!live.Add(task.Id)){
                    task.Id=Guid.NewGuid().ToString("N");live.Add(task.Id);
                }
                Entry old;
                if(tracked.TryGetValue(task.Id,out old)&&old.Matches(task))continue;
                TaskVersion v;
                if(!versions.TryGetValue(task.Id,out v))v=new TaskVersion();
                versions[task.Id]=v.Join(null,writer,false);
                tracked[task.Id]=task.Snapshot();Changes++;
            }
            foreach(string id in tracked.Keys.Where(id=>!live.Contains(id)).ToList()){
                versions[id]=versions[id].Join(null,writer,true);
                tracked.Remove(id);Changes++;
            }
        }
        public TransferData DataCopy(){
            TrackChanges();
            return new TransferData{
                Items=Records.Select(e=>e.Snapshot()).ToList(),
                Versions=new Dictionary<string,TaskVersion>(versions),
                Harvests=Timer.Harvests.ToList()
            };
        }
        public TransferPlan PreviewImport(TransferData other){
            return new TransferPlan(this,DataCopy(),other,writer);
        }
        public void LoadData(TransferData packet){
            Items=packet.Items.Where(i=>!i.Special).ToList();Days=packet.Items.Where(i=>i.Special).ToList();versions=packet.Versions;
            Timer.SetHarvests(packet.Harvests);
            InitTracking();
        }
    }

    // Portable backups deliberately exclude live timers, window coordinates,
    // hotkeys, current-task selection and machine-local preferences.
    [DataContract] sealed class TransferData
    {
        [DataMember] public string Format="Shiguang/2";
        [DataMember] public List<Entry> Items;
        [DataMember] public List<Harvest> Harvests;
        [DataMember] public Dictionary<string,TaskVersion> Versions;
        const int MaxBytes=32*1024*1024;
        static bool IdOk(string s){Guid id;return Guid.TryParseExact(s,"N",out id)&&id!=Guid.Empty&&id.ToString("N")==s;}
        static bool DateOk(long ticks){return ticks>=0&&ticks<=DateTime.MaxValue.Ticks;}
        static void Require(bool ok){if(!ok)throw new InvalidDataException();}
        public void Check(){
            Require((Format=="Shiguang/1"||Format=="Shiguang/2")&&Items!=null&&Harvests!=null&&Versions!=null);
            var live=new HashSet<string>();
            foreach(var i in Items){
                Require(i!=null&&IdOk(i.Id)&&live.Add(i.Id)&&!string.IsNullOrWhiteSpace(i.Text)&&i.Text.Length<=4096);
                Require(i.Zone>=0&&i.Zone<=3&&Math.Abs(i.X)<10000000&&Math.Abs(i.Y)<10000000&&i.Estimate>=0&&i.Estimate<=1440);
                Require(DateOk(i.When)&&DateOk(i.CompletedAt)&&DateOk(i.CreatedAt)&&DateOk(i.Nominal)&&DateOk(i.Started)&&
                    i.ValidRepeat()&&i.MonthDay>=0&&i.MonthDay<=31&&
                    (!i.History||i.Done)&&(i.Repeat==0||i.Timed));
                Require(i.Steps==null||i.Steps.All(step=>step!=null&&!string.IsNullOrWhiteSpace(step.Text)&&step.Text.Length<=4096));
                Require(i.ValidDay()&&Versions.ContainsKey(i.Id));
            }
            foreach(var pair in Versions){
                var v=pair.Value;
                Require(IdOk(pair.Key)&&v!=null&&v.Deleted!=live.Contains(pair.Key)&&DateOk(v.Utc)&&
                    v.Writers!=null&&v.Writers.Count>0&&v.Writers.All(x=>IdOk(x.Key)&&x.Value>0&&x.Value<long.MaxValue/2));
            }
            var ids=new HashSet<string>();
            foreach(var h in Harvests){
                Require(h!=null&&IdOk(h.Id)&&ids.Add(h.Id)&&h.LocalTicks>0&&DateOk(h.LocalTicks)&&
                    (!h.Partial||h.LegacyRounds==0&&h.Minutes<25)&&
                    h.LegacyRounds>=0&&h.LegacyRounds<=10000&&h.Minutes>=1&&h.Minutes<=(h.LegacyRounds==0?180:180000)&&
                    (h.TaskId==null||IdOk(h.TaskId))&&(h.TaskName==null||h.TaskName.Length<=4096));
            }
            Require(Harvests.Sum(h=>(long)h.Minutes)<int.MaxValue/2);
            Require(Harvests.Sum(h=>(long)h.Count)<int.MaxValue/2);
        }
        public static TransferData Read(string file){
            using(var stream=File.OpenRead(file)){
                Require(stream.Length>0&&stream.Length<=MaxBytes);
                var data=(TransferData)new DataContractJsonSerializer(typeof(TransferData)).ReadObject(stream);
                Require(data!=null);data.Check();return data;
            }
        }
        public void Write(string file){
            Check();
            string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    new DataContractJsonSerializer(typeof(TransferData)).WriteObject(stream,this);
                    Require(stream.Length<=MaxBytes);
                    stream.Flush(true);
                }
                File.Move(temp,file);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
    }

    sealed class TransferPlan
    {
        internal sealed class Clash {
            public Entry Local,Incoming;
            public string Id;
            public int Choice;
        }
        public readonly TransferData Before,Source;
        public readonly List<Clash> Conflicts=new List<Clash>();
        public int Added,Updated,Removed,Fruits,Same,PartialMinutes;
        public bool Changed;
        readonly Dictionary<string,Entry> result;
        readonly Dictionary<string,TaskVersion> versions;
        readonly List<Harvest> history;
        readonly string writer;
        readonly int generation;
        public TransferPlan(State data,TransferData local,TransferData incoming,string actor){
            Before=local;Source=incoming;writer=actor;generation=data.Changes;
            incoming.Check();
            result=local.Items.ToDictionary(e=>e.Id);
            versions=new Dictionary<string,TaskVersion>(local.Versions);
            var source=incoming.Items.ToDictionary(e=>e.Id);
            foreach(var p in incoming.Versions){
                string id=p.Key;TaskVersion v=p.Value,old;
                Entry mine,theirs;
                result.TryGetValue(id,out mine);source.TryGetValue(id,out theirs);
                if(versions.TryGetValue(id,out old)){
                    bool ahead=v.Includes(old),behind=old.Includes(v);
                    if(behind&&!ahead){Same++;continue;}
                    // History is read-only. Two completions in the same slot
                    // count once, with the earliest recorded completion. The
                    // next live card may also differ only in its start time.
                    if(mine!=null&&theirs!=null&&((mine.History&&theirs.History)||
                        (mine.Repeat>0&&mine.Started!=theirs.Started&&mine.Matches(theirs,true)))){
                        long a=mine.History?mine.CompletedAt:mine.Started,b=mine.History?theirs.CompletedAt:theirs.Started;
                        if(b>0&&(a==0||b<a)){result[id]=theirs;Changed=true;Updated++;}
                        else Same++;
                        if(!behind){versions[id]=old.Join(v,null,false);Changed=true;}
                        continue;
                    }
                    if(mine==null?theirs==null:mine.Matches(theirs)){
                        if(!behind){versions[id]=old.Join(v,null,v.Deleted);Changed=true;}
                        Same++;continue;
                    }
                    if(behind||!ahead){
                        Conflicts.Add(new Clash{Id=id,Local=mine,Incoming=theirs});
                        Changed=true;continue;
                    }
                }
                versions[id]=v;Changed=true;
                if(theirs==null){if(result.Remove(id))Removed++;}
                else{if(mine==null)Added++;else Updated++;result[id]=theirs;}
            }
            history=local.Harvests.ToList();
            var known=history.ToDictionary(h=>h.Id);
            foreach(var fruit in incoming.Harvests){
                Harvest h;
                if(known.TryGetValue(fruit.Id,out h)){
                    if(h.LocalTicks!=fruit.LocalTicks||h.Minutes!=fruit.Minutes||h.LegacyRounds!=fruit.LegacyRounds||
                        h.Partial!=fruit.Partial||h.TaskId!=fruit.TaskId||h.TaskName!=fruit.TaskName)throw new InvalidDataException();
                    continue;
                }
                history.Add(fruit);Changed=true;Fruits+=fruit.Count;if(fruit.Partial)PartialMinutes+=fruit.Minutes;
            }
        }
        public bool Current(State s){
            s.TrackChanges();
            return generation==s.Changes&&Before.Harvests.Count==s.Timer.Harvests.Count;
        }
        public TransferData Build(){
            var tasks=new Dictionary<string,Entry>(result);
            var edits=new Dictionary<string,TaskVersion>(versions);
            foreach(var clash in Conflicts){
                if(clash.Choice<1||clash.Choice>3||clash.Choice==3&&
                    (clash.Local==null||clash.Incoming==null))throw new InvalidOperationException();
                var picked=clash.Choice==2?clash.Incoming:clash.Local;
                if(picked==null)tasks.Remove(clash.Id);else tasks[clash.Id]=picked;
                if(clash.Choice==3){
                    var copy=clash.Incoming.Snapshot();
                    copy.Id=Guid.NewGuid().ToString("N");
                    tasks.Add(copy.Id,copy);
                    edits.Add(copy.Id,new TaskVersion().Join(null,writer,false));
                }
                edits[clash.Id]=Before.Versions[clash.Id].Join(Source.Versions[clash.Id],writer,picked==null);
            }
            var merged=new TransferData{Items=tasks.Values.Select(i=>i.Snapshot()).ToList(),Versions=edits,Harvests=history.ToList()};
            merged.Check();return merged;
        }
    }
}
