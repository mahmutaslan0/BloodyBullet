using UnityEngine;

// Oyun olaylarının sesleri. Her yuvaya birkaç ses konabilir; her seferinde rastgele biri
// hafif farklı perdeyle çalar, böylece aynı ses tekrar edince yapay duyulmaz.
[RequireComponent(typeof(AudioSource))]
public class AudioFeedback : MonoBehaviour {
    [SerializeField] BloodResource blood;
    [SerializeField] ExecuteAbility execute;
    [SerializeField] BloodVignette vignette;
    [SerializeField] AudioClip[] dryFire, playerHurt, execution, orbCollect, heartbeat;
    [SerializeField] AudioClip[] altarUse, levelComplete, explosion, message, fleshHit, surfaceHit, enemyDeath;
    AudioSource source;
    float nextDryFire;

    void Awake() {
        source = GetComponent<AudioSource>();
        blood.Damaged += () => Play(playerHurt);
        execute.Executed += () => Play(execution);
        vignette.Beat += () => Play(heartbeat, 0.4f + 0.6f * vignette.LowBlood); // kalp sesi ekrandaki nabızla aynı anda
    }

    // Statik olaylar sahneden uzun yaşar, bu yüzden sahne kapanırken aboneliği bırakırız.
    void OnEnable() {
        Weapon.Fired += OnFired; Weapon.DryFired += OnDryFired; EnemyHealth.AnyDied += OnEnemyDied;
        BloodOrb.Collected += OnOrb; BloodAltar.AnyUsed += OnAltarUsed; LevelExit.Reached += OnLevelComplete;
        BloodBarrel.Exploded += OnExploded; PlayerTrigger.Message += OnMessage;
    }

    void OnDisable() {
        Weapon.Fired -= OnFired; Weapon.DryFired -= OnDryFired; EnemyHealth.AnyDied -= OnEnemyDied;
        BloodOrb.Collected -= OnOrb; BloodAltar.AnyUsed -= OnAltarUsed; LevelExit.Reached -= OnLevelComplete;
        BloodBarrel.Exploded -= OnExploded; PlayerTrigger.Message -= OnMessage;
    }

    void OnOrb() => Play(orbCollect, 0.5f);
    void OnAltarUsed() => Play(altarUse);
    void OnLevelComplete() => Play(levelComplete);
    void OnExploded() => Play(explosion);
    void OnMessage(string text) => Play(message, 0.5f);

    void OnFired(WeaponData weapon, bool hitEnemy) {
        PlayClip(weapon.shotSound, 0.7f, weapon.shotPitch); // atış sesi silaha ait (WD_* dosyası)
        Play(hitEnemy ? fleshHit : surfaceHit, 0.6f);
    }

    void OnDryFired() {
        if (Time.time < nextDryFire) return; // tetik basılı tutulurken sürekli çalmasın
        nextDryFire = Time.time + 0.25f;
        Play(dryFire);
    }

    void OnEnemyDied(EnemyHealth enemy) { // 3D ses, düşmanın olduğu yerde
        var clip = Pick(enemyDeath);
        if (clip != null) AudioSource.PlayClipAtPoint(clip, enemy.transform.position);
    }

    void Play(AudioClip[] set, float volume = 1f) => PlayClip(Pick(set), volume, 1f);

    void PlayClip(AudioClip clip, float volume, float pitch) {
        if (clip == null) return;
        source.pitch = pitch + Random.Range(-0.08f, 0.08f);
        source.PlayOneShot(clip, volume);
    }

    static AudioClip Pick(AudioClip[] set) => set.Length == 0 ? null : set[Random.Range(0, set.Length)];
}
