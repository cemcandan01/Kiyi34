using System;
using System.Collections.Generic;
using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    public struct Pulse
    {
        public Point Pos,Direction;
        public float Life,Y,Vertical;
        public bool Friendly;
    }
    public sealed partial class Session
    {
        public readonly List<Pulse> Shots=new List<Pulse>(32);
        public float HurtAt=-10,Energy=100,HitMark;
        float attackAt;
        public static readonly string[] Names={"Deniz","Bahar","Ozan","Seda","Arda","Meriç","Melis","Kerem","Öykü","Naz","Can","Eren"};
        public int CrewLeft {
            get{int n=0;foreach(var v in Rivals)if(!v.Officer&&!v.Down)n++;return n;}
        }
        void SpawnCrew(){
            Rivals.RemoveAll(n=>!n.Officer);
            Point[] pos={new Point(-733,-992),new Point(-701,-982),new Point(-684,-1002),new Point(-737,-1030),new Point(-715,-1033)};
            foreach(var p in pos)Rivals.Add(new Person(p,-1,6){Health=78});
        }
        void Damage(float amount){
            Player.Health=Max(0,Player.Health-amount);
            HurtAt=Time;Flash=.32f;Shake=.13f;
        }
        public void Heal(bool clinic=false){
            if(Player.Health>=100){Notify("Canın tam");return;}
            if(clinic){
                if(Save.money<250){Notify("Tedavi ₺250");return;}
                Save.money-=250;Player.Health=100;
            }else{
                if(Save.medkits==0){Notify("J ile sağlık paketi al");return;}
                Save.medkits--;Player.Health=Min(100,Player.Health+55);
            }
            Sfx(2);Checkpoint();
        }
        public void Snatch(){
            var n=Neighbour();
            if(!Free||n==null||n.Robbed){Notify("Önce aktif işleri bitir ve bir yayaya yaklaş");return;}
            n.Robbed=true;n.Flee=Time+6;Purse=rand.Next(750,2550);
            Pursuit(1);Notify("Çanta sende. Takipten kurtul.");
        }
        public Person Aim(float heading) {
            float best=float.MaxValue;Person hit=null;
            for(int type=0;type<2;type++){
                var set=type==0?Rivals:Walkers;
                foreach(var n in set){
                    var delta=n.Pos-Pos;if(n.Down||delta.Sq>65*65)continue;
                    float d=delta.Length,a=Abs(Wrap(delta.Heading-heading));
                    if(a>.112f+Min(.23f,.56f/Max(.1f,d)))continue;
                    float score=a*55+d*.1f+type*2;
                    if(score>=best||!Clear(Pos,n.Pos))continue;
                    hit=n;best=score;
                }
            }
            return hit;
        }
        public void Hit(Person n,float amount){
            if(n.Down)return;
            n.Health-=amount;HitMark=.16f;
            if(n.Id>=0){n.Flee=Time+7;if(Heat==0)Pursuit(2);}
            else n.Hostile=true;
            if(!n.Down)return;
            n.Wait=Time+60;
            if(n.Officer&&n.Unit!=null){
                n.Unit.Disabled=true;
                if(Heat<4)Pursuit(Heat+1);
            }
            if(!n.Officer&&n.Id<0&&Task==Job.Depot&&CrewLeft==0){
                Abandon();Save.contracts++;Pay(12000,95,"Depo temizlendi");
            }
        }
        void Shoot(Point start,float angle,bool friendly,Point goal){
            float y=Height(start)+1.27f;
            Shots.Add(new Pulse {Pos=start,Y=y,Direction=Point.Forward(angle),Life=friendly?.94f:1.8f,
                Friendly=friendly,Vertical=(Height(goal)+1.08f-y)/Max(1,(goal-start).Length)});
            if(friendly){attackAt=Time+.19f;Energy-=7;Sfx(5);}
        }
        void Combat(Controls input,float dt){
            HitMark=Max(0,HitMark-dt);
            if(!input.Attack&&Time>attackAt+.14f)Energy=Min(100,Energy+37*dt);
            if(Ride==null&&Armed&&input.Attack&&Time>=attackAt&&Energy>=7){
                var v=Aim(input.Heading);
                var target=v==null?Pos+Point.Forward(input.Heading)*65:v.Pos;
                Shoot(Pos,(target-Pos).Heading,true,target);
            }
            for(int i=0;i<Walkers.Count;i++){
                var n=Walkers[i];float d=(n.Pos-Pos).Sq;
                if(n.Down){
                    if(Time>n.Wait){n.Health=90;n.Robbed=false;n.Pos=new Point(n.HomeX,n.HomeZ);}
                    continue;
                }
                if(d>150*150||Time<n.Wait)continue;
                if(Time<n.Flee){
                    n.Angle=(n.Pos-Pos).Heading;
                    n.Pos=Slide(n.Pos,Point.Forward(n.Angle)*(dt*4.3f),.37f);
                }else{
                    if(n.Flee>0){n.Flee=0;n.Pos=new Point(n.HomeX,n.HomeZ);n.Angle=0;}
                    if(Abs(n.Pos.z-n.HomeZ)>36)n.Angle=n.Pos.z>n.HomeZ?Pi:0;
                    var next=n.Pos+Point.Forward(n.Angle)*dt*1.39f;
                    if(Wall(next,.38f))n.Angle=Wrap(n.Angle+Pi);else n.Pos=next;
                }
                n.Walk+=dt*(n.Flee>Time?13:6);
                if(Ride!=null&&!AtSea&&Speed>7&&d<1.69f&&Time>=n.Flee)Hit(n,60);
            }
            foreach(var e in Rivals){
                if(e.Down||AtSea)continue;
                float d=(Pos-e.Pos).Length;
                if(d>75||!Clear(e.Pos,Pos))continue;
                e.Angle=(Pos-e.Pos).Heading;
                if(d>30&&!e.Hostile)continue;
                e.Hostile=true;
                if(d>(e.Officer&&!Armed?1.92f:10)){
                    e.Pos=Slide(e.Pos,Point.Forward(e.Angle)*dt*2.55f,.42f);e.Walk+=dt*8;
                }else e.Walk=0;
                if(e.Officer&&!Armed&&d<9)e.Wait=Time+.5f;
                if(e.Wait<=Time&&d<39){
                    e.Wait=Time+1.53f+(float)rand.NextDouble()*.9f;
                    Shoot(e.Pos,e.Angle+((float)rand.NextDouble()-.5f)*.105f,false,Pos);
                }
            }
            for(int i=Shots.Count-1;i>=0;i--){
                var s=Shots[i];float step=dt*(s.Friendly?78:37);
                s.Pos+=s.Direction*step;s.Y+=s.Vertical*step;s.Life-=dt;
                if(Wall(s.Pos))s.Life=0;
                else if(s.Friendly){
                    for(int t=0;t<2&&s.Life>0;t++){
                        var set=t==0?Rivals:Walkers;
                        foreach(var n in set){
                            if(!n.Down&&(s.Pos-n.Pos).Sq<.64f&&Abs(Height(n.Pos)+1.1f-s.Y)<1.2f){
                                Hit(n,34);s.Life=0;break;
                            }
                        }
                    }
                }else if(!AtSea&&(s.Pos-Pos).Sq<(Ride==null?.34f:1.77f)&&Abs(Floor+1.1f-s.Y)<1.23f){
                    Damage(Ride==null?8:3);s.Life=0;
                }
                if(s.Life<=0)Shots.RemoveAt(i);else Shots[i]=s;
            }
            if(Player.Health<=0){Respawn(true);return;}
            if(Time-HurtAt>10&&Player.Health<65)Player.Health=Min(65,Player.Health+4*dt);
        }
    }
}
