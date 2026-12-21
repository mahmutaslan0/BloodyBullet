using System;
using System.Linq;
using UnityEngine;

// Vurulunca patlar; yakındaki herkese (düşman, oyuncu, diğer fıçılar) uzaklıkla azalan hasar verir.
public class BloodBarrel : MonoBehaviour, IDamageable {
    const float Damage = 100f, Radius = 4.5f;
    [SerializeField] GameObject explosionPrefab;
    bool exploded;
    public static event Action Exploded;

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal) {
        if (exploded) return; // fıçılar birbirini patlatabilir, aynı fıçı iki kez patlamasın
        exploded = true;
        Vector3 center = transform.position + Vector3.up;
        foreach (var target in Physics.OverlapSphere(center, Radius).GroupBy(c => c.GetComponentInParent<IDamageable>()).Where(g => g.Key != null)) {
            Vector3 point = target.First().ClosestPoint(center); // her hedefe bir kez, en yakın noktasına göre
            target.Key.TakeDamage(Damage * (1f - Vector3.Distance(center, point) / Radius), point, Vector3.up);
        }
        Destroy(Instantiate(explosionPrefab, center, Quaternion.identity), 3f);
        Exploded?.Invoke();
        Destroy(gameObject);
    }
}
