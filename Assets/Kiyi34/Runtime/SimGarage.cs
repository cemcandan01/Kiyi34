using System;
using static System.Math;
namespace Kiyi
{
    public enum Model { Kirlangic, Serce, Taxi, Patrol, Lale, Poyraz, Simsek, Kuzgun, Yakamoz, Courier, Launch, Aircraft, Ferry }
    public enum Role { Street, Owned, Police, Traffic, Work, Marine, Flight, Passenger }
    public sealed class Spec
    {
        public readonly string Name;
        public readonly int Tier,Price,Paint;
        public readonly float Accel,Top,Steer,Height,Length,Width,Grip,Mass;
        Spec(string name,int tier,int price,int paint,float accel,float top,float steer,float h,float l,float w,float grip,float mass) {
            Name=name;Tier=tier;Price=price;Paint=paint;Accel=accel;Top=top;Steer=steer;
            Height=h;Length=l;Width=w;Grip=grip;Mass=mass;
        }
        public static readonly Spec[] All={
            new Spec("Kırlangıç 90",1,26000,0xf95529,10.4f,49,1.04f,1.35f,4.44f,2.02f,8.4f,1.22f),
            new Spec("Serçe 84",1,7500,0x60bdb3,8.7f,42,1.17f,1.49f,4.15f,1.84f,9.5f,1.00f),
            new Spec("Sarı 34",1,13000,0xffb908,9.1f,45,1.06f,1.55f,4.54f,1.94f,9.6f,1.34f),
            new Spec("Devriye",99,0,0xf6f5ee,11,48,1.1f,1.46f,4.68f,2,10,1.51f),
            new Spec("Lale RS",2,38000,0xc82546,11.6f,53,1.14f,1.38f,4.38f,1.96f,10.6f,1.26f),
            new Spec("Poyraz 4x4",2,44000,0xeee4ce,10.3f,49,.93f,1.89f,4.88f,2.12f,10,2.19f),
            new Spec("Şimşek R",3,78000,0x356cdd,13.4f,60,1.06f,1.29f,4.68f,2.12f,10.3f,1.54f),
            new Spec("Kuzgun X",4,126000,0x9758df,15.7f,67,1.12f,1.16f,4.72f,2.22f,11.3f,1.48f),
            new Spec("Yakamoz S",5,174000,0x27e6b0,18.8f,78,1.08f,1.08f,4.7f,2.24f,12,1.38f),
            new Spec("Paket 125",1,0,0x18c6b0,10.7f,36,1.48f,1.32f,1.98f,.65f,11,.28f),
            new Spec("Mercan",1,0,0xf7f4e8,11,34,1.1f,2,6,2.2f,6,2),
            new Spec("Ada 34",1,0,0xe44a2d,19,84,.9f,3,10,13,6,3),
            new Spec("Şehir Hatları",1,0,0xffffff,6,31,.75f,8,32,7,6,12)
        };
        public static readonly int[] Colors={0,0x3ba9df,0x33ce9a,0xefe8d7,0x945bde,0xffb826,0xe23339,0x333c49,0x115f59};
        public static readonly string[] ColorNames={"Orijinal","Buz","Nane","Fildişi","Mor","Altın","Kiraz","Füme","Boğaz"};
    }
    [Serializable]
    public class CarRecord
    {
        public bool owned;
        public int motor,grip,armor,paint;
        public float health=100;
        public int Rank(int slot) => slot==0?motor:slot==1?grip:armor;
        public int UpgradePrice(int slot) => 3500*(Rank(slot)+1);
    }

    [Serializable]
    public sealed class Profile
    {
        public int schema=1,money=800,xp,chapter,selected=-1,medkits=1;
        public int packages,fares,heists,sales,contracts,errands,cleanStreak,bestStreak,stamps;
        public int leads;
        public bool trustMaster;
        public float clock,odometer;
        public float[] records=new float[3];
        public CarRecord[] cars=new CarRecord[9];
        public bool music,low,autoCamera=true;
        public Profile(){for(int i=0;i<cars.Length;i++)cars[i]=new CarRecord();}
        public int Level=>Min(5,1+xp/200);
        public CarRecord Current=>selected<0?null:cars[selected];
        public int Count {
            get {int n=0;foreach(var c in cars)if(c.owned)n++;return n;}
        }
        public bool Valid(){
            if(schema!=1||leads<0||leads>127||stamps<0||stamps>255||money<0||xp<0||chapter<0||chapter>7||medkits<0||cars==null||cars.Length!=9||
                records==null||records.Length!=3||selected< -1||selected>=9||selected==3||float.IsNaN(clock))return false;
            foreach(var v in cars)if(v==null||v.paint<0||v.paint>=Spec.Colors.Length||v.motor<0||v.grip<0||v.armor<0||
                v.motor>3||v.grip>3||v.armor>3||float.IsNaN(v.health)||v.health<0||v.health>100)return false;
            return selected<0||Current.owned;
        }
        public bool Buy(int index){
            if(index<0||index>=9||index==3)return false;
            var spec=Spec.All[index];var c=cars[index];
            if(!c.owned){
                if(money<spec.Price)return false;
                money-=spec.Price;c.owned=true;
            }
            selected=index;
            return true;
        }
        public bool Upgrade(int slot){
            if(Current==null||slot<0||slot>2||Current.Rank(slot)>=3||money<Current.UpgradePrice(slot))return false;
            money-=Current.UpgradePrice(slot);
            if(slot==0)Current.motor++;else if(slot==1)Current.grip++;else Current.armor++;
            return true;
        }
    }

    public sealed class Vehicle
    {
        public readonly Model Model;
        public readonly Role Role;
        public readonly Spec Info;
        public Point Pos,Velocity;
        public float Angle,Steering,Yaw,Health=100,Boost=1,Slip,Roll,Pitch,WheelAngle,Altitude,Lift,Travel,HitDelay;
        public float Retry,Timeout,Cruise;
        public bool Brake,Boosting,Stolen,Disabled;
        public Point Waypoint;
        public Routes.Junction From,To;
        public Person Officer;
        public CarRecord Record;
        public bool Bike=>Model==Model.Courier;
        public bool Special=>Model>=Model.Launch;
        public bool Mine=>Role==Role.Owned;
        public float Radius=>Bike?.45f:Info.Width*.49f;
        public float HalfAxle=>Info.Length*.5f-Radius;
        public float Speed=>Point.Dot(Velocity,Forward);
        public Point Forward=>Point.Forward(Angle);
        public int Color=>Record!=null&&Record.paint>0?Spec.Colors[Record.paint]:Info.Paint;
        public Vehicle(Model model,Role role,Point p,float angle=0) {
            Model=model;Role=role;Info=Spec.All[(int)model];Pos=p;Angle=angle;
        }
        public void Stop(){Velocity=default;Steering=Yaw=Pitch=Roll=Slip=0;Brake=Boosting=false;}
    }
    public class Person
    {
        public Point Pos;
        public float Angle,Walk,Wait,Health=100,Flee,Motion,Dash;
        public bool Robbed,Helped,Hostile,Officer;
        public Vehicle Unit;
        public int Skin,Id;
        public float HomeX,HomeZ;
        public bool Down=>Health<=0;
        public Person(Point pos,int id,int skin){Pos=pos;Id=id;Skin=skin;HomeX=pos.x;HomeZ=pos.z;}
    }
    public struct Controls
    {
        public float Gas,Steer,Heading,Climb;
        public bool Handbrake,Boost,Attack;
    }
}
