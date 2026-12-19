using System;

namespace Shiguang
{
    partial class PixelArt
    {
        // An eight-second loop. Snow passes both behind and in front of the fir.
        public void Winter(int frame)
        {
            WSnowfield();
            WFlakes(frame, false);
            WFir(112, frame);
            WGlobe(160, 39, frame);
            WGifts();
            WRobin(frame);
            WFlakes(frame, true);
        }

        static readonly string[] WBranch =
        {
            "        w        ",
            "        w        ",
            "       wwi       ",
            "       wii       ",
            "      wwwii      ",
            "     wwiiiss     ",
            "       iss       ",
            "      wwise      ",
            "     wwwiise     ",
            "    wwiwiisee    ",
            "   wwiwiissese   ",
            "   issiissseee   ",
            "     wwiise      ",
            "    wwwiisse     ",
            "   wwiwwiisse    ",
            "  wwwiwiisssee   ",
            " wwiiwiissssese  ",
            "  issiissseeee   ",
            "    ssweessee    ",
            "   wwwiiisee     ",
            "  wiwwiwiiise    ",
            " wwiwiwiisssee   ",
            "wwiwiisiisssese  ",
            " isiissessseesee ",
            "   seeeeeesssee  ",
            "       ee        ",
            "       ee        "
        };

        static readonly string[] WSmallTree =
        {
            "     w     ",
            "     i     ",
            "    wis    ",
            "    iis    ",
            "   wiisi   ",
            "  isissss  ",
            "    wis    ",
            "   wiiis   ",
            "  wiiisis  ",
            " ississsss ",
            "   wiiis   ",
            "  wiissis  ",
            " iiisiisss ",
            "isissssisss",
            "  sssssss  ",
            "     s     "
        };

        void WSnowfield()
        {
            Box(0, 0, 192, 10, 0xA1D8F4);
            Box(0, 10, 192, 9, 0xACDFF8);
            Box(0, 19, 192, 8, 0xB8E5FA);
            Box(0, 27, 192, 6, 0xC8EBFB);
            Box(0, 33, 192, 6, 0xD8F2FF);
            Box(0, 39, 192, 5, 0xE8F9FF);
            Box(0, 44, 192, 24, 0xF6FCFF);
            const int cloud = 0xEEFCFF;
            H(64, 80, 35, cloud);
            H(70, 78, 34, cloud);
            H(71, 74, 33, cloud);
            H(59, 61, 35, cloud);
            H(132, 147, 27, cloud);
            H(135, 144, 26, cloud);
            H(137, 141, 25, cloud);
            H(127, 130, 27, cloud);

            // The distant tree line and a little frozen pond behind the drift.
            for (int i = 0; i < 29; ++i)
            {
                int x = 7 * i - 6;
                int y = 34 + (i * 11 % 7) + (int)(5 * Math.Sin(x * .055 - 1.6));
                if (x < 96) y = Math.Max(34, y);
                Sprite(x, y, WSmallTree, "wis", 0xEFFFFF, 0xD0EFF8, 0xB7DFF2);
                Box(x, y + 14, 10, 7, 0xB7DFF2);
            }
            for (int i = 0; i < 19; ++i)
            {
                int x = 11 * i - 4;
                int y = 35 + (i * 3 % 5) + (int)(4 * Math.Sin(x * .09 - 1.2));
                if (x < 96) y = Math.Max(35, y);
                Sprite(x, y, WSmallTree, "wis", 0xF6FFFF, 0xBCE6F5, 0x88BDDF);
                Box(x + 1, y + 14, 10, 7, 0x88BDDF);
            }
            Box(0, 50, 192, 18, 0xC9E7F5);
            Box(0, 50, 192, 2, 0xF7FCFF);
            H(32, 43, 53, 0x9DD1E8);
            H(47, 51, 53, 0x9DD1E8);
            H(53, 69, 54, 0xF8FDFF);
            H(26, 57, 55, 0xF8FDFF);
            H(68, 91, 52, 0xA5D5EC);
            Sprite(69, 35, WBranch, "wise", 0xFFFFFF, 0xD4F0F9, 0x83BFDD, 0x639CC6);
            Sprite(80, 33, WBranch, "wise", 0xFFFFFF, 0xE4F8FE, 0x8EC9E2, 0x5998B9);
            Sprite(6, 35, WBranch, "wise", 0xFFFFFF, 0xCBECFA, 0x75AFCF, 0x5C93B7);
            Sprite(-7, 32, WBranch, "wise", 0xFFFFFF, 0xD5F1FF, 0x7BBAD4, 0x4F8AA9);
            Sprite(170, 30, WBranch, "wise", 0xFFFFFF, 0xD5F1FF, 0x7BBAD4, 0x4F8AA9);
            Sprite(180, 23, WBranch, "wise", 0xFFFFFF, 0xD5F1FF, 0x7BBAD4, 0x4F8AA9);
            for (int i = 0; i < 192; ++i)
            {
                int y = 54 + (int)(2.5 * Math.Sin(i * .055 - 1.25) + 1.3 * Math.Sin(i * .104 - 1.7));
                V(i, y, 67, 0xE1F3FC);
                V(i, y, y + 2, 0xFFFFFF);
                int b = 63 + (int)(2.2 * Math.Sin(i * .098 - 0.6));
                V(i, b, 67, 0xF9FEFF);
            }
            H(2, 11, 56, 0xBCDDF1);
            H(26, 39, 59, 0xBFDFF0);
            H(45, 54, 61, 0xFFFFFF);
            H(41, 42, 61, 0xFFFFFF);
            H(59, 69, 58, 0xB9DFF3);
            H(51, 53, 58, 0xB9DFF3);
            H(10, 19, 60, 0xFFFFFF);
            H(14, 24, 61, 0xFFFFFF);
            H(190, 191, 61, 0xFFFFFF);
            H(173, 187, 59, 0xC9E6F8);
            H(186, 191, 56, 0xFFFFFF);
            H(91, 134, 56, 0xA5C5E4);
            Box(97, 55, 32, 4, 0x93B9DA);
            H(91, 134, 59, 0xADCDE5);
            H(126, 146, 61, 0xA7CDE5);
            H(145, 178, 60, 0xBAD9EF);
            H(142, 176, 61, 0x9EC5E0);
            H(148, 171, 62, 0xBAD9EF);
            H(77, 103, 62, 0xA4C9DF);
            H(72, 105, 63, 0xC5E1F2);
            H(110, 114, 61, 0xAACEE5);
            H(119, 129, 64, 0xC5E1F2);
        }

