# Rapor: Alien: Isolation'daki Xenomorph AI → Dave için "kaçan" yapay zekâ

**Tarih:** 09.12.2026 · **Hazırlayan:** Claude (Opus 5.5), İlhan'ın isteğiyle · **Durum:** ✅ ONAYLANDI (İlhan, 09.12.2026). A → Faz 7 + 10 (mutlaka); B → büyük harita ile Faz 10b; C → vakit kalırsa ama yüksek öncelikli (kesme listesinde en son); harita 140×140 m. GDD bölüm 5.1b'ye işlendi.

**İstek:** "Dave biraz fazla belli yollardan gidiyor, sokağın ortasından yürüyor, bulması kolay. Alien: Isolation'daki xenomorph'un haritada nasıl çalıştığını ve oyuncuyu takip sistemini araştır. Bunu takip değil kaçma olarak oyunumuza nasıl entegre edebileceğimizi düşün. Haritayı büyüteceğimiz için daha işlevli olur."

---

## 0. Kısa özet (1 dakikada)

- Xenomorph'un korkutuculuğu iki beyinden gelir. **Yönetmen (Director)** her şeyi bilir ama yaratığa sadece *bölge ipucu* verir. **Yaratık** ise kendi duyularıyla (görüş konileri, işitme, yakın algı) karar verir. Arada bir **"menace" (baskı) göstergesi** vardır: oyuncu çok gerildiğinde yaratık geri çekilip havalandırma kanallarına ("backstage") girer.
- Dave'e bunun **tersini** uygularız:
  - Dave oyuncuyu **algılar** ve **ondan kaçar**.
  - Duraklar arasında açık sokak yerine **örtülü yollardan** geçer: çit dipleri, bahçe arkaları, kedi kısayolları. Bunlar Dave'in "kanalları"dır.
  - Bir **Yönetmen** oyunun cozy temposunu korur. Oyuncu çok yaklaşınca Dave kayar; oyuncu çok kaybolunca Dave ipucu bırakır ve miyavlar.
- Bugünkü sorunu ("sokağın ortasından yürüyor") en ucuz ve en etkili çözen tek adım **NavMesh alan maliyetleri**. Dave açık sokağı "pahalı", çit diplerini "ucuz" görür. Bu tek başına yaklaşık yarım günlük iş ve Faz 7'ye girebilir.
- Önerim üç katmanlı:
  - **A:** örtülü rota + algılama + saklanma noktaları. **Mutlaka**, Faz 7 ve 10'a gömülür.
  - **B:** Yönetmen + yakınlık göstergesi + kedi kısayolları (backstage). **Büyük harita ile**, Faz 10b.
  - **C:** öğrenen Dave. **Vakit kalırsa.**
- 22.12 teslimine sığıyor. A ≈ 1,5 gün, B ≈ 1,5–2 gün, C ≈ 0,5–1 gün.
- Ders açısından artı: oyun "Utility AI + tanık hafızası"ndan **"Utility AI + algı tabanlı kaçış + Director AI + tanık hafızası"**na çıkar. Bu "AI in Game Development" dersinde güçlü bir sunum malzemesi.

---

## 1. Araştırma: Xenomorph nasıl çalışıyor?

Ana kaynak Tommy Thompson'ın (AI and Games) iki makalesi. İkincisi oyunun mod araçlarıyla davranış ağacının içine bakıyor. Kaynak listesi en sonda.

### 1.1 İki beyin: Yönetmen + Yaratık
- **Yönetmen (macro AI):** hem yaratığın hem oyuncunun yerini her an bilir. Görevi tempo yönetmek. Ara ara yaratığı oyuncunun **genel bölgesine** yollar ama asla tam konumu söylemez. Bir "iş/görev sistemi" (utility tabanlı) ile yaratığa *görev + gidilecek yer + öncelik* verir. Tasarımcılar yaratığın hiç bakmayacağı alanlar da işaretleyebilir.
- **Yaratık (micro AI):** duyuları ve davranış ağacıyla oyuncuyu **kendisi bulmak zorunda**. Altın kural: *Yönetmen bilir, yaratık bilmez.* Yaratık hile yapmaz. Tüm kampanyada yalnızca iki ışınlanma var, ikisi de ara sahne için.

