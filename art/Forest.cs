using System;

namespace Shiguang
{
    partial class PixelArt
    {
        // The little lodge on the far side of the lake. One palette per time of day.
        private bool FNight;
        private int FC(int day, int evening) { return FNight ? evening : day; }

        private static readonly string[] FCloudRows = {
            "             aaaaa",
            "           aaaaaaaa",
            "          aaaaaaaaaa",
            "      aaaaaaaaaaaaaaa   aaa",
            "    aaaaaaaaaaaaaaaaaaaaaaaaa",
            "   aaaaaaaaaaaaaaaaaabaaaaaaaa      aa",
            " aaaaaaabaaaaaaaaaabbbbbaaaaaaaaaaaaaaa",
            "aaaabbbbbbbbbbbbbbbbbbbbbbbbbbbaaaaaaaaaa",
            "   ccccccccccbbbbbbbbbbbbbbbbbbbbb",
            "                    cccccccccc"
        };
        private static readonly string[] FCrescent = {
            "     aaa",
            "   abba",
            "  abba",
            " abba",
            " abba",
            "abbba       a",
            "abbba      ab",
            "abbbba    abb",
            " abbbbaaaabba",
            " abbbbbbbbbad",
            "  abbbbbbbaad",
            "   aabbbbaad",
            "     aaaadd",
        };
        private static readonly int[] FSun = {2,4,5,5,6,6,6,6,6,5,5,4,2};
        private static readonly int[] FHalo = {3,5,6,7,8,8,9,9,9,9,9,9,9,9,9,8,8,7,6,5,3};
        private static readonly int[] FStars = {
            102,4, 122,5, 128,13, 99,24, 117,25, 124,18, 137,21, 160,23, 181,22, 95,38, 5,38, 65,38
        };

        private void FSky(int frame)
        {
            Box(0,0,192,8,FC(0x81d8e8,0x233362));
            Box(0,8,192,9,FC(0x90e1ed,0x2a3c71));
            Box(0,17,192,8,FC(0xa4e8eb,0x33477e));
            Box(0,25,192,7,FC(0xb8efea,0x40558d));
            Box(0,32,192,6,FC(0xcdf4e8,0x5367a0));
            Box(0,38,192,5,FC(0xe2f9da,0x707aaf));
            Box(0,43,192,9,FC(0xfff7c7,0x9286b9));

            const int sx=111, sy=13;
            for(int i=0;i<FHalo.Length;i++)
                H(sx-FHalo[i],sx+FHalo[i],sy-10+i,FC(0xc6f3e6,0x40538c));
            if (FNight)
            {
                Sprite(sx-6,sy-6,FCrescent,"abd",0xffedaa,0xfffce0,0xd8b7a1);
                for(int i=0;i<FStars.Length;i+=2) {
                    int x=FStars[i],y=FStars[i+1], a=(frame+5*i)%24;
                    if(a<3) {
                        H(x-1,x+1,y,0x9fb7ea);
                        V(x,y-1,y+1,0xbad6fc);
                    }
                    P(x,y,a<12?0xfff1c4:0x95bcee);
                }
            }
            else
            {
                for(int i=0;i<FSun.Length;i++)
                    H(sx-FSun[i],sx+FSun[i],sy-6+i,i<10?0xffffde:0xffe283);
                for(int i=1;i<12;i++) {
                    int w=FSun[i]-1;
                    H(sx-w,sx+w,sy-6+i,i<5?0xffed78:i<9?0xffdf5d:0xffc94f);
                }
            }

            int drift=(int)Math.Round(3*Math.Sin(Math.PI*frame/24));
            int hi=FC(0xfffff4,0x6777ac), mid=FC(0xedfbeb,0x596ba7), lo=FC(0xd7f7ed,0x4e6199);
            Sprite(47+drift,37,FCloudRows,"abc",hi,mid,lo);
            Sprite(129+drift,17,FCloudRows,"abc",hi,mid,lo);
            Sprite(13+drift,37,FCloudRows,"abc",hi,mid,lo);
            H(112+drift,118+drift,35,hi);
            H(119+drift,123+drift,26,mid);
            H(59+drift,68+drift,39,hi);
        }

