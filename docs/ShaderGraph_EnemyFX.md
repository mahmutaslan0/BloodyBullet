# SG_EnemyFX — Düşman Shader Graph'ı (Hit Flash + Execute Glow + Dissolve)

Bu rehber C kişisi (Juice ve Sunum) içindir. Tek bir Shader Graph üç efekti birden taşır.
Kod tarafı hazır: [EnemyVisuals.cs](../Assets/_Project/Scripts/Enemies/EnemyVisuals.cs) bu grafiğin özelliklerini her karede sürer.
Grafik henüz yokken oyun URP Lit emission ile çalışır. Grafik materyale takıldığı anda kod kendiliğinden grafiğe geçer.

## Özellik sözleşmesi (adlar birebir aynı olmalı)
Blackboard'da her özelliğin **Reference** alanı aşağıdaki gibi olmalı. Kod bu adlarla yazıyor.

| Reference | Tür | Varsayılan | Kodu süren |
|---|---|---|---|
| `_BaseMap` | Texture2D | skeleton_texture | Materyal |
| `_FlashAmount` | Float (Slider 0-1) | 0 | EnemyVisuals: isabette 1, 0.1 sn'de 0'a iner |
| `_FlashColor` | Color (HDR) | (4, 3, 3) | Materyal |
| `_ExecuteGlow` | Float (Slider 0-1) | 0 | EnemyVisuals: infaz edilebilirken nabız atar |
| `_ExecuteColor` | Color (HDR) | (3, 0, 0) | Materyal |
| `_FresnelPower` | Float | 2.5 | Materyal |
| `_DissolveAmount` | Float (Slider 0-1) | 0 | EnemyVisuals: ölümden 0.6 sn sonra 1.2 sn'de 0'dan 1'e |
| `_DissolveScale` | Float | 30 | Materyal |
| `_EdgeWidth` | Float | 0.05 | Materyal |
| `_EdgeColor` | Color (HDR) | (6, 0.3, 0.1) | Materyal |

`_FlashAmount`, `_ExecuteGlow` ve `_DissolveAmount` için **Shader Declaration: Per Material** (veya varsayılan) yeterli. Kod MaterialPropertyBlock kullanıyor, bu yüzden her düşman kendi değerini taşır.

## Kurulum
1. `Assets/_Project/Shaders` içinde: Create > Shader Graph > URP > **Lit Shader Graph**. Adı `SG_EnemyFX`.
2. Graph Settings: **Alpha Clipping** açık. Render Face: Front.
3. Blackboard'a yukarıdaki özellikleri ekle.

### 1. Temel renk
`Sample Texture 2D (_BaseMap)` > RGBA çıkışı > Fragment **Base Color**.

### 2. Hit Flash
- `Multiply(_FlashColor, _FlashAmount)` = **Flash**.

### 3. Execute Glow (Fresnel kontur)
- `Fresnel Effect (Power = _FresnelPower)` > `Multiply(_ExecuteColor)` > `Multiply(_ExecuteGlow)` = **Glow**.

### 4. Dissolve
- `Simple Noise (UV, Scale = _DissolveScale)` = **Noise**.
- **Alpha** = Noise. **Alpha Clip Threshold** = `_DissolveAmount`.
  Not: `_DissolveAmount` 1 olunca tüm model kaybolur.
- Kenar parlaması: `Step(Noise, _DissolveAmount + _EdgeWidth)` > `Multiply(_EdgeColor)` = **Edge**.
  `_DissolveAmount` 0 iken kenar görünmesin diye bunu `Step(0.001, _DissolveAmount)` ile çarp.

### 5. Birleştir
`Add(Flash, Glow)` > `Add(Edge)` > Fragment **Emission**.

## Materyale takma
1. `Assets/_Project/Materials/M_Skeleton` materyalinin Shader'ını `Shader Graphs/SG_EnemyFX` yap.
2. `_BaseMap` olarak `skeleton_texture` ata.
3. Play: Ghoul'u vur (beyaz flash), canını %30 altına indir (kırmızı fresnel nabzı), öldür (yanan kenarla çözülme).

## Sunum için
Sunumda grafiğin ekran görüntüsünü ve üç efektin önce/sonra karşılaştırmasını göster. Her efektin hangi oyun olayına bağlandığını anlat: isabet, infaz edilebilirlik ve ölüm.
