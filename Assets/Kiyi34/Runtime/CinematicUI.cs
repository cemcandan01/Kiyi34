using UnityEngine;
using static Kiyi.City;
using static Kiyi.Geometry;
using static Kiyi.HarbourRenderer;
namespace Kiyi
{
    public sealed partial class GameUI
    {
        float leadEntered=-10,bannerUntil;
        int previousLead=-1,announced=-1;
        string command="",stage="",navLabel="",navRange="",chapterTitle="";
        float arrow;
        static readonly string[] CutText={
            "Abi, vapurun arkasında bıraktığı ize bak. Babam hep iki kıyıyı birbirine dikiyor derdi.",
            "Dün akşam Efe dükkâna geldi. Babanın kasetçalarını arıyordu. O saatten sonra telefonu kapalı.",
            "Onu getiren taksi hâlâ Çırağan’da. Navigasyonda son adres kalmıştır. Arabayı atölyeye getir."
        };
        void Bars(){
            Fill(0,-H,W,H+58,0x050b11);Fill(0,H-58,W,H+58,0x050b11);
        }
        void Opening(){
            float time=game.IntroSeconds;
            int k=time<5?0:time<10?1:2;
            float progress=(time-k*5)/5;
            Bars();
            Label(39,0,395,58,"K I Y I    3 4       /       U F U K",15,Sub,true);
            Right(W-526,0,487,58,k==0?"BEŞİKTAŞ     /     BİR GÜN ÖNCE":k==1?"DERYA OTO     /     BUGÜN":"ÇIRAĞAN     /     SAHİL YOLU",14,White);
            if(k==0){
                float x=84+Mathf.Max(0,1-time)*32;
                Label(x,145,755,42,"B Ö L Ü M    0 1",18,Amber,true);
                Label(x+3,188,812,95,"Son müşteri",72,Navy,true);
                Label(x,184,812,95,"Son müşteri",72,White,true);
            }
            Fill(middle-406,597,812,129,Navy,.927f);
            Fill(middle-406,597,4,129,k==0?Amber:Aqua);
            Label(middle-382,608,680,28,k==0?"EFE     /     KASET  01":"DERYA     /     GELEN ARAMA",15,k==0?Amber:Aqua,true);
            Label(middle-382,638,751,74,CutText[k],21,White,false,TextAnchor.UpperLeft,true);
            for(int i=0;i<3;i++)Bar(middle-405+i*272,723,267,3,i<k?1:i>k?0:progress,i==0?Amber:Aqua);
            if(Tap(W-236,H-49,209,40,"Geç","ENTER"))game.FinishIntro();
        }
        void Meeting(){
            var lead=s.Pending;
            if(lead==null){s.Resume();return;}
            if(previousLead!=s.Revision){previousLead=s.Revision;leadEntered=Time.unscaledTime;}
            Bars();
            Label(38,0,632,58,"0"+(save.chapter+1)+"     /     "+s.Current.Title,17,Amber,true);
            Right(W-571,0,530,58,lead.Title,16,White);
            float y=467+22*Mathf.Exp(-9*(Time.unscaledTime-leadEntered));
            Fill(middle-436,y,872,264,Navy,.97f);
            Fill(middle-436,y,111,4,Coral);
            Label(middle-407,y+17,800,35,lead.Speaker,18,Aqua,true);
            Label(middle-407,y+61,814,112,lead.Line,20,White,false,TextAnchor.UpperLeft,true);
            bool alt=lead.Alternative!="";
            if(Tap(middle-408,y+187,alt?399:816,55,lead.Reply,"1",alt?Tile:Coral))Choose(false);
            if(alt&&Tap(middle+8,y+187,400,55,lead.Alternative,"2"))Choose(true);
            Label(42,H-56,610,54,"ESC     /     Daha sonra dön",15,Sub,true);
            if(save.chapter==5)Right(W-526,H-56,484,54,"Bu karar teslimatı ve finali değiştirir.",16,Amber);
        }
        public void Choose(bool second){
            if(s.Page!=Panel.Lead)return;
            if(!s.ResolveLead(second))Notice("Nihat   /   Bir daha dinle. İki iskele de anonsta geçiyor.");
            else feedbackEnd=0;
        }
        void RouteInfo(){
            command=s.NextInstruction;stage=s.StepLabel;
            if(s.Buyer>=0&&s.StorySale&&s.Heat==0)objective="0"+(save.chapter+1)+"    /    "+s.Current.Title;
            if(s.Pending!=null&&s.Free&&!s.Marker.HasValue)subtitle=s.Pending.Title;
            if(s.Rush){banner=s.Time<=s.UrgentEnd?"Süre primi     +₺5.000":"Prim süresi doldu";eta=s.Time<=s.UrgentEnd?Duration(s.UrgentEnd-s.Time):"";}
            navLabel="";navRange="";arrow=0;
            if(s.Target.HasValue&&s.Route.Count>0&&!s.AtSea&&s.Heat==0){
                float length=0;
                var prev=s.Pos;
                for(int j=0;j<s.Route.Count;j++){length+=(s.Route[j]-prev).Length;prev=s.Route[j];}
                distance=Metres(length);
                if(length>6){
                    int k=0;while(k<s.Route.Count-1&&(s.Route[k]-s.Pos).Sq<12)k++;
                    var seg=s.Route[k]-s.Pos;
                    float delta=Wrap(seg.Heading-(s.Ride?.Angle??game.Orbit.Heading));
                    float d=seg.Length;
                    if(Mathf.Abs(delta)>2.43f)navLabel="Geri dön";
                    else if(Mathf.Abs(delta)>.62f)navLabel=delta>0?"Sağa yönel":"Sola yönel";
                    else if(k+1<s.Route.Count&&d<Mathf.Max(80,s.Speed*4)){
                        delta=Wrap((s.Route[k+1]-s.Route[k]).Heading-seg.Heading);
                        navLabel=Mathf.Abs(delta)<.47f?"Düz devam et":delta>0?"Sağa dön":"Sola dön";
                        navRange=Metres(d);
                    }else navLabel="Düz devam et";
                    arrow=delta;
                }
            }
            if(announced!=save.chapter&&s.Current!=null){
                announced=save.chapter;bannerUntil=s.Time+3.6f;
                chapterTitle=s.Current.Title;
            }
        }
        void MissionPanel(){
            bool heat=s.Heat>0;
            int tint=heat?Danger:s.Service?Aqua:Amber;
            Fill(25,23,371,114,Navy,.925f);Fill(25,23,4,114,tint);
            Label(45,31,270,26,objective,16,tint,true);
            Right(302,32,74,24,stage,14,Sub);
            Label(45,59,340,35,command,21,White,true);
            Label(45,95,235,27,subtitle,16,Sub);
            Right(280,95,96,27,distance,16,White);
            if(heat){
                Bar(25,135,371,5,s.Hidden/s.CoolTime,Aqua);
                for(int i=0;i<4;i++)Fill(25+i*94,145,89,5,i<s.Heat?Danger:Rim);
                if(s.Caught>0){
                    Fill(middle-142,163,284,48,Navy,.94f);Center(middle-142,163,284,43,"YAKALANIYORSUN",17,Danger);
                    Bar(middle-142,204,284,7,s.Caught/3.5f,Danger);
                }
            }
            if(banner!=""){
                Fill(25,160,371,42,Navy,.898f);Label(44,160,239,42,banner,16,White,true);
                Right(278,160,100,42,eta,16,Amber);
            }
            if(s.Ride==s.Ship)Bar(25,135,371,5,s.Passage);
            if(navLabel!=""){
                Fill(26,500,277,50,Navy,.935f);
                var a=new Vector2(52,525);
                var f=new Vector2(Mathf.Sin(arrow),-Mathf.Cos(arrow));
                var r=new Vector2(-f.y,f.x);
                Stroke(a-f*11,a+f*11,3,Aqua);
                Stroke(a+f*12,a+f*2+r*8,3,Aqua);Stroke(a+f*12,a+f*2-r*8,3,Aqua);
                Label(78,500,148,50,navLabel,16,White,true);
                Right(215,500,75,50,navRange,16,Aqua);
            }
            if(bannerUntil>s.Time&&s.Current!=null&&!heat&&!s.OnDuty&&s.CallEnd<=s.Time){
                float v=Mathf.Clamp01((bannerUntil-s.Time)*2);
                float x=middle-185+(1-v)*36;
                Fill(x,90,370,60,Navy,.9f*v);Fill(x,148,370*v,2,Coral);
                Center(x,90,370,60,chapterTitle,26,White);
            }
        }
        void Waypoint(){
            if(!s.Target.HasValue||s.Ride==s.Ship)return;
            var p=s.Target.Value;
            float h=s.Task==Job.Flight?s.RingHeight:Height(p)+3.45f;
            var q=game.View.WorldToViewportPoint(World(p,h));
            float x=(q.x-.5f)*W,y=(.5f-q.y)*Screen.height/scale;
            bool behind=q.z<0;
            if(behind){x=-x;y=-y;}
            if(q.z<1.7f||Mathf.Abs(x)>middle-71||Mathf.Abs(y)>240){
                if((p-s.Pos).Sq<42||s.Armed)return;
                if(behind)y=180;
                var d=new Vector2(x,y).normalized;
                if(d.sqrMagnitude<.1f)d=Vector2.up;
                var pos=new Vector2(middle,H*.5f)+d*Mathf.Min((middle-80)/Mathf.Max(.01f,Mathf.Abs(d.x)),198/Mathf.Max(.01f,Mathf.Abs(d.y)));
                if(pos.x<330&&pos.y>470)pos.y=465;
                var side=new Vector2(-d.y,d.x);
                Fill(pos.x-19,pos.y-19,38,38,Navy,.85f);
                Stroke(pos+d*10,pos-d*5+side*9,4,Amber);Stroke(pos+d*10,pos-d*5-side*9,4,Amber);
                return;
            }
            x+=middle;y+=H*.5f+Mathf.Sin(s.Time*3)*3;
            if(x<394&&y<204||x>W-276&&y<212||x<320&&y>475)return;
            Fill(x-47,y-27,94,26,Navy,.93f);Center(x-47,y-27,94,26,distance,15,Amber);
            Stroke(new Vector2(x-10,y+3),new Vector2(x,y+13),4,Amber);
            Stroke(new Vector2(x+10,y+3),new Vector2(x,y+13),4,Amber);
        }
    }
}
