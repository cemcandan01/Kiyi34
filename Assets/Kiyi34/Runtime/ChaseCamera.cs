using UnityEngine;
using static Kiyi.Geometry;
using static Kiyi.City;
using static Kiyi.HarbourRenderer;
namespace Kiyi
{
    public sealed class ChaseCamera
    {
        readonly Camera cam;
        float pitch=12,manualUntil,distance,zoom=1,lerpHeight;
        int mode;
        Vehicle previous;
        bool snap=true;
        public bool Locked {get;private set;}
        public float Heading {get;private set;}
        public ChaseCamera(Camera camera){cam=camera;}
        public void Reset(Session s){
            Heading=s.Ride?.Angle??s.Player.Angle;
            pitch=12;zoom=1;snap=true;
        }
        public void Unlock(){
            Locked=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        }
        public void InputStep(Session s,float dt){
            if(previous!=s.Ride){Reset(s);previous=s.Ride;}
            if(Input.GetKeyDown(KeyCode.Z)){
                Locked=!Locked;
                Cursor.lockState=Locked?CursorLockMode.Locked:CursorLockMode.None;
                Cursor.visible=!Locked;
            }
            if(Input.GetKeyDown(KeyCode.P))Reset(s);
            if(Input.GetKeyDown(KeyCode.C)){
                mode=(mode+1)%3;zoom=1;
                s.Notify(mode==0?"Takip kamerası":mode==1?"Yakın kamera":"Geniş kamera",1.1f);
            }
            bool held=Locked||Input.GetMouseButton(1);
            float x=held?Input.GetAxisRaw("Mouse X")*.035f:0;
            float y=held?Input.GetAxisRaw("Mouse Y")*2:0;
            if(Input.GetKey(KeyCode.LeftArrow))x-=2.24f*dt;
            if(Input.GetKey(KeyCode.RightArrow))x+=2.24f*dt;
            if(Input.GetKey(KeyCode.UpArrow))y+=66*dt;
            if(Input.GetKey(KeyCode.DownArrow))y-=66*dt;
            if(x!=0||y!=0||held)manualUntil=s.Time+1.78f;
            Heading=Wrap(Heading+x);
            pitch=Mathf.Clamp(pitch-y,-16,68);
            zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.087f,.5f,1.8f);
            if(s.Ride!=null&&s.Save.autoCamera&&s.Time>manualUntil&&s.Speed>1.2f){
                float ease=1-Mathf.Exp(-dt*(s.AtSea?3.5f:5.9f));
                Heading=Wrap(Heading+Wrap(s.Ride.Angle-Heading)*ease);
                pitch=Mathf.Lerp(pitch,s.Ride==s.Aircraft?9:12,ease*.61f);
            }
            s.CameraYaw=Heading;
        }
        static bool Blocked(Vector3 p,bool sailing){
            var flat=new Point(p.x,p.z);
            if(sailing){
                if(Strait(flat.x))return Mathf.Abs(flat.z-Bridge(flat.z))<10.45f&&p.y>Deck(flat.x)-1.28f;
                return Wall(flat,.31f);
            }
            if(Strait(flat.x))return false;
            if(Wall(flat,.315f))return true;
            if(p.y>5.32f&&ShopAt(Centre(flat.x),Centre(flat.z))>=0&&Mathf.Abs(flat.x-Centre(flat.x))<5&&flat.z>Centre(flat.z)-38)return true;
            return false;
        }
        public void Title(float t){
            // Low orbit above the western promenade, looking across the suspension bridge.
            var p=V(20.4f+Mathf.Sin(t*.113f)*2.31f,10f+Mathf.Cos(t*.093f)*.9f,-96+Mathf.Cos(t*.101f)*3);
            cam.transform.SetPositionAndRotation(p,Quaternion.Euler(4.58f,15.47f+Mathf.Sin(t*.113f)*1.14f,0));
            cam.fieldOfView=55.44f;snap=true;
        }
        int sequenceId=-1;
        Session inShot;
        Point shot;
        float cutAt;
        static bool ClearShot(Session s,Point centre,Point eye){
            if(!Clear(centre,eye,.48f))return false;
            var d=eye-centre;
            foreach(var vehicle in s.Vehicles){
                var v=vehicle.Pos-centre;
                if(v.Sq>56||vehicle.Special||vehicle.Bike)continue;
                var offset=v-d*Mathf.Clamp01(Point.Dot(v,d)/d.Sq);
                if(Mathf.Abs(Point.Dot(offset,vehicle.Forward))<vehicle.Info.Length*.52f&&
                   Mathf.Abs(Point.Dot(offset,vehicle.Forward.Right))<vehicle.Info.Width*.57f)return false;
            }
            return true;
        }
        public void Sequence(Session s,float seconds){
            snap=true;
            Vector3 eye,look;float fov=48;
            if(s.Page==Panel.Lead&&s.Pending!=null){
                var pos=s.InteractionSpot(s.Pending);
                var pair=pos-s.Pos;var centre=s.Pos+pair*.5f;
                var side=pair.Sq<.2f?new Point(0,1):pair.Unit.Right;
                if(inShot!=s||sequenceId!=s.Revision){
                    inShot=s;sequenceId=s.Revision;cutAt=Time.unscaledTime;
                    shot=centre+side*4.2f;
                    for(int j=0;j<6;j++){
                        var test=centre+side*(j%2==0?4.2f:-4.2f)+pair.Unit*(j<2?0:j<4?-1.65f:1.65f);
                        if(ClearShot(s,centre,test)){shot=test;break;}
                        if(Clear(centre,test,.48f))shot=test;
                    }
                    if(!Clear(centre,shot,.48f))shot=centre+side*1.1f;
                }
                float dolly=1-Mathf.Exp(-(Time.unscaledTime-cutAt)*.51f);
                var candidate=centre+(shot-centre)*(1-.085f*dolly);
                eye=World(candidate,Height(centre)+1.87f-.13f*dolly);
                look=World(centre,Height(centre)+.786f);
                fov=Mathf.Lerp(49,56,Mathf.Clamp01((pair.Length-1.4f)*.4f));
            }else if(seconds<5){
                eye=V(18+seconds*.87f,10.7f-seconds*.77f,-98+seconds*1.79f);
                look=V(48,5,12);
            }else if(seconds<10){
                eye=V(-43-(seconds-5)*1.62f,3.52f-(seconds-5)*.21f,-7.55f);
                look=V(-50,3.65f,12);
            }else{
                var target=s.Target??new Point(6.7f,95);
                eye=World(target+new Point(-5.62f+.45f*(seconds-10),-6.41f),1.68f);
                look=World(target,.985f);
            }
            cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(look-eye));cam.fieldOfView=fov;
        }
        public void Drive(Session s,float dt,float extra){
            var ride=s.Ride;
            bool plane=ride==s.Aircraft,ship=ride==s.Ship,boat=ride!=null&&ride.Model==Model.Launch;
            bool back=Input.GetKey(KeyCode.Q)&&s.Page==Panel.Playing;
            float yaw=Heading*Mathf.Rad2Deg+(back?180:0);
            float tilt=pitch;
            float height=ship?6.7f:plane?2.33f:boat?1.7f:ride==null?(s.Armed?1.378f:1.29f):ride.Info.Height*.794f;
            float baseLength=ship?36:plane?17.33f:boat?10:ride==null?(s.Armed?2.85f:4.91f):ride.Bike?5.75f:7.21f;
            float desired=baseLength*zoom*(mode==1?.79f:mode==2?1.433f:1);
            if(s.Armed)tilt=Mathf.Clamp(pitch-8,-12,41);
            if(ride!=null&&!ride.Special)tilt+=Mathf.Clamp(ride.Pitch*30,-3.6f,4.2f);
            float floor=s.Floor;
            if(snap||Mathf.Abs(lerpHeight-floor)>1.05f)lerpHeight=floor;
            else lerpHeight=Mathf.Lerp(lerpHeight,floor,1-Mathf.Exp(-dt*(plane?27:17)));
            var aim=World(s.Pos,lerpHeight+height);
            if(ride!=null)aim+=World(ride.Velocity,0)*extra;
            var rot=Quaternion.Euler(tilt,yaw,0);
            if(s.Armed){
                var offset=rot*V(.615f,0,0);
                if(!Blocked(aim+offset,false))aim+=offset;
            }
            var dir=rot*Vector3.back;
            float limit=desired;
            if(!plane){
                for(float d=.28f;d<desired;d+=.217f){
                    if(!Blocked(aim+dir*d,ship||boat))continue;
                    limit=Mathf.Max(.29f,d-.31f);break;
                }
            }
            // Preserve a readable view at a wall. Raise the camera along a clear line
            // above the roof rather than placing the near plane inside the cabin.
            float clearance=ride==null?.94f:ride.Bike?1.62f:2.87f;
            if(!plane&&!ship&&!boat&&limit<clearance){
                for(float up=Mathf.Max(32,tilt+10);up<=87;up+=9){
                    var alt=Quaternion.Euler(up,yaw,0);
                    var ray=alt*Vector3.back;
                    float d=0;
                    for(;d<desired;d+=.19f)if(Blocked(aim+ray*d,false))break;
                    float free=Mathf.Min(desired,d-.25f);
                    if(free<=limit)continue;
                    dir=ray;rot=alt;limit=free;
                    if(free>=clearance+.6f)break;
                }
            }
            if(snap||limit<distance)distance=limit;
            else distance=Mathf.Lerp(distance,limit,1-Mathf.Exp(-dt*8));
            if(!plane&&!boat&&!ship&&limit>=clearance)distance=Mathf.Max(clearance,distance);
            var pos=aim+dir*distance;
            var fp=new Point(pos.x,pos.z);
            float ground=boat||ship?-.881f:plane?0:Height(fp);
            if(pos.y<ground+.379f){
                pos.y=ground+.379f;rot=Quaternion.LookRotation(aim-pos);
            }
            if(s.Shake>.001f)pos+=V(Mathf.Sin(s.Time*137)*s.Shake,Mathf.Sin(s.Time*93)*s.Shake,0)*.427f;
            cam.transform.SetPositionAndRotation(pos,rot);
            float fov=s.Armed?52:ride==null?64:61+Mathf.Min(12,s.Speed*.189f)+(ride.Boosting?4:0);
            cam.fieldOfView=snap?fov:Mathf.Lerp(cam.fieldOfView,fov,1-Mathf.Exp(-dt*6));
            snap=false;
        }
    }
}
