using UnityEngine;
using static Kiyi.City;
namespace Kiyi
{
    public sealed partial class GameUI
    {
        int lastCard=-1;
        float cardStart;
        static readonly string[] Evidence={
            "Taksinin rota geçmişi","Emanet fişi ve kaset","Mor Kuzgun’un fotoğrafı","Aslı’nın ifadesi",
            "Kontak anahtarı","Efe’nin ifadesi","Devir dosyası","Aile arşivi"
        };
        static readonly string[] SmallGoal={
            "Taksiyi bul   /   Sahil yolunda sarı araca yaklaş.",
            "Kaseti dinle   /   Çantayı bul ve Derya’ya dön.",
            "Aslı’yı bul   /   Lale RS’i Kuzgun Motors’a götür.",
            "Doğru kutuyu seç   /   Anahtarı Aslı’ya ulaştır.",
            "Şimşek R’yi getir   /   145 saniyelik prim isteğe bağlı.",
            "Karar ver   /   Belgeleri seçtiğin kişiye ver.",
            "Efe’yle buluş   /   Kuzgun’u al ve birlikte eve dön.",
            "Kuzgun X garajında. Vitrini ve parkur rekorlarını tamamla."
        };
        void Dossier(){
            bool result=s.Page==Panel.Report;
            bool failure=result&&s.LastOutcome==Session.Outcome.Failure;
            bool chapter=result&&s.LastOutcome==Session.Outcome.Chapter;
            int color=failure?Danger:result?Aqua:Amber;
            if(lastCard!=s.Revision){lastCard=s.Revision;cardStart=Time.unscaledTime;}
            float t=Mathf.Clamp01((Time.unscaledTime-cardStart)*3.7f);
            float x=middle-477,y=142+18*Mathf.Pow(1-t,3);
            Fill(0,-H,W,H*3,Navy,.64f);
            Fill(x,y,954,527,Navy,.984f);
            Fill(x,y,954*t,4,color);
            Fill(x+589,y+34,1,454,Rim);
            int n=save.chapter;
            string title=result?s.Headline:s.Current?.Title??"Eve dönüş";
            string tag=failure?"TAKİP SONA ERDİ":chapter?"BÖLÜM TAMAMLANDI":result?"TESLİMAT TAMAMLANDI":"HİKÂYE     /     "+Evidenced(n);
            Label(x+33,y+28,521,34,tag,16,color,true);
            Label(x+30,y+66,540,59,title,42,White,true);
            string message=result?s.OutcomeLine:s.Briefing;
            Label(x+33,y+148,511,163,message,21,White,false,TextAnchor.UpperLeft,true);
            if(result){
                Label(x+33,y+300,235,46,(s.OutcomeMoney>=0?"+":"−")+Money(Mathf.Abs(s.OutcomeMoney)),28,color,true);
                if(!failure)Label(x+282,y+300,223,46,"+"+s.OutcomeXp+" XP",25,Aqua,true);
                Label(x+33,y+352,523,52,s.OutcomeExtra,16,Sub,false,TextAnchor.MiddleLeft,true);
            }else{
                Label(x+33,y+302,528,35,Evidence[n],17,Aqua,true);
                Label(x+33,y+344,515,55,SmallGoal[n],16,Sub,false,TextAnchor.MiddleLeft,true);
            }
            if(Tap(x+33,y+435,519,60,failure?"Sahile dön":"Devam et","ENTER",color))s.Resume();
            x+=618;
            Label(x,y+28,310,35,n==7?"YOLCULUK BİTTİ":"SIRADAKİ ADIM",15,Sub,true);
            for(int j=0;j<7;j++){
                int tint=j<n?Aqua:j==n?Amber:Rim;
                Fill(x+44*j,y+76,39,6,tint);
            }
            Label(x,y+98,304,75,n==7?"İki yaka, tek garaj":s.Current.Title,26,White,true,TextAnchor.MiddleLeft,true);
            Label(x,y+181,304,72,n==7?SmallGoal[7]:s.OnDuty?"Telefonundan aktif işi yönet.":s.NextInstruction,19,color,true,TextAnchor.UpperLeft,true);
            Label(x,y+247,304,48,s.TargetName,17,White,true,TextAnchor.MiddleLeft,true);
            Label(x,y+312,306,36,"SEVİYE   "+save.Level+"     /     "+save.xp+" XP",16,Sub,true);
            Bar(x,y+355,301,6,save.Level>=5?1:save.xp%200/200f);
            if(Tap(x,y+385,302,45,"Haritada gör","TAB"))Open(Panel.Map);
            if(Tap(x,y+447,302,45,"Günlük","L"))Open(Panel.Journal);
        }
        static string Evidenced(int n)=>n==7?"FİNAL":"0"+(n+1)+"   /   07";
        void Instruments(){
            var v=s.Ride;
            float x=W-299,y=587;
            Fill(x,y,273,195,Navy,.925f);
            Fill(x,y,4,195,v.Boosting?Aqua:Coral);
            Label(x+21,y+10,193,31,speedName,17,White,true);
            Right(x+175,y+10,79,31,v.Mine?"KİŞİSEL":v.Stolen?"ÇALINTI":v.Bike?"KURYE":"",12,Sub);
            int kph=Mathf.RoundToInt(s.Speed*3.6f);
            if(kph<100)Label(x+17,y+36,121,77,kph<10?"00":"0",60,Rim,true);
            Label(x+17+(kph<10?67:kph<100?33.5f:0),y+36,147,77,Num(kph),60,White,true);
            Right(x+139,y+60,114,36,speedUnit,17,Aqua);
            float fill=s.Speed/v.Info.Top;
            for(int i=0;i<26;i++){
                float h=i%5==0?16:10;
                Fill(x+21+i*9,y+126-h,6.7f,h,i<fill*26?(i>=21?Coral:Aqua):Rim);
            }
            if(!s.AtSea){
                Label(x+21,y+137,84,21,"GÖVDE",12,Sub,true);
                Bar(x+108,y+144,143,6,v.Health/100,v.Health<33?Danger:Amber);
                Label(x+21,y+162,84,21,"TAKVİYE",12,Sub,true);
                Bar(x+108,y+169,143,6,v.Boost);
            }else Label(x+21,y+138,233,41,v==s.Aircraft?"İRTİFA  /  "+Mathf.RoundToInt(v.Altitude)+" m":"DENİZ    /    km/sa",16,Sub,true);
        }
    }
}