        static readonly string[] WTreeCrown =
        {
            "                       o",
            "                      oh",
            "                      oh",
            "                     ohm",
            "                    ohhm",
            "                    ohmm",
            "                   ohhmm",
            "                  ohhmmm",
            "                 ohhmmmd",
            "                 ohmmmhd",
            "                ohmmhhmm",
            "               ohmmhmmmd",
            "              ohhmhmmmmd",
            "             ohmmhmmmdmd",
            "            ohmmhmmmdmdd",
            "           ohmmhmmmdmdsd",
            "            osmmddmmdsss",
            "            odoosdooosss",
            "           ohmmssohmmdoo",
            "          ohmddmmdhmmmmd",
            "         ohmdmmmhmmmmdmd",
            "        ohmdmmhhmmmmmdmd",
            "       ohmddhmmmmmmdmmdd",
            "      ohmddhmmmdmmdmmdsd",
            "    ohmmddhmmmmdmdmmdssd",
            "   ohhmdmhmmmmdmdmmddsss",
            "  ohmmddhmmmdmdmmmddssss",
            "   osdssmmdsdmmdsssdoods",
            "    oooossdsoosssoodddss",
            "       odoooohdooohmdddo",
            "      ohmmmddhmmmddmmdmd",
            "     ohmmmdmhmmmdmmdmmdm",
            "    ohmmmdmhmmmmdmmdmmdm",
            "   ohmmmdmhmmmmdmmdmmmdd",
            "  ohmmdmdhmmmmdmmdmmmdmd",
            "ohmmmddmhmmmdmdmmmmmddmd",
            " odmdsdhmmmddmhmmmddmdsd",
            "  osssmmdmdsdhmmmdmdsssd",
            "   ooossdsssohmdmmdsssss",
            "      oossoossdmmdssosss",
            "        oo  oossdsoohoss",
            "              oooo   ooo"
        };

