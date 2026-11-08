using System;
using BloodyBullet.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Weapons
{
    /// <summary>Hitscan pistol that pays for every shot with the player's blood.</summary>
    public class BloodGun : MonoBehaviour
    {
        [SerializeField] WeaponData data;
        [SerializeField] BloodResource blood;
        [SerializeField] Transform aimOrigin; // usually the camera
        [SerializeField] Transform muzzle;    // where the flash and tracer start

        [Header("Optional VFX (particle prefabs)")]
        [SerializeField] ParticleSystem muzzleFlash;
        [SerializeField] BulletTracer tracerPrefab;
        [SerializeField] GameObject surfaceImpactPrefab;
        [SerializeField] GameObject fleshImpactPrefab;

        InputAction attackAction;
        float nextFireTime;

        public bool InputEnabled { get; set; } = true;
        public WeaponData Data => data;

        /// <summary>Raised after a successful shot. The bool is false on a miss.</summary>
        public event Action<RaycastHit, bool> Fired;
        /// <summary>Raised when the trigger is pulled without enough blood.</summary>
        public event Action DryFired;

        void Awake()
        {
            if (aimOrigin == null && Camera.main != null) aimOrigin = Camera.main.transform;
            if (blood == null) blood = GetComponentInParent<BloodResource>();
            attackAction = InputSystem.actions.FindAction("Player/Attack", true);
        }

        void Update()
        {
            if (!InputEnabled || data == null || Time.time < nextFireTime) return;
            if (attackAction.IsPressed()) TryFire();
        }

        public bool TryFire()
        {
            nextFireTime = Time.time + data.fireInterval;
            if (blood == null || !blood.TrySpend(data.bloodCost))
            {
                DryFired?.Invoke();
                return false;
            }

            if (muzzleFlash != null) muzzleFlash.Play(true);

            var ray = new Ray(aimOrigin.position, aimOrigin.forward);
            bool didHit = Physics.Raycast(ray, out RaycastHit hit, data.range, data.hitMask, QueryTriggerInteraction.Ignore);
            if (didHit)
            {
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                bool isFlesh = damageable != null && !ReferenceEquals(damageable, blood);
                if (isFlesh) damageable.TakeDamage(data.damage, hit.point, hit.normal);

                if (hit.rigidbody != null)
                    hit.rigidbody.AddForceAtPosition(ray.direction * data.impactForce, hit.point, ForceMode.Impulse);

                SpawnImpact(isFlesh ? fleshImpactPrefab : surfaceImpactPrefab, hit);
            }

            if (tracerPrefab != null)
            {
                Vector3 from = muzzle != null ? muzzle.position : aimOrigin.position;
                Vector3 to = didHit ? hit.point : ray.GetPoint(data.range);
                Instantiate(tracerPrefab).Show(from, to);
            }

            Fired?.Invoke(hit, didHit);
            return true;
        }

        static void SpawnImpact(GameObject prefab, RaycastHit hit)
        {
            if (prefab == null) return;
            var go = Instantiate(prefab, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(go, 3f);
        }
    }
}
