using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
namespace Shiguang
{
    partial class PixelArt {
        [STAThread] public static void Main(){
            var pen=new PixelArt();
            for(int i=0;i<4;++i){
                var img=pen.Image(i==3?1:i,0,i==3);
                var e=new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(img));
                using(var fs=File.Create("build/scene"+i+".png"))e.Save(fs);
            }
            pen.IconFile();
        }
        void IconFile(){
            Array.Clear(pixels,0,pixels.Length);
            Sprite(0,0,new[]{
                "       bb      bb       ",
                "      bwwb    bwwb      ",
                "   bbbbwwbbbbbbwwbbbb   ",
                "  brrrbwwbrrrrbwwbrrrb  ",
                " brhhhrbbrhhhhrbbrhhhrb ",
                " brhhhhhhhhhhhhhhhhhhrb ",
                " brrrrrrrrrrrrrrrrrrrrb ",
                " bbbbbbbbbbbbbbbbbbbbbb ",
                " bwwwwwwwwwwwwwwwwwwwwb ",
                " bwsssssssssssssssssswb ",
                " bwsssssssssyyyyssssswb ",
                " bwsssssssyyyyyyysssswb ",
                " bwssssssyyyyyyyyyssswb ",
                " bwssssssyyyyyyyyyssswb ",
                " bwsssswwwwyyyyyysssswb ",
                " bwsttwwwwwwwwssttttswb ",
                " bwttttttttttttttttttwb ",
                " bwttttttwwwtttttwwttwb ",
                " bwttttttttttttttttttwb ",
                " bwwwwwwwwwwwwwwwwwwwwb ",
                "  bccccccccccccccccccb  ",
                "   bbbbbbbbbbbbbbbbbb   "
            },"bwrhcyst",0x174268,0xfffef5,0xde4d43,0xff7451,0x88b9cb,0xffc02c,0xa2e5ff,0x209bd9);
            using(var f=new BinaryWriter(File.Create("assets/Shiguang.ico"))){
                int[] sizes={16,24,32,48,64,96,128,256};
                f.Write((short)0); f.Write((short)1); f.Write((short)sizes.Length);
                int offset=6+16*sizes.Length;
                foreach(var n in sizes){
                    int[] buf=new int[n*n];
                    for(int y=0;y<n;++y) for(int x=0;x<n;++x)
                        buf[y*n+x]=pixels[(y*24+12)/n*Width+(x*24+12)/n];
                    var img=BitmapSource.Create(n,n,96,96,PixelFormats.Bgra32,null,buf,n*4);
                    var e=new PngBitmapEncoder();e.Frames.Add(BitmapFrame.Create(img));
                    var m=new MemoryStream();e.Save(m);
                    f.Write((byte)n);f.Write((byte)n);f.Write((short)0);f.Write((short)1);f.Write((short)32);
                    f.Write((int)m.Length);f.Write(offset);long pos=f.BaseStream.Position;
                    f.BaseStream.Position=offset;f.Write(m.ToArray());offset+=(int)m.Length; f.BaseStream.Position=pos;
                }
            }
        }
    }
}
