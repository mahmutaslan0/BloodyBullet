using UnityEngine;

// Üzerinden geçince alınan, kendi etrafında dönen eşya. Alt sınıf ödülünü verir, sonra base.OnPlayer() çağırır.
public abstract class Pickup : PlayerTrigger {
    void Update() => transform.Rotate(0f, 90f * Time.deltaTime, 0f);
}
