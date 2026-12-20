using System;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Weapons
{
    /// <summary>Base of all weapons: pays blood, keeps the fire rate, shoots rays. Subclasses only write Shoot().</summary>
    public abstract class Weapon : MonoBehaviour
    {
        [SerializeField] WeaponData data;
        [SerializeField] BloodResource blood;
        [SerializeField] Transform aimOrigin, muzzle;
        [SerializeField] ParticleSystem muzzleFlash;
        [SerializeField] BulletTracer tracerPrefab;
        [SerializeField] GameObject surfaceImpactPrefab, fleshImpactPrefab;

        float nextFireTime;

        [field: SerializeField] public bool Owned { get; set; }

        public WeaponData Data => data;

        /// <summary>Once per shot. The bool is true if an enemy was hit.</summary>
        public static event Action<WeaponData, bool> Fired;
        public static event Action DryFired;

        /// <summary>Fires the weapon's rays and returns true if any of them hit an enemy.</summary>
        protected abstract bool Shoot();

        public void TryFire()
        {
            if (Time.time < nextFireTime) return;
            nextFireTime = Time.time + data.fireInterval;
            if (!blood.TrySpend(data.bloodCost)) { DryFired?.Invoke(); return; }
            muzzleFlash.Play(true);
            Fired?.Invoke(data, Shoot());
        }

        /// <summary>One ray, up to <paramref name="spread"/> degrees off the crosshair.</summary>
        protected bool ShootRay(float spread = 0f)
        {
            Vector3 dir = aimOrigin.rotation * Quaternion.Euler(UnityEngine.Random.insideUnitCircle * spread) * Vector3.forward;
            bool didHit = Physics.Raycast(aimOrigin.position, dir, out RaycastHit hit, data.range, data.hitMask, QueryTriggerInteraction.Ignore);
            Instantiate(tracerPrefab).Show(muzzle.position, didHit ? hit.point : aimOrigin.position + dir * data.range);
            if (!didHit) return false;

            var target = hit.collider.GetComponentInParent<IDamageable>();
            target?.TakeDamage(data.damage, hit.point, hit.normal);
            if (hit.rigidbody != null) hit.rigidbody.AddForceAtPosition(dir * data.impactForce, hit.point, ForceMode.Impulse);
            Destroy(Instantiate(target != null ? fleshImpactPrefab : surfaceImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal)), 3f);
            return target != null;
        }
    }
}
