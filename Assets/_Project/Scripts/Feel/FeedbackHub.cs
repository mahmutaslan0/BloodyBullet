using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

// Ekran hissi tek yerde: Cinemachine sarsıntısı, hitstop (oyunun bir anlığına yavaşlaması) ve FOV vuruşu.
// Oyun kodu bu sınıfı bilmez; bu sınıf oyun olaylarını dinler.
[RequireComponent(typeof(CinemachineImpulseSource))]
public class FeedbackHub : MonoBehaviour {
    [SerializeField] CinemachineCamera vcam;
    [SerializeField] BloodResource blood;
    [SerializeField] ExecuteAbility execute;
    [SerializeField] FPSController controller;
    CinemachineImpulseSource impulse;
    float baseFov, fovOffset;
    Coroutine hitstop;

    void Awake() {
        impulse = GetComponent<CinemachineImpulseSource>();
        baseFov = vcam.Lens.FieldOfView;
        blood.Damaged += () => { Shake(0.45f); Hitstop(0.03f); };
        execute.Executed += () => { Shake(0.7f); Hitstop(0.09f); FovKick(-8f); };
    }

    void OnEnable() { Weapon.Fired += OnFired; EnemyHealth.AnyDied += OnEnemyDied; BloodBarrel.Exploded += OnExploded; }

    void OnDisable() {
        Weapon.Fired -= OnFired; EnemyHealth.AnyDied -= OnEnemyDied; BloodBarrel.Exploded -= OnExploded;
        Time.timeScale = 1f; // hitstop sırasında sahne kapanırsa oyun yavaş kalmasın
    }

    void Update() { // FOV vuruşu yavaşça normale döner
        fovOffset = Mathf.MoveTowards(fovOffset, 0f, 30f * Time.unscaledDeltaTime);
        var lens = vcam.Lens;
        lens.FieldOfView = baseFov + fovOffset;
        vcam.Lens = lens;
    }

    void OnFired(WeaponData weapon, bool hitEnemy) { // silahın kick değeri hepsini çarpar
        Shake(0.08f * weapon.kick);
        FovKick(1.5f * weapon.kick);
        controller.AddRecoil(1.2f * weapon.kick, 0.4f * weapon.kick);
    }

    void OnEnemyDied(EnemyHealth enemy) => Shake(0.2f);
    void OnExploded() => Shake(0.8f);

    void Shake(float force) {
        if (force > 0f) impulse.GenerateImpulseWithVelocity(Random.onUnitSphere * force);
    }

    void FovKick(float degrees) => fovOffset = Mathf.Clamp(fovOffset + degrees, -20f, 20f);

    void Hitstop(float duration) {
        if (hitstop != null) StopCoroutine(hitstop);
        hitstop = StartCoroutine(HitstopRoutine(duration));
    }

    IEnumerator HitstopRoutine(float duration) {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        if (Time.timeScale > 0f) Time.timeScale = 1f; // bu sırada duraklatma menüsü açıldıysa oyun durgun kalsın
        hitstop = null;
    }
}
