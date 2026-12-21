using System;
using UnityEngine;

// Oyuncunun tek kaynağı: kan hem can hem mermi. HUD, vinyet, ses ve sarsıntı bu olayları dinler.
public class BloodResource : MonoBehaviour, IDamageable {
    const float Max = 100f;
    public float Current { get; private set; } = Max;
    public float Normalized => Current / Max;
    public bool IsEmpty => Current <= 0f;

    public event Action Depleted;
    public event Action Damaged; // sadece hasar alınca, atışa harcanan kanda değil

    public bool TrySpend(float amount) {
        if (amount < 0f || IsEmpty || Current < amount) return false;
        Change(-amount);
        return true;
    }

    public void Gain(float amount) {
        if (amount > 0f && !IsEmpty) Change(amount);
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal) {
        if (amount <= 0f || IsEmpty) return;
        Change(-amount);
        Damaged?.Invoke();
    }

    void Change(float delta) {
        bool wasEmpty = IsEmpty;
        Current = Mathf.Clamp(Current + delta, 0f, Max);
        if (!wasEmpty && IsEmpty) Depleted?.Invoke();
    }
}
