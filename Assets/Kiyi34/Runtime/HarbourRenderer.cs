using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using static Kiyi.Geometry;
using static Kiyi.City;
using S=Kiyi.Geometry.Surface;

namespace Kiyi
{
    // Immediate submission to one camera. There are no per-car or per-building GameObjects.
    public sealed partial class HarbourRenderer : IDisposable
    {
        readonly MeshKit kit=new MeshKit();
        readonly Mesh[,] blocks=new Mesh[23,3], cars=new Mesh[13,9], people=new Mesh[7,9];
        readonly Mesh[] lowCars=new Mesh[13], bridges=new Mesh[3], ports=new Mesh[4], signs=new Mesh[6];
        readonly Plane[] planes=new Plane[6];
        readonly Camera camera;
        readonly Light sun;
        readonly Material sky,previousSky;
        readonly int harbour=Shader.PropertyToID("_Harbour"),horizon=Shader.PropertyToID("_Horizon"),sunDir=Shader.PropertyToID("_KiyiSun");
        Mesh sea,border,airport,docks,road,roadLink,cart,stage;
        Mesh wheel,rim,prop,contact,brake,charge,shot,enemy,turn,ring,wake,trail,plume;
        RenderParams near,far;
        Vector3 eye;
        bool low,inStudio;
        float nextLighting;
        readonly int lights=Shader.PropertyToID("_Headlights"),beam=Shader.PropertyToID("_Beam");
        void LightRoad(Session s){
            var v=s.Ride;
            if(v==null||v.Special||s.Night<.025f){Shader.SetGlobalVector(beam,Vector4.zero);return;}
            var f=v.Forward;var nose=v.Pos+f*(v.Info.Length*.47f);
            float reach=v.Bike?16:27;
            for(float i=1;i<reach;i+=1.5f){
                if(!Wall(nose+f*i,.15f))continue;
                reach=i+2;break;
            }
            Shader.SetGlobalVector(lights,new Vector4(nose.x,nose.z,f.x,f.z));
            Shader.SetGlobalVector(beam,new Vector4(Height(nose)+.42f,-Grade(v),reach,s.Night));
        }
        public int Draws {get;private set;}
        public int MeshCount=>kit.Count;
        public int Vertices=>kit.Vertices;
        public float Progress{get;private set;}
        public string Loading{get;private set;}="Boğaz";
        const float Rad=Mathf.Rad2Deg;
        static readonly Quaternion East=Quaternion.Euler(0,180,0);
        static readonly Color DayFog=new Color(.86f,.856f,.818f), NightFog=new Color(.113f,.159f,.283f);
        public static Vector3 World(Point p,float height)=>V(p.x,height,p.z);
        public HarbourRenderer(Camera camera,Light sun){
            this.camera=camera;this.sun=sun;
            previousSky=RenderSettings.skybox;
            var skyShader=Resources.Load<Shader>("KiyiSky");
            if(skyShader!=null&&skyShader.isSupported){
                sky=new Material(skyShader);RenderSettings.skybox=sky;
            }else camera.clearFlags=CameraClearFlags.SolidColor;
            near=new RenderParams(kit.Lit){
                camera=camera,layer=0,shadowCastingMode=ShadowCastingMode.On,receiveShadows=true,
                lightProbeUsage=LightProbeUsage.Off,reflectionProbeUsage=ReflectionProbeUsage.Off,
                motionVectorMode=MotionVectorGenerationMode.ForceNoMotion
            };
            far=near;far.shadowCastingMode=ShadowCastingMode.Off;
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.sun=sun;
            RenderSettings.ambientMode=AmbientMode.Flat;
        }
        public void Configure(bool cheap){
            low=cheap;nextLighting=0;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=cheap?60:120;
            QualitySettings.shadows=cheap?ShadowQuality.Disable:ShadowQuality.All;
            QualitySettings.shadowDistance=78;
            QualitySettings.shadowCascades=2;
            QualitySettings.shadowResolution=ShadowResolution.High;
            QualitySettings.antiAliasing=cheap?0:2;
            camera.allowMSAA=!cheap;
            sun.shadows=cheap?LightShadows.None:LightShadows.Soft;
            sun.shadowStrength=.773f;sun.shadowNormalBias=.32f;sun.shadowBias=.057f;
            sun.shadowNearPlane=.413f;
            camera.farClipPlane=cheap?640:1050;
        }
        public IEnumerator Warm(){
            sea=kit.Cache("Boğaz",StraitScenery.Sea);border=kit.Cache("Ufuk",StraitScenery.Boundary);
            airport=kit.Cache("Pist",StraitScenery.AirportMesh);docks=kit.Cache("Depo",StraitScenery.ContainersMesh);
            road=kit.Cache("Rıhtım",()=>StraitScenery.Quay(false));roadLink=kit.Cache("Geçiş",()=>StraitScenery.Quay(true));
            cart=kit.Cache("Büfe",StraitScenery.FoodCart);
            for(int i=0;i<3;i++)bridges[i]=kit.Cache("Köprü"+i,()=>StraitScenery.BridgeSpan(i==0?Gold:i==1?Red:Blue));
            for(int i=0;i<4;i++)ports[i]=kit.Cache("İskele"+i,()=>StraitScenery.Port(i));
            Progress=.11f;yield return null;
            Loading="Mahalleler";
            for(int i=0;i<23;i++){
                for(int j=0;j<3;j++)blocks[i,j]=kit.Cache("Ada"+i+"/"+j,()=>Quarter.Build(i,j));
                Progress=.11f+.63f*(i+1)/23;yield return null;
            }
            Loading="Garaj";
            for(int i=0;i<13;i++){
                Body((Model)i,0);
                if(i<9)lowCars[i]=kit.Cache("Uzak/"+i,()=>Coachwork.Car((Model)i,Spec.All[i].Paint,true,true));
                Progress=.74f+.17f*(i+1)/13;
                if(i%4==3)yield return null;
            }
            wheel=kit.Cache("Jant",()=>Coachwork.Wheel());rim=kit.Cache("Motor",()=>Coachwork.Wheel(true));
            prop=kit.Cache("Pervane",Coachwork.Propeller);
            for(int i=0;i<7;i++)for(int j=0;j<9;j++)
                people[i,j]=kit.Cache("İnsan"+i+"/"+j,()=>People.Make(i,(People.Part)j));
            contact=kit.Cache("İz",()=>{var g=new Geometry();g.Ellipse(0,0,0,.57f,.556f,0x252632);return g;});
            brake=kit.Cache("Fren",()=>{var g=new Geometry();g.Panel(0,0,-.02f,.487f,.066f,0xff392a,S.Lamp);return g;});
            charge=kit.Cache("Işık",()=>{var g=new Geometry();g.Tube(0,0,0,.077f,.14f,Mint,7,.04f,S.Lamp);return g;});
            shot=kit.Cache("Atım",()=>Bolt(Mint));enemy=kit.Cache("Darbe",()=>Bolt(Orange));
            turn=kit.Cache("Yön",()=>{var g=new Geometry();
                for(int j=-1;j<=1;j+=2)g.Quad(V(j*.886f,0,-.37f),V(j*.886f,0,-.004f),V(0,0,.567f),V(0,0,.181f),Mint,S.Lamp);return g;});
            ring=kit.Cache("Halka",()=>{var g=new Geometry();
                for(int i=0;i<36;i++){
                    float a=i*.174533f,b=(i+1)*.174533f;
                    g.Strut(V(Mathf.Sin(a),Mathf.Cos(a),0),V(Mathf.Sin(b),Mathf.Cos(b),0),.024f,.024f,i%6==0?White:Gold,5,S.Lamp);
                }return g;});
            wake=kit.Cache("Köpük",()=>{var g=new Geometry();
                for(int j=-1;j<=1;j+=2)g.Tri(V(j*.306f,0,.36f),V(j*1.033f,0,-1),V(j*.693f,0,-.623f),0x9ecfd0,S.Wake);
                return g;});
            trail=kit.Cache("Lastik",()=>{var g=new Geometry();g.Floor(0,0,0,.179f,1,0x303040,S.Shade);return g;});
            plume=kit.Cache("İvme",()=>{var g=new Geometry();g.Strut(V(0,0,0),V(0,0,-.626f),.068f,.008f,0x6acaff,7,S.Lamp);return g;});
            for(int i=0;i<signs.Length;i++)signs[i]=kit.Cache("İşaret"+i,()=>Sign(i));
            stage=kit.Cache("Podyum",Stage);
            Progress=1;
        }
        const int White=0xefffff;
        static Geometry Bolt(int col){
            var g=new Geometry();g.Box(0,-.047f,0,.094f,.094f,1.24f,col,S.Lamp,true);return g;
        }
        static Geometry Sign(int i){
            var g=new Geometry();
            int color=i==0?Gold:i==1?Mint:i==2?Red:i==3?Blue:i==4?Orange:White;
            for(int j=0;j<16;j++){
                float a=j*.3926991f,b=a+.325f;
                var p=V(Mathf.Sin(a),0,Mathf.Cos(a));var q=V(Mathf.Sin(b),0,Mathf.Cos(b));
                g.Quad(p*.923f,q*.923f,q,p,color,S.Lamp);
            }
            return g;
        }
        Mesh Body(Model model,int paint){
            int i=(int)model;
            if(cars[i,paint]==null)MakeBody(model,paint);
            return cars[i,paint];
        }
        void MakeBody(Model m,int paint){
            int color=paint==0?Spec.All[(int)m].Paint:Spec.Colors[paint];
            cars[(int)m,paint]=kit.Cache("Araç"+m+":"+paint,()=>Coachwork.Body(m,color));
        }
        void Atmosphere(Session s,float t){
            float n=s.Night,w=s.Wet;
            float angle=s.Save.clock*.006544985f;
            float dusk=1-Mathf.Abs(n*2-1);
            Shader.SetGlobalVector(harbour,new Vector4(n,w,t,low?.02f:1));
            if(Time.unscaledTime<nextLighting)return;
            nextLighting=Time.unscaledTime+.099f;
            var fog=Color.Lerp(DayFog,NightFog,n);
            fog=Color.Lerp(fog,new Color(.96f,.498f,.309f),dusk*.66f);
            fog=Color.Lerp(fog,new Color(.51f,.607f,.68f)*(1-.61f*n),w*.56f);
            float reach=(low?460:830)*(1-w*.36f);
            RenderSettings.fogColor=fog;
            RenderSettings.fogStartDistance=reach*.18f;
            RenderSettings.fogEndDistance=reach;
            camera.backgroundColor=fog;
            var dir=V(.67f*Mathf.Cos(angle)+.183f,.31f+.53f*(1-dusk),.643f+.21f*Mathf.Sin(angle)).normalized;
            sun.transform.rotation=Quaternion.LookRotation(-dir);
            sun.color=Color.Lerp(new Color(1,.912f,.791f),new Color(.53f,.686f,1),n);
            sun.intensity=(.715f-.416f*n)*(1-w*.436f);
            RenderSettings.ambientLight=fog*.754f;
            Shader.SetGlobalVector(sunDir,dir);
            Shader.SetGlobalColor(horizon,fog);
        }
        bool Visible(Vector3 p,float r){
            for(int j=0;j<6;j++)if(planes[j].GetDistanceToPoint(p)<-r)return false;
            return true;
        }
        void Draw(Mesh mesh,Matrix4x4 matrix,bool shadows=true){
            if(shadows&&!low)Graphics.RenderMesh(near,mesh,0,matrix);else Graphics.RenderMesh(far,mesh,0,matrix);
            Draws++;
        }
        static Matrix4x4 At(Vector3 pos,Quaternion rotation)=>Matrix4x4.TRS(pos,rotation,Vector3.one);
        static Matrix4x4 Scale(Vector3 pos,float scale)=>Matrix4x4.TRS(pos,Quaternion.identity,Vector3.one*scale);
        void Place(Mesh mesh,Vector3 pos,bool shadow=true)=>Draw(mesh,Matrix4x4.Translate(pos),shadow);
        void Cityscape(){
            Place(sea,Vector3.zero,false);Place(border,Vector3.zero,false);
            if(Visible(V(900,32,1200),434))Place(airport,Vector3.zero);
            if(Visible(V(-750,15,-1050),286))Place(docks,Vector3.zero);
            for(int k=0;k<3;k++)if(Visible(V(250,36,Bridges[k]),261))Place(bridges[k],V(0,0,Bridges[k]));
            float reach=RenderSettings.fogEndDistance+121;
            int te=low?86:133,tm=low?181:288;
            for(int z=South+50;z<North;z+=100){
                if(Mathf.Abs(eye.z-z)>reach)continue;
                for(int x=West+50;x<City.East;x+=100){
                    if(x>0&&x<500||x>600&&z>900||x< -600&&z< -900)continue;
                    var p=V(x,0,z);var d=(eye-p).sqrMagnitude;
                    if(d>reach*reach)continue;
                    int variant=Quarter.Variant(x,z);
                    if(d>140*140&&!Visible(p+Vector3.up*31,94))continue;
                    int lod=d<te*te?0:d<tm*tm?1:2;
                    Place(blocks[variant,lod],p,lod==0);
                }
            }
            for(int z=South;z<=North;z+=100){
                var mesh=z==Bridge(z)?roadLink:road;
                for(int j=0;j<2;j++){
                    var v=V(500*j,0,z);
                    if((v-eye).sqrMagnitude<reach*reach&&Visible(v,59))Draw(mesh,At(v,j==0?Quaternion.identity:East));
                }
            }
            for(int j=0;j<4;j++){
                var p=Sites[9+j].P;
                var q=V(p.x<250?0:500,0,p.z);
                if(Visible(q,39))Draw(ports[j],At(q,p.x<250?Quaternion.identity:East));
            }
            Draw(cart,At(V(15,.005f,77),Quaternion.Euler(0,90,0)));
        }

