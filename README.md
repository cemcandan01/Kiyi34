# KIYI 34 · UFUK

İstanbul’dan esinlenen tek oyunculu, stilize bir açık dünya sürüş oyunu. Bir ses kaydıyla Çırağan’da başlıyorsun. Kardeşin Efe kayıp. Onu son gören kişi Derya, elindeki ilk ipucu ise sarı bir taksi.

![Vapur, iskele ve Boğaz Köprüsü için model önizlemesi](Docs/Iskele.png)

*Bu sayfadaki üç görsel, oyunun C# koduyla üretilen modellerinin ayrı bir yazılımsal çizicide alınmış önizlemeleridir. Unity oyun ekranı, shader sonuçları ve arayüz bunlardan farklı görünebilir.*

## Windows’ta başlatma

**Unity 6000.3.9f1** ve Windows masaüstü desteği gerekiyor. Unity Hub’da etkin bir lisans bulunmalı. Oyun gömülü Unity modüllerini kullanıyor. Harici varlık paketi, ücretli eklenti veya API anahtarı gerekmiyor.

1. [Projeyi indir](https://github.com/cemcandan01/Kiyi34/archive/refs/heads/main.zip) ve ZIP’i klasöre çıkar.
2. Unity Hub’da **Add project from disk** ile `Assets`, `Packages` ve `ProjectSettings` içeren ana klasörü aç.
3. **Kiyi 34 → Istanbul sahnesini ac** menüsünü seç veya [Istanbul.unity](Assets/Scenes/Istanbul.unity) dosyasını aç. Üstteki **Play** düğmesine bas. Kamera, şehir ve araçlar oyun başlarken kurulur. Düzenleme görünümünde yalnızca başlangıç nesnesini görmen normal.
4. Bağımsız sürüm için **Kiyi 34 → Windows 64 derle ve oyna** menüsünü seç. Çıktı `Builds/Windows/Kiyi34.exe` olur. Dağıtım için Windows klasörünün tamamı gerekir.

Editör kapalıysa [Oyna.cmd](Oyna.cmd) dosyasına çift tıklayabilirsin. İlk seferde Unity’yi çağırıp derler. Sonraki açılışlarda mevcut EXE’yi çalıştırır. Kod değiştiğinde yenilemek için `Oyna.cmd derle` kullan. Özel Unity kurulumunda `UNITY_EDITOR` değişkeni doğrudan `Unity.exe` yolunu alır. Derleme günlüğü `Builds/Unity.log` konumundadır.

## Ufuk 0.5 · Efe’nin kaseti

Yeni oyunda 15 saniyelik açılışı Enter, Boşluk veya Esc ile geçebilirsin. Mevcut kaydında **L → Açılışı yeniden izle** seçeneği seni sahne bitince günlüğe geri getirir. Bu gösterim için ayrı bir oyun oturumu kullanılır.

- Sol üstte bölüm adımını ve rota uzunluğunu, küçük haritanın üstünde sıradaki dönüşü görürsün. **Tab** ile haritayı aç. Sarı işaret hedefi, turuncu işaret kendi seçtiğin konumu gösterir.
- Hikâye duraklarına yaya yaklaş ve **E** ile konuş veya nesneyi incele. Seçeneklere tıklayabilir ya da **1** ve **2** ile yanıt verebilirsin. **L → Bölüm notu** son ipucunu ve amacını hatırlatır.
- Şimşek R’yi 145 saniyede getirirsen 5.000 TL prim alırsın. Geç kalırsan teslimata devam edebilirsin.
- **Son teklif** bölümündeki kararın teslimat adresini ve finali değiştirir. Son sürüşte Ortaköy’de yavaşla, **E** ile Efe’yi al ve birlikte garaja dön.

## İlk sürüş

![Çırağan’da başlangıç, kurye motoru ve taksi](Docs/Sahil.png)

**800 TL, bir sağlık paketi ve sıfır otomobil** ile başlarsın. İlk beş dakika için iki yol var.

- **Kurye ol.** J ile yemek işini seç, turuncu kutulu motora yürü ve F ile bin. İlk paket hazır. Sonraki işlerde paketi işaretli noktadan E ile alırsın. Yavaşlayıp E ile teslim et. Zamanında varmak ve aracı sarsmadan sürmek prim getirir. 7.500 TL’ye Serçe 84 alabilir, ardından kendi aracında J ile taksiye çıkabilirsin.
- **Efe’nin izini sür.** Sarı hedefteki taksiyi al. Devriyelerden uzaklaş. Takip sayacı dolduktan sonra Derya Oto’ya dön ve ışıklı çizgilerin arasına yavaşça gir. Hasar, aracın satış değerini düşürür. Hikâye yedi bölümden oluşur.

Telefon ve harita serbest dolaşımda da kullanılabilir. Özel işaret standart hedefin yerini alır. Görev rotasına dönmek için haritadan işareti kaldır.

![Derya Oto teslimat alanı](Docs/Derya.png)

## Mahalleler ve ilerleme

- 2,1 × 2,7 km sınırlar içindeki iki yakada üç köprü, dört iskele, iki vapur hattı, Yenikapı depoları ve Ufuk Havalimanı var. Semtler ve mesafeler oynanış için yeniden düzenlendi.
- Kendi araçlarının motor, tutuş, gövde dayanıklılığı ve rengi ayrı tutulur. Satın alma para, sokaktan alabilme seviye gerektirir. 200 XP’de bir yeni sınıf açılır. En yüksek seviye 5.
- **L → Vitrin** ile sekiz 1/64 modelin ipuçlarını incele. Yaklaşınca yaya olarak E ile topla. Dördüncü model onarımlarda %20 indirim, sekizincisi 5.000 TL ve ücretsiz boya verir.
- Çırağan Sprinti, Üç Köprü ve Boğaz hava turunda kişisel süre rekorları tutulur. İlk halkadan geçince süre başlar.
- Yolcu ve paket işleri, yayalara yardım, depo kontratı, araç teslimatı, kapkaç ve ritim tabanlı üç soygun noktası bulunur. Takip sürerken satış yapılmaz.
- İskelede E ile vapura, F ile tekneye bin. Uçak havalimanındaki pistin güney ucunda. Kalkış için W ile hızlan, halkaların hedef yüksekliklerini takip et. Pistte yavaşlayıp alçaldığında boşluk ile in.

## Kontroller

| Tuş | İşlev |
| --- | --- |
| WASD | Kamera yönüne göre yürü, araçta gaz, fren, geri ve direksiyon |
| F / E | Bin ve in / konuş, teslim al, teslim et, işleme başla |
| Sağ fareyi sürükle / yön tuşları | Yürürken ve araçtayken serbest bakış |
| Z / Q / P | Fareyi kilitle, arkaya bak, kamerayı sıfırla |
| C / fare tekerleği | Kamera mesafesi / yakınlaştırma veya galeride aracı döndürme |
| Shift / boşluk | Koş veya hız takviyesi / el freni ve soygunda ritim onayı |
| Shift / Ctrl | Uçuşta yüksel / alçal |
| J / Tab veya M / L | Telefon / harita / kariyer günlüğü |
| B / sol tık veya K | Darbe moduna gir veya çık / enerji atımı |
| G / T / R | Kapkaç / sağlık paketi / yola, piste veya iskeleye dön |
| N / H / Esc | Radyo / kontroller / duraklat |
| F3 / F8 | Canlı sayaç / 20 saniyelik kare süresi ölçümü |

## Kayıt

Windows’ta `%USERPROFILE%\AppData\LocalLow\Kiyi34\Kiyi34\ufuk-v1.json` kullanılır. Bir önceki kayıt aynı klasörde `.bak` uzantısıyla kalır. Para, XP, bitmiş bölümler, çözülen ipuçları, hikâye kararı, araçlar, modifikasyonlar, rekorlar ve vitrin saklanır. Tekrar girişte sahilde başlarsın. Yarım kalan görev, takip, geçici araç ve konum saklanmaz. Eski tarayıcı kaydı içe aktarılmaz.

## Performans ve test

[Son test sonuçları ve doğrulama kapsamı](Docs/Testler.md)

**Ayarlar → Akıcı** gölgeleri ve MSAA’yı kapatır, ayrıntı ve görüş mesafesini azaltır, kare hızını 60 ile sınırlar. **Detaylı** profilin sınırı 120’dir. Bunlar hedef sınırlar. Gerçek FPS donanıma, çözünürlüğe ve sahneye bağlıdır.

Aynı rotayı iki profilde de F8 ile sür. Duraklatma ölçüme dahil olmaz. P50 ortanca kare süresidir. P99, karelerin %99’unun altında kaldığı süreyi gösterir. 33,33 ms üzerindeki karelerin sayısı, kısa takılmaları karşılaştırmaya yarar. F8 ile sonucu kapatıp yeni ölçüm başlatabilirsin.

- [Tests/Verify.ps1](Tests/Verify.ps1) kurulu Unity’nin Roslyn derleyicisini ve Mono çalışma zamanını kullanır. Kök dizinde PowerShell üzerinden `./Tests/Verify.ps1` çalıştır. Özel kurulumda `-Editor` parametresi Unity’nin Editor klasörünü alır.
- [Tests/Run.cs](Tests/Run.cs) görev durumları, çarpışmalar, rota erişimi, uçuş, seferler ve ilerlemeyi sınar. Bazı durum testleri karakteri doğrudan ilgili noktaya yerleştirir.
- [Tests/Pilot.cs](Tests/Pilot.cs) ilk kurye teslimatını ve taksiyle ilk hikâye görevini simülasyona direksiyon, gaz ve etkileşim girdileri vererek baştan sona yürütür.
- [Tests/Models.cs](Tests/Models.cs) model tamponlarını, yüzey normallerini, üçgen dizinlerini ve tekerleklerin yere oturuşunu denetler.
- **Kiyi 34 → Dogrula** gerçek editörde sahneyi, shader yüklemesini, JSON dönüşümünü ve örnek ada modelini kontrol eder.

Bu geçiş sürümünde C# derlemesi, simülasyon ve model testleri çalıştırıldı. Otomatik Unity oturumunda lisans istemcisi başlatılamadığı için editörde Play testi, Windows paketlemesi ve gerçek GPU performansı henüz doğrulanmadı.

## Kod düzeni

- [Simülasyon](Assets/Kiyi34/Runtime/SimSession.cs) 120 Hz sabit adımla ilerler. `Sim*.cs` dosyaları Unity’den bağımsızdır. Araçlar yatay düzlemde hız, yanal kayma, gövde eğimi ve çarpışma tepkisi hesaplar. Tam süspansiyon veya deformasyon simülasyonu yoktur.
- [Şehir](Assets/Kiyi34/Runtime/Quarter.cs) 100 metrelik adalarda üç ayrıntı düzeyi kullanır. [Çizici](Assets/Kiyi34/Runtime/HarbourRenderer.cs) paylaşılan modelleri kameraya göre seçer. Her dükkân, pencere ve tekerlek için ayrı sahne nesnesi üretmez. Küçük çevre süsleri dekoratiftir.
- [Oyunun başlangıcı](Assets/Kiyi34/Runtime/KiyiGame.cs), [kamera](Assets/Kiyi34/Runtime/ChaseCamera.cs), [arayüz](Assets/Kiyi34/Runtime/GameUI.cs) ve [derleme](Assets/Kiyi34/Editor/Build.cs) birbirinden ayrıdır.
