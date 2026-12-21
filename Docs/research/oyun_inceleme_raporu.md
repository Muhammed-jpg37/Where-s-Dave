# Where's Dave? Oyun inceleme raporu

**21.12.2026 · Teslim: 22.12.2026** · Hazırlayan: Claude (Opus 5.5), İlhan'ın isteğiyle

> **Durum:** Paket A, B, C ve D uygulandı (21.12.2026). Görünürlük hedefi (%35) 34 yeni günde ortalama %32 ile tuttu. Aşağıdaki sayılar düzeltmeden önceki ölçümlerdir.

## 1. Özet

Oyun teknik olarak sağlam: çökme ve konsol hatası görmedim. Asıl sorun **oynanış dengesi**. Şu an oyun "Dave'i ara" değil, "Dave'i hemen gör, sonra acıkmasını bekle" oyunu.

| Ölçüm | Sonuç |
| :-- | :-- |
| Botun kazandığı gün | 30 günün **17'si (%57)** |
| Dave'in yerini her an bilen botun kazandığı gün | 15 günün yalnızca **8'i**. Yani bazı günler ne yapsan kazanılmıyor |
| Dave'in ilk görüldüğü an | En geç **12. saniye** |
| Dave'in görünür olduğu süre | Günün ortalama **%78–89'u** |
| Kap başına "aç değil" cevabı | Günde ortalama 14–17 kap, **13–15'i boşa** |
| Hiç ipucu ve tanık kullanmadan kazanılan gün | 17 galibiyetin **10'u** (8'i Dave'in yerini zaten bilen botun, 2'si bilmeyen botun) |

**Önerim:** önce Paket A (oynanışı kurtarır), sonra B (görünüş ve hikâye), vakit kalırsa C. Ayrıntı ve sıra 7. bölümde.

## 2. Nasıl inceledim
- **Gerçek oyunda 46 tam gün:** Yazdığım bot park sahnesinde oynadı; yürüdü, koştu, kap koydu, Dave'i eve götürdü. 30 gün mevcut ayarla, 16 gün düşük açlık eşiğiyle.
- **Hızlı modelde 44.000 gün:** Sadece Dave'in ihtiyaçlarını hesaplayan ayrı bir model; 11 farklı ayarı 4.000'er günle karşılaştırdı.
- **Kod, sahne, veri ve GDD** karşılaştırması; ekran görüntüleri; yerel modelle 100'den fazla gerçek soru.

**Sınırlar:** Bot insan değildir, sıkılmaz ve Dave'i 25 metreden hatasız fark eder. Bot Dave'e hep yürüyerek yaklaştığı için saklanma davranışı bu günlerde hiç tetiklenmedi. Performansı, ses dengesini ve gerçek klavyeyle tam turu ölçmedim.

## 3. Bu istekte yaptıklarım (tamamlandı)

