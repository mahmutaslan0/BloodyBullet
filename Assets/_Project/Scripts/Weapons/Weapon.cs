using System;
using UnityEngine;

// Bütün silahların temeli: kan öder, atış hızını korur, ışın atar. Alt sınıflar sadece Shoot() yazar.
public abstract class Weapon : MonoBehaviour {
    [SerializeField] WeaponData data;
    [SerializeField] BloodResource blood;
    [SerializeField] Transform aimOrigin, muzzle;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] BulletTracer tracerPrefab;
    [SerializeField] GameObject surfaceImpactPrefab, fleshImpactPrefab;
    [field: SerializeField] public bool Owned { get; set; }
    public WeaponData Data => data;
    float nextFireTime;

    public static event Action<WeaponData, bool> Fired; // her atışta bir kez; bool: düşmana isabet etti mi
    public static event Action DryFired; // kan yetmedi

    protected abstract bool Shoot(); // ışınları atar, düşmana isabet varsa true döner

    public void TryFire() {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + data.fireInterval;
        if (!blood.TrySpend(data.bloodCost)) { DryFired?.Invoke(); return; }
        muzzleFlash.Play(true);
        Fired?.Invoke(data, Shoot());
    }

    // Nişangahtan en fazla "spread" derece sapan tek ışın.
    protected bool ShootRay(float spread = 0f) {
        Vector3 dir = aimOrigin.rotation * Quaternion.Euler(UnityEngine.Random.insideUnitCircle * spread) * Vector3.forward;
        bool didHit = Physics.Raycast(aimOrigin.position, dir, out RaycastHit hit, data.range, ~0, QueryTriggerInteraction.Ignore);
        Instantiate(tracerPrefab).Show(muzzle.position, didHit ? hit.point : aimOrigin.position + dir * data.range);
        if (!didHit) return false;

        var target = hit.collider.GetComponentInParent<IDamageable>();
        target?.TakeDamage(data.damage, hit.point, hit.normal);
        if (hit.rigidbody != null) hit.rigidbody.AddForceAtPosition(dir * data.impactForce, hit.point, ForceMode.Impulse);
        Destroy(Instantiate(target != null ? fleshImpactPrefab : surfaceImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal)), 3f);
        return target != null;
    }
}
