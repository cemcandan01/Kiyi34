using UnityEngine;
using static Kiyi.Geometry;
using static System.Math;
using S=Kiyi.Geometry.Surface;

namespace Kiyi
{
    public static class Coachwork
    {
        const float HalfPi=1.5707963f;
        // Profiles are expressed from tail to nose in fractions of the half-length.
        readonly struct Style
        {
            public readonly float Back,RearPillar,FrontPillar,Screen,Belt,Nose,Tail,Wheel,Track;
            public Style(float a,float b,float c,float d,float belt,float nose,float tail,float radius,float track){
                Back=a;RearPillar=b;FrontPillar=c;Screen=d;Belt=belt;Nose=nose;Tail=tail;Wheel=radius;Track=track;
            }
        }
        static readonly Style[] Profiles={
            new Style(-.68f,-.38f,.18f,.48f,.84f,.68f,.79f,.337f,.618f),
            new Style(-.88f,-.67f,.23f,.51f,.85f,.78f,.82f,.321f,.619f),
            new Style(-.65f,-.39f,.20f,.55f,.91f,.73f,.9f,.353f,.64f),
            new Style(-.70f,-.41f,.17f,.56f,.89f,.68f,.87f,.362f,.634f),
            new Style(-.94f,-.68f,.25f,.61f,.86f,.66f,.91f,.356f,.67f),
            new Style(-.94f,-.82f,.26f,.56f,1.14f,.99f,1.1f,.42f,.675f),
            new Style(-.69f,-.22f,.18f,.57f,.85f,.61f,.84f,.37f,.632f),
            new Style(-.86f,-.29f,.21f,.68f,.74f,.46f,.73f,.362f,.64f),
            new Style(-.77f,-.24f,.15f,.7f,.68f,.39f,.68f,.346f,.665f)
        };
        public static Vector3 Axle(Model m,int i){
            int side=(i&1)==0?-1:1;
            if(m==Model.Courier)return V(0,.287f,(i==0?-.695f:.69f));
            var s=Spec.All[(int)m];var f=Profiles[(int)m];
            return V(side*(s.Width*.5f-.082f),f.Wheel,(i<2?-1:1)*s.Length*.5f*f.Track);
        }
        public static float BrakeY(Model m)=>Profiles[(int)m].Tail-.164f;
        public static float Radius(Model m)=>m==Model.Courier?.287f:Profiles[(int)m].Wheel;
        public static Geometry Wheel(bool slim=false,bool simple=false){
            var g=new Geometry();int sides=simple?8:slim?16:20;
            float w=slim?.244f:.36f;
            g.Strut(V(-w,0,0),V(w,0,0),1,1,Tire,sides,S.Rubber);
            for(int side=-1;side<=1;side+=2){
                var offset=V(side,0,0);
                g.Strut(offset*(w-.08f),offset*(w+.015f),.985f,.93f,0x20212a,sides,S.Rubber);
                g.Strut(offset*(w+.015f),offset*(w+.04f),.718f,.676f,0xb8c6d0,sides,S.Metal);
                if(simple)continue;
                g.Strut(offset*(w+.043f),offset*(w+.05f),.604f,.594f,0x262738,16);
                g.Strut(offset*(w+.052f),offset*(w+.061f),.43f,.42f,Steel,14,S.Metal);
                for(int j=0;j<6;j++){
                    float a=j*1.0472f;
                    int start=g.Count;
                    g.Box(side*(w+.076f),.108f,0,.025f,.523f,.118f,0xc2cfdd,S.Metal);
                    g.Pitch(start,a,Vector3.zero);
                }
                g.Strut(offset*(w+.08f),offset*(w+.125f),.19f,.157f,Ink,10,S.Metal);
                g.Strut(offset*(w+.128f),offset*(w+.15f),.08f,.06f,Gold,8,S.Metal);
            }
            return g;
        }
        // Six sided panels with shoulder bevels. Interior faces are intentionally omitted.
        static void Belt(Geometry g,float z1,float z2,float x1,float x2,float h1,float h2,int c,float bottom){
            float k1=x1*.876f,k2=x2*.876f;
            for(int s=-1;s<=1;s+=2){
                var a=V(s*x1,h1-.115f,z1);var b=V(s*x2,h2-.115f,z2);
                var u=V(s*x1*.983f,bottom,z1);var v=V(s*x2*.983f,bottom,z2);
                g.Quad(a,b,V(s*k2,h2,z2),V(s*k1,h1,z1),c,S.Paint);
                g.Quad(u,v,b,a,c,S.Paint);
                g.Quad(u,v,V(s*k2,bottom-.061f,z2),V(s*k1,bottom-.061f,z1),Ink);
            }
            g.Quad(V(-k1,h1,z1),V(k1,h1,z1),V(k2,h2,z2),V(-k2,h2,z2),c,S.Paint);
        }
        static void Cabin(Geometry g,Style f,float w,float l,float h,int c,bool simple){
            float a=f.Back*l,b=f.RearPillar*l,d=f.FrontPillar*l,e=f.Screen*l;
            float s=f.Belt,v=w*.854f,u=w*.709f,k=h-.035f;
            g.Quad(V(-v,s,a),V(v,s,a),V(u,k,b),V(-u,k,b),Glass,S.Glass);
            g.Quad(V(-u,k,d),V(u,k,d),V(v,s,e),V(-v,s,e),Glass,S.Glass);
            for(int j=-1;j<=1;j+=2){
                g.Quad(V(j*v,s,a),V(j*u,k,b),V(j*u,k,d),V(j*v,s,e),Glass,S.Glass);
                g.Quad(V(j*v,s,a-.015f),V(j*u,k,b-.01f),V(j*(u+.014f),k,b+.11f),V(j*(v+.02f),s,a+.29f),c,S.Paint);
                g.Quad(V(j*(u+.01f),k,d-.061f),V(j*(v+.012f),s,e-.061f),V(j*v,s,e+.014f),V(j*u,k,d+.012f),c,S.Paint);
                if(simple)continue;
                float post=b*.55f+d*.45f;
                g.Strut(V(j*v,s,post),V(j*u,k,post-.038f),.056f,.048f,Tire,5);
                g.Strut(V(j*v,s,a),V(j*v,s,e),.027f,.024f,0xbfc5c9,5,S.Metal);
                g.Strut(V(j*v,s+.053f,e-.148f),V(j*w,s+.086f,e-.137f),.04f,.034f,Ink,5);
                g.Box(j*w,s+.073f,e-.128f,.23f,.1f,.116f,c,S.Paint,true);
                g.Panel(j*w,s+.086f,e-.187f,.18f,.064f,Steel,S.Glass);
            }
            g.Box(0,k-.012f,(b+d)*.5f,u*2+.04f,.048f,d-b+.086f,c,S.Paint);
        }
        static void Cap(Geometry g,float z,float w,float top,float baseY,int color){
            g.Panel(0,baseY,z,2*w*.876f,top-baseY,color,S.Paint);
            for(int j=-1;j<=1;j+=2){
                g.Quad(V(j*w*.876f,baseY,z),V(j*w*.983f,baseY,z),V(j*w,top-.115f,z),V(j*w*.876f,top,z),color,S.Paint);
            }
        }
        public static Geometry Car(Model m,int color,bool simple=false,bool wheels=false){
            var g=new Geometry();
            var spec=Spec.All[(int)m];var f=Profiles[(int)m];
            float w=spec.Width*.5f,l=spec.Length*.5f,h=spec.Height;
            bool sport=m>=Model.Simsek,old=m==Model.Serce||m==Model.Kirlangic;
            float by=m==Model.Poyraz?.363f:sport?.203f:.26f;
            Belt(g,-l,-l+.155f,.898f*w,w,f.Tail,f.Belt,color,by);
            Belt(g,-l+.155f,f.Screen*l,w,w,f.Belt,f.Belt,color,by);
            Belt(g,f.Screen*l,l-.18f,w,w,f.Belt,f.Nose+.094f,color,by);
            Belt(g,l-.18f,l,w,w*.865f,f.Nose+.094f,f.Nose,color,by);
            Cabin(g,f,w,l,h,color,simple);
            Cap(g,-l,.898f*w,f.Tail,by,color);
            Cap(g,l,.865f*w,f.Nose,by,color);
            g.Box(0,by-.081f,0,w*1.75f,.085f,2*l+.03f,Ink,S.Rubber,true);
            float tail=f.Tail-.192f,nose=f.Nose-(sport?.111f:.164f);
            g.Panel(0,tail-.034f,-l-.01f,w*1.715f,.2f,Ink);
            g.Panel(0,by+.006f,l+.01f,w*1.12f,Max(.068f,nose-by),Ink);
            for(int s=-1;s<=1;s+=2){
                if(m==Model.Simsek||m==Model.Kirlangic){
                    for(int k=0;k<2;k++){
                        float x=s*w*(.478f+k*.217f);
                        g.Strut(V(x,tail+.066f,-l-.01f),V(x,tail+.066f,-l-.042f),.089f,.085f,0xff2636,12,S.Lamp);
                        g.Strut(V(x,tail+.066f,-l-.043f),V(x,tail+.066f,-l-.045f),.045f,.043f,0x6e1221,9);
                    }
                }else{
                    g.Panel(s*.6f*w,tail,-l-.022f,w*.485f,sport?.075f:.13f,0xfb2735,S.Lamp);
                    g.Panel(s*.812f*w,tail,-l-.024f,.052f,.083f,Orange,S.Lamp);
                }
                g.Panel(s*.604f*w,nose,l+.012f,w*.46f,sport?.066f:.122f,0xffefc4,S.Lamp);
                g.Box(s*.99f*w,by-.057f,0,.077f,.14f,l*1.1f,Ink);
                if(!simple){
                    // Wheel arches run clear of the rotating tread even at full lock.
                    for(int j=-1;j<=1;j+=2){
                        var centre=V(s*(w+.007f),f.Wheel,j*l*f.Track);
                        float r=f.Wheel+.024f;
                        for(int k=0;k<10;k++){
                            float a=k*.314159f,b=a+.314159f;
                            var p=V(0,(float)Sin(a),(float)Cos(a));var q=V(0,(float)Sin(b),(float)Cos(b));
                            g.Quad(centre+p*r,centre+q*r,centre+q*(r+.033f),centre+p*(r+.033f),m==Model.Poyraz?Ink:Tone(color,.77f),S.Paint);
                        }
                    }
                    if(!sport){
                        float pos=(f.RearPillar*.55f+f.FrontPillar*.45f)*l;
                        foreach(float seam in new[]{pos,.39f*l}){
                            var a=V(s*w,by+.096f,seam);var b=V(s*w*1.003f,f.Belt-.104f,seam);
                            var v=V(0,0,.012f);
                            g.Quad(a,a+v,b+v,b,Tone(color,.55f));
                        }
                        g.Box(s*w,by+.133f,0,.016f,old?.041f:.016f,l*.84f,old?Steel:Tone(color,.75f));
                    }
                    g.Panel(s*.583f*w,nose+.024f,l+.018f,.32f,.02f,0xf0ffff,S.Lamp);
                    g.Strut(V(s*.589f*w,by-.035f,-l+.11f),V(s*.589f*w,by-.035f,-l-.06f),.067f,.064f,Steel,9,S.Metal);
                    g.Strut(V(s*.589f*w,by-.035f,-l-.06f),V(s*.589f*w,by-.035f,-l-.066f),.051f,.05f,Tire,9);
                    for(int j=0;j<(sport?1:2);j++)g.Box(s*w,f.Belt-.168f,-.10f-j*.67f,.036f,.036f,.158f,Steel,S.Metal);
                    if(sport)g.Quad(V(s*(w+.01f),by+.025f,-.47f*l),V(s*(w+.01f),f.Belt-.174f,-.424f*l),
                        V(s*(w+.01f),f.Belt-.235f,-.228f*l),V(s*(w+.01f),by+.016f,-.33f*l),Ink);
                }
                if(m==Model.Patrol)g.Box(s*w,by+.18f,0,.031f,.21f,l*1.71f,0x234ac8);
                if(m==Model.Taxi&&!simple)for(int j=0;j<20;j++)g.Box(s*w,by+.23f+.057f*(j%2),-.94f+.095f*j,.019f,.056f,.094f,Ink);
                if(m==Model.Poyraz)g.Box(.54f*s,h,.025f,.07f,.065f,1.84f,Steel,S.Metal);
            }
            if(!simple){
                g.Panel(0,nose+.027f,l+.025f,.102f,.048f,Steel,S.Metal);
                g.Panel(0,by+.022f,l+.023f,.394f,.081f,Ivory);
                for(int j=0;j<3;j++)g.Panel(0,by+.03f+j*.04f,l+.014f,w*.916f,.012f,Steel,S.Metal);
                if(old)g.Box(0,by-.016f,-l,.95f*w*2,.115f,.11f,0x555d63,S.Metal);
                g.Panel(0,tail-.008f,-l-.023f,.46f,.106f,Ivory);
                g.Panel(-.204f,tail-.008f,-l-.024f,.045f,.106f,Blue);
                for(int j=0;j<7;j++)g.Panel(-.146f+j*.05f+(j>1?.018f:0),tail+.014f,-l-.025f,.029f,.061f,Ink);
                g.Panel(0,tail+.112f,-l-.025f,.086f,.04f,0xc0c4ca,S.Metal);
            }
            if(m==Model.Patrol){
                g.Box(0,h,0,1.16f,.064f,.24f,Ink);
                for(int s=-1;s<=1;s+=2)g.Box(s*.37f,h+.065f,0,.42f,.114f,.22f,s<0?Red:Blue,S.Signal);
            }
            if(m==Model.Taxi) {
                g.Box(0,h,0,.55f,.148f,.24f,Gold,S.Lamp);
                if(!simple)Letters.Word(g,"TAKSİ",0,h+.024f,-.122f,.101f,Ink);
            }
            if(m==Model.Simsek||m==Model.Yakamoz||m==Model.Lale){
                float height=f.Tail+.14f;
                if(m==Model.Lale)height=h;
                else for(int s=-1;s<=1;s+=2)g.Box(s*w*.565f,f.Tail,-.886f*l,.055f,.16f,.102f,Ink);
                g.Box(0,height,-.91f*l,w*1.886f,.055f,.244f,Ink,S.Paint,true);
            }
            if(wheels){
                for(int k=0;k<4;k++){
                    var a=Axle(m,k);int dir=k%2==0?-1:1;
                    float r=f.Wheel;
                    g.Strut(a-V(dir*.15f,0,0),a+V(dir*.132f,0,0),r,r,Tire,9);
                    g.Strut(a+V(dir*.13f,0,0),a+V(dir*.145f,0,0),r*.66f,r*.64f,Steel,8,S.Metal);
                }
            }
            return g;
        }

