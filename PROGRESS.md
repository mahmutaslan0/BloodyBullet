# BloodyBullet: İlerleme Kaydı

Bu dosya projede nerede kaldığımızı gösterir. Her çalışma oturumunun sonunda güncellenir.
Son güncelleme: 20 Aralık 2026

## Proje özeti
- **Ders:** Unity dersi vize ve final projesi. Ekip 3 kişi, vizeye yaklaşık 2 hafta var.
- **Vizede istenen:** Çalışan, oynanabilir bir prototip ve en fazla 7 dakikalık bir sunum.
- **Kurallar:** Kendi asset'imizi üretmiyoruz ve kullandığımız her asset'i [CREDITS.md](CREDITS.md) dosyasına yazıyoruz. Vampire Survivors klonu ve arena oyunu yapmıyoruz.
- **ProBuilder:** Yalnızca seviye taslağı için kullanılır, oyun içi asset için kullanılmaz.
- **Oyun:** "Kanınla Ateş Et". Gotik temalı, doğrusal bir birinci şahıs nişancı.
- **Ana mekanik:** Kan hem can hem mermi. Her atış kan harcar. Canı azalan düşmanı E ile infaz etmek ve düşmanların bıraktığı kan kürelerini toplamak kanı doldurur.
- **Teknik:** Unity 6000.2.7f2, URP, yeni Input System, AI Navigation, Cinemachine 3 ve ProBuilder.
- **Depo:** https://github.com/mahmutaslan0/BloodyBullet. Depo özel, çalışma dalı `main`.
- **Ayrıntılı plan:** GDD, efekt listesi, görev dağılımı, takvim ve sunum akışı plan dosyasında. Plan şunları içerir:
  - **Görev dağılımı:** A oynanışı, B düşmanları ve seviyeyi, C efektleri ve sunumu üstlenir.
  - **Bölümler:** Bölüm 1 ve 2 vizede oynanabilir olacak. Bölüm 3 ve mini boss finale kalıyor.

## Yapılanlar

### 1. Kurulum
- Git deposu açıldı ve GitHub'a bağlandı.
- **Git ayarları:** Unity için `.gitignore` eklendi. Modeller, dokular, sesler ve fontlar Git LFS ile saklanıyor.
- Klasör yapısı kuruldu: `Assets/_Project` ve `Assets/ThirdParty`.
- Assembly tanımları eklendi: oyun kodu, editör araçları ve testler ayrı.
- Cinemachine ve ProBuilder paketleri eklendi.
- KayKit Skeletons ve KayKit Dungeon Remastered paketleri eklendi. Lisansları CC0, [CREDITS.md](CREDITS.md) dosyasına yazıldı.

### 2. Kan döngüsü ve oyuncu
- **Kan sistemi:** Kan harcanabiliyor, kazanılabiliyor ve hasarla azalıyor. Kan sıfırlanınca "Depleted" olayı tetikleniyor. EditMode testleri bu davranışı doğruluyor.
- **FPS kontrolcüsü:** Yürüme, koşma, zıplama, fareyle bakış ve silah geri tepmesi çalışıyor.
- **Kan tabancası:** Her atış 4 kan harcıyor. Atış anında isabet ediyor, iz çizgisi bırakıyor ve namlu alevi çıkarıyor. Duvara ve düşmana isabette farklı efektler çıkıyor.
- **İnfaz:** Canı %30'un altına inen düşman parlıyor. Oyuncu E'ye basarak onu infaz edebiliyor ve +25 kan kazanıyor.
- **Ölüm ekranı:** Kan bitince "KANIN TÜKENDİ" ekranı çıkıyor. R tuşu bölümü yeniden başlatıyor.
- **Geçici arayüz:** IMGUI ile çizilen hata ayıklama ekranında kan barı, nişangah, infaz yazısı ve isabet işareti var.

- **Silah sistemi (final):** Ortak kod soyut `Weapon` sınıfında: kan harcama, atış hızı, ışın atma. `BloodGun` ve `BloodShotgun` ondan türer ve yalnızca `Shoot()` yazar. `WeaponInventory` silahları tutar, 1 ve 2 tuşları silah değiştirir.
- **Kan Saçması:** 15 kan harcar, 6 derecelik konide 8 saçma atar. Her saçma 11 hasar verir. Yerden alınır.
- **Toplanan eşyalar:** Ortak kod soyut `Pickup` sınıfında. `WeaponPickup` ondan türer.

