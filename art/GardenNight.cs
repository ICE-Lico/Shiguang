using System;
namespace Shiguang
{
    partial class PixelArt
    {
        sealed partial class Island
        {
            static readonly string[] teahouse={
                "                    j",
                "                    j",
                "                   hjh",
                "                  bjjjb",
                "                   gjg",
                "                abcbgcdbb",
                "               abdcbbbcaba",
                "             abcdfdbbcdcfcba",
                "           abccfddbccbdccddcba",
                "         abccdfdebddccbddccfdcba",
                "      aaacddfddcebeccebdedcccfccaaa",
                "   bbbcdcfcdddcfcdfdccdfccfdddddfcdbbb",
                " accdddedddfffdddeecceedddfdfeddddddeeccca",
                "  abbbbddddddceeeeddddeeeeccedddddbbbbba",
                "   aaaabbbbbbbbbbbbbbbbbbbbbbbbbbbbaaaa",
                "     iiaagiiigigjgjjjjjgjgjjgiiggaaij",
                "     aahgaabbaabbaababaabaabaabbaghaa",
                "    aihhaabiiaaaagjggjgjgaaaaiibahhia",
                "   ailkhaabiajjjjgknnknkgjjjjjiiahklia",
                "   ailkhaabiaommmhkmmkmkhmmomaiiahklia",
                "    aihhaabiaiiiiijjjjjjiiiiiiaiahhia",
                "     aaagabiaoommhnnnnnnhmmomaiiagaaa",
                "      j agbiaommohnnnnnnhomomaiiaga j",
                "        agbiaiiiiiiiiiiiiiiiiiiibia",
                "       agiihhhhigghhghhggihhhhhhgiha",
                "      aghiihhihigghhhhgggihihhhihigga",
                "      aahbbbaabbaabiiaiiabaabbabbbhaa",
                "        iiiiggghjggghhhgggjghgggii",
                "         aaaabcccdddddddcccbaaaa",
                "             bddddddddddddb"
            };
            static readonly string[] stoneLamp={
                "   a",
                "  aba",
                " bcccb",
                "bcbbcbb",
                " aeeda",
                " aedda",
                " abbaa",
                "  bca",
                "  bca",
                " accba"
            };
            void Cherry(){
                int x=house;
                Fir(Flip(49),29);Fir(Flip(99),27);
                Tree(Flip(31),35,2);Tree(Flip(20),42,0);
                Tree(Flip(113),32,2);Tree(Flip(99),34,0);Tree(Flip(124),39,1);
                Bush(Flip(15),42);Bush(Flip(117),36);
                Bush(Flip(42),35);
                int pond=Flip(layout==0?95:82);
                Patch(pond,33,15,6,deep);Patch(pond,34,14,5,0x4499b3);Patch(pond,35,13,4,0x65c7d6);
                for(int i=0;i<4;i++){
                    int xx=pond-12+i*7,yy=34+Noise(i,seed)%4;
                    Box(xx,yy,4,1,0xaddfdf);
                    Box(xx+1,yy-1,1,1,0xffefec);
                }
                if(layout==1){
                    // Vermilion drum bridge tucked between the trees.
                    for(int i=-10;i<=10;i++){
                        int y=29+i*i/27;
                        Box(pond+i,y+5,1,3,0x853845);
                        P(pond+i,y+5,0xffad75);
                        P(pond+i,y,0xff705a);P(pond+i,y+1,0xad2741);
                        if(i%5==0){Box(pond+i,y-1,1,6,0xc63643);P(pond+i,y-2,0xffcd62);}
                    }
                }
                Stamp(x-20,7,teahouse,new[]{0x492e45,0x363153,0x59517b,0x6b6ca0,0x868db8,0xb0b4e1,
                    0x9a2b3f,0xeb443c,0xff774b,0xffc557,0xff8752,0xff6377,0xffdbad,0xfff9bf,0xfff4e2});
                for(int i=0;i<2;i++){
                    int lx=x+(i==0?-18:18);
                    Stamp(lx-3,29,stoneLamp,new[]{0x55415b,0x897489,0xe2c8be,0xffb036,0xffffa8});
                }
                for(int i=0;i<57;i++){
                    int px=7+Noise(i,seed)%128,py=40+Noise(seed,i)%47;
                    if(py>bottom[px]-1||py<top[px])continue;
                    P(px,py,i%2==0?0xffbcd0:0xffedf1);
                    if(i%6==0)P(px-1,py-1,0xfe9eb6);
                }
            }
            void PetalWind(){
                for(int i=0;i<9;i++){
                    int t=(f+17*i)%48;
                    int x=(i*41+11+t/2+(int)(4*Math.Sin((i+t)*.19)))%W;
                    int y=t+(i%2==0?8:24);
                    P(x,y,0xffaac7);P(x+(t%8<4?1:-1),y-1,0xfff0f2);
                }
            }