        // Broken ridgelines, painted with a long shoulder facing the sun.
        private static readonly int[] FFarRidge = {
            0,41, 6,43, 11,42, 17,39, 20,39, 31,44, 38,41, 41,42, 47,39, 50,39,
            57,42, 63,41, 75,39, 78,40, 86,37, 88,37, 94,39, 99,36, 104,36,
            113,31, 119,35, 128,33, 142,40, 154,35, 165,27, 170,31, 178,29, 188,25, 191,27
        };
        private static readonly int[] FCloseRidge = {
            0,45, 3,46, 15,48, 26,44, 31,45, 35,44, 50,48, 57,46, 62,47,
            72,42, 77,43, 81,40, 85,41, 98,36, 112,40, 126,35, 143,40, 156,38,
            169,35, 179,37, 191,32
        };
        private void FRidge(int[] vertices, int color)
        {
            for(int i=2;i<vertices.Length;i+=2) {
                int l=vertices[i-2], r=vertices[i], a=vertices[i-1], b=vertices[i+1];
                for(int x=l;x<=r;x++)
                    V(x,a+(b-a)*(x-l)/(r-l),52,color);
            }
        }

        private static readonly string[] FPeak = {
            "        aa",
            "       aaab",
            "      aababb",
            "     aaa bbab",
            "    ab a  a bb",
            "   a   a  a   b",
            "  a   a",
        };
        private static readonly int[] FGlints = {
            2,54,9, 13,56,12, 14,60,8, 22,58,6, 27,53,8, 37,55,9, 40,57,4, 44,59,8,
            54,55,3, 61,57,7, 63,53,4, 68,54,9, 75,56,3, 84,53,8, 82,55,7
        };
        private void FValley(int frame)
        {
            FRidge(FFarRidge, FC(0x9adfd9,0x455b93));
            Sprite(78,37,FPeak,"ab",FC(0xf3ffed,0xa1b4de),FC(0xc9eddf,0x778dbd));
            Sprite(157,27,FPeak,"ab",FC(0xf3ffed,0xa1b4de),FC(0xc9eddf,0x778dbd));
            FRidge(FCloseRidge, FC(0x6fc6bb,0x354e85));
            for(int x=0;x<192;x+=2) {
                int h = 4+((x*x*17+x*71)%29)/7;
                if (x>28&&x<65) h-=3;
                if (x>74) h+=3;
                int shade=FC(0x479d96,0x284575);
                V(x,53-h,52,shade);
                Box(x-1,55-h,3,h-2,shade);
            }

            Box(0,52,192,15,FC(0x63c4c5,0x3b6490));
            H(0,92,52,FC(0x98ded2,0x597aa1));
            Box(0,56,88,8,FC(0x54b7be,0x345680));
            for(int i=0;i<FGlints.Length;i+=3) {
                int k=(frame+5*i)%24;
                int x=FGlints[i]+(k<12?k:24-k)/4, y=FGlints[i+1], w=FGlints[i+2];
                H(x,x+w,y,FC(0x8dddce,0x6085aa));
                if(k<12) H(x+1,x+1+w/2,y,FC(0xebfff3,0xc9e3e7));
            }
        }

        public void Forest(int frame, bool night)
        {
            FNight=night;
            FSky(frame);
            FValley(frame);
            FMeadow();
            FLodge(frame);
            FGarden(frame);
            FLife(frame);
        }