        void WFir(int x, int frame)
        {
            Box(x - 4, 49, 9, 9, 0x5E3935);
            Box(x - 3, 51, 6, 6, 0x935340);
            V(x - 2, 52, 56, 0xC48558);
            V(x, 54, 56, 0x773A35);
            for (int y = 0; y < WTreeCrown.Length; y++)
            {
                string row = WTreeCrown[y];
                for (int i = 0; i < row.Length; i++)
                {
                    int a, b;
                    switch (row[i])
                    {
                        case 'h': a=0x6ADB90; b=0x30AD74; break;
                        case 'm': a=0x27AD73; b=0x198963; break;
                        case 'd': a=0x17835F; b=0x16644F; break;
                        case 's': a=0x10624E; b=0x124A45; break;
                        case 'o': a=0x12534C; b=0x0D4544; break;
                        default: continue;
                    }
                    if (i != 23) P(x-23+i,12+y,a);
                    P(x+23-i,12+y,b);
                }
            }
            WGarland(x-5,20,"00112221100");
            WGarland(x-13,31,"001122333333322110012222211");
            WGarland(x-17,42,"0011223333444433322110011223333322110");
            WBauble(x-4,22);
            WBauble(x+6,25);
            WBauble(x-9,32);
            WBauble(x+2,36);
            WBauble(x+13,34);
            WBauble(x-14,45);
            WBauble(x-4,48);
            WBauble(x+7,44);
            WBauble(x+16,46);
            WLight(x,18,frame);
            WLight(x+1,23,frame+8);
            WLight(x-9,26,frame+16);
            WLight(x-3,30,frame);
            WLight(x+7,31,frame+8);
            WLight(x-14,36,frame+8);
            WLight(x-4,37,frame+16);
            WLight(x+9,38,frame);
            WLight(x-10,42,frame);
            WLight(x,42,frame+16);
            WLight(x-18,48,frame+16);
            WLight(x+11,48,frame+8);
            WLight(x+2,49,frame);
            WStar(x,frame);
        }

        void WGarland(int x, int y, string offsets)
        {
            for(int i = 0; i < offsets.Length; ++i)
            {
                int Y = y + offsets[i] - '0';
                P(x + i, Y + 1, 0x97623A);
                P(x + i, Y, (i&1) == 0 ? 0xFFE77A : 0xFFB641);
            }
        }

        static readonly string[] WBall = { "  a  ", " ggr ", "gwrro", "grrdo", " rdo " };
        void WBauble(int x, int y)
        {
            Sprite(x-2,y-2,WBall,"agwrdo",0xFFCC4E,0xFF745D,0xFFE0BA,0xEE3C3C,0xBA2934,0x81253B);
        }
        void WLight(int x, int y, int frame)
        {
            int p = frame % 24;
            if (p < 5)
            {
                H(x-1,x+1,y,0xFFF796);
                V(x,y-1,y+1,0xFFF796);
                P(x,y,0xFFFFFF);
            }
            else
            {
                bool dull = p >= 9 && p < 20;
                Box(x,y,2,2,dull ? 0xF69C33 : 0xFFCD45);
                P(x,y,dull ? 0xFFDE74 : 0xFFFCE3);
            }
        }

        static readonly string[] WTop =
        {
            "      a      ",
            "     aYa     ",
            "     aYa     ",
            "    aYwYa    ",
            "aaaaYwwwYaaaa",
            "aYYYwwwwwYYYa",
            " aYwwYwYYYLa ",
            "  aYYYYYLLb  ",
            "   aYYYLLb   ",
            "  aYYLLbLLb  ",
            "  aYLbb bLb  ",
            "  abb    bb  "
        };
        void WStar(int x,int frame)
        {
            Sprite(x-6,3,WTop,"aYwLb",0xDB8C26,0xFFE268,frame % 24 < 12 ? 0xFFFFD0 : 0xFFFFFF,0xFFB82C,0xAE5B2E);
            if (frame % 24 < 10)
            {
                H(x-9,x-8,6,0xFFFFFF);
                P(x-6,3,0xFFFFFF);
                H(x+6,x+7,12,0xFFFFFF);
            }
            else
            {
                P(x+7,4,0xFFFFFF);
                H(x+8,x+9,7,0xFFFFFF);
                P(x-7,12,0xFFFFFF);
            }
        }
        static readonly int[] WDrift = {0,1,1,2,2,2,1,1,0,-1,-1,-2,-2,-2,-1,-1};
        void WFlakes(int frame, bool front)
        {
            int count = front ? 18 : 40;
            for (int i = 0; i < count; i++)
            {
                int f = (frame + i*17 + i*i*6) % 48;
                int x = (i*53 + i*i*14 + (front ? 25 : 8)) % 192
                      + WDrift[(frame/3+i) % 16];
                int y = front ? f*3/2-3 : f - 1;
                if (y<0 || (x<96 && y<35 && !front)) continue;
                if (front && x>=149 && x<=169 && y>=27 && y<=47) continue;
                const int white=0xFFFFFF, ice=0xDBF5FF;
                int color = x<96 && y<35 ? ice : white;
                if (front && i%3==0)
                {
                    H(x-1,x+1,y,color);
                    V(x,y-1,y+1,color);
                    if (i==6 || i==12)
                    {
                        P(x-2,y,white);
                        P(x+2,y,white);
                        P(x,y-2,white);
                        P(x,y+2,white);
                        P(x-1,y-1,ice);
                        P(x+1,y-1,ice);
                        P(x-1,y+1,ice);
                        P(x+1,y+1,ice);
                    }
                }
                else if (i%5==1)
                {
                    H(x,x+1,y,color);
                    P(x,y+1,ice);
                    P(x+1,y+1,color);
                }
                else P(x,y,color);
            }
        }