### Kaelen
**Haklıydın:** Kaelen'in modeli hiç yoktu, yalnızca adı yazıyordu. Yazı da duvarın içinden göründüğü için parktan bakınca ters okunuyordu.
- Kaelen artık kapısının yanında duruyor: gri topuz, büyük gözlük, çiçekli önlük (GDD'deki tarif). Onunla konuşulabiliyor.
- Tabela artık duvarın arkasından görünmüyor.

![Kaelen](images/review_kaelen.png)

### Serbest konuşma
Eskiden model yalnızca 12 hazır cümleden birini seçebiliyordu. Artık herkese istediğini yazabiliyorsun.
- Qwen3-4B modelini indirip kurdum (2,5 GB, ücretsiz, tamamen bu bilgisayarda çalışır). Oyun modeli kendisi açıp kapatıyor.
- Cevaplar bu bilgisayarda genelde 0,1–0,9 saniyede geliyor.
- Dave'i kimin nerede gördüğüne hâlâ oyun karar veriyor. Modelin kedi için uydurduğu yerler cevaptan siliniyor. Filtre kurallara dayanıyor; denemelerde birkaç kaçak bulup kapattım, tek tük yenisi çıkabilir.
- Model yoksa her karakterin kendi yazılmış sohbet cümleleri var. Bunları Unity'de `SO_TalkProfiles` dosyasından düzenleyebilirsin.

![Kaelen ile konuşma](images/review_talk.png)

**Bilinen sınırlar:** Karakterler İngilizce cevap veriyor. "Balkonun altında mı?" sorusuna bilmeden "Hayır" diyebiliyorlar, bazen de önemsiz ayrıntı uyduruyorlar. Model deponun içinde değil; başka bilgisayarda `Tools/Start-DaveModel.ps1` bir kez çalıştırılmalı.

## 4. Kritik sorunlar

| # | Sorun | Kanıt | Çözüm |
| :-- | :-- | :-- | :-- |
| K1 | **Bazı günler kazanılamıyor** | Dave kaba ancak açlığı 0,5'i geçince geliyor. Hızlı modelde günlerin %27'sinde bu hiç zamanında olmuyor | Eşik 0,5 → 0,3 ve yemek yerken açlık yarı hızda düşsün (0,02 → 0,01). Hızlı modelde kazanılabilir gün %73 → **%99,6**, ortanca bekleme 167 sn → **0 sn**. Bu ayarı gerçek oyunda henüz denemedim; orada yalnızca 0,25 eşiği denendi (16/16 kazanıldı) |
| K2 | **Dave saklanmıyor, ortada duruyor** | İlk 12 saniyede görülüyor. Çevre yolundan rotalarının yaklaşık %76'sı açık | Rotalara ve duraklara çit, çalı, duvar, bahçe çiti ekle. Hedef: görünürlük %30–35. K1 ile **birlikte** yapılmalı, yoksa oyun 25 saniyede bitebiliyor |
| K3 | **İpucu, tanık ve tahmin gereksiz** | 17 galibiyetin 10'unda hiç ipucu veya ifade yok; bot tahmin hakkını hiç kullanmadı, oyun da istemiyor | Kap sayısını sınırla (günde 3). Yeni ipucu veya tanık ifadesi +1 kap versin. Doğru tahmin Dave'i o durakta 20 sn daha tutsun. Araştırmak böylece işe yarar |
| K4 | **Sir Aleric elinde tabanca tutuyor** | Modelin içinde `Pistol` parçası var | Parçayı kaldır. Şiddetsiz oyunda teslim edilemez |
| K5 | **Dave her gün aynı yerde başlıyor** | 4.000 günün 4.000'inde ilk durak market arkası | Gün başında rastgele durak (son günküyle aynı olmasın), oyuncudan uzakta |

![Aleric (en solda) ve karakterler](images/review_characters_before.png)

## 5. Önemli eksikler

| # | Eksik | Çözüm |
| :-- | :-- | :-- |
| O1 | **Hikâye yok.** Açılış konuşması, yavru kediler ve Kaelen'in komşuları affettiği final oyunda bulunmuyor | Kaelen'le kısa açılış, serada uyuyan 3 yavru kedi, 4–5 cümlelik final ekranı |
| O2 | **Kaelen'in uyarıları oyuncuya görünmüyor.** Son 60 saniyede yalnızca çan çalıyor; 4. dakikadaki ipucu ise sadece hiç kanıt toplanmadıysa çıkıyor | Kaelen ipucu kartını kullan (4. dakika ve son 60 sn) |
| O3 | **Kap tuşu öğretilmiyor.** Menüde F, Shift ve Esc yazmıyor | Menüye ve ilk dakikaya kısa yönlendirme; "kapıya yürü, koşma" ipucu |
| O4 | **Boş ve düz görünüm** | Çit, çiçek, çalı, bank, lamba, posta kutusu; CC0 doğa paketi. K2 ile aynı iş |
| O5 | **Kaelen'in kapısı evin arka tarafında**, parktan görünmüyor | Evi çevir veya teslim noktasını parka bakan yüze al |
| O6 | **Karakterler tarife uymuyor.** Wren küçültülmüş bir yetişkin; Bram'ın bıyığı ve önlüğü yok; Aleric genç ve takım elbiseli | Kaelen'de kullandığım yöntemle parça ekle: Bram'a bıyık ve önlük, Aleric'e gri saç ve önlük, Wren'e kırmızı ceket ve çocuk oranları |
| O7 | **Saatler çelişiyor.** Tanık "02:10'da gördüm" diyor (geçen süre), ekran ise kalan süreyi gösteriyor | İkisini de gün saatine çevir: 09:00 sabah, 19:00 gün batımı |
| O8 | **Dave kaçarken yavaş.** 3,4 m/sn; oyuncu yürürken 3,5. Ayardaki 5 m/sn hiç kullanılmıyor | Kaçışta ayarlı hızı kullan |
| O9 | **Eve dönüş sıkıcı.** Dave 2 m/sn ile geliyor; seradan eve en az 48 saniye, oyuncu sürekli durup bekliyor | Takip hızını 3,3 m/sn yap |
| O10 | **Kabın hatası anlaşılmıyor.** Tok Dave için bekleme süresi yok, oyuncu ne yapacağını bilmiyor | "Biraz sonra dene" ve Dave'in üstünde açlık işareti; kap yerdeyken acıkırsa gelsin |

![Park, akşam](images/review_park_evening.png)

## 6. İyileştirmeler

| # | Konu | Çözüm |
| :-- | :-- | :-- |
| I1 | Durak numaraları yerde dev harflerle yazıyor | Kaldır; yerleri ipucu ve harita anlatsın |
| I2 | Başlangıçta mavi prototip zemini var | Kaldır, yerine küçük bir patika |
| I3 | Defter ve diyalogdaki gri düğmeler menüyle uyumsuz | Menüdeki düğme stilini kullan |
| I4 | HUD büyük ekranda (4K) küçük kalıyor | Menülerdeki ölçeklemeyi HUD'a da uygula |
| I5 | Harita yalnızca numaralı kareler | Menüdeki park çizimini arka plan yap, tanık notlarını durağa bağla |
| I6 | Çelişen ifadeler yan yana gösterilmiyor (GDD'de var) | Defterde durak bazlı gruplama |
| I7 | "İpucu göster" hangi ipucu olursa olsun çalışıyor | İpucu seçtir; ilgili ipucu yeni bilgi açsın |
| I8 | Isolde'nin yanlış durağı hep listedeki ilk durak | Rastgele başka bir durak |
| I9 | Sesler yapay ve geçici | CC0 miyav, adım, kuş ve gitar müziği; müzik ve efekt için ayrı ses ayarı |
| I10 | Dave'in yeme ve uyuma animasyonu yok | Kodla basit duruş: uyurken yat, yerken başını eğ |
| I11 | Kodda sabit sayılar, kullanılmayan 3 ayar | Ayar dosyalarına taşı, kullanılmayanları sil |
| I12 | Build'e test sahneleri de giriyor | Yalnızca menü ve park sahnesi |
| I13 | İlerleme tablosu ve `backoff.md` eski | Teslimden önce güncelle |

## 7. Uygulama planı

| Paket | İçerik | Neden bu sırada | Nasıl doğrulanacak |
| :-- | :-- | :-- | :-- |
| **A. Oynanış** | K1, K2, K3, K4, K5, O2, O8, O9, O10 | Oyunu gerçekten oynanır yapan kısım | Aynı bot tekrar oynar. Hedef: her gün kazanılabilir, dürüst bot %60–80, görünürlük %35 altı |
| **B. Görünüş ve hikâye** | O1, O3, O4, O5, O6, O7, I1, I2, I3, I4 | Notu ve ilk izlenimi en çok etkileyen kısım | Ekran görüntüleri ve senin turun |
| **C. Vakit kalırsa** | I5–I11 | Eksikliği oyunu bozmaz | Testler |
| **D. Teslim** | Yeni build (onayınla), I12, I13, klavyeyle tam tur, teslim klasörü | Bugünkü build eski; Kaelen ve serbest konuşma içinde yok | Build'i sen oynarsın |

## 8. Senden gereken kararlar
1. **Hangi paketler uygulansın?** Önerim A + B + D.
2. **Kap sınırı (K3) tasarımı değiştiriyor.** GDD'de kap sınırsız. Önerim günde 3 kap ve araştırdıkça +1.
3. **Model teslime eklensin mi?** Klasör yaklaşık 2,5 GB. Yükleme sınırı varsa oyunu modelsiz verip kurulum scriptini eklemeyi öneririm; oyun modelsiz de çalışıyor.
