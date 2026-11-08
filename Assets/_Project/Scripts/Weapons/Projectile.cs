using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Weapons
{
    /// <summary>
    /// Slow enemy blood bolt. Moves with sphere casts so it never tunnels through walls.
    /// It only damages the player, and the player can shoot it out of the air.
    /// </summary>
    public class Projectile : MonoBehaviour, IDamageable
    {
        [SerializeField] float radius = 0.15f;
        [SerializeField] float lifetime = 6f;
        [SerializeField] LayerMask hitMask = ~0;
        [SerializeField] GameObject impactPrefab;
        [Tooltip("Trail particles are detached on impact so they fade out instead of vanishing.")]
        [SerializeField] ParticleSystem trail;

        float speed = 9f, damage = 12f, dieAt;
        Transform owner;
        bool done;

        public void Launch(float speed, float damage, GameObject owner)
        {
            this.speed = speed;
            this.damage = damage;
            this.owner = owner != null ? owner.transform : null;
        }

        void Start() => dieAt = Time.time + lifetime;

        void Update()
        {
            if (done) return;
            float step = speed * Time.deltaTime;

            if (Physics.SphereCast(transform.position, radius, transform.forward, out RaycastHit hit, step, hitMask, QueryTriggerInteraction.Ignore)
                && !IsOwnOrOwner(hit.collider.transform))
            {
                transform.position = hit.point;
                var player = hit.collider.GetComponentInParent<BloodResource>();
                if (player != null) player.TakeDamage(damage, hit.point, hit.normal);
                Explode(hit.normal);
                return;
            }

            transform.position += transform.forward * step;
            if (Time.time >= dieAt) Explode(-transform.forward);
        }

        bool IsOwnOrOwner(Transform t) =>
            t.IsChildOf(transform) || (owner != null && t.IsChildOf(owner));

        /// <summary>Shot by the player: pops harmlessly.</summary>
        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal) => Explode(hitNormal);

        void Explode(Vector3 normal)
        {
            if (done) return;
            done = true;
            if (impactPrefab != null)
                Destroy(Instantiate(impactPrefab, transform.position, Quaternion.LookRotation(normal)), 3f);
            if (trail != null)
            {
                trail.transform.SetParent(null, true);
                trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Destroy(trail.gameObject, 2f);
            }
            Destroy(gameObject);
        }
    }
}
