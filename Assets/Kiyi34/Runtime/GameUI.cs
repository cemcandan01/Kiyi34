using System;
using System.Globalization;
using UnityEngine;
using static Kiyi.City;
using static Kiyi.Geometry;
using static Kiyi.HarbourRenderer;

namespace Kiyi
{
    public sealed partial class GameUI : IDisposable
    {
        const int Navy=0x0a1723, Charcoal=0x122332, Tile=0x1b3141, Rim=0x324658, White=0xf7f3e9,
            Sub=0xa7b8c4, Coral=0xff693c, Aqua=0x52e4c2, Amber=0xffca56, Danger=0xff5669, Sea=0x357a90;
        const float H=810;
        readonly KiyiGame game;
        Session s=>game.State;
        Profile save=>s.Save;
        readonly Texture2D atlas,fade;
        readonly GUIContent text=new GUIContent();
        GUIStyle style;
        readonly GUIStyle[] type=new GUIStyle[256];
        Event ev;
        bool draw,click;
        Vector2 mouse;
        float W,middle,left,top,scale;
        string feedback="";
        float feedbackEnd;
        int selected=1,hover;
        static readonly CultureInfo tr=CultureInfo.GetCultureInfo("tr-TR");
        static readonly string[] small=new string[320];
        static readonly string[] levels={"","01","02","03","04","05"};
        static readonly string[] mapTags={"DO","KM","34","D","A","L","YO","P","O","V","V","V","V","U","Y","1","2","+"};
        static readonly string[] hints={"Derya Oto","Kuzgun Motors","Kendi garajın","Karaca Döviz","Körfez Antika","Liman Müzayede","Yıldız Otomotiv","Paketçi","Oto Pazarı","Beşiktaş","Üsküdar","Ortaköy","Kadıköy","Ufuk Havalimanı","Yenikapı","Çırağan Sprinti","Üç Köprü","Sahil Kliniği"};
        public GameUI(KiyiGame game){
            this.game=game;
            for(int i=0;i<small.Length;i++)small[i]=i.ToString();
            atlas=MakeMap();
            fade=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<128;i++)fade.SetPixel(i,0,new Color(1,1,1,1-Mathf.SmoothStep(0,1,i/127f)));
            fade.Apply(false,true);
        }
        public void Dispose(){UnityEngine.Object.Destroy(atlas);UnityEngine.Object.Destroy(fade);}
        static string Num(int n)=>n>=0&&n<small.Length?small[n]:n.ToString();
        static string Money(int n)=>"₺"+n.ToString("N0",tr);
        static string Metres(float d)=>d<1000?Num(Mathf.RoundToInt(d))+" m":(d/1000).ToString("0.00",tr)+" km";
        static string Duration(float t){
            int n=Mathf.Max(0,Mathf.CeilToInt(t));
            return (n/60).ToString("00")+":"+(n%60).ToString("00");
        }
        static Color C(int rgb,float opacity=1){Color c=RGB(rgb);c.a=opacity;return c;}
        void Fill(float x,float y,float w,float h,int color,float a=1){
            if(!draw||w<=0||h<=0)return;
            GUI.color=C(color,a);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        }
        void Label(float x,float y,float w,float h,string message,int size=18,int color=White,bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft,bool wrap=false){
            if(!draw||string.IsNullOrEmpty(message))return;
            int key=Mathf.Min(127,size)+(bold?128:0);
            if(type[key]==null){
                type[key]=new GUIStyle(style){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
            }
            var font=type[key];
            font.alignment=anchor;font.wordWrap=wrap;
            text.text=message;GUI.color=C(color);
            GUI.Label(new Rect(x,y,w,h),text,font);
        }
        void Center(float x,float y,float w,float h,string label,int size=17,int color=White,bool bold=true){
            Label(x,y,w,h,label,size,color,bold,TextAnchor.MiddleCenter);
        }
        void Right(float x,float y,float w,float h,string label,int size=17,int color=White,bool bold=true){
            Label(x,y,w,h,label,size,color,bold,TextAnchor.MiddleRight);
        }
        void Bar(float x,float y,float w,float h,float ratio,int tint=Aqua){
            Fill(x,y,w,h,Rim);Fill(x,y,w*Mathf.Clamp01(ratio),h,tint);
        }
        void Stroke(Vector2 a,Vector2 b,float width,int color,float opacity=1){
            if(!draw)return;
            var v=b-a;float len=v.magnitude;
            if(len<.75f)return;
            var prev=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg,a);
            Fill(a.x,a.y-width*.5f,len,width,color,opacity);GUI.matrix=prev;
        }
        bool Tap(float x,float y,float w,float h,string caption,string tail="",int accent=0,bool enabled=true){
            bool over=enabled&&new Rect(x,y,w,h).Contains(mouse);
            int tick=over?Aqua:accent;
            int bg=enabled?(tick==0?Tile:tick):Charcoal;
            int fg=!enabled?Sub:tick==0?White:Navy;
            Fill(x,y,w,h,bg);
            if(over)Fill(x,y,4,h,White);
            Label(x+17,y,w-26,h,caption,h>46?19:16,fg,true);
            if(tail.Length!=0)Right(x+7,y,w-24,h,tail,h>46?16:14,tick==0?(enabled?Aqua:Sub):Navy);
            if(!click||!over)return false;
            click=false;ev.Use();return true;
        }
        void Notice(string message){feedback=message;feedbackEnd=Time.unscaledTime+2.75f;}
        void Open(Panel page){
            feedbackEnd=0;game.PanelTo(page);
        }
        void Box(string kicker,string title,float w,float h,bool back=true){
            left=middle-w*.5f;top=(H-h)*.5f;
            Fill(0,0,W,H,Navy,.63f);
            Fill(left+8,top+9,w,h,0x030b14,.31f);Fill(left,top,w,h,Navy,.985f);
            Fill(left,top,58,5,Coral);
            Label(left+28,top+21,w-156,22,kicker,14,Aqua,true);
            Label(left+26,top+42,w-120,52,title,36,White,true);
            Fill(left+28,top+104,w-56,1,Rim);
            if(back&&Tap(left+w-114,top+30,86,37,"Geri"))game.Return();
        }
        void Badge(float x,float y,string key,string desc,float w){
            Fill(x,y,40,26,Tile);Center(x,y,40,26,key,14,Aqua);
            Label(x+52,y,w-52,26,desc,16,White);
        }
        public void Paint(){
            ev=Event.current;
            draw=ev.type==EventType.Repaint;
            click=ev.type==EventType.MouseDown&&ev.button==0;
            if(!draw&&!click)return;
            if(style==null){
                style=new GUIStyle(GUI.skin.label){
                    font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
                    padding=new RectOffset(),margin=new RectOffset(),clipping=TextClipping.Clip,
                    richText=false};
                style.normal.textColor=Color.white;
            }
            var old=GUI.matrix;var tint=GUI.color;
            scale=Mathf.Max(.1f,Mathf.Min(Screen.width/1280f,Screen.height/H));
            W=Screen.width/scale;middle=W*.5f;
            GUI.matrix=Matrix4x4.TRS(V(0,(Screen.height-H*scale)*.5f,0),Quaternion.identity,V(scale,scale,1));
            mouse=ev.mousePosition;
            if(!game.Ready){
                Fill(0,-H,W,H*3,Navy);
                Center(middle-324,298,648,91,"KIYI 34",77,White);
                Bar(middle-204,420,408,4,game.Harbour.Progress,Coral);
                Center(middle-240,442,480,34,game.Harbour.Loading,17,Sub);
            }else{
                switch(s.Page){
                    case Panel.Playing:Hud();break;
                    case Panel.Intro:Opening();break;
                    case Panel.Lead:Meeting();break;
                    case Panel.Title:Title();break;
                    case Panel.Map:Map();break;
                    case Panel.Pause:Pause();break;
                    case Panel.Phone:Phone();break;
                    case Panel.Shop:Shop();break;
                    case Panel.Tuner:Tuner();break;
                    case Panel.Paint:PaintShop();break;
                    case Panel.Settings:Settings();break;
                    case Panel.Help:Help();break;
                    case Panel.Journal:Journal();break;
                    case Panel.Shelf:Collection();break;
                    case Panel.Heist:Heist();break;
                    case Panel.Talk:Conversation();break;
                    case Panel.Crossing:Port();break;
                    case Panel.Reset:ConfirmReset();break;
                    default:Story();break;
                }
                if(game.Stats)Stats();
                if(feedbackEnd>Time.unscaledTime){
                    Fill(middle-300,741,600,41,Amber);
                    Center(middle-300,741,600,41,feedback,17,Navy);
                }
                if(game.Store.Error!=""&&!game.Store.Recovered){
                    Fill(middle-236,3,472,32,Danger);Center(middle-236,3,472,32,"Kayıt sorunu. Disk erişimini kontrol et.",15,Navy);
                }
            }
            GUI.color=tint;GUI.matrix=old;
        }
        void Logo(float x,float y){
            Label(x,y,314,132,"KIYI",116,White,true);
            Label(x+256,y,180,132,"34",116,Coral,true);
            Fill(x+7,y+134,386,3,Coral);
            Label(x+8,y+146,401,29,"U  F  U  K     /     İ S T A N B U L",16,White,true);
        }
        void Title(){
            if(draw){GUI.color=C(Navy,.973f);GUI.DrawTexture(new Rect(0,-H,W*.808f,H*3),fade);}
            float x=W*.079f;
            Label(x+7,80,474,32,"34    /    BOĞAZ HATTI                                    0.5",15,Aqua,true);
            Logo(x,137);
            string desc=game.Store.HasProfile?"Bölüm "+Mathf.Min(7,save.chapter+1)+"   /   Sv. "+save.Level+"   /   "+Money(save.money):
                "Bir kayıp kardeş, bir sarı taksi ve iki yaka.";
            Label(x+7,347,546,57,desc,20,White,true);
            if(Tap(x+7,431,385,59,game.Store.HasProfile?"Devam et":"Sahile çık","ENTER",Coral))game.Begin(false);
            if(Tap(x+7,500,385,49,"Kontroller"))Open(Panel.Help);
            if(Tap(x+7,559,385,49,"Ayarlar"))Open(Panel.Settings);
            if(Tap(x+7,618,385,49,"Çıkış"))game.Quit();
            Label(x+7,718,628,24,"KIYI 34     /     AÇIK DÜNYA     /     TEK OYUNCU",14,Sub,true);
        }
        void Pause(){
            Box("İSTANBUL    /    "+District(s.Pos),"Mola",524,635,false);
            float x=left+28,y=top+131;
            if(Tap(x,y,468,52,"Devam et","ESC",Coral))s.Resume();
            if(Tap(x,y+62,468,52,"Şehir haritası","TAB"))Open(Panel.Map);
            if(Tap(x,y+124,468,52,"Telefon","J"))Open(Panel.Phone);
            if(Tap(x,y+186,468,52,"Günlük","L"))Open(Panel.Journal);
            if(Tap(x,y+248,468,52,"Kontroller","H"))Open(Panel.Help);
            if(Tap(x,y+310,468,52,"Ayarlar"))Open(Panel.Settings);
            if(Tap(x,y+372,468,52,"Yeni hikâye"))Open(Panel.Reset);
            if(Tap(x,y+434,468,52,"Kaydet ve çık"))game.Quit();
        }
        void ConfirmReset(){
            Box("KAYIT    /    YENİ HİKÂYE","Başa dönülsün mü?",603,324);
            Label(left+28,top+119,547,79,"Mevcut garaj, para, rekorlar ve bölüm ilerlemesi yeni kayıtla değişecek.",20,White,false,TextAnchor.MiddleLeft,true);
            if(Tap(left+28,top+231,262,56,"Vazgeç"))game.Return();
            if(Tap(left+307,top+231,268,56,"Yeni oyun başlat","",Danger))game.Begin(true);
        }

