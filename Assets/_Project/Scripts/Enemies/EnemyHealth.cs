using System;
using UnityEngine;

// Düşman canı. Eşiğin altına inince infaz edilebilir olur: kırmızı parlar ve oyuncu E ile infaz edebilir.
public class EnemyHealth : MonoBehaviour, IDamageable {
    [SerializeField] float maxHealth = 100f;
    [SerializeField, Range(0f, 1f)] float executeThreshold = 0.3f;
    float current = -1f; // -1: hiç hasar almadı (tam can). Awake'e bağlı değil, çıkış kapısı ilk karede de doğru sayar.

    float Current => current < 0f ? maxHealth : current;
    public float Normalized => Current / maxHealth;
    public bool IsDead => Current <= 0f;
    public bool IsExecutable => !IsDead && Normalized <= executeThreshold;

    public event Action Damaged, Died;
    public static event Action<EnemyHealth> AnyDied; // her düşman ölümü: ses, sarsıntı, öldürme sayacı

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal) {
        if (IsDead || amount <= 0f) return;
        current = Mathf.Max(0f, Current - amount);
        Damaged?.Invoke();
        if (IsDead) Die();
    }

    public void Execute() { // infaz: anında ölüm
        if (IsDead) return;
        current = 0f;
        Die();
    }

    void Die() {
        Died?.Invoke();
        AnyDied?.Invoke(this);
    }
}
