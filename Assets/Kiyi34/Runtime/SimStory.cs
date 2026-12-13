using static Kiyi.City;
using static System.Math;
namespace Kiyi
{
    public sealed partial class Session
    {
        public enum Outcome {Delivery,Chapter,Failure}
        public Outcome LastOutcome;
        public string OutcomeLine="",OutcomeExtra="";
        public int OutcomeMoney,OutcomeXp;
        // A lead is persisted when the player resolves it, not when the conversation opens.
        public sealed class Lead
        {
            public readonly Point P;
            public readonly string Title,Action,Speaker,Line,Reply,Alternative;
            public readonly int Skin;
            public Lead(int x,int z,int skin,string title,string action,string who,string line,string reply,string alternate=""){
                P=new Point(x,z);Skin=skin;Title=title;Action=action;Speaker=who;
                Line=line;Reply=reply;Alternative=alternate;
            }
        }
        public static readonly Lead[] Leads={
            null,
            new Lead(-32,149,-1,"Çırağan Parkı","Banktaki kaseti incele","EFE   /   KASET 01",
                "Abi, babamın arabasını satmışlar. Evrakta benim imzam varmış. O gün beraber vapurdaydık, hatırlasana. Karaca’da bıraktığım çantada fotoğrafı var.",
                "Kaseti al"),
            new Lead(488,-66,4,"Üsküdar Rıhtımı","Aslı ile konuş","ASLI",
                "Fotoğraftaki mor Kuzgun’u kim boyadı sanıyorsun? Efe buraya kadar geldi. Onu götürenin adını öğrenmek istiyorsan önce şu Lale’yi atölyeme getir.",
                "Anlaştık"),
            new Lead(621,-209,1,"Antikacı sokağı","Nihat ile konuş","NİHAT",
                "Baban anahtarı bana emanet etti. Kutunun üstünde en sevdiği hattın iki iskelesi yazıyor. Kasetteki anonsu dinle… “Vapurumuz Beşiktaş’tan kalkıp Üsküdar’a gider.” Hangi kutu?",
                "Beşiktaş • Üsküdar","Ortaköy • Kadıköy"),
            null,
            new Lead(-360,808,2,"Yıldız kavşağı","Efe’yi dinle","EFE",
                "Derya bize yardım etti, biliyorum. Ama satış kâğıdının altında onun da imzası var. Belgeleri ona mı götüreceğiz, yoksa burada ustaya mı bırakacağız?",
                "Derya’yı dinle","Ustaya güven"),
            new Lead(11,638,2,"Ortaköy sahili","Efe’yle buluş","EFE",
                "Anahtarı sekiz yıl cebimde taşıdım. Şimdi elim titriyor. Direksiyona sen geçer misin? Arabayı bul, sonra beni buradan al. Son virajı birlikte dönelim.",
                "Burada bekle")
        };
        public Lead Pending=>Current==null||((Save.leads>>Save.chapter)&1)!=0?null:Leads[Save.chapter];
        public int Destination=>Save.chapter==5&&Save.trustMaster?6:Current?.Destination??-1;
        public bool LeadReady=>Pending!=null&&Free&&Ride==null&&(Pos-Pending.P).Sq<16;
        public float UrgentEnd;
        public bool Passenger;
        float together;
        int lineIndex;
        void FamilyDialogue(float dt){
            if(!Passenger||!FamilyCar||Ride!=Stash||Heat>0||Speed<2||CallEnd>Time||lineIndex>=3)return;
            together+=dt;
            if(together<3.5f)return;
            together=0;
            string line=lineIndex==0?"Efe   /   Şu torpido hâlâ takılıyor. Açmak için sol köşesine bastırırdın, hatırlıyor musun?":
                lineIndex==1?"Sen   /   İçinde hep aynı kaset. Babam şarkıyı sararken biz motor sesi çıkarırdık.":
                Save.trustMaster?"Efe   /   Usta aradı. Tabelayı sipariş etmiş. Bu kez ikimizin de adı var.":
                "Efe   /   Derya aradı. Kasetin sonunu dinleyin, dedi. Beraber dinleyelim mi?";
            Speak(line,5.5f);lineIndex++;
        }
        // The actor stays near the landmark, even if the player stands right on its centre.
        public Point InteractionSpot(Lead lead){
            var offset=lead.P-Pos;
            if(Ride!=null||offset.Sq>=1.45f*1.45f)return lead.P;
            float heading=offset.Sq<.01f?Player.Angle:offset.Heading;
            for(int j=0;j<8;j++){
                var p=Pos+Point.Forward(heading+((j+1)/2)*(j%2==0?-1:1)*Pi*.25f)*1.45f;
                if(Clear(Pos,p,.41f))return p;
            }
            return lead.P;
        }
        public bool FamilyCar=>Save.chapter==6&&Stash!=null&&Stash.Model==Model.Kuzgun&&Buyer==0&&Bag<0&&Pending==null;
        public bool NeedPassenger=>FamilyCar&&!Passenger;
        public bool PickUpBrother=>NeedPassenger&&Ride==Stash&&Heat==0&&(Pos-Leads[6].P).Sq<64;
        public bool StorySale=>Current!=null&&Pending==null&&Buyer==Destination&&
            (Bag>=0?Bag==Current.Shop:Stash!=null&&(int)Stash.Model==Current.Car);
        public bool Rush=>Save.chapter==4&&StorySale&&UrgentEnd>0;
        public string DeliveryNote=>NeedPassenger?"Efe’yi Ortaköy’den al.":Sites[Buyer].Name+" seni bekliyor. Kapıdan yavaşça gir.";
        public string Briefing {
            get{
                if(Pending!=null)return Save.chapter==1?"Emanet fişinin arkasında bir çizim var. Çırağan Parkı’ndaki çeşmenin doğusunu işaret ediyor. Bankı yaya olarak incele.":
                  Save.chapter==2?"Aslı karşı kıyıda seni bekliyor. Beşiktaş’tan vapura bin veya köprüyü geç. Üsküdar rıhtımında Aslı ile konuş.":
                  Save.chapter==3?"Körfez Antika’ya gitmeden önce Nihat’ı bul. Hangi kutuyu aradığını sadece o biliyor.":
                  Save.chapter==5?"Efe, Yıldız’daki kavşakta. Dosyayı kime teslim edeceğinize birlikte karar verin.":
                  "Efe seni Ortaköy’de bekliyor. Önce onunla konuş.";
                if(Save.chapter==5&&Save.trustMaster)return "Liman Müzayede’deki evrakları al. Efe’ye söz verdiğin gibi dosyayı Yıldız Otomotiv’e götür.";
                if(Save.chapter==6)return "Kuzgun X’i bul. Takip bittikten sonra Ortaköy’den Efe’yi al. Son durak Derya Oto.";
                return Current?.Brief??FinalLine;
            }
        }
        public string FinalLine=>Save.trustMaster?
            "Usta evrakları teslim etti. Dükkânın kepengi ilk kez ikinizin adına açıldı. Efe, babanın kasetini takıyor. Bu sefer direksiyon onda.":
            "Derya, sahte satıştan şüphelenip babanın arabasını kendi parasıyla geri almış. Efe kaseti takıyor. Çocukken motor sesi çıkardığınız o kaydın sonuna babanız bir şey eklemiş. “Yol ikinizin.”";
        public bool ResolveLead(bool alternate=false){
            var lead=Pending;
            if(Page!=Panel.Lead||!LeadReady||alternate&&lead.Alternative=="")return false;
            if(Save.chapter==3&&alternate){
                Sfx(4);return false;
            }
            if(Save.chapter==5)Save.trustMaster=alternate;
            Save.leads|=1<<Save.chapter;
            Marker=null;storyCar=null;
            Checkpoint();Resume();Sfx(2);
            Speak(Save.chapter==5?(alternate?"Efe   /   Dosyayı ustaya bırakacağız.":"Efe   /   Peki, Derya’ya bir şans daha verelim."):
                Save.chapter==6?"Efe   /   Arabayı alınca burada dur. Birlikte gideceğiz.":Current.Brief,7);
            return true;
        }
        bool InteractStory(){
            if(PickUpBrother){
                Passenger=true;together=0;lineIndex=0;Sfx(1);Marker=null;Speak("Efe   /   Ön koltuk boş mu? Hadi, eve dönelim.",5);
                RefreshTarget();return true;
            }
            if(Pending==null||!Free||(Pos-Pending.P).Sq>=16)return false;
            if(Ride!=null){Notify("İn ve işarete yürü.");return true;}
            Player.Angle=(InteractionSpot(Pending)-Pos).Heading;
            Player.Motion=Player.Dash=0;Armed=false;
            Show(Panel.Lead);Sfx(2);return true;
        }
        public string NextInstruction {
            get{
                if(Ride==Ship)return "Karşı kıyıya geç";
                if(Heat>0&&Task!=Job.Flight)return Hidden>0?"Gözden uzak kal":"Takipten kurtul";
                if(Race)return Task==Job.Flight?"Uçuş halkasından geç":"Sıradaki kapıdan geç";
                if(Marker.HasValue)return "İşaretlediğin noktaya git";
                if(Service)return !CorrectRide?Task==Job.Taxi?"Kendi aracına bin":"Kurye motoruna bin":
                    Loaded?Task==Job.Taxi?"Yolcuyu bırak":"Paketi teslim et":Task==Job.Taxi?"Yolcuyu al":"Paketi al";
                if(Task==Job.Depot)return "Depoya git";
                if(Buyer>=0){
                    if(Bag<0&&Ride!=Stash)return "Teslimat aracına dön";
                    if(NeedPassenger)return "Efe’yi arabaya al";
                    return Bag>=0?"Çantayı teslim et":"Garaja yavaşça gir";
                }
                if(Pending!=null)return Pending.Action;
                if(Current==null)return Own==null||Ride==Own?"J ile yeni iş seç":"Aracına dön";
                if(Current.Car>=0)return Target.HasValue&&(Pos-Target.Value).Sq<20&&Ride==null?"F ile aracı al":"Aracı bul";
                return Ride==null?"İçeri gir ve E’ye bas":"Dükkân önünde in";
            }
        }
        public string StepLabel {
            get{
                if(Current==null||OnDuty||Marker.HasValue||Buyer>=0&&!StorySale)return "";
                int total=(Leads[Save.chapter]==null?3:4)+(Save.chapter==6?1:0);
                int step=Pending!=null?1:Buyer<0?total-(Save.chapter==6?3:2):Heat>0?total-(Save.chapter==6?2:1):NeedPassenger?total-1:total;
                return step+" / "+total;
            }
        }
    }
}
