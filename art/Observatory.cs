using System;
using System.Globalization;

namespace Shiguang
{
    partial class PixelArt
    {
        // Each palette runs from first light through noon, twilight and midnight.
        // The afterglow is concentrated over the pass, away from the clock.
        static readonly int[][] ObservatoryAir={
            new[]{0x8ba8ea,0xedc8ea,0xffedcf,0xff9762,0xfff8e0,0xffdeca,0xf8adba},
            new[]{0x5aa5ef,0x96dffc,0xfffada,0xffcf5e,0xfffdf1,0xd4f7ff,0xa0dbfc},
            new[]{0x40337d,0x7651a1,0xff8d80,0xff864b,0xffe099,0xff8d83,0xcf5f8d},
            new[]{0x101344,0x262760,0x996bbf,0x97bcea,0x9a91d6,0x6562ae,0x424687}
        };
        static readonly int[][] ObservatoryVale={
            new[]{0xd497b9,0x9981ad,0x6964a0,0x4a467a,0xffdaa6,0xb489ad,0x746499,0xffefd1},
            new[]{0xa4c6df,0x6ca8d1,0x447dae,0x2c6190,0xfff6da,0x9fc5d6,0x5988b0,0xccedff},
            new[]{0xf18a8e,0xa36599,0x664077,0x342659,0xffae52,0x945b86,0x593b7a,0xffeac5},
            new[]{0x8459a4,0x484480,0x2f3165,0x1d2148,0xffcc76,0x52488b,0x343561,0xcefaff}
        };
        static readonly int[][] ObservatoryMeadow={
            new[]{0x292853,0x3c4073,0x545892,0x966692,0xf58e85,0xffd494,0xfff7c9},
            new[]{0x193d60,0x1d6172,0x277c71,0x52a568,0x9bd866,0xffde84,0xffb453},
            new[]{0x231942,0x382052,0x5a2e62,0x96516c,0xfa885a,0xffb565,0xfff1a0},
            new[]{0x101238,0x151849,0x252766,0x3b3d80,0x565ab5,0x82c1eb,0xffc676}
        };
        static readonly int[][] ObservatoryEnamel={
            new[]{0xfffbdd,0xffdfc0,0xf6b9b9,0xc396bb,0x876da4,0x584c80,0x322554,0xffad62,0xfff0b6},
            new[]{0xfffff5,0xe5faff,0xb5e4ff,0x89bae8,0x6189c7,0x305486,0x142f58,0x59bbd8,0xaefbff},
            new[]{0xfff7cd,0xffdaae,0xf7a8a8,0xc77aa3,0x955a95,0x55356c,0x2b194d,0xff884f,0xffe28e},
            new[]{0xf1feff,0xc3e6ff,0x9cbefa,0x737eda,0x4959ae,0x2f347b,0x161741,0xff9150,0xffe38d}
        };
        static readonly string[] Altocumulus={
            "                      aaaa",
            "                aa  aaaaaaaa",
            "               aaaaaaaaaaaaaa",
            "      aaa   aaaaaaaaaaaaaabaaaaa",
            "     aaaaaaaaaaabaaaaaaaabbbbaaaa",
            "  aaaaaaabaaabbbbbbaaaabbbbbbbbbbaaa   aa",
            "aaaaabbbbbbbbbbbbbbbbbbbbbbbbbbbbbbaaaaaaaa",
            "          cccccccccccccccbbbbbb",
            "                    cccccccc"
        };
        static readonly int[] Quasars={
            4,6, 8,21, 17,2, 38,14, 47,3, 61,19, 75,5, 83,23, 89,30, 82,16,
            100,24, 112,6, 118,14, 133,10, 147,4, 165,14, 174,23, 182,8, 187,19,
            19,36, 53,37, 66,38, 105,32, 179,32, 125,19
        };
        static int SkyDust(int x,int y){
            int n=x*3197+y*6971;
            n=unchecked((n^(n>>7))*13776391);
            return (n^(n>>15))&255;
        }
        // Two bands of stardust wind around the dark rift of the Milky Way.
        void MilkyWay(int f){
            for(int y=0;y<42;y++){
                int x0=145-y*2+(int)(3*Math.Cos(y*.22)),width=y>34?17:26;
                for(int x=x0-width;x<=x0+width;x++){
                    int n=SkyDust(x,y),v=SkyDust(x/4,y/3);
                    int d=x-x0;
                    int b=16-Math.Abs(d)/2+v/47+n/51;
                    if(d>0&&d<7)b-=7;
                    if(d<0&&d>-5)b-=4;
                    b-=Math.Max(0,87-x)/2;
                    if(y>32)b-=y-32;
                    if(b<9)continue;
                    int color=b<14?0x474399:b<18?0x6757bf:b<21?0x9374d8:b<23?0xd190e9:0xffc7ed;
                    P(x,y,FujiTint(pixels[y*Width+x],color,Math.Min(16,b-6)));
                    if(n>248)P(x,y,n>252?0xffe4fd:0xbebffe);
                }
            }
            for(int i=0;i<142;i++){
                int x=(i*181+3)%192,y=2+SkyDust(i,387)%37;
                bool quiet=x<81&&y<36;
                int t=(f+5*i)%24;
                P(x,y,quiet?0x464886:t<5?0xe0f7ff:t<12?0x93ade3:0x7779c5);
            }
            for(int i=0;i<Quasars.Length;i+=2){
                int x=Quasars[i],y=Quasars[i+1],t=(f+7*i)%48;
                if(x<81&&y<35){P(x,y,0x838ad4);continue;}
                int shine=i%6==0?0xffda9a:0xbef3ff;
                if(t<10||i%10==0){
                    H(x-1,x+1,y,shine);V(x,y-1,y+1,shine);
                    if(t<5){P(x,y-2,shine);P(x,y+2,shine);}
                }
                P(x,y,0xfff8ff);
            }
            if(f>=14&&f<24){
                int n=f-14;
                for(int j=Math.Max(0,n*4-14);j<=Math.Min(26,n*4);j++)
                    P(126-j,j*2/3,FujiTint(0xfaffff,0x545299,n*4-j));
                if(n<=6)P(126-4*n,1+n*8/3,0xffffff);
            }
        }
        static readonly ChineseLunisolarCalendar SkyCalendar=new ChineseLunisolarCalendar();
        static double MoonAngle(DateTime date){
            // Approximate the phase from the local lunar day, rescaling short months.
            var cal=SkyCalendar;
            if(date<cal.MinSupportedDateTime||date>cal.MaxSupportedDateTime)return Math.PI;
            int days=cal.GetDaysInMonth(cal.GetYear(date),cal.GetMonth(date));
            return (cal.GetDayOfMonth(date)-1)*2*Math.PI/days;
        }
        void ObservatorySky(int phase,int f,DateTime date){
            int[] c=ObservatoryAir[phase];
            bool night=phase==3;
            int sx=95,sy=phase==0?28:phase==2?32:11;
            for(int y=0;y<=54;y++){
                int k=Math.Min(48,y/3*3);
                int sky=k<24?FujiTint(c[0],c[1],k*2/3):FujiTint(c[1],c[2],(k-24)*2/3);
                H(0,191,y,sky);
                if(phase==2||phase==0){
                    for(int x=0;x<Width;x++){
                        int dist=Math.Abs(x-sx)+Math.Abs(y-sy)*2;
                        int sun=Math.Max(0,9-dist/6);
                        int tint=sky;
                        if(phase==2){
                            int shade=Math.Min(12,Math.Max(0,(y-20)*3/4));
                            int left=Math.Min(16,Math.Max(0,(106-x)/2));
                            shade=shade*left/16;
                            tint=FujiTint(sky,c[0],shade);
                            sun=sun*(16-left)/16;
                        }
                        P(x,y,FujiTint(tint,c[3],sun));
                    }
                }
            }
            if(night)MilkyWay(f);
            double a=night?MoonAngle(date):0;
            double tilt=Math.Cos(a)*(a>Math.PI?-1:1);
            for(int dy=-10;dy<=10;dy++){
                int r=(int)Math.Sqrt(115-dy*dy);
                for(int x=sx-r;x<=sx+r;x++){
                    int y=sy+dy,bg=pixels[y*Width+x];
                    P(x,y,FujiTint(bg,c[3],night?2:4));
                }
                if(Math.Abs(dy)>6)continue;
                r=(int)Math.Sqrt(44-dy*dy);
                if(night){
                    for(int dx=-r;dx<=r;dx++){
                        bool light=a>Math.PI?dx<r*tilt:dx>r*tilt;
                        int lunar=light?(dx*dx+dy*dy<32?0xfffee2:0xffdfa2):
                            (dx*dx+dy*dy<32?0x39396e:0x737ec2);
                        P(sx+dx,sy+dy,lunar);
                    }
                }else H(sx-r,sx+r,sy+dy,dy<2?0xffffdc:0xffec9d);
            }
            int drift=(int)Math.Round(4*Math.Sin(f*Math.PI/24));
            if(!night){
                Sprite(124+drift,8,Altocumulus,"abc",c[4],c[5],c[6]);
                Sprite(165+drift,23,Altocumulus,"abc",c[4],c[5],c[6]);
                Sprite(56+drift,34,Altocumulus,"abc",c[4],c[5],c[6]);
                Sprite(-8-drift,32,Altocumulus,"abc",c[4],c[5],c[6]);
                H(89+drift,111+drift,22,c[5]);H(98+drift,118+drift,21,c[4]);
                H(115+drift,120+drift,12,c[4]);H(156+drift,178+drift,18,c[4]);
                H(82+drift,97+drift,31,c[4]);H(102+drift,111+drift,31,c[5]);
            }else{
                H(36+drift,64+drift,38,c[5]);H(68+drift,81+drift,38,c[5]);
                H(102-drift,118-drift,35,c[4]);H(96-drift,103-drift,36,c[5]);
            }
        }

