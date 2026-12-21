using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shiguang
{
    partial class PixelArt
    {
        Island garden;
        public BitmapSource Garden(int theme,DateTime month,int[] minutes,int frame){
            int seed=Island.Seed(theme,month);
            if(garden==null||garden.seed!=seed)garden=new Island(theme,month,seed);
            return garden.Render(minutes,frame);
        }
        public static Point[] GardenSpots(int theme,DateTime month){
            return Island.Places(month,Island.Seed(theme,month));
        }

        // The same plot map drives drawing and pointer hit testing. Coordinates
        // denote the centres of the flowers, not the ground beneath their stems.
        sealed partial class Island
        {
            const int W=142,H=109;
            readonly int[] baseLayer=new int[W*H],canvas=new int[W*H];
            readonly int[] waves=new int[132];
            readonly int[] top=new int[W],bottom=new int[W];
            readonly int theme,plan,layout,house,dock,water,light,shine,lawn,grass,deep;
            public readonly int seed;
            readonly Point[] positions;
            readonly bool mirror;
            int f;
            static readonly int[][] colors={
                // open water, shallow water, foam, lawn, shade, shadows
                new[]{0x239cd8,0x54dfde,0xe8fffb,0xffe59b,0xf8cb79,0xd8945e},
                new[]{0x329ab9,0x62d5c1,0xddfff4,0x9fdb63,0x81c958,0x3e995a},
                new[]{0x588fc6,0x86cfea,0xf8ffff,0xf5fcff,0xd4ecff,0x94c2eb},
                new[]{0x689dd5,0x88d8e6,0xffeff9,0xc3e689,0xa4d982,0x68ae75},
                new[]{0x212458,0x4656a5,0x93dafe,0x5a64ab,0x454d96,0x2a386e}
            };

            // Central promenade, winding path, side pier with a lily pond,
            // and a stream crossed by a footbridge. Positions leave room
            // for a flower in full bloom even at the end of a long month.
            static readonly int[][] plots={
                new[]{21,48,35,46,49,48,62,46,92,47,105,46,119,49,
                      14,58,28,57,42,59,56,57,86,58,100,57,114,60,128,58,
                      20,69,35,68,50,70,64,68,92,69,107,68,121,70,
                      31,78,44,79,57,80,70,79,97,79,111,78,
                      49,89,63,90,76,90},
                new[]{19,49,33,47,67,46,81,47,95,45,109,48,123,47,
                      14,59,28,58,42,59,73,58,87,57,101,60,115,58,128,58,
                      20,69,34,70,48,69,82,69,96,70,110,69,123,69,
                      30,79,44,80,57,79,85,79,99,79,113,78,
                      68,89,81,90,94,89},
                new[]{18,48,32,47,60,46,75,48,90,47,104,46,119,47,
                      14,59,43,58,57,57,97,58,111,57,125,58,
                      14,69,40,69,54,68,69,70,83,69,97,70,111,68,125,69,
                      33,79,47,78,61,80,75,79,89,80,102,80,115,79,
                      55,90,69,90,84,90},
                new[]{19,47,32,46,45,47,58,46,84,46,97,47,110,46,123,47,
                      13,58,25,57,37,58,49,57,61,58,82,58,94,57,106,58,118,57,130,58,
                      24,76,37,77,50,76,63,77,83,76,96,77,109,76,121,77,
                      43,86,56,87,69,89,82,87,95,87}
            };
            static readonly int[][] trails={
                new[]{71,37,71,42,78,49,72,56,77,68,86,76,87,91},
                new[]{49,36,49,44,58,54,57,62,69,73,71,78,56,90},
                new[]{49,36,49,41,41,49,29,55,27,65,21,75},
                new[]{71,36,71,52,72,58,72,76}
            };
            public static int Seed(int theme,DateTime date){
                return 1000000*theme+date.Year*12+date.Month;
            }
            static int Noise(int x,int y){
                unchecked{
                    uint n=(uint)(x*133123+y*875741+97807);
                    n=(n^(n>>13))*0x45d9f3b;
                    n=(n^(n>>16))*0x45d9f3b;
                    return (int)(n^(n>>16))&0x7fffffff;
                }
            }
            static int Family(int seed){return (seed/1000000+seed)%4;}
            public static Point[] Places(DateTime m,int seed){
                int family=Family(seed);
                var xy=plots[family];
                var spots=new Point[DateTime.DaysInMonth(m.Year,m.Month)];
                int flip=(seed/4)%2;
                // Give short months space in several beds, rather than
                // leaving the entire foreground empty in February.
                for(int i=0,j=0;i<spots.Length;i++,j+=2){
                    if((j==8&&spots.Length==28)||(j==30&&spots.Length<=29)||(j==46&&spots.Length<=30))j+=2;
                    int x=xy[j]+(family==3?0:Noise(seed,i)%3-1);
                    if(flip==1)x=W-1-x;
                    spots[i]=new Point((x+.5)/W,(xy[j+1]-3.5)/H);
                }
                return spots;
            }
            public Island(int theme,DateTime month,int seed){
                this.seed=seed;this.theme=theme;
                plan=Family(seed);layout=plan==1||plan==2?1:0;mirror=(seed/4)%2!=0;
                positions=Places(month,seed);
                house=Flip(trails[plan][0]);dock=Flip(trails[plan][trails[plan].Length-2]);
                var c=colors[theme];
                water=c[0];light=c[1];shine=c[2];lawn=c[3];grass=c[4];deep=c[5];
                Coast();TidePools();Landscape();
                // Water animation cannot paint over a tree or a building.
                for(int i=0;i<waves.Length;i++){
                    int x=Noise(i,seed)%W,y=Noise(seed,i)%H;
                    if(x<1||x>W-6||y<1||y>=H-1)continue;
                    bool clear=true;
                    for(int j=x-1;j<=x+5&&clear;j++)
                        for(int l=y-1;l<=y+1;l++){
                            int col=canvas[l*W+j]&0xffffff;
                            if(col!=light&&col!=Tint(water,light,Math.Max(0,9-l/11))&&
                               col!=Tint(Tint(water,light,Math.Max(0,9-l/11)),light,1)){clear=false;break;}
                        }
                    if(clear)waves[i]=y*W+x;
                }
                Array.Copy(canvas,baseLayer,canvas.Length);
            }
            public BitmapSource Render(int[] minutes,int frame){
                f=frame%48;
                Array.Copy(baseLayer,canvas,canvas.Length);
                Waves();
                for(int i=0;i<positions.Length;i++){
                    var p=positions[i];
                    Plant((int)(p.X*W),(int)(p.Y*H)+4,minutes!=null&&minutes.Length>i?minutes[i]:0,Noise(i,seed));
                }
                Breeze();
                var bitmap=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,canvas,W*4);
                bitmap.Freeze();return bitmap;
            }

            int Flip(int x){return mirror?W-1-x:x;}
            void P(int x,int y,int c){
                if((uint)x<W&&(uint)y<H)canvas[y*W+x]=c|unchecked((int)0xff000000);
            }
            void Box(int x,int y,int w,int h,int c){
                for(int i=0;i<h;i++)for(int j=0;j<w;j++)P(x+j,y+i,c);
            }
            static int Tint(int a,int b,int t){
                int u=16-t;
                return ((((a&0xff00ff)*u+(b&0xff00ff)*t)>>4)&0xff00ff)|((((a&0xff00)*u+(b&0xff00)*t)>>4)&0xff00);
            }
            void Patch(int x,int y,int w,int h,int c){
                for(int i=-h;i<=h;i++){
                    int l=(int)(w*Math.Sqrt(1-i*i/(h+.3)/(h+.3)));
                    Box(x-l,y+i,2*l+1,1,c);
                }
            }
            void Stamp(int x,int y,string[] sprite,int[] pal,bool reverse=false){
                for(int i=0;i<sprite.Length;i++){
                    string row=sprite[i];
                    for(int j=0;j<row.Length;j++){
                        if(row[j]<'a')continue;
                        P(x+(reverse?-j:j),y+i,pal[row[j]-'a']);
                    }
                }
            }

            // Shoreline keyframes, in island-local x coordinates.
            static readonly int[] coast={
                4,52,60, 8,44,65, 11,42,70, 14,38,72, 20,35,76,
                26,30,81, 36,25,85, 48,23,91, 58,19,93, 70,18,96,
                84,19,94, 98,22,91, 113,28,84, 120,32,80, 128,40,74,
                132,44,70, 137,51,63
            };
            void Coast(){
                for(int y=0;y<H;y++){
                    int c=Tint(water,light,Math.Max(0,9-y/11));
                    for(int x=0;x<W;x++){
                        int n=Noise(x/6+y/3,y/2)%9;
                        P(x,y,n<3?Tint(c,light,1):c);
                    }
                }
                for(int x=4,k=0;x<=137;x++){
                    while(coast[k+3]<x)k+=3;
                    int span=coast[k+3]-coast[k],step=x-coast[k],j=Flip(x);
                    int t=coast[k+1]+step*(coast[k+4]-coast[k+1])/span+Noise(seed,x/3)%3-1;
                    int b=coast[k+2]+step*(coast[k+5]-coast[k+2])/span-Noise(seed+9,x/3)%2;
                    top[j]=t;bottom[j]=b;
                    int floor=b+5+Noise(seed,x/5)%3;
                    for(int z=-6;z<=6;z++){
                        int rim=6-Math.Abs(z);
                        int d=Noise(x/3,z/3);
                        Box(j+z,t-rim,1,floor-t+2*rim+d%2,light);
                    }
                }
                for(int x=3;x<W-3;x++){
                    if(top[x]==0)continue;
                    int t=top[x],b=bottom[x],n=Noise(x/4,seed),h=theme==0?2:4;
                    int floor=b+h+n%3;
                    int c=theme==0?0xe8b063:theme==2?0x739dc4:theme==4?0x352959:theme==3?0xb17573:0x98604b;
                    int shadow=Tint(c,theme==4?0x160e34:0x362339,6);
                    int baseColor=Tint(c,0xffbc86,n%(theme==4?2:7));
                    Box(x,t,1,b-t+1,lawn);
                    for(int y=t;y<=b;y++){
                        int a=Noise(x/6+y/4,y/3)%10;
                        if(a<3)P(x,y,Tint(lawn,grass,7));
                        else if(a>8)P(x,y,Tint(lawn,shine,2));
                        int r=Noise(x,y+seed)%160;
                        if(r<7)Box(x,y,r%2+1,1,grass);
                        if(r==6)P(x,y-1,grass);
                        if(r==8)P(x,y,Tint(lawn,shine,8));
                    }
                    Box(x,b+1,1,floor-b,c);
                    Box(x,b+3,1,floor-b-2,baseColor);
                    if(n%4==1)Box(x,b+2,1,2,shadow);
                    if(Noise(x,b)%4==1)P(x,b+3,shadow);
                    if(theme!=0)P(x,floor,shadow);
                    int edge=Noise(x,seed)%5;
                    P(x,b-1,grass);P(x,b,edge==0?lawn:grass);
                    P(x,b+1,deep);
                    if(edge==1)P(x,b+2,deep);
                    if(edge==3)P(x,b-2,grass);
                    P(x,t,deep);P(x,t+1,grass);
                    if(edge!=1)P(x,floor+1,shine);
                    if(edge<2)P(x,floor+2,shine);
                    if(x%4<2)P(x,floor+3,Tint(light,water,5));
                }
                Road();
                if(plan==3)River();
                else{
                    Pier();
                    if(plan==2)Pond();
                }
            }
            void Road(){
                var path=trails[plan];
                for(int i=2;i<path.Length;i+=2){
                    int x0=path[i-2],y0=path[i-1];
                    for(int y=y0;y<=path[i+1];y++){
                        int x=Flip(x0+(y-y0)*(path[i]-x0)/(path[i+1]-y0));
                        int shift=Noise(seed,y)%3-1,w=3+Noise(y/3,seed)%2;
                        if(theme==2||theme==3||theme==4){
                            int lightStone=theme==2?0xbddcf4:theme==3?0xf8ecd1:0x9995d1;
                            int darkStone=theme==2?0x8fb9d4:theme==3?0xc39e99:0x3c407f;
                            if(y%4==0){
                                Patch(x+shift,y+1,w,1,darkStone);Patch(x+shift,y,w,1,lightStone);
                                P(x-w+1,y,shine);
                            }
                        }else{
                            int ground=theme==0?0xffefb7:0xf9d889;
                            Box(x-w,y,w*2+1,1,ground);
                            P(x+w+1,y,grass);
                            int q=Noise(seed,y)%8;
                            if(q<6)P(x+q-3,y,theme==0?grass:0xe2b36c);
                        }
                    }
                }
            }
            void Pier(){
                int x=dock,y=bottom[dock]-2;
                int dark=theme==4?0x261d46:0x724033,mid=theme==4?0x695080:0xb16b41;
                int board=theme==4?0x9d7bb3:0xe79654,edge=theme==4?0xf5c780:0xffcf7d;
                int slope=(mirror^(plan==2))?-1:1;
                for(int k=0;k<5;k++){
                    int a=x+2*k*slope,b=y+2*k;
                    Box(a-6,b+2,13,3,dark);Box(a-6,b,13,2,mid);
                    Box(a-6,b,12,1,board);Box(a-6,b,2+k%3,1,edge);
                }
                for(int k=0;k<=4;k+=4){
                    int a=x+2*k*slope,b=y+2*k;
                    for(int d=-6;d<=6;d+=12){
                        Box(a+d-1,b-2,3,7,dark);
                        Box(a+d-1,b-2,2,6,mid);Box(a+d-1,b-3,3,2,edge);
                    }
                }
            }
            void TidePools(){
                int shadow=Tint(water,0x291947,6);
                for(int k=0;k<4;k++){
                    int x=Flip(k<2?10+k*7:143-k*7);
                    if(plan==2&&k<2)continue;
                    int y=(k%2==0?87:95)+Noise(k,seed)%3;
                    if(theme==2){
                        Box(x-4,y-2,8,2,deep);
                        Patch(x,y-2,5,1,lawn);P(x+4,y-2,shine);
                    }else if(theme==3||theme==1){
                        Patch(x,y,5,1,water);Patch(x,y-1,4,1,deep);
                        Box(x-3,y-2,4,1,grass);P(x+1,y-1,light);
                        if(k%2==0){
                            Box(x-1,y-3,3,2,0xe45280);
                            Box(x-1,y-4,3,1,0xffc3da);P(x,y-3,0xffffcb);
                        }
                    }else if(theme==0){
                        Patch(x,y,5,1,water);
                        Patch(x,y-1,4,2,shadow);Patch(x-1,y-3,3,1,0x708a9a);
                        Box(x-3,y-3,3,1,0xd2ebe5);Box(x-4,y,8,1,shine);
                    }else{
                        Box(x,y-2,1,5,0x88a9ef);Box(x-1,y,3,1,shine);
                        P(x,y,0xfffddb);
                    }
                    P(x+5,y+1,shine);Box(x-4,y+2,4,1,light);
                }
            }
            void Pond(){
                int x=Flip(77),y=55;
                int edge=Tint(light,water,11);
                Patch(x,y+1,13,6,deep);
                Patch(x,y,13,6,grass);Patch(x,y,12,5,edge);
                Patch(x-2,y+1,10,4,light);Patch(x+7,y,6,3,light);
                for(int i=0;i<3;i++){
                    int px=x+i*6-6;
                    Box(px-2,y-3,4,1,shine);P(px,y+4,shine);
                }
                if(theme==2){
                    Box(x-6,y-2,2,3,shine);
                    Box(x-3,y-2,2,3,shine);
                    Patch(x+6,y,3,1,shine);
                }else{
                    int leaf=theme==4?0x3477ad:0x288159;
                    Patch(x+5,y+1,4,1,leaf);Patch(x-5,y-1,3,1,leaf);
                    Box(x+3,y,4,1,0x86da81);Box(x-5,y-1,3,1,0xb0ea88);
                    Stamp(x+1,y-4,new[]{"  a","babba","baaba"," ccc"},
                        theme==4?new[]{0xffecc9,0xa6effe,0x7887fc}:new[]{0xffedf5,0xffadc6,0xea5f99});
                }
            }
            void River(){
                for(int i=2;i<W-2;i++){
                    int x=Flip(i),y=61+(int)Math.Round(1.2*Math.Sin(i*.13))+Noise(seed,i/7)%2;
                    int w=Math.Min(i,W-i);
                    int h=w<12?5:4;
                    if(w>5){
                        Box(x,y-1,1,h+2,deep);
                        Box(x,y+h,1,1,grass);
                    }
                    Box(x,y,1,h,Tint(light,water,6));
                    if(i%7>1)P(x,y,water);
                    if(i%9>3)P(x,y+2,light);
                    if(i%15<3)P(x,y+h-1,shine);
                }
                int bridge=dock;
                int strut=theme==4?0x392057:theme==3?0x912143:0x783938;
                int plank=theme==4?0x8669ac:theme==3?0xe54e50:0xd97a40;
                int rim=theme==4?0xffc858:theme==3?0xffb378:0xffcd8c;
                for(int i=-6;i<=6;i++){
                    int x=bridge+i;
                    Box(x,58,1,12,strut);
                    for(int j=0;j<4;j++){
                        P(x,59+j*3,plank);
                        P(x,58+j*3,rim);
                    }
                    if(Math.Abs(i)>=5){
                        Box(x,55,1,14,strut);Box(x,55,1,11,plank);
                        for(int k=0;k<3;k++)P(x,55+k*5,rim);
                    }
                }
            }
            void Waves(){
                if(plan==2){
                    int x=Flip(77);
                    int t=f%24;
                    if(t<16)Box(x-10+t/2,57,4,1,shine);
                    if(t>8)Box(x+3+t/5,53,2,1,shine);
                }
                if(plan==3){
                    for(int k=0;k<8;k++){
                        int x=Flip((16*k+f/3)%128+6);
                        if(Math.Abs(x-dock)>10)Box(x,63+k%2,k%3+1,1,shine);
                    }
                }
                for(int i=0;i<waves.Length;i++){
                    if(waves[i]==0)continue;
                    int x=waves[i]%W,y=waves[i]/W;
                    int t=(f+i*3)%24;
                    int length=t<12?t:24-t;
                    int col=i%3==0?shine:light;
                    if(t<19)Box(x+length/5,y,1+length/4,1,col);
                    if((theme==4||i%6==0)&&t<5){
                        Box(x-1,y,3,1,shine);Box(x,y-1,1,3,shine);P(x,y,0xffffff);
                    }
                }
            }
        }
    }
}
