using UnityEngine;

// Hasar alabilen her şey: oyuncu, düşman, fıçı, düşman mermisi.
public interface IDamageable {
    void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal);
}