        static readonly int[] PeakLine={
            0,40,12,37,16,38,25,36,39,42,48,38,58,41,69,39,82,43,
            96,40,104,42,119,33,132,38,143,34,160,40,178,32,183,34,191,30
        };
        static readonly int[] LowRidge={
            0,41,13,39,25,42,34,43,43,46,55,43,64,46,78,47,94,45,
            103,44,110,41,113,41,128,36,142,38,160,45,172,39,191,36
        };
        static readonly int[] ValleyRim={
            0,46,17,43,27,46,33,46,40,49,45,47,60,52,72,51,88,53,106,45,128,44,145,43,160,46,191,40
        };
        static int Contour(int[] path,int x){
            int i=2;
            while(i<path.Length-2&&x>path[i])i+=2;
            return path[i-1]+(x-path[i-2])*(path[i+1]-path[i-1])/(path[i]-path[i-2]);
        }
        static readonly int[] RiverBend={65,71,77,74,66,57,51,49,52,61,72,79,82,80,71,58};
        void Valley(int phase,int f){
            int[] c=ObservatoryVale[phase];
            bool lit=phase!=1;
            for(int x=0;x<Width;x++){
                int n=SkyDust(x,261);
                int peak=Contour(PeakLine,x)-n/201;
                int low=Contour(LowRidge,x);
                int rim=Contour(ValleyRim,x)-n/153;
                V(x,peak,low,c[0]);V(x,low,rim,c[1]);V(x,rim,67,c[2]);
                if(n<108)P(x,peak,FujiTint(c[0],c[4],6));
            }
            // The skyline is broken into a few distinct neighbourhoods.
            // Narrow highlights on the sunny side become lit windows at night.
            for(int row=0;row<3;row++){
                for(int x=14;x<120;){
                    int n=SkyDust(x,row+182),w=2+n%4;
                    int y=49+row*4+n%3+Math.Abs(70-x)/20-n/110;
                    if(row==0&&(x==66||n>239))y-=3;
                    Box(x,y,w,64-y,c[5+row/2]);V(x+w-1,y,64,c[6]);
                    H(x,x+w-2,y,lit?c[5]:c[4]);
                    if(n%4==0)V(x+1,y-2,y,c[6]);
                    if(n>230)P(x+1,y-3,c[4]);
                    for(int h=y+1;h<Math.Min(y+6,63);h+=2){
                        if(SkyDust(h,x)<154)P(x,h,n%5==0?c[7]:c[4]);
                        if(w>3&&SkyDust(x,h)<94)P(x+2,h,c[7]);
                    }
                    x+=w+n%2;
                }
            }
            for(int y=59;y<=67;y++){
                if(y>=62)H(0,125,y,c[6]);
                for(int x=6;x<118;x++){
                    int n=SkyDust(x,y);
                    if(n<62)P(x,y,lit?(n%3==0?c[7]:c[4]):c[5]);
                }
            }
            // A curving river catches a ribbon of reflected light.
            int[] bend=RiverBend;
            for(int i=1;i<bend.Length;i++){
                int x=Math.Min(bend[i-1],bend[i]),y=52+i;
                int b=Math.Max(bend[i-1],bend[i])+i/2;
                H(x-2,b+2,y,c[3]);
                H(x,b,y,phase==1?0x75d5f3:phase==0?0xa08cca:phase==2?0xbc70aa:0x5663b5);
                int sparkle=(f/4+i*5)%12;
                if(i%3!=0)H(x+1,x+(b-x)/2,y,phase==2?0xffbf8b:c[7]);
                if(sparkle<=b-x)P(x+sparkle,y,c[7]);
                if(i>4)P(x-2,y,sparkle<4?c[7]:c[4]);
            }
            int[] v=ObservatoryMeadow[phase];
            for(int x=0;x<167;x++){
                int edge=x<40?49+x/3:x<72?55+x/6:73-(x-72)/3;
                int y=edge-SkyDust(x,940)/115;
                V(x,y,67,c[3]);
                if(x<65||x>87)V(x,y+5,67,v[1]);
            }
        }
        static readonly string[] Needles={
            "     e",
            "     d",
            "    edc",
            "    cdcb",
            "   ecdcb",
            "   ddcbbb",
            "  edcbbbba",
            "    ccbbb",
            "   ecdcbba",
            "  ecdccbbb",
            " edcdccbbba",
            " dcbbcbbaa",
            "   ecbbbab",
            "  edcccbbba",
            " dccbcbbbbba",
            "edccbbabbbbaa",
            "cbbbbbabbbba",
            "   bbaabb",
            "     aa"
        };
        void Fir(int x,int y,int[] c){
            Sprite(x,y,Needles,"abcde",c[0],c[1],c[2],c[3],c[4]);
        }
        void Ridge(int phase){
            int[] c=ObservatoryMeadow[phase];
            for(int x=0;x<Width;x++){
                int n=SkyDust(x,18);
                if(x<48){
                    int y=52+x/3-n/112;
                    V(x,y,67,c[1]);V(x,y+n%6,67,c[0]);
                    if(n<120)P(x,y,c[3]);
                }
                if(x<67)continue;
                int ground=x<125?68-(x-67)/4:x>171?50-(x-171)/4:54;
                ground-=n/112;
                V(x,ground,67,c[1]);
                V(x,ground,ground+1+n%3,c[3]);
                P(x,ground,c[5]);
                if(n%3==0)V(x,ground+5,67,c[2]);
            }
            Fir(-5,40,c);Fir(4,45,c);Fir(13,49,c);Fir(-2,49,c);
            Fir(181,26,c);Fir(171,37,c);Fir(185,34,c);
        }

