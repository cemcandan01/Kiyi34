using static System.Math;
using static Kiyi.City;
namespace Kiyi
{
    // Efe's 1:64 models are an optional exploration track, independent of the crime story.
    public sealed partial class Session
    {
        public sealed class Miniature
        {
            public readonly Model Car;
            public readonly string Place,Note;
            public readonly Point P;
            public Miniature(Model model,float x,float z,string place,string note){
                Car=model;P=new Point(x,z);Place=place;Note=note;
            }
        }
        public static readonly Miniature[] Shelf={
            new Miniature(Model.Serce,-32,133,"Çırağan Parkı","Çeşmenin güneydoğusundaki bankta, Efe’nin ilk boyadığı model."),
            new Miniature(Model.Taxi,14,-72,"Beşiktaş","İskeleye varmadan, sahil yolunun deniz tarafında."),
            new Miniature(Model.Kirlangic,-239,-310,"Galata","Kulenin kuzeyinde, kaldırımın güneşe bakan köşesinde."),
            new Miniature(Model.Poyraz,-684,-957,"Yenikapı","Konteynerlerin arasındaki geniş servis yolunda."),
            new Miniature(Model.Lale,486,-818,"Kadıköy","Marinanın kuzeyinde, dalga sesini duyacağın yerde."),
            new Miniature(Model.Simsek,510,302,"Boğaz Köprüsü","Asya yakasına çıkınca ilk kavşağın öteki ucunda."),
            new Miniature(Model.Kuzgun,747,1160,"Ufuk Havalimanı","Terminalle kontrol kulesi arasında."),
            new Miniature(Model.Yakamoz,-350,792,"Yıldız","Ustanın karşısında, yolun güney kenarında.")
        };
        public int CollectionSize {
            get{int n=0;for(int i=0;i<Shelf.Length;i++)if(Collected(i))n++;return n;}
        }
        public bool Collected(int i)=>(Save.stamps&(1<<i))!=0;
        public int ClosestMini(float distance){
            float best=distance*distance;int idx=-1;
            for(int i=0;i<Shelf.Length;i++){
                if(Collected(i))continue;
                float d=(Pos-Shelf[i].P).Sq;
                if(d>=best)continue;
                idx=i;best=d;
            }
            return idx;
        }
        public bool Collect(int idx){
            if(idx<0||idx>=Shelf.Length||Ride!=null||Heat!=0||Collected(idx)||(Pos-Shelf[idx].P).Sq>12.25f)return false;
            Save.stamps|=1<<idx;
            if(Marker.HasValue&&(Marker.Value-Shelf[idx].P).Sq<4)Marker=null;
            int n=CollectionSize;
            Pay(n==8?5000:450,20,"1/64   •   "+Spec.All[(int)Shelf[idx].Car].Name);
            if(n==4||n==8)Speak(n==4?"Vitrin yarılandı. 34 Garaj’da işçilik artık %20 indirimli.":"Efe’nin seti tamamlandı. Garajında artık tüm boyalar ücretsiz.",6);
            else Speak("Efe’nin vitrini     "+n+" / 8     •     L  /  Vitrin",4);
            RefreshTarget();
            return true;
        }
        public int RepairPrice=>Own==null?0:(int)Ceiling((100-Own.Health)*(CollectionSize>=4?20:25));
        public int PaintPrice=>CollectionSize==Shelf.Length?0:1200;
        public bool Respray(int swatch){
            if(Save.Current==null||swatch<0||swatch>=Spec.Colors.Length||Save.Current.paint==swatch||Save.money<PaintPrice)return false;
            Save.money-=PaintPrice;Save.Current.paint=swatch;Checkpoint();Sfx(3);return true;
        }
        public bool Repair(){
            if(Own==null||Own.Health>=100||Save.money<RepairPrice)return false;
            Save.money-=RepairPrice;Own.Health=100;Checkpoint();Sfx(2);return true;
        }
    }
}
