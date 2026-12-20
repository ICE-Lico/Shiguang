using System;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        void WeeklyLeaves(int x,int y){
            Sprite(x,y,new[]{
                "      ddddd     ",
                "   dddylyyydd   ",
                "  dlyyhyyygggd  ",
                " dlyhyyygggygdd ",
                " dyyylgggygggssd",
                "dlygygyggggsgssd",
                "dyggggggsgssgssd",
                "dggsgyggggsssdd ",
                " dsgggssgsssdd  ",
                "  dsssddssdd    ",
                "   ddd  dd      "
            },"dsgylh",0x286055,0x35915c,0x69bb51,0xa7df51,0xceee73,0xf2ffba);
        }
        void WeeklyApple(int x,int y){
            Sprite(x,y,new[]{"  kll","  kg "," kkk ","khrrk","krrok","koook"," kkk "},
                "klghro",0x743f33,0xdcf076,0x87cf48,0xffefbd,0xff6544,0xd53d37);
        }
        void WeeklyBlossom(int x,int y){
            Sprite(x,y,new[]{" w w ","wwwww"," yow ","wwwww"," w w "},
                "wyo",0xfff9ce,0xffdc5a,0xf79035);
        }
        // A miniature orchard on a floating patch of earth.
        public BitmapSource WeeklyTree(int minutes){
            Array.Clear(pixels,0,pixels.Length);
            H(8,38,36,0xaed6ae);H(13,32,37,0xaed6ae);
            Sprite(5,29,new[]{
                "      ggggggggggggggggggggggg      ",
                "   gggyyylyyylyygggggyylyyyyyggg   ",
                "  glyyygllllggggggggggglyyyggyyygg ",
                " glyggggyygggggssssslyyygggssggygsg",
                " gggssgggggssssgssggggggssgsgssssg ",
                "  sssggsssssgggssssggssssssggsssg  ",
                "    kbkssbbwsssbbrrksksbkksbkk     ",
                "      kkbbkbbkkbbrbbkkbkbbkk       ",
                "         kkkkkkkkkkkkkkkk          "
            },"gsylkbwr",0x70bf55,0x368561,0xb6df4b,0xe0f37c,0x77493b,0xb86539,0xffd678,0xe79541);
            Sprite(16,30,new[]{"   mmmmmm  "," mmmmmmmmm ","mmmmmmmmmmmm"},"m",0x327759);
            if(minutes==0){
                Sprite(13,16,new[]{
                    "        ggg     ggggg ",
                    "       gyylg  ggyyyyg ",
                    "       glgsg gyllggsg ",
                    "        gsggyyggsssg  ",
                    " ggggg   ggggsggggg   ",
                    "gyyyllgg  sgsg        ",
                    "gggyyyllg ssg         ",
                    " gsllgggygsgg         ",
                    "  gssllgggsg          ",
                    "   gggggggsg          ",
                    "         gsg          ",
                    "         gsg          ",
                    "         gsg          ",
                    "         gsg          ",
                    "         gsg          ",
                    "        gsssg         "
                },"gyls",0x346c50,0xd8ef67,0x8ad248,0x54a248);
            }else{
                Sprite(15,18,new[]{
                    "       krrk       ",
                    "  k    krrk   k   ",
                    "  krk  khsk krk   ",
                    "   krkkhrrkrrk    ",
                    "    krkhrrrsk     ",
                    "     kkhrrsk      ",
                    "      khrsk       ",
                    "      khrsk       ",
                    "      khrsk       ",
                    "      khrrk       ",
                    "     kkhrssk      ",
                    "    kkhrrrskk     ",
                    "   khrhrrsrrsk    ",
                    "  kkkkkskkkskkk   "
                },"krhs",0x643e33,0xc1713f,0xf7af59,0x934b35);
                if(minutes>=90){
                    WeeklyLeaves(4,13);WeeklyLeaves(26,13);
                    WeeklyLeaves(14,11);WeeklyLeaves(10,7);WeeklyLeaves(21,6);
                    WeeklyLeaves(14,2);
                }else{
                    WeeklyLeaves(9,14);WeeklyLeaves(21,14);WeeklyLeaves(14,9);
                }
                if(minutes>=300){
                    WeeklyApple(10,14);WeeklyApple(23,7);WeeklyApple(32,14);
                    WeeklyBlossom(17,12);WeeklyBlossom(24,16);
                }else if(minutes>=180){
                    WeeklyBlossom(10,15);WeeklyBlossom(21,6);WeeklyBlossom(30,10);
                    WeeklyBlossom(23,15);WeeklyBlossom(33,16);
                }
            }
            WeeklyBlossom(9,27);
            Sprite(30,25,new[]{"   g  g "," g glg  "," glgl sg","   slgs ","   sss  "},"gls",0x6eb654,0xb0d74a,0x347953);
            Pollen(8,7,3);Pollen(37,5,4);
            return TomatoImage(46,40);
        }
    }
}
