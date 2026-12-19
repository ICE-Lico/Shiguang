using System;

namespace Shiguang
{
    partial class PixelArt
    {
        // Sixteen hand-shaped bands make the edge of the parasol scallop.
        static readonly string[] Parasol = {
            "                         dd                       ",
            "                        dhd                       ",
            "                        ddd                       ",
            "                     rrrrrrr                      ",
            "                 rrrrhHHHHhrrrr                   ",
            "              rrhhwwwHHHHHhwwwwrrr                ",
            "            rrhhhwwwwwHHHHhhwwwwwrrr              ",
            "          rrhhhhwwwwwhHHHHHhhwwwwwhhrr            ",
            "        rrhhhhwwwwwwwHHHHHHhhwwwwwwhhhr           ",
            "       rhhhhwwwwwwwwhHHHHHHhhhwwwwwwhhhrr         ",
            "      rhhhhwwwwwwwwwHHHHHHHhhhwwwwwwwhhhhr        ",
            "     rhhhhwwwwwwwwwHHHHHHHHhhhwwwwwwwwhhhhr       ",
            "    rhhhhwwwwwwwwwHHHHHHHhhhhhhwwwwwwwwhhhhr      ",
            "   rhhhhwwwwwwwwwwHHHHHHhhhhhhhwwwwwwwwwhhhhrr    ",
            "  rhhhhwwwwwwwwwwhhhhhhhhhhhhhhwwwwwwwwwwhhhhr    ",
            "  rhhhwwwwwwwwwwwrrrrrrrrrrrrrrsssssssssshhhhhr   ",
            " rhhhhsssssssssssrrrrrrrrrrrrrrssssssssssrrrrrrr  ",
            "drrrrrsssssssssssbrrrrrrrrrrrrbssssssssssbrrrrrrd ",
            "drrrrrbsssssssssb brrrrrrrrrrb bssssssssb brrrrbd ",
            " brrrb bbbbbbbbb   bbbbbbbbbb   bbbbbbbb   bbbb   ",
            "  bbb                                             "
        };
        static readonly string[] Canopy={
            "                  bbbb             bbbbb       ",
            "               bbbyyyybb         bbyyyyybb     ",
            "              byyygggggybb    bbbyggggggggbb   ",
            "             byggaaaaaaggyb  byggggaaabbaabbb  ",
            "            bgaabbbbaaaaggabbyggaaabb  bb   b  ",
            "      bbbbbbbb     bbbaaaagggggaabbbbbbbb      ",
            "    bbyyyyyyybbbb    bbbaaggggabbyyyyyyyybbbb  ",
            "  bbyyyggggggggyybbb   bbaagaabyygggggggggyyybb",
            " bygggggaaagggggggyybb bbbaabgggggaaaagaaagggyb",
            "bgggaabbbbbbbaaaaaggggaaaaaaagaabbbbbbabbaaaagg",
            "bgaabb   bbbbbbbaaagggggagaaaabbbyyyyybb  bbaaa",
            "bab    bbyyyyyyyybbbaggaaggaayyyggggggyyb    bb",
            "bb    byygggggggggyybbagaggyggggggggaaagyb     ",
            "     bygggaaaaaggggggybaagggaaaabbbbaaaagyb    ",
            "    bygggaabbbbbaaggggabagaabbbb    bbbaagyb   ",
            "   bygaabb    bbaagggababaabb          bbaagb  ",
            "  bygaab     baaaagggaabbaab             baab  ",
            "  bgaab     baagagggaab baab              bab  ",
            "  baab     baagggggab   baab               bb  ",
            "  bab     baggggggab    bab                    ",
            "  bb      baggggaab     bb                     ",
            "          bagaaab                              ",
            "          baabb                                ",
            "          bab                                  ",
            "          bb                                   "
        };
        static readonly string[] Coco={
            "  dddd  ",
            " dhhhhd ",
            "dhhaaabd",
            "dhaabbbd",
            "daaabbbd",
            " dbbbbd ",
            "  dddd  "
        };
        static readonly string[] SeaCloud={
            "           wwwww             ",
            "         wwwwwwwww           ",
            "        wwwwwwwwwww          ",
            "    wwwwwwwwwwwwwwww         ",
            "  wwwwwwwwwwwwwwwwww www     ",
            " wwwwwwwwwwwwwwwwwwwwwwwww   ",
            "wwwwwwwwwwwwwwwwwwwwwwwwwww  ",
            "     sssssssssssssssssssssss "
        };
        void Palm(int ox,int y,bool far)
        {
            int dark=far?0x90664c:0x643f3c;
            for(int j=0;j<44;j++){
                int x=ox+(j*j/120)+j/8;
                H(x-3,x+3,j+y,dark);
                H(x-2,x+2,j+y,0xb97348);
                if(j%5!=0){
                    H(x-2,x,j+y,0xe8a35a);
                    P(x-2,j+y,0xffd581);
                } else H(x,x+3,j+y,0x7f4a38);
            }
            Sprite(ox-24,y-10,Canopy,"bayg",0x176155,0x228461,0xc4e653,0x63bb48);
            Sprite(ox-5,y+1,Coco,"dhab",0x633e33,0xfac170,0xbd6b39,0x934932);
            Sprite(ox+2,y,Coco,"dhab",0x633e33,0xfac170,0xbd6b39,0x934932);
            Sprite(ox-1,y+5,Coco,"dhab",0x633e33,0xfac170,0xbd6b39,0x934932);
        }
        static readonly string[] LittleBoat={
            "       b       ",
            "      wbf      ",
            "      wbff     ",
            "     wwbfff    ",
            "    wwwbfffr   ",
            "   wwwsbfffrr  ",
            "  wwwssbfffrrr ",
            " wwwsssbrrrrrrr",
            "       b       ",
            "bbddddddddddddb",
            " bbbbbbbbbbbbb "
        };
        static readonly string[] Starfish={
            "    o     ",
            "   oh     ",
            "   ohh    ",
            "oohhyyhooo",
            " rohyhho  ",
            "  ohhho   ",
            " ohoroho  ",
            " or   or  ",
            " r     r  "
        };
        static readonly string[] Sun={
            "         y         ",
            "    y    y    y    ",
            "     y       y     ",
            "       wwwww       ",
            "      wyyyyyw      ",
            "  y  wyyyyyyyw  y  ",
            "   ywyywwyyyyywy   ",
            "    wywyyyyyyyw    ",
            "    wyyyyyyyyyw    ",
            " yy wyyyyyyyyyw yy ",
            "    wyyyyyyyyyw    ",
            "    wyyyyyyyyyw    ",
            "   y wyyyyyyyw y   ",
            "  y   wyyyyyw   y  ",
            "       wwwww       ",
            "     y       y     ",
            "    y    y    y    ",
            "         y         "
        };
        public void Sea(int frame)
        {
            double t=frame*Math.PI/24;
            int foot;
            Box(0,0,192,10,0x8fd7ff);
            Box(0,10,192,12,0xa3e2ff);
            Box(0,22,192,10,0xb6ecff);
            Box(0,32,192,10,0xcaf4ff);
            Sprite(99,3,Sun,"yw",0xffdc59,0xfffdeb);
            int d=(int)Math.Round(2*Math.Sin(t));
            Sprite(-14+d,31,SeaCloud,"ws",0xf6ffff,0xe2fcff);
            Sprite(88+d,28,SeaCloud,"ws",0xf6ffff,0xe2fcff);
            Sprite(108+d,25,SeaCloud,"ws",0xffffff,0xe2fcff);
            Sprite(144+d,27,SeaCloud,"ws",0xf6ffff,0xe2fcff);
            H(17,28,37,0xefffff); H(85,98,34,0xf8ffff); H(121,129,17,0xd7f8ff);
            H(109,118,19,0xfaffff); H(83,91,38,0xffffff);
            // Tiny gulls catching the wind above the sail.
            int wing=frame%12<5?1:0;
            for(int i=0;i<2;i++){
                int x=(i==0?87:94)+d,y=(i==0?23:18)+wing;
                Line(x-3,y-1-wing,x,y+1,0x347b92);
                Line(x,y+1,x+3,y-1-wing,0x347b92);
                P(x+4,y-1-wing,0x347b92);
            }
            Box(0,40,192,7,0x259ed9);
            H(0,191,41,0x188ace);
            Box(0,46,192,6,0x1dbadf);
            Box(0,52,192,16,0x32d9db);
            for(int i=0;i<48;i++){
                int x=(i*109+7)%151+(int)(Math.Sin(t+i*1.74)*3),y=42+(i*97)%15;
                int len=1+(int)(Math.Sin(2*t+2.95*i)*2)+i%4;
                H(x,x+len,y,i%3==0?0xd1ffff:0x68e8f5);
            }
            for(int i=0;i<2;i++){
                int x=13+i*54+d,y=45+i*2;
                P(x,y-1,0xffffff);P(x,y+1,0xffffff);H(x-1,x+1,y,0xffffff);
            }
            Sprite(76+d,34+(int)Math.Round(Math.Sin(t*2)*0.65),LittleBoat,"wbfrsd",0xffffff,0x386280,0xffce59,0xff8756,0xd5f5ff,0xef714c);
            for(int x=0;x<192;x++){
                foot=62-(int)(x*.093)+(int)Math.Round(1.2*Math.Sin(.14*x+t)+Math.Sin(.28*x+2*t)+1.5*Math.Sin(t*2));
                V(x,foot-3,foot-2,0x74ebe1);
                V(x,foot-1,foot+1,0xc0f8e8);
                V(x,foot,foot+(x/3%3==1?1:0),0xffffff);
                V(x,foot+2,foot+4,0xffdf92);
                V(x,foot+5,67,0xffecad);
                if(x%17<6||x%25<3) P(x,foot-2,0xffffff);
                if(x%21<5) P(x,foot+2,0xfff5ce);
            }
            for(int j=0;j<31;j++){
                int x=42+(j*81)%152,y=68-x/15+(j*109)%10;
                H(x,x+j%2,y,j%2==1?0xf6bf6d:0xfff9d3);
            }
            H(144,191,60,0xeeb76b); H(139,188,61,0xeeb76b); H(161,187,62,0xeeb76b);
            Palm(164,28,false);
            H(106,139,60,0xfbc879); H(99,144,61,0xfbc879); H(101,141,62,0xfbc879);
            H(108,131,63,0xfbc879);
            for(int a=0;a<4;a++)Line(120+a,36,126+a,60,new[]{0x905941,0xfff1b4,0xe6aa60,0x965139}[a]);
            Sprite(97,19,Parasol,"dhrHwbs",0x9f4344,0xff5847,0xe23d40,0xff7953,0xfffdf0,0xae3840,0xffdfce);
            // Folded edge of a striped beach towel.
            for(int j=0;j<6;j++){
                int x=119-j;
                H(x,x+26,j+59,j==5?0xe8a66b:0xffffef);
                H(x+3,x+5,j+59,j==5?0xc25546:0xf86d52);
                H(x+21,x+23,j+59,j==5?0xc25546:0xf86d52);
            }
            Sprite(87,58,Starfish,"ohyr",0xf88d42,0xffaf50,0xffeb87,0xdc623c);
            H(148,160,64,0xeab064);
            Sprite(151,57,Coco,"dhab",0x633e33,0xfac170,0xbd6b39,0x934932);
            H(152,157,57,0xfff9d8);Line(155,57,157,52,0xe95242);H(157,159,52,0xe95242);
            // A cluster of glossy leaves frames the shore.
            for(int i=0;i<9;i++) {
                int x=167+i*4;
                int m=4+(i*7)%12;
                for(int j=0;j<m;j++){
                    int u=x+(i%3-1)*j/2;
                    int w=(j>m-3?0:2);
                    H(u-w,u+w,67-j,0x2b9753);
                    H(u-w,u,67-j,(i%2==0)?0x97d748:0x63c545);
                }
            }
        }
    }
}
