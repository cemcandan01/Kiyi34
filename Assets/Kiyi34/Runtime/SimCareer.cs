using System;
using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    public sealed partial class Session
    {
        public sealed class Chapter
        {
            public string Title,Brief,End;
            public int Car,Shop,Destination;
            public Chapter(string title,int car,int shop,int dest,string intro,string ending){
                Title=title;Car=car;Shop=shop;Destination=dest;Brief=intro;End=ending;
            }
        }
        public static readonly Chapter[] Story={
            new Chapter("Son müşteri",2,-1,0,
                "Efe dün gece sarı bir taksiyle atölyeme geldi. Sonra başka bir arabaya bindi. Taksi hâlâ Çırağan’da. Onu bana getir, navigasyona bir bakayım.",
                "Efe’nin son durağı Karaca Döviz. Koltuğun altında adı yazılı bir emanet fişi var."),
            new Chapter("Emanet",-1,3,0,
                "Karaca’daki çantayı almamız gerek. Dükkâna yaya gel. Çantayı alınca sahile dön, kepengi sana açarım.",
                "Çantadan mor bir otomobil fotoğrafı çıktı. Arkasında tek bir kelime var. Kuzgun."),
            new Chapter("Karşı kıyı",4,-1,1,
                "Aslı, Efe’yi kimin götürdüğünü biliyor. Lale RS’i bul ve Kuzgun Motors’a teslim et.",
                "O Kuzgun’u baban toplamıştı. Efe aracı müzayededen önce kurtarmak için borçlanmış."),
            new Chapter("Kayıp anahtar",-1,4,1,
                "Babanın emanet kutusu Körfez Antika’da. Efe onu açamadan çıkmak zorunda kaldı. Kutuyu Aslı’ya getir.",
                "Kutunun içinde bir kontak anahtarı ve bir ses kaydı var. Efe fısıldıyor. “Beni Yıldız’a götürüyorlar.”"),
            new Chapter("Ustanın borcu",6,-1,6,
                "Yıldız’daki usta Efe’nin borcuna karşılık bir Şimşek R kabul etti. Kuzeydeki atölyeye götür. Bu sefer kardeşin seni bekliyor.",
                "Efe güvende. Şimdi bir tek müzayede salonundaki evrakları almamız kaldı."),
            new Chapter("Son teklif",-1,5,0,
                "Bu akşam Liman Müzayede’de son teklif alınacak. Belgeler kasada. Dosyayı Derya’ya ulaştır.",
                "Evraklar doğru. Kuzgun hâlâ sizin. Efe, babanın arabasını sakladıkları yeri gönderdi."),
            new Chapter("Eve dönüş",7,-1,0,
                "Abi, babam o arabada ikimize de koltuk ayırmış. Son bir kez direksiyona geç. Ortaköy’de bekliyorum. Birlikte Derya’ya gidelim.",
                "Torpidoda eski bir kaset var. Çocukken motor sesi çıkardığınız o günün kaydı. Bu kez sahile beraber çıkıyorsunuz. Kuzgun artık garajında.")
        };
        public Chapter Current=>Save.chapter<Story.Length?Story[Save.chapter]:null;
        public string Objective=>Pending!=null?Pending.Action:Current==null?"Serbest sürüş":Current.Car>=0?Spec.All[Current.Car].Name+" bul":Sites[Current.Shop].Name+" soygunu";
        public Point Pickup,Drop;
        public string DropName="",PickupName="";
        public int Fare,Limit,GateIndex;
        public float Quality,Deadline,RaceStart=-1;
        public bool Loaded;
        public bool CourierJob=>Task==Job.Meals||Task==Job.Cargo;
        public bool Race=>Task>=Job.Sprint;
        public int RaceId=>(int)Task-(int)Job.Sprint;
        public Point Gate=>Races[RaceId][GateIndex];
        public float RingHeight=>Task==Job.Flight?GateY[GateIndex]:0;
        public bool Service=>CourierJob||Task==Job.Taxi||Task==Job.Favor;
        public bool CorrectRide=>Task==Job.Favor||Ride!=null&&(Task==Job.Taxi?Ride.Mine:Ride==Scooter);
        public bool ServiceNear()=>Service&&((Loaded?Drop:Pickup)-Pos).Sq<81;
        public string JobName=>JobNames[(int)Task];
        public static readonly string[] JobNames={"Serbest sürüş","Sıcak teslimat","Kargo","Taksi","Emanet","Depo kontratı","Çırağan sprinti","Üç köprü","Boğaz hava turu"};
        public float PuzzlePhase,PuzzleCentre,PuzzleWidth;
        public int PuzzleHits,PuzzleMiss,PuzzleShop;
        public int Needed=>PuzzleShop-1;
        public float Needle=>1-Abs(PuzzlePhase%2-1);
        readonly float[] Cooldown=new float[7];
        Vehicle storyCar,raceCar;
        public void Abandon(){
            Task=Job.None;Loaded=false;GateIndex=0;RaceStart=-1;Marker=null;
            raceCar=null;Quality=100;NextRoute=0;
        }
        public bool Accept(Job job){
            if(!Free||AtSea||job==Job.None||job==Job.Flight)return false;
            if(job==Job.Taxi&&(Ride==null||!Ride.Mine))return false;
            if((job==Job.Sprint||job==Job.Circuit)&&(Ride==null||!Ride.Mine&&!Ride.Bike))return false;
            if(job==Job.Favor&&(Contact==null||Contact.Helped))return false;
            Abandon();Task=job;Quality=100;
            if(Race){
                raceCar=Ride;Limit=job==Job.Sprint?104:265;
                Notify("İlk kapıdan geç   •   "+Limit+" sn");
            }else if(job==Job.Depot) {
                if(CrewLeft==0)SpawnCrew();
                Speak("Deniz  /  Yenikapı’da ekibimizi sıkıştırdılar. Depo sahasını temizle. Ücret ₺12.000.");
            }else{
                var origin=CourierJob?Scooter.Pos:Pos;
                int pick=-1;float best=float.MaxValue;
                for(int i=0;i<Stops.Length;i++){
                    float d=(Stops[i]-origin).Sq;
                    if(d<best){best=d;pick=i;}
                }
                bool first=CourierJob&&Save.packages==0;
                Pickup=first?Scooter.Pos:Stops[pick];
                PickupName=first?"Paket motoru":StopNames[pick];
                int goal=rand.Next(Stops.Length);
                for(int j=0;j<Stops.Length;j++){
                    int k=(goal+j)%Stops.Length;
                    if((Stops[k]-Pickup).Sq<10000)continue;
                    if((job==Job.Meals||job==Job.Favor)&&((Stops[k]-Pickup).Sq>580*580||(Stops[k].x>250)!=(Pickup.x>250)))continue;
                    goal=k;break;
                }
                if(goal==pick)goal=(pick+1)%Stops.Length;
                Drop=Stops[goal];DropName=StopNames[goal];
                Roads.Plan(Pickup,Drop,Route);var prev=Pickup;float metres=0;
                foreach(var point in Route){metres+=(point-prev).Length;prev=point;}
                Limit=45+(int)(metres/(job==Job.Meals?10:12));
                Fare=job==Job.Taxi?3100+(int)metres*3:job==Job.Favor?1800:(job==Job.Meals?2000:3200)+(int)metres*2;
                if(job==Job.Favor){Contact.Helped=true;Load();}
                else if(first&&Ride==Scooter)Load();
                else Notify(CourierJob&&Ride!=Scooter?"Turuncu kutulu motora bin":"İşaretli noktada E ile teslim al");
            }
            Resume();return true;
        }
        void Load(){
            Loaded=true;Deadline=Time+Limit;Sfx(2);
            Speak((Task==Job.Taxi?"Yolcu bindi. ":"Paket sende. ")+DropName+"   •   ₺"+Fare+" + prim");
            RefreshTarget();
        }
        void Serve(){
            if(!CorrectRide){Notify(Task==Job.Taxi?"Kendi aracına bin":"Paket motoruna dön");return;}
            if(!Loaded){Load();return;}
            int tip=Time<=Deadline?700:0;
            int pay=(int)(Fare*(.55f+.0045f*Quality))+tip;
            bool clean=Quality>=95&&tip>0;
            if(!clean)Save.cleanStreak=0;
            if(Task==Job.Taxi)Save.fares++;else if(Task==Job.Favor)Save.errands++;else Save.packages++;
            Pay(pay,Task==Job.Favor?30:45,Task==Job.Taxi?"Yolcu indi":"Teslim edildi",clean);
            Abandon();RefreshTarget();
        }
        void DriveJobs(float dt){
            if(Service&&Loaded&&CorrectRide&&Ride!=null){
                Quality=Max(0,Quality-dt*(Ride.Brake&&Speed>12?10:Abs(Ride.Slip)>6?6:0));
            }
            if(!Race)return;
            if(Ride!=raceCar||Heat>0&&Task!=Job.Flight){
                Abandon();Notify("Yarış sona erdi");return;
            }
            if(RaceStart>=0&&Time>RaceStart+Limit){Abandon();Notify("Süre doldu. J ile tekrar dene.");return;}
            if((Gate-Pos).Sq>(Task==Job.Flight?28*28:10*10)||Task==Job.Flight&&Abs(Ride.Altitude-RingHeight)>26)return;
            if(GateIndex==0)RaceStart=Time;
            GateIndex++;Sfx(2);
            if(GateIndex==Races[RaceId].Length){
                float t=Time-RaceStart;int i=RaceId;
                bool record=Save.records[i]==0||Save.records[i]>t;
                if(record)Save.records[i]=t;
                Pay(i==0?6400:i==1?18500:18000,i==2?120:75,(record?"Yeni rekor  ":"Finiş  ")+t.ToString("F2")+" sn");
                Abandon();
            }
            RefreshTarget();
        }
        int BuyerFor(Vehicle v){
            if(Current!=null&&Current.Car==(int)v.Model)return Current.Destination;
            return v.Info.Tier>=3?1:v.Info.Tier>=2?6:0;
        }
        public void BeginPuzzle(int i){
            if(Pending!=null&&Current.Shop==i){Notify("Önce ipucuna git   /   "+Pending.Title);return;}
            if(Bag>=0||Buyer>=0){Notify("Önce teslimatı bitir");return;}
            if(Cooldown[i]>Time){Notify("Kapalı   •   "+(int)(Cooldown[i]-Time)+" sn");return;}
            if(Save.Level<Sites[i].Tier){Notify("Seviye "+Sites[i].Tier+" gerekli");return;}
            Abandon();PuzzleShop=i;PuzzleHits=PuzzleMiss=0;PuzzlePhase=0;
            PuzzleWidth=.31f-(i-3)*.035f;PuzzleCentre=.6f;Show(Panel.Heist);
        }
        public void Rhythm(float dt){
            if(Page==Panel.Heist)PuzzlePhase+=dt*(.96f+.1f*PuzzleHits+.09f*(PuzzleShop-3));
        }
        public void Beat(){
            if(Page!=Panel.Heist)return;
            if(Abs(Needle-PuzzleCentre)<=PuzzleWidth*.5f){
                PuzzleHits++;PuzzleCentre=PuzzleCentre>.5f?.24f:.74f;PuzzlePhase=0;Sfx(2);
            }else{PuzzleMiss++;Sfx(4);}
            if(PuzzleHits>=Needed||PuzzleMiss>=3)EndPuzzle(PuzzleHits>=Needed);
        }
        public void EndPuzzle(bool success){
            if(success){
                Bag=PuzzleShop;
                Buyer=Current!=null&&Current.Shop==Bag?Destination:Bag==4?1:0;
                Notify("Çanta sende. Aracına dön.");
            }else Notify("Çanta içeride kaldı");
            Pursuit(PuzzleShop-1);Resume();
        }
        void CompleteSale(){
            if(Heat>0||Buyer<0)return;
            if(NeedPassenger){Notify("Önce Ortaköy’de Efe’yi al");return;}
            bool theft=Bag<0;
            if(theft&&(Ride==null||Ride!=Stash)){Notify("Teslim edilecek araca bin");return;}
            var ch=Current;
            bool success=StorySale;
            bool bonus=Rush&&Time<=UrgentEnd;
            int pay=theft?(int)(Ride.Info.Tier*9000*(.52f+.0048f*Ride.Health)):11000*Sites[Bag].Tier;
            if(success)pay+=7500;
            if(bonus)pay+=5000;
            Passenger=false;UrgentEnd=0;
            int xp=success?(Save.chapter==6?200:100):60;
            var pos=Sites[Buyer].P-new Point(0,13);
            if(theft){
                Save.sales++;
                Stash.Stolen=false;Stash.Stop();
                Stash.Pos=Vacancy();Stash.Angle=0;Stash.Health=100;
                Stash=null;
                if(success&&Save.chapter==6){Save.cars[7].owned=true;Save.selected=7;}
                Enter(CallCar(pos,Pi));
            }else{
                Save.heists++;Cooldown[Bag]=Time+150;Bag=-1;
                if(Ride!=null){Ride.Pos=pos;Ride.Angle=Pi;Ride.Stop();CameraYaw=Pi;}
            }
            if(Ride==null){Player.Pos=pos;Player.Angle=Pi;CameraYaw=Pi;}
            if(success)Save.chapter++;
            Buyer=Stash==null?-1:BuyerFor(Stash);storyCar=null;Marker=null;
            int old=Save.Level;
            Pay(pay,xp,"Teslim edildi");
            Headline=success?(Save.chapter==7?"Eve dönüş":ch.Title):"Teslimat tamamlandı";
            string result=success&&Save.chapter==7?FinalLine:success&&Save.chapter==6&&Save.trustMaster?
                "Usta kâğıtları karşılaştırdı. İmza sahte. Efe, Kuzgun’u sakladıkları yeri öğrendi. Ortaköy’de seni bekliyor.":ch?.End;
            if(bonus)result+="   Süre primi dahil (+₺5.000).";
            LastOutcome=success?Outcome.Chapter:Outcome.Delivery;
            OutcomeMoney=pay;OutcomeXp=xp;
            OutcomeLine=success?result:"Ödeme hesabında. Sıradaki işi telefondan seç.";
            OutcomeExtra=old<Save.Level?"Seviye "+Save.Level+" açıldı. "+Unlocks(Save.Level):
                success&&Save.chapter==7?"Kuzgun X artık garajında.":"Kazancın hesabına geçti.";
            Show(Panel.Report);RefreshTarget();
        }
        Point Vacancy(){
            for(int j=0;j<80;j++){
                var p=Roads.Nodes[rand.Next(Roads.Nodes.Count)].P+new Point(7,30);
                if(Wall(p,1.3f)||Airport(p)||Yard(p)||(Pos-p).Sq<120*120)continue;
                bool ok=true;foreach(var v in Vehicles)if((v.Pos-p).Sq<49){ok=false;break;}
                if(ok)return p;
            }
            return new Point(7,135);
        }
        public void RefreshTarget(){
            NextRoute=Time+.28f;Target=null;TargetName="";
            if(Race){Target=Gate;TargetName="Kapı "+(GateIndex+1)+" / "+Races[RaceId].Length;}
            else if(Ride==Ship){Target=Sites[9+FerryEnd].P;TargetName=Sites[9+FerryEnd].Name;}
            else if(Marker.HasValue){Target=Marker;TargetName=MarkerName;if((Pos-Marker.Value).Sq<25)Marker=null;}
            else if(Heat==0){
                if(Service){
                    if(!CorrectRide){Target=Task==Job.Taxi?Own.Pos:Scooter.Pos;TargetName=Task==Job.Taxi?"Kendi aracın":"Kurye motoru";}
                    else{Target=Loaded?Drop:Pickup;TargetName=Loaded?DropName:PickupName;}
                }else if(Task==Job.Depot){Target=Sites[14].P;TargetName="Yenikapı  /  "+CrewLeft+" kişi";}
                else if(Buyer>=0){
                    bool need=Bag<0&&Ride!=Stash;
                    Target=need?Stash.Pos:NeedPassenger?Leads[6].P:Sites[Buyer].P;
                    TargetName=need?Stash.Info.Name:NeedPassenger?Leads[6].Title:Sites[Buyer].Name;
                }else if(Pending!=null){
                    Target=Pending.P;TargetName=Pending.Title;
                }else if(Current!=null){
                    if(Current.Shop>=0){Target=Sites[Current.Shop].P;TargetName=Sites[Current.Shop].Name;}
                    else{
                        if(storyCar==null||(int)storyCar.Model!=Current.Car){
                            float min=float.MaxValue;
                            foreach(var v in Vehicles)if(v.Role==Role.Street&&(int)v.Model==Current.Car&&(v.Pos-Pos).Sq<min){
                                storyCar=v;min=(v.Pos-Pos).Sq;
                            }
                        }
                        if(storyCar!=null){Target=storyCar.Pos;TargetName=storyCar.Info.Name;}
                    }
                }else if(Own!=null&&Ride!=Own){Target=Own.Pos;TargetName="Kendi aracın";}
            }
            Route.Clear();if(!Target.HasValue)return;
            if(AtSea)Route.Add(Target.Value);else Roads.Plan(Pos,Target.Value,Route);
        }
    }
}
