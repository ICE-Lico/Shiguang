using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        public const int Width = 192, Height = 68;
        readonly int[] pixels = new int[Width * Height];
        public void P(int x, int y, int rgb)
        {
            if ((uint)x < Width && (uint)y < Height) pixels[y*Width+x] = rgb | unchecked((int)0xff000000);
        }
        public void H(int x1,int x2,int y,int rgb)
        {
            if ((uint)y >= Height) return;
            int i = y*Width + Math.Max(0, x1), end = y*Width + Math.Min(Width-1, x2);
            int color = rgb | unchecked((int)0xff000000);
            for (; i <= end; ++i) pixels[i] = color;
        }
        public void V(int x,int y1,int y2,int rgb)
        {
            for(int y=y1;y<=y2;y++) P(x,y,rgb);
        }
        public void Box(int x,int y,int w,int h,int rgb)
        {
            for(int row=y;row<y+h;++row) H(x,x+w-1,row,rgb);
        }
        public void Line(int x1,int y1,int x2,int y2,int rgb)
        {
            int dx=Math.Abs(x2-x1),sx=x1<x2?1:-1,dy=-Math.Abs(y2-y1),sy=y1<y2?1:-1,err=dx+dy;
            for(;;) {
                P(x1,y1,rgb);
                if(x1==x2 && y1==y2) break;
                int e=err*2;
                if(e>=dy){err+=dy;x1+=sx;}
                if(e<=dx){err+=dx;y1+=sy;}
            }
        }
        public void Sprite(int x,int y,string[] rows,string keys,params int[] colors)
        {
            for(int dy=0;dy<rows.Length;++dy)
                for(int dx=0;dx<rows[dy].Length;++dx){
                    int k=keys.IndexOf(rows[dy][dx]);
                    if (k>=0) P(x+dx,y+dy,colors[k]);
                }
        }
        public BitmapSource Image(int theme,int f,bool night,int phase=-1,DateTime? date=null)
        {
            if (theme==1) Forest(f, night);
            else if (theme==2) Winter(f);
            else if (theme==3) Fuji(f,phase>=0&&phase<=3?phase:night?3:1);
            else if (theme==4) Observatory(f,phase>=0&&phase<=4?phase:night?3:1,date??DateTime.Today);
            else Sea(f);
            var b=BitmapSource.Create(Width,Height,96,96,PixelFormats.Bgra32,null,pixels,Width*4);
            b.Freeze();
            return b;
        }
    }
}
