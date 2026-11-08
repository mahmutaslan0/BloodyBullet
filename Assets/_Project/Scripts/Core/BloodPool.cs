using System;
using UnityEngine;

namespace BloodyBullet.Core
{
    /// <summary>
    /// Pure logic for the single "blood" resource. Blood is both health and ammo.
    /// Kept free of MonoBehaviour so it can be unit tested in EditMode.
    /// </summary>
    public sealed class BloodPool
    {
        public float Max { get; }
        public float Current { get; private set; }
        public float Normalized => Current / Max;
        public bool IsDepleted => Current <= 0f;

        /// <summary>(current, delta) after every change.</summary>
        public event Action<float, float> Changed;
        public event Action Depleted;

        public BloodPool(float max, float start)
        {
            if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = Mathf.Clamp(start, 0f, max);
        }

        /// <summary>Spends blood to fire. Returns false if not enough blood remains.</summary>
        public bool TrySpend(float amount)
        {
            if (amount < 0f || IsDepleted || Current < amount) return false;
            Apply(-amount);
            return true;
        }

        /// <summary>Damage always applies, even if it empties the pool.</summary>
        public void TakeDamage(float amount)
        {
            if (amount <= 0f || IsDepleted) return;
            Apply(-amount);
        }

        public void Gain(float amount)
        {
            if (amount <= 0f || IsDepleted) return;
            Apply(amount);
        }

        void Apply(float delta)
        {
            float before = Current;
            Current = Mathf.Clamp(Current + delta, 0f, Max);
            float actual = Current - before;
            if (Mathf.Approximately(actual, 0f)) return;
            Changed?.Invoke(Current, actual);
            if (IsDepleted) Depleted?.Invoke();
        }
    }
}
