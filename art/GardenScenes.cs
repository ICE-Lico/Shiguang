using System;
namespace Shiguang
{
    partial class PixelArt
    {
        sealed partial class Island
        {
            void Landscape(){
                switch(theme){
                    case 0:Seaside();break;
                    case 1:Woodland();break;
                    case 2:Snow();break;
                    case 3:Cherry();break;
                    default:Cosmos();break;
                }
            }
            void Breeze(){
                switch(theme){
                    case 1:
                        for(int i=0;i<3;i++){
                            int t=(f+16*i)%48;
                            if(t>37)continue;
                            int x=house+(mirror?-1:1)*(11+t/8),y=7-t/6;
                            Box(x,y,2+t/16,1,shine);
                            if(t<25)Box(x+1,y-1,2,1,shine);
                        }
                        break;
                    case 2:Flurries();break;
                    case 3:PetalWind();break;
                    case 4:Twinkle();break;
                }
            }

            // Tufts are layered branch by branch, so different crowns have
            // a shared light source without sharing exactly the same outline.
            static readonly string[] tuft={
                "     aa aa",
                "   aaffeffaa",
                " adeeeeedefa",
                "aeeffdeggeeda",
                "afeegdeddeddda",
                "adgddcddgdcda",
                " acdcccbcddca",
                " abgccacccba",
                "  aaabbabba",
                "     aa aa"
            };
            static readonly int[][] foliage={
                new[]{0x135c51,0x1f9260,0x41b14f,0x8bd847,0xb7eb4d,0xeeff8c,0xfee48a},
                new[]{0x1d5141,0x24674a,0x288645,0x57b438,0x93d342,0xc1ee65,0xffb146},
                new[]{0x35638c,0x4887bf,0x74b3e0,0xb5e3fd,0xe3feff,0xffffff,0xffffff},
                new[]{0x78415f,0xb24672,0xe36a90,0xff99bc,0xffc4d8,0xffe9ef,0xfffbdb},
                new[]{0x191944,0x2e2965,0x413e94,0x5953ae,0x8d80ce,0xc8b3ec,0xfc9dd5}
            };
            void Bush(int x,int y){Stamp(x-7,y-8,tuft,foliage[theme]);}
            static readonly string[] trunk={
                "aa  aab   a",
                " acbaca  aa",
                " aacbbaaaca",
                "  abccacca",
                "   acbbaa",
                "   abcca",
                "  aaccba",
                "  acccbaa",
                " aacccabbaa",
                "abcaabbaa"
            };
            void Tree(int x,int y,int form){
                Patch(x+2,y-1,10,2,deep);
                var pal=foliage[theme];
                Stamp(x-5,y-10,trunk,theme==4?new[]{0x23173e,0x433462,0x635494}:new[]{0x613b3b,0x87503a,0xcc8652});
                Stamp(x-7,y-17,tuft,pal);
                Stamp(x-12-form,y-19,tuft,pal);
                Stamp(x-2+form,y-19,tuft,pal);
                Stamp(x-10,y-23,tuft,pal);
                Stamp(x-3,y-24,tuft,pal);
                Stamp(x-8+form,y-28-form,tuft,pal);
                Stamp(x-7,y-21,tuft,pal);
            }
            static readonly string[] pine={
                "        a",
                "       afa",
                "       gfe",
                "      affee",
                "     afeefea",
                "     aeefeda",
                "    aeddddeea",
                "    accbcbcca",
                "   afeffffeeda",
                "   affeeffeeda",
                "  afeefeeeefeda",
                " aeedeeeddedded",
                "  dccdbdccdccca",
                "  abcbbabccbbba",
                " afefffeeeefeea",
                "afeeefeefffeeeda",
                "afeddeeefeeddeeda",
                "aedcceddeeedddcda",
                "accdccbcdcccdbcca",
                " abbbbaabbbbabba",
                "  aaaaahaha a a",
                "       aiha",
                "      aihhaa"
            };
            static readonly int[][] needles={
                new[]{0x125552,0x19604a,0x158356,0x309749,0x68c74f,0xacf665,0xe2ff91,0x80472f,0xcd7d4a},
                new[]{0x184952,0x175651,0x1b7458,0x308858,0x49ac55,0x86cf56,0xc5f88e,0x75422c,0xc0764a},
                new[]{0x295476,0x167279,0x23928a,0x91c6e8,0xbde6fb,0xf3fcff,0xffffff,0x6f4770,0xbc7990},
                new[]{0x295c61,0x246656,0x27856c,0x3b9c6e,0x62c97f,0x91db77,0xeeff8d,0x745255,0xad7061},
                new[]{0x191a4a,0x1a2158,0x202f70,0x344585,0x53639e,0x7b83da,0xa7edff,0x2c2857,0x52447e}
            };
            void Fir(int x,int y){
                Patch(x,y,7,1,deep);
                Stamp(x-8,y-23,pine,needles[theme]);
            }
            void Rail(int x,int y,int count){
                int shade=theme==4?0x21164b:0x744034;
                int wood=theme==4?0x534674:0xad6640;
                int cap=theme==4?0xe8a2c4:theme==2?0xe8f9ff:0xffcf78;
                int len=7*count+2;
                Box(x,y,len,1,deep);
                Box(x,y-4,len,3,shade);
                Box(x,y-4,len,1,cap);
                Box(x,y-3,len,1,wood);
                for(int i=0;i<=count;i++,x+=7){
                    Box(x,y-5,3,6,shade);Box(x,y-5,2,5,wood);
                    Box(x,y-5,1,4,0xdb955d);Box(x,y-6,3,1,cap);
                }
            }
            static readonly string[] chalet={
                "                   aaaaa",
                "                aaabbbhaa",
                "             aaadfabcdefa",
                "          aaadfeefabbeea",
                "       aaadfeedgfefbhaaaa",
                "     aaagfeedfffecdcfeeeda",
                "    adeaagfffecddddeefefdda",
                "   adehaaaeadddffefeeccddefa",
                "  adehibbaagedefedcdddeeggffa",
                " adehibdhibaaddcddefffeeecccda",
                "adehibhihihaaeafffeeddcdeefffea",
                "ahhibibdbbbbaageedddfeeeeddddcaa",
                " aibhihhihhhbaaddfffeeeccddeeaah",
                "  ahibbaabbibaagfeedccdeeeaabbba",
                "  aibhahhahahaaadccdeefeaabbbhha",
                "  ahiaannahaibaaeefeeaabbbhgggda",
                "  aibahnmaahhihaeeaabbbgggdbbbba",
                "  ahhaaaaabbbibaaabbgggdbbaaabh",
                "  abbbbbbbbbbbbaaagdbbaaaanmnab",
                "  ahihihihihihibabbaaaanmnbanlb",
                "  abbbbbbbaabbhabaanmabanlbaaaa",
                "  ahiaaahiihiihaahnllbaaaaabhha",
                "  abannaaahaaababbaaaabbbhbbbba",
                "  ahanmlaaifgabahbbbbbdhhhhhaaa",
                "  abaabbaafegeababbbhhhhhaaa",
                "  ahhihhaafekaaahhhhhaaaa",
                "   aabbbahfeeaabbbaaa",
                "     aaahhffeeaaaa",
                "       bbgiiiibb",
                "      bbhggggggha",
                "       aaaaaaaaa"
            };
            void Cabin(){
                int x=house;
                Patch(x+1,34,21,3,deep);
                Stamp(x+(mirror?11:-11),7,chalet,new[]{0x542f35,0x8a4233,0xa4392e,0xbf4830,
                    0xe75a28,0xfd8d40,0xffbf5a,0xdb8043,0xffb562,0xbad0eb,0xfff6ad,0xff9643,0xffd863,0xfff9a1},mirror);
            }
            void Mushroom(int x,int y){
                Stamp(x-3,y-6,new[]{"  aaa"," afeda","adefeda","aeeedda"," aabaaa","  aba","  aaa"},new[]{0x834643,0xffefb7,0xeca36b,0xd53b28,0xff6749,0xfffeee});
            }
            void Woodland(){
                int left=Flip(34),right=Flip(layout==0?107:100);
                Fir(Flip(57),30);Fir(Flip(86),28);
                Fir(Flip(112),32);Tree(right,35,1);
                Tree(left,35,2);Fir(Flip(21),39);
                Fir(Flip(122),40);
                Bush(Flip(33),39);Bush(Flip(11),46);
                Bush(Flip(130),45);Bush(Flip(77),35);
                Cabin();
                Rail(house-11-(mirror?26:16),39,2);
                Rail(house+(mirror?13:22),39,layout==0?2:3);
                Mushroom(Flip(13),41);Mushroom(Flip(128),43);
            }
        }
    }
}
