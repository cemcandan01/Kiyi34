using UnityEngine;
using static Kiyi.Geometry;
using static Kiyi.City;
using static UnityEngine.Mathf;
namespace Kiyi
{
    public sealed partial class HarbourRenderer
    {
        readonly Person guest=new Person(default,-8,1);
        readonly Person boarding=new Person(default,-9,0);
        Vehicle previousRide;
        Point entryFrom;
        float entryEnd=-1;
        Mesh tape;
        static Geometry Cassette(){
            var g=new Geometry();
            g.Box(0,0,0,1.3f,.68f,.124f,Ink,Surface.Matte,true);
            g.Panel(0,.224f,-.066f,1.14f,.38f,Ivory);
            g.Panel(0,.227f,-.069f,1.14f,.095f,Orange);
            for(int j=-1;j<=1;j+=2){
                g.Strut(V(j*.324f,.354f,-.07f),V(j*.324f,.354f,-.086f),.13f,.13f,Ink,12);
                g.Strut(V(j*.324f,.354f,-.087f),V(j*.324f,.354f,-.092f),.071f,.071f,Steel,9);
            }
            Letters.Word(g,"EFE",0,.38f,-.081f,.104f,Ink);
            return g;
        }
        void DrawCast(Session s){
            var ride=s.Ride;
            if(ride!=previousRide){
                entryEnd=-1;
                if(ride!=null&&previousRide==null&&!ride.Special&&!ride.Bike&&(s.Player.Pos-s.Pos).Sq<21){
                    entryFrom=s.Player.Pos;entryEnd=s.Time+.36f;
                }
                previousRide=ride;
            }
            if(ride==null){
                s.Player.Hostile=s.Armed;Human(s.Player,true,s.Page==Panel.Lead?Time.unscaledTime:s.Time);
            }else if(s.Time<entryEnd&&s.Speed<3.5f){
                float t=SmoothStep(0,1,1-(entryEnd-s.Time)/.36f);
                int side=Point.Dot(entryFrom-ride.Pos,ride.Forward.Right)<0?-1:1;
                var end=ride.Pos+ride.Forward.Right*(side*.7f);
                boarding.Pos=entryFrom+(end-entryFrom)*t;
                boarding.Angle=(end-entryFrom).Heading;
                boarding.Walk=t*6.28f;boarding.Motion=1;
                Human(boarding,true,s.Time,false,t*t*.76f);
            }
            if(s.Current==null||s.OnDuty)return;
            var lead=s.NeedPassenger?Session.Leads[6]:s.Pending;
            if(lead==null||(lead.P-s.Pos).Sq>94*94)return;
            float time=s.Page==Panel.Lead?Time.unscaledTime:s.Time;
            var spot=s.InteractionSpot(lead);
            if(lead.Skin<0){
                if(tape==null)tape=kit.Cache("Kaset",Cassette);
                var rot=Quaternion.Euler(0,(s.Pos-spot).Heading*Rad+180,0);
                Draw(tape,Matrix4x4.TRS(World(spot,Height(spot)+1.06f+Sin(time*2)*.063f),rot,Vector3.one*.55f));
                return;
            }
            guest.Pos=spot;guest.Skin=lead.Skin;
            guest.Angle=(s.Pos-guest.Pos).Heading;
            Human(guest,false,time,s.Page==Panel.Lead);
        }
        void Human(Person n,bool active,float time,bool talking=false,float duck=0){
            int i=n.Skin;
            var p=World(n.Pos,Height(n.Pos));
            float dist=(eye-p).sqrMagnitude;
            if(!active&&(dist>(low?56*56:93*93)||!Visible(p,2)))return;
            Draw(contact,Scale(p+V(0,.038f,0),.66f),false);
            float phase=n.Walk;
            float gait=active?n.Motion:n==guest||n.Wait>time||n.Walk==0?0:1;
            float sprint=active?n.Dash:n.Flee>time?1:0;
            float swing=Sin(phase)*gait;
            bool aiming=n.Hostile&&!n.Down;
            var root=At(p,Quaternion.Euler(0,n.Angle*Rad,0));
            if(n.Down||!active&&dist>(low?16*16:32*32)){
                var pose=root*At(V(0,n.Down?.261f:.042f*Abs(swing),0),Quaternion.Euler(n.Down?-90:0,0,0));
                Draw(people[i,0],pose);
                for(int j=-1;j<=1;j+=2){
                    Draw(people[i,2],pose*At(V(j*.108f,.861f,0),Quaternion.Euler(j*swing*31,0,0)));
                    Draw(people[i,1],pose*At(V(j*.253f,1.34f,0),Quaternion.Euler(aiming?-80:-j*swing*24-6,0,j*5)));
                }
                return;
            }
            // Hips move in counterphase to the shoulders. Feet have a contact and a swing interval.
            float breath=Sin(time*2.18f+n.Id)*.008f*(1-gait);
            float hip=.844f-.054f*gait+.029f*gait*Cos(phase*2)+breath-duck;
            float twist=swing*(active?9:6);
            float lean=gait*(active?9:4)+sprint*7+duck*25;
            var pelvis=V(.027f*swing,hip,0);
            var shoulder=Quaternion.Euler(lean,aiming?0:twist,-swing*2.82f);
            var body=root*At(pelvis,shoulder)*Matrix4x4.Translate(V(0,-.854f,0));
            Draw(people[i,0],body);
            for(int j=-1;j<=1;j+=2){
                float forward=j*swing;
                float lift=Max(0,j*Cos(phase))*gait;
                float z=forward*(active?.318f+.036f*sprint:.217f);
                var footPos=n.Pos+Point.Forward(n.Angle)*z+Point.Forward(n.Angle).Right*(j*.112f);
                float rise=Clamp(Height(footPos)-p.y,-.13f,.16f);
                var foot=V(j*.112f,rise+lift*(.142f+.109f*sprint),z);
                var ankle=foot+V(0,.087f,0);
                var start=pelvis+V(j*.107f,0,forward*.033f);
                var axis=ankle-start;
                // Two equal bones, hinge points towards local forward. Keep the sole level at touchdown.
                float flex=Sqrt(Max(.001f,.398f*.398f-axis.sqrMagnitude*.25f));
                var knee=start+axis*.5f+V(0,axis.z,-axis.y).normalized*flex;
                Segment(root,i,4,start,knee,.407f);
                Segment(root,i,5,knee,ankle,.392f);
                Draw(people[i,6],root*At(foot,Quaternion.Euler(-lift*12,0,0)),false);
                var joint=V(j*.246f,1.343f,0);
                float a=aiming?-72:forward*(active?44:29)+9;
                float bend=aiming?21:16+gait*(active?33:12)+sprint*15;
                if(talking&&j==1){a=-12+Sin(time*2.64f)*13;bend=61+Sin(time*3.7f)*24;}
                var upper=body*At(joint,Quaternion.Euler(a,0,j*7));
                var lower=upper*At(V(0,-.254f,0),Quaternion.Euler(-bend,0,0));
                Draw(people[i,7],upper);
                Draw(people[i,8],lower);
                if(aiming&&j==1)Draw(charge,lower*Matrix4x4.Translate(V(0,-.484f,0)),false);
            }
        }
        void Segment(Matrix4x4 root,int skin,int part,Vector3 a,Vector3 b,float rest){
            var length=b-a;
            Draw(people[skin,part],root*Matrix4x4.TRS(a,Quaternion.FromToRotation(Vector3.down,length),V(1,length.magnitude/rest,1)));
        }
    }
}