### 3. Düşmanlar
- **Ortak yapay zeka:** Tüm düşmanlar aynı durum makinesini kullanıyor: Bekle, Kovala, Saldır, Sersemle ve Öl.
- **Ghoul:** Skeleton_Minion modelini kullanıyor. Yakın dövüşçü, oyuncu yaklaşınca kovalıyor. Kullanıcı test etti, hatasız çalışıyor.
- **Kültist:** Skeleton_Mage modelini kullanıyor. Mesafesini koruyor ve önden nişan alarak kan mermisi atıyor. Mermiye ateş edilirse patlıyor.
- **Ölüm:** Ölen düşman patlama efekti çıkarıyor ve kan küreleri bırakıyor. Küreler oyuncuya doğru uçuyor ve her biri +3 kan veriyor.
- **Animasyon:** Paketlerde yakın dövüş animasyonu yok. Saldırı için şimdilik "Throw" animasyonu kullanılıyor.

### 4. Shader Graph ve efektler
- **SG_EnemyFX:** Kullanıcı rehberle kurdu ve shader çalışıyor. Rehberi [docs/ShaderGraph_EnemyFX.md](docs/ShaderGraph_EnemyFX.md). İçerdiği efektler:
  - Vurulunca parlama.
  - İnfaz edilebilir düşmanda nabız gibi atan fresnel kontur.
  - Ölümde noise ile çözülme.
- **Particle efektleri:** Namlu alevi, kan spreyi, duvar isabeti, ölüm patlaması, mermi patlaması ve kan küresi izi var. Bu efektleri editör aracı üretiyor.
- **Hissiyat:** Cinemachine Impulse ile kamera sarsıntısı ve hitstop çalışıyor. Yakınlaşma etkisi için FOV değişiyor. Silahta geri tepme, sallanma ve yürüme salınımı var.
- **Ekran efektleri:** URP post-processing'de Bloom, Vignette ve renk ayarı açık. Kan azalınca vinyet kalp atışıyla nabız atıyor.
- **Ses:** Ses kodu hazır, ses dosyaları henüz yok. Rehber [docs/Audio_Setup.md](docs/Audio_Setup.md).

### 5. Editör araçları
Unity menüsündeki **BloodyBullet** başlığı altında şu komutlar var:
- **Build All (VFX, Enemies, Scene):** Her şeyi baştan kurar.
- **Build VFX Prefabs:** Particle prefab'larını ve materyallerini üretir.
- **Build Enemy Prefabs:** Bütün düşman prefab'larını üretir.
- **Build Levels (Bolum 1-3):** Bölüm sahnelerini harf haritalarından kurar.
- **Build Level Props (Altar, Exit):** `Prop_BloodAltar` ve `Prop_LevelExit` prefab'larını ve `M_Dungeon` materyalini üretir.
- **Build Greybox Test Scene:** Test sahnesini kurar, sunak ve çıkışı yerleştirir, NavMesh'i hazırlar ve Build Settings'i senkronlar.
- **Sync Build Settings:** Build Settings'i `BuildSettingsSync.Scenes` listesine eşitler. Listedeki ilk sahne oyunun açılış sahnesidir. Yeni bölüm sahneleri bu listeye oynanış sırasıyla eklenmeli.

**Dikkat:** Araçlar yeniden çalıştırılınca elle yapılan ayarların üzerine yazar. Yalnızca M_Skeleton ve M_Dungeon materyalleri ve veri dosyaları korunur.

### 6. Bölüm akışı
- **Çıkış (`LevelExit`):** Tetikleyici alanıdır. Varsayılan olarak bölümdeki tüm gerçek düşmanlar ölene kadar mühürlü kalır. Eğitim mankenleri sayılmaz. Mühürlüyken portal sönük görünür ve oyuncu yaklaşınca "Önce N düşmanı öldür" yazısı çıkar.
- **Bölüm sonu:** Çıkışa girilince "BÖLÜM TAMAMLANDI" ekranı çıkar ve süreyle öldürülen düşman sayısını gösterir. Enter sonraki sahneye geçer. Son sahnedeysen ilk sahneye döner. R bölümü tekrarlar.
- **Kan sunağı (`BloodAltar`):** Tek kullanımlıktır. Oyuncu yakına gelip sunağa bakınca E ile +60 kan alır. Kan doluysa kullanılamaz, böylece boşa harcanmaz. Yakında infaz edilebilir bir düşman varsa E infaz eder.
- **Ses yuvaları:** Altar Use ve Level Complete yuvaları eklendi, ikisi de şimdilik boş.

