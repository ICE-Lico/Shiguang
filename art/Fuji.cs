using System;

namespace Shiguang
{
    partial class PixelArt
    {
        // Dawn, noon, dusk and moonlight. The skyline, water and blossoms
        // share each palette so even the reflection changes with the light.
        static readonly int[][] FujiLight={
            new[]{
                0xe3bde8,0xffd1d1,0xffedbc,0xfffcdf,0xffcbac,0xffae7b, // sky, clouds and sun
                0xfff6df,0xffcbac,0xdbb6d5,0xc79ac0,0x9f87bd,0x7974ac,0x66669a, // summit to foot
                0xaea0c4,0x797fa9,0x555e89,0x839dd0,0xffe7c0,0xfffaea, // hills and water
                0x503451,0x98536a,0xc45680,0xf47893,0xffacc0,0xffd5d3,0xfff3dc,0xffcf73
            },
            new[]{
                0x79cdff,0xa9e1ff,0xe3fff8,0xfffefa,0xdff3ff,0xffdf6d,
                0xfffef7,0xc5edff,0x93c5fa,0x84aedf,0x6692d1,0x4a72b8,0x3b5998,
                0x91c4db,0x558db0,0x36688f,0x42b7db,0xa6ecf0,0xf1fffe,
                0x553449,0x995163,0xcb4974,0xf3739e,0xffa7c5,0xffd1df,0xfff4f1,0xffc04c
            },
            new[]{
                0xb19bdf,0xffb0be,0xffce86,0xffdfbc,0xffac99,0xff794f,
                0xffefc5,0xffac8a,0xe28bbb,0xd179aa,0x9c689f,0x685594,0x534382,
                0xca7ca2,0x865382,0x4d3a73,0x986bc1,0xffb293,0xffebaa,
                0x45244d,0x8f4259,0xbf426c,0xe65986,0xff959d,0xffc1ac,0xffe5b6,0xffb546
            },
            new[]{
                0x1d2457,0x303b76,0x8a7dbf,0x6f7ec6,0x4c58a2,0xfffbd9,
                0xe7faff,0xb2ccff,0x879aeb,0x6678c5,0x4358ac,0x303e86,0x272f6b,
                0x515294,0x343870,0x202450,0x253d8a,0x697dc1,0xceeeff,
                0x211b44,0x4c326a,0x704285,0x9753a2,0xc477c4,0xe4a5db,0xffe3f4,0xffdeb0
            }
        };

        static int FujiTint(int a,int b,int t){
            // t is the weight of b in sixteenths.
            int u=16-t;
            return ((((a&0xff00ff)*u+(b&0xff00ff)*t)>>4)&0xff00ff)
                |((((a&0xff00)*u+(b&0xff00)*t)>>4)&0xff00);
        }

        static readonly string[] Vapor={
            "         aaaaa",
            "       aaaaaaaaa     aaa",
            "     aaaaaaaaaaaaaaaaaaaaaa",
            "  aaaaaaaaaaaaaabbaaaaaaaaaaa",
            "aaaabbbbbbbaabbbbbbbbbbbaaaaaaaaaaa",
            "       bbbbbbbbbbbb         bb"
        };
        static readonly int[] SkyStars={
            83,3, 100,7, 113,11, 122,4, 135,15, 90,22, 115,8, 126,26, 7,36, 39,36, 78,34, 154,36
        };

