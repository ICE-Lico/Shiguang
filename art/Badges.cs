using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        public BitmapSource Badge(int n){
            Array.Clear(pixels,0,pixels.Length);
            if(n==0)
            Sprite(0,0,new[]{
                "    bb    bb    ",
                "   bwwb  bwwb   ",
                " bbbwwbbbbwwbbb ",
                "brrrbbrrrrbbrrrb",
                "brrrrrrrrrrrrrdb",
                "bddddddddddddddb",
                "bwwwwwwwwwwwwwcb",
                "bwwwwbbbbbbwwwcb",
                "bwwwwwwwwbbwwwcb",
                "bwwwwwwwbbwwwwcb",
                "bwwwwwwbbwwwwwcb",
                "bwwwwwwbbwwwwwcb",
                "bwwwwwwbbwwwwwcb",
                "bwwwwwwwwwwwwwcb",
                " bccccccccccccb ",
                "  bbbbbbbbbbbb  "
            },"bwrdc",0x25425e,0xfffff2,0xff6857,0xe3433c,0xa2cde5);
            if(n==1)
            Sprite(0,0,new[]{
                "     bbbbb      ",
                " bbbbyyyyybbbb  ",
                "bywwbyyyyybwwyb ",
                "bywwwbbbbbwwwyb ",
                "bywwwwwwwwwwwyb ",
                "bywggwbbbbwwwyb ",
                "bywggwwwwwwwbbb ",
                "bywwwwwwwwwbrrrb",
                "bywggwbbwwbybrbb",
                "bywggwwwwbyybb  ",
                "bywwwwwwbyybb   ",
                "bywwwwwbwybwwyb ",
                "bywwwwwbbbwwwyb ",
                "bywwwwwwwwwwwyb ",
                " byyyyyyyyyyyb  ",
                "  bbbbbbbbbbb   "
            },"bwyrg",0x25425e,0xfffdf1,0xffbe43,0xff816c,0x40b491);
            if(n==2)
            Sprite(0,0,new[]{
                "                ",
                "         rrrr   ",
                "         rrrr   ",
                "         d      ",
                "   bbbbbbdbbb   ",
                "  baawsssdsssb  ",
                " bawwwassdsssb  ",
                " bawwwasssssssb ",
                " baaaaasssssssb ",
                " bbbbbbbbbbbbbb ",
                "      yyd       ",
                "      yyd       ",
                "      yyd       ",
                "   g  yyd  g    ",
                "    ggyydgg     ",
                "  ggggggggggg   "
            },"brawsdyg",0x417398,0xff7753,0x73b3da,0xfffbea,0x9fd3ec,0x946449,0xeaa96d,0x73b87e);
            int[] data=new int[256];
            for(int y=0;y<16;y++) Array.Copy(pixels,Width*y,data,16*y,16);
            var img=BitmapSource.Create(16,16,96,96,PixelFormats.Bgra32,null,data,64);
            img.Freeze();return img;
        }
    }
}