        public static Geometry Bike(){
            var g=new Geometry();
            g.Box(0,.305f,.06f,.35f,.137f,1.02f,Ink);
            g.Box(0,.442f,-.38f,.47f,.266f,.58f,0x12b8ae,S.Paint);
            g.Box(0,.708f,-.316f,.447f,.112f,.69f,Tire);
            g.Box(0,.811f,-.708f,.59f,.45f,.49f,Orange);
            g.Box(0,1.22f,-.708f,.608f,.061f,.505f,Ink);
            g.Panel(0,.948f,-.954f,.405f,.133f,Ivory);
            g.Panel(0,.521f,-.676f,.31f,.082f,Red,S.Lamp);
            g.Box(0,.684f,.46f,.452f,.34f,.21f,0x12b8ae,S.Paint,true);
            g.Box(0,.93f,.55f,.327f,.12f,.109f,Ivory,S.Lamp);
            for(int s=-1;s<=1;s+=2){
                g.Strut(V(.099f*s,.29f,.69f),V(.104f*s,1.05f,.39f),.035f,.044f,Steel,7,S.Metal);
                g.Strut(V(.106f*s,.29f,-.696f),V(.152f*s,.44f,-.19f),.05f,.057f,Ink);
                g.Strut(V(.31f*s,1.08f,.356f),V(.377f*s,1.282f,.416f),.012f,.013f,Steel);
                g.Box(.389f*s,1.24f,.425f,.125f,.079f,.047f,Ink);
                g.Panel(.389f*s,1.25f,.401f,.105f,.062f,Steel,S.Glass);
            }
            g.Strut(V(-.396f,1.08f,.35f),V(.396f,1.08f,.35f),.036f,.036f,Tire);
            return g;
        }
        public static Geometry Plane(){
            var g=new Geometry();
            const int red=0xe03c32;
            g.Strut(V(0,1.37f,-4.85f),V(0,1.48f,-1.32f),.155f,.817f,Ivory,14,S.Paint);
            g.Strut(V(0,1.48f,-1.32f),V(0,1.48f,2.05f),.817f,.809f,Ivory,14,S.Paint);
            g.Strut(V(0,1.48f,2.05f),V(0,1.48f,3.847f),.81f,.563f,red,14,S.Paint);
            g.Strut(V(0,1.48f,3.847f),V(0,1.48f,4.46f),.57f,.168f,Steel,14,S.Metal);
            g.Strut(V(0,1.48f,4.46f),V(0,1.48f,4.92f),.21f,.025f,red,10,S.Paint);
            g.Strut(V(0,1.771f,-1.05f),V(0,1.888f,.51f),.6f,.82f,Glass,12,S.Glass);
            g.Strut(V(0,1.888f,.51f),V(0,1.662f,2.03f),.82f,.574f,Glass,12,S.Glass);
            g.Strut(V(0,1.39f,-4.32f),V(0,3.276f,-4.93f),.769f,.228f,red,6,S.Paint);
            for(int j=-1;j<=1;j+=2){
                g.Quad(V(0,1.24f,-1.25f),V(6.5f*j,1.68f,-1.57f),V(j*6.5f,1.66f,-.32f),V(0,1.27f,1.365f),Ivory,S.Paint);
                g.Strut(V(0,1.21f,1.27f),V(6.48f*j,1.633f,-.36f),.134f,.058f,red,8);
                g.Quad(V(j*6.5f,1.68f,-1.57f),V(j*6.5f,1.66f,-.32f),V(j*6.656f,2.17f,-.55f),V(j*6.666f,2.17f,-1.54f),red);
                g.Box(j*6.511f,1.677f,-1.1f,.101f,.123f,.45f,j==1?Mint:Red,S.Lamp);
                g.Quad(V(0,1.42f,-4.85f),V(2.3f*j,1.625f,-4.994f),V(2.26f*j,1.65f,-4.26f),V(0,1.527f,-2.956f),Ivory,S.Paint);
                g.Strut(V(0,1.36f,-.68f),V(j*1.28f,.27f,-.88f),.089f,.074f,Steel,7);
                g.Strut(V(j*1.19f,.26f,-.88f),V(j*1.405f,.26f,-.88f),.26f,.26f,Tire,10);
                g.Strut(V(j*.148f,1.31f,-4.73f),V(j*.845f,1.31f,-1.1f),.041f,.085f,red);
            }
            g.Strut(V(0,1.32f,2.37f),V(0,.23f,2.565f),.058f,.052f,Steel);
            g.Strut(V(-.073f,.23f,2.57f),V(.073f,.23f,2.57f),.23f,.23f,Tire,10);
            return g;
        }
        public static Geometry Propeller(){
            var g=new Geometry();
            for(int i=0;i<3;i++){
                float a=2.0944f*i;var p=V((float)Cos(a),(float)Sin(a),0);
                g.Strut(p*.15f,p*1.22f,.083f,.058f,Ink,6);
                g.Strut(p*1.22f,p*1.313f,.059f,.044f,Gold,6);
            }
            return g;
        }
        public static Geometry Boat(bool ferry){
            var g=new Geometry();float w=ferry?3.5f:1.1f,l=ferry?16:3;
            float h=ferry?1.489f:.736f;
            for(int s=-1;s<=1;s+=2){
                float x=w*s;
                g.Quad(V(x*.69f,-.64f,-l),V(x*.82f,-.64f,l*.54f),V(x,h,l*.61f),V(x,h,-l),ferry?Ink:Ivory,S.Paint);
                g.Quad(V(x*.82f,-.64f,l*.54f),V(0,-.37f,.857f*l),V(0,h*1.251f,l),V(x,h,l*.61f),ferry?Ink:Ivory,S.Paint);
                g.Tri(V(x,h,l*.61f),V(0,h*1.251f,l),V(0,h,l*.61f),0xbda386);
                g.Strut(V(x,h,-l),V(x,h,l*.61f),.082f,.082f,ferry?Gold:Red);
                g.Strut(V(x,h,l*.61f),V(0,h*1.251f,l),.082f,.082f,ferry?Gold:Red);
            }
            g.Panel(0,-.347f,-l,1.87f*w,h+.347f,ferry?Ink:Ivory,S.Paint);
            g.Floor(0,h,-.195f*l,w*2,1.61f*l,0xb58a64);
            if(ferry){
                for(int k=0;k<2;k++){
                    float y=h+k*2.43f;
                    g.Box(0,y,-1,5.8f,2.32f,19.35f,Ivory);
                    g.Box(0,y+.871f,-1,5.92f,1.013f,19.456f,Glass,S.Window);
                    for(int s=-1;s<=1;s+=2)for(int i=-6;i<=6;i++)
                        g.Box(s*2.966f,y+.773f,i*1.53f-1,.055f,1.2f,.169f,Ivory);
                    g.Box(0,y+2.24f,-1,7.18f,.19f,23.48f,Ivory,S.Matte,true);
                    g.Box(0,y+2.25f,-1,7.22f,.091f,23.56f,Gold);
                    for(int s=-1;s<=1;s+=2)for(int i=-7;i<=7;i++)
                        g.Box(s*3.388f,y,i*1.653f-1,.060f,.873f,.064f,Steel);
                    for(int s=-1;s<=1;s+=2)g.Box(s*3.39f,y+.849f,-1,.09f,.067f,23.25f,0xb87c45);
                }
                g.Box(0,6.34f,4.74f,5.64f,2.28f,4.68f,Ivory);
                g.Box(0,7.37f,4.74f,5.72f,.997f,4.81f,Glass,S.Window);
                g.Box(0,8.56f,4.74f,6.3f,.19f,5.24f,Ivory);
                g.Tube(0,6.34f,-2,1.086f,4.57f,0xf7af2c,14,.97f);
                g.Tube(0,9.024f,-2,1.045f,.63f,Ink,14);
                g.Tube(0,10.67f,-2,1.036f,.394f,Ink,14);
                g.Tube(0,6.34f,-8,.167f,6.78f,Ivory,8,.051f);
                g.Box(0,12.45f,-8,3.66f,.064f,.078f,Steel);
                for(int j=-1;j<=1;j+=2)for(int k=-2;k<=2;k++)
                    g.Strut(V(j*3.32f,.99f,k*4),V(j*3.593f,.99f,k*4),.532f,.532f,Tire,10);
                g.Tube(0,h,-15.38f,.074f,4.46f,Steel);
                Letters.Flag(g,0,4.4f,-15.38f,1.43f);
                Letters.Word(g,"BOĞAZİÇİ",0,2.052f,-10.69f,.295f,Ink);
            }else{
                g.Box(0,h,.445f,1.71f,.61f,.827f,Ivory);
                int start=g.Count;
                g.Box(0,1.302f,.687f,1.75f,.548f,.071f,Glass,S.Glass,true);
                g.Pitch(start,-.484f,V(0,1.302f,.687f));
                for(int j=-1;j<=1;j+=2){
                    g.Box(j*.43f,.73f,-.546f,.646f,.386f,.706f,0xad5e3b);
                    g.Box(j*.43f,.978f,-.806f,.65f,.511f,.197f,Ivory);
                    g.Box(j*.53f,.076f,-3.11f,.441f,.864f,.436f,Ink);
                    g.Strut(V(j*.98f,.79f,.986f),V(j*.754f,1.25f,2.136f),.024f,.024f,Steel,6,S.Metal);
                    g.Strut(V(j*.754f,1.25f,2.136f),V(0,1.25f,2.87f),.024f,.024f,Steel,6,S.Metal);
                }
            }
            return g;
        }
        public static Geometry Body(Model m,int color,bool simple=false,bool wheels=false){
            switch(m){
                case Model.Courier:return Bike();
                case Model.Aircraft:return Plane();
                case Model.Ferry:return Boat(true);
                case Model.Launch:return Boat(false);
                default:return Car(m,color,simple,wheels);
            }
        }
    }
}