        private static readonly string[] FPineTall = {
            "           e",
            "           b",
            "          ebc",
            "          abc",
            "         dbcbd",
            "        ebcbbd",
            "        accbccc",
            "       acbbccccc",
            "      ebbbcccdccd",
            "        bdccccd",
            "        bcccccd",
            "       ebbbccbbd",
            "      eabccbbcbbd",
            "      abcccaccbcd",
            "     ebcbbcccbcccd",
            "    ebbaacbbbccbccd",
            "   ebabccbbccdcddccd",
            "     cdccccdcddddd",
            "      dbcddcccddd",
            "      abcccbccbdd",
            "     ebbcbbbbbcccd",
            "    eabccbbbccbbccd",
            "    abbcbbccccccbcdd",
            "   ebcbbbccccbcccbcc",
            "  ebbaacccbbbbccdcccd",
            " ebaacccbbbccdcdddcddd",
            "    cdcdcccdcdccdd   d",
            "     cccdcdccbcddd",
            "    ebbbcccbcbbccdd",
            "   eabbcbbbbcccbbcdd",
            "   abbccbbbccbbbcbbd",
            "  ebbcbbbcccbbbcccccdd",
            " ebcbbacccbbbbccbcccdcd",
            "ebbaacccbbbccdcdddccddd",
            "   ccdcccdccdcdcdd  dd",
            "  cd  cd ddcedd ddd",
            "          gfh",
            "          ggh",
            "          ggh",
            "         gghhh",
            "         gh hh",
        };
        private static readonly string[] FPineShort = {
            "       a",
            "       b",
            "      abc",
            "      bbc",
            "     abbcd",
            "    abcbccd",
            "   acbccddcd",
            "     dcccc",
            "     bbbcd",
            "    abbccbd",
            "   abbcbcbcd",
            "  acbbcbbcccd",
            " abbcccccddccd",
            "   ddcdcddd",
            "   acbbcccdd",
            "  abbcbccbbcd",
            "  bbcbbcccbcd",
            " abbccbcccbccd",
            "abacbbbccdccbcd",
            " acccdcddcdcdd",
            "    dcdgdd d",
            "      gfh",
            "      ggh",
            "      ggh",
            "      ghh",
            "     gghhh"
        };

        private void FPine(int x,int foot,bool tall,bool back)
        {
            int a=back?FC(0x6db47c,0x406485):FC(0x80c452,0x338189);
            int b=back?FC(0x459678,0x31547a):FC(0x409c57,0x236075);
            int c=back?FC(0x2b7e71,0x2a4466):FC(0x23705a,0x1e405d);
            int d=back?FC(0x266360,0x21375c):FC(0x1d5050,0x192c51);
            var rows=tall?FPineTall:FPineShort;
            Sprite(x-(tall?11:7),foot+1-rows.Length,rows,"abcdefgh",a,b,c,d,
                FC(0xaccf58,0x50929f),FC(0xc38957,0x5a5170),FC(0x956045,0x383a5d),FC(0x583c3a,0x232540));
        }

        private static readonly int[] FShore = {
            0,58, 10,59, 18,59, 20,60, 25,60, 29,61, 50,61, 55,60, 63,60,
            66,59, 72,59, 76,58, 78,58, 82,57, 89,57, 93,56, 95,55, 99,55, 102,53, 192,53
        };
        private void FMeadow()
        {
            for(int i=0;i<FShore.Length-2;i+=2) {
                int h=FShore[i+1];
                for(int x=FShore[i];x<FShore[i+2];x++) {
                    V(x,h,67,FC(0x81be50,0x2a5a70));
                    V(x,h,h+2,FC(0xbcdc61,0x437883));
                }
            }
            Box(68,60,126,3,FC(0xbcdc61,0x437883));
            H(57,82,62,FC(0xbcdc61,0x437883));
            Box(15,63,118,2,FC(0xbcdc61,0x437883));
            H(19,65,65,FC(0xbcdc61,0x437883));
            H(77,119,56,FC(0x64a75b,0x2e5d75));
            Box(86,55,106,3,FC(0x558f50,0x234660));
            Box(90,57,102,2,FC(0x417d46,0x213c58));

            // Staggered groves framing the water at both edges.
            FPine(77,62,false,true);
            FPine(92,62,false,true);
            FPine(110,55,false,true);
            FPine(166,55,false,true);
            FPine(191,54,false,true);
            FPine(16,62,false,true);
            Box(0,60,21,3,FC(0x448547,0x22415d));
            Box(85,59,24,2,FC(0x448547,0x22415d));
            Box(160,58,32,4,FC(0x448547,0x22415d));
            FPine(2,62,false,false);
            FPine(105,61,true,false);
            FPine(177,60,true,false);
        }