        void FujiSky(int[] c,int phase,int f,double angle){
            for(int y=0;y<44;y++){
                int tint=y<24?FujiTint(c[0],c[1],y/6*4):FujiTint(c[1],c[2],(y-24)/4*4);
                H(0,191,y,tint);
            }
            int sy=phase==0?21:phase==2?24:10,sx=phase==0||phase==2?89:90;
            for(int y=-10;y<=10;y++){
                int outer=(int)Math.Sqrt(110-y*y);
                int glow=FujiTint(pixels[(sy+y)*Width+sx],c[5],phase==3?2:4);
                H(sx-outer,sx+outer,sy+y,glow);
                if(Math.Abs(y)>6)continue;
                int inner=(int)Math.Sqrt(43-y*y);
                int sun=phase==3?c[5]:FujiTint(c[5],c[6],y>2?0:y>-1?5:10);
                H(sx-inner,sx+inner,sy+y,sun);
                if(phase==3&&y<=0&&y>-6)H(sx+inner-1,sx+inner,sy+y,0xffedb4);
            }
            if(phase==3){
                H(sx-3,sx-2,sy+2,0xffedbf);H(sx-3,sx-1,sy+3,0xffedbf);
                P(sx+3,sy+1,0xffedbf);H(sx-1,sx,sy-4,0xffedbf);
                for(int i=0;i<SkyStars.Length;i+=2){
                    int x=SkyStars[i],y=SkyStars[i+1],spark=(f+5*i)%24;
                    if(spark<4){H(x-1,x+1,y,c[8]);V(x,y-1,y+1,c[8]);}
                    P(x,y,spark<12?c[6]:c[3]);
                }
            }
            int wind=(int)Math.Round(4*Math.Sin(angle));
            Sprite(31+wind,34,Vapor,"ab",c[3],c[4]);
            Sprite(77+wind,25,Vapor,"ab",c[3],c[4]);
            Sprite(112-wind,8,Vapor,"ab",c[3],c[4]);
            H(16+wind,28+wind,36,c[3]);H(65+wind,84+wind,34,c[3]);
            H(116-wind,123-wind,15,c[4]);H(82+wind,87+wind,24,c[3]);
            H(77-wind,80-wind,20,c[3]);
        }

        // The snowline follows the gullies of the cone. Leading spaces are
        // transparent, the blue slits below the crater are exposed rock.
        static readonly string[] Summit={
            "                    aa   aaa a",
            "                   aaaaaaaaabbb",
            "                  aaaaaabbbabbcc",
            "                 aabaaabbcabbbbcc",
            "                aaabaabacbbabbbbcc",
            "               aabaaabbacbbbbbccacc",
            "              aabaabbcabbbbcabccbaac",
            "            aaababbbcaabbcbccccbcbccc",
            "           aaabbbbdcaabbccbcacbcacccbbc",
            "         aaabbbbdcbabbcdccfbccbccbccccbc",
            "        aabdbbdbcbabbddbcffbcceccfbccfcbcc",
            "      aabddbdebccabdddbcefbcceecfffbcffcccbc",
            "    aabdddbdedccbbdddeceeecceefcfffbccfffcccc",
            "  abdddddbdedcbdbdddeceeeceeeffcffgffbcfffffcc",
            " bdddeeeddeebddbddddeeeeefeefffffgggffffcffffffc",
        };
        static readonly int[] FujiFoot={25,27,29,31,34,37,41,45,50,56,63,69,76};
        void Mountain(int[] c,double angle){
            Sprite(80,16,Summit,"abcdefg",c[6],c[7],c[8],c[9],c[10],c[11],c[12]);
            for(int i=0;i<FujiFoot.Length;i++){
                int y=31+i,r=FujiFoot[i];
                H(104-r,104+r,y,c[11]);
                H(104-r,92-i,y,c[9]);
                H(94-2*i,108+i/2,y,c[10]);
                H(82-2*i,85-2*i,y,c[10]);
                H(96-i,101-i/2,y,c[9]);
                H(113+i,116+i*2,y,c[12]);
                H(121+i*2,121+i*3,y,c[10]);
                if(i<6){P(91-i*2,y,c[7]);P(100-i,y,c[8]);}
            }
            int w=(int)Math.Round(3*Math.Cos(angle));
            Sprite(129+w,28,Vapor,"ab",c[3],c[4]);
            H(113+w,139+w,35,c[4]);H(118+w,129+w,34,c[3]);
            H(37-w,82-w,38,c[3]);H(60-w,76-w,37,c[3]);H(86-w,94-w,38,c[4]);
            H(100+w,122+w,41,c[13]);
        }

