using System;
using Kiyi;
using static System.Math;
using static Kiyi.City;
class Pilot{
 public static void Replay(){
   var s=new Session();s.Resume();
   var input=new Controls{Gas=1,Steer=1};
   s.Accept(Job.Meals);
   for(int i=0;i<115;i++)s.Step(input,Handling.Dt);
   s.ToggleRide();
   Console.WriteLine("Start "+s.Pos+" -> "+s.Target+" via "+string.Join(", ",s.Route));
   for(int i=0;i<120*95&&s.OnDuty;i++){
     float d=(s.Pos-s.Drop).Length;
     var p=s.Route.Count>1&&(s.Route[0]-s.Pos).Length<7?s.Route[1]:s.Route[0];
     if(d<17)p=s.Drop;
     var error=Wrap((p-s.Pos).Heading-s.Ride.Angle);
     var speed=Min(17,Min(4+Max(0,(p-s.Pos).Length-4)*.51f,Max(0,(d-3)*.99f)));
     if(Abs(error)>.38f)speed=Min(5,speed);
     var c=new Controls{Gas=s.Speed<speed-.45f?1:s.Speed>speed+1?-1:0, Steer=Abs(error-s.Ride.Yaw*.13f)<.037?0:Sign(error-s.Ride.Yaw*.13f)};
     s.Step(c,Handling.Dt);
     if(d<8&&s.Speed<2.6f)s.Use();
   }
   Console.WriteLine("Money "+s.Save.money+" packages "+s.Save.packages);
   if(s.Save.packages!=1||s.Save.money!=4117)throw new Exception("First courier run");
   s=new Session();s.Resume();var to=s.Target.Value;
   for(int i=0;i<720&&(s.Pos-to).Sq>8;i++)s.Step(new Controls{Gas=1,Boost=true,Heading=(to-s.Pos).Heading},Handling.Dt);
   s.ToggleRide();
   Console.WriteLine("Picked "+s.Ride?.Model+" at "+s.Pos);
   for(int i=0;i<30*120&&s.Heat>0&&s.Page==Panel.Playing;i++){
     float err=Wrap((new Point(2,s.Pos.z+25)-s.Pos).Heading-s.Ride.Angle);
     s.Step(new Controls{Gas=1,Boost=true,Steer=Abs(err-s.Ride.Yaw*.13f)<.034?0:Sign(err-s.Ride.Yaw*.13f)},Handling.Dt);
   }
   Console.WriteLine("Result "+s.Page+" heat "+s.Heat+" "+s.Time+" "+s.TargetName);
   if(s.Heat!=0||s.Buyer!=0||s.Ride?.Model!=Model.Taxi)throw new Exception("Taxicab pursuit");
   bool turned=false;
   for(int i=0;i<120*92&&s.Page==Panel.Playing;i++){
     float d=(s.Pos-Sites[0].P).Length;
     Point p;
     if(!turned){
       p=new Point(2,610);
       if(s.Pos.z>490&&s.Speed<5)turned=true;
     }else if(s.Pos.z>8&&s.Pos.x>-24)p=new Point(-3,Max(0,s.Pos.z-22));
     else if(s.Pos.x>-45.6f)p=new Point(-49,0);
     else p=Sites[0].P;
     float error=Wrap((p-s.Pos).Heading-s.Ride.Angle);
     float speed=Min(25,Min(4+Max(0,(p-s.Pos).Length-4)*.4f,Max(0,(d-1.8f)*1.14f)));
     if(turned&&s.Pos.x<-28)speed=Min(5,speed);
     if(!turned)speed=0;
     if(Abs(error)>.37f)speed=Min(5,speed);
     var c=new Controls{Gas=s.Speed<speed-.45f?1:s.Speed>speed+.62f?-1:0, Steer=Abs(error-s.Ride.Yaw*.14f)<.029?0:Sign(error-s.Ride.Yaw*.14f)};
     s.Step(c,Handling.Dt);
   }
   if(s.Save.chapter!=1||s.Page!=Panel.Report||s.Save.money!=17300)throw new Exception("First sale");
   Console.WriteLine("End "+s.Headline+" "+s.Page+" "+s.Save.chapter+" "+s.Save.money);
 }
}

