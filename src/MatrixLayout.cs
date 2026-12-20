using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Shiguang
{
    partial class Widget
    {
        // Stored positions use the unscaled quadrant canvas, never desktop pixels.
        const double ListX=4, ListY=27, ListW=152, ListH=100;
        const double CardH=22, CardGap=2, Pitch=CardH+CardGap;
        const double LastVisibleY=ListH-CardH-2;
        static double CardWidth(Entry item){
            int length=Math.Max(1,Math.Min(3,item.Text?.Length??3));
            return (item.HasSteps?75:57)-(3-length)*11;
        }
        static double Limit(double x,double lo,double hi){return Math.Max(lo,Math.Min(hi,x));}
        static Rect BoundsOf(Entry item){return new Rect(item.X,item.Y,CardWidth(item),CardH);}
        static bool Touches(Rect a,Rect b){
            return a.Left<b.Right+CardGap && b.Left<a.Right+CardGap &&
                a.Top<b.Bottom+CardGap && b.Top<a.Bottom+CardGap;
        }
        // A nearest free position is either directly under the pointer, or flush
        // with an obstacle. Test only those x coordinates, then the open vertical
        // intervals at each x. The board itself is continuous, with no snap grid.
        static Point FreePoint(Rect wanted,List<Rect> occupied,bool automatic){
            double right=ListW-wanted.Width;
            var columns=new HashSet<double>{wanted.X,0,right};
            foreach(Rect r in occupied){
                if(r.Right+CardGap<=right)columns.Add(r.Right+CardGap);
                if(r.Left>=wanted.Width+CardGap)columns.Add(r.Left-wanted.Width-CardGap);
            }
            Point best=new Point();
            double score=double.PositiveInfinity;
            foreach(double x in columns){
                double top=0;
                for(int j=0;j<=occupied.Count;j++){
                    bool last=j==occupied.Count;
                    Rect r=last?Rect.Empty:occupied[j];
                    if(!last && (x>=r.Right+CardGap || r.Left>=x+wanted.Width+CardGap))continue;
                    double limit=last?double.PositiveInfinity:r.Top-Pitch;
                    if(limit>=top){
                        double y=Limit(wanted.Top,top,limit);
                        if(automatic){
                            if(score>y || (score==y && x<best.X)){best=new Point(x,y);score=y;}
                        }else{
                            double d=(wanted.X-x)*(wanted.X-x)+(wanted.Y-y)*(wanted.Y-y);
                            if(y>LastVisibleY && wanted.Y<=LastVisibleY)d+=ListW*ListW+ListH*ListH;
                            if(d<score){best=new Point(x,y);score=d;}
                        }
                    }
                    if(last || (automatic && score<=top))break;
                    top=Math.Max(top,r.Bottom+CardGap);
                }
            }
            return best;
        }
        static void MigrateBoard(State data){
            if(data.FreeLayout)return;
            // Older cards formed a single column. Reuse visible positions and
            // place previously off-screen cards into the gaps before scrolling.
            for(int z=0;z<4;z++){
                var plans=data.Zone(z).OrderBy(i=>i.Y).ToList();
                foreach(Entry item in plans)if(item.Y>LastVisibleY)item.Y=-1;
                ArrangeZone(plans,null);
            }
            data.FreeLayout=true;
        }
        static void ArrangeZone(IEnumerable<Entry> items,Entry priority){
            var ordered=items.OrderBy(i=>i==priority?0:1).ThenBy(i=>i.Y).ToList();
            var occupied=new List<Rect>(ordered.Count);
            var pending=new List<Entry>();
            double end=0;
            // Reserve the drop first and keep every undisturbed neighbour fixed.
            // A negative Y means the user chose + without specifying a location.
            foreach(Entry item in ordered){
                item.X=Limit(item.X,0,ListW-CardWidth(item));
                if(item.Y<0){pending.Add(item);continue;}
                if(item==priority)item.Y=Math.Min(item.Y,(ordered.Count-1)*Pitch+LastVisibleY);
                else item.Y=Math.Min(item.Y,end+LastVisibleY);
                var area=BoundsOf(item);
                if(occupied.Any(r=>Touches(area,r))){pending.Add(item);continue;}
                occupied.Add(area);end=Math.Max(end,item.Y+Pitch);
            }
            if(pending.Count==0)return;
            occupied.Sort((a,b)=>a.Top.CompareTo(b.Top));
            foreach(Entry item in pending){
                Point fit=FreePoint(BoundsOf(item),occupied,item.Y<0);
                item.X=fit.X;item.Y=fit.Y;
                int next=occupied.FindIndex(r=>r.Top>fit.Y);
                occupied.Insert(next<0?occupied.Count:next,BoundsOf(item));
            }
        }
        void Arrange(int z,Entry item=null){
            ArrangeZone(state.Zone(z),item);
            if(item!=null&&!item.Done)
                matrixOffsets[z]=Limit(matrixOffsets[z],item.Y-LastVisibleY,item.Y);
        }
    }
}
