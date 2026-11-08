using System;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Enemy health. Below the execute threshold the enemy becomes executable.
    /// That state drives the ExecuteGlow shader and the player's drain ability.
    /// </summary>
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] float maxHealth = 100f;
        [SerializeField, Range(0f, 1f)] float executeThreshold = 0.3f;

        float current = -1f;

        public float Current => current < 0f ? maxHealth : current;
        public float Normalized => Current / maxHealth;
        public bool IsDead => Current <= 0f;
        public bool IsExecutable => !IsDead && Normalized <= executeThreshold;

        public event Action<float, Vector3, Vector3> Damaged; // amount, point, normal
        public event Action BecameExecutable;
        public event Action Died;
        /// <summary>Raised for every enemy death (audio, camera feedback).</summary>
        public static event Action<EnemyHealth> AnyDied;

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (IsDead || amount <= 0f) return;
            bool wasExecutable = IsExecutable;
            current = Mathf.Max(0f, Current - amount);
            Damaged?.Invoke(amount, hitPoint, hitNormal);

            if (IsDead) { Died?.Invoke(); AnyDied?.Invoke(this); }
            else if (!wasExecutable && IsExecutable) BecameExecutable?.Invoke();
        }

        /// <summary>Instant kill used by the execute ability.</summary>
        public void Execute()
        {
            if (IsDead) return;
            current = 0f;
            Died?.Invoke();
            AnyDied?.Invoke(this);
        }
    }
}
