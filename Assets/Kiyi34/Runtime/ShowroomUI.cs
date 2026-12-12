using UnityEngine;
using static Kiyi.City;
using static Kiyi.Geometry;
namespace Kiyi
{
    public sealed partial class GameUI
    {
        int swatch=-1;
        float turntable=32;
        static readonly int[] catalog={1,2,0,4,5,6,7,8};
        static readonly string[] tuning={"Motor","Yol tutuşu","Dayanıklılık"};
        public bool Gallery=>s.Page==Panel.Shop||s.Page==Panel.Paint||s.Page==Panel.Tuner;
        public void Showcase(){
            int index=s.Page==Panel.Shop||save.selected<0?selected:save.selected;
            int paint=s.Page==Panel.Paint&&swatch>=0?swatch:save.cars[index].paint;
            turntable=(turntable+Time.unscaledDeltaTime*11+Input.mouseScrollDelta.y*16)%360;
            game.Harbour.Showroom(s,index,paint,turntable,Mathf.Min(Screen.width/1280f,Screen.height/H));
        }
        void Studio(int index,string title){
            var car=Spec.All[index];var file=save.cars[index];
            left=middle-601;top=44;
            Fill(left,top,392,718,Navy,.976f);Fill(left,top,68,5,Coral);
            Label(left+24,top+20,300,55,title,31,White,true);
            Label(left+25,top+78,301,30,Money(save.money),21,Aqua,true);
            Fill(left+22,top+122,348,1,Rim);
            Fill(middle-184,top,786,89,Navy,.87f);
            Label(middle-163,top+13,441,39,car.Name,29,White,true);
            Label(middle-162,top+52,490,25,"SV. "+levels[car.Tier]+"    /    "+(file.owned?"GARAJINDA":"SATIŞTA")+"    /    Fare tekerleğiyle çevir",15,Sub);
            if(Tap(middle+492,top+23,88,42,"Geri")){game.Return();swatch=-1;}
            Fill(middle-184,535,786,227,Navy,.973f);
            string[] fields={"HIZ","İVMELENME","TUTUŞ","SAGLAMLIK"};
            float[] ratings={(car.Top+file.motor*3.6f)/90,(car.Accel*(1+file.motor*.112f))/25,(car.Grip+file.grip*.73f)/14,file.health*.01f};
            for(int i=0;i<4;i++){
                float xx=middle-162+188*i;
                Label(xx,555,172,24,fields[i],14,Sub,true);
                Bar(xx,586,165,6,ratings[i],i==3?Amber:Aqua);
            }
            if(Tap(middle+462,472,49,36,"<"))turntable-=47;
            if(Tap(middle+520,472,49,36,">"))turntable+=47;
        }
        void Shop(){
            Studio(selected,"Oto Pazarı");
            for(int j=0;j<catalog.Length;j++){
                int model=catalog[j];var car=Spec.All[model];
                if(Tap(left+20,top+144+j*63,352,53,car.Name,save.cars[model].owned?"Sende":Money(car.Price),selected==model?Aqua:0))selected=model;
            }
            Center(left+16,top+659,360,29,"Koleksiyon     "+save.Count+" / 8",16,Sub);
            var info=Spec.All[selected];bool owned=save.cars[selected].owned;
            Label(middle-162,610,719,50,owned?"Aracı çağırdığında mevcut aracın garaja döner.":"Satın almak için seviye şartı yok. Seviye, sokaktaki araçları açar.",17,Sub);
            if(Tap(middle-162,678,740,58,owned?"Aracı çağır":"Satın al ve bin",owned?info.Name:Money(info.Price),Coral)){
                if(!s.Free){Notice("Önce aktif teslimatı veya işi bitir.");return;}
                if(s.Ride!=null&&!s.Ride.Mine&&!s.Ride.Bike){Notice("Önce araçtan in.");return;}
                var point=SiteNearMarket()?new Point(-93,7):new Point(-450,-482);
                if(s.Own!=null)s.Own.Record.health=s.Own.Health;
                if(!save.Buy(selected)){Notice("Eksik bakiye   "+Money(info.Price-save.money));return;}
                s.Enter(s.CallCar(point,SiteNearMarket()?1.570796f:3.141593f));
                s.Marker=null;s.Checkpoint();game.Orbit.Reset(s);s.Resume();
                s.Sfx(3);s.Notify(info.Name+"   /   J ile taksiye çık");
            }
        }
        bool SiteNearMarket()=>(s.Pos-Sites[8].P).Sq<144;
        void Tuner(){
            if(save.Current==null){Open(Panel.Shop);return;}
            Studio(save.selected,"34 Garaj");
            var record=save.Current;
            for(int i=0;i<3;i++){
                float y=top+152+i*96;int rank=record.Rank(i);
                if(Tap(left+21,y,349,49,tuning[i],rank==3?"Tam":Money(record.UpgradePrice(i)),0,rank<3)){
                    if(!save.Upgrade(i))Notice("Bakiye yetersiz.");
                    else{s.Sfx(2);s.Checkpoint();Notice(tuning[i]+" yükseltildi");}
                }
                for(int k=0;k<3;k++)Fill(left+21+k*118,y+63,112,5,k<rank?Aqua:Rim);
            }
            if(Tap(left+21,top+458,349,53,"Gövde rengi",Spec.ColorNames[record.paint])){swatch=record.paint;Open(Panel.Paint);}
            if(Tap(left+21,top+523,349,53,"Koleksiyon ve satın alma"))Open(Panel.Shop);
            float health=s.Own.Health;
            record.health=health;
            int price=Mathf.CeilToInt((100-health)*25);
            if(Tap(left+21,top+588,349,53,"Onarım",price>0?Money(price):"Tam",0,price>0)){
                if(save.money<price)Notice("Bakiye yetersiz.");
                else{save.money-=price;s.Own.Health=record.health=100;s.Sfx(2);s.Checkpoint();}
            }
            Label(middle-162,608,738,57,"Her araç kendi motor, tutuş, dayanıklılık ve boya ayarını saklar.",17,Sub);
            if(Tap(middle-162,678,740,58,"Garajdan çık","",Coral))s.Resume();
        }
        void PaintShop(){
            if(save.Current==null){Open(Panel.Shop);return;}
            if(swatch<0)swatch=save.Current.paint;
            Studio(save.selected,"Boya kabini");
            for(int i=0;i<Spec.Colors.Length;i++){
                float y=top+145+i*59;
                if(Tap(left+21,y,349,46,Spec.ColorNames[i],"",i==swatch?Aqua:0))swatch=i;
                Fill(left+308,y+9,43,28,i==0?Spec.All[save.selected].Paint:Spec.Colors[i]);
            }
            Label(middle-162,610,702,48,"Renk önizlemesi    /    "+Spec.ColorNames[swatch],18,Sub);
            if(Tap(middle-162,678,740,58,"Boyayı uygula","₺1.200",Coral,save.Current.paint!=swatch)){
                if(save.money<1200)Notice("Bakiye yetersiz.");
                else{save.money-=1200;save.Current.paint=swatch;s.Checkpoint();s.Sfx(3);swatch=-1;Open(Panel.Tuner);}
            }
        }
    }
}
