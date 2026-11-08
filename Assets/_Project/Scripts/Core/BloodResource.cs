using System;
using UnityEngine;

namespace BloodyBullet.Core
{
    /// <summary>
    /// Player-side wrapper around <see cref="BloodPool"/>. UI, the vignette shader and audio
    /// subscribe to <see cref="Changed"/> and <see cref="Depleted"/>.
    /// </summary>
    public class BloodResource : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] float maxBlood = 100f;
        [SerializeField, Min(0f)] float startBlood = 100f;

        BloodPool pool;

        public BloodPool Pool => pool ??= CreatePool();
        public float Current => Pool.Current;
        public float Normalized => Pool.Normalized;

        public event Action<float, float> Changed;
        public event Action Depleted;
        /// <summary>Raised only for damage taken (not for blood spent on shots).</summary>
        public event Action<float> Damaged;

        BloodPool CreatePool()
        {
            var p = new BloodPool(maxBlood, startBlood);
            p.Changed += (current, delta) => Changed?.Invoke(current, delta);
            p.Depleted += () => Depleted?.Invoke();
            return p;
        }

        public bool TrySpend(float amount) => Pool.TrySpend(amount);
        public void Gain(float amount) => Pool.Gain(amount);
        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (amount <= 0f || Pool.IsDepleted) return;
            Pool.TakeDamage(amount);
            Damaged?.Invoke(amount);
        }
    }
}