### 1.2 Menace (baskı) göstergesi
- **Yükselten durumlar:**
  - yaratık oyuncuya kısa yürüme mesafesindeyse,
  - oyuncu yaratığı doğrudan görüyorsa,
  - hareket sensöründe yakındaysa.
- Başka bir odadaysa gösterge daha yavaş yükselir.
- Gösterge tavan yapınca Yönetmen yaratığı **komşu bölgelere ya da havalandırmaya** yollar ("backstage"). Oyuncu nefes alır ve ilerleyebilir.
- **Ayarlanan değerler:** geri dönüş bekleme süresi (cooldown), "git" denmeden önce tavanda kalma süresi, bir sahne bölümünde en fazla kaç kez baskı yapılacağı.

### 1.3 Davranış ağacı ve "kilitli" davranışlar
- 100'den fazla düğüm var, kökte yaklaşık 30–36 dal: saldırı, sesi araştırma, kanala girip çıkma, ateşten kaçma…
- Bazı dallar **başta kilitli**, oyun ilerledikçe açılıyor. Örnek: dolapları kontrol etmek ya da küçük kanallara girmek, ancak oyuncu bu yöntemlerle **tekrar tekrar kaçtıktan sonra** açılır. Bu da "yaratık öğreniyor" hissi yaratır.
- **Adillik kuralı:** kilit açılmaları oyuncunun *ölmesine* bağlı değil. Oyuncu neyi yanlış yaptığını anlayabilmeli.
- **Alevli silaha karşı:** yaratık önceki karşılaşmaları hatırlar, yaklaşımını değiştirir (tıslama, kanaldan pusu, farklı açılardan yanaşma).

### 1.4 Duyular
- **Dört görüş konisi:**
  - normal (uzun, önde),
  - odaklı (dar, daha uzun),
  - çevresel (kısa, çok geniş),
  - yakın (çok kısa, neredeyse her yöne).
- **Görüş birikimi:** hedef koninin içinde **bir süre kalmalı**. Sinyal birikir, eşiği geçince davranış değişir. Işık ve duman görüşü azaltır. Arkasını kısa ışınlarla kontrol eder, yani dibinden sessizce geçilemez.
- **İşitme:** çömelme, yürüme ve koşma ayrı ses yarıçapları. Silah ve vuruş sesleri çok daha hızlı tetikler. Uzak bir ses yaratığı araştırmaya koşturur, yüksek ses onu kanaldan bile çıkarır.
- **Bellek:** her algı zamanla **söner** ve unutulur.

### 1.5 Arama davranışı
- Optimal değil, **kasten dolambaçlı** arar: yakındaki noktaları görünürlüğe göre ama karışık sırayla gezer, geri döner ("bir daha bakayım").
- **Arama noktaları** (gidilir) ve **gözetleme noktaları** (durup etrafa bakılır) vardır.
- **Halka araması:** ilk arama tam daire, sonrakiler giderek daralan halka. Merkezden asgari bir mesafe korunur.
- **Kanallarda:** yaratık görünmez, sadece sesi duyulur. Sesler yaratığın gerçek konumundan çalar.

### 1.6 Tasarım ilkeleri (bizim için en önemlileri)
1. **"Psikopatça tesadüf":** yaratık hep doğru anda doğru yerde gibi görünür ama bu **senaryolu değildir**, sistemden doğar.
2. **Tempo:** gerilim inip çıkmalı, oyuncuya mola verilmeli.
3. **Hile yok:** yaratık kendi bulduğunu bilir.
4. **Öngörülemez ama okunabilir:** oyuncu çaresiz hisseder ama yine de "ben ondan akıllıyım" diye inanabilir.

