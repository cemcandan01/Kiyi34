using System;
using System.Collections.Generic;
using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    // Grid intersections form the graph. Boat and air markers use a direct bearing.
    public sealed class Routes
    {
        public sealed class Junction
        {
            public readonly Point P;
            public readonly List<Junction> Links=new List<Junction>(4);
            internal float Cost,Estimate;
            internal Junction Previous;
            internal bool Closed,Queued;
            public Junction(Point p){ P=p; }
        }
        public readonly List<Junction> Nodes=new List<Junction>(512);
        readonly List<Junction> open=new List<Junction>(512);
        readonly List<Point> raw=new List<Point>(72);
        public Routes(){
            for(int x=West;x<=East;x+=100)
            for(int z=South;z<=North;z+=100){
                var p=new Point(x,z);
                if(Strait(x)||Wall(p,1.25f))continue;
                var node=new Junction(p);
                foreach(var other in Nodes) {
                    var d=p-other.P;
                    bool bridge=x==500&&other.P.x==0&&z==other.P.z&&Bridge(z)==z;
                    if(!bridge&&(d.Sq!=10000||!Clear(p,other.P,1.2f)))continue;
                    node.Links.Add(other);other.Links.Add(node);
                }
                Nodes.Add(node);
            }
        }
        public Point Nearest(Point p) {
            float best=float.MaxValue;Point result=p;
            foreach(var node in Nodes){
                float d=(p-node.P).Sq;
                if(d<best){best=d;result=node.P;}
            }
            return result;
        }
        void Offer(Junction n, Junction parent,float cost,Point target){
            if(n.Closed||cost>=n.Cost)return;
            n.Cost=cost;n.Previous=parent;n.Estimate=cost+(target-n.P).Length;
            if(!n.Queued){n.Queued=true;open.Add(n);}
        }
        static Point Gate(Point p) {
            for(int i=0;i<7;i++){
                var site=Sites[i].P;
                if(Abs(p.x-site.x)<5&&p.z>site.z-6&&p.z<site.z+11)return site-new Point(0,17);
            }
            return p;
        }
        static bool Near(Point a, Point b,float r){
            if(Strait(a.x))return a.z==Bridge(a.z)?b.z==a.z:
                (b.x==0||b.x==500)&&b.z==Bridge(a.z)&&Clear(a,b,r);
            return (a-b).Sq<22501&&Clear(a,b,r);
        }
        // The caller owns the output so repeated GPS and pursuit queries reuse memory.
        public bool Plan(Point from,Point to,List<Point> output,float r=.65f) {
            output.Clear();
            if(Clear(from,to,r)){output.Add(to);return true;}
            var a=Gate(from);var b=Gate(to);
            open.Clear();
            foreach(var n in Nodes){
                n.Cost=float.PositiveInfinity;n.Closed=n.Queued=false;
                if(Near(a,n.P,r))Offer(n,null,(n.P-a).Length,b);
            }
            Junction end=null;
            while(open.Count>0) {
                int k=0;
                for(int i=1;i<open.Count;i++)if(open[i].Estimate<open[k].Estimate)k=i;
                var n=open[k];
                open[k]=open[open.Count-1];open.RemoveAt(open.Count-1);n.Closed=true;
                if(Near(b,n.P,r)){end=n;break;}
                foreach(var link in n.Links)Offer(link,n,n.Cost+(link.P-n.P).Length,b);
            }
            if(end==null){output.Add(to);return false;}
            raw.Clear();raw.Add(to);
            if((b-to).Sq>1)raw.Add(b);
            for(var q=end;q!=null;q=q.Previous)raw.Add(q.P);
            if((from-a).Sq>1)raw.Add(a);
            var prev=from;
            int last=raw.Count;
            while(last>0){
                int j=0;
                while(j<last-1&&!Clear(prev,raw[j],r))j++;
                if((prev-raw[j]).Sq>.25f||j==0)output.Add(raw[j]);
                prev=raw[j];last=j;
            }
            return true;
        }
    }
}
