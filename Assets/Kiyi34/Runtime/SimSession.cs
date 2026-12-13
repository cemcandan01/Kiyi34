using System;
using System.Collections.Generic;
using static System.Math;
using static Kiyi.City;

namespace Kiyi
{
    public enum Panel { Playing, Title, Pause, Phone, Intro, Story, Map, Shop, Tuner, Talk, Heist, Crossing, Report, Help, Reset, Journal, Settings, Paint, Shelf, Lead }
    public enum Job { None, Meals, Cargo, Taxi, Favor, Depot, Sprint, Circuit, Flight }
    public sealed partial class Session
    {
        public const float Pi=(float)PI;
        public readonly Routes Roads=new Routes();
        public readonly List<Vehicle> Vehicles=new List<Vehicle>(620);
        public readonly List<Person> Walkers=new List<Person>(256);
        public readonly List<Person> Rivals=new List<Person>(16);
        public readonly List<Vehicle> Cops=new List<Vehicle>(6);
        public readonly List<Point> Route=new List<Point>(64);
        public readonly Vehicle[] Boats=new Vehicle[4];
        public readonly Profile Save;
        readonly Random rand=new Random(34014);
        public readonly Person Player=new Person(new Point(4,70),-1,0);
        public Vehicle Ride,Own,Scooter,Aircraft,Ship,Stash;
        public Person Contact;
        public Panel Page=Panel.Title;
        public Point Pos=>Ride==null?Player.Pos:Ride.Pos;
        public float Floor=>Ride!=null&&Ride.Model==Model.Aircraft?Ride.Altitude:Ride!=null&&Ride.Special?-.68f:Height(Pos);
        public float Time,CameraYaw,Wet,Night,Shake,Flash,Warning,NextRoute;
        public float Speed=>Ride==null?0:Ride.Velocity.Length;
        public int Heat,MoneyDelta,SoundId,SoundVersion,Revision;
        public bool Dirty,Armed;
        public string Message="",Call="",Headline="",TargetName="";
        public float MessageEnd,CallEnd;
        public Point? Marker,Target;
        public string MarkerName;
        public int Buyer=-1,Bag=-1,PortIndex;
        public Job Task;
        public bool OnDuty=>Task!=Job.None;
        public bool Free=>!OnDuty&&Heat==0&&Buyer<0&&Purse==0;
        public bool AtSea=>Ride!=null&&Ride.Special;
        public bool CanTake(Vehicle v)=>v.Mine||v.Bike||v.Stolen||v.Info.Tier<=Save.Level;
        public Session(Profile profile=null){
            Save=profile!=null&&profile.Valid()?profile:new Profile();
            SeedCity();SpawnCrew();RefreshTarget();Daylight();
        }
        public void Notify(string text,float seconds=2.55f){Message=text;MessageEnd=Time+seconds;}
        public void Speak(string text,float seconds=5){Call=text;CallEnd=Time+seconds;}
        public void Sfx(int n){SoundId=n;SoundVersion++;}
        public void Show(Panel p){Page=p;Revision++;}
        public void Resume(){Show(Panel.Playing);RefreshTarget();}
        public void Mark(Point p,string name){Marker=p;MarkerName=name;Resume();Notify(name+" işaretlendi");}
        public void Unmark(){Marker=null;Resume();}
        public void Checkpoint(){
            if(Own!=null&&Own.Record!=null)Own.Record.health=Own.Health;
            Dirty=true;
        }
        public void Pay(int money,int xp,string reason,bool clean=false){
            int level=Save.Level;
            if(clean){
                Save.cleanStreak++;Save.bestStreak=Max(Save.bestStreak,Save.cleanStreak);
                money+=Min(5,Save.cleanStreak-1)*350;
            }
            Save.money+=money;Save.xp+=xp;MoneyDelta=money;
            Checkpoint();
            Notify(reason+"   +₺"+money.ToString("N0")+"   +"+xp+" XP",4);
            if(Save.Level>level)Speak("SEVİYE "+Save.Level+"   •   "+Unlocks(Save.Level),5);
            Sfx(3);
        }
        public static string Unlocks(int level){
            switch(level){
                case 1:return "Serçe 84, Sarı 34, Kırlangıç 90";
                case 2:return "Lale RS ve Poyraz 4x4";
                case 3:return "Şimşek R ve Liman Müzayede";
                case 4:return "Kuzgun X";
                default:return "Yakamoz S";
            }
        }
        Vehicle Add(Model m,Role role,Point p,float angle=0){
            var c=new Vehicle(m,role,p,angle);Vehicles.Add(c);return c;
        }
        public Vehicle CallCar(Point p,float angle){
            if(Own!=null)Vehicles.Remove(Own);
            Own=null;
            if(Save.selected<0)return null;
            Own=Add((Model)Save.selected,Role.Owned,p,angle);
            Own.Record=Save.Current;Own.Health=Max(1,Own.Record.health);
            return Own;
        }
        public void Enter(Vehicle c){
            if(Ride!=null&&Ride!=c&&Ride.Mine)Ride.Record.health=Ride.Health;
            Ride=c;CameraYaw=c?.Angle??Player.Angle;Armed=false;Revision++;NextRoute=0;
        }
        void SeedCity(){
            var types=new[]{Model.Serce,Model.Taxi,Model.Serce,Model.Kirlangic,Model.Lale,Model.Poyraz,Model.Simsek,Model.Kuzgun,Model.Yakamoz};
            for(int x=West;x<=East;x+=100)for(int z=South;z<North;z+=100){
                if(Strait(x)||x==0&&z==0||x>=600&&z>=900||x<=-600&&z< -900)continue;
                int side=rand.Next(2)*2-1;
                if(x==0||x==West)side=1;
                if(x==500||x==East)side=-1;
                var park=new Point(x+7.2f*side,z+rand.Next(20,81));
                if(!Wall(park,1.1f))Add(types[rand.Next(types.Length)],Role.Street,park,side>0?0:Pi);
                if(rand.Next(100)<57){
                    var n=new Person(new Point(x-side*9.55f,z+rand.Next(15,85)),Walkers.Count,1+rand.Next(4));
                    n.Angle=rand.Next(2)*Pi;n.HomeZ=z+50;n.Walk=rand.Next(12);
                    Walkers.Add(n);
                }
            }
            Scooter=Add(Model.Courier,Role.Work,Sites[7].P-new Point(1,0));
            Add(Model.Taxi,Role.Street,new Point(6.7f,95));
            Add(Model.Serce,Role.Street,new Point(-7,36),Pi);
            Add(Model.Lale,Role.Street,new Point(-155,207),Pi*.5f);
            Add(Model.Simsek,Role.Street,new Point(555,407),Pi*.5f);
            Add(Model.Kuzgun,Role.Street,new Point(755,-493),Pi*.5f);
            Add(Model.Yakamoz,Role.Street,new Point(645,-793),Pi*.5f);
            Walkers.Add(new Person(new Point(-7.5f,76),Walkers.Count,2){Wait=20});
            CallCar(new Point(4,60),0);
            for(int i=0;i<4;i++){
                var p=Sites[9+i].P;int side=p.x<250?1:-1;
                Boats[i]=Add(Model.Launch,Role.Marine,p+new Point(side*15,-9),side*Pi/2);
            }
            Aircraft=Add(Model.Aircraft,Role.Flight,Sites[13].P);
            Ship=Add(Model.Ferry,Role.Passenger,new Point(52,-51),Pi/2);
            for(int i=0;i<130;i++){
                var n=Roads.Nodes[rand.Next(Roads.Nodes.Count)];
                if(n.Links.Count==0||Airport(n.P)||Yard(n.P))continue;
                var b=n.Links[rand.Next(n.Links.Count)];
                if(Airport(b.P)||Yard(b.P))continue;
                var f=(b.P-n.P).Unit;
                Point pos=n.P+f*rand.Next(14,85)+f.Right*3.5f;
                if((pos-Pos).Sq<3600||Wall(pos,1))continue;
                bool open=true;
                foreach(var other in Vehicles)if((other.Pos-pos).Sq<36){open=false;break;}
                if(open){
                    var c=Add(types[rand.Next(6)],Role.Traffic,pos,f.Heading);
                    c.From=n;c.To=b;c.Cruise=rand.Next(10,18);c.Velocity=f*c.Cruise;
                }
            }
        }
        public Vehicle Nearby(){
            if(Ride!=null)return null;
            if((Pos-Aircraft.Pos).Sq<64)return Aircraft;
            int i=SiteNear(8);
            if(i>=9&&i<=12)return Boats[i-9];
            Vehicle best=null;float d=20.25f;
            for(int k=0;k<Vehicles.Count;k++){
                var c=Vehicles[k];
                if(c.Role==Role.Traffic||c.Role==Role.Police||c.Special)continue;
                float sq=(Pos-c.Pos).Sq;
                if(sq<d){d=sq;best=c;}
            }
            return best;
        }
        public int SiteNear(float radius=7){
            int nearest=-1;float d=radius*radius;
            for(int i=0;i<Sites.Length;i++){
                float q=(Pos-Sites[i].P).Sq;
                if(q<d){d=q;nearest=i;}
            }
            return nearest;
        }
        public Person Neighbour(){
            if(Ride!=null)return null;
            Person near=null;float d=15;
            foreach(var n in Walkers){
                float r=(n.Pos-Pos).Sq;
                if(!n.Down&&r<d&&n.Flee<=Time){near=n;d=r;}
            }
            return near;
        }
        public void ToggleRide(){
            if(Ride!=null){
                if(AtSea){LeaveSpecial();return;}
                if(Speed>2.9f){Notify("İnmek için yavaşla");return;}
                var f=Ride.Forward;
                for(int i=0;i<4;i++){
                    var spot=Pos+(i<2?f.Right*1.92f:f*3.05f)*(i%2==0?-1:1);
                    if(Wall(spot,.39f))continue;
                    Player.Pos=spot;Player.Angle=Ride.Angle;Ride.Stop();Enter(null);Checkpoint();Sfx(1);return;
                }
                Notify("Kapılar sıkıştı. Biraz ilerle.");return;
            }
            var c=Nearby();
            if(c==null){Notify("Park edilmiş araca yaklaş");return;}
            if(c.Special){TakeSpecial(c);return;}
            if(Pending!=null&&Current.Car==(int)c.Model&&c.Role==Role.Street){Notify("Önce ipucuna git   /   "+Pending.Title);return;}
            if(!CanTake(c)){Notify(c.Info.Name+"   •   Seviye "+c.Info.Tier+" gerekli");return;}
            Enter(c);Sfx(1);
            if(c.Role==Role.Street&&!c.Stolen){
                Abandon();Marker=null;
                if(Stash!=null)Stash.Stolen=false;
                c.Stolen=true;Stash=c;
                Passenger=false;UrgentEnd=0;
                if(Bag<0)Buyer=BuyerFor(c);
                Pursuit(Min(3,c.Info.Tier));Notify("Araç çalındı   •   "+c.Info.Name);
                if(Save.chapter==4&&StorySale){
                    UrgentEnd=Time+145;
                    Speak("Usta   /   Şimşek’i 145 saniyede getirirsen üstüne 5.000 TL veririm.",6);
                }
            }else if(c==Scooter){
                if(CourierJob&&!Loaded&&(Pickup-Scooter.Pos).Sq<1)Load();
                else if(Free)Notify("J  •  Kurye işi seç");
            }
            RefreshTarget();
        }
        public void Recover(){
            if(AtSea){RecoverSpecial();return;}
            if(Heat>0&&Speed>3){Notify("Yola dönmek için dur");return;}
            var p=Pos;
            if(Strait(p.x))p.z=Bridge(p.z);
            else if(Abs(p.x-Snap(p.x))<Abs(p.z-Snap(p.z)))p.x=Snap(p.x);
            else p.z=Snap(p.z);
            if(Wall(p,1.3f))p=Roads.Nearest(p);
            if(Ride!=null){Ride.Stop();Ride.Lift=0;Ride.Pos=p;Ride.Angle=Strait(p.x)?Pi/2:0;CameraYaw=Ride.Angle;}
            else Player.Pos=p;
            Revision++;Notify("Yola döndün");
        }
        public void Use(){
            if(AtSea){LeaveSpecial();return;}
            if(Speed>3.2f){Notify("Önce yavaşla");return;}
            if(Heat>0){Notify("Önce takibi bitir");return;}
            if(InteractStory())return;
            if(ServiceNear()){Serve();return;}
            if(Ride==null&&Collect(ClosestMini(3.5f)))return;
            int i=SiteNear(8);
            if(i==Buyer&&Buyer>=0){CompleteSale();return;}
            if(i>=0){
                var s=Sites[i];
                switch(s.Kind){
                    case SiteType.Market:Show(Panel.Shop);return;
                    case SiteType.Home:Show(Own==null?Panel.Shop:Panel.Tuner);return;
                    case SiteType.Shop:
                        if(Ride!=null){Notify("Önce araçtan in");return;}
                        BeginPuzzle(i);return;
                    case SiteType.Ferry:
                        if(Ride!=null){Notify("Yolcu iskelesine yaya gel");return;}
                        PortIndex=i-9;Show(Panel.Crossing);return;
                    case SiteType.Food:Show(Panel.Phone);return;
                    case SiteType.Clinic:Heal(true);return;
                    case SiteType.Sprint:case SiteType.Circuit:
                        if(Free)Accept(s.Kind==SiteType.Sprint?Job.Sprint:Job.Circuit);else Notify("Önce mevcut işi bitir");
                        return;
                }
            }
            var n=Neighbour();
            if(n!=null){Contact=n;n.Wait=Time+6;Show(Panel.Talk);return;}
            Notify(i>=0?Sites[i].Name:"J  •  Telefon     TAB  •  Harita");
        }
        void Daylight(){
            Night=Bound(.5f-.68f*(float)Cos(Save.clock*Pi/480),0,1);
            Wet=Bound(((float)Sin(Save.clock*.021f-2)-.57f)*3,0,1);
        }
        public void Step(Controls input,float dt){
            if(Page!=Panel.Playing)return;
            Time+=dt;Save.clock=(Save.clock+dt)%960;Daylight();
            Shake*=Max(0,1-9*dt);Flash=Max(0,Flash-dt);
            if(AtSea)Pilot(input,dt);
            else if(Ride!=null){
                Handling.Integrate(Ride,input,dt,Wet);
                float impact=Handling.MoveBody(Ride,dt);
                if(Ride.Mine)Save.odometer+=Speed*dt*.001f;
                Impact(impact);
            }
            else {
                var f=Point.Forward(input.Heading);
                var motion=f*input.Gas+f.Right*input.Steer;
                if(motion.Sq>1)motion=motion.Unit;
                float speed=input.Boost?9:5.7f;
                Player.Pos=Slide(Player.Pos,motion*(speed*dt),.38f);
                float moving=motion.Length;
                Player.Motion=Approach(Player.Motion,moving,dt*8);
                Player.Dash=Approach(Player.Dash,input.Boost&&moving>.15f?1:0,dt*6);
                if(moving>.1f)Player.Angle=Wrap(Player.Angle+Wrap(motion.Heading-Player.Angle)*Min(1,dt*19));
                Player.Walk=Wrap(Player.Walk+dt*(12.6f+Player.Dash*4.72f)*Player.Motion);
                if(Armed)Player.Angle=input.Heading;
            }
            Traffic(dt);if(Page!=Panel.Playing)return;
            Combat(input,dt);if(Page!=Panel.Playing)return;
            Hunt(dt);if(Page!=Panel.Playing)return;
            DriveJobs(dt);if(Page!=Panel.Playing)return;
            if(Passenger)FamilyDialogue(dt);
            if(Buyer>=0&&!NeedPassenger&&Heat==0&&!AtSea&&Speed<2.4f&&(Bag>=0||Ride==Stash)&&(Pos-Sites[Buyer].P).Sq<20)CompleteSale();
            if(Time>=NextRoute)RefreshTarget();
        }
        static Point Slide(Point p,Point d,float radius){
            var q=p;q.x+=d.x;if(!Wall(q,radius))p=q;
            q=p;q.z+=d.z;if(!Wall(q,radius))p=q;
            return p;
        }
    }
}
