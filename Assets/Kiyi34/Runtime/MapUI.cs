using UnityEngine;
using static Kiyi.City;
using static Kiyi.Geometry;
namespace Kiyi
{
    public sealed partial class GameUI
    {
        const int MapL=-990,MapR=1290,MapB=-1280,MapT=1580;
        const int MW=MapR-MapL,MH=MapT-MapB;
        static Texture2D MakeMap(){
            int w=MW/3,h=MH/3;
            var pixels=new Color32[w*h];
            for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                int x=MapL+3*i,z=MapB+3*j;
                int color=0x204258;
                if(x>=West-10&&x<=City.East+10&&z>=South-10&&z<=North+10){
                    var p=new Point(x,z);
                    if(Strait(x)){
                        if(Mathf.Abs(z-Bridge(z))<=10)color=0x82939d;
                        if((p-new Point(346,-312)).Sq<22*22)color=0xe2c485;
                    }else if(Airport(p)){
                        color=Mathf.Abs(x-900)<46?0x71848a:0x3d555b;
                        if(Mathf.Abs(x-900)<3&&z%32<16)color=0xc8d4ce;
                    }else if(Yard(p))color=0x46515a;
                    else if(Mathf.Abs(x-Snap(x))<=10||Mathf.Abs(z-Snap(z))<=10)color=0x627584;
                    else if(x>10&&x<490)color=0x999890;
                    else if(Park(Centre(x),Centre(z)))color=0x315a50;
                    else color=0x1a2b38;
                }
                pixels[j*w+i]=RGB(color);
            }
            var result=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
            result.SetPixels32(pixels);result.Apply(true,true);return result;
        }
        struct MapFrame
        {
            public Rect rect;
            public float x,z,k;
            public Vector2 Locate(Point p)=>new Vector2(rect.x+(p.x-x)*k,rect.yMax-(p.z-z)*k);
            public Point Position(Vector2 p)=>new Point(x+(p.x-rect.x)/k,z+(rect.yMax-p.y)/k);
            public bool Contains(Vector2 q,float margin)=>q.x>=rect.x+margin&&q.x<rect.xMax-margin&&q.y>=rect.y+margin&&q.y<rect.yMax-margin;
        }
        static int SiteColor(int id)=>id==2?Coral:id<7?(id>=3&&id<=5?Danger:Aqua):id==7?Coral:id==8?Amber:id<14?0x84cef9:id==14?Danger:White;
        void Pin(Vector2 p,string id,int tint,float radius){
            Fill(p.x-radius-1,p.y-radius-1,2*radius+2,2*radius+2,Navy);
            Fill(p.x-radius,p.y-radius,2*radius,2*radius,tint);
            Center(p.x-radius,p.y-radius,2*radius,2*radius,id,Mathf.CeilToInt(radius*1.1f),Navy);
        }
        void Chart(MapFrame m,bool large){
            var r=m.rect;
            if(draw){
                GUI.color=Color.white;
                GUI.DrawTextureWithTexCoords(r,atlas,new Rect((m.x-MapL)/MW,(m.z-MapB)/MH,r.width/m.k/MW,r.height/m.k/MH));
            }
            Vector2 origin=m.Locate(s.Pos);
            Vector2 lastPos=origin;
            foreach(var point in s.Route){
                Vector2 p=m.Locate(point);
                if(m.Contains(lastPos,1)){
                    var q=p;
                    if(!m.Contains(q,1)){
                        var a=lastPos;var b=q;
                        for(int j=0;j<9;j++){var c=(a+b)*.5f;if(m.Contains(c,2))a=c;else b=c;}
                        q=a;
                    }
                    Stroke(lastPos,q,large?4:3,Aqua);
                }
                lastPos=p;
            }
            hover=-1;
            for(int i=0;i<Sites.Length;i++){
                var p=m.Locate(Sites[i].P);
                if(!m.Contains(p,large?9:7))continue;
                if(large&&(mouse-p).sqrMagnitude<148)hover=i;
                if(!large&&i==7&&(p-origin).sqrMagnitude<140)continue;
                if(large)Pin(p,mapTags[i],SiteColor(i),9);
                else if((p-origin).sqrMagnitude>136)Pin(p,mapTags[i],SiteColor(i),7.4f);
            }
            if(s.Own!=null&&s.Ride!=s.Own){
                var own=m.Locate(s.Own.Pos);
                if(m.Contains(own,7))Pin(own,"K",Aqua,7);
            }
            foreach(var police in s.Cops){
                var p=m.Locate(police.Officer?.Pos??police.Pos);
                if(!police.Disabled&&m.Contains(p,5))Fill(p.x-4,p.y-4,8,8,(int)(s.Time*5)%2==0?Danger:Blue);
            }
            foreach(var rival in s.Rivals){
                if(rival.Down||rival.Officer||!rival.Hostile)continue;
                var p=m.Locate(rival.Pos);if(m.Contains(p,4))Fill(p.x-3,p.y-3,6,6,Danger);
            }
            if(s.Target.HasValue){
                var p=m.Locate(s.Target.Value);
                if(!large){
                    var d=p-origin;
                    float k=Mathf.Max(Mathf.Abs(d.x)/(r.width*.5f-9),Mathf.Abs(d.y)/(r.height*.5f-9));
                    if(k>1)p=origin+d/k;
                }
                int accent=s.Marker.HasValue?Coral:Amber;
                if(large){
                    float radius=13+Mathf.Sin(Time.unscaledTime*3)*1.6f;
                    for(int j=0;j<4;j++){
                        var a=new Vector2(j==0?1:j==2?-1:0,j==1?1:j==3?-1:0);
                        var b=new Vector2(-a.y,a.x);
                        Stroke(p+a*radius,p+b*radius,5,Navy);
                        Stroke(p+a*radius,p+b*radius,2.5f,accent);
                    }
                }
                Fill(p.x-6,p.y-6,12,12,Navy);Fill(p.x-4,p.y-4,8,8,accent);
            }
            float heading=s.Ride?.Angle??game.Orbit.Heading;
            var f=new Vector2(Mathf.Sin(heading),-Mathf.Cos(heading));
            var side=new Vector2(-f.y,f.x);
            Stroke(origin+f*9,origin-f*5-side*5,4,Navy);Stroke(origin+f*9,origin-f*5+side*5,4,Navy);
            Stroke(origin+f*8,origin-f*4-side*4,3,White);Stroke(origin+f*8,origin-f*4+side*4,3,White);
            Fill(origin.x-2,origin.y-2,4,4,White);
        }
        void MiniMap(){
            float zoom=s.AtSea?.342f:s.Speed>30?.511f:.762f;
            const float w=267,h=181,x=31,y=561;
            Fill(x-5,y-5,w+10,h+45,Navy,.937f);
            Chart(new MapFrame{rect=new Rect(x,y,w,h),x=s.Pos.x-w/(2*zoom),z=s.Pos.z-h/(2*zoom),k=zoom},false);
            Label(x+6,y+h+6,w-74,23,District(s.Pos),16,White,true);
            Right(x,y+h+6,w-6,23,"TAB",14,Aqua);
            Fill(x+w-27,y+5,22,22,Navy,.87f);Center(x+w-27,y+5,22,22,"K",13,White);
        }
        void Map(){
            Box("İKİ YAKA     /     GPS","İstanbul",1090,766);
            float x=left+29,y=top+122;const float ht=612;
            const float ratio=ht/MH;
            var m=new MapFrame{rect=new Rect(x,y,MW*ratio,ht),x=MapL,z=MapB,k=ratio};
            Chart(m,true);
            bool targetHover=s.Target.HasValue&&(m.Locate(s.Target.Value)-mouse).sqrMagnitude<170;
            if(s.Target.HasValue){
                Fill(x+386,top+27,585,61,Tile);
                Fill(x+386,top+27,4,61,s.Marker.HasValue?Coral:Amber);
                Label(x+406,top+30,548,25,s.NextInstruction,15,Sub,true);
                Label(x+406,top+53,548,33,s.TargetName,19,White,true);
            }
            if(click&&m.rect.Contains(mouse)){
                click=false;ev.Use();
                if(targetHover){s.Resume();return;}
                if(hover>=0){s.Mark(Sites[hover].P,Sites[hover].Name);return;}
                var p=m.Position(mouse);
                if(Wall(p,.45f)&&!s.AtSea)p=s.Roads.Nearest(p);
                s.Mark(p,District(p));return;
            }
            x+=524;
            Label(x,y,472,26,targetHover?"Hedefe devam et":hover>=0?Sites[hover].Name:"Bir yer seç veya haritaya tıkla",18,White,true);
            for(int i=0;i<Sites.Length;i++){
                float bx=x+(i/9)*251,by=y+46+(i%9)*47;
                if(Tap(bx,by,242,40,hints[i],mapTags[i],hover==i?SiteColor(i):0)){
                    s.Mark(Sites[i].P,Sites[i].Name);return;
                }
                Fill(bx,by,4,40,SiteColor(i));
            }
            if(Tap(x,y+490,493,52,s.Marker.HasValue?"Özel işareti kaldır":"Rotaya devam et","",s.Marker.HasValue?Coral:Aqua,s.Marker.HasValue||s.Target.HasValue))s.Unmark();
            Label(x,y+556,500,55,s.Marker.HasValue?"Turuncu işaret senin seçimin. Kaldırınca görev rotasına dönersin.":"Sarı işaret hedefi, turkuaz çizgi rotayı gösterir. Harita kuzeye sabitlenmiştir.",16,Sub,false,TextAnchor.MiddleLeft,true);
        }
    }
}
