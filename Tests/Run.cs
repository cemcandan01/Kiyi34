using System;
using System.Collections.Generic;
using System.Diagnostics;
using static System.Math;
using static Kiyi.City;
using Kiyi;

class Run
{
    static int checks;
    static void Check(bool condition,string why){
        checks++;if(!condition)throw new Exception(why);
    }
    static Session Start(){
        var s=new Session();s.Resume();return s;
    }
    static void At(Session s,Point p){
        if(s.Ride!=null){s.Ride.Pos=p;s.Ride.Stop();}else s.Player.Pos=p;
        s.RefreshTarget();
    }
    static void Sim(Session s,float seconds,Controls c=default){
        for(int i=0;i<Round(seconds*120)&&s.Page==Panel.Playing;i++)s.Step(c,Handling.Dt);
    }
    static void Graph(){
        var s=Start();var points=new List<Point>(Stops);
        foreach(var site in Sites)points.Add(site.P);
        foreach(var lead in Session.Leads)if(lead!=null)points.Add(lead.P);
        var route=new List<Point>();var bad=0;
        foreach(var a in points)foreach(var b in points){
            if((a-b).Sq<1)continue;
            var prev=a;
            if(!s.Roads.Plan(a,b,route))bad++;
            foreach(var p in route){
                if(!Clear(prev,p,.44f)){
                    if(bad<6)Console.WriteLine("Blocked "+a+" -> "+b+" at "+prev+" / "+p);
                    bad++;break;
                }
                prev=p;
            }
            Check((prev-b).Sq<1,"End point "+b);
        }
        Console.WriteLine("Routes: "+points.Count*(points.Count-1)+" | bad: "+bad);
        Check(bad==0,"Unreachable destinations");
        foreach(var car in s.Vehicles)if(!car.Special)Check(!Wall(car.Pos,car.Radius),"Spawn "+car.Pos);
        foreach(var e in s.Rivals)Check(!Wall(e.Pos,.4f),"Invalid crew position "+e.Pos);
    }
    static void Drive(){
        var v=new Vehicle(Model.Serce,Role.Owned,new Point(8,650),Session.Pi/2);
        v.Velocity=new Point(19,0);Handling.MoveBody(v,.15f);
        Check(v.Pos.x>10&&Height(v.Pos)>.1f,"Curb");
        v.Pos=new Point(-89,-350);v.Angle=Session.Pi/4;v.Velocity=new Point(21,21);
        Handling.MoveBody(v,.04f);
        Check(v.Velocity.Length>=20,"Tangential velocity");
        v.Angle=0;v.Pos=default;v.Velocity=new Point(0,30);
        var other=new Vehicle(Model.Serce,Role.Street,new Point(0,4));
        Handling.Collide(v,other);
        Check(other.Speed>10&&v.Speed>10,"Momentum transfer");
        Check(Abs(other.Speed+v.Speed-30)<.001,"Linear momentum");
        var control=new Controls{Gas=1};
        foreach(Model m in new[]{Model.Courier,Model.Serce,Model.Yakamoz}){
            v=new Vehicle(m,Role.Owned,default);
            for(int i=0;i<720;i++)Handling.Integrate(v,control,Handling.Dt,0);
            Console.WriteLine(m+" 6s: "+(v.Speed*3.6f).ToString("F2")+" km/h");
            Check(v.Speed>25&&v.Speed<=v.Info.Top+.5f,"Acceleration");
            for(int i=0;i<900;i++)Handling.Integrate(v,new Controls{Gas=-1},Handling.Dt,0);
            Check(v.Speed>=-10.51f&&v.Speed<0,"Reverse");
        }
    }
    static void Jobs(){
        var s=Start();
        Check(s.Save.money==800&&s.Ride==null&&s.Own==null,"Starting conditions");
        Check(!s.Save.Buy(1)&&!s.Accept(Job.Taxi),"Money gate");
        Check(s.Accept(Job.Meals),"Offer");
        Sim(s,.94f,new Controls{Gas=1,Steer=1});
        s.ToggleRide();
        Check(s.Ride==s.Scooter&&s.Loaded,"Scooter from spawn");
        for(int i=0;i<3;i++){
            if(!s.Loaded){At(s,s.Pickup);s.Use();}
            At(s,s.Drop);s.Use();
            Check(s.Save.packages==i+1,"Package count");
            if(i<2)Check(s.Accept(Job.Cargo),"Cargo offer");
        }
        Check(s.Save.Buy(1),"First purchase");
        s.Enter(s.CallCar(Sites[8].P,0));
        Check(s.Accept(Job.Taxi),"Passenger call");
        At(s,s.Pickup);s.Use();At(s,s.Drop);s.Use();
        Check(s.Save.fares==1&&s.Save.bestStreak==4,"Taxi payment");
        s.Save.money+=20000;Check(s.Save.Upgrade(0)&&s.Save.Current.motor==1,"Tune");
        Check(s.Save.Buy(2)&&s.Save.Current.motor==0,"Separate upgrades");
        var next=new Session(s.Save);Check(next.Own.Model==Model.Taxi&&next.Save.Count==2,"Resume");
        At(next,next.Vehicles.Find(v=>v.Model==Model.Kuzgun).Pos);next.ToggleRide();
        Check(next.Ride==null,"Level restriction");
    }
    static void Story(){
        var s=Start();
        for(int i=0;i<7;i++){
            s.Unmark();s.Enter(null);s.RefreshTarget();
            if(s.Pending!=null){
                At(s,s.Pending.P);s.Use();Check(s.Page==Panel.Lead,"Lead "+i);
                var spot=s.InteractionSpot(s.Pending);
                Check((spot-s.Pos).Sq>1.9f&&Clear(s.Pos,spot,.41f),"Conversation spacing "+i);
                if(i==3)Check(!s.ResolveLead(true)&&s.Pending!=null,"Wrong locker");
                Check(s.ResolveLead()&&s.Pending==null,"Unlock "+i);
            }
            if(s.Current.Shop<0){
                At(s,s.Target.Value);s.ToggleRide();
                Check(s.Ride!=null&&(int)s.Ride.Model==s.Current.Car,"Chapter vehicle "+i);
            }else{
                At(s,s.Target.Value);s.Use();
                Check(s.Page==Panel.Heist,"Shop "+i);
                for(int j=0;j<1500&&s.Page==Panel.Heist;j++){
                    s.Rhythm(.0125f);if(Abs(s.Needle-s.PuzzleCentre)<.045f)s.Beat();
                }
            }
            Check(s.Buyer==s.Current.Destination&&s.Heat>0,"Buyer "+i);
            int k=0;foreach(var c in s.Cops)c.Pos=new Point(-900,1500-100*k++);
            Sim(s,8.6f);
            Check(s.Heat==0,"Escape "+i);
            if(i==6){
                At(s,Sites[0].P);Sim(s,.05f);Check(s.Save.chapter==6&&s.NeedPassenger,"Wait for brother");
                At(s,Session.Leads[6].P);s.Use();Check(s.Passenger,"Brother joined");
                Sim(s,6);Check(s.CallEnd<s.Time,"Conversation waits until moving");
                At(s,new Point(0,630));s.Ride.Angle=(float)PI;
                Sim(s,4.6f,new Controls{Gas=1});
                Check(s.Call.Contains("torpido")&&s.CallEnd>s.Time,"In-car dialogue");
            }
            At(s,Sites[s.Buyer].P);Sim(s,.05f);
            Check(s.Page==Panel.Report&&s.Save.chapter==i+1,"Chapter "+i);
            s.Resume();
        }
        Check(s.Save.sales==4&&s.Save.heists==3&&s.Save.Level==5&&s.Own.Model==Model.Kuzgun,"Story rewards");
        Console.WriteLine("All seven chapters completed");
    }
    static void Flight(){
        var s=Start();At(s,Sites[13].P);s.ToggleRide();
        Check(s.Ride==s.Aircraft,"Board plane");
        for(int i=0;i<18000&&s.Race;i++){
            var v=s.Ride;var delta=s.Gate-s.Pos;float turn=Wrap(delta.Heading-v.Angle);
            float limit=v.Altitude<3?46:Abs(turn)>.28f?31:delta.Length>130?64:42;
            var c=new Controls{Steer=Abs(turn)>.004?Sign(turn):0,Gas=v.Speed<limit?1:v.Speed>limit+1?-1:0,
                Climb=Abs(v.Altitude-s.RingHeight)>2?Sign(s.RingHeight-v.Altitude):0};
            s.Step(c,Handling.Dt);
        }
        Console.WriteLine("Flight: "+s.Time+"s "+s.Pos+" gate "+s.GateIndex);
        Check(s.Save.records[2]>0&&s.Save.money==18800,"Air course");
        s.Recover();s.ToggleRide();Check(s.Ride==null,"Plane exit");
    }
    static void Boat(){
        for(int i=0;i<4;i++){
            var s=Start();At(s,Sites[i+9].P);s.Use();
            Check(s.Page==Panel.Crossing,"Port "+i);
            s.BoardFerry();
            float gap=100;
            for(int frame=0;frame<7200&&s.Ride==s.Ship;frame++){
                s.Step(default,1/120f);
                if(Abs(s.Ship.Pos.z-Bridge(s.Ship.Pos.z))<24)gap=Min(gap,Deck(s.Ship.Pos.x)-.876f-12.44f);
                if((s.Ship.Pos-new Point(346,-312)).Sq<29*29)throw new Exception("Island collision");
            }
            Check(gap>1,"Clearance under bridge "+i+" "+gap);
            Check(s.Ride==null&&(s.Pos-Sites[9+(i^1)].P).Sq<1,"Ferry destination");
        }
        var t=Start();At(t,Sites[9].P);t.ToggleRide();
        Sim(t,15.2f,new Controls{Gas=1});
        Check(t.Pos.x>450,"Boat crossing "+t.Pos);
        t.ToggleRide();Check(t.Ride==null,"Dock");
    }
    static void Street(){
        var s=Start();At(s,s.Walkers[0].Pos);s.Use();
        Check(s.Page==Panel.Talk,"Talk");s.Resume();s.Snatch();Check(s.Purse>0&&s.Heat>0,"Snatch");
        s.Respawn(false);s.Resume();s.Player.Health=30;s.Heal();
        Check(s.Player.Health==85&&s.Save.medkits==0,"Health");
        s.Pursuit(1);s.Cops[0].Pos=s.Pos+new Point(0,10);Sim(s,.1f);
        Check(s.Cops[0].Officer!=null,"Police dismount");
        s.Respawn(false);s.Resume();Check(s.Accept(Job.Depot),"Depot");
        foreach(var n in s.Rivals)s.Hit(n,90);
        Check(s.CrewLeft==0&&s.Save.contracts==1,"Depot payout");
        s=Start();At(s,s.Target.Value);s.ToggleRide();Sim(s,30);
        Check(s.Page==Panel.Report&&s.Heat==0,"Arrest");
    }
    static void Collection(){
        var s=Start();
        var path=new List<Point>();
        Check(!s.Collect(-1)&&!s.Collect(10)&&!s.Collect(0),"Collect proximity");
        for(int i=0;i<Session.Shelf.Length;i++){
            var p=Session.Shelf[i].P;
            Check(!Wall(p,.43f),"Miniature inside wall "+i);
            Check(s.Roads.Plan(s.Roads.Nearest(p),p,path),"Miniature access "+i);
            At(s,p);s.Use();
            Check(s.Collected(i)&&s.CollectionSize==i+1,"Collection "+i);
            Check(!s.Collect(i),"Duplicate pickup");
        }
        Check(s.Save.money==8950&&s.Save.xp==160,"Collection rewards");
        var resumed=new Session(s.Save);
        Check(resumed.CollectionSize==8&&resumed.PaintPrice==0,"Shelf persisted");
        resumed.Save.Buy(1);var v=resumed.CallCar(new Point(4,60),0);
        v.Health=60;Check(resumed.RepairPrice==800,"Reduced price");
        Check(resumed.Repair()&&resumed.Save.money==650&&v.Health==100,"Service");
        Check(resumed.Respray(4)&&resumed.Save.money==650&&v.Color==Spec.Colors[4],"Paint");
        Check(!resumed.Respray(99)&&!resumed.Respray(4),"Reject paint");
    }
    static void RacesAndSaves(){
        foreach(var job in new[]{Job.Sprint,Job.Circuit}){
            var s=Start();
            Check(!s.Accept(job),"Race on foot");
            s.Enter(s.Scooter);Check(s.Accept(job),"Race from scooter");
            var id=s.RaceId;
            int balance=s.Save.money;
            foreach(var point in Races[id]){
                At(s,point);s.Step(default,Handling.Dt);
            }
            Check(s.Save.records[id]>0&&s.Task==Job.None,"Finish "+job);
            Check(s.Save.money==balance+(id==0?6400:18500),"Race prize");
            Check(s.Accept(job),"Repeat race");
            At(s,s.Gate);s.Step(default,Handling.Dt);s.Time+=s.Limit+2;s.Step(default,Handling.Dt);
            Check(s.Task==Job.None&&s.Save.money==balance+(id==0?6400:18500),"Timeout cannot pay");
        }
        var profile=new Profile();Check(profile.Valid(),"Empty profile");
        profile.cars[1].health=float.NaN;Check(!profile.Valid(),"Invalid health");
        profile.cars[1].health=0;profile.selected=1;Check(!profile.Valid(),"Unowned selection");
        profile.selected=-1;profile.stamps=256;Check(!profile.Valid(),"Invalid shelf bits");
        profile.stamps=0;profile.chapter=8;Check(!profile.Valid(),"Invalid chapter");
        var a=Start();a.Enter(a.Scooter);a.Show(Panel.Pause);
        var pos=a.Pos;
        Sim(a,1,new Controls{Gas=1,Boost=true});
        Check((pos-a.Pos).Sq==0&&a.Time==0,"Pause freezes movement");
        a.Resume();a.Enter(null);a.Player.Pos=Sites[3].P;a.Use();
        Check(a.Page==Panel.Heist,"Open rhythm");
        a.Beat();a.Beat();a.Beat();
        Check(a.Page==Panel.Playing&&a.Bag<0&&a.Heat>0,"Missed rhythm cannot issue a bag");
        var b=Start();b.Ride=b.Scooter;
        Check(!b.Accept(Job.Taxi),"Loan bike cannot taxi");
        b.Enter(null);b.Player.Pos=b.Walkers[0].Pos;b.Use();
        Check(b.Accept(Job.Favor)&&b.Loaded,"Neighbour favor");
        At(b,b.Drop);b.Use();Check(b.Save.errands==1,"Favor paid");
        Check(!b.Accept(Job.Favor),"No repeat reward");
    }
    static void StoryBranches(){
        var s=new Session(new Profile{chapter=5,xp=500});s.Resume();
        At(s,Sites[5].P);s.Use();
        Check(s.Page==Panel.Playing&&s.Pending!=null,"Meet Efe before the auction");
        s.Mark(Sites[7].P,"Custom");s.Unmark();
        Check(s.Target.HasValue&&(s.Target.Value-Session.Leads[5].P).Sq<.01f,"Restore meeting route");
        At(s,Session.Leads[5].P);s.Use();
        Check(s.ResolveLead(true)&&s.Destination==6,"Master route");
        s=new Session(s.Save);s.Resume();
        Check(s.Pending==null&&s.Destination==6&&s.Save.trustMaster,"Reload choice");
        At(s,Sites[5].P);s.Use();Check(s.Page==Panel.Heist,"Auction");
        s.EndPuzzle(true);
        Check(s.Buyer==6&&s.StorySale,"Chosen buyer");
        s.Heat=0;At(s,Sites[0].P);s.Use();Check(s.Save.chapter==5,"Reject wrong garage");
        At(s,Sites[6].P);s.Use();
        Check(s.LastOutcome==Session.Outcome.Chapter&&s.Save.chapter==6&&s.OutcomeXp==100,"Master delivery");
        var latePay=0;
        for(int i=0;i<2;i++){
            s=new Session(new Profile{chapter=4,xp=410});s.Resume();
            At(s,s.Target.Value);s.ToggleRide();
            Check(s.Rush&&s.UrgentEnd-s.Time==145,"Bonus window");
            s.Heat=0;s.Time=s.UrgentEnd+(i==0?1:0);
            At(s,Sites[6].P);s.Use();
            Check(s.Save.chapter==5&&s.LastOutcome==Session.Outcome.Chapter,"Time optional");
            if(i==0)latePay=s.OutcomeMoney;
            else Check(s.OutcomeMoney==latePay+5000,"Deadline included");
        }
        var cash=s.Save.money;s.Respawn(true);
        Check(s.LastOutcome==Session.Outcome.Failure&&s.OutcomeMoney==s.Save.money-cash&&s.OutcomeXp==0,"Medical bill");
    }
    static void Performance(){
        var frames=new FrameSample();frames.Start();frames.Add(float.NaN);frames.Add(0);
        for(int i=0;i<2400;i++)frames.Add(i%50==0?.04f:.01f);
        Check(frames.Complete&&frames.Elapsed>=20&&frames.Count>1800,"Sample duration");
        Check(Abs(frames.P99-40)<.01&&Abs(frames.Median-10)<.01,"Frame time percentiles");
        Check(frames.OverBudget>36,"Hitch count");
        frames.Clear();Check(!frames.Running&&!frames.Complete,"Reset sample");
    }
    public static void Main(){
        Graph();Drive();Jobs();Story();Flight();Boat();Street();Collection();RacesAndSaves();StoryBranches();Performance();Pilot.Replay();
        Console.WriteLine("PASS "+checks+" checks");
    }
}
