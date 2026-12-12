using System;
using static System.Math;
using static Kiyi.Geometry;
using static Kiyi.City;
using S=Kiyi.Geometry.Surface;

namespace Kiyi
{
    public static class StraitScenery
    {
        const float Pi=3.14159265f;
        const int White=0xe6e6da, Concrete=0x969490, Water=0x196485;
        public static Geometry BridgeSpan(int tint){
            var g=new Geometry();
            for(int x=10;x<490;x+=5){
                float y=Deck(x),v=Deck(x+5),mid=(y+v)*.5f,rise=(v-y)*.5f;
                g.Floor(x+2.5f,mid,0,5,19.88f,Quarter.Road,S.Asphalt,rise);
                g.Floor(x+2.5f,mid-.876f,0,5,19.88f,Concrete,S.Matte,rise);
                for(int s=-1;s<=1;s+=2){
                    g.Floor(x+2.5f,mid+.026f,.22f*s,5,.168f,0xf5bd61,S.Matte,rise);
                    g.Floor(x+2.5f,mid+.021f,8.65f*s,5,.201f,White,S.Matte,rise);
                    if(x%10==0)g.Floor(x+2.5f,mid+.022f,4.507f*s,5,.146f,White,S.Matte,rise);
                    float z=9.8f*s;
                    g.Quad(V(x,y-.876f,z),V(x+5,v-.876f,z),V(x+5,v+.625f,z),V(x,y+.625f,z),0x979294);
                    g.Floor(x+2.5f,mid+.625f,z,5,.64f,White,S.Matte,rise);
                    g.Quad(V(x,y+.204f,z+s*.185f),V(x+5,v+.204f,z+s*.185f),V(x+5,v+.483f,z+s*.185f),V(x,y+.483f,z+s*.185f),tint,S.Lamp);
                    g.Box(x,y+.621f,z,.089f,.69f,.112f,Ink);
                    g.Quad(V(x,y+1.121f,z),V(x+5,v+1.121f,z),V(x+5,v+1.225f,z),V(x,y+1.225f,z),Ink);
                    if(x%40==10){
                        g.Box(x,y+.61f,z,.142f,7.061f,.144f,Steel);
                        g.Box(x,y+7.64f,z-s*1.16f,.12f,.148f,2.415f,Steel);
                        g.Box(x,y+7.56f,z-s*1.965f,.471f,.124f,1.295f,0xffe5ad,S.Lamp,true);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<2;i++){
                    float x=i==0?80:420;
                    g.Box(x,-2.25f,s*11.617f,6.5f,90.5f,4.1f,0x9caaae);
                    g.Box(x,-2.294f,s*11.617f,9.5f,4.256f,6.891f,Steel);
                    g.Box(x,86.993f,s*11.617f,6.55f,1.666f,4.166f,tint,S.Lamp);
                    g.Box(x+3.269f,4.64f,s*11.617f,.089f,81.09f,.268f,tint,S.Lamp);
                    g.Box(x-3.269f,4.64f,s*11.617f,.089f,81.09f,.268f,tint,S.Lamp);
                    if(s==1){
                        g.Box(x,76.234f,0,4.444f,5.79f,20.99f,0xaab7bc,S.Matte,true);
                        g.Box(x,46.538f,0,4.444f,3.759f,20.99f,0xaab7bc,S.Matte,true);
                    }
                }
                float Cable(float x)=>x<80?3+x*1.05f:x>420?3+(500-x)*1.05f:26+61*((x-250)/170)*((x-250)/170);
                for(int x=0;x<500;x+=10){
                    g.Strut(V(x,Cable(x),s*11.08f),V(x+10,Cable(x+10),s*11.08f),.354f,.354f,0xbbc8ce,7);
                    g.Strut(V(x,Cable(x)-.312f,s*11.08f),V(x+10,Cable(x+10)-.312f,s*11.08f),.169f,.169f,tint,5,S.Lamp);
                    if(x>10&&x<490)g.Strut(V(x,Deck(x),s*9.91f),V(x,Cable(x),s*11.07f),.069f,.069f,White,4);
                }
            }
            return g;
        }
        public static Geometry Quay(bool crossing){
            var g=new Geometry();
            g.Floor(5,0,0,10,100,Quarter.Road,S.Asphalt);
            g.Floor(.31f,.012f,0,.146f,100,0xf2ca7e);
            for(int k=-4;k<=4;k++)g.Floor(5.8f,.017f,k*8.66f,.134f,4.36f,Quarter.Line);
            if(!crossing)g.Floor(9.55f,.015f,0,.161f,98,Quarter.Line);
            for(int j=-1;j<=1;j+=2){
                float len=crossing?40:50;
                g.Box(14,-2.45f,j*(50-len*.5f),8,2.61f,len,0xc5bdb2,S.Sidewalk);
                g.Floor(17.43f,.169f,j*(50-len*.5f),.82f,len,0xd2a550);
                g.Floor(12.54f,.17f,j*(50-len*.5f),1.831f,len,0x498488);
                for(int k=0;k<3;k++)g.Box(17.836f,.16f,(k*14+15)*j,.221f,.638f,.249f,Ink);
            }
            if(crossing)return g;
            Quarter.Tree(g,15.6f,17,7.8f,3);
            Quarter.Tree(g,15.6f,-28,6.63f,0);
            int a=g.Count;
            Quarter.Lamp(g,0,0);g.Rotate(a,Pi*.5f,10.636f,0,7);
            return g;
        }
        public static Geometry Port(int id){
            var g=new Geometry();
            g.Box(26,-1.93f,0,16,2.093f,9.83f,0x906c52);
            for(int i=0;i<16;i++)g.Floor(18.53f+i,.175f,0,.958f,9.71f,i%2==1?0x996c4f:0xb98765);
            for(int j=-1;j<=1;j+=2){
                for(int k=0;k<4;k++){
                    g.Tube(19+k*4.61f,.155f,j*4.485f,.356f,.881f,Ink,8);
                    g.Tube(19+k*4.61f,.963f,j*4.485f,.365f,.099f,Gold,8);
                }
                g.Box(22.83f,.177f,j*3.101f,1.19f,4.65f,.68f,Ivory);
                g.Box(29.32f,.177f,j*3.101f,.51f,4.65f,.51f,Ivory);
            }
            g.Box(26,4.43f,0,9.04f,.463f,8.21f,Ivory,S.Matte,true);
            g.Box(26,4.868f,0,7.631f,.427f,7.537f,0x475e62);
            g.Box(26,5.286f,0,5.984f,.386f,5.881f,0x475e62);
            g.Box(22.004f,3.317f,0,.153f,1.064f,7.376f,Ink);
            int i0=g.Count;
            Letters.Word(g,new[]{"BEŞİKTAŞ","ÜSKÜDAR","ORTAKÖY","KADIKÖY"}[id],0,3.604f,-.074f,.526f,White,S.Lamp);
            g.Rotate(i0,Pi*.5f,21.927f,0,0);
            g.Tube(27,5.6f,0,.062f,3.99f,Steel);Letters.Flag(g,27,8.226f,0,1.334f);
            return g;
        }
        public static Geometry Sea(){
            var g=new Geometry();
            g.Floor(200,-1.064f,150,5200,6200,Water,S.Sea);
            // Breakwaters and the lighthouse island correspond to the marine collision circles.
            for(int i=0;i<2;i++){
                int a=g.Count;
                g.Box(34,-1.131f,0,32,1.378f,46,Concrete);
                for(int k=0;k<5;k++)g.Tube(48,-1.323f,-20+k*10,4.67f,1.604f,0x686468,7,3.29f);
                g.Tube(41,.24f,0,2.47f,6.82f,White,10,1.384f);
                g.Tube(41,5.76f,0,1.669f,1.23f,Red,10);
                g.Tube(41,7.06f,0,1.456f,1.613f,Gold,10,-1,S.Lamp);
                g.Tube(41,8.65f,0,1.73f,1.009f,Ink,10,.21f);
                g.Rotate(a,i*Pi,i*500,0,i==0?220:-202);
            }
            int first=g.Count;
            g.Tube(0,-1.65f,0,21.586f,2.45f,0x837669,20,20.36f);
            g.Box(0,.8f,0,25,4.54f,14.5f,StoneColor);
            g.Box(0,5.34f,0,25.9f,.71f,15.27f,0x985448);
            g.Box(-5,5.4f,0,10,12.68f,9,White);
            g.Box(-5,15.93f,0,10.94f,.649f,9.811f,Ink);
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k++){
                g.Panel(-5+2.35f*k,12,4.534f*j,1.078f,2.21f,Glass,S.Window);
                g.Box(-5+j*5.01f,12,k*2.273f,.06f,2.21f,1.04f,Glass,S.Window);
            }
            g.Tube(-5,18.08f,0,5.45f,4.13f,0x465653,12,3.394f);
            g.Tube(-5,22.19f,0,3.056f,2.74f,White,12);
            g.Tube(-5,24.92f,0,3.55f,3.331f,0x425864,12,.22f);
            g.Tube(-5,28.22f,0,.11f,6.15f,White);
            Letters.Flag(g,-5,31.35f,0,2.914f);
            g.Rotate(first,1.134f,346,0,-312);
            return g;
        }
        const int StoneColor=0xc69e76;

