using System;
using System.Collections.Generic;
using static System.Math;

namespace Kiyi
{
    // Horizontal metres, Unity +Z is north. No allocations in the collision query.
    [Serializable]
    public struct Point
    {
        public float x, z;
        public Point(float x, float z) { this.x = x; this.z = z; }
        public float Sq => x*x + z*z;
        public float Length => (float)Sqrt(Sq);
        public Point Right => new Point(z,-x);
        public Point Unit => this / Max(.0001f, Length);
        public float Heading => (float)Atan2(x,z);
        public static Point Forward(float a) => new Point((float)Sin(a),(float)Cos(a));
        public static float Dot(Point p, Point q) => p.x*q.x+p.z*q.z;
        public static float Distance(Point p,Point q) => (p-q).Length;
        public static Point operator +(Point p,Point q) => new Point(p.x+q.x,p.z+q.z);
        public static Point operator -(Point p,Point q) => new Point(p.x-q.x,p.z-q.z);
        public static Point operator *(Point p,float n) => new Point(p.x*n,p.z*n);
        public static Point operator /(Point p,float n) => p*(1/n);
        public override string ToString() => $"({x:F1}, {z:F1})";
    }
    public enum SiteType { Dealer, Home, Shop, Food, Market, Ferry, Air, Docks, Sprint, Circuit, Clinic }
    public sealed class Site
    {
        public readonly string Name;
        public readonly Point P;
        public readonly SiteType Kind;
        public readonly int Tier;
        public Site(string name,int x,int z,SiteType kind,int tier=1) {
            Name=name; P=new Point(x,z); Kind=kind; Tier=tier;
        }
        public bool Building => Kind<=SiteType.Shop;
    }