        // Layered headlands dissolve into a light strip just above the lake.
        static readonly int[] FarBank={0,34,12,36,21,35,35,40,47,37,57,39,62,39,94,45,123,43,140,39,148,39,166,33,191,38};
        static readonly int[] NearBank={0,40,17,38,23,37,34,39,41,42,50,40,60,42,76,44,133,44,151,41,172,39,180,35,191,39};
        void Bank(int[] path,int col,bool trees){
            for(int i=2;i<path.Length;i+=2){
                int l=path[i-2],r=path[i],top=path[i-1];
                for(int x=l;x<r;x++){
                    int y=top+(x-l)*(path[i+1]-top)/(r-l);
                    if(trees&&y<43)y-=((x*33+x*x)%17)/8;
                    V(x,y,43,col);
                }
            }
        }

        void FujiWater(int[] c,double angle){
            Bank(FarBank,c[13],false);
            Bank(NearBank,c[14],true);
            H(0,75,43,c[15]);H(150,191,43,c[15]);
            // Compress the mirrored cone to fit the shallow viewing angle.
            for(int y=0;y<24;y++){
                int from=43-(y*5)/4;
                int offset=(int)Math.Round((y+12)*.072*Math.Sin(y*2+angle*2));
                int water=FujiTint(c[17],c[16],(y/4)*3);
                int tint=y%4==1?10:y<4?5:7;
                for(int x=0;x<Width;x++){
                    int xx=Math.Max(0,Math.Min(191,x+offset));
                    P(x,44+y,FujiTint(pixels[from*Width+xx],water,tint));
                }
            }
            H(27,87,44,c[17]);H(97,116,44,c[13]);H(121,165,44,c[17]);
            for(int i=0;i<52;i++){
                double t=angle*2+2.74*i;
                int y=45+i*13%22,x=(i*89+17)%192+(int)(2*Math.Sin(t));
                int width=1+i%6+(int)Math.Round(2*Math.Cos(t));
                H(x,x+width,y,i%5==0?c[18]:i%3==0?c[16]:c[17]);
            }
        }
        // An old cherry bough enters from the right. Narrow stems are
        // visible between banks of flowers and disappear into their shade.
        static readonly string[] Sakura={
            "       pp    pp",
            "  pp  pwwpp ppwwp",
            " pwwpppwwwpppwwwwp",
            "ppwppwwpppppppwwpps",
            " ppppppppspppspppss",
            "  ppwwppsssspsssssss",
            "pppppppsspspppsssds",
            " spspsssppppppssdd",
            "  ssssddpsspssssdd",
            "   dd   sssddd  s",
            "          dd"
        };
        static readonly string[] SakuraTip={
            " ppp  wpp",
            " pwwppwwwp",
            "ppwpppppss",
            " pppwwpssdd",
            " sspppssdd",
            "  sssdds",
            "    d"
        };
        static readonly string[] Blossom={
            "   ww",
            "ww pp ww",
            "wppppppw",
            " ppddpp",
            "  pdyp",
            " wppppp",
            " wpsspp",
            "  s  ss"
        };
        static readonly string[] LargeBlossom={
            "    wpw",
            "   wwpww",
            " ww ppp ww",
            "wppwpdpppww",
            "wpppydypppw",
            " pspdyddps",
            "  dsppppd",
            "  wpppppw",
            " wppsspspw",
            "  psd ssps",
            "   d   sd"
        };

