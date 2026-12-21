using System;
namespace Shiguang
{
    partial class PixelArt
    {
        sealed partial class Island
        {
            static readonly string[] yule={
                "               k",
                "              knj",
                "              kmj",
                "           kkkmnkkk",
                "            jmnmmj",
                "             jnmj",
                "             kjijk",
                "            kkkjjjk",
                "            aeefeaa",
                "           aegegfeaa",
                "          affnffhffa",
                "         aefdgdbdeeea",
                "          abcbbbbbaa",
                "         aeeeedcddeea",
                "        aefflfeejjgeaa",
                "       aegginffnlfhcfaa",
                "       afgfeeehhhfffffda",
                "      aeeedebdeedddedeea",
                "     aabcccaadddccaabccaa",
                "       adbedbbcdcdabdaa",
                "      aggeeedddekhgecdaa",
                "     aeghgggkkkjlggigcaaa",
                "    aeffikkmkkgfffiaajkhda",
                "   aeejihffgigeeegiiffjiada",
                "  aeeeefegeeeggdccdeffffddeaa",
                " aeeddeeddedddcbbddddeeccdeeea",
                "   abbbccaabbcccaabbccaabbbaa",
                "    aaabcdccbadbcgccddccaaa",
                "   aggeeefefeegggigjjggfheaa",
                "  aefflfgeeegjhggijgjkkfhdfaa",
                " aeffgiieeeeeffhjkfffgeffhhgea",
                "aeheegfffeeddffgheegedhhhggneea",
                "aeddeeeddeeeddecdeeeedddededdeaa",
                " aaaaddbbacccccbbaaccbbbaaabbbba",
                "       aaaabbbpppaabaaa",
                "            apppooa"
            };
            static readonly int[] garland={0x15465b,0x0e574e,0x117556,0x228856,0x22b347,0x70d143,0xc6ed6a,
                0x942643,0xf2383a,0xe49125,0xffc02e,0xffffff,0xffec76,0xfffecc,0x935338,0x603148};
            static readonly string[] parcels={
                "  dd dd",
                "   cec",
                " abbdcba",
                " abcdbca",
                "  bbdba",
                "  ccdba",
                "  ccdba",
                "  aaaaa"
            };
            static readonly string[] snowyCane={"  bbb"," agaaa"," aggaag","  b  ag","     ga","     ag","     ga","     ag","     ga","     ag"};
            void Gift(int x,int y,bool green){
                Stamp(x-4,y-8,parcels,green?new[]{0x1d385c,0x247f68,0x1bafa0,0xffcb4d,0xfff68a}:
                    new[]{0x8f2243,0xc72849,0xff4a41,0xffc344,0xfff167});
            }
            void StringLights(int x,int z,int y){
                int min=Math.Min(x,z),max=Math.Max(x,z);
                Box(min,y,2,35-y,0x85435b);Box(max,y,2,35-y,0x85435b);
                Box(min-1,y-1,4,2,shine);Box(max-1,y-1,4,2,shine);
                for(int i=min;i<=max;i++){
                    int delta=(int)(4*Math.Sin((double)(i-min)*Math.PI/(max-min)));
                    int yy=y+delta;
                    P(i,yy,0x384257);
                    if((i-min)%5!=2)continue;
                    P(i,yy+1,0x384257);
                    Box(i-1,yy+2,3,2,(i-min)%10==2?0xff4156:0xffb133);
                    P(i,yy+3,0xfffdce);
                }
            }
            void Snow(){
                Fir(Flip(53),28);Fir(Flip(75),27);Fir(Flip(99),31);
                Fir(Flip(32),33);Fir(Flip(113),32);
                Bush(Flip(19),41);Bush(Flip(119),41);
                StringLights(Flip(23),Flip(layout==0?54:43),22);
                StringLights(Flip(layout==0?90:77),Flip(120),22);
                Fir(Flip(14),40);Fir(Flip(129),42);
                Patch(house+2,36,20,2,deep);
                Stamp(house-15,1,yule,garland);
                Gift(house-9,38,false);Gift(house-14,40,true);
                Gift(house+12,38,true);Gift(house+7,39,false);
                Rail(Flip(mirror?112:99),38,2);
                if(layout==1)Gift(Flip(81),37,false);
                for(int i=0;i<=1;i++){
                    int x=i==0?6:135,y=i==0?53:54;
                    Stamp(x,y-10,snowyCane,new[]{0xf43c4c,0xa22545,0,0,0,0,0xfffff5},i==1);
                }
            }
            static readonly int[] lampX={-3,6,-6,5,12},lampY={16,16,23,24,32};
            void Flurries(){
                for(int i=0;i<38;i++){
                    int x=(Noise(19,i)%W+(int)(3*Math.Sin((f+i)*Math.PI/24))+W)%W;
                    int y=((f*2+Noise(17,i)%96)%96)+3;
                    if(i%11==0&&y<37){Box(x-1,y,3,1,0xf3ffff);Box(x,y-1,1,3,0xffffff);}
                    else P(x,y,0xf5ffff);
                }
                if(f%24<9){
                    P(house,5,0xffffff);Box(house-1,4,3,1,0xffffe4);
                }
                for(int i=0;i<5;i++)if((f+i*5)%24<10){
                    int x=lampX[i],y=lampY[i];
                    P(house+x,y,0xffffd4);P(house+x+1,y,0xffffd4);
                }
            }
        }
    }
}