        static float Grade(Vehicle c){
            if(c.Special)return 0;
            float a=Height(c.Pos+c.Forward*c.HalfAxle),b=Height(c.Pos-c.Forward*c.HalfAxle);
            return -Mathf.Atan2(a-b,2*c.HalfAxle);
        }
        void Car(Session s,Vehicle c,float extra,float time){
            bool mine=c==s.Ride;
            var delta=c.Pos-new Point(eye.x,eye.z);
            float d=delta.Sq;
            if(!mine&&!c.Special&&d>(low?125*125:236*236))return;
            float y=c==s.Aircraft?c.Altitude:c.Special?-.68f:Height(c.Pos);
            var pos=World(c.Pos,y);
            if(!mine&&!Visible(pos,c.Special?21:5))return;
            if(c==s.Ride||c.Role==Role.Traffic||c.Role==Role.Police)pos+=World(c.Velocity,0)*extra;
            var heading=Quaternion.Euler(0,c.Angle*Rad,0);
            float grade=Grade(c);
            bool close=mine||c.Special||c.Bike||d<(low?24*24:44*44);
            float bank=0;
            if(close&&!c.Special){
                var center=new Point(pos.x,pos.z);
                var f=c.Forward;var side=f.Right;
                var wheel=Coachwork.Axle(c.Model,0);float x=Mathf.Abs(wheel.x),z=Mathf.Abs(wheel.z);
                float fl=Height(center+f*z-side*x),fr=Height(center+f*z+side*x);
                float rl=Height(center-f*z-side*x),rr=Height(center-f*z+side*x);
                pos.y=(fl+fr+rl+rr)*.25f;
                grade=-Mathf.Atan2(fl+fr-rl-rr,4*z);
                bank=Mathf.Atan2(fr+rr-fl-rl,Mathf.Max(.01f,4*x));
            }
            var basePose=At(pos,heading*Quaternion.Euler(grade*Rad,0,bank*Rad));
            if(!c.Special){
                var stretch=V(c.Info.Width*.97f,1,c.Info.Length*.894f);
                Draw(contact,basePose*Matrix4x4.TRS(V(0,.04f,0),Quaternion.identity,stretch),false);
            }
            if(!close){
                Draw(lowCars[(int)c.Model],basePose,d<80*80);return;
            }
            if(c.Special&&c!=s.Aircraft)pos.y+=.084f*Mathf.Sin(time*2.019f+c.Pos.z*.08f);
            if(!c.Special)pos.y+=Mathf.Clamp(c.Lift*.23f,-.032f,.041f);
            float pitch=c.Special?c.Pitch:grade+(mine?Mathf.Clamp((c.Pitch-grade)*.66f,-.027f,.036f):0);
            var rot=heading*Quaternion.Euler(pitch*Rad,0,(bank+c.Roll)*Rad);
            var body=At(pos,rot);
            Draw(Body(c.Model,c.Record?.paint??0),body);
            if(c.Special){
                if(c==s.Aircraft){
                    Draw(prop,body*At(V(0,1.48f,4.561f),Quaternion.Euler(0,0,mine?time*1277:0)));
                }else if(mine) {
                    if(s.Speed>1)Draw(wake,At(World(c.Pos,-1.019f),heading)*Matrix4x4.Scale(V(c.Info.Width*1.43f,1,c.Info.Length*.66f+s.Speed*.526f)),false);
                    if(c!=s.Ship)Draw(people[0,0],body*Matrix4x4.Translate(V(-.441f,.219f,-.473f)));
                }
                return;
            }
            float radius=Coachwork.Radius(c.Model);
            for(int i=0;i<(c.Bike?2:4);i++){
                bool front=c.Bike?i==1:i>=2;
                var at=Coachwork.Axle(c.Model,i);
                var wheelRotation=Quaternion.Euler(0,front?c.Steering*26:0,0)*Quaternion.Euler(c.WheelAngle*Rad,0,0);
                var hub=World(new Point(pos.x,pos.z),0)+heading*at;
                hub.y=Height(new Point(hub.x,hub.z))+radius;
                var axis=heading*Quaternion.Euler(0,0,(bank+(c.Bike?c.Roll:0))*Rad);
                Draw(c.Bike?rim:wheel,Matrix4x4.TRS(hub,axis*wheelRotation,Vector3.one*radius),false);
            }
            if(c.Bike&&mine)Draw(people[0,3],body*At(Vector3.zero,Quaternion.Euler(Mathf.Clamp(c.Speed*.13f,-2,5),0,-c.Steering*4)));
            if(c.Brake&&!c.Bike){
                var lightY=Coachwork.BrakeY(c.Model);
                for(int side=-1;side<=1;side+=2)Draw(brake,body*Matrix4x4.Translate(V(side*c.Info.Width*.303f,lightY,-c.Info.Length*.5f-.041f)),false);
            }
            if(c.Boosting){
                for(int j=-1;j<=1;j+=2)Draw(plume,body*Matrix4x4.Translate(V(j*c.Info.Width*.294f,.205f,-c.Info.Length*.5f)),false);
            }
        }
        void Navigation(Session s){
            for(int j=0;j<Sites.Length;j++){
                var site=Sites[j];
                var anchor=World(site.P,Height(site.P)+.066f);
                if((anchor-eye).sqrMagnitude>92*92||!Visible(anchor,4))continue;
                int kind=site.Kind==SiteType.Shop?2:site.Kind==SiteType.Ferry?3:j==2?4:j>=15?5:1;
                Draw(signs[kind],Scale(anchor,site.Building?2.44f:1.83f),false);
            }
            for(int i=0;i<Session.Shelf.Length;i++){
                if(s.Collected(i))continue;
                var item=Session.Shelf[i];
                var p=World(item.P,Height(item.P)+.055f);
                if((eye-p).sqrMagnitude>65*65||!Visible(p,3))continue;
                Draw(signs[0],Scale(p,1.17f),false);
                p.y+=1.16f+.158f*Mathf.Sin(s.Time*1.74f+i);
                Draw(lowCars[(int)item.Car],Matrix4x4.TRS(p,Quaternion.Euler(0,s.Time*55,0),Vector3.one*.271f));
            }
            if(!s.Target.HasValue)return;
            var goal=s.Target.Value;
            if(s.Task==Job.Flight){
                var previous=s.GateIndex==0?Sites[13].P:Races[2][s.GateIndex-1];
                Draw(ring,Matrix4x4.TRS(World(goal,s.RingHeight),Quaternion.Euler(0,(goal-previous).Heading*Rad,0),Vector3.one*27),false);return;
            }
            if(s.AtSea)return;
            var v=World(goal,Height(goal)+.094f);
            var radius=s.Race?7.78f:2.64f;
            Draw(signs[0],Scale(v,radius),false);
            if(s.Race){
                var next=goal-(s.GateIndex==0?s.Pos:Races[s.RaceId][s.GateIndex-1]);
                Draw(ring,Matrix4x4.TRS(v,Quaternion.Euler(0,next.Heading*Rad,0),Vector3.one*radius),false);
            }
            var from=s.Pos;
            int arrows=0;
            for(int k=0;k<s.Route.Count&&arrows<10;k++){
                var to=s.Route[k];var seg=to-from;var f=seg.Unit;
                float len=seg.Length;
                if((from-s.Pos).Sq>115*115)break;
                var rot=Quaternion.Euler(0,seg.Heading*Rad,0);
                for(float m=6;m<len-2&&arrows<10;m+=12){
                    var here=from+f*m;
                    float incline=Height(here+f*.68f)-Height(here-f*.68f);
                    if(!Wall(here))Draw(turn,At(World(here,Height(here)+.088f),rot*Quaternion.Euler(-Mathf.Atan2(incline,1.36f)*Rad,0,0)),false);
                    arrows++;
                }
                from=to;
            }
        }
        readonly Matrix4x4[] rubber=new Matrix4x4[64];
        readonly float[] until=new float[64];
        int next;
        Point last;
        void TireMarks(Session s){
            var v=s.Ride;
            if(v!=null&&!v.Special&&!v.Bike&&Mathf.Abs(v.Slip)>3.3f){
                var delta=s.Pos-last;
                var len=delta.Length;
                if(len>.47f){
                    if(len<3){
                        for(int j=-1;j<=1;j+=2){
                            var spot=last+delta*.5f-v.Forward*v.HalfAxle+v.Forward.Right*(j*.88f);
                            rubber[next]=Matrix4x4.TRS(World(spot,Height(spot)+.028f),Quaternion.Euler(0,delta.Heading*Rad,0),V(1,1,len+.08f));
                            until[next]=s.Time+7;next=(next+1)%64;
                        }
                    }
                    last=s.Pos;
                }
            }else last=s.Pos;
            for(int i=0;i<64;i++)if(until[i]>s.Time)Draw(trail,rubber[i],false);
        }
        public void Render(Session s,float extra,float time,bool title){
            if(inStudio){
                camera.clearFlags=sky!=null?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;
                RenderSettings.fog=true;nextLighting=0;inStudio=false;
            }
            Draws=0;eye=camera.transform.position;
            Atmosphere(s,time);LightRoad(s);
            GeometryUtility.CalculateFrustumPlanes(camera,planes);
            Cityscape();
            foreach(var c in s.Vehicles)Car(s,c,extra,time);
            foreach(var n in s.Walkers)Human(n,false,s.Time);
            foreach(var n in s.Rivals)Human(n,false,s.Time);
            DrawCast(s);
            foreach(var pulse in s.Shots)Draw(pulse.Friendly?shot:enemy,At(World(pulse.Pos,pulse.Y),Quaternion.Euler(0,pulse.Direction.Heading*Rad,0)),false);
            if(!title){Navigation(s);TireMarks(s);}
        }
        public void Showroom(Session s,int index,int paint,float angle,float guiScale){
            Draws=0;inStudio=true;Shader.SetGlobalVector(beam,Vector4.zero);
            var direction=Quaternion.Euler(13,0,0);
            float depth=8.87f,span=6.65f*Screen.height/(guiScale*810);
            var spec=Spec.All[index];
            var focus=V(-1.69f,spec.Height*.5f-.63f,0);
            camera.transform.SetPositionAndRotation(focus-direction*Vector3.forward*depth,direction);
            camera.fieldOfView=2*Mathf.Atan2(span*.5f,depth)*Mathf.Rad2Deg;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.071f,.127f,.176f);
            RenderSettings.fog=false;
            Shader.SetGlobalVector(harbour,new Vector4(.03f,0,Time.unscaledTime,1));
            Shader.SetGlobalColor(horizon,DayFog);
            sun.intensity=.915f;sun.color=new Color(1,.924f,.861f);
            sun.transform.rotation=Quaternion.Euler(39,-31,0);
            var model=(Model)index;
            var body=At(Vector3.zero,Quaternion.Euler(0,angle,0));
            Place(stage,Vector3.zero,false);
            Draw(contact,body*Matrix4x4.Scale(V(spec.Width*1.051f,1,spec.Length*.99f)),false);
            Draw(Body(model,paint),body);
            for(int k=0;k<4;k++){
                Draw(wheel,body*Matrix4x4.TRS(Coachwork.Axle(model,k),Quaternion.identity,Vector3.one*Coachwork.Radius(model)));
            }
        }
        static Geometry Stage(){
            var g=new Geometry();
            g.Tube(0,-.28f,0,3.283f,.148f,Ink,64);
            g.Tube(0,-.133f,0,3.286f,.044f,Mint,64,-1,S.Lamp);
            g.Tube(0,-.089f,0,3.286f,.079f,0x394354,64);
            g.Floor(0,-.286f,0,40,34,0x162536);
            for(int j=-4;j<=4;j++)g.Box(j*2.67f,-.26f,7,.065f,8,.064f,j%2==0?0x3c6768:0x344356,S.Lamp);
            return g;
        }
        public void Dispose(){
            kit.Dispose();RenderSettings.skybox=previousSky;
            if(sky!=null)UnityEngine.Object.Destroy(sky);
        }
    }
}
