using System;
using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    // Ground response at 120 Hz. Velocity is stored in world space, separately
    // from heading, so steering, sliding and hitting another car do not zero it.
    public static class Handling
    {
        public const float Dt=1f/120;
        static float Ease(float rate,float dt)=>1-(float)Exp(-rate*dt);
        public static void Integrate(Vehicle c,Controls input,float dt,float wet) {
            var s=c.Info;
            int motor=c.Record?.motor??0, tires=c.Record?.grip??0;
            float accel=s.Accel*(1+motor*.112f),top=s.Top+motor*3.6f;
            var dir=c.Forward;
            float v=Point.Dot(dir,c.Velocity),speed=Abs(v);
            bool sliding=input.Handbrake&&speed>4;
            c.Boosting=input.Boost&&!input.Handbrake&&input.Gas>0&&v>6&&c.Boost>.015f;
            c.Boost=Clamp(c.Boost+(c.Boosting?-.34f:.054f)*dt,0,1);
            c.Brake=input.Gas*v<-.06f||input.Handbrake;
            float drive=input.Gas*(v*input.Gas<0?21:input.Gas<0?6.4f:accel*(.77f+.0023f*c.Health));
            if(c.Boosting)drive+=14;
            float drag=(Abs(input.Gas)<.1f?1.53f:.13f)+speed*speed*accel/(top*top);
            if(input.Handbrake)drag+=input.Gas==0?16:10;
            float slope=(Height(c.Pos+dir*1.15f)-Height(c.Pos-dir*1.15f))/2.3f;
            if(speed>.4f)drive-=slope*8;
            v=Approach(v,0,drag*dt)+drive*dt;
            if(v>top&&!c.Boosting)v=Approach(v,top,dt*3);
            v=Clamp(v,-10.5f,top+12);
            c.Steering+=(input.Steer-c.Steering)*Ease(input.Steer==0?13:8.9f,dt);
            float turn=(sliding?2.48f:(1.99f*s.Steer+tires*.083f)/(1+speed*.027f));
            float rate=c.Steering*Sign(v)*Min(1,speed/5.4f)*turn;
            c.Yaw+=(rate-c.Yaw)*Ease(sliding?6.6f:14,dt);
            c.Angle=Wrap(c.Angle+c.Yaw*dt);
            c.Velocity+=dir*(v-Point.Dot(dir,c.Velocity));
            var forward=c.Forward;
            float grip=(s.Grip+tires*1.5f)*(1-wet*.21f);
            float lateral=Point.Dot(c.Velocity,forward.Right);
            c.Slip=lateral;
            c.Velocity-=forward.Right*(lateral*Ease(sliding?1.85f:grip,dt));
            float rollTarget=Clamp(c.Yaw*v*.0035f,-.095f,.095f);
            if(c.Bike)rollTarget=Clamp(-c.Yaw*v*.019f,-.49f,.49f);
            c.Roll+=(rollTarget-c.Roll)*Ease(6.4f,dt);
            c.Pitch+=(-drive*.002f-slope-c.Pitch)*Ease(10.4f,dt);
            c.Travel+=speed*dt;
            c.WheelAngle=Wrap(c.WheelAngle+v*dt/(c.Bike?.29f:.364f));
            c.HitDelay=Max(0,c.HitDelay-dt);
        }

        public static float MoveBody(Vehicle c,float dt){
            float height=Height(c.Pos),impact=0;
            var before=c.Pos;
            var delta=c.Velocity*dt;
            float r=c.Radius;
            var f=c.Forward;
            float tip=c.HalfAxle*.84f;
            for(int axis=0;axis<2;axis++){
                var dest=c.Pos+(axis==0?new Point(delta.x,0):new Point(0,delta.z));
                float v=axis==0?c.Velocity.x:c.Velocity.z;
                bool blocked=Wall(dest,r);
                // Keep either end from digging into a facade, but always let
                // the car back away if the driver turned beside a wall.
                var end=f*(tip*Sign(Point.Dot(f,dest-c.Pos)));
                if(!blocked&&Wall(dest+end,r)&&!Wall(c.Pos+end,r))blocked=true;
                if(!blocked){c.Pos=dest;continue;}
                impact=Max(impact,Abs(v));
                if(axis==0)c.Velocity.x*=-.19f;else c.Velocity.z*=-.19f;
                if(c.Velocity.Sq>4){
                    float target=c.Velocity.Heading+(c.Speed<0?(float)PI:0);
                    c.Angle+=Clamp(Wrap(target-c.Angle),-dt*4,dt*4);
                }else c.Angle+=c.Steering*dt*1.22f;
            }
            c.Lift=Clamp((c.Lift+height-Height(c.Pos))*(1-Ease(13,dt)),-.125f,.24f);
            if((before-c.Pos).Sq<1e-10f&&Abs(c.Steering)>.25f)c.Yaw*=.9f;
            return impact;
        }

        // Rounded rectangles approximated by three contact circles. Resolve
        // the deepest contact just once per pair, with angular and linear impulse.
        public static float Collide(Vehicle a,Vehicle b){
            if(a==b||a.Special||b.Special||b.Disabled||(a.Pos-b.Pos).Sq>29)return 0;
            var f=a.Forward;var g=b.Forward;
            float sum=a.Radius+b.Radius,depth=0,armA=0,armB=0;
            Point n=default;
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                var d=a.Pos+f*(i*a.HalfAxle)-b.Pos-g*(j*b.HalfAxle);
                float sq=d.Sq;
                if(sq>sum*sum)continue;
                float len=(float)Sqrt(sq);
                if(sum-len<=depth)continue;
                n=len<.0001f?f.Right:d/len;
                depth=sum-len;armA=i*a.HalfAxle;armB=j*b.HalfAxle;
            }
            if(depth<=0)return 0;
            float share=b.Info.Mass/(a.Info.Mass+b.Info.Mass);
            float closing=Point.Dot(b.Velocity-a.Velocity,n);
            var b2=b.Pos-n*(depth*(1-share));
            bool stuck=Wall(b2,b.Radius);
            var a2=a.Pos+n*(depth*(stuck?1:share));
            if(!stuck)b.Pos=b2;
            if(!Wall(a2,a.Radius))a.Pos=a2;
            if(closing<=0)return 0;
            float impulse=closing*1.105f;
            a.Velocity+=n*(impulse*share);
            b.Velocity-=n*(impulse*(1-share));
            a.Yaw=Clamp(a.Yaw+Point.Dot(n,f.Right)*armA*impulse*.036f,-2.95f,2.95f);
            b.Yaw=Clamp(b.Yaw-Point.Dot(n,g.Right)*armB*impulse*.04f,-2.95f,2.95f);
            return closing;
        }
        public static void DriftToRest(Vehicle c,float dt){
            if(c.Velocity.Sq<.013f){c.Stop();return;}
            c.Angle+=c.Yaw*dt;
            c.Yaw*=1-Min(1,4*dt);
            MoveBody(c,dt);
            c.Velocity*=1-Min(1,3.45f*dt);
        }
    }
}