        // Ribbed enamel shell, a pair of sliding shutters and the refractor.
        static readonly string[] Dome={
            "             fffffffffff",
            "          fffaaaaaaaaaacfff",
            "        ffaaaaaaaabbbbbccccff",
            "       faaaabaaaaabbbbbccccccf",
            "      faaabaaaaaabbbbbbbcdddccf",
            "     faabaaabbaabbbbbbbbccdddddff",
            "    faabaaaaabbabbbbbbbbcccdddddde",
            "   faabaaaabbbbcbbbbbbbbbccddddddde",
            "  faabaaaabbbbbcbbbbbbbbbcccddddede",
            "  fabaaaabbbbbbcbbbbbbbbbcccddddedee",
            " fabaaaabbbbbbbcbbbbbbbbccccdddeedee",
            " fabaaabbbbbbbbcbbbbbbbccccddddeedee",
            "fabaababbbbbbbbcbbbbcccccccddddeedeee",
            "fababbbbbbbbbbbcccccccccccdddddeeedef",
            "fabbcbbbbbbbbbbdcccccccccdddddeeeddef",
            "fabbcbbbbbbcccccdddccccdddddddeeeddef",
            "fabccbbccccccccdddddddddddddeeeeeedef",
            "fbbcccccdddddddddeeeeeeeeeeeeeeeeeeff",
            "fccccdddddddeeeeeeeeeeeefffffffffffff"
        };
        static readonly string[] Shutter={
            "           ff",
            "         ffee",
            "       ffeeeg",
            "      feegggg",
            "     feeggggg",
            "    feegggggg",
            "   feeggggggg",
            "  feegggggggg",
            "  feggggggggg",
            " feeggggggggg",
            " fegggggggggg",
            "feegggggggggg",
            "feggggggggggg",
            "feggggggggggg",
            "feggggggggggg",
            "feggggggggggg",
            "feggggggggggg",
            "feggggggggggg",
            "fffffffffffff"
        };
        static readonly string[] Refractor={
            "   ggggg",
            "  gttccwwg",
            " gtwtbcbwwgg",
            "gtwbbcbceggagg",
            "gtcbbbcdfgaaaagg",
            "gtbccbdfgaaaaawwg",
            "gabcdddfgbbbbwweagg",
            "gwccddffgcccgwtgaabgg",
            " gwtffgfgeegftgabbgtwg",
            "  gwgggfgggffgbbcgwtggg",
            "   gggffggggggccgwtgeccgg",
            "      gggggggggfftgeecceg",
            "               gggfeeefgg",
            "                 gggffgg",
            "                    gg"
        };
        void Cupola(int[] c,int phase,bool opening){
            int x=130,y=22;
            Sprite(x,y,Dome,"abcdefg",c[0],c[1],c[2],c[3],c[4],c[5],c[6]);
            if(phase>=2){
                int gap=opening?5:0;
                Sprite(x+2+gap,y,Shutter,"efg",c[4],c[5],c[6]);
                V(x+15,y+1,y+17,c[0]);V(x+16,y+1,y+17,c[2]);V(x+17,y+2,y+17,c[4]);
                Box(x+7+gap,y+15,6-gap,3,c[5]);
                if(!opening){
                    Sprite(110,20,Refractor,"abcdefgtw",c[0],0xbafaff,0x65b5de,0x4280c6,c[4],c[5],c[6],0xe69848,0xffdf75);
                    H(133,140,32,c[2]);H(133,140,33,c[4]);V(137,33,36,c[4]);V(138,33,36,c[2]);
                    P(113,23,0xffffff);P(112,24,0xffffff);
                }
            }
            // A few curved seams catch the light on the enamel shell.
            Line(156,25,159,30,c[3]);Line(159,31,160,37,c[3]);V(160,37,39,c[4]);
            if(phase<=1){
                Line(142,25,139,29,c[1]);Line(139,29,137,35,c[2]);V(137,35,38,c[2]);
                H(145,147,24,c[0]);P(141,27,c[0]);
            }
            // Raised platform and the rounded base of the dome.
            Box(128,40,41,3,c[6]);H(129,167,40,c[4]);H(129,144,40,c[1]);
            Box(131,43,35,12,c[6]);Box(132,43,33,10,c[3]);Box(132,43,8,10,c[1]);
            Box(140,43,13,10,c[2]);Box(158,43,7,10,c[4]);Box(162,43,3,10,c[5]);
            H(132,164,43,c[4]);H(132,145,44,c[2]);
            for(int i=133;i<165;i+=5){
                int w=i==163?1:i==133?2:3;
                Box(i,45,w,5,c[6]);Box(i,46,w,3,c[7]);
                H(i,i+w-1,47,c[8]);P(i,46,c[8]);H(i,i+w-1,50,c[4]);
            }
            Box(129,53,39,3,c[5]);H(129,153,53,c[2]);H(130,168,55,c[6]);
            // Equipment shed with a lit door and folded roof.
            Box(153,48,22,9,c[6]);Box(154,49,20,7,c[4]);Box(155,49,10,7,c[3]);
            Box(156,50,5,7,c[6]);Box(157,51,3,5,c[7]);Box(157,51,3,2,c[8]);
            Box(166,50,6,4,c[6]);Box(167,51,4,2,c[7]);P(169,52,c[8]);
            for(int i=0;i<5;i++){
                H(156-i,171+i,44+i,c[5]);H(156-i,161-i,44+i,c[1]);
                H(159-i,167+i,44+i,c[3]);
            }
            H(151,176,48,c[6]);H(155,171,44,c[1]);
            V(171,40,45,c[5]);V(172,40,44,c[6]);P(170,40,c[0]);
            // Safety rail along the cliff, with a ladder and a handrail.
            for(int i=116;i<=151;i+=5)V(i,49,54,c[6]);
            H(116,151,49,c[5]);H(116,150,51,c[5]);H(116,135,49,c[0]);
            Box(114,54,38,3,c[6]);H(114,142,54,c[1]);H(117,142,55,c[4]);
            for(int i=0;i<4;i++){H(144-i*2,152-i*2,55+i,c[1]);P(143-i*2,55+i,c[5]);}
        }
        void ObservatoryPath(int[] c,int f){
            for(int i=0;i<10;i++){
                int x=i<4?145+i*3:154-(i-4)*5,w=5+i;
                H(x-w,x+w,58+i,c[3]);H(x-w,x,58+i,c[4]);
                H(x-w,x-w+2,58+i,c[5]);H(x+w-1,x+w+3,58+i,c[0]);
                if(i%2==0)H(x-1,x+3,58+i,c[5]);
            }
            Fir(174,43,c);Fir(182,42,c);Fir(184,47,c);
            for(int x=75;x<Width;x++){
                int n=SkyDust(x,984);
                int y=x<122?68-(x-75)/8:x>153?67-(x-153)/5:71;
                if(x>=113&&x<=134)y+=3;
                y-=n/55;
                V(x,y,67,c[0]);V(x,y,y+2,c[1]);P(x,y,c[3]);
                if(n<101){
                    int wind=(f+x)%48;
                    int a=wind<5?1:wind>27&&wind<34?-1:0;
                    V(x,y-2,y,c[3]);P(x+a,y-3,c[5]);P(x+a+1,y-3,c[6]);
                    P(x-1,y-1,c[4]);
                }
            }
        }
        void Observatory(int f,int phase,DateTime date){
            f%=48;
            bool opening=phase==4;
            if(opening)phase=2;
            ObservatorySky(phase,f,date);
            Valley(phase,f);
            Ridge(phase);
            Cupola(ObservatoryEnamel[phase],phase,opening);
            ObservatoryPath(ObservatoryMeadow[phase],f);
        }
    }
}
