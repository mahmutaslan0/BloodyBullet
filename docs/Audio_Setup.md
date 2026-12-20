# Ses Kurulumu

Ses kodu: [AudioFeedback.cs](../Assets/_Project/Scripts/Feel/AudioFeedback.cs). Bütün yuvalar dolu.
Sesleri sahne aracı yerleştirir. Kalıcı değiştirmek için [GreyboxSceneBuilder.cs](../Assets/_Project/Editor/GreyboxSceneBuilder.cs) içindeki `Sounds` listesini düzenle, sonra BloodyBullet > Build Levels çalıştır. Inspector'da yapılan değişiklik yeniden kurulumda silinir.
Atış sesi silaha aittir: `Data/WD_*` dosyalarındaki **Shot Sound** ve **Shot Pitch** alanları.
Boş bırakılan yuvalar sessizce atlanır, bu yüzden oyun ses olmadan da çalışır.

## Nereye takılır
Test sahnesinde **Main Camera** objesini seç. Inspector'da **Audio Feedback** bileşenini bul. Her yuva bir dizi.
Yuvaya birden fazla ses koyarsan kod her seferinde rastgele birini ve hafif farklı perdeyle çalar. Aynı sesin tekrarı daha az yapay duyulur.

| Yuva | Ne zaman çalar | Önerilen ses | Kaç tane |
|---|---|---|---|
| Dry Fire | Kan yetmediğinde tetiğe basınca | Metalik "klik" | 1 |
| Player Hurt | Hasar alınca | Boğuk darbe ve inleme | 2-3 |
| Execution | İnfazda | Ağır, tok bir vuruş. Varsa ıslak bir ses. | 1-2 |
| Orb Collect | Her kan küresinde | Kısa, tiz bir "pıt" | 2-3 |
| Heartbeat | Kan düşükken her kalp atışında | Tek bir kalp atışı. Kod ekrandaki nabızla senkron çalar. | 1 |
| Flesh Hit | Düşmana isabette | Kenney Impact Sounds "impactSoft" | 2-3 |
| Surface Hit | Duvara isabette | Kenney Impact Sounds "impactPlank" veya "impactMetal" | 2-3 |
| Enemy Death | Düşman ölünce, düşmanın yerinde | Kemik kırılması veya çöküş | 2 |
| Altar Use | Kan sunağı kullanılınca | Derin, ıslak bir yudum ya da gong | 1 |
| Explosion | Kan fıçısı patlayınca | Tok bir patlama | 1 |
| Message | Ekrana ipucu yazısı gelince | Kısa, metalik bir tık | 1 |
| Level Complete | Çıkışa girilince | Kısa, karanlık bir koro veya çan | 1 |

## Nereden indirilir (ücretsiz)
- **Kenney Impact Sounds** (CC0): https://kenney.nl/assets/impact-sounds
- **Kenney Interface Sounds** (CC0): https://kenney.nl/assets/interface-sounds. Küre ve klik sesleri için.
- **freesound.org:** Kalp atışı ve kemik sesleri için. Arama sonuçlarında lisans filtresinden **Creative Commons 0** seçin. CC-BY seçerseniz yazarın adını krediye mutlaka yazın.

## Kurallar
1. Sesleri `Assets/ThirdParty/Audio/<PaketAdı>/` altına koy.
2. Her paketi ve freesound'dan aldığın her sesi [CREDITS.md](../CREDITS.md) tablosuna ekle: ad, yazar, lisans, link.
3. Uzun sesleri (müzik, ortam) Inspector'da **Load Type: Streaming** yap. Kısa efektler **Decompress On Load** kalsın.
