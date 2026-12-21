using UnityEngine;

// Düşmanın yavaş kan mermisi. SphereCast ile ilerler, böylece duvardan geçmez.
// Sadece oyuncuya hasar verir; oyuncu onu havada vurup patlatabilir.
public class Projectile : MonoBehaviour, IDamageable {
    [SerializeField] GameObject impactPrefab;
    [SerializeField] ParticleSystem trail; // çarpınca ayrılır, böylece aniden kaybolmaz, söner
    float speed = 9f, damage = 12f, dieAt;
    Transform owner;
    bool done;

    public void Launch(float speed, float damage, GameObject owner) {
        this.speed = speed;
        this.damage = damage;
        this.owner = owner.transform;
    }

    void Start() => dieAt = Time.time + 6f;

    void Update() {
        if (done) return;
        float step = speed * Time.deltaTime;
        if (Physics.SphereCast(transform.position, 0.15f, transform.forward, out RaycastHit hit, step, ~0, QueryTriggerInteraction.Ignore)
            && !hit.collider.transform.IsChildOf(transform) && !(owner != null && hit.collider.transform.IsChildOf(owner))) {
            transform.position = hit.point;
            var player = hit.collider.GetComponentInParent<BloodResource>();
            if (player != null) player.TakeDamage(damage, hit.point, hit.normal);
            Explode(hit.normal);
            return;
        }
        transform.position += transform.forward * step;
        if (Time.time >= dieAt) Explode(-transform.forward);
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal) => Explode(hitNormal); // oyuncu vurdu: zararsız patlar

    void Explode(Vector3 normal) {
        if (done) return;
        done = true;
        Destroy(Instantiate(impactPrefab, transform.position, Quaternion.LookRotation(normal)), 3f);
        trail.transform.SetParent(null, true);
        trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        Destroy(trail.gameObject, 2f);
        Destroy(gameObject);
    }
}
