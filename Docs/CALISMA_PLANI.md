# Where's Dave? — Çalışma Planı

Kaynak: *Where's Dave? – Midterm GDD, AI Tool Plan and Technical Plan* (v1.0, 3 Kasım 2026, Metin Giriniz).
Bu plan GDD'deki kararları uygulanabilir görevlere böler. GDD'de yazan sayılar burada "başlangıç değeri"dir; hepsi ScriptableObject'te durur, kodda sabit sayı olmaz.

---

## 0. Proje kurulumu (durum)

| Konu | Durum |
|---|---|
| Unity projesi | Ekip reposundaki URP projesi (Muhammed, 6000.4.1f1) **Unity 6000.6.12f1**'e yükseltildi (08.12.2026). Ekipteki herkes 6000.6.12f1 kurmalı. |
| Paketler | URP 17.6, Input System 1.20.1, AI Navigation 2.0.17, Cinemachine 6.6, Timeline 6.6, uGUI 2.6, MCP for Unity 10.3.0 |
| MCP | `UnityMCP` (CoplayDev MCP for Unity) Claude Code'a bu proje klasörü için kayıtlı. Editör açıkken `Window → MCP for Unity` üzerinden köprü çalışır. |
| Git | Ekip reposunun `main` geçmişi (`origin = https://github.com/Muhammed-jpg37/Where-s-Dave.git`). Push GitHub Desktop üzerinden. |
| Referans repolar | `C:\Users\Administrator\Where is Dave References\` (Unity projesinin dışında, derlemeye girmez) |

### Referans repoların bu projede kullanımı

| Repo | Ne işe yarar | Ne zaman |
|---|---|---|
| **recastnavigation** | Unity NavMesh'in altındaki Recast/Detour'un kaynağı. Dave'in NavMesh'te takılması, off-mesh link, agent radius ayarlarını anlamak için başvuru. Projeye kod olarak eklenmez; Unity AI Navigation kullanılır. | Hafta 9–12 (Dave yürüyüş, fallback) |
| **Effekseer** | Parçacık efekt aracı + Unity eklentisi. Uyku "z" efekti, kedi tüyü, ipucu parıltısı, kazanma efekti. Gerekirse Effekseer Unity plugin'i `Assets/ThirdParty/` altına eklenir; yoksa Unity Particle System/VFX ile aynı efektler yapılır. | Hafta 11–13 |
| **material-maker** | Prosedürel doku/materyal üretici (Godot tabanlı masaüstü aracı). Low-poly el yapımı dokular (çim, asfalt, ahşap, sera camı) üretip PNG olarak `Art/Textures` altına alınır. | Hafta 10–13 |
| **meshoptimizer** | Mesh sadeleştirme / LOD / vertex cache optimizasyonu. Asset paketlerinden gelen ağır modelleri sadeleştirmek ve LOD üretmek için. | Hafta 14 (optimizasyon) |

---

## 1. Oyunun özü (GDD özeti)

- **Tür / görünüm:** Cozy dedektif, 3. şahıs, low-poly 3D, PC, klavye + fare.
- **Hedef:** Güneş batmadan (480 sn) Dave'i bul, mama kabıyla çağır, Kaelen'in evine götür.
- **Kaybetme:** Süre biter **veya** 3 yanlış "burada" tahmini. Gün yeniden başlar; defterdeki bilgi ve komşu profilleri kalır, Dave'in ihtiyaçları yeniden rastgele olur.
- **Döngü:** Keşfet → ipucu bul → komşuya sor → defterde eşleştir → Dave'in sonraki durağını tahmin et → git (koşu başına 5–8 tekrar).
- **Oyun içi AI:** Dave için Utility AI + durum makinesi; komşular için tanık hafızası. Faz 8’de [LLM diyaloğu ve çevrimdışı şablonlar](LLM_RULES.md) zorunlu.

---

## 2. Mimari

```
GameManager (run / win / lose)  ──events──▶  UIManager (HUD, ekranlar)
   ├─ DayClock      (güneş, 480 s, uyarılar)
   ├─ Player        (hareket, E, F)
   ├─ DaveBrain     (Utility AI + FSM)
   ├─ NpcWitness ×4 (görüş alanı + hafıza)
   └─ Notebook      (ipuçları, ifadeler, tahmin)