---

## 2. Bizim sorunumuz: Dave neden kolay bulunuyor?

Bugünkü durum (Faz 3 yer tutucusu):
1. **Rota:** NavMesh en kısa yolu seçiyor. Mahallede en kısa yol çoğu zaman **sokağın ortası**: açık, düz, her yerden görünür.
2. **Durak seçimi:** şimdilik rastgele (`RandomStopSelector`). Utility AI Faz 7'de gelecek ama o da *nereye* gidileceğini seçer, *nasıl* gidileceğini değil.
3. **Algı yok:** Dave oyuncuyu hiç fark etmiyor. GDD'deki tek tepki "oyuncu 4 m içinde koşarsa saklan". Bu da ikili (var/yok), sadece mesafeye bakıyor ve görüş/duvar hesaba katılmıyor.
4. **Küçük harita (80×80 m):** sokağın bir ucundan neredeyse her durağı görüyorsun. Harita büyüyünce (Faz 10b) bu kendiliğinden azalır, ama Dave yine ana caddeden yürürse sorun büyük haritada da sürer.

**Hedef his:** Dave bir *kedi*: duvar dibinden gider, çitin altından sıvışır, insan görünce donar, sonra çalılığa dalar. Oyuncu Dave'i **gözüyle tarayarak değil, ipuçlarıyla akıl yürüterek** bulmalı. Bu, GDD'nin çekirdek döngüsüyle (ipucu → komşu → defter → tahmin) birebir örtüşüyor.

**Cozy sınırı:** Dave korku oyunu yaratığı değil. Kaçış sistemi oyunu **imkânsız** değil, **hak edilmiş** yapmalı:
- Dave hiç ışınlanmaz.
- Oyuncunun önünde ise her zaman takip edilebilir izler olur: zil sesi, pati izi, hışırdayan çalı.
- Gün sonuna doğru Dave yorulur ve yakalanması kolaylaşır.

---

## 3. Önerilen sistem: "Ters Xenomorph"

```
   DaveDirector (macro, her şeyi bilir)          ← Yakınlık göstergesi, tempo, "gerçek konumu söylemez"
        │  görev: "şu bölgeye çekil" / "iz bırak" / "dinlen"
        ▼
   DaveBrain (micro)                              ← mevcut FSM: Decide / Walk / Activity / Hide / GoToBowl
        ├─ IStopSelector (Utility AI, Faz 7)      ← NEREYE gidecek
        ├─ DaveRouting (alan maliyetleri, kısayol) ← NASIL gidecek (örtülü yol)
        └─ DaveSenses (görüş konileri + işitme)    ← oyuncuyu FARK EDİYOR mu
```

Mevcut kod buna hazır:
- `DaveBrain` zaten durum makinesi.
- `SetStopSelector()`, `StartHide()` ve `StartGoToBowl()` kancaları var.
- Dave'in kendi NavMesh ajan tipi var.

Yeni parçalar bu kancalara takılır, yani baştan yazmak gerekmez.

### 3.1 Katman A1: Örtülü rota ("sokağın ortasından yürümesin")
**Unity yöntemi:** NavMesh **alan tipleri** ve **alan maliyetleri** (ayrıca `NavMeshModifier` / `NavMeshModifierVolume`).

| Alan (yeni) | Nerede | Dave için maliyet (öneri) | Oyuncu |
| :-- | :-- | :-- | :-- |
| `Street` | Asfaltın ortası | **6** | normal |
| `Sidewalk` | Kaldırım | 3 | normal |
| `Cover` | Çit/duvar diplerinde 1 m'lik şerit, bahçeler, ağaç altı | **1** | normal |
| `CatPath` | Sadece Dave: çit altı boşlukları, çit üstü, balkon altı | **0.8** | geçemez |