        private static readonly string[] FFoyer = {
            "  bbbbb  ",
            " baaaaab ",
            "badllldab",
            "balldllab",
            "balldllab",
            "badddddab",
            "badddddab",
            "badcccdab",
            "badcdcdab",
            "badcdcgab",
            "badcdcdab",
            "badcccdab",
            "badddddab",
            "bbbbbbbbb"
        };
        private static readonly string[] FAttic = {
            "  bbb  ",
            " bldlb ",
            "blldllb",
            "bdddddb",
            "blldllb",
            " bldlb ",
            "  aaa  "
        };
        private static readonly string[] FChimney = {
            " bbbbbbb",
            "baaaaaccb",
            "bcccccccb",
            " bdddddb",
            " baccccb",
            " baaaccb",
            " bcccccb",
            " baacccb",
            " bcaaacb",
            " bcccccb",
            " baacccb",
            " bccaaab",
            "  bbbbb"
        };
        private static readonly string[] FSmokePuff = {
            "  aaa",
            " aaaaa",
            "aaaaaab",
            " baaab",
            "  bbb"
        };
        private void FSmoke(int frame)
        {
            for(int i=0;i<3;i++) {
                int phase=(frame+i*16)%48;
                int x=140-phase/3;
                int y=18-phase/4;
                int a=FC(0xf1fbfa,0x6373a2), b=FC(0xd8f5f3,0x4a5f97);
                if(phase<8) Box(x,y,2,2,b);
                else if(phase<20) {
                    Box(x-1,y,4,2,a);
                    H(x,x+1,y-1,a);
                    H(x,x+2,y+2,b);
                }
                else if(phase<34) Sprite(x-2,y-2,FSmokePuff,"ab",a,b);
                else if(phase<44) {
                    Box(x-1,y,5,2,b);
                    H(x,x+1,y-1,b);
                    P(x+5,y+2,b);
                }
                else H(x,x+3,y,b);
            }
        }

        private void FWindow(int x,int y,int light)
        {
            int trim=FC(0x512f2e,0x271e39);
            Box(x-1,y-1,9,10,FNight?0xb45537:0xf4bb62);
            Box(x,y,7,8,trim);
            Box(x+1,y+1,5,6,light);
            Box(x+1,y+1,5,2,FC(0x62b6cb,0xffba46));
            P(x+2,y+3,FC(0xfdfddc,0xfffbd5));
            P(x+4,y+5,FC(0xfdfddc,0xfffbd5));
            V(x+3,y+1,y+6,trim);
            H(x,x+6,y+3,trim);
            H(x-1,x+7,y+8,FC(0x7d3f2f,0x612f36));
            H(x-1,x+7,y+9,trim);
        }