            // A moonlit copper-and-enamel dome. The telescope and its
            // aperture remain readable when the whole island is 142 px wide.
            static readonly string[] dome={
                "                                 abc",
                "                                aamia",
                "                               adhnia",
                "                             aannibaaa",
                "                           aadhhhbaa",
                "             aaaaaaaa     acfggcaa",
                "          abcfgfffecbaa aabfnoca",
                "        abcghiihhggfcaacggodbba",
                "      abcfiiihhghgfcaaggodbaa",
                "     abfgiiihhggggdaffoibabaa",
                "    acfhiihhgggggdagffhbaadeba",
                "   abfgihhgggggfgdafdbaaaeecba",
                "   acfghgggggggfgdaaabcaeeedcba",
                "  abfgghgggffggggdaabccaeedccba",
                "  adggghgggffggffdaabddaeddccba",
                "  adggghgggffgfffdaabdcaeddccba",
                " abfggghggffggfffdaacdcaeddcccb",
                " abfgggggggfffgffdaadccaeddcccba",
                " abfggghgggffggffdaacccaeddcccba",
                " abcgggffggfggfffdaadbcacddccbaa",
                " aabcdeffggfggfffdaadbcaccccbaa",
                " abbaabccddeeeffedaabcaaccbaaba",
                "  addbbbaaaabbbcccccccbbbbaabba",
                "  abddeeedbbbaaaaaaaaaaabbccba",
                "  abaaabcddeeefeeeeddeeddccaba",
                "  abklkcbabcdccaabbaabcabllaba",
                "  abuqlcaakklcaklllaklabmlaaba",
                "  aeqqlcaakklcaklqlaklaqqlaba",
                "  aeeedcbabbbaaklqlabbaccaaba",
                " aabdefeeddddaaababcccddccbaaa",
                "  abbcdfefffeccabbaaaddcbbaaa",
                "   aabbccddeeeecbbcddddcbbaa",
                "      aaaaabbccddcccbbbaaa",
                "          aabiiiiiiiaa",
                "            cgggggggc"
            };
            static readonly string[] crystal={
                "    i",
                "   hfg",
                "   gfd  g",
                " g gfda gd",
                " fegeeddfc",
                " eedddcefc",
                " accbeccea",
                "  accbcaa"
            };
            void Cosmos(){
                Fir(Flip(58),26);Fir(Flip(106),29);
                Tree(Flip(28),35,1);Fir(Flip(17),39);
                Fir(Flip(layout==0?46:76),32);Fir(Flip(128),37);
                Tree(Flip(115),35,2);
                Bush(Flip(33),39);Bush(Flip(126),42);Bush(Flip(90),36);
                int[] enamel={0x151337,0x272659,0x444790,0x585fb7,0x737eda,0x9cbefa,0xc3e6ff,0xe2ffff,0xfffaff,
                    0x9b4f55,0xf4784e,0xffb65b,0x4b5a9a,0x4887be,0xffcf89,0xfff4b8,0xffee99,0x333755,0x371c4b,0x4475c0,0xff7d54};
                Patch(house,34,20,3,deep);
                Stamp(house-17,2,dome,enamel);
                for(int i=0;i<5;i++){
                    int x=i<3?Flip(14+i*6):Flip(112+i*3);
                    Stamp(x-5,34-i%2,crystal,enamel);
                }
                Rail(house-36,38,2);Rail(house+19,38,2);
                for(int i=0;i<4;i++){
                    int x=house+(i<2?-35+i*14:20+(i-2)*14);
                    Box(x-1,30,3,7,0x352553);Box(x-1,29,3,3,0xf99654);
                    Box(x-1,29,2,2,0xffed93);P(x,28,0xfff8c1);
                }
            }
            void Twinkle(){
                for(int i=0;i<23;i++){
                    int t=(i*11+f)%48;
                    if(t>19)continue;
                    int x=Noise(i,44)%W,y=Noise(i,62)%H;
                    if(t>=7&&t<11){
                        Box(x-1,y,3,1,0x9a97fb);Box(x,y-1,1,3,0x9a97fb);
                    }
                    P(x,y,t>5&&t<15?0xfff2ae:0xb8d0fb);
                }
            }
        }
    }
}