        static readonly int[] WWidths = { 18,18,18,18,18,17,17,17,16,16,15,14,13,12,11,10,8,6,4 };
        static readonly string[] WSnowman =
        {
            "       dddddddd       ",
            "      dhhhbbbbbB      ",
            "      dhbbbbbBBd      ",
            "      dhbbbbBBBd      ",
            "      drRRRRRRRd      ",
            "    dddRRRRRRRddd     ",
            "   dhhbbbbbbbbbbBd    ",
            "    ddddddddddddd     ",
            "     iwwwwwwwiic      ",
            "    iwwwwwwwwwiic     ",
            "    iwwwdwwwwdiic     ",
            "    iwgggoowwggic     ",
            "    iwwwwwwwwiiic     ",
            "     iwwwwwwiiic      ",
            "s    rrRiiiiiRRr     s",
            " s s RyrRRRRRyrR   sss",
            " ss irRyyyryyrrci ss  ",
            "   siwwrrrrrrRiici    ",
            "    iwwwwdwrRyiic     ",
            "   iwwwwwwwrRyiicc    ",
            "   iwwwwwdwrRriicc    ",
            "   iwwwwwwwwwiiicc    ",
            "    wwwwwwwwiiiic     "
        };
        static readonly string[] WBase =
        {
            "   aaaaaaaaaaaaaaaaaaaaaaaaa   ",
            "  afffYYYYYllllllllllllllLLLa  ",
            "   aaaaaaaaaaaaaaaaaaaaaaaaa   ",
            "  drgnnrrrrrrrrrrrrrrrbbbbbbd  ",
            "  drgnnrrrrrrryffyrrrrbbbbbbd  ",
            " drgnnnrrrrrryffffyrrrrbbbbbbd ",
            " drrrggrrrrrrbyffybrrbbbbbbbbd ",
            "dbbbbbbbbbbbbbbyybbbbbbbbbbbbbd",
            "affffYYYYYYYYlllllllllllllLLLLa",
            " aaaaaaaaaaaaaaaaaaaaaaaaaaaaa "
        };
        void WGlobe(int x, int y, int frame)
        {
            for (int i = -18; i <= 17; ++i)
            {
                int s = WWidths[Math.Abs(i)];
                H(x-s,x+s,y+i,0x487AA4);
                if(i < -17) continue;
                int t = Math.Min(s-1, WWidths[Math.Abs(i)+1]);
                H(x-t,x+t,y+i,0xEEF9FF);
                if(i < -16) continue;
                int u = WWidths[Math.Min(18,Math.Abs(i)+2)] - 2;
                H(x-u,x+u,y+i,0x7CBCE4);
                if(i < -14) continue;
                int v = WWidths[Math.Min(18,Math.Abs(i)+3)] - 3;
                H(x-v,x+v,y+i,i < -9 ? 0x467DB8 : i < -5 ? 0x589DD1 : i < -1 ? 0x71B5DF : i < 4 ? 0x93D3E8 : 0xB3E4F0);
            }
            for (int n=0; n<18; ++n)
            {
                int dx = n * 7 % 27 - 13;
                int dy = (frame + n * 13) % 48 / 2 - 13;
                if (dx*dx + dy*dy < 195) P(x+dx,y+dy,0xFFFFFF);
            }
            Sprite(x-11, y-12, WSnowman, "dhbBrRiwcgoys", 0x26364E,0x54779A,0x364F70,0x2B3F5E,0xC8223D,0xFF544C,0xD9F3FE,0xFFFFFF,0x91C8E7,0xFF9484,0xFC8335,0xFFDF67,0x714741);
            for (int i=8; i<=13; ++i)
            {
                int s = WWidths[i]-2;
                if(i==8) H(x+8,x+s-1,y+i,0xFFFFFA);
                else if(i==9) { H(x-s+1,x-7,y+i,0xFEFFFF); H(x+6,x+s-1,y+i,0xFFFFFE); }
                else H(x-s,x+s,y+i,i>10 ? 0xE6FAFF : 0xFFFFFF);
            }
            // Cold, bright glass highlights, with the light source at the left.
            Box(x-9,y-12,3,2,0xFFFFFF);
            Box(x-11,y-11,3,2,0xFFFFFF);
            Box(x-12,y-10,2,3,0xFFFFFF);
            Box(x-13,y-8,2,3,0xFFFFFF);
            Box(x-14,y-4,2,2,0xFFFFFF);
            V(x+16,y-1,y+2,0xFFFFFF);
            V(x+15,y+3,y+5,0xFFFFFF);
            P(x+14,y+6,0xFFFFFF);
            Sprite(x-15,y+13,WBase,"afYlLdrgnby",0x89443C,0xFFFBD1,0xFFE16C,0xFFB536,0xD6812F,0x7D3041,0xE6403B,0xFF7551,0xFF9A69,0xB72434,0xFFCD46);
        }

