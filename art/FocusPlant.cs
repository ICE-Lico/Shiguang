using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        static readonly string[] TomatoIcon={
            "         bb     ",
            "   bbb  bgb     ",
            "    bybbgbbbb   ",
            "   bbggggyybbb  ",
            "  brrbbggbrrrb  ",
            " brhhrbgbrhrrsb ",
            "brhwwrbbrrrrrsb ",
            "brhwrrrrrrrrrrsb",
            "bhhrrrrrrrrrrrsb",
            "brrrrrrrrrrrrssb",
            "brrrrrrrrrrrsssb",
            " brrrrrrrrssssd ",
            " brrrrrssssssdb ",
            "  bsssssssssdb  ",
            "   bdddddddbb   ",
            "    bbbbbbb     "
        };
        static readonly string[] TomatoPot={
            "    kkkkkkkkkkkkkkkkkkkk    ",
            "  kkrrrrrrrrrrrrrrrrrrrrkk  ",
            " krrkkkkkkkkkkkkkkkkkkkkmrk ",
            "krkddddddddddddddddddddddkrk",
            "krkdhdddmmdddhddddhhdddddkmk",
            "krrkkkkkkkkkkkkkkkkkkkkkkmmk",
            "khhrrrroooooooooooooooommmmk",
            "khhrrrrrooooooooooooooommmmk",
            " kmkkkkkkkkkkkkkkkkkkkkkkmk ",
            "  krrrrrrrrrrrrrrrrrrrmmmmk ",
            "  khhooooooooooooooooorrmmk ",
            "  khhooooooooooooooooorrmmk ",
            "   khooooooooooooooooorrmk  ",
            "   khooooooooooooooooorrmk  ",
            "   kroooooooooooooooorrrmk  ",
            "   krrooooooooooooooorrrmk  ",
            "    kroooooooooooooorrrmk   ",
            "    kmrrrrrrrrrrrrrrrrmmk   ",
            "     kmmmmmmmmmmmmmmmmmk    ",
            "      kkkkkkkkkkkkkkkkk     "
        };
        static readonly string[] TomatoLeaf={
            "ddddd         ",
            "dlyyydddd     ",
            "dgllyyllldd   ",
            " dglglllllgd  ",
            " dlgllgglglgd ",
            "  dglglggllgd ",
            "   dgggllgggd ",
            "    ddgggggdd ",
            "      ddddd dd"
        };
        static readonly string[] TomatoBloom={
            "    a    ",
            "   aya   ",
            "aaayyaaaa",
            "ayywyyyya",
            " aysosya ",
            "  ayoya  ",
            " ayyayya ",
            " aaa aaa "
        };
        const int PlantDark=0x205343;
        void Leaf(int x,int y,bool towardRight){
            for(int j=0;j<TomatoLeaf.Length;j++){
                string row=TomatoLeaf[j];
                for(int i=0;i<row.Length;i++){
                    int color;
                    switch(row[i]){
                        case 'd':color=PlantDark;break;
                        case 'g':color=0x329c60;break;
                        case 'l':color=0x78cb4d;break;
                        case 'y':color=0xd2ef69;break;
                        default:continue;
                    }
                    P(x+(towardRight?13-i:i-13),y+j-8,color);
                }
            }
        }
        void TomatoStem(int x1,int y1,int x2,int y2){
            for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++)
                Line(x1+j,y1+k,x2+j,y2+k,PlantDark);
            Line(x1,y1,x2,y2,0x85c548);
        }
        void Fruit(int x,int y,int stage){
            if(stage==2){
                Sprite(x-4,y,TomatoBloom,"aywso",0xd8842a,0xffd844,0xfff6b0,0xffad25,0xae501d);
            }else if(stage==3){
                Sprite(x-4,y,new[]{
                    "    dd    ",
                    " dddggddd ",
                    "  dggggd  ",
                    " dyygglld ",
                    "dywyylllgd",
                    "dyyyllllgd",
                    "dllllllggd",
                    " dlllgggd ",
                    "  dggggd  ",
                    "   dddd   "
                },"dglyw",PlantDark,0x399751,0x87cf44,0xd3ee59,0xfffde7);
            }else if(stage>=4){
                if(stage==4)Sprite(x-7,y-1,TomatoIcon,"bgyrhswd",0x773e31,0x409249,0x97d136,
                    0xffa024,0xffd447,0xf66d25,0xfff4b2,0xbc4422);
                else Sprite(x-7,y-1,TomatoIcon,"bgyrhswd",0x673538,0x318447,0x9dcd35,
                    0xff5d42,0xff9060,0xe22e30,0xffeed3,0xac3034);
            }
        }
        void Pollen(int x,int y,int f){
            int pulse=f%12;
            if(pulse>7)return;
            P(x,y,0xffa02a);
            if(pulse>=2&&pulse<=6){
                H(x-1,x+1,y,0xffb726);V(x,y-1,y+1,0xffb726);P(x,y,0xffed78);
                if(pulse==4){P(x,y-2,0xffb726);P(x,y+2,0xffb726);}
            }
        }
        void LittleBee(int x,int y,int f){
            Sprite(x,y,new[]{
                "      d  ",
                "  ddddd d",
                " dyydyyd ",
                "dywydybd ",
                " doodoob ",
                "  bbbbb  "
            },"dyowb",0x724139,0xffdb36,0xf49234,0xfffaac,0x412e39);
            Sprite(x,y-3,f%2==0?new[]{" aa  aa  ","awwawwa  "," awwwa   ","  aaa    "}:
                new[]{"         ","         ","aaa  aaa ","awwaawwa "," aaaa aa "},"aw",0x5baec8,0xc4f9ff);
        }
        BitmapSource TomatoImage(int width,int height){
            var data=new int[width*height];
            for(int y=0;y<height;y++)Array.Copy(pixels,y*Width,data,y*width,width);
            var img=BitmapSource.Create(width,height,96,96,PixelFormats.Bgra32,null,data,width*4);
            img.Freeze();return img;
        }
        public BitmapSource TomatoBadge(){
            Array.Clear(pixels,0,pixels.Length);
            Sprite(0,0,TomatoIcon,"bgyrhswd",0x25425e,0x299052,0x9cdd42,
                0xff6046,0xff9670,0xdd3737,0xfff0d6,0xad2e32);
            return TomatoImage(16,16);
        }
        public BitmapSource TomatoPlant(int stage,int f){
            Array.Clear(pixels,0,pixels.Length);
            bool sleepy=stage==6;
            if(sleepy)stage=1;
            int sway=(f>=3&&f<9)?1:(f>=15&&f<21?-1:0);
            // The plant sits on a short, dappled strip of grass.
            H(12,63,48,0xb2dba7);H(14,59,49,0xb2dba7);H(22,54,50,0xb2dba7);
            H(20,53,48,0x73b599);H(23,51,49,0x73b599);
            Sprite(10,40,new[]{
                "       g  ",
                "     g lg ",
                " g   lglg ",
                "  lg lgld ",
                "  gllggld g ",
                "   gdgldgl ",
                "  lllgdgdd ",
                "   gdddlggg"
            },"dlg",0x408568,0xb4df4a,0x74c457);
            Sprite(52,41,new[]{
                "      g    ",
                "  g  lg  g ",
                "g gl gl gl ",
                " lglgldlg  ",
                " ggglldg gg",
                "  dglgdgll ",
                "gggdgdggg  "
            },"dlg",0x408568,0xb4df4a,0x74c457);
            Sprite(15,42,new[]{"  a  "," aya ","awwya"," aya ","  a  "},"ayw",0xf99449,0xffd441,0xfffcbf);
            Sprite(59,41,new[]{"  a  "," aya ","awwya"," aya ","  a  "},"ayw",0xe35c4f,0xff9674,0xfffbb1);

            Sprite(24,30,TomatoPot,"kromdh",0x743e38,0xec723c,0xffa34d,0xb94a38,0x552f31,0xffd477);
            int eye=sleepy||f==15?1:0;
            for(int side=0;side<2;side++){
                int x=side==0?32:42;
                if(eye==0){Box(x,41,2,3,0x592f36);P(x,41,0xfff8bd);}
                else H(x-1,x+1,43,0x592f36);
                H(x+side*4-3,x+side*4-1,44,0xf77458);
            }
            H(37,38,45,0x743e38);P(36,44,0x743e38);P(39,44,0x743e38);

            int top=stage==0?21:stage==1?15:10;
            int tip=38+sway;
            TomatoStem(37,33,38,25);
            TomatoStem(38,25,tip,top);
            if(stage>0){
                Leaf(37,27+sway,false);Leaf(39,26-sway,true);
            }
            if(stage>=2){
                TomatoStem(38,20,25+sway,14);TomatoStem(25+sway,14,20+sway,17);
                TomatoStem(38,20,51+sway,13);TomatoStem(51+sway,13,56+sway,16);
                Leaf(25+sway,14,false);Leaf(51+sway,13,true);
                Fruit(20+sway,17,stage);
                Fruit(56+sway,16,stage);
            }
            Leaf(tip-1,top+1,false);Leaf(tip+1,top,true);
            if(sleepy){
                int t=f/8;
                Sprite(54,13-t,new[]{"aaaa","  a "," a  ","aaaa"},"a",0x5195b3);
                Sprite(60,5-t,new[]{"aaaaaa","    aa","   aa ","  aa  "," aa   ","aaaaaa"},"a",0x5195b3);
            }else{
                if(stage<=2){
                    double t=f*Math.PI/12;
                    LittleBee(10-stage*3+(int)Math.Round(3*Math.Cos(t)),18+(int)Math.Round(4*Math.Sin(t))-stage,f);
                }
                Pollen(62,30,f);Pollen(9,26,f+4);
                Pollen(55,stage==0?14:4,f+8);
                if(stage==5){Pollen(66,17,f+5);Pollen(11,11,f+8);Pollen(47,28,f+6);}
            }
            return TomatoImage(76,52);
        }
    }
}
