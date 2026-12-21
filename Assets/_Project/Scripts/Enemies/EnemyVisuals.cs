using UnityEngine;

// SG_EnemyFX shader'ına her kare üç değer gönderir: vurulunca beyaz parlama,
// infaz edilebilirken kırmızı nabız, ölünce erime. Gölge'nin yarı görünmezliği de erimeyi kullanır.
[RequireComponent(typeof(EnemyHealth))]
public class EnemyVisuals : MonoBehaviour {
    public float Fade { get; set; } // 0: tam görünür, 1: görünmez. İnfaz edilebilir düşman hep görünür.
    EnemyHealth health;
    Renderer[] renderers;
    MaterialPropertyBlock block;
    float flash, deathTime = -1f;

    void Awake() {
        health = GetComponent<EnemyHealth>();
        renderers = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        health.Damaged += () => flash = 1f;
        health.Died += () => deathTime = Time.time;
    }

    void Update() {
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime / 0.1f);
        float glow = health.IsExecutable ? 0.5f + 0.5f * Mathf.Sin(Time.time * 6f) : 0f;
        float dissolve = deathTime < 0f ? (health.IsExecutable ? 0f : Fade) : Mathf.Clamp01((Time.time - deathTime - 0.6f) / 1.2f);
        foreach (var r in renderers) { // MaterialPropertyBlock: aynı materyali kullanan düşmanlar birbirini etkilemez
            r.GetPropertyBlock(block);
            block.SetFloat("_FlashAmount", flash);
            block.SetFloat("_ExecuteGlow", glow);
            block.SetFloat("_DissolveAmount", dissolve);
            r.SetPropertyBlock(block);
        }
    }
}