- Dave en kısa yolu değil **en ucuz** yolu seçer. Böylece doğal olarak çit diplerinden ve bahçe arkalarından gider, sokağı ancak **kısa ve dik geçişlerle** keser. Kediler de böyle yürür.
- Maliyetler `SO_DaveSettings` içinde durur (`agent.SetAreaCost`), sabit sayı yok.
- **Ölçülebilir hedef (test edilebilir):** "Görünürlük oranı". Dave'in rota üzerinde geçirdiği zamanın yüzde kaçında ana caddeden görünür olduğunu ölçeriz (sokak ekseninden ışın örnekleme). Hedef **%30'un altı** (şu an tahminen %70+). Bunun için bir PlayMode testi yazılır.
- **Maliyet:** yaklaşık 0,5 gün. Faz 7'ye gömülür.

### 3.2 Katman A2: Duyular ve farkındalık (xenomorph'un duyuları, tersine)
Mevcut "4 m içinde koşarsa saklan" kuralının yerine **birikimli farkındalık** gelir:

| Duyu | Öneri değer | Not |
| :-- | :-- | :-- |
| Normal görüş konisi | 12 m, 100° | Önüne bakar |
| Çevresel koni | 5 m, 220° | Yan tarafı sezer |
| Yakın algı | 1.5 m, 360° | Dibine sessizce sokulamazsın (xenomorph'un "arka gözleri") |
| İşitme: koşma | 10 m | Koşmak kediyi kaçırır (GDD ruhuna uygun) |
| İşitme: yürüme | 3 m | Yavaş yürümek ödüllendirilir |
| İşitme: zıplayıp yere inme | 5 m | Zıplama tamamen bedava olmasın |
| Görüş engeli | Raycast | Çit, ev, duvar görüşü keser |

- **Farkındalık değeri** 0–1 arası: duyular onu besler, zamanla söner (≈0.2/s).
- **Eşikler:**
  - **Habersiz** (< 0.3)
  - **Şüpheli** (0.3–0.6): durur, kulak diker, oyuncuya bakar. Oyuncuya "dikkat, fark ediliyorsun" sinyali.
  - **Tetikte** (0.6–1): yavaşça uzaklaşır, örtüye yönelir.
  - **Ürkmüş** (1): koşarak en yakın saklanma noktasına kaçar → `Hide`.
- **Mama kabı kuralı:** Dave **Ürkmüş** iken mamaya gelmez. Oyuncunun yaklaşımı (yavaş yürüme, kabı Dave görmeden koyma) bir **yetenek** olur.
- Bütün değerler yeni bir `SO_DaveSenses` asset'inde durur.
- **Maliyet:** yaklaşık 0,5–0,75 gün. Faz 10'daki "hiding" işinin yerine geçer.

### 3.3 Katman A3: Saklanma noktaları (xenomorph'un "arama/gözetleme noktaları", tersine)
- Tasarımcı haritaya `HideSpot` işaretleri koyar: çalı içi, bank altı, araba altı, saksıların arkası, serada masa altı.
- Ürkünce Dave saklanma noktalarını puanlar:
  - oyuncudan uzaklık (+),
  - oyuncunun noktayı görememesi (+, raycast),
  - Dave'in oraya oyuncudan önce varması (+),
  - oyuncuya doğru koşmayı gerektirmesi (−).
- Saklanma bitince (15 s, GDD) Dave hemen çıkmaz, önce **"kafasını uzatır"** (peek): etraf temizse rotasına döner.
- **Adillik:** saklanan Dave görünmez değildir. Kuyruk ucu görünür, çalı hışırdar, zil hafifçe çalar.
- **Maliyet:** yaklaşık 0,5 gün. Faz 10'da.

### 3.4 Katman B1: Dave Yönetmeni + "Yakınlık göstergesi" (menace göstergesinin cozy versiyonu)
**DaveDirector** hem Dave'in hem oyuncunun yerini bilir ama Dave'e **asla oyuncunun konumunu söylemez**. Sadece görev verir.

- **Yakınlık göstergesi (0–1):**
  - **Yükselir:** oyuncu Dave'e yakınsa (yürüme mesafesi), Dave'i görüyorsa, doğru izi takip ediyorsa, Dave'in olduğu durağa bakan bir ipucunu yeni bulduysa.
  - **Düşer:** oyuncu uzakta ya da yanlış yönde oyalanıyorsa.
- **Gösterge tavan yaptığında** ve günün erken saatlerindeyse Yönetmen Dave'e **"backstage'e çekil"** der. Dave bir kedi kısayoluna girer ve bir sonraki durağa **görünmeden** geçer (bkz. B2). Sonra bir **bekleme süresi** (25–40 s) boyunca gösterge yeniden yükselemez. Oyuncunun "neredeyse yakaladım!" anı kaybolmaz: Dave'in kaçtığı yönde taze izler kalır.
- **Gösterge uzun süre çok düşükse** (oyuncu kaybolmuş): Yönetmen tersini yapar.
  - Dave bir durakta daha **uzun** kalır.
  - **Miyavlar** (3D ses).
  - Pencere pervazı gibi görünür bir yerde kısa süre belirir.
  - Yeni bir iz düşer.

  GDD'deki "4. dakikada iz yoksa Kaelen ipucu verir" kuralı da bu Yönetmen'in bir görevi olur.
- **Gün eğrisi (cozy finali korur):**
  - **sabah:** kaçış güçlü (Dave enerjik),
  - **öğleden sonra:** orta,
  - **son 60 s:** Dave yorgun. Algı yarıçapları küçülür, kaçış eşiği yükselir. Ayrıca GDD finali için **sera "dinlenme" durağının skoru artar**.

  Böylece oyuncu her koşuda kazanma şansına sahip olur.
- **Ayarlanabilir değerler (`SO_DaveDirector`):** gösterge artış hızları, tavan eşiği, bekleme süresi, "durak başına en çok kaç kaçış" (öneri 2), gün eğrisi.
- **Maliyet:** yaklaşık 1 gün.

### 3.5 Katman B2: Kedi kısayolları = Dave'in "havalandırma kanalları"
Xenomorph'un en etkili numarası kanallardan görünmeden yer değiştirmek. Dave'de bunun karşılığı:
- **Kısayol türleri:**
  - çit altı delikleri,
  - bahçe duvarı üstü,
  - balkon altı,
  - iki bahçe arası gizli geçit,
  - çatı kenarı (büyük haritada).
- **Unity:** `NavMeshLink` ile ve yalnızca "Dave" ajan tipine açık alanlar (`CatPath`). Oyuncu fiziksel olarak geçemez: 1,5 m çit zıplanamıyor (GDD'de var).
- **Oyuncuya sinyal:**
  - Kısayoldaki Dave görünmez ama **zil sesi** ve **hışırtı** kendi gerçek konumundan çalar (xenomorph'un kanal sesleri gibi).
  - Kısayol giriş ve çıkışlarında **pati izleri** kalır.
- **Tanık hafızasıyla sinerji:** komşular Dave'i en çok kısayol **çıkışlarında** görür ("Çitin altından fırladı, bahçeye doğru gitti"). Bu, komşulara sormayı daha değerli yapar.
- **Büyük harita ile önemi:** 80×80 m'de kısayol ağı kısa kalır. 10b'de harita büyürken arka sokaklar, bahçe zincirleri ve çit koridorları **baştan bu ağa göre tasarlanmalı**. Bu yüzden B2 Faz 10b'ye bağlanmalı.
- **Maliyet:** yaklaşık 0,5–1 gün (harita büyütmenin içinde).

### 3.6 Katman C: Öğrenen Dave (xenomorph'un "kilitli davranışları")
Dave, oyuncunun **başarılı** taktiklerine karşı yavaşça uyum sağlar. Kaybetmeye bağlı kilit açılması yok (xenomorph'un adillik kuralı).

| Oyuncu taktiği (tekrarlarsa) | Açılan Dave davranışı | Sınır |
| :-- | :-- | :-- |
| Hep koşarak yaklaşıp kaçırıyor | Daha sık kısayol kullanır | En fazla +%30 |
| Bir durağı "bekliyor" (kamp) | O durağın skoru geçici düşer, Dave etrafından **halka** çizerek dolaşır | 60 s |
| Mamayı hep Dave'in önüne koyuyor | Mama için açlık eşiği 0.5 → 0.6 | Tek seviye |
| Yavaş ve sessiz yaklaşıyor | **Ödül:** algı yarıçapı değişmez (taktik çalışmaya devam eder) | — |

- Bilgi bir günlük koşu içinde tutulur. Defterdeki bilgi gibi bir sonraki güne taşınıp taşınmayacağı tasarım kararı. Öneri: **taşınmasın**, her gün taze Dave.
- **Maliyet:** yaklaşık 0,5–1 gün. **Sadece vakit kalırsa** (kesme sırasında LLM diyaloğundan hemen sonra gelir).

---

## 4. Mevcut tasarımla etkileşim (GDD'de değişecekler, onaylanırsa)

| GDD bölümü | Şimdi | Öneri |
| :-- | :-- | :-- |
| 5.1 Hide | Oyuncu 4 m içinde koşarsa saklan, 15 s | Farkındalık ≥ 1 → en iyi saklanma noktasına kaç; 15 s + peek |
| 5.1 Walk | NavMesh en kısa yol | Alan maliyetli **örtülü rota** + kedi kısayolları |
| 4 Food bowl | 6 m + açlık > 0.5 | + Dave **Ürkmüş** değilse |
| 5.1 Fallbacks | "4. dakikada iz yoksa Kaelen ipucu" | Yönetmen'in "oyuncu kayboldu" görevinin bir parçası |
| 5 (yeni 5.3) | Yok | **DaveDirector**: yakınlık göstergesi + gün eğrisi |
| 7 Level | 80×80 m | 10b'de büyük harita + kedi kısayolu ağı + saklanma noktaları |
| 3 Controls | Koşma: "yakınsan Dave kaçar" | + Zıplayıp yere inme 5 m ses; yavaş yürümek sessiz |

Onay gelirse bunlar `Docs/GDD/gdd.md`'ye **[v1.1]** olarak ve change log'a yazılacak (GDD kuralı).

---

## 5. Uygulama planı ve takvim (22.12 teslimine göre)

| Katman | İçerik | Hangi faza | Süre | Öncelik |
| :-- | :-- | :-- | :-- | :-- |
| **A1** | NavMesh alan tipleri + maliyetler + görünürlük testi | Faz 7 (Utility AI ile) | ~0,5 g | MUST |
| **A2** | `DaveSenses` (3 koni + işitme + birikim/sönme) + farkındalık durumları + `SO_DaveSenses` | Faz 10 (hiding yerine) | ~0,75 g | MUST |
| **A3** | `HideSpot` + puanlama + peek | Faz 10 | ~0,5 g | MUST |
| **B1** | `DaveDirector` + yakınlık göstergesi + gün eğrisi + `SO_DaveDirector` | Faz 10 sonrası | ~1 g | SHOULD |
| **B2** | Kedi kısayolları (`NavMeshLink`, `CatPath`) + ses/iz sinyalleri | Faz 10b (büyük harita) | ~0,5–1 g | SHOULD |
| **C** | Öğrenen Dave | Faz 16 (denge) | ~0,5–1 g | COULD |

- **A** ("sokağın ortasından yürümesin" + "fark edip kaçsın") şikâyeti tek başına çözer ve mevcut fazların içine sığar. Takvimi neredeyse uzatmaz.
- **B**, harita büyütmeyle birlikte en çok değeri verir.
- **C** kesilebilir. Kesme sırası önerisi: LLM → **C** → Effekseer → …

**Test fikirleri:**
- EditMode:
  - farkındalık birikimi ve sönmesi,
  - eşik geçişleri,
  - saklanma noktası puanlaması (sahte oyuncu konumuyla),
  - Yönetmen göstergesinin artış/azalış kuralları,
  - gün eğrisi.
- PlayMode:
  - **görünürlük oranı < %30**,
  - koşan oyuncu 10 m'de Dave'i ürkütür, yürüyen oyuncu 4 m'de ürkütmez,
  - Ürkmüş Dave mamaya gelmez,
  - gösterge tavanında Dave kısayola girer.

---

## 6. Riskler ve dikkat edilecekler

1. **Çok zor olursa cozy bozulur.** Gün eğrisi (sonda yorgun Dave) ve "oyuncu kayboldu" yardımı bunu dengeler. Kazanma oranını playtest'te ölçmek gerekir. Hedef ilk denemede yaklaşık %60–70.
2. **Hile hissi.** Dave asla ışınlanmamalı ve oyuncunun gerçek konumunu "bilmemeli". Kısayolda bile ses gerçek konumundan gelir. Bu, xenomorph'un en önemli dersi.
3. **NavMesh karmaşıklığı.** Alan maliyetleri ve linkler yeniden bake gerektirir. Builder betikleri zaten tekrarlanabilir; 10b'de tek seferde yapılmalı.
4. **Performans.** 3 koni + işitme her karede yerine 0,1–0,2 s aralıkla hesaplanır. Tek kedi için önemsiz.
5. **Oyuncuya okunabilirlik.** Şüpheli Dave'in "kulak dikme" animasyonu ya da ses efekti olmalı. Yoksa oyuncu neden kaçtığını anlamaz. Placeholder'da bir "?" balonu yeter.

---

## 7. Karar için sorular (İlhan)

1. Katman **A**'yı Faz 7 ve 10'a gömelim mi? (öneri: evet)
2. Katman **B** (Yönetmen + kedi kısayolları) büyük haritayla birlikte yapılsın mı? (öneri: evet, 10b'de)
3. Katman **C** (öğrenen Dave): şimdilik "vakit kalırsa" listesinde mi kalsın?
4. Büyük harita boyutu (10b'de zaten sorulacaktı): kısayol ağı için **en az 140×140 m** öneririm.

---

## Kaynaklar
- Tommy Thompson, ["The Perfect Organism: The AI of Alien: Isolation"](https://www.gamedeveloper.com/design/the-perfect-organism-the-ai-of-alien-isolation), Game Developer, 2017. İki beyin, menace göstergesi, kilitli davranışlar, duyular, arama.
- Tommy Thompson, ["Revisiting the AI of Alien: Isolation"](https://www.gamedeveloper.com/design/revisiting-the-ai-of-alien-isolation), Game Developer, 2020. Davranış ağacının içi (36 dal), 4 görüş konisi, ses seviyeleri, backstage/sweep parametreleri, halka araması, alevli silaha uyum.
- Alistair Hope, ["Building Fear in Alien: Isolation"](https://gdcvault.com/play/1021852/Building-Fear-in-Alien), GDC 2015 (sadece özet sayfası okundu).
- Ek bağlam: [PCGamesN röportajı](https://www.pcgamesn.com/interview-creative-assembly-alien-isolations-terrifying-alien-ai), [Game Informer retrospektifi](https://gameinformer.com/retrospective/2025/06/24/how-creative-assembly-built-its-perfectly-evolved-ai-xenomorph), [The Escapist](https://www.escapistmagazine.com/alien-isolations-xenomorph-is-terrifying-even-when-you-understand-how-its-ai-cheats/).

Not: Makalelerde eşik, bekleme süresi ve tarama süresi gibi kesin sayılar verilmiyor. Bu rapordaki bütün sayılar **bizim başlangıç önerilerimiz**; playtest'te ayarlanacak ve SO'larda duracak.
