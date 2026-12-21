using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace Shiguang
{
    [DataContract] partial class Entry
    {
        [DataMember] public string Id=Guid.NewGuid().ToString("N");
        [DataMember(EmitDefaultValue=false)] public int Estimate;
        [DataMember(EmitDefaultValue=false)] public long CreatedAt=DateTime.Now.Ticks;
        [DataMember] public string Text;
        // Wall-clock minutes are deliberately local. Changing zones keeps a 9 am reminder at 9 am.
        [DataMember] public long When;
        [DataMember] public bool Done;
        // Local completion time. v1.4 and earlier have no reliable completion timestamp.
        [DataMember(EmitDefaultValue=false)] public long CompletedAt;
        [DataMember] public int Zone;
        [DataMember] public double X, Y;
        public DateTime Due { get { return new DateTime(When); } set { When=value.Ticks; } }
        public bool Timed { get {return When!=0;} }
        public bool Ring(DateTime now) { return Timed && !Done && When<=now.Ticks; }
        public void Postpone(DateTime now,int minutes=5){
            Started=now.Ticks;Due=Time.Minute(now).AddMinutes(minutes);
        }
    }
    static class Time
    {
        public static DateTime Minute(DateTime t){return new DateTime(t.Ticks-t.Ticks%TimeSpan.TicksPerMinute);}
        public static bool Night(DateTime t){return t.Hour<6 || t.Hour>=18;}
        public static DateTime Suggest(DateTime day, DateTime now){
            if(day.Date==now.Date) return Minute(now).AddMinutes(10);
            return day.Date.AddHours(9);
        }
    }
    [DataContract] partial class State
    {
        [DataMember] public FocusSession Timer=new FocusSession();
        [DataMember] public List<Entry> Items=new List<Entry>();
        [DataMember] public int Theme=0,Size=1,Tab=0;
        [DataMember] public bool FreeLayout=true;
        [DataMember] public bool Mini;
        [DataMember(EmitDefaultValue=false)] public bool HideCurrent;
        [DataMember(EmitDefaultValue=false)] public string CurrentId;
        public Entry Current {get{return string.IsNullOrEmpty(CurrentId)?null:Items.FirstOrDefault(i=>!i.Done&&i.Id==CurrentId);}}
        [DataMember] public int Language=SystemLanguage;
        public static int SystemLanguage {get{return System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh"?1:2;}}
        [DataMember] public bool Always=false,Locked=false,Positioned=false;
        [DataMember] public double Left,Top;
        public List<Entry> Ringing(DateTime now) { return Records.Where(i=>i.Ring(now)).OrderBy(i=>i.When).ToList(); }
        public IEnumerable<Entry> On(DateTime date){
            return Items.Select(i=>i.ForDay(date.Date)).Where(i=>i!=null).OrderBy(i=>i.When);
        }
        public bool Advance(DateTime now){
            bool changed=false;
            foreach(var i in Items) if(i.Repeat!=0&&!i.Done&&i.Advance(now))changed=true;
            return changed;
        }
        public void Complete(Entry item,DateTime now){
            if(item.History)return;
            if(!item.Done){
                item.SetSteps(true);
                if(CurrentId==item.Id)CurrentId=null;
            }
            if(item.Done||item.Repeat==0){
                item.Done=!item.Done;item.CompletedAt=item.Done?now.Ticks:0;return;
            }
            // Keep a distinct, read-only occurrence. The live card stays in its quadrant.
            int count;
            var next=item.Next(now>item.Due||item.Cycle?.After==true?now:item.Due,out count);
            if(!next.HasValue){item.Done=true;item.CompletedAt=now.Ticks;return;}
            string occurrence=RecordOccurrence(item,now);
            MarkTopDone(item,occurrence,now);
            item.MoveTo(next.Value,count,now);
        }
        public IEnumerable<Entry> Zone(int z){return Items.Where(i=>!i.Done && i.Zone==z);}
        public void Validate(){
            Theme=Math.Max(0,Math.Min(4,Theme)); Size=Math.Max(0,Math.Min(2,Size)); Tab=Tab>=0&&Tab<=2?Tab:0;
            ValidateDays();
            if(Language!=1&&Language!=2)Language=1; // Existing profiles used Chinese.
            if(Timer==null)Timer=new FocusSession();
            if(Items==null) throw new InvalidDataException();
            Items.RemoveAll(i=>i==null||string.IsNullOrWhiteSpace(i.Text));
            foreach(var i in Items){
                if(i.Steps!=null)i.Steps.RemoveAll(step=>step==null||String.IsNullOrWhiteSpace(step.Text));
                i.Estimate=Math.Max(0,Math.Min(i.Estimate,1440));
                i.Zone=Math.Max(0,Math.Min(3,i.Zone));
                if(i.When<0 || i.When>DateTime.MaxValue.Ticks) throw new InvalidDataException();
                if(!i.Timed||!i.ValidRepeat()){i.Repeat=0;i.Cycle=null;}
                if(i.History)i.Done=true;
                if(!i.Done||i.CompletedAt<0||i.CompletedAt>DateTime.MaxValue.Ticks)i.CompletedAt=0;
                if(i.Nominal<=0||i.Nominal>DateTime.MaxValue.Ticks)i.Nominal=i.When;
                if(i.MonthDay<1||i.MonthDay>31)i.MonthDay=i.Due.Day;
                if(double.IsNaN(i.X)||double.IsInfinity(i.X)) i.X=0;
                if(double.IsNaN(i.Y)||double.IsInfinity(i.Y)) i.Y=0;
            }
        }
    }
    sealed class LocalStore
    {
        public readonly string Folder;
        public LocalStore(string folder){Folder=folder;}
        string PathOf(string ext){return Path.Combine(Folder,"plans"+ext);}
        State Read(string file){
            using(var input=File.OpenRead(file)){
                var s=(State)new DataContractJsonSerializer(typeof(State)).ReadObject(input);
                s.Validate(); return s;
            }
        }
        public State Load(){
            if(!File.Exists(PathOf(".json")) && !File.Exists(PathOf(".bak")))return new State();
            try{return Read(PathOf(".json"));}
            catch{
                var recovered=Read(PathOf(".bak"));
                if(File.Exists(PathOf(".json"))) File.Move(PathOf(".json"),PathOf("-"+DateTime.Now.Ticks+".corrupt"));
                return recovered;
            }
        }
        public void Save(State state){
            Directory.CreateDirectory(Folder);
            string tmp=PathOf(".tmp"),target=PathOf(".json");
            using(var file=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){
                new DataContractJsonSerializer(typeof(State)).WriteObject(file,state);
                file.Flush(true);
            }
            if(File.Exists(target))File.Replace(tmp,target,PathOf(".bak"),true);
            else File.Move(tmp,target);
        }
    }
}
