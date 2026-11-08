# SG_EnemyFX — Düşman Shader Graph'ı (Hit Flash + Execute Glow + Dissolve)

Bu rehber Shader Graph'ı az kullanmış biri için adım adım yazıldı.
Tek bir Shader Graph üç efekti birden taşır:
- **Hit Flash:** Düşman vurulunca kısa bir an parlar.
- **Execute Glow:** Canı %30'un altındaki düşmanın kenarları kırmızı nabızla yanar.
- **Dissolve:** Ölen düşman, kenarları yanarak çözülür.

Kod tarafı hazır. [EnemyVisuals.cs](../Assets/_Project/Scripts/Enemies/EnemyVisuals.cs) bu grafiğin üç özelliğini her karede değiştirir.
Grafik materyale takılana kadar oyun yedek bir yöntemle çalışır. Grafik takıldığı anda kod kendiliğinden grafiğe geçer.

---

## 0. Shader Graph penceresini tanı

Grafik dosyasına çift tıklayınca Shader Graph penceresi açılır. Pencerede şunlar var:

| Bölüm | Nerede | Ne işe yarar |
|---|---|---|
| **Toolbar** | Pencerenin en üstü | Sol başta **Save Asset**. Sağda **Blackboard**, **Graph Inspector** ve **Main Preview** aç/kapa düğmeleri. |
| **Blackboard** | Sol üstte yüzen panel | Materyalde görünen özellikler (değişkenler) burada. Görünmüyorsa toolbar'daki Blackboard'a bas. |
| **Graph Inspector** | Sağda yüzen panel | İki sekmesi var. **Graph Settings** shader'ın genel ayarları. **Node Settings** seçili özelliğin veya node'un ayarları. |
| **Master Stack** | Ortada, iki blok halinde | **Vertex** ve **Fragment** blokları. Grafiğin sonucu Fragment bloğundaki girişlere bağlanır. |
| **Main Preview** | Sağ altta | Shader'ın küre üzerindeki önizlemesi. Sağ tıklayıp modeli değiştirebilirsin. |

Temel işlemler:
- **Node eklemek:** Boş bir alana sağ tıkla ve **Create Node** seç, ya da boş alandayken **Space** tuşuna bas. Açılan arama kutusuna node adını yaz, örneğin `Multiply`.
- **Bağlantı kurmak:** Bir node'un sağındaki çıkış noktasını sürükleyip başka bir node'un solundaki giriş noktasına bırak.
- **Özelliği grafiğe koymak:** Blackboard'daki özelliği tutup boş alana sürükle. Bu bir özellik node'u oluşturur.
- **Silmek:** Node'u veya bağlantıyı seçip Delete.
- **Kaydetmek:** Sol üstteki **Save Asset**. Kaydetmeden materyal değişikliği görmez.

---

## 1. Grafiği oluştur

1. Project penceresinde `Assets/_Project/Shaders` klasörüne sağ tıkla.
2. **Create > Shader Graph > URP > Lit Shader Graph** seç. Adını `SG_EnemyFX` koy.
3. Dosyaya çift tıklayıp aç.
4. Toolbar'dan **Graph Inspector**'ı aç ve **Graph Settings** sekmesine geç. Şunları ayarla:
   - **Material:** Lit
   - **Surface Type:** Opaque
   - **Render Face:** Front
   - **Alpha Clipping:** ✔ işaretle. Bu, dissolve için şart.
5. Alpha Clipping'i açınca Fragment bloğunda **Alpha Clip Threshold** girişi belirir.
6. Fragment bloğunda **Emission** girişi yoksa bloğun boş bir yerine sağ tıkla, **Add Block Node** seç ve `Emission` ara.

---

## 2. Blackboard'a özellikleri ekle

### Bir özellik nasıl eklenir
1. Blackboard'un sağ üstündeki **+** düğmesine bas ve türü seç (Float, Color, Texture2D).
2. Yeni özellik isim kutusu açık halde gelir. Adı yaz, örneğin `FlashAmount`, ve Enter'a bas.
3. Unity **Reference** alanını kendiliğinden başına alt çizgi koyarak doldurur. `FlashAmount` adı `_FlashAmount` reference'ını üretir. **Kodun aradığı şey bu Reference'tır.**
4. Kontrol etmek için Blackboard'da özelliğe tıkla. Graph Inspector'da **Node Settings** sekmesine geç. **Reference** satırı tablodakiyle birebir aynı olmalı. Değilse bu kutuya elle yaz.
5. Aynı sekmede **Default** ile varsayılan değeri, **Mode** ile görünüm şeklini ayarla.

