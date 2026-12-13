using System;
using System.Collections.Generic;
using static System.Math;
using static Kiyi.City;
namespace Kiyi
{
    public sealed partial class Session
    {
        public int Purse;
        public float Hidden,Caught;
        public float CoolTime=>4+Heat;
        public readonly List<Point> ChasePath=new List<Point>(24);
        int tick;
        public void Pursuit(int level){
            Heat=Min(4,Max(Heat==0?1:Heat+1,level));Caught=Hidden=0;
            for(int i=Cops.Count;i<=Heat;i++){
                var start=Roads.Nearest(Pos);float best=float.MaxValue;
                foreach(var n in Roads.Nodes){
                    float d=(n.P-Pos).Length;
                    if(d<70||d>240)continue;
                    bool open=true;foreach(var c in Cops)if((c.Pos-n.P).Sq<1200)open=false;
                    if(!open)continue;
                    float score=d+(Clear(Pos,n.P)?0:125)+rand.Next(24);
                    if(score<best){start=n.P;best=score;}
                }
                var unit=Add(Model.Patrol,Role.Police,start,(Pos-start).Heading);
                unit.Velocity=unit.Forward*10;Cops.Add(unit);
            }
            Speak("Derya  /  Devriyelerin görüşünden çık. Sayaç dolana kadar alıcının kapısı kapalı.",4);
            Marker=null;NextRoute=0;
        }
        void ResetPolice(){
            foreach(var c in Cops){
                Vehicles.Remove(c);
                if(c.Officer!=null)Rivals.Remove(c.Officer);
            }
            Cops.Clear();Heat=0;Hidden=Caught=0;
        }
        void Chase(Vehicle c,float dt){
            float distance=(Pos-c.Pos).Length;
            if(c.Officer!=null){
                if(distance<41)return;
                Rivals.Remove(c.Officer);c.Officer=null;c.Retry=0;
            }
            if(Ride==null&&distance<21&&Clear(c.Pos,Pos,1)){
                c.Stop();
                c.Officer=new Person(c.Pos,-2,5){Health=74,Hostile=true,Officer=true,Wait=Time+1.5f,Unit=c};
                Rivals.Add(c.Officer);return;
            }
            if(c.Retry<=Time||(c.Pos-c.Waypoint).Sq<13){
                c.Retry=Time+.38f;
                if(Clear(c.Pos,Pos,1))c.Waypoint=Pos;
                else {
                    Roads.Plan(c.Pos,Pos,ChasePath,1);
                    c.Waypoint=ChasePath.Count>1&&(ChasePath[0]-c.Pos).Sq<22?ChasePath[1]:ChasePath[0];
                }
            }
            var delta=c.Waypoint-c.Pos;
            float da=Wrap(delta.Heading-c.Angle);
            float target=Abs(da)>.56f?6:Min(23+Heat*3,5+(float)Sqrt(delta.Length*28));
            target=Min(target,Speed<5?Max(0,(distance-4.85f)*2.3f):distance*2.5f+3);
            float v=Approach(c.Speed,target,dt*(target>c.Speed?10+Heat:42));
            if(distance<5.2f&&Speed<4)v=0;
            c.Angle=Wrap(c.Angle+Bound(da,-dt*3.8f,dt*3.8f));
            c.Velocity=c.Forward*v;
            c.WheelAngle=Wrap(c.WheelAngle+v*dt/.362f);
            c.Steering=Approach(c.Steering,Bound(da*2,-1,1),dt*5);
            if(Handling.MoveBody(c,dt)>.5f)c.Retry=0;
            foreach(var other in Cops)if(other!=c&&(other.Pos-c.Pos).Sq<9){
                c.Pos=Slide(c.Pos,(c.Pos-other.Pos).Unit*(dt*3),1.1f);
            }
        }
        void Hunt(float dt){
            if(Heat<=0)return;
            float nearest=float.MaxValue;
            foreach(var c in Cops){
                if(c.Disabled||AtSea)continue;
                Chase(c,dt);
                if(Ride!=null)Impact(Handling.Collide(Ride,c)*.7f);
                var p=c.Officer==null?c.Pos:c.Officer.Pos;
                float d=(p-Pos).Sq;
                if(d<nearest&&Clear(Pos,p))nearest=d;
            }
            float radius=76+Heat*9;
            Hidden=nearest<radius*radius?0:Hidden+dt;
            Caught=nearest<(Ride==null?9:61)&&Speed<4.5f?Caught+dt:Max(0,Caught-dt*1.65f);
            if(Caught>3.5f){Respawn(false);return;}
            if(Hidden>=CoolTime){
                ResetPolice();RefreshTarget();Sfx(2);
                if(Purse>0){Pay(Purse,25,"Çanta");Purse=0;}
                else Notify("Takip bitti");
                if(Buyer>=0)Speak(DeliveryNote);
            }
        }
        public void Respawn(bool hospital){
            ResetPolice();Abandon();Shots.Clear();
            int penalty=Min(Save.money,hospital?750:1500);
            Save.money-=penalty;Save.cleanStreak=0;Purse=0;Bag=Buyer=-1;Passenger=false;UrgentEnd=0;
            if(Stash!=null){Stash.Stolen=false;Stash.Pos=Vacancy();Stash.Health=100;Stash.Stop();Stash=null;}
            if(Ride!=null&&Ride.Special)RecoverSpecial();
            if(Ride!=null){Ride.Stop();Ride.Health=Max(60,Ride.Health);}
            Player.Health=100;Player.Pos=new Point(4,70);CameraYaw=Player.Angle=0;
            Enter(null);
            Scooter.Pos=new Point(8,77);Scooter.Angle=0;Scooter.Stop();Scooter.Health=100;
            if(Own!=null){Own.Pos=new Point(4,60);Own.Angle=0;Own.Stop();}
            Checkpoint();RefreshTarget();
            Headline=hospital?"Sahilde uyandın":"Yakalandın";
            LastOutcome=Outcome.Failure;OutcomeMoney=-penalty;OutcomeXp=0;
            OutcomeLine=hospital?"Tedavin tamamlandı. Sahilde tekrar yola çıkabilirsin.":"Çekici ve ceza ücretleri hesabından düşüldü.";
            OutcomeExtra="Garajın ve bitirdiğin bölümler korundu.";
            Show(Panel.Report);
        }
        public void Impact(float force){
            if(Ride==null||Ride.HitDelay>0||force<4)return;
            Ride.HitDelay=.38f;Shake=Min(.36f,force*.012f);Flash=.15f;
            Ride.Health=Max(0,Ride.Health-Min(27,(force-3)*.8f)/(1+(Ride.Record?.armor??0)*.37f));
            if(Loaded&&CorrectRide)Quality=Max(0,Quality-force*1.55f);
            if(force>13)Damage((force-12)*(Ride.Bike?1.26f:.35f));
            Sfx(4);
        }
        void DriveTraffic(Vehicle c,float dt,float d){
            var a=c.From;var b=c.To;
            var lane=(b.P-a.P).Unit;
            var target=b.P+lane.Right*3.5f;
            if((target-c.Pos).Sq<13){
                int k=rand.Next(b.Links.Count);Routes.Junction goal=a;
                for(int i=0;i<b.Links.Count;i++){
                    var n=b.Links[(i+k)%b.Links.Count];
                    if(n!=a&&!Airport(n.P)&&!Yard(n.P)){goal=n;break;}
                }
                c.From=b;c.To=goal;return;
            }
            float da=Wrap((target-c.Pos).Heading-c.Angle);
            float cruise=Abs(da)>.32f||(target-c.Pos).Sq<108?6:c.Cruise;
            if(d<110&&Point.Dot(c.Forward,(Pos-c.Pos).Unit)>.88f)cruise=0;
            float speed=Approach(c.Speed,cruise,dt*(cruise==0?24:5));
            c.Angle=Wrap(c.Angle+Bound(da,-dt*3.7f,dt*3.7f));
            c.Velocity=c.Forward*speed;
            c.WheelAngle=Wrap(c.WheelAngle+speed*dt/.353f);
            c.Steering=Approach(c.Steering,Bound(da*2,-1,1),dt*5);
            var next=c.Pos+c.Velocity*dt;
            if(Wall(next,1)) {
                c.Pos=a.P+lane.Right*3.5f;c.Angle=lane.Heading;
            }else c.Pos=next;
        }
        void Traffic(float dt){
            tick++;
            for(int i=0;i<Vehicles.Count;i++){
                var c=Vehicles[i];
                if(c==Ride||c.Role==Role.Police||c.Special)continue;
                float d=(Pos-c.Pos).Sq;
                if(c.Role==Role.Traffic){
                    if(d>160*160&&(tick+i)%12!=0)continue;
                    DriveTraffic(c,d>160*160?12*dt:dt,d);
                }else if(c.Velocity.Sq>0)Handling.DriftToRest(c,dt);
                if(AtSea||d>36)continue;
                if(Ride!=null)Impact(Handling.Collide(Ride,c)*.76f);
                else{
                    var axis=c.Forward;
                    var p=c.Pos+axis*Bound(Point.Dot(Pos-c.Pos,axis),-c.HalfAxle,c.HalfAxle);
                    var r=Pos-p;
                    if(r.Length<c.Radius+.34f){
                        Player.Pos=Slide(Pos,r.Unit*(c.Radius+.34f-r.Length),.34f);
                        if(c.Speed>8&&Time>HurtAt+1)Damage(9);
                    }
                }
            }
            if(Ride!=null&&Ride.Health<=0){
                if(Heat>0){Respawn(false);return;}
                int fee=Min(Save.money,650);Save.money-=fee;
                Ride.Health=70;Ride.Stop();Recover();Checkpoint();
                Notify("Yol yardımı    −₺"+fee);
            }
        }
    }
}