SO_ data: ihtiyaçlar, duraklar, ipuçları, diyalog şablonları
```

Kurallar: UIManager yalnızca GameManager olaylarını dinler. DaveBrain, NpcWitness, Notebook ayarlarını SO'dan okur.

### Klasör yapısı
```
Assets/
  _Project/
    Scripts/  Core/ Player/ AI/ NPC/ UI/ Editor/   (WhereIsDave.Runtime / WhereIsDave.Editor asmdef)
    ScriptableObjects/   (SO_ önekli)
    Scenes/   MainMenu.unity (build 0), Neighborhood.unity (1), TestRange.unity (2)
    Prefabs/  (PF_ önekli)
    Input/    IA_Player.inputactions (project-wide actions: Player + UI map)
    Tests/    EditMode/ PlayMode/   (WhereIsDave.Tests.* asmdef)
    Art/      Models/ Textures/ Materials/
    Audio/    Music/ SFX/
  ThirdParty/
```
AI yardımıyla yazılan her script'in en üstünde bir yorum satırı olur.

### ScriptableObject listesi
| SO | İçerik |
|---|---|
| `SO_GameSettings` | Gün süresi 480, uyarı 60 sn, ipucu uyarısı 240 sn, yanlış tahmin hakkı 3. **Yapıldı (Faz 4):** sınıf `WhereIsDave.Core.GameSettings`; + güneş yüksekliği 50→6°, yön doğu→batı, renk tonu %60, güneş 1.1→0.75, gökyüzü ışığı 1.0→0.55. |
| `SO_PlayerSettings` | Yürüme 3.5, koşu 6 m/s, etkileşim 2 m, OTS kamera mesafesi 3.2 m, FOV 54°, sağ omuz 0.65 m (+ ivme 25 m/s², dönüş 720 °/s, yerçekimi -20, kamera hedef yüksekliği 1.45 m, fare 0.12 °/px, gamepad 150 °/s, pitch -15..55, start 12° — user feedback 18.12.2026). Sınıf: `WhereIsDave.Player.PlayerSettings` (editör kodunda `UnityEditor.PlayerSettings` ile çakışır → `using` alias). |
| `SO_DaveSettings` | **Yapıldı (Faz 3):** karar 2 sn, aktivite 20–40 sn, yürüme 2 m/s, kaçış 5 m/s, varış 0.75 m, saklanma 4 m / 15 sn, mama 6 m / açlık > 0.5, takılma 60 sn, seed (0 = her koşu yeni rota). Sınıf `WhereIsDave.AI.DaveSettings`. **Faz 7’de uygulandı (09.12 karar):** NavMesh alan maliyetleri Street 6 / Sidewalk 3 / Cover 1 / CatPath 0.8. |
| `SO_DaveSettings` (Faz 7 ihtiyaçları) | 4 ihtiyaç; başlangıç 0.2–0.6, artış 0.002–0.004/sn, aktivitede düşüş 0.02/sn, mesafe katsayısı 0.02, gürültü 0–0.1, düşük skor eşiği 0.2, karar 2 sn, aktivite 20–40 sn, saklanma 4 m / 15 sn, takılma 60 sn, aç eşiği 0.5 |
| `SO_Stop` ×5 | Ad, konum referansı, ihtiyaç ağırlıkları, aktivite türü, bilen komşu. **Yapıldı (Faz 2):** sınıf `WhereIsDave.AI.StopDefinition`, asset'ler `ScriptableObjects/Stops/SO_Stop_1..5`, konum sahnedeki `StopMarker`'da; koordinatlar `Docs/level-design.md`. |
| `SO_DaveSenses` | **[09.12 karar, Faz 10]** Görüş konileri 12 m/100°, 5 m/220°, 1.5 m/360°; işitme koşma 10 m, yürüme 3 m, zıplayıp inme 5 m; farkındalık sönmesi ≈0.2/sn; eşikler 0.3 / 0.6 / 1.0 (GDD 5.1b). |
| `SO_DaveDirector` | **Faz 10b / 16:** proximity gauge, 25–40 s cooldown, two base escapes, final 60 s. Learning: two successful pursuits give one extra escape and 0.8 cooldown multiplier; two arrived bowls raise hunger to 0.6; correct guess after 10 s within 3 m avoids that stop for 60 s. Resets each day. |
| `SO_FallbackRoute` | NavMesh başarısız olursa sabit durak sırası |
| `SO_Clue` ×12 | Faz 5 tamamlandı. Kimlik, ad, konum, gözlem, koordinatlar, model ve zil bilgisi. Durak bağlantısı ve ikonlar sonraki arayüz aşamasında. |
| `SO_Neighbor` ×4 | Ad, güvenilirlik, görüş 10 m / 120°, en çok 3 cevap, davranış türü, Dave'e verdiği isim |
| `SO_DialogueTemplates` | Şablon cümleler + varsayılan cümleler |
| `SO_FoodBowl` | Menzil 6 m, süre 20 sn, takip mesafesi 1.5 m |

---

## 3. Haftalık plan (GDD takvimi: Hafta 9–14)

Hafta 10'dan itibaren `main` her hafta oynanabilir kalır.

### Hafta 9 — İskelet (Muhammed: kod, Özgür: greybox)
- [ ] Klasör yapısı, `Neighborhood` ve `MainMenu` sahneleri, `.gitignore`, ilk push, `feature/isim-konu` dal kuralı
- [ ] Input System aksiyon haritası: Move, Run, Look, Interact(E), Notebook(Tab), Bowl(F), Pause(Esc)
- [ ] `PlayerController` (CharacterController, 3.5 / 6 m/s) + Cinemachine sağ omuz kamerası (3.2 m)
- [ ] Greybox mahalle 80×80 m: sokak, bakkal, Kaelen, Wren, Isolde (balkon), Aleric (sera), park; 5 durak + S noktası GDD krokisine göre
- [ ] NavMeshSurface bake, kapsül "Dave" duraklar arasında yürüyor
- [ ] Prompt log ve asset lisans tablosu dosyaları (`Docs/`)
- **Bitiş ölçütü:** Oyuncu greybox'ta dolaşıyor, kapsül Dave NavMesh'te bir duraktan diğerine gidiyor.

### Hafta 10 — Çekirdek döngü, placeholder görsel
- [x] `DayClock`: 480 sn, güneş açısı + ışık rengi (#8EC5FC → #F6A56B), Tab'da akmaya devam, Esc'te durur; 240 sn ve son 60 sn olayları
- [ ] `Interactable` + `ClueObject`: E ile 2 m'de inceleme, deftere zaman damgası + konumla ekleme, aynı ipucu iki kez eklenmez
- [ ] `Notebook` veri modeli: ipuçları, ifadeler, 5 durak, oyuncu tahmini; çelişen ifadeler aynı satırda
- [ ] `DaveBrain` durum makinesi iskeleti: Decide → Walk → Activity (+ Hide, GoToBowl boş)
- [ ] İlhan: 12 ipucu metni, diyalog şablonları (SO'ya girilecek şekilde)
- [ ] Özgür: prop yerleşimi (placeholder)
- **Bitiş ölçütü:** Bir ipucu bulunup deftere düşüyor; gün bitince "güneş battı" tetikleniyor.

### Hafta 11 — AI özelliği çalışır (dönemin ana teslim noktası)
- [ ] **Utility AI:** `score = Σ(need × weight) − 0.02 × mesafe + rand(0..0.1)`; ihtiyaç artışı/azalışı; Walk sırasında iz bırakma (tüy, pati izi; 90 sn sonra "eski")
- [ ] Aktivite görünür sinyalleri: yeme animasyonu/placeholder, uyku "z" efekti, miyav (3D ses)
- [ ] **NpcWitness:** 10 m / 120° görüş, Dave girince kayıt (oyun saati, durak, aktivite); şablon cümle üretimi
- [ ] Komşu davranışları: Bram (%90, bir kaydı yarım verir), Wren (%80, "Cinnamon" adıyla), Aleric (%95, ilk soruda sessiz, ipucu gösterilince açılır), Isolde (%50, kayıtların yarısında yanlış durak)
- [ ] Hafıza boşsa "Bugün görmedim" + yakındaki komşuyu önerme; şablona uymayan cümlede varsayılan cümle
- [ ] Debug: Dave'in rota kaydı (konsol + gizmo), ihtiyaç değerleri ekranda (sadece editor/dev build)
- [ ] Özgür: HUD (güneş/saat, 3 pati, "E: İncele", defter ikonu) ve menüler; Cem: 3D asset entegrasyonu, ışık; İlhan: SFX + müzik
- **Bitiş ölçütü:** Farklı tohumlarla 3 koşuda Dave farklı rotalar izliyor, komşular gördüklerini doğru şablonla anlatıyor.

### Hafta 12 — İçerik tamam, 1. playtest
- [ ] Kazanma akışı: mama kabı (F, 6 m, 20 sn, sadece hunger > 0.5), 2 m'de E → Dave 1.5 m'den takip → Kaelen'in evi
- [ ] Hızlı gidilirse Dave geride kalır, tekrar çağrılmalı; koşarak yaklaşılırsa saklanır (4 m, 15 sn)
- [ ] Yanlış tahmin sistemi: duraktayken "burada" → yanlışsa buzz + 1 pati gider; 3. yanlışta kaybet
- [ ] Fallback'ler: yol yoksa `SO_FallbackRoute`; tüm skorlar < 0.2 ise rastgele durak; 60 sn kıpırdamazsa zorla uyku; 4. dakikada iz yoksa Kaelen ipucu
- [ ] Kaybetme sonrası yeniden başlatma: defter ve komşu profilleri korunur, Dave ihtiyaçları yeniden rastgele
- [ ] Kazanma / kaybetme ekranları (süre, bulunan ipucu sayısı)
- [ ] Cem: Dave animasyonları (idle, walk, eat, sleep); Özgür: 1. playtest notları
- **Bitiş ölçütü:** Baştan sona kazanılabilir ve kaybedilebilir bir koşu.

### Hafta 13 — Özellik dondurma, 2. playtest
- [ ] Denge ayarı (ihtiyaç hızları, ağırlıklar, gürültü) — sadece SO değerleriyle
- [ ] Ayarlar menüsü (ses, fare hassasiyeti), Pause
- [ ] Hata düzeltme, son ışık ve efektler (Effekseer/Particle), doku cilası (material-maker)
- [ ] 2. playtest, GDD güncelleme

### Hafta 14 — Final build ve teslim
- [ ] Windows build, son hatalar
- [ ] Optimizasyon: mesh sadeleştirme / LOD (meshoptimizer), ışık bake, draw call kontrolü
- [ ] Teslim paketi: build, prompt log, asset lisans tablosu, güncel GDD

### Nice to have (zaman kalırsa, Hafta 13 öncesi değil)
Yavru kedi final sahnesi, gamepad, ikinci alan.

---

## 4. Ekip ve iş bölümü

| Üye | Rol | Ana sorumluluk |
|---|---|---|
| Muhammed Kaya | Gameplay, AI | Player, DaveBrain, NpcWitness, kazanma/kaybetme |
| Özgür Güneş Akkuş | Doküman, UI, Level | Greybox, prop yerleşimi, HUD/menüler, playtest, teslim paketi |
| İlhan Türk | Yazı, diyalog, ses | 12 ipucu metni, diyalog şablonları, SFX ve müzik, lisans kaydı |
| Hüseyin Cem Kapçık | 3D art, ışık | Asset entegrasyonu, Dave/NPC modelleri, animasyon, ışık |

Git kuralı: `main` her zaman çalışır; herkes `feature/isim-konu` dalında çalışır, oyun açılıp çalışınca PR ile birleşir. Aynı sahneyi aynı anda kimse düzenlemez; herkes kendi prefab'ında veya test sahnesinde çalışır.

---

## 5. Riskler ve kesilecekler (GDD'den)

| Risk | Önlem / kesinti |
|---|---|
| 3D asset yükü, stil tutarsızlığı | Tek paket ailesi, daha az prop, Dave animasyonu 2'ye (walk, sleep) iner |
| Utility AI gecikir/saçmalar | İhtiyaç 4 → 3; kötüleşirse sabit rota listesi |
| AI kodu anlaşılmıyor / LLM yavaş-pahalı | İstekler sınırlandırılır, hata durumunda şablon kullanılır; açıklanamayan kod sadeleştirilir |

---

## 6. GDD'de netleştirilmesi gereken noktalar

1. **Final durağı ile Utility AI çelişkisi:** Hikâye "son durak Aleric'in serası, Dave yavrularla uyuyor" diyor; ama Dave'in yeri ihtiyaçlarına göre her koşuda değişiyor. Öneri: Dave gün içinde dolaşır, yakalanınca (veya son 60 sn'de) sera finali sahnesi oynar; ya da sera ancak belirli ipuçları bulununca "açılır".
2. **Tahmin nasıl yapılıyor?** Bir yerde "durağa gidip 'burada' der", UI'da defterde "he is here" butonu var. Öneri: buton yalnızca oyuncu o durağın yakınındayken aktif.
3. **Koşunca kaçma:** Kontroller "yakındaysan Dave kaçar" diyor, FSM "4 m içine koşarak girersen saklanır" diyor. 4 m değerini tek kaynak (SO) kabul ediyoruz.
4. **Isolde iki durağı biliyor** (park bankı ve balkon altı), diğerleri birer tane — bilinçli mi?
5. **Unity sürümü:** GDD 6000.4.1f1 diyor; proje 6000.6.12f1'e taşındı. GDD'deki sürüm satırı güncellenmeli ve dört kişi aynı sürümü kurmalı.
6. **Kaelen'in uyarıları:** 4. dakikada "ekstra ipucu" ve son 60 sn uyarısı ayrı olaylar olarak tasarlandı.
