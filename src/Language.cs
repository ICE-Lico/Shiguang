using System;
using System.Globalization;

namespace Shiguang
{
    partial class Widget
    {
        static readonly string[] weekZh={"日","一","二","三","四","五","六"};
        static readonly string[] weekEn={"Sun","Mon","Tue","Wed","Thu","Fri","Sat"};
        static readonly string[] themesZh={"海风假日","林间小屋","初雪圣诞","樱落富士","星空天文台"};
        static readonly string[] themesEn={"Seaside","Woodland","First Snow","Fuji Bloom","Observatory"};
        static readonly string[] sizesZh={"小巧","标准","舒展"};
        static readonly string[] sizesEn={"Small","Medium","Large"};
        static readonly string[] rulesEn={"Once","Daily","Weekdays","Weekly","Monthly","Custom"};
        bool En {get{return state.Language==2;}}
        string[] week {get{return En?weekEn:weekZh;}}
        string[] themes {get{return En?themesEn:themesZh;}}
        string[] sizes {get{return En?sizesEn:sizesZh;}}
        string Rule(int index){return (En?rulesEn:Entry.Rules)[index];}
        string L(string zh,string en){return En?en:zh;}
        string DateLabel(DateTime value,string zhFormat,string enFormat){
            return value.ToString(L(zhFormat,enFormat),CultureInfo.InvariantCulture);
        }
        void ApplyLanguage(){
            Program.English=En;
            Title=Program.Title;
            FontFamily=BodyFont;
            if(tray!=null)tray.Text=Title;
        }
        void ChangeLanguage(bool english){
            state.Language=english?2:1;
            ApplyLanguage();
            Commit();
        }
    }
}
