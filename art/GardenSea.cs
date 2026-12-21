using System;
namespace Shiguang
{
    partial class PixelArt
    {
        sealed partial class Island
        {
            static readonly string[] beacon={
                "         a",
                "         a",
                "        afa",
                "       ageba",
                "      ageebba",
                "     agdeedbba",
                "    aaaaaaaaaaa",
                "     aainihhaa",
                "     ainnnnkha",
                "     ainnnnkha",
                "     aainihhaa",
                "  aaaaaaaaaaaaaaa",
                "  a aommmmljh a a",
                "  a aommmmmlh a a",
                "  aaaaaaaaaaaaaaa",
                "   abbabbbbbbaba",
                "    abggedddcba",
                "     affeeeddh",
                "     afegeeddh",
                "     agffffedh",
                "    amooommmljh",
                "    amoomhhmljh",
                "    amoomahmljh",
                "    amooommlljh",
                "    ageeeeeedcb",
                "   aggeegeeddcbb",
                "   affgeeeeeddcb",
                "   ageeeeedddccb",
                "   aooommhhmlljh",
                "   aoomhaighmljh",
                "  amoomahhhamlljh",
                "  amoomafcbamlljh",
                "  amoomackbamlljh",
                "  aaaaaaaaaaaaaaa",
                "      jmmmmmj"
            };
            static readonly string[] fronds={
                "      aaa           aaa",
                "    adfeda       aaeffdaa",
                "   affeeddba   aecceeggdda",
                "  aecbdceccca aecceeecbbcba",
                " abba  abceebaeceecba    aaa",
                "         abcdabcbba",
                "   aaaaaabbbcacbbaaaaa",
                "  adffffeeddabeedfgffeeba",
                " affeedddcbbcccccccdeeedda",
                "aeeccbcbaedecbcdcddabccceda",
                "accbabaaeecdbijjbddda aaccba",
                "aba   adeccaikjijbcdda a  aa",
                "aa   adecbajjhhiijbccda    a",
                "    addcba aahhhha bacda",
                "    aecba   ahhha   acca",
                "   accaa              aba",
                "   aba                  a"
            };
            static readonly string[] pole={
                "    abba",
                "   afeca",
                "   acdca",
                "  aeedba",
                "  afebb",
                " acddba",
                " aefeca",
                " afecaa",
                " adedba",
                " aedeba",
                " aeeeca",
                " abedba",
                " afedba",
                " afebba",
                " acddba",
                "aedddcba"
            };
            static readonly string[] brolly={
                "           a",
                "          ada",
                "        bbbddda",
                "      bbheeddffaa",
                "    bbheeedddefffa",
                "   biiiieeedddifffa",
                "  bigiieeeedddiiffcb",
                " aigggheeedddddiifcca",
                "abfffhdddddddddiifcba",
                "aafffaacccccccabbccba",
                " aabb aabbbbbaa aaba",
                "           ka",
                "           ka",
                "           ka",
                "           ka",
                "           ka",
                "           ka"
            };
            void Palm(int x,int y,bool flip){
                int s=flip?-1:1;
                Patch(x+1,y,8,1,deep);
                Stamp(x-3*s,y-16,pole,new[]{0x674038,0x844535,0xaf6f3b,0xcf8246,0xe7a140,0xffdd67},flip);
                Stamp(x-10*s,y-29,fronds,new[]{0x10514d,0x12653b,0x188741,0x25af46,0x80ce35,0xbcec4b,0xe2ee55,0x5b382f,0x9d4b2e,0xc37537,0xfcc141},flip);
            }
            void Seaside(){
                int x=house;
                int seaSide=Flip(layout==0?106:98);
                int shore=Flip(24);
                Stamp(x-19,26,new[]{
                    "   fflllmmffgggggggghhhaaaaaaa",
                    "   fllllljjhhlmlmmhjgjjggggooo",
                    "  lljajllhgggggimgggighlmmjjdaa",
                    "  llljjjhadggeeggmooogjfffeebbaa",
                    "  jjhhlcciiggccjcgggggddddhllgggh",
                    " ojghhlgciiggccjcgggggddddhllgggaha",
                    "  ollljjjhghmmhjgllimmjfgghaggglba",
                    " aaaaggjjmmjhrrhheheggggdlliliiaaa",
                    "   ajaaahajjalmmllllhhaaajaa"
                },new[]{0xa6735b,0x726057,0x71535a,0x928583,0xa5897f,0x988373,0x67566a,0xa67d6a,
                    0x7e8392,0xbc9582,0xc2784a,0xdac295,0xf5d398,0x684044,0xe3c78d,0x825533,0x765144,0xb37c51});
                Stamp(x-9,3,beacon,new[]{0x572835,0x842638,0xad2139,0xd62a34,0xff4334,0xff7464,0xffb066,0x473047,0xffbb3e,0x7c91b1,0xe99134,0xb4d8ef,0xf0fbff,0xfffbac,0xfffdf3});
                Palm(shore,35,mirror);Palm(Flip(13),43,!mirror);
                Patch(seaSide+1,37,10,2,deep);
                // A folded blue beach towel behind the parasol.
                for(int i=0;i<6;i++)Box(seaSide-i+2,32+i,13,1,i%3==0?0xf7feff:0x4faada);
                Stamp(seaSide-10,20,brolly,new[]{0x91313a,0xd43e40,0xd33438,0xf63237,0xff6f56,0xc8e8ff,0xd8eeff,0xfff4dd,0xfffefd,0x82523b,0x674043});
                Palm(Flip(128),41,!mirror);
                Palm(Flip(layout==0?92:75),32,mirror);
                if(layout==0)Palm(Flip(47),31,mirror);
                Bush(x-14,37);Bush(x+15,37);
                var shell=new[]{"  cc"," eddd","fceeff","ecfff","  ab"};
                var star=new[]{"   a","   aa","bbaaaab"," abbaa","  a a"," a   a"};
                for(int i=0;i<5;i++){
                    int sx=Flip(new[]{36,24,113,105,13}[i]),sy=new[]{81,37,82,37,57}[i];
                    var icon=i%2==0?shell:star;
                    Stamp(sx-3,sy-3,icon,new[]{0xf18041,0xffb148,0xfff6d1,0xf2a38c,0xffffff,0xd27b73});
                }
            }
        }
    }
}
