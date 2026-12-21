using System;

namespace Shiguang
{
    partial class PixelArt
    {
        sealed partial class Island
        {
            // Shade, petal, light. A species gets its own palette at the
            // start of the month and keeps it at every stage of growth.
            static readonly int[][] petals={
                new[]{0xb8334c,0xff6860,0xffbeb2, 0xd05c22,0xff9937,0xffef8d, 0xa8579a,0xff7bb4,0xffdae6, 0xc28a69,0xfff7e4,0xffffff},
                new[]{0xa83950,0xf55255,0xffb19b, 0xc06f18,0xffbe21,0xfff999, 0x6862a9,0xac94ee,0xffedff, 0xb78e70,0xfff7e1,0xffffff},
                new[]{0xa62842,0xf75054,0xffb293, 0xba6139,0xffb520,0xffffa8, 0xbd2752,0xea2257,0xff9fa1, 0x47619c,0x6fb7ff,0xe2fffc},
                new[]{0xb33869,0xfe72a0,0xffd6e3, 0xc23f60,0xf65368,0xffb7ba, 0x9165a4,0xc68aff,0xffe7ff, 0xd48188,0xffefe3,0xffffff},
                new[]{0xd652c4,0xff94cc,0xfff0f7, 0x9a6eff,0xd3adff,0xfff6ff, 0x2aade8,0x70eeff,0xeaffff, 0xf99665,0xffcf52,0xfffdc6}
            };
            static readonly int[] stem={
                0x226d51,0x42a44b,0x9add49,0xbaff78,
                0x256344,0x34934a,0x79c840,0xd4f979,
                0x205065,0x168565,0x57b878,0xb9ee92,
                0x216853,0x499856,0x91ce48,0xcbec80,
                0x1a295d,0x377bac,0x64d7ce,0xc6faff
            };
            static readonly string[][] sprigs={
                new[]{" ba   "," bca  ","  aaab","   ab ","   a  "},
                new[]{"    cba ","  b  ba ","cab aa  "," bbaa cc","   aaab ","   ab   ","   a    "}
            };
            static readonly string[][] buds={
                new[]{"  g g  "," gfffg "," gehef ","  fef  "," c a  b"," ababc ","  bab  ","   a   "},
                new[]{" g f g "," gffff "," gefff ","  eee  "," c b  b"," aba bc","  baab ","   a   "},
                new[]{"   g   ","  gff  "," gfhff "," fhhff ","  fee  "," b a  c"," cabab ","   ab  "},
                new[]{" g     "," gff g ","  ee gf","  a ee "," c ba  ","  bab c","   aab ","   a   "}
            };
            static readonly string[][] blooms={
                new[]{"    g g    ","   gfhff   ","   fhhhfe  "," g  eef  g ","gfhf b  gff"," ffe cabfhf","  e aba fee"," cabbcbc b ","  ababcaa  ","    aaa    "},
                new[]{"    g g    ","    gff  g "," g ffee gf "," gfg ee gff"," fff ba fee","  ee ac ba ","  ab bcabc "," caabbcab  ","  abbaaac  ","    aaa    "},
                new[]{"     g     ","   gfffg   ","   fhihf   "," g efhfe  g","ggf fef ggf"," fhf b  fhf"," fee acfee "," cbacbac b ","  ababbba  ","    aaa    "},
                new[]{"      g    ","   g gfg   ","  gfg ee   ","  fhe aaa g"," g ee b  gf","gfg  aab gf"," fe caaa e ","  abba abbc"," cabbabca  ","   aaaa    "}
            };
            static readonly string[][] specials={
                new[]{"     i     ","    ghi    ","  gghhhgg  ","  ghhihhf  "," g fehfe g ","ghf eee ghf"," fhf ac fhf"," eebabc fee"," bchbcbchb ","  aaabaaa  ","    aaa    "},
                new[]{"     i     ","    hih    ","  gghhhgg  ","   hghgh   ","  ghe ehg  "," c ehhhe c ","  bbaaabb  ","   cchcc   ","  cbaaabc  ","   aahaa   ","  h aab h  "},
                new[]{"   g   g   ","  gifgfig  ","  gfegefg  ","   gfhfg   ","  efhihfe  "," g fhhhf g ","gif eee gif"," fe cbc ef ","   abbbba  ","  hcaaaaah ","    baa    "},
                new[]{"    ghg    "," g gfffg g ","ghffgigffhg","efefiiifefe","   fhihf   ","  g feeg g "," ghg a ghg ","  e abab e ","  cbabacb  ","  aacaaba  ","    aaa    "}
            };
            readonly int[] paint=new int[9];
            void Plant(int x,int y,int minutes,int n){
                int shadow=theme==0?0xde9e5f:theme==2?0x99badf:deep;
                int cast=minutes>=120?5:minutes>=25?4:3;
                Patch(x,y,cast,1,minutes>0?deep:grass);
                if(minutes==0){
                    int c=theme==0?0xe6a865:Tint(deep,grass,5);
                    Box(x-2,y-2,1,2,c);Box(x,y-3,1,3,c);P(x+2,y-2,c);
                    P(x+1,y-1,c);P(x-1,y-1,c);P(x,y-3,theme==2?0x80abd4:c);
                    P(x-1,y-2,shine);return;
                }
                Box(x-2,y,6,1,shadow);
                int sway=(n%48+f+x/10)%48;
                int offset=sway<5?1:sway>=24&&sway<29?-1:0;
                int kind=n%4,tone=n/5%4;
                for(int i=0;i<4;i++)paint[i]=stem[theme*4+i];
                if(minutes>=180)tone=theme==4?3-kind:kind;
                for(int i=0;i<3;i++)paint[i+4]=petals[theme][tone*3+i];
                paint[7]=tone==1?0xffeb77:0xffc337;
                paint[8]=0xfffbea;
                string[] motif=minutes<25?sprigs[0]:minutes<60?sprigs[1]:
                    minutes<120?buds[kind]:minutes<180?blooms[kind]:specials[theme==2&&kind%2==0?1:kind==1?0:kind==2?2:3];
                int h=motif.Length;
                for(int i=0;i<h;i++){
                    string row=motif[i];
                    int dx=x-row.Length/2+(i<h/2?offset:0);
                    for(int j=0;j<row.Length;j++)
                        if(row[j]>='a')P(dx+j,y-(h-1)+i,paint[row[j]-'a']);
                }
                if(minutes>=180&&sway<13){
                    int px=x+(sway<7?-4:4);
                    Box(px-1,y-9,3,1,0xffeb69);Box(px,y-10,1,3,0xffeb69);P(px,y-9,0xfffff5);
                }
            }
        }
    }
}