### Mode ayarları
- **Float, Slider:** Mode'u **Slider** yap. Altında **Min** ve **Max** belirir. 0 ve 1 gir.
- **Float, Default:** Düz sayı kutusu. Mode'a dokunma.
- **Color, HDR:** Mode'u **HDR** yap. Default rengine tıklayınca açılan pencerede **Intensity** kaydırıcısı belirir. Parlama için 1'in üstüne çıkar.
- **Texture2D:** Default kutusuna doku sürüklenebilir. Mode **White** kalsın.

Diğer ayarlar (Precision, Exposed, Shader Declaration) varsayılan değerinde kalsın. **Exposed** işaretli olmalı, zaten varsayılan olarak öyledir.

### Eklenecek 10 özellik

| Yazılacak ad | Reference (kontrol et) | Tür | Mode | Default |
|---|---|---|---|---|
| BaseMap | `_BaseMap` | Texture2D | White | skeleton_texture |
| FlashAmount | `_FlashAmount` | Float | Slider 0-1 | 0 |
| FlashColor | `_FlashColor` | Color | HDR | Beyaz, Intensity 2 |
| ExecuteGlow | `_ExecuteGlow` | Float | Slider 0-1 | 0 |
| ExecuteColor | `_ExecuteColor` | Color | HDR | Saf kırmızı, Intensity 2 |
| FresnelPower | `_FresnelPower` | Float | Default | 2.5 |
| DissolveAmount | `_DissolveAmount` | Float | Slider 0-1 | 0 |
| DissolveScale | `_DissolveScale` | Float | Default | 30 |
| EdgeWidth | `_EdgeWidth` | Float | Default | 0.05 |
| EdgeColor | `_EdgeColor` | Color | HDR | Turuncu-kırmızı, Intensity 3 |

Kod yalnızca **FlashAmount**, **ExecuteGlow** ve **DissolveAmount** değerlerini değiştirir. Diğerleri materyalden ayarlanır, istediğiniz gibi oynayabilirsiniz.

---

## 3. Node'ları kur

Her adımda önce gereken özellikleri Blackboard'dan sürükle, sonra node'ları ekle ve bağla.
Node girişlerinin adları node'un üstünde yazar, örneğin Multiply'da **A** ve **B**.

### 3.1 Temel renk
1. `BaseMap` özelliğini sürükle.
2. **Sample Texture 2D** node'u ekle.
3. `BaseMap` çıkışını Sample Texture 2D'nin **Texture** girişine bağla.
4. Sample Texture 2D'nin **RGBA** çıkışını Fragment **Base Color** girişine bağla.
5. Fragment'taki **Smoothness** kutusuna 0.2 yaz. Kemik parlak görünmesin.

### 3.2 Hit Flash
1. `FlashColor` ve `FlashAmount` özelliklerini sürükle.
2. **Multiply** node'u ekle. A'ya `FlashColor`, B'ye `FlashAmount` bağla.
3. Bu Multiply'ın çıkışına **Flash** diyeceğiz. Henüz bir yere bağlama.

### 3.3 Execute Glow (kenarlardan parlama)
1. **Fresnel Effect** node'u ekle. `FresnelPower` özelliğini **Power** girişine bağla. Normal ve View Dir girişlerine dokunma.
2. **Multiply** ekle. A'ya Fresnel çıkışını, B'ye `ExecuteColor` bağla.
3. Bir **Multiply** daha ekle. A'ya önceki Multiply'ı, B'ye `ExecuteGlow` bağla.
4. Bu çıkışa **Glow** diyeceğiz.

### 3.4 Dissolve (çözülme)
1. **Simple Noise** node'u ekle. `DissolveScale` özelliğini **Scale** girişine bağla. UV boş kalsın. Çıkışına **Noise** diyeceğiz.
2. Noise çıkışını Fragment **Alpha** girişine bağla.
3. `DissolveAmount` özelliğini Fragment **Alpha Clip Threshold** girişine bağla.
   Noise değeri eşikten küçük olan pikseller kesilir. Eşik 0'dan 1'e çıktıkça model delik delik kaybolur.