        private void FLodge(int frame)
        {
            int edge=FC(0x562e2a,0x211d37), dark=FC(0x7b3c2d,0x39243a);
            int oak=FC(0xaf5c32,0x5e3438), cedar=FC(0xd17d3c,0x884738);
            int amber=FC(0xf29f4a,0xbc6738), gold=FC(0xffcb6d,0xdb8645);
            int glass=FC(0xaceaef,(frame/8)%3==1?0xffeb7e:0xffe26b);
            int shade=FC(0x387145,0x1f324a);
            Box(115,56,54,4,shade);
            H(119,164,60,shade);
            // Sawn logs with alternate projecting ends.
            Box(115,41,49,18,edge);
            for(int i=0;i<5;i++) {
                int y=43+i*3;
                H(116,138,y,amber);
                H(116,138,y+1,cedar);
                H(116,138,y+2,oak);
                H(140,162,y,oak);
                H(140,162,y+1,cedar);
                H(140,162,y+2,dark);
                Box(114,y,4,3,dark);
                Box(137,y,4,3,dark);
                Box(162,y,3,3,edge);
                H(115,116,y,amber);
                H(138,139,y,amber);
                H(163,163,y,cedar);
                P(115,y+1,oak);
                P(138,y+1,oak);
            }
            // Upper gable.
            for(int i=0;i<=13;i++) {
                int y=30+i;
                H(127-i,127+i,y,(i%3==0)?oak:i%3==1?amber:cedar);
            }
            Box(116,42,24,2,dark);
            H(116,138,43,oak);
            Box(140,42,24,3,dark);
            H(140,162,43,edge);
            Sprite(124,34,FAttic,"abld",gold,dark,glass,oak);
            Sprite(126,45,FFoyer,"bacdlg",edge,amber,oak,dark,glass,gold);
            FWindow(118,46,glass);
            FWindow(142,46,glass);
            FWindow(153,46,glass);

            // Terracotta shingles. Each successive course steps to the right.
            int tile=FC(0xd74a28,0x8b3b44), top=FC(0xff8750,0xb04e4a), burn=FC(0xa23026,0x572a3a);
            for(int i=0;i<16;i++) {
                int y=26+i, x=127+i;
                H(x,x+25,y,edge);
                H(x+1,x+24,y,i%3==0?burn:i%3==1?top:tile);
                if(i%3!=0) {
                    for(int j=0;j<4;j++) {
                        int tx=x+2+((i/3+1)%2)*2+j*6;
                        H(tx,tx+1,y,i%3==1?tile:burn);
                    }
                }
            }
            H(127,152,26,edge);
            H(128,152,27,FC(0xffaf50,0xbe624f));
            H(139,166,42,edge);
            H(139,165,41,burn);
            // Broad, contrasting fascia.
            for(int i=0;i<17;i++) {
                int y=26+i, x=127+i, z=127-i;
                V(z,y,y+3,edge);
                V(x,y,y+3,edge);
                P(z,y+1,gold);
                P(x,y+1,gold);
                P(z,y+2,cedar);
                P(x,y+2,cedar);
            }
            Sprite(136,20,FChimney,"abcd",FC(0xdec3a0,0x78607a),edge,FC(0x9b7161,0x58475e),dark);
            FSmoke(frame);
            Box(125,58,11,2,FC(0xd2af80,0x885543));
            H(124,136,60,FC(0x8e6647,0x643932));
            H(125,135,59,FC(0xf7d594,0xd78448));
        }

