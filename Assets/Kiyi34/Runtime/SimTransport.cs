using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    public sealed partial class Session
    {
        public int FerryEnd=>PortIndex%2==0?PortIndex+1:PortIndex-1;
        public float Passage;
        Point sailFrom,sailTo;
        float sailDuration,travelled;
        readonly Point[] waypoints=new Point[7];
        int sailIndex,sailCount;
        void LayCourse(){
            sailCount=0;
            waypoints[sailCount++]=sailFrom;
            // The tall funnel must clear the central bridge spans in both directions.
            if(PortIndex>=2){
                waypoints[sailCount++]=new Point(185,407);
                waypoints[sailCount++]=new Point(236,180);
                waypoints[sailCount++]=new Point(233,-447);
                waypoints[sailCount++]=new Point(260,-636);
                waypoints[sailCount++]=new Point(316,-751);
                if(PortIndex==3)System.Array.Reverse(waypoints,1,sailCount-1);
            }
            waypoints[sailCount++]=sailTo;
            sailDuration=0;travelled=0;sailIndex=1;
            for(int i=1;i<sailCount;i++)sailDuration+=(waypoints[i]-waypoints[i-1]).Length/31;
        }
        public void BoardFerry(){
            if(Ride!=null||Heat>0||PortIndex<0||PortIndex>=4)return;
            var a=Sites[9+PortIndex].P;var b=Sites[9+FerryEnd].P;
            float s=a.x<250?1:-1;
            sailFrom=a+new Point(s*38,0);sailTo=b-new Point(s*38,0);
            LayCourse();Ship.Pos=sailFrom;Ship.Angle=(waypoints[1]-sailFrom).Heading;Ship.Velocity=Ship.Forward*31;
            Passage=0;
            Enter(Ship);Marker=null;Resume();
        }
        void TakeSpecial(Vehicle c){
            Abandon();Enter(c);c.Stop();
            if(!c.Stolen){c.Stolen=true;Pursuit(c==Aircraft?3:2);}
            if(c==Aircraft){
                Task=Job.Flight;raceCar=c;Limit=145;c.Altitude=0;
                Notify("W ile hızlan. Kalkış otomatik. Shift ile yüksel.",5);
            }else Notify("İskelede F ile in. R en yakın iskeleye döner.",5);
            RefreshTarget();
        }
        void Disembark(int i){
            Player.Pos=Sites[9+i].P;Player.Angle=0;CameraYaw=0;
            Enter(null);Notify(Sites[9+i].Name);RefreshTarget();
        }
        void Dock(int i) {
            int k=System.Array.IndexOf(Boats,Ride);
            if(k!=i&&k>=0){
                var from=Sites[9+k].P;
                Boats[k]=Boats[i];Boats[k].Pos=from+new Point(from.x<250?15:-15,-9);Boats[i]=Ride;
            }
            var point=Sites[9+i].P;
            Ride.Pos=point+new Point(point.x<250?15:-15,-9);
            Ride.Angle=point.x<250?Pi/2:-Pi/2;Ride.Stop();Disembark(i);
        }
        void LeaveSpecial(){
            if(Ride==Ship){Ship.Pos=sailTo;Ship.Stop();Disembark(FerryEnd);return;}
            if(Ride==Aircraft){
                if(Ride.Altitude>.2f||Speed>4){Notify("Piste in veya R ile piste dön");return;}
                Abandon();Player.Pos=Ride.Pos+new Point(5,0);Ride.Stop();Enter(null);CameraYaw=0;return;
            }
            for(int i=0;i<4;i++)if((Sites[9+i].P-Pos).Sq<42*42){Dock(i);return;}
            Notify("Bir iskeleye yaklaş");
        }
        void RecoverSpecial(){
            if(Ride==Ship){LeaveSpecial();return;}
            if(Ride==Aircraft){
                Ride.Pos=Sites[13].P;Ride.Angle=0;Ride.Altitude=0;Ride.Stop();CameraYaw=0;
                Abandon();Revision++;Notify("Piste döndün. F ile in.");return;
            }
            int nearest=0;
            for(int j=1;j<4;j++)if((Pos-Sites[9+j].P).Sq<(Pos-Sites[9+nearest].P).Sq)nearest=j;
            Dock(nearest);
        }
        static bool Water(Point p) {
            if(p.x<21||p.x>479||p.z>1460||p.z< -1160)return false;
            if((p-new Point(346,-312)).Sq<22*22)return false;
            if(p.x<53&&Abs(p.z-220)<24||p.x>445&&Abs(p.z+202)<24)return false;
            for(int j=9;j<=12;j++){
                var d=Sites[j].P-p;if(Abs(d.x)<23&&Abs(d.z)<5)return false;
            }
            foreach(int z in Bridges)if(Abs(z-p.z)<7)return p.x>87&&p.x<413;
            return true;
        }
        void Pilot(Controls u,float dt){
            var c=Ride;
            if(c==Ship){
                travelled+=dt;Passage=Min(1,travelled/sailDuration);
                var dir=waypoints[sailIndex]-c.Pos;
                c.Angle=Wrap(c.Angle+Clamp(Wrap(dir.Heading-c.Angle),-dt*.51f,dt*.51f));
                c.Velocity=dir.Unit*31;
                if(dir.Sq<=31*31*dt*dt){
                    c.Pos=waypoints[sailIndex++];
                    if(sailIndex>=sailCount){Passage=1;LeaveSpecial();}
                }else c.Pos+=c.Velocity*dt;
                return;
            }
            float v=c.Speed;
            if(c!=Aircraft){
                v=Clamp(v+(u.Gas*11-v*(u.Handbrake?2:.26f))*dt,-8,34);
                c.Angle=Wrap(c.Angle+u.Steer*dt*1.47f*Clamp(Abs(v)/4,.32f,1)*Sign(v));
                c.Roll=Approach(c.Roll,u.Steer*v*.003f,dt);
                c.Velocity=c.Forward*v;var next=Pos+c.Velocity*dt;
                if(Water(next))c.Pos=next;else c.Velocity*=-.32f;
                return;
            }
            bool strip=Abs(Pos.x-900)<44&&Pos.z>930&&Pos.z<1490;
            v=Clamp(v+dt*(19*u.Gas-(u.Handbrake?26:v*.062f)),c.Altitude>1?18:0,84);
            float target=c.Altitude;
            if(target<=1&&v>28)target=9;
            else if(target>.1f){
                if(Abs(u.Climb)>.01f)target+=u.Climb*60*dt;
                else if(target<66)target=68;
                if(strip&&v<31&&u.Handbrake)target=0;
            }
            c.Altitude=Clamp(c.Altitude+Clamp(target-c.Altitude,-32*dt,37*dt),0,158);
            if(strip&&c.Altitude<1.6f&&u.Handbrake){c.Altitude=0;v*=Max(0,1-2*dt);}
            c.Angle=Wrap(c.Angle+u.Steer*dt*(c.Altitude>0?.89f:1.55f));
            c.Roll=Approach(c.Roll,c.Altitude>1?-.48f*u.Steer:0,dt*1.1f);
            c.Pitch=Approach(c.Pitch,Clamp((c.Altitude-target)*.12f,-.24f,.22f),dt*.66f);
            c.Velocity=c.Forward*v;
            var q=Pos+c.Velocity*dt;
            if(c.Altitude<1&&!strip){
                c.Pos=new Point(Clamp(Pos.x,866,934),Clamp(Pos.z,944,1475));c.Stop();return;
            }
            if(c.Altitude>0&&(!strip||c.Altitude>32)){
                float floor=Strait(q.x)?(Abs(q.z-Bridge(q.z))<125?96:21):43;
                if(c.Altitude<floor)c.Altitude=Min(floor,c.Altitude+dt*66);
            }
            if(q.x<West-40||q.x>East+40||q.z>North+40||q.z<South-40){
                c.Angle=Wrap(c.Angle+Pi);c.Velocity=c.Forward*v;
                Notify("Hava sahası sınırı. Dönüş yapıldı.");return;
            }
            c.Pos=q;
        }
    }
}