    public static class City
    {
        public const int West=-900,East=1200,South=-1200,North=1500;
        public static readonly int[] Bridges={-600,300,1100};
        public static readonly Site[] Sites={
            new Site("Derya Oto",-50,17,SiteType.Dealer),
            new Site("Kuzgun Motors",650,517,SiteType.Dealer),
            new Site("34 Garaj",-450,-483,SiteType.Home),
            new Site("Karaca Döviz",-250,417,SiteType.Shop),
            new Site("Körfez Antika",550,-283,SiteType.Shop,2),
            new Site("Liman Müzayede",750,-683,SiteType.Shop,3),
            new Site("Yıldız Otomotiv",-350,817,SiteType.Dealer),
            new Site("Paketçi",9,77,SiteType.Food),
            new Site("Oto Pazarı",-95,5,SiteType.Market),
            new Site("Beşiktaş İskelesi",13,-50,SiteType.Ferry),
            new Site("Üsküdar İskelesi",487,-50,SiteType.Ferry),
            new Site("Ortaköy Marina",13,650,SiteType.Ferry),
            new Site("Kadıköy Marina",487,-840,SiteType.Ferry),
            new Site("Ufuk Havalimanı",900,980,SiteType.Air),
            new Site("Yenikapı Depoları",-714,-1002,SiteType.Docks),
            new Site("Çırağan Sprinti",3,110,SiteType.Sprint),
            new Site("Üç Köprü",2,300,SiteType.Circuit),
            new Site("Sahil Kliniği",-194,204,SiteType.Clinic)
        };
        public static readonly Point[] Stops={
            new Point(-105,190),new Point(-290,95),new Point(-193,-207),new Point(-6,-482),
            new Point(-490,-300),new Point(5,590),new Point(-590,705),new Point(494,-850),
            new Point(695,-108),new Point(608,494),new Point(810,-998),new Point(-195,1206)
        };
        public static readonly string[] StopNames={"Çırağan büfe","Yıldız kafe","Beşiktaş çarşı","Karaköy fırın","Galata ofis","Ortaköy sahil","Maslak plaza","Kadıköy rıhtım","Üsküdar meydan","Beylerbeyi yalı","Moda manav","Sarıyer balıkçı"};
        public static readonly Point[][] Races={
            new []{Sites[15].P,new Point(3,302),new Point(2,600),new Point(-110,600),new Point(-303,600),new Point(-304,410),new Point(-301,200),new Point(-112,199),new Point(-3,200)},
            new []{Sites[16].P,new Point(239,300),new Point(502,299),new Point(500,608),new Point(501,1100),new Point(268,1100),new Point(-4,1099),new Point(0,804),new Point(0,405),new Point(1,-5),new Point(0,-304),new Point(-1,-600),new Point(270,-600),new Point(500,-599)},
            new []{new Point(900,1280),new Point(523,1375),new Point(224,1030),new Point(244,475),new Point(282,-107),new Point(693,-251),new Point(890,348)}
        };
        public static readonly int[] GateY={64,102,120,107,116,87,91};
        public static readonly List<Point> Containers=new List<Point>();
        static City() {
            for(int i=0;i<38;i++) {
                var p=new Point(-875+(i%7)*39,-935-(i/7)*45);
                if(Abs(p.x+714)>25 || Abs(p.z+1002)>40) Containers.Add(p);
            }
        }
        public static float Clamp(float x,float a,float b)=>Max(a,Min(x,b));
        public static float Wrap(float a)=>(float)Atan2(Sin(a),Cos(a));
        public static float Approach(float f,float t,float step)=>f+Clamp(t-f,-step,step);
        public static int Snap(float x)=>100*(int)Round(x/100f);
        public static int Centre(float x)=>100*(int)Floor(x/100)+50;
        public static int Bridge(float z)=>z< -150?-600:z>700?1100:300;
        public static float Deck(float x) {
            if(x<=0 || x>=500)return 0;
            float s=(float)Sin(PI*x/500); return 16*s*s;
        }
        public static bool Strait(float x)=>x>18&&x<482;
        public static bool Airport(Point p)=>p.x>=600&&p.z>=900;
        public static bool Yard(Point p)=>p.x<=-600&&p.z<=-900;
        public static int ShopAt(int x,int z){
            for(int i=0;i<7;i++) if(x==Sites[i].P.x&&z==Sites[i].P.z+33)return i;
            return -1;
        }
        public static bool Park(int x,int z)=>ShopAt(x,z)<0 && ((Abs(x/100*43+z/100*23)%9==4)||(x==-50&&z==150));
        public static float Height(Point p) {
            if(Abs(p.z-Bridge(p.z))<10&&p.x>0&&p.x<500)return Deck(p.x);
            if(Airport(p)||Yard(p))return 0;
            if(p.x>10&&p.x<=18||p.x<490&&p.x>=482)return .16f;
            return .16f*Clamp((Min(Abs(p.x-Snap(p.x)),Abs(p.z-Snap(p.z)))-9.7f)*2,0,1);
        }
        public static bool Wall(Point p,float r=.1f) {
            float x=p.x,z=p.z;
            if(x<West-10+r||x>East+10-r||z<South-10+r||z>North+10-r)return true;
            if(x>17-r&&x<483+r)return Abs(z-Bridge(z))>9.4f-r;
            if(x>=10&&x<=490)return false;
            if(Airport(p))return (x>653-r&&x<733+r&&z>1050-r&&z<1320+r)||
                (x>1026-r&&x<1120+r&&z>1280-r&&z<1440+r)||(p-new Point(773,1160)).Sq<(9+r)*(9+r);
            if(Yard(p)){
                for(int i=0;i<Containers.Count;i++){
                    var d=Containers[i]-p;if(Abs(d.x)<6+r&&Abs(d.z)<2.2f+r)return true;
                }
                return false;
            }
            if(Abs(x-Snap(x))<=12.5f-r||Abs(z-Snap(z))<=12.5f-r)return false;
            int cx=Centre(x),cz=Centre(z);
            if(Park(cx,cz))return (p-new Point(cx,cz)).Sq<(8+r)*(8+r);
            return ShopAt(cx,cz)<0||Abs(x-cx)>4.65f-r||z>cz-24+r;
        }
        public static bool Clear(Point a,Point b,float r=.45f) {
            var delta=b-a; int n=(int)(delta.Length/2)+1;
            for(int k=1;k<n;k++)if(Wall(a+delta*(k/(float)n),r))return false;
            return !Wall(b,r);
        }
        public static string District(Point p){
            if(Strait(p.x))return Abs(p.z-Bridge(p.z))<11?(p.z>700?"Kuzey Köprüsü":p.z<0?"Güney Köprüsü":"Boğaz Köprüsü"):"İstanbul Boğazı";
            if(Airport(p))return "Ufuk Havalimanı";
            if(Yard(p))return "Yenikapı";
            if(p.z>930)return "Sarıyer";
            if(p.z< -900)return p.x<0?"Yenikapı":"Moda";
            if(p.x>480)return p.z< -410?"Kadıköy":p.z>340?"Beylerbeyi":"Üsküdar";
            if(p.x< -610)return "Kağıthane";
            if(p.x< -300)return p.z<0?"Sanayi":"Yıldız";
            return p.z>370?"Ortaköy":p.z< -360?"Karaköy":p.z<0?"Beşiktaş":"Çırağan";
        }
    }
}
