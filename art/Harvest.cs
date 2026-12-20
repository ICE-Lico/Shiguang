using System;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        public BitmapSource BasketBadge(){
            Array.Clear(pixels,0,pixels.Length);
            Sprite(0,0,new[]{
                "        kkkk        ",
                "      kkyyyykk      ",
                "     kykkiikkyk     ",
                "    kyk      kyk    ",
                "    kyk   gg kyk    ",
                "  ggkyk   lggrgkgg  ",
                "   lggrgrrgrrrrglg  ",
                "  khrgrrrrghrrrggk  ",
                "  krrrsrrskrhrgrsk  ",
                " kkkssssskrrrsssskk ",
                "kyyykkkkkkkkkkkkyyyk",
                "kwwyyyyyyyyyyyyyyyok",
                " kkkkkkkkkkkkkkkkkk ",
                "  kwyyoyyyoyyyoyok  ",
                "  kyyyooyyoyyoyook  ",
                "   kooyyooyooyoik   ",
                "   kyoyyyoyyyoyik   ",
                "    kiioooiooiik    ",
                "     kkkkkkkkkk     "
            },"kyoiwglrhs",0x623a35,0xffc251,0xe78b39,0xaa5836,0xffeda2,PlantDark,0x88bf43,0xff553f,0xfff2b3,0xdd3335);
            return TomatoImage(20,20);
        }
        public BitmapSource TomatoBasket(int count){
            Array.Clear(pixels,0,pixels.Length);
            const int brown=0x703b34,light=0xffe591,honey=0xffc64a,straw=0xeb9435,shade=0xb75b32;
            H(4,42,36,0xadd5ac);H(7,40,37,0xadd5ac);H(15,33,38,0xadd5ac);
            H(11,36,36,0x78b993);H(15,32,37,0x78b993);
            Sprite(1,28,new[]{
                "     l  ",
                "  l lg  ",
                " gl lg  ",
                "  glgg d",
                "l glgdgd",
                "glgggdd ",
                " lggdd  ",
                "  gddd  "
            },"lgd",0xb4df4a,0x74c457,0x408568);
            Sprite(38,29,new[]{
                "  g    ",
                "g lg  l",
                "g gl gl",
                " gglgg ",
                "ggdggg ",
                " gdgg  ",
                " ddd   "
            },"lgd",0xb4df4a,0x74c457,0x408568);
            Sprite(4,30,new[]{"  a  "," aya ","awwya"," aya ","  a  "},"ayw",0xff9448,0xffdc40,0xfff9c9);
            // Curved wicker handle, shown behind the fruit.
            Sprite(11,2,new[]{
                "         kkkkkkkk         ",
                "      kkkwwyyyyyykkk      ",
                "     kwwyyyooyyyyyyyk     ",
                "    kwyyokkkkkkkkoyyok    ",
                "   kwyokk        kkyyok   ",
                "  kwyok            kyyok  ",
                "  kyok              kyok  ",
                " kwyok              kyook ",
                " kyok                kyok ",
                "kwyok                kyook",
                "kwyk                  kyok",
                "kyok                  kyok",
                "kyok                  kyok",
                "kyok                  kyok",
                "kyok                  kyok",
                "kyok                  kyok"
            },"kwyo",brown,light,honey,straw);
            Box(9,17,30,8,brown);Box(7,18,34,6,brown);Box(10,18,28,4,shade);
            if(count>0){
                if(count>=3){
                    Fruit(24,7,5);
                    Leaf(17,19,false);Leaf(31,19,true);
                }
                Fruit(count==1?24:16,12,5);
                if(count>=2)Fruit(31,11,5);
                Pollen(6,8,4);Pollen(41,5,3);
            }
            // Interleaved strips with a thick band at the rim.
            Sprite(6,20,new[]{
                "kkkk                            kkkk",
                "kwwykkkkkkkkkkkkkkkkkkkkkkkkkkkkyyyk",
                "kwwwwyyyyyyyyyyyyyyyyyyyyyyyyyyyyook",
                "kyyyyyyyyyyyyyyyyyyyyyyyyyyyyyoooosk",
                " kkooooooooooooooooooooooooooooookk ",
                "  kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk  "
            },"kwyos",brown,light,honey,straw,shade);
            for(int j=0;j<9;j++){
                int x=8+(j+1)/3;
                H(x,47-x,26+j,brown);
                for(int i=x+1;i<=46-x;i++){
                    int k=(i+(j/3%2)*3)%6;
                    int tone=k==0?shade:j%3==2?straw:j%3==0&&k<4?light:honey;
                    if(i>41-x/2||j==8)tone=tone==straw||k==0?shade:straw;
                    P(i,26+j,tone);
                }
            }
            H(12,35,35,brown);H(14,33,36,brown);H(14,33,35,shade);
            return TomatoImage(48,40);
        }
    }
}
