using System;
using static System.Math;
using static Kiyi.Geometry;
using static Kiyi.City;
using S=Kiyi.Geometry.Surface;
using Random=System.Random;

namespace Kiyi
{
    // All footprints are derived from SimCity. Medium and distant LOD keep the same roof lines.
    public static class Quarter
    {
        const float Turn=1.5707963268f;
        public const int Road=0x4b505a, Pavement=0xa6a4a1, Line=0xe5dfc8, Stone=0xe8d3ae;
        static readonly int[] stucco={0xeabab2,0xefcc99,0x92b3ac,0xe3d4b9,0xe6a57e,0x91aec6,0xddd7c8,0xd08e75,0xb8b6b9,0xd2a969,0xc5c9b5};
        static readonly int[] roof={0xba6249,0xb1513e,0x924838,0xac6852,0x78695e};
        static readonly int[] awning={0x247775,0xa43333,0x234f6b,0x8d394a,0x235548};
        static readonly string[] signs={"FIRIN","BÜFE","ÇAY EVİ","ECZANE","MÜZİK","ÇİÇEK","KAHVE","SİMİT","BALIK","PASTANE","MARKET","KİTAP"};
        static readonly string[] sites={"DERYA OTO","KUZGUN MOTORS","34 GARAJ","KARACA DÖVİZ","KÖRFEZ ANTİKA","LİMAN MÜZAYEDE","YILDIZ OTOMOTİV"};
        public static int Variant(int x,int z){
            int shop=ShopAt(x,z);
            if(shop>=0)return 16+shop;
            if(Park(x,z))return 12+(Abs(x/100-z/100)%2);
            if(x==-150&&z==150)return 14;
            if(x==-250&&z==-350)return 15;
            int seed=Abs((x/100*17)^(z/100*29));
            if(x<=-550&&z>=350||x>=750&&z>150)return 9+seed%3;
            return seed%9;
        }
        public static void Tree(Geometry g,float x,float z,float size,int seed,bool simple=false){
            float h=size;
            int color=seed%2==0?0x377453:0x527f45;
            g.Tube(x,.16f,z,.047f*h,h*.66f,0x77533c,5,.026f*h);
            g.Tube(x,.16f+h*.36f,z,h*.17f,h*.32f,Tone(color,.83f),7,h*.32f);
            g.Tube(x,.16f+h*.68f,z,h*.32f,h*.35f,color,7,h*.11f);
            if(simple)return;
            g.Tube(x+h*.157f,.16f+h*.49f,z-h*.07f,h*.112f,h*.136f,Tone(color,.95f),6,h*.209f);
            g.Tube(x+h*.157f,.16f+h*.626f,z-h*.07f,h*.209f,h*.22f,Tone(color,1.23f),6,h*.07f);
            g.Tube(x-h*.15f,.16f+h*.646f,z+h*.07f,h*.18f,h*.28f,Tone(color,1.11f),6,h*.12f);
            g.Ellipse(x,.173f,z,h*.297f,h*.24f,0x637266,10);
        }
        public static void Lamp(Geometry g,float x,float z,bool simple=false){
            g.Box(x,.16f,z,.112f,6.2f,.112f,Ink);
            g.Box(x,6.27f,z-.62f,.114f,.114f,1.38f,Ink);
            g.Box(x,6.24f,z-1.33f,.47f,.21f,.976f,Steel);
            g.Floor(x,6.225f,z-1.33f,.41f,.87f,0xffdf9e,S.Lamp);
            if(simple)return;
            g.Tube(x,.16f,z,.167f,.92f,Steel,7,.099f);
            g.Box(x+.296f,3.72f,z,.631f,.046f,.044f,Steel);
            g.Panel(x+.37f,2.69f,z-.01f,.56f,1.036f,0x0e6868);
            g.Panel(x+.37f,2.77f,z-.019f,.48f,.16f,Gold,S.Lamp);
        }
        static void Street(Geometry g,int lod){
            g.Floor(0,0,0,100,100,Road,S.Asphalt);
            g.Box(0,.001f,0,80,.159f,80,Pavement,S.Sidewalk);
            for(int j=0;j<4;j++){
                int start=g.Count;
                g.Floor(0,.012f,-49.69f,80,.146f,0xf2ca7e);
                if(lod<2){
                    for(int i=-4;i<=4;i++)g.Floor(i*8.66f,.015f,-44.2f,4.36f,.134f,Line);
                    g.Floor(0,.014f,-40.46f,77,.149f,Line);
                    for(int i=0;i<6;i++){
                        g.Floor(-38.156f,.017f,-41.16f-i*1.445f,2.67f,.622f,Line);
                        g.Floor(38.156f,.017f,-41.16f-i*1.445f,2.67f,.622f,Line);
                    }
                    g.Floor(36.09f,.015f,-45.38f,.29f,8.36f,Line);
                    if(lod==0){
                        for(int i=-19;i<=19;i++){
                            g.Box(i*2,.002f,-39.89f,1.986f,.174f,.226f,i%2==0?0xc7bcb0:0xb5b1ae);
                        }
                        for(int i=-4;i<=4;i++){
                            g.Floor(i*8,.018f,-42.11f,.087f,2.91f,0xb4af9f);
                            g.Floor(i*8,.018f,-43.587f,.731f,.095f,0xb4af9f);
                        }
                    }
                    Lamp(g,-29,-39.42f,lod!=0);Lamp(g,17,-39.42f,lod!=0);
                }
                g.Rotate(start,j*Turn);
            }
        }
        static void Storefront(Geometry g,float w,int seed,int lod,float y){
            const float z=-37.5f;
            int shade=awning[seed%awning.Length];
            g.Panel(0,y,z-.018f,w-.79f,3.37f,0x534c47);
            g.Panel(0,y+.24f,z-.034f,w-1.49f,2.57f,0x254459,S.Window);
            g.Panel(0,y+2.91f,z-.035f,w-.55f,.976f,shade);
            if(lod>0)return;
            for(int k=-3;k<=3;k++)g.Panel(k*1.847f,y+.217f,z-.064f,.118f,2.697f,0xcaa887);
            g.Panel(0,y,z-.069f,1.68f,2.61f,0x192534,S.Glass);
            g.Panel(.65f,y+.84f,z-.072f,.061f,.544f,Gold,S.Metal);
            g.Box(0,y+2.724f,z-.544f,w-.561f,.124f,1.09f,shade,S.Matte,true);
            for(int i=-11;i<=11;i++){
                int tint=i%2==0?shade:0xffefd1;
                g.Panel(i*.624f,y+2.502f,z-1.101f,.624f,.276f,tint);
                g.Floor(i*.624f,y+2.856f,z-.55f,.624f,1.1f,tint);
            }
            Letters.Word(g,signs[seed%signs.Length],0,y+3.132f,z-.055f,.53f,Ivory,S.Lamp);
            if(seed%3==0){
                g.Box(4.4f,y,-38.24f,2.47f,.483f,.715f,0x826451);
                g.Box(4.4f,y+.48f,-38.24f,2.37f,.588f,.646f,0x487346);
                g.Box(4.4f,y+1.02f,-38.24f,2.18f,.121f,.547f,0xaf4e72);
            }
        }
        static void Facade(Geometry g,float x,int seed,int lod,bool business,int side){
            int first=g.Count;
            int storeys=(business?7+seed%9:2+seed%5);
            float h=4.31f+storeys*3.15f;
            int paint=business?0x667780:stucco[seed%stucco.Length];
            int top=business?Steel:roof[seed%roof.Length];
            const float z=-37.5f;
            float y=.16f;
            g.Box(0,y,-30,14.994f,h,15,paint);
            if(business){
                g.Box(0,h+y,-30,13,2.3f,13,Steel);
                if(lod==2)g.Panel(0,y+4.1f,z-.041f,13.7f,h-4.49f,Glass,S.Window);
            }else{
                g.Box(0,y+h,-30,15.021f,.383f,15.01f,top);
                float yp=y+h+.382f;
                g.Quad(V(-7.5f,yp,-37.5f),V(7.5f,yp,-37.5f),V(3.93f,yp+2.47f,-30),V(-3.93f,yp+2.47f,-30),top);
                g.Quad(V(-7.5f,yp,-22.5f),V(7.5f,yp,-22.5f),V(3.93f,yp+2.47f,-30),V(-3.93f,yp+2.47f,-30),Tone(top,.86f));
                for(int k=-1;k<=1;k+=2)g.Tri(V(k*7.5f,yp,-37.5f),V(k*7.5f,yp,-22.5f),V(k*3.93f,yp+2.47f,-30),Tone(top,.78f));
            }
            if(lod<2){
                Storefront(g,15,seed,lod,y);
                g.Box(0,4.1f,-37.553f,14.82f,.19f,.526f,Stone);
                for(int k=0;k<storeys;k++){
                    float wy=4.92f+k*3.15f;
                    if(business){
                        g.Panel(0,wy,z-.021f,14.16f,2.55f,0x335167,S.Window);
                        g.Panel(0,wy-.32f,z-.029f,14.29f,.118f,0x9eabb1);
                        if(lod==0)for(int j=-3;j<=3;j++)g.Panel(j*1.996f,wy,z-.032f,.086f,2.55f,Steel);
                        continue;
                    }
                    for(int j=-2;j<=2;j++){
                        float xx=j*2.87f;
                        g.Panel(xx,wy,z-.026f,1.47f,1.907f,0x284154,S.Window);
                        if(lod>0)continue;
                        g.Panel(xx,wy+.33f,z-.041f,.074f,1.57f,Stone);
                        g.Panel(xx,wy+1.494f,z-.043f,1.47f,.071f,Stone);
                        g.Box(xx,wy-.13f,z-.084f,1.755f,.181f,.245f,Stone);
                        if((seed+k+j)%5==0)g.Panel(xx,wy+1.048f,z-.073f,1.481f,.866f,0xd7ac83);
                    }
                    if((k+seed)%2==0&&lod==0){
                        g.Box(0,wy-.44f,z-.42f,5.12f,.169f,1.04f,0xdfd4bd,S.Matte,true);
                        for(int j=-5;j<=5;j++)g.Panel(j*.487f,wy-.31f,z-.947f,.048f,.981f,Ink);
                        g.Panel(0,wy+.61f,z-.955f,5.051f,.093f,Ink);
                        g.Panel(0,wy-.225f,z-.957f,5.051f,.062f,Ink);
                        g.Box(1.657f,wy-.29f,z-.69f,1.116f,.37f,.393f,0xad4d39);
                        g.Box(1.657f,wy+.078f,z-.69f,1.123f,.309f,.357f,0x54854c);
                    }
                }
                if(!business&&lod==0){
                    g.Box(4.12f,h+.326f,-29,.974f,3.487f,.923f,0xa57356);
                    g.Box(4.12f,h+3.813f,-29,1.197f,.213f,1.19f,Ink);
                    if(seed%9==2)Letters.Flag(g,-1.27f,5.35f,z-1.02f,1.645f);
                }
            }
            if(Abs(x)>29&&lod<2){
                int corner=g.Count;
                for(int k=0;k<storeys;k++)for(int j=-2;j<=2;j++)g.Panel(j*2.85f,4.92f+k*3.15f,-7.526f,1.618f,1.961f,Glass,S.Window);
                g.Panel(0,.422f,-7.53f,13.663f,3.142f,Glass,S.Window);
                g.Rotate(corner,x<0?Turn:-Turn,0,0,-30);
            }
            g.Rotate(first,0,x,0,0);
        }

