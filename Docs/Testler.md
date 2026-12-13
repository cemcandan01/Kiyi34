# Kıyı 34 · Doğrulama notları

13 Aralık 2026 · Windows · Unity 6000.3.9f1 · Built-in Render Pipeline

## Çalıştırılan kontroller

| Alan | Yöntem | Sonuç |
| --- | --- | --- |
| Oyuncu, Unity editörü ve derleme araçları | Unity kurulumundan Roslyn ve .NET Standard 2.1 referansları | Üç C# derlemesi de geçti |
| Oyun mantığı | [Run.cs](../Tests/Run.cs) ve Unity ile gelen Mono | 1.917 kontrol geçti |
| Navigasyon | 18 mekân, 12 durak ve 5 hikâye noktası arasında 1.190 yönlü çift | Tüm hedeflere ulaşıldı, rota parçalarında engel bulunmadı |
| Yedi bölüm | Görev durumları, ritim, teslimat ve araç açılması | Yedi bölüm tamamlandı. Bu tur bazı adımlarda konumları doğrudan kurar |
| Hikâye akışı | Diyalog konumları, yanlış kutu, rota işaretini kaldırma, kayıt nesnesiyle oturumu yeniden kurma | Beş noktada karakterler ayrı duruyor. Alternatif teslimat adresi korunuyor ve yanlış garaj bölümü bitirmiyor |
| Son sürüşler | 145 saniye sınırında ve bir saniye geç teslimat, Efe’nin araca binmesi ve yol sohbeti | Prim farkı 5.000 TL. İki teslimat da ilerliyor. Efe alınmadan son bölüm kapanmıyor |
| İlk kurye ve ilk taksi hikâyesi | [Pilot.cs](../Tests/Pilot.cs) ile sabit adımlı hareket, gaz, fren ve direksiyon komutları | İki bağımsız koşu da geçti. Konum atlaması yapılmadı |
| Vapur | Dört kalkış noktası, karşı iskele ve köprü altı payı | Dört geçişte de doğru varış, adaya temas yok |
| Uçuş | Otomatik kalkış, yön ve irtifa girdileri | Yedi halka geçildi. Koşu toplamı yaklaşık 62,46 simülasyon saniyesi |
| Modeller | [Models.cs](../Tests/Models.cs) ile köşe, indis, normal ve aks kontrolleri | 241 varyant geçti. 499.015 üçgen, tüm test modellerinin toplamıdır |
| Direct3D | Unity’nin CGIncludes dosyalarıyla vertex ve fragment aşamalarının ayrı derlenmesi | Sis, gölge ve instancing birleşimlerinden seçilen 12 aşama geçti |

### İki giriş senaryosu

- Kurye testinde başlangıç noktasından motora yüründü, ilk yemek alındı ve Yıldız’daki hedefte teslim edildi. Bakiye 800 TL’den 4.117 TL’ye çıktı.
- Ayrı bir yeni oyunda sahildeki taksi alındı. Takip yaklaşık 11,46 simülasyon saniyesinde bitti. Araç Derya Oto’ya geri sürüldü, ilk bölüm kapandı ve bakiye 17.300 TL oldu.

Her iki senaryo da C# simülasyonuna komut verir. Fiziksel klavye, fare, HUD ve Unity sahnesi bu testlerin dışındadır.

## Editör ve performans

Bu oturumda Unity Licensing Client, Windows sistem bilgisine erişemedi ve lisans başlatma aşamasında zaman aşımına uğradı. Play, Windows EXE, gerçek kare hızı ve kayıt dosyasının Unity içindeki JSON dönüşümü doğrulanmadı.

Etkin lisanslı editörde önce **Kiyi 34 → Dogrula** komutu, ardından İstanbul sahnesinde Play kullanılabilir. Son performans karşılaştırmasını bağımsız Windows sürümünde, aynı çözünürlük ve kamera mesafesiyle yapmak gerekir.

1. F3 ile sayaçları aç. Sahil yolunda yön tuşları ve sağ fare ile bakışı kontrol et. Yürüyüşte, motorda ve otomobilde tekrarla.
2. F8 ile 20 saniye ölç. Aynı çizgide iki grafik profilini karşılaştır. P99 ve 33,33 ms üzerindeki kareleri not et.
3. Derya Oto’ya girerken arka kameranın duvarın dışına çıkmadığını, kaldırımda tekerleklerin zemini izlediğini ve uzaktaki cephelerin titremediğini kontrol et.
4. Mevcut kayıtta L ile günlüğü aç, açılışı yeniden izle ve göreve dön. Konum, hedef, sayaç ve araç aynı kalmalı. Bir ipucunu çözdükten sonra çıkıp devam et. Çözülmüş ipucu tekrar istenmemeli.
5. Bir otomobil satın al, boya, kaydet ve tekrar aç. Seçilen aracın, bakiyenin ve modifikasyonların korunduğunu doğrula.