Kenar parlaması için:
4. **Add** node'u ekle. A'ya `DissolveAmount`, B'ye `EdgeWidth` bağla.
5. **Step** node'u ekle. **Edge** girişine Noise'u, **In** girişine az önceki Add'i bağla.
   Step, In değeri Edge'den büyük veya eşitse 1, değilse 0 verir. Sonuç, kesilen bölgenin hemen kenarındaki ince bant olur.
6. İkinci bir **Step** ekle. **Edge** kutusuna elle 0.001 yaz, **In** girişine `DissolveAmount` bağla.
   Bu, düşman ölmeden kenarın yanmamasını sağlar.
7. **Multiply** ekle. A'ya ilk Step'i, B'ye ikinci Step'i bağla.
8. Bir **Multiply** daha ekle. A'ya önceki Multiply'ı, B'ye `EdgeColor` bağla.
9. Bu çıkışa **Edge** diyeceğiz.

### 3.5 Hepsini Emission'da birleştir
1. **Add** ekle. A'ya Flash, B'ye Glow bağla.
2. Bir **Add** daha ekle. A'ya önceki Add'i, B'ye Edge bağla.
3. Son Add'in çıkışını Fragment **Emission** girişine bağla.
4. **Save Asset**'e bas.

Akışın özeti:
```
BaseMap ─> Sample Texture 2D ─────────────────────────> Base Color
FlashColor × FlashAmount ─────────────────(Flash)─┐
Fresnel(FresnelPower) × ExecuteColor × ExecuteGlow ─(Glow)─┤ Add ─> Add ─> Emission
Step(Noise, Dissolve+EdgeWidth) × Step(0.001, Dissolve) × EdgeColor ─(Edge)─────┘
Simple Noise(DissolveScale) ──────────────────────────> Alpha
DissolveAmount ───────────────────────────────────────> Alpha Clip Threshold
```

---

## 4. Materyale tak

1. Project penceresinde `Assets/_Project/Materials/M_Skeleton` materyalini seç.
2. Inspector'ın en üstündeki **Shader** açılır menüsünden **Shader Graphs > SG_EnemyFX** seç.
3. **BaseMap** kutusuna `Assets/ThirdParty/KayKit_Skeletons/skeleton_texture` dokusunu sürükle.
4. Renkleri ve sayıları beğenine göre ayarla.

## 5. Test et

**Oyuna girmeden:** M_Skeleton'un Inspector'ında kaydırıcıları elle oynat. Sahnedeki Ghoul'lar anında değişir.
- **FlashAmount 1:** Düşman beyaz parlamalı.
- **ExecuteGlow 1:** Kenarları kırmızı yanmalı.
- **DissolveAmount 0.5:** Model yarı yarıya delik delik olmalı, deliklerin kenarı yanmalı.

Denedikten sonra üç kaydırıcıyı **0'a geri al**. Kod oyunda bunları kendisi sürer.

**Oyunda:** Ghoul'u bir kez vur, beyaz parlamalı. Canını %30'un altına indir, kırmızı nabız atmalı. Öldür, yanan kenarlarla çözülmeli.

## Sık karşılaşılan sorunlar
- **Efekt hiç görünmüyor:** Reference adlarını kontrol et. Kod `_FlashAmount` arar, `FlashAmount` veya `_Flash_Amount` işe yaramaz.
- **Alpha Clip Threshold girişi yok:** Graph Settings'te Alpha Clipping kapalı.
- **Emission girişi yok:** Fragment bloğuna sağ tıkla, Add Block Node, Emission.
- **Model tamamen kayboldu:** DissolveAmount 0'da değil. Materyalde 0'a çek.
- **Parlama sönük:** Renk Mode'u HDR değil veya Intensity düşük.
- **Değişiklik yansımıyor:** Save Asset'e basılmamış.

## Sunum için
Grafiğin ekran görüntüsünü al ve her efektin önce/sonra halini göster. Her efektin hangi oyun olayına bağlandığını anlat: isabet, infaz edilebilirlik ve ölüm.