        static void Workshop(Geometry g,int id,int lod){
            bool shop=Sites[id].Kind==SiteType.Shop;
            int accent=shop?Gold:id==2?Orange:id==1?0xcd93f9:Mint;
            const float door=4.65f,front=-37.5f;
            int stone=shop?0xb0906e:0x465665;
            // The recess is playable. The rear wall, pillars and lintel match City.Wall.
            g.Box(0,.16f,-22.8f,15,8.55f,2.4f,stone);
            g.Box(0,5.68f,-30.75f,15,3.05f,13.5f,stone,S.Matte,true);
            for(int j=-1;j<=1;j+=2){
                g.Box(j*6.075f,.16f,-30.75f,2.85f,5.52f,13.5f,stone);
                g.Box(j*4.88f,.16f,front-.073f,.46f,5.53f,.15f,Ink);
                g.Panel(j*4.88f,.16f,front-.166f,.152f,5.55f,accent,S.Lamp);
                if(lod==0){
                    g.Box(j*4.621f,2.071f,-30.6f,.048f,.548f,13.18f,accent,S.Lamp);
                    for(int k=0;k<7;k++)g.Panel(j*6.1f,.37f+k*.661f,front-.078f,1.226f,.228f,Ink);
                    g.Box(j*3.68f,.179f,-24.706f,1.52f,1.117f,.915f,shop?0x965733:0xad2938);
                    for(int k=0;k<4;k++)g.Panel(j*3.68f,.3f+k*.236f,-25.175f,1.347f,.047f,Steel,S.Metal);
                    g.Box(j*3.86f,2.28f,-24.5f,1.28f,1.45f,.913f,Steel);
                    if(!shop)for(int k=0;k<4;k++)g.Tube(j*3.781f,.185f+k*.273f,-26.356f,.544f,.24f,Tire,12);
                }
            }
            g.Floor(0,.17f,-30.75f,door*2,13.5f,0x464a54,S.Sidewalk);
            for(int j=-1;j<=1;j+=2)g.Floor(j*2.26f,.183f,-32.22f,.126f,9.271f,accent,S.Lamp);
            g.Floor(0,.182f,-27.58f,4.646f,.14f,accent,S.Lamp);
            g.Panel(0,.17f,-24.019f,9.29f,5.496f,0x1e2e3c);
            g.Panel(0,5.71f,front-.017f,14.983f,2.686f,Ink);
            g.Panel(0,8.39f,front-.034f,14.991f,.151f,accent,S.Lamp);
            if(lod<2){
                for(int k=0;k<8;k++)g.Floor(0,5.621f,-24.8f-k*1.673f,6.644f,.266f,Ivory,S.Lamp);
                Letters.Word(g,sites[id],0,6.371f,front-.054f,1.095f,accent,S.Lamp);
                Letters.Word(g,shop?"KASA":"34",0,2.36f,-24.038f,1.31f,accent,S.Lamp);
                g.Box(0,8.655f,-30.75f,15.048f,.195f,13.6f,Ink);
                g.Box(-5.87f,8.85f,-33,.112f,3.72f,.112f,Steel);
                Letters.Flag(g,-5.86f,11.069f,-33.077f,1.5f);
            }
        }
        static void Garden(Geometry g,int lod,int variant){
            for(int j=0;j<4;j++){
                int i=g.Count;
                g.Floor(19,.168f,19,32.7f,32.7f,variant==12?0x638550:0x86934d);
                if(lod<2){
                    Tree(g,30,32,6.9f,3,lod!=0);
                    Tree(g,22,18,9.63f,2,lod!=0);
                    Tree(g,9,34,5.7f,1,lod!=0);
                    if(lod==0){
                        for(int s=0;s<3;s++){
                            float w=9+s*9;
                            g.Box(w,.24f,2.966f,2.744f,.23f,.746f,0xa75c31);
                            g.Box(w,.39f,3.277f,2.744f,.554f,.109f,0x7e4522);
                            for(int k=-1;k<=1;k+=2)g.Box(w+k,.16f,2.942f,.11f,.16f,.51f,Ink);
                        }
                    }
                }
                g.Rotate(i,j*Turn);
            }
            g.Tube(0,.16f,0,7.97f,.818f,Stone,24);
            g.Ellipse(0,.991f,0,7.416f,7.416f,0x348fa6,24,S.Sea);
            g.Tube(0,.97f,0,2.67f,2.79f,Stone,16,.92f);
            g.Tube(0,3.758f,0,1.51f,.738f,0xc8bb9e,16,3.069f);
            g.Tube(0,4.45f,0,.487f,2.317f,0x72c5d2,10,.035f,S.Lamp);
        }
        static void Landmark(Geometry g,bool tower){
            if(tower){
                g.Tube(0,10,0,13.32f,43.22f,0xb89e82,20,11.671f);
                g.Tube(0,46,0,14,.79f,Stone,20);
                g.Tube(0,47,0,12.03f,6.66f,0x504336,20);
                g.Tube(0,53.58f,0,14.17f,1.29f,Stone,20);
                g.Tube(0,54.82f,0,13.91f,26,0x43525d,20,.387f,S.Metal);
                g.Tube(0,80.811f,0,.45f,3.57f,Gold,7,.061f);
                for(int k=0;k<20;k++){
                    int start=g.Count;
                    g.Box(0,46.8f,-12.13f,1.373f,6.974f,1.225f,Stone);
                    g.Panel(0,38,-12.435f,1.97f,3.001f,Glass,S.Window);
                    g.Panel(0,27,-12.916f,1.97f,3.001f,Glass,S.Window);
                    g.Rotate(start,k*.3141593f);
                }
                return;
            }
            g.Box(0,11,0,43,13,43,Stone);
            for(int i=0;i<7;i++){
                float a=i*.216f,b=(i+1)*.216f;
                g.Tube(0,24+18*(float)Sin(a),0,18*(float)Cos(a),18*(float)(Sin(b)-Sin(a)),0x57726f,24,18*(float)Cos(b),S.Metal);
            }
            g.Tube(0,41.72f,0,.496f,4.156f,Gold,8,.056f);
            for(int k=0;k<4;k++){
                int start=g.Count;
                g.Tube(19,13,19,1.772f,41.62f,Stone,10,1.206f);
                for(int j=0;j<2;j++){
                    g.Tube(19,41.2f+7*j,19,1.473f,1.666f,0xd5b797,10,2.398f);
                    g.Tube(19,42.84f+7*j,19,2.398f,.833f,Ivory,10);
                }
                g.Tube(19,54.6f,19,1.624f,12.693f,0x435965,10,.2f);
                g.Tube(19,67.2f,19,.24f,2.514f,Gold,7,.041f);
                g.Rotate(start,k*Turn);
            }
        }
        public static Geometry Build(int variant,int lod){
            var g=new Geometry();
            Street(g,lod);
            if(variant==12||variant==13){Garden(g,lod,variant);return g;}
            var random=new Random(3434+variant*163);
            bool modern=variant>=9&&variant<=11;
            g.Box(0,.16f,0,45,10.94f,45,0x927764);
            for(int j=0;j<4;j++){
                int i=g.Count;
                int n=j%2==0?2:1;
                for(int k=-n;k<=n;k++){
                    if(j==0&&k==0&&variant>=16)Workshop(g,variant-16,lod);
                    else Facade(g,15*k,random.Next(100),lod,modern,j);
                }
                if(lod<2){
                    Tree(g,-18,-39.17f,5.96f,j,lod!=0);
                    Tree(g,27,-39.1f,5.023f,j+1,lod!=0);
                }
                g.Rotate(i,j*Turn);
            }
            if(variant==14||variant==15)Landmark(g,variant==15);
            return g;
        }
    }
}
