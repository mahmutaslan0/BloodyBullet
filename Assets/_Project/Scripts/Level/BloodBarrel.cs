using System;
using System.Linq;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Level
{
    /// <summary>Explodes when shot and hurts everything nearby: enemies, the player and other barrels.</summary>
    public class BloodBarrel : MonoBehaviour, IDamageable
    {
        [SerializeField] float damage = 100f, radius = 4.5f;
        [SerializeField] GameObject explosionPrefab;

        bool exploded;

        public static event Action Exploded;

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (exploded) return; // barrels can set each other off
            exploded = true;

            Vector3 center = transform.position + Vector3.up;
            foreach (var target in Physics.OverlapSphere(center, radius).GroupBy(c => c.GetComponentInParent<IDamageable>()).Where(g => g.Key != null))
            {
                Vector3 point = target.First().ClosestPoint(center);
                target.Key.TakeDamage(damage * (1f - Vector3.Distance(center, point) / radius), point, Vector3.up); // weaker further away
            }

            Destroy(Instantiate(explosionPrefab, center, Quaternion.identity), 3f);
            Exploded?.Invoke();
            Destroy(gameObject);
        }
    }
}
