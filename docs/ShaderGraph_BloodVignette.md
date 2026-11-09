# SG_BloodVignette — Ekran Kenarı Kan Efekti (Fullscreen Shader Graph)

Bu rehber, kan azaldıkça ekranın kenarlarından kan sızmasını sağlayan tam ekran shader'ı anlatır.
Pencere ve düğmelerin yeri için önce [ShaderGraph_EnemyFX.md](ShaderGraph_EnemyFX.md) dosyasındaki "Shader Graph penceresini tanı" bölümüne bakın.

## Şu an nasıl çalışıyor
[BloodVignette.cs](../Assets/_Project/Scripts/Feel/BloodVignette.cs) iki şey yapar:
1. URP'nin hazır **Vignette** efektini sürer. Kan azalınca kenarlar koyulaşır ve kalp atışıyla nabız atar. Hasar alınca kenarlar bir an parlar. Bu, grafik yokken de çalışan yedek yöntemdir.
2. Her karede üç **global** shader değeri gönderir. Bu grafik bu değerleri okur:

| Global değer | Aralık | Anlamı |
|---|---|---|
| `_BloodLow` | 0-1 | 0 = yeterli kan, 1 = neredeyse bitti |
| `_BloodPulse` | 0-1 | Kalp atışı anında 1, hemen sonra 0'a iner |
| `_DamageFlash` | 0-1 | Hasar alınca 1, yaklaşık 0.3 sn'de 0'a iner |

## 1. Grafiği oluştur
1. `Assets/_Project/Shaders` klasörüne sağ tıkla.
2. **Create > Shader Graph > URP > Fullscreen Shader Graph** seç. Adını `SG_BloodVignette` koy ve aç.
3. Fragment bloğunda yalnızca **Base Color** ve **Alpha** göreceksin. Bu normal.

## 2. Blackboard
**Global değerler için önemli:** İlk üç özelliğin **Scope** ayarı **Global** olmalı ve **Show In Inspector** kutusu işaretsiz kalmalı. Global özellik materyalden değil, koddan gelen değerden okunur.

Bu ayarları bulmak için özelliğe Blackboard'da tıkla. Graph Inspector penceresinde **Node Settings** sekmesine geç.
- **Scope:** Açılır liste. **Per Material** yazıyorsa **Global** seç.
- **Show In Inspector:** Eski sürümlerde bu kutunun adı **Exposed** idi.
- Listede Scope yoksa **Override Property Declaration** kutusunu işaretle. Altında çıkan **Shader Declaration** listesinden **Global** seç.

Tabloda ✔ olanlar varsayılan ayarda kalır, yani Scope **Per Material** ve Show In Inspector işaretli.

| Ad | Reference | Tür | Global | Default |
|---|---|---|---|---|
| BloodLow | `_BloodLow` | Float | ✔ | 0 |
| BloodPulse | `_BloodPulse` | Float | ✔ | 0 |
| DamageFlash | `_DamageFlash` | Float | ✔ | 0 |
| BloodColor | `_BloodColor` | Color | ✘ | (0.35, 0, 0.02) |
| Radius | `_Radius` | Float, Slider 0-1 | ✘ | 0.75 |
| Softness | `_Softness` | Float | ✘ | 0.35 |
| NoiseScale | `_NoiseScale` | Float | ✘ | 12 |

## 3. Node'lar

### 3.1 Ekranın kendisi
1. **URP Sample Buffer** node'u ekle. Source Buffer: **BlitSource**. Bu, oyunun o anki görüntüsü. Çıkışına **Scene** diyeceğiz.

### 3.2 Efektin şiddeti
2. **Multiply**: A = `BloodPulse`, B = 0.3 yaz.
3. **Add**: A = önceki Multiply, B = 0.7 yaz.
4. **Multiply**: A = `BloodLow`, B = önceki Add. Bu, nabız atan düşük kan değeri.
5. **Multiply**: A = `DamageFlash`, B = 0.6 yaz.
6. **Add**: A = adım 4, B = adım 5.
7. **Saturate**: girişine adım 6. Çıkışına **Strength** diyeceğiz.

### 3.3 Kenar maskesi
8. **Screen Position** node'u ekle, Mode: **Default**.
9. **Subtract**: A = Screen Position, B = 0.5 yaz. Ekranın ortası artık 0.
10. **Length**: girişine Subtract. Ortadan uzaklık.
11. Kenarların düz bir daire yerine damla damla olması için: **Simple Noise** ekle, UV boş, Scale = `NoiseScale`. Sonra **Multiply**: A = Noise, B = 0.12 yaz.
12. **Add**: A = Length, B = adım 11.
13. Kan azaldıkça kenarın içeri doğru yürümesi için: **Lerp**: A = `Radius`, B = 0.3 yaz, T = Strength. Çıkışına **InnerRadius** diyeceğiz.
14. **Add**: A = InnerRadius, B = `Softness`.
15. **Smoothstep**: Edge1 = InnerRadius, Edge2 = adım 14, In = adım 12. Çıkışına **Mask** diyeceğiz.

### 3.4 Renk
16. **Multiply**: A = Mask, B = Strength.
17. **Lerp**: A = Scene, B = `BloodColor`, T = adım 16.
18. Lerp çıkışını Fragment **Base Color** girişine bağla. **Alpha** 1 kalsın.
19. **Save Asset**.

## 4. Renderer'a ekle
1. Project penceresinde `SG_BloodVignette` grafiğine sağ tıkla, **Create > Material** seç. Adı `M_BloodVignette`.
2. `Assets/Settings/PC_Renderer` dosyasını seç.
3. Inspector'ın altında **Add Renderer Feature** düğmesine bas ve **Full Screen Pass Renderer Feature** seç.
4. Ayarlar:
   - **Pass Material:** M_BloodVignette
   - **Injection Point:** After Rendering Post Processing
   - **Requirements:** Color

## 5. Test
Play'e bas ve Ghoul'lara kendini vurdur. Kan %35'in altına inince kenarlar kalp atışıyla içeri sızmalı. Her darbede kenarlar bir an parlamalı.

Grafik çalışınca iki efekt üst üste biner. İstersen `PostProcessVolume` objesindeki **BloodVignette** bileşeninde **Low Blood Intensity** değerini **Base Intensity** ile aynı yaparak eski vinyetin nabzını kapat.

## Sık karşılaşılan sorunlar
- **Ekran tamamen siyah veya donuk:** URP Sample Buffer'ın Source Buffer ayarı BlitSource değil.
- **Hiçbir şey değişmiyor:** İlk üç özelliğin Scope ayarı Per Material kalmış ya da Reference adı yanlış.
- **Efekt sahne görünümünde de çıkıyor:** Bu normal, sorun değil.
