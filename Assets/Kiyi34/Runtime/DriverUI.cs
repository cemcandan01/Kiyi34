using UnityEngine;
using static Kiyi.City;
using static Kiyi.Geometry;
using static Kiyi.HarbourRenderer;

namespace Kiyi
{
    public sealed partial class GameUI
    {
        string results="",cash,level,vitals,objective,subtitle,tip,banner,eta,distance,speedName,speedUnit,perf,clock;
        int lastRevision=-1;
        float repaintAt,statsAt;
        void Stats(){
            if(Time.unscaledTime>=statsAt||perf==null){
                statsAt=Time.unscaledTime+.45f;
                var t=game.Timing;
                if(t.Running)results="20 sn test   /   "+Duration(FrameSample.Duration-t.Elapsed)+" kaldı     •     F8  İptal";
                else if(t.Complete)results=$"{t.AverageFps:F1} FPS    /    P50 {t.Median:F1} ms    /    P99 {t.P99:F1} ms    /    33 ms üzeri {t.OverBudget}    /    F8  Kapat";
                else results="F8    /    20 saniyelik sürüş testi";
                perf=game.Fps.ToString("0")+" FPS     /     EN UZUN "+game.Milliseconds.ToString("0.0",tr)+" ms     /     "+game.Harbour.Draws+" ÇİZİM     /     "+(save.low?"AKICI":"DETAYLI");
            }
            Fill(middle-294,116,588,33,Navy,.96f);
            Center(middle-294,116,588,33,results,14,game.Timing.Complete?Amber:Sub);
            if(game.Timing.Running)Bar(middle-294,149,588,4,game.Timing.Elapsed/FrameSample.Duration);
            Fill(middle-291,H-36,582,31,Navy,.96f);
            Center(middle-291,H-36,582,31,perf,14,Aqua);
        }
        string Hint(){
            if(s.Ride==s.Ship)return "F    Geçişi tamamla";
            if(s.Ride==s.Aircraft)return "Shift    Yüksel      Ctrl    Alçal      Boşluk    İniş";
            if(s.AtSea)return "F    İskelede in      R    En yakın iskele";
            if(s.Heat>0)return s.Ride==null?"Shift    Koş      B    Darbe modu      T    Sağlık":"Boşluk    El freni      Shift    Takviye";
            if(s.ServiceNear())return !s.CorrectRide?"Göreve uygun araca bin":s.Speed>3.2f?"Teslimat için yavaşla":s.Loaded?"E    Teslim et":"E    Teslim al";
            var pick=s.ClosestMini(3.5f);
            if(pick>=0&&s.Ride==null)return "E    1/64 modelini al   /   "+Spec.All[(int)Session.Shelf[pick].Car].Name;
            int site=s.SiteNear(8);
            var vehicle=s.Nearby();
            string f=vehicle==null?"":!s.CanTake(vehicle)?"Sv. "+vehicle.Info.Tier+"   "+vehicle.Info.Name:
                "F    "+(vehicle.Role==Role.Street&&!vehicle.Stolen?"Al  /  ":"Bin  /  ")+vehicle.Info.Name;
            if(site>=0&&s.Speed<4){
                string e=site==s.Buyer?"E    Teslim et":site==7?"E    İşler":site==17?"E    Tedavi":site==13?"":"E    "+Sites[site].Name;
                if(site<7&&s.Buyer!=site&&Sites[site].Kind==SiteType.Dealer)e="Alıcı    /    "+Sites[site].Name;
                return f!=""&&e!=""?f+"      "+e:f+e;
            }
            if(f!="")return f;
            var n=s.Neighbour();
            if(n!=null)return "E    "+Session.Names[n.Id%Session.Names.Length]+" ile konuş"+(n.Robbed?"":"      G    Kapkaç");
            if(s.Ride!=null)return s.Speed<3?"F    İn      J    İşler      C    Kamera":"";
            if(s.Armed)return "Sol tık    Darbe      B    Kapat";
            return "J    Telefon      Sağ fare    Bakış      H    Tuşlar";
        }
        void ReadHud(){
            if(Time.unscaledTime<repaintAt&&lastRevision==s.Revision)return;
            lastRevision=s.Revision;repaintAt=Time.unscaledTime+.10f;
            cash=Money(save.money);
            level="SV. "+levels[save.Level]+"     /     "+(save.Level==5?"USTA":(save.xp%200)+" / 200 XP");
            vitals="CAN   "+Mathf.CeilToInt(s.Player.Health)+"       T   ×"+save.medkits;
            int mins=(int)(save.clock*1.5f+720)%1440;
            clock=(mins/60).ToString("00")+":"+(mins%60).ToString("00")+(s.Wet>.22f?"   /   Yağmur":"");
            objective=s.OnDuty?s.JobName:s.Buyer>=0?"Teslimat":s.Marker.HasValue?"Özel rota":s.Current==null?"Serbest sürüş":"0"+(save.chapter+1)+"    /    "+s.Current.Title;
            subtitle=s.TargetName;
            if(s.Ride==s.Ship){objective="Şehir Hatları";subtitle=Sites[9+s.FerryEnd].Name;}
            else if(s.Task==Job.Flight)subtitle+="   /   Hedef "+s.RingHeight+" m";
            if(s.Heat>0&&s.Task!=Job.Flight){
                objective="TAKİP     /     "+s.Heat;
                subtitle=s.Hidden>0?"Gözden kayboldun":"Devriyeler peşinde";
            }
            distance=s.Target.HasValue&&s.Ride!=s.Ship?Metres((s.Pos-s.Target.Value).Length):"";
            tip=Hint();
            banner="";eta="";
            if(s.Service&&s.Loaded){
                banner="Kalite  %"+(int)s.Quality+"       Seri  ×"+save.cleanStreak;
                eta=s.Deadline>s.Time?Duration(s.Deadline-s.Time):"Prim bitti";
            }else if(s.Race){
                banner=s.RaceStart<0?"İlk kapıyı geç":"Kalan süre";
                eta=Duration(s.RaceStart<0?s.Limit:s.RaceStart+s.Limit-s.Time);
            }
            var v=s.Ride;
            if(v!=null){
                speedName=v.Info.Name;
                speedUnit=v==s.Aircraft?Mathf.RoundToInt(v.Altitude)+" m":v.Special?"km/sa":v.Speed<-.48f?"R    km/sa":s.Speed<.4f?"N    km/sa":(1+Mathf.Min(5,(int)(s.Speed/10)))+"    km/sa";
            }
        }
        void Guide(){
            if(!s.Target.HasValue||s.Ride==s.Ship)return;
            Point p=s.Target.Value;
            float ground=s.Task==Job.Flight?s.RingHeight:Height(p)+3.7f;
            var q=game.View.WorldToViewportPoint(World(p,ground));
            if(q.z<2||q.x<.024f||q.x>.976f||q.y<.135f||q.y>.88f)return;
            float x=q.x*W,y=H*.5f+(.5f-q.y)*Screen.height/scale;
            if(y<146||y>H-127)return;
            Fill(x-46,y-26,92,26,Navy,.89f);Center(x-46,y-26,92,26,distance,15,Amber);
            var a=new Vector2(x,y+12);
            Stroke(new Vector2(x-9,y+3),a,4,Amber);Stroke(new Vector2(x+9,y+3),a,4,Amber);
        }
        void Hud(){
            if(!draw)return;
            ReadHud();Guide();
            if(s.Flash>0)Fill(0,0,W,H,Danger,s.Flash*.58f);
            if(s.Wet>.08f&&!save.low){
                for(int j=0;j<41;j++){
                    float x=(j*79.143f+82*Time.time)%W;
                    float y=(j*257.11f+Time.time*(780+32*(j%4)))%H;
                    Fill(x,y,1.22f,12,White,s.Wet*.221f);
                }
            }
            Fill(26,24,363,89,Navy,.92f);
            Fill(26,24,5,89,s.Heat>0?Danger:Coral);
            Label(47,32,315,31,objective,20,White,true);
            Label(47,65,242,31,subtitle,16,s.Heat>0?Danger:Aqua,true);
            Right(283,65,86,31,distance,15,Amber);
            if(s.Heat>0){
                Bar(26,109,363,4,s.Hidden/s.CoolTime,Aqua);
                for(int j=0;j<4;j++)Fill(26+j*92,119,87,6,j<s.Heat?Danger:Rim);
                if(s.Caught>0){
                    Fill(middle-142,163,284,48,Navy,.9f);
                    Center(middle-142,163,284,43,"YAKALANIYORSUN",17,Danger);
                    Bar(middle-142,204,284,7,s.Caught/3.5f,Danger);
                }
            }
            if(banner!=""){
                Fill(26,134,363,44,Navy,.889f);Label(43,134,247,44,banner,16,White,true);
                Right(268,134,102,44,eta,16,Amber);
            }
            if(s.Ride==s.Ship)Bar(26,109,363,5,s.Passage);
            Fill(W-274,24,248,126,Navy,.90f);
            Label(W-256,32,219,26,level,15,Sub,true);
            Bar(W-255,60,211,4,save.Level>=5?1:(save.xp%200)/200f);
            Label(W-256,68,215,36,cash,25,White,true);
            Label(W-256,105,204,27,vitals,15,White,true);
            Bar(W-255,135,211,5,s.Player.Health*.01f,s.Player.Health>33?Aqua:Danger);
            Fill(W-174,156,148,31,Navy,.76f);
            Center(W-174,156,148,31,clock,14,White);
            MiniMap();
            if(s.Ride!=null){
                float x=W-277;
                Fill(x,612,251,170,Navy,.921f);
                Label(x+17,621,218,27,speedName,16,Sub,true);
                Label(x+13,647,142,77,Num(Mathf.RoundToInt(s.Speed*3.6f)),62,White,true);
                Right(x+131,674,103,39,speedUnit,17,Aqua,true);
                if(!s.AtSea){
                    Label(x+16,721,74,23,"GÖVDE",12,Sub,true);
                    Bar(x+94,729,137,6,s.Ride.Health/100,s.Ride.Health<33?Danger:Amber);
                    Label(x+16,746,74,23,"TAKVİYE",12,Sub,true);
                    Bar(x+94,754,137,6,s.Ride.Boost);
                }else Label(x+16,721,219,44,s.Ride==s.Aircraft?"HAVA    /    km/sa":"DENİZ    /    km/sa",14,Sub,true);
            }
            if(s.Armed){
                float x=middle,y=H*.5f;
                var aim=s.Aim(game.Orbit.Heading);
                if(aim!=null){
                    var p=game.View.WorldToViewportPoint(World(aim.Pos,Height(aim.Pos)+1.144f));
                    if(p.z>0&&p.x>0&&p.x<1&&p.y>0&&p.y<1){x=p.x*W;y=H*.5f+(.5f-p.y)*Screen.height/scale;}
                    Bar(x-31,y-34,62,5,aim.Health*.01f,Danger);
                }
                int c=s.HitMark>0?Danger:White;
                Fill(x-14,y,10,2,c);Fill(x+5,y,10,2,c);Fill(x,y-14,2,10,c);Fill(x,y+5,2,10,c);
                Bar(middle-73,669,146,6,s.Energy/100);
            }
            int toy=s.ClosestMini(33);
            if(toy>=0&&s.Heat==0){
                Fill(W-274,198,248,56,Navy,.912f);
                Center(W-274,198,248,26,"1 / 64     •     VİTRİN",14,Amber);
                Center(W-274,222,248,26,Session.Shelf[toy].Place,15,White);
            }
            if(s.CallEnd>s.Time){
                Fill(middle-239,30,478,75,Navy,.934f);
                Label(middle-222,34,444,67,s.Call,16,White,true,TextAnchor.MiddleCenter,true);
            }
            if(s.MessageEnd>s.Time){
                Fill(middle-286,683,572,41,Amber,.98f);
                Center(middle-282,683,564,41,s.Message,16,Navy);
            }
            if(tip!=""){
                Fill(middle-278,731,556,38,Navy,.952f);
                Center(middle-274,731,548,38,tip,16,White);
            }
        }
    }
}