        static readonly string[] WParcel =
        {
            "    ddd   ddd   ",
            "   dYyyd dyyYd  ",
            "   dy dayd dyd  ",
            "    dYYyayyyd   ",
            " ooooooyyyoooooo",
            "ohhhhhYYyhnnhhbo",
            "onnnnnyyannnrbbo",
            "orrrrraaarrrbbbo",
            " oooggayagggddo ",
            " onhrrYYyrrrbbo ",
            " onrrrYYyrrrbbo ",
            " onrrrYYyrrrbbo ",
            " onrrrYYyrrrbbo ",
            " orrrryyagrbbbo ",
            " obbbbaaabbbbbd ",
            " oooooooooooooo "
        };
        static readonly string[] WSmallGift =
        {
            "  ddd   dd  ",
            " dhyd d dYd ",
            "  dyyyayyd  ",
            " oooooooooo ",
            "ohhhYYahhhno",
            "orrryyarrbbo",
            " obbaaaabbo ",
            " onrYYarbbo ",
            " onrYYarbbo ",
            " orryyabbbo ",
            " oooooooooo "
        };
        void WGifts()
        {
            Sprite(80,45,WParcel,"dYyahongrb",0xA95D23,0xFFE376,0xFFBE3C,0xE1822D,0xFFAB73,
                0x873242,0xFF6B53,0xAA2C3D,0xE5423B,0xB62738);
            Sprite(93,52,WSmallGift,"dYyahornb",0x267269,0xFFFFF0,0xABE9D1,0x66C2AB,0xD2FFF0,
                0x155C56,0x22AE7C,0x58D89E,0x0F8068);
            Sprite(124,46,WParcel,"dYyahongrb",0x9E2930,0xF43D3C,0xD32631,0xB42132,0xFFEDA2,
                0x944331,0xFFD951,0xD47925,0xFFB636,0xEE8725);
        }

        static readonly string[] WBird =
        {
            "       oooo    ",
            "     oobbhho   ",
            "    obbbbrroo  ",
            "    obbhrrdor  ",
            "   obbbhrwrryy ",
            "  ohbhhrrrrro  ",
            "o obwwbbrraao  ",
            "oobbhbbaaawae  ",
            " obbooewwwwe   ",
            "  oo eeeeee    ",
            "       o o     "
        };
        void WRobin(int frame)
        {
            // A very small visitor perched at the western end of the rail.
            const int edge = 0x86645D,wood=0xB48874,shadow=0x9D6B5D;
            Box(0,56,38,4,shadow);
            Box(0,56,38,2,wood);
            Box(0,54,38,2,0xFFFFFF);
            H(6,14,53,0xFFFFFF);
            H(26,35,53,0xFFFFFF);
            for(int i=0;i<3;i++)
            {
                int x=1+i*16;
                Box(x,53,6,10,edge);
                Box(x+1,54,4,8,wood);
                V(x+1,53,61,0xE1B596);
                V(x+4,54,61,shadow);
                P(x+2,57,edge);
                P(x+2,58,edge);
                H(x-1,x+6,53,0xCEE5F7);
                Box(x-1,51,8,2,0xFFFFFF);
                H(x,x+4,50,0xFFFFFF);
                H(x-2,x+5,62,0xF6FCFF);
                H(x-5,x+8,63,0xF6FCFF);
            }
            Sprite(27,40,WBird,"obhredywa",0x5B3C38,0x9D6044,0xD28C57,0xF04934,0x9CABBD,
                0x231F2D,0xF19A2B,0xFFF7DC,0xFF9662);
            if(frame == 17 || frame == 18) H(37,38,43,0x793F3D);
        }
    }
}