        public static Geometry Boundary(){
            var g=new Geometry();
            var rand=new Random(416);
            for(int i=0;i<2;i++){
                float a=i==0?-910:500,b=i==0?0:1210,w=b-a,mid=(a+b)/2;
                for(int j=0;j<2;j++){
                    float z=j==0?South-5:North+5;
                    g.Floor(mid,0,z,w,10,Quarter.Road,S.Asphalt);
                    g.Box(mid,-1.327f,z+(j==0?-5:5),w,2.653f,.57f,Concrete);
                }
                float x=i==0?-905:1205;
                g.Floor(x,0,150,10,2700,Quarter.Road,S.Asphalt);
                g.Box(x+(i==0?-5:5),-1.322f,150,.61f,2.653f,2700,Concrete);
                int side=i==0?-1:1;
                g.Floor(x+side*545,-.18f,150,1080,4500,0x638578);
                for(int k=0;k<110;k++){
                    float px=x+side*rand.Next(58,471),pz=rand.Next(-1570,1850),h=rand.Next(10,85);
                    g.Box(px,-.24f,pz,42,h,45,0x7c8590);
                    g.Box(px,h-.24f,pz,31,h*.19f,32,0x606b7c);
                    g.Tube(px+side*282,-.33f,pz,rand.Next(120,310),rand.Next(64,230),0x538273,8,59);
                }
            }
            return g;
        }
        public static Geometry AirportMesh(){
            var g=new Geometry();
            g.Floor(900,0,1200,600,600,0x7b856d);
            g.Floor(900,.014f,1210,95,562,0x525561,S.Asphalt);
            g.Floor(900,.015f,913,600,26,Quarter.Road,S.Asphalt);
            g.Floor(613,.016f,1213,26,574,Quarter.Road,S.Asphalt);
            g.Floor(741,.019f,1192,222,384,Concrete,S.Asphalt);
            g.Floor(1074,.019f,1305,250,298,Concrete,S.Asphalt);
            for(int i=0;i<18;i++)g.Floor(900,.038f,967+28*i,1,16,White);
            for(int s=-1;s<=1;s+=2){
                g.Floor(900+s*42,.032f,1210,.68f,556,White);
                for(int k=0;k<25;k++)g.Box(900+s*43,.034f,934+23*k,.527f,.267f,.527f,Gold,S.Lamp);
                for(int j=0;j<2;j++)for(int k=0;k<7;k++)g.Floor(900+s*(6+5*k),.032f,945+j*530,2.966f,21.681f,White);
            }
            g.Box(693,.013f,1185,80,21,270,0x364b61,S.Window);
            for(int k=0;k<18;k++){
                g.Box(693,19.36f,1057.5f+15*k,95,3.789f,14.91f,White,S.Matte,true);
                g.Box(733,0,1051+15*k,1.134f,19.94f,1.287f,White);
            }
            g.Box(693,9.243f,1185,81.019f,1.433f,271.09f,White);
            int start=g.Count;
            Letters.Word(g,"UFUK HAVALİMANI",0,12.452f,0,5.286f,Ivory,S.Lamp);
            g.Rotate(start,-Pi*.5f,733.08f,0,1185);
            g.Tube(773,.018f,1160,8.934f,49.87f,White,12,5.741f);
            g.Tube(773,49.868f,1160,6.072f,5.428f,Steel,12,11.87f);
            g.Tube(773,55.27f,1160,11.832f,6.19f,Glass,12,14.53f,S.Glass);
            g.Tube(773,61.423f,1160,15.586f,1.557f,Ivory,12,11.45f);
            g.Tube(773,62.9f,1160,.5f,12,Steel,8,.122f);
            g.Tube(773,74.78f,1160,.51f,.659f,Red,7,-1,S.Signal);
            g.Box(1073,0,1360,94,24,160,0x697d8a);
            g.Box(1073,24,1360,95.2f,2.316f,162.01f,White);
            for(int k=0;k<3;k++)g.Box(1025.918f,0,1310+50*k,.303f,19.091f,42.98f,Ink);
            return g;
        }
        public static Geometry ContainersMesh(){
            var g=new Geometry();
            g.Floor(-750,0,-1050,300,300,0x626670,S.Asphalt);
            for(int k=0;k<7;k++)g.Floor(-862+k*39,.016f,-1050,.43f,274,0xe9b24f);
            int[] colors={0x356aa0,0xb74534,0x318171,0xe1a753,0x8c989e};
            int i=0;
            foreach(var p in Containers){
                int col=colors[i++%5];
                float h=i%3==0?8.45f:4.225f;
                g.Box(p.x,.016f,p.z,12,h,4.4f,col);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<16;j++)g.Panel(p.x-5.6f+j*.75f,.167f,p.z+s*2.221f,.24f,h-.427f,Tone(col,.78f));
                    g.Box(p.x+s*6.038f,.128f,p.z,.1f,h-.286f,.13f,Steel);
                    g.Box(p.x+s*6.035f,.128f,p.z+1.164f,.096f,h-.286f,.067f,White);
                }
                if(h>6)g.Box(p.x,4.147f,p.z,12.061f,.168f,4.531f,Ink);
            }
            for(int k=0;k<3;k++){
                float x=-862+k*94;
                g.Box(x,-2,-1236,3.335f,49.448f,3.338f,0xd08b34);
                g.Box(x,37,-1223,4.284f,2.744f,93.431f,0xd69835,S.Matte,true);
                g.Box(x,33.5f,-1259,6.573f,3.523f,14.644f,Ink);
                g.Strut(V(x,47,-1236),V(x,39,-1176),.143f,.146f,Ink);
                g.Strut(V(x,47,-1236),V(x,39,-1267),.143f,.146f,Ink);
            }
            return g;
        }
        public static Geometry FoodCart(){
            var g=new Geometry();
            g.Box(0,.16f,0,2.511f,.91f,1.566f,0xce422f);
            g.Box(0,1.07f,0,2.591f,.113f,1.649f,White);
            g.Box(0,1.183f,.318f,2.347f,.733f,.714f,0x365465,S.Glass);
            for(int s=-1;s<=1;s+=2)g.Box(s*1.206f,1.07f,0,.086f,1.688f,.093f,Steel);
            g.Box(0,2.327f,0,3.212f,.536f,1.966f,Red,S.Matte,true);
            Letters.Word(g,"PAKETÇİ",0,2.453f,-.992f,.259f,Ivory,S.Lamp);
            for(int k=-5;k<=5;k++)g.Panel(k*.292f,2.077f,-.977f,.292f,.251f,k%2==0?Red:Ivory);
            g.Box(0,.457f,-.806f,2.29f,.07f,.048f,Gold);
            return g;
        }
    }
}