        private static readonly string[] FBushRows = {
            "      aaaa",
            "    aaaaabb  aa",
            "   aabbabbbcaaab",
            "  abbbbcbcabbabbc",
            " abccbbacbcbbcbcc",
            " bcccbcbcccbbcdddc",
            "cdddccccddcdddccd",
        };
        private static readonly string[] FReeds = {
            "   a    b",
            " a ab  ab   a",
            " b bb  b  ab",
            "  bbc cb ab",
            "  bcccbabcc ",
            " bcccccbbcb",
        };
        private void FBush(int x,int y)
        {
            Sprite(x,y,FBushRows,"abcd",FC(0xaac950,0x357681),FC(0x70b047,0x2c5e73),
                FC(0x388345,0x244562),FC(0x255f45,0x1c3654));
        }
        private void FGrass(int x,int y)
        {
            Sprite(x,y,FReeds,"abc",FC(0x8ec748,0x3a767e),FC(0x529a40,0x2d5866),FC(0x327843,0x223e58));
        }
        private void FFlower(int x, int y, bool coral)
        {
            V(x,y+1,y+3,FC(0x3e7b3e,0x1d455a));
            P(x-1,y+2,FC(0x3e7b3e,0x1d455a));
            int petals=coral?FC(0xfe6141,0xe36d5f):FC(0xfffbd5,0xa1bcd3);
            H(x-1,x+1,y,petals);
            V(x,y-1,y+1,petals);
            P(x,y,FC(0xffce2f,0xe5ae3b));
        }
        private void FGarden(int frame)
        {
            // Path through the grass.
            int sand=FC(0xf9d582,0x65627a), rim=FC(0xd5a056,0x494863);
            H(122,136,61,FC(0xffe6a0,0xb56c48));
            H(117,134,62,FC(0xffe6a0,0xa96248));
            H(112,132,63,FC(0xffe6a0,0x885a58));
            H(107,128,64,sand);
            H(104,124,65,sand);
            H(103,120,66,sand);
            H(101,119,67,sand);
            H(102,104,66,rim);
            H(105,108,65,rim);
            H(109,114,64,rim);
            H(116,119,63,rim);
            H(120,121,66,rim);
            H(122,125,65,rim);
            H(127,129,64,rim);
            H(116,117,65,rim);
            H(123,125,63,rim);
            P(120,64,rim);
            H(106,110,67,FC(0xffe6a0,0x837781));

            FBush(-8,57);
            FBush(7,57);
            FBush(64,55);
            FBush(84,57);
            FBush(102,54);
            FBush(158,55);
            FBush(177,57);
            FGrass(0,61);
            FGrass(18,61);
            FGrass(55,62);
            FGrass(73,60);
            FGrass(93,60);
            FGrass(118,66);
            FGrass(148,63);
            FGrass(171,60);

            int rail=FC(0xf1b260,0x90665f), baseWood=FC(0x905131,0x472f48);
            Box(153,60,40,2,baseWood);
            H(153,191,59,rail);
            H(153,191,60,FC(0xbf773c,0x66435b));
            for(int x=153;x<192;x+=11) {
                Box(x,58,4,7,baseWood);
                Box(x+1,57,2,7,FC(0xbf773c,0x66435b));
                H(x+1,x+2,57,rail);
                V(x,58,63,rail);
                P(x+1,60,baseWood);
                H(x+1,x+5,65,FC(0x458c48,0x234665));
            }
            FBush(132,61);
            FBush(181,61);
            FFlower(4,61,true);
            FFlower(14,60,false);
            FFlower(17,62,true);
            FFlower(28,64,false);
            FFlower(35,66,false);
            FFlower(56,65,true);
            FFlower(61,63,false);
            FFlower(78,60,true);
            FFlower(91,61,false);
            FFlower(101,62,true);
            FFlower(110,58,false);
            FFlower(114,60,true);
            FFlower(125,66,false);
            FFlower(140,61,true);
            FFlower(145,63,false);
            FFlower(159,63,true);
            FFlower(176,64,false);
            FFlower(187,63,true);
            int shade=FC(0x599648,0x2d5065);
            H(24,26,62,shade);
            H(32,36,64,shade);
            H(44,46,63,shade);
            H(47,51,65,shade);
            H(68,73,63,shade);
            H(76,80,67,shade);
            H(85,92,64,shade);
            H(97,99,66,shade);
            H(166,170,66,shade);
        }

        private static readonly string[] FDuck = {
            "     ww",
            "    wwk",
            "w   wwwy",
            " wwwwwe",
            "  eeee"
        };
        private static readonly int[] FFlies = {
            9,54, 25,48, 38,60, 61,51, 70,43, 76,57, 87,49, 99,43, 110,52, 162,54, 172,45, 184,49
        };
        private void FLife(int frame)
        {
            int duckX=39+(int)Math.Round(2*Math.Sin(frame*Math.PI/24));
            int duckY=52+(frame/6)%2;
            H(duckX-1,duckX+8,duckY+5,FC(0xdcf6df,0x6a9aba));
            Sprite(duckX,duckY,FDuck,"wkey",FC(0xfffef3,0xb4d4de),0x252641,FC(0xc1ddd8,0x8caec9),0xff9229);
            if(FNight)
                for(int i=0;i<FFlies.Length;i+=2) {
                    int t=(frame+i*7)%48;
                    if(t>=27) continue;
                    int x=FFlies[i]+(int)Math.Round(Math.Sin(t*Math.PI/12)*2);
                    int y=FFlies[i+1]-t/6;
                    if(t>8&&t<18) {
                        H(x-1,x+1,y,0x8eaa6e);
                        V(x,y-1,y+1,0x8eaa6e);
                    }
                    P(x,y,t<5||t>22?0x96ac7b:0xfff68b);
                }
        }
    }
}