        void Settings(){
            Box("SİSTEM    /    GÖRÜNTÜ VE SES","Ayarlar",662,553);
            float x=left+28,y=top+129;
            if(Tap(x,y,606,53,"Grafik profili",save.low?"Akıcı   /   60 FPS sınırı":"Detaylı   /   120 FPS sınırı"))game.Quality();
            if(Tap(x,y+63,606,53,"Sürüşte kamerayı arkaya topla",save.autoCamera?"Açık":"Kapalı")){
                save.autoCamera=!save.autoCamera;s.Checkpoint();
            }
            if(Tap(x,y+126,606,53,"34 FM",save.music?"Açık":"Kapalı")){save.music=!save.music;s.Checkpoint();}
            if(Tap(x,y+189,606,53,"Tüm sesler",game.Muted?"Kapalı":"Açık"))game.Mute();
            Label(x,y+270,606,98,"Akıcı profil gerçek zamanlı gölgeleri ve kenar yumuşatmayı kapatır. Detay mesafesini azaltır. F3 ile sayaçları aç. Sürüşte F8 ile 20 saniyelik test yap.",18,Sub,false,TextAnchor.MiddleLeft,true);
        }
        void Help(){
            Box("SÜRÜCÜ EL KİTABI","Kontroller",982,667);
            string[] rows={
                "WASD","Yürü, gaz ver, frenle, geri git","F","Bin, in veya araç al","E","Konuş, al, teslim et, vapura bin",
                "Shift","Koş, hız takviyesi, uçakta yüksel","Ctrl","Uçakta alçal","Boş.","El freni, piste iniş, ritim onayı","R","Yola, iskeleye veya piste dön",
                "Tab","Harita, işaret ve rota","J","İşler, telefon, sağlık paketi","L","Hikâye, sicil ve rekorlar",
                "Sağ","Sağ fareyle sürükle, oklarla bak","Z","Sürekli fare kontrolü","Q","Basılı tutarak arkaya bak",
                "C","Takip mesafesi, tekerlekle yakınlaş","P","Kamerayı sıfırla","B","Darbe modunu aç veya kapat",
                "K","Atış veya sol tık","G","Yakındaki yayadan çanta al","T","Sağlık paketi kullan","N","34 FM radyosunu değiştir"};
            for(int i=0;i<20;i++)Badge(left+32+i/10*463,top+130+(i%10)*42,rows[i*2],rows[i*2+1],449);
            Label(left+33,top+572,909,57,"Hava turunda W ile pistte hızlan. Kalkış otomatik. Alçalıp pist üzerinde frenle. Oyunu duraklatmak için Esc, performans sayacı için F3.",17,Sub,false,TextAnchor.MiddleLeft,true);
        }
        void Story(){
            bool intro=s.Page==Panel.Intro,report=s.Page==Panel.Report;
            var ch=s.Current;
            string title=report?s.Headline:intro?"Bir ses kaydı":ch?.Title??"Eve döndün";
            Box(report?"SONUÇ":intro?"ÇIRAĞAN     /     DERYA’DAN MESAJ":"HİKÂYE     /     "+Mathf.Min(7,save.chapter+1)+" / 7",title,762,487,false);
            string body=report?s.Report:intro?"Efe dün gece dükkâna uğradı. Sabahtan beri ulaşamıyorum. Sarı taksi sahilde, motor da Paketçi’nin önünde. İster önce biraz çalışıp arabanı al, ister Efe’nin izini sür. Ben Derya Oto’dayım.":s.Briefing;
            Label(left+30,top+126,700,173,body,21,White,false,TextAnchor.UpperLeft,true);
            Label(left+30,top+288,700,62,intro?"WASD ile yürü. F ile motoru al, J ile iş seç. Tab haritayı açar.":s.Objective,18,Aqua,true,TextAnchor.MiddleLeft,true);
            if(Tap(left+28,top+381,339,61,intro?"Sahile çık":"Devam et","ENTER",Coral)){s.Resume();if(intro)s.Speak("J  •  Kurye işi seç      /      Sarı işaret  •  Efe’nin taksisi",9);}
            if(Tap(left+381,top+381,352,61,intro?"Kurye işlerine bak":"Haritayı aç",intro?"J":"TAB"))Open(intro?Panel.Phone:Panel.Map);
        }
        void Journal(){
            Box("KIYI 34    /    KARİYER","Günlük",944,685);
            float x=left+29,y=top+127;
            if(Tap(left+566,top+30,245,37,"1/64    Vitrin",s.CollectionSize+" / 8",Amber))Open(Panel.Shelf);
            Label(x,y,400,27,"SEVİYE  "+levels[save.Level]+"     /     "+save.xp+" XP",17,Aqua,true);
            Bar(x,y+38,397,6,save.Level==5?1:(save.xp%200)/200f);
            Label(x,y+55,414,62,save.Level==5?"Tüm araç sınıfları açık":"Sıradaki   /   "+Session.Unlocks(save.Level+1),16,White,false,TextAnchor.MiddleLeft,true);
            for(int j=0;j<7;j++){
                bool done=j<save.chapter;
                int c=j==save.chapter?Amber:done?Aqua:Sub;
                Label(x,y+138+j*44,415,32,"0"+(j+1)+"      "+(j<=save.chapter?Session.Story[j].Title:"Kilitli"),18,c,true);
                Right(x,y+138+j*44,393,32,done?"Bitti":j==save.chapter?"Aktif":"",14,c);
            }
            if(Tap(x,y+466,397,52,"Bölüm notu","",Coral))Open(Panel.Story);
            x+=456;
            Label(x,y,407,36,"GARAJ VE İŞLER",17,Aqua,true);
            string[] a={"Otomobil",save.Count+" / 8","Kendi aracında",save.odometer.ToString("0.0",tr)+" km","Paket ve yolcu",save.packages+" / "+save.fares,
                "En iyi temiz seri",Num(save.bestStreak),"Satış ve soygun",save.sales+" / "+save.heists,"Emanet ve kontrat",save.errands+" / "+save.contracts};
            for(int k=0;k<6;k++){
                Label(x,y+43+k*39,281,36,a[k*2],18,Sub);
                Right(x,y+43+k*39,407,36,a[k*2+1],18,White);
            }
            Label(x,y+309,407,38,"KİŞİSEL REKORLAR",17,Aqua,true);
            for(int j=0;j<3;j++){
                Label(x,y+351+j*42,271,36,Session.JobNames[j+6],18,Sub);
                Right(x,y+351+j*42,407,36,save.records[j]<=0?"—":save.records[j].ToString("0.00",tr)+" sn",18,White);
            }
        }
        int shelfIndex;
        void Collection(){
            Box("EFE’NİN KOLEKSİYONU    /    1:64","Vitrin    "+s.CollectionSize+" / 8",898,648);
            float x=left+28,y=top+125;
            for(int i=0;i<Session.Shelf.Length;i++){
                var item=Session.Shelf[i];
                if(Tap(x,y+i*60,374,52,"0"+(i+1)+"    "+Spec.All[(int)item.Car].Name,s.Collected(i)?"Vitrinde":item.Place,i==shelfIndex?Aqua:0))shelfIndex=i;
            }
            x+=408;
            var pick=Session.Shelf[shelfIndex];
            Label(x,y,430,42,pick.Place,28,Amber,true);
            Label(x,y+55,424,128,pick.Note+"\n\nYaklaş, araçtan in ve E ile modeli topla.",18,White,false,TextAnchor.UpperLeft,true);
            if(Tap(x,y+209,430,51,s.Collected(shelfIndex)?"Toplandı":"Yakınlarına rota çiz","",Coral,!s.Collected(shelfIndex))){
                var road=s.Roads.Nearest(pick.P);
                s.Mark(road,"1/64   •   "+pick.Place);
            }
            Label(x,y+298,424,31,"KOLEKSİYON ÖDÜLLERİ",15,Sub,true);
            Label(x,y+341,424,38,"4 model    /    Onarımda %20 indirim",18,s.CollectionSize>=4?Aqua:White,true);
            Label(x,y+388,424,38,"8 model    /    Ücretsiz boya ve ₺5.000",18,s.CollectionSize>=8?Aqua:White,true);
            Bar(x,y+449,428,7,s.CollectionSize/8f);
        }
        void Work(Job job){
            if(!s.Accept(job)){
                if(s.AtSea)Notice("Önce karaya dön.");
                else if(!s.Free)Notice("Önce mevcut işi veya teslimatı bitir.");
                else if(job==Job.Taxi)Notice("Önce Oto Pazarı’ndan aldığın araca bin.");
                else Notice("Motoruna veya kendi otomobiline bin.");
            }
        }
        void Phone(){
            Box("34     /     "+Money(save.money)+"     /     SV. "+levels[save.Level],"Telefon",879,679);
            float x=left+28,y=top+126;
            Label(x,y,372,27,"İŞ İLANLARI",15,Aqua,true);
            if(s.OnDuty){
                Label(x,y+52,380,46,s.JobName,27,White,true);
                Label(x,y+112,372,158,s.TargetName+"\n\n"+(s.Service?Money(s.Fare)+" + zaman ve seri primi":s.Race?"Süre sınırı   "+s.Limit+" sn":"Yenikapı   /   ₺12.000"),18,Sub,false,TextAnchor.UpperLeft,true);
                if(Tap(x,y+297,389,53,"İşe dön","",Aqua))s.Resume();
                if(Tap(x,y+360,389,53,"İşi bırak")){s.Abandon();s.Resume();s.Notify("İş bırakıldı");}
            }else{
                if(Tap(x,y+43,389,52,"Yemek taşı","₺2.000 +"))Work(Job.Meals);
                if(Tap(x,y+105,389,52,"Kargo dağıt","₺3.200 +"))Work(Job.Cargo);
                if(Tap(x,y+167,389,52,"Taksiye çık","₺3.100 +"))Work(Job.Taxi);
                if(Tap(x,y+229,389,52,"Depo kontratı","₺12.000"))Work(Job.Depot);
                if(Tap(x,y+291,389,52,"Çırağan Sprinti","₺6.400"))Work(Job.Sprint);
                if(Tap(x,y+353,389,52,"Üç Köprü","₺18.500"))Work(Job.Circuit);
                Label(x,y+424,391,81,"Kurye motoru ücretsiz. Hasarsız ve zamanında teslimat, seri primi kazandırır.",17,Sub,false,TextAnchor.MiddleLeft,true);
            }
            x+=430;
            Label(x,y,374,27,"KISAYOLLAR",15,Amber,true);
            if(Tap(x,y+43,393,52,"Hikâye","0"+Mathf.Min(7,save.chapter+1)+" / 07"))Open(Panel.Story);
            if(Tap(x,y+105,393,52,"Oto Pazarı","Rota"))s.Mark(Sites[8].P,Sites[8].Name);
            if(Tap(x,y+167,393,52,"34 Garaj","Rota"))s.Mark(Sites[2].P,Sites[2].Name);
            if(Tap(x,y+229,393,52,"Paket motoru","Rota"))s.Mark(s.Scooter.Pos,"Paket motoru");
            if(Tap(x,y+291,393,52,"Aracımı bul",s.Own?.Info.Name??"Yok",0,s.Own!=null))s.Mark(s.Own.Pos,s.Own.Info.Name);
            if(Tap(x,y+353,393,52,"Sağlık paketi","₺600   /   "+save.medkits)){
                if(save.money<600)Notice("Bakiye yetersiz.");
                else if(save.medkits>=5)Notice("En fazla 5 paket taşıyabilirsin.");
                else {save.money-=600;save.medkits++;s.Checkpoint();s.Sfx(2);Notice("Sağlık paketi alındı. T ile kullan.");}
            }
            if(Tap(x,y+434,393,61,"Şehir haritası","TAB",Coral))Open(Panel.Map);
        }
        void Port(){
            Box("ŞEHİR HATLARI    /    ÜCRETSİZ",Sites[9+s.PortIndex].Name,626,350);
            float x=left+28,y=top+125;
            Label(x,y,570,84,"Varış     /     "+Sites[9+s.FerryEnd].Name+"\nSeyir sırasında kamerayı çevirebilir, F ile geçişi tamamlayabilirsin.",17,Sub,false,TextAnchor.MiddleLeft,true);
            if(Tap(x,y+119,570,59,"Vapura bin","",Coral))s.BoardFerry();
        }
        void Conversation(){
            var n=s.Contact;
            if(n==null){s.Resume();return;}
            Box("SOKAK    /    "+District(n.Pos),Session.Names[n.Id%Session.Names.Length],681,405);
            string[] stories={"Sahilden karşıya vapur kalkıyor. İskelede E’ye bas. Tekne de hemen yakınında.","Eski bir araba bile iş görür. Oto Pazarı’nda Serçe’ye bak. Taksicilik iyi bırakıyor.","Derya’yı arıyorsan yeşil tabelayı bul. Dükkânı köprünün güneyinde.","Yıldız tarafında bir koleksiyoncu var. Poyraz için iyi para ödüyor."};
            string body=n.Helped?"Sağ ol, yine denk geldik.":stories[n.Id%4]+"\n\nMüsaitsen şu emaneti götürür müsün?";
            Label(left+29,top+135,623,136,body,20,White,false,TextAnchor.UpperLeft,true);
            if(Tap(left+28,top+304,399,57,"Emaneti al","₺1.800 +",Coral,!n.Helped))Work(Job.Favor);
            if(Tap(left+442,top+304,211,57,"Hoşça kal"))s.Resume();
        }
        void Heist(){
            Box("RİTİM    /    "+Sites[s.PuzzleShop].Name,"İşareti yakala",740,426,false);
            float x=left+28,y=top+122;
            Label(x,y,660,52,"Çizgi turkuaz alandayken boşluk tuşuna bas veya aşağıya tıkla.",18,White);
            Fill(x,y+83,684,49,Tile);
            Fill(x+684*(s.PuzzleCentre-s.PuzzleWidth*.5f),y+83,684*s.PuzzleWidth,49,Aqua);
            Fill(x+684*s.Needle-3,y+74,6,67,White);
            Label(x,y+154,441,31,"Başarı   "+s.PuzzleHits+" / "+s.Needed,19,Aqua,true);
            Right(x,y+154,684,31,"Hata   "+s.PuzzleMiss+" / 3",18,Coral);
            if(Tap(x,y+214,684,58,"Şimdi","BOŞLUK",Coral))s.Beat();
        }
    }
}