        static readonly int[] Twigs={
            194,39,179,28,7, 179,28,164,26,5, 164,26,149,17,3, 149,17,128,17,2,
            183,32,177,18,4, 177,18,163,8,3, 163,8,139,3,2, 173,17,187,3,2,
            168,27,158,31,2, 158,31,151,39,1, 157,29,141,27,1, 145,18,132,28,1,
            188,34,177,43,2, 177,43,163,46,1,
            -4,63,10,53,5, 10,53,18,42,3, 10,53,29,49,3, 29,49,42,52,1, 19,50,31,40,1,
            -2,67,24,57,3, 24,57,39,61,2, 39,61,58,58,1
        };
        static readonly int[] BackClusters={
            169,17, 181,22, 151,16, 172,24, 177,35, 20,45, 7,49, 18,53
        };
        static readonly int[] FrontClusters={
            175,-3, 152,3, 139,-4, 161,-5, 176,12, 135,9, 123,13, 140,21, 153,31, 163,38,
            -9,46, 0,39, 13,39, 5,63, 32,56, 40,61, 18,62
        };
        static readonly int[] Buds={
            124,6, 120,21, 130,28, 144,28, 143,35, 155,34, 176,43, 161,46, 127,0,
            27,38, 36,48, 49,56, 58,54, 49,64, 1,61
        };
        static readonly int[] Flowers={
            174,4, 154,15, 167,22, 179,22, 138,21, 129,15, 152,29, 183,33, 123,24,
            14,42, 24,45, 6,46, 19,53, 43,57, 35,51
        };
        void BlossomLayer(int[] clusters,int[] c){
            for(int i=0;i<clusters.Length;i+=2)
                Sprite(clusters[i],clusters[i+1]+3,Sakura,"wpsd",c[23],c[22],c[21],c[20]);
            for(int i=0;i<clusters.Length;i+=2){
                int shade=i%8==0?1:0;
                Sprite(clusters[i],clusters[i+1],Sakura,"wpsd",c[25-shade],c[24-shade],c[23-shade],c[22-shade]);
            }
        }
        void Cherry(int[] c){
            BlossomLayer(BackClusters,c);
            for(int i=0;i<Twigs.Length;i+=5){
                int a=Twigs[i],b=Twigs[i+1],d=Twigs[i+2],e=Twigs[i+3];
                for(int j=0;j<Twigs[i+4];j++)Line(a,b+j,d,e+j,j==1?c[20]:c[19]);
            }
            BlossomLayer(FrontClusters,c);
            for(int i=0;i<Buds.Length;i+=2)Sprite(Buds[i],Buds[i+1],SakuraTip,"wpsd",c[25],c[24],c[23],c[22]);
            for(int i=0;i<Flowers.Length;i+=2)Sprite(Flowers[i],Flowers[i+1],Blossom,"wpsdy",c[25],c[24],c[23],c[21],c[26]);
            Sprite(173,37,LargeBlossom,"wpsdy",c[25],c[24],c[23],c[21],c[26]);
            Sprite(24,53,LargeBlossom,"wpsdy",c[25],c[24],c[23],c[21],c[26]);
        }

        static readonly int[] Drifts={
            133,25,90,59,0, 150,34,114,63,12, 165,22,142,54,23, 173,40,161,65,37,
            35,43,58,49,14, 125,17,66,60,30, 53,57,76,65,5
        };
        void Flutter(int f,int[] c){
            for(int i=0;i<Drifts.Length;i+=5){
                int t=(f+Drifts[i+4])%48;
                int x=Drifts[i+2],y=Drifts[i+3];
                if(t<36){
                    int k=36-t;
                    x+=((Drifts[i]-x)*k)/36+(int)Math.Round(Math.Sin(t*Math.PI/12)*4);
                    y+=((Drifts[i+1]-y)*k)/36+(int)Math.Round(Math.Sin(t*Math.PI/9)*1.35);
                    P(x,y,c[24]);P(x,y+1,c[22]);
                    if(t%12<8){P(x+1,y,c[25]);P(x+1,y+(t%12<4?-1:1),c[23]);}
                }else{
                    int w=(t-36)/2+1;
                    P(x-1,y,c[23]);P(x,y,c[25]);
                    if(t<46){
                        H(x-w-1,x-w,y,c[18]);H(x+w,x+w+1,y,c[18]);
                        if(w>1&&w<5){H(x-w+2,x+w-2,y+1,c[17]);H(x-w+1,x+w-1,y-1,c[17]);}
                    }
                }
            }
        }
        void Fuji(int f,int phase){
            f%=48;
            int[] c=FujiLight[phase];
            double angle=f*Math.PI/24;
            FujiSky(c,phase,f,angle);
            Mountain(c,angle);
            FujiWater(c,angle);
            Cherry(c);
            Flutter(f,c);
        }
    }
}