## Final planı
Sade sürüm (`origin/main`) hocaya teslim edildi. Final, 10 Kasım'daki tam sürümün üzerine `final` dalında yapılıyor. İki dal birleştirilmeyecek.
Kural: en az satır kod, en çok kalıtım. Ortak kod üst sınıfta durur, yeni silah ve düşmanlar ondan türer.
Doom'dan uyarlanan özellikler, yapım sırasıyla:
- [x] Silah değiştirme ve Kan Saçması.
- [x] Patlayan kan fıçıları, anahtar ve kilitli kapı.
- [x] Bölüm 1 (Mahzen).
- [x] Zırhlı Şövalye, Gölge, Kan Arbaleti ve Bölüm 2 (Katakomp).
- [x] Mini boss ve Bölüm 3 (Taht Odası).
- [ ] Toplu oynanış testi ve denge ayarı. Saçmanın kan bedeli (şimdi 15) burada kararlaşacak.

**Kalıtım yapısı:**
- `Weapon` > `BloodGun`, `BloodShotgun`, `BloodRepeater`
- `PlayerTrigger` (tek başına ipucu yazısı) > `LockedDoor` ve `Pickup` > `WeaponPickup`, `KeyPickup`
- `EnemyBrain` > `MeleeEnemyAI` (Ghoul) > `KnightAI`, `ShadowAI`
- `EnemyBrain` > `RangedEnemyAI` (Kültist) > `BossAI`
- Editörde `LevelBuilder` > `Bolum1`, `Bolum2`, `Bolum3`

**Bölüm değiştirmek:** `Editor/Levels.cs` içindeki harf haritasını düzenle, sonra BloodyBullet > Build Levels çalıştır. Harflerin anlamı `LevelBuilder.cs` başında. Sahnede elle yapılan değişiklikler silinir.
**Yeni düşman:** `EnemyPrefabBuilder.cs` içindeki `Specs` listesine bir kayıt ekle, BloodyBullet > Build Enemy Prefabs çalıştır.

## Şu an nerede kaldık
Son güncelleme: 10 Kasım 2026 (Çağan)
- **SG_BloodVignette tamamlandı.** Fullscreen Shader Graph, `M_BloodVignette` materyali ve `PC_Renderer` üzerindeki Full Screen Pass Renderer Feature eklendi. Rehber [docs/ShaderGraph_BloodVignette.md](docs/ShaderGraph_BloodVignette.md).
- **Kültist'in asası tamamlandı.** Asa artık elinde. `Skeleton_Mage.fbx.meta` içindeki `optimizeBones: 0` ayarı da commit'lendi.
- **Model boyları kontrol edildi.** Ghoul 2.34 m, Kültist 2.81 m ve ikisi de oyunda iyi görünüyor. Ölçek değişmeyecek.
- **Bölüm akışı tamamlandı ve test edildi (bkz. bölüm 6).** Seviye sonu ve kazanma ekranı, kan sunağı ve Build Settings düzeltmesi bitti. Greybox sahnesine sunak ve çıkış yerleştirildi. Oynanış testinde sorun görülmedi. `SampleScene` Build Settings'ten çıkarıldı.
- **Sıradaki büyük iş:** Bölüm 1 ve 2.
- **Git LFS notu:** Depoyu yeni çeken herkes `git lfs install` ve ardından `git lfs pull` çalıştırmalı. Aksi halde modeller boş pointer dosyası olarak gelir ve Unity'de görünmez.

## Sıradaki işler
- [x] Bölüm 1 ve 2'yi KayKit mahzen parçalarıyla kurmak. ProBuilder yalnızca taslak için.
- [ ] IMGUI ekranı yerine gerçek bir HUD yapmak.
- [x] Seviye sonu ve kazanma ekranı eklemek. Ekran şimdilik IMGUI, gerçek HUD ile birlikte yenilenecek.
- [x] Kan sunaklarını eklemek: tek kullanımlık kan doldurma noktaları.
- [x] Bölüm sahneleri hazır olunca `BuildSettingsSync.Scenes` listesine eklemek ve `Greybox_Test`'i listeden çıkarmak.
- [ ] Sesleri indirip yerleştirmek ve CREDITS'e yazmak.
- [ ] SG_BloodWeapon: silahın üzerinde akan kan efekti.
- [ ] Silah modeli bulmak. Şu an yerine geçici olarak iskeletin arbaleti duruyor.
- [ ] Bir PC build almak ve yedek oynanış videosu kaydetmek.
- [ ] Sunumu ve kredi slaytını hazırlamak.
- [ ] **Final için:** Mini boss, Bölüm 3 ve menüler.

## Çalışma kuralları
- Yeni script'lerin `.meta` dosyaları da commit'e girmeli. Aksi halde ekip arkadaşlarında GUID çakışması olur.
- Unity'de yapılan değişiklikler diske yazılsın diye commit öncesi **File > Save Project** yapılmalı.
- İndirilen her asset `Assets/ThirdParty/` altına konmalı ve [CREDITS.md](CREDITS.md) dosyasına yazılmalı.
