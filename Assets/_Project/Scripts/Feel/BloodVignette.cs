using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Ekran kenarındaki kan: kan azaldıkça kenarlar kararır ve kalp atışıyla nabız atar, hasar alınca parlar.
// URP Vignette'ini sürer ve SG_BloodVignette tam ekran shader'ına üç global değer gönderir.
public class BloodVignette : MonoBehaviour {
    const float BaseIntensity = 0.25f, LowBloodIntensity = 0.45f, LowThreshold = 0.35f, FlashIntensity = 0.25f;
    [SerializeField] Volume volume;
    [SerializeField] BloodResource blood;
    Vignette vignette;
    float flash, phase;

    public event Action Beat; // kan azken her kalp atışında
    public float LowBlood { get; private set; } // 0: kan yeterli, 1: neredeyse bitti

    void Start() {
        if (volume.profile.TryGet(out vignette)) vignette.color.Override(new Color(0.35f, 0f, 0.02f)); // .profile kopyadır, asset değişmez
        blood.Damaged += () => flash = 1f;
    }

    void Update() {
        float dt = Time.unscaledDeltaTime;
        LowBlood = 1f - Mathf.Clamp01(blood.Normalized / LowThreshold);
        phase += dt * Mathf.Lerp(1f, 2.2f, LowBlood); // kan azaldıkça kalp hızlanır
        if (phase >= 1f) {
            phase -= 1f;
            if (LowBlood > 0f && !blood.IsEmpty) Beat?.Invoke();
        }
        float pulse = LowBlood > 0f ? Mathf.Exp(-phase * 6f) : 0f; // ani vuruş, yavaş sönüş
        flash = Mathf.MoveTowards(flash, 0f, 3f * dt);
        if (vignette != null)
            vignette.intensity.Override(Mathf.Clamp01(BaseIntensity + (LowBloodIntensity - BaseIntensity) * LowBlood * (0.75f + 0.25f * pulse) + FlashIntensity * flash));
        Shader.SetGlobalFloat("_BloodLow", LowBlood);
        Shader.SetGlobalFloat("_BloodPulse", pulse);
        Shader.SetGlobalFloat("_DamageFlash", flash);
    }
}
