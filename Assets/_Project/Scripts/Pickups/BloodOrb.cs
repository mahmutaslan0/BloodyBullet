using System;
using UnityEngine;

// Ölen düşmandan saçılan kan. Önce fırlar, sonra oyuncuya uçar ve kanını doldurur.
public class BloodOrb : MonoBehaviour {
    const float BloodAmount = 3f, PopDuration = 0.35f, HomingAcceleration = 45f, MaxSpeed = 22f, CollectRadius = 0.7f, Lifetime = 12f;
    public static event Action Collected;
    BloodResource target;
    Vector3 velocity;
    float age, floorY;

    void Start() {
        target = FindAnyObjectByType<BloodResource>();
        var spread = UnityEngine.Random.insideUnitSphere;
        spread.y = Mathf.Abs(spread.y);
        velocity = (spread + Vector3.up) * 4f;
        floorY = transform.position.y - 0.8f;
    }

    void Update() {
        age += Time.deltaTime;
        if (age >= Lifetime || target == null) { Destroy(gameObject); return; }
        Vector3 goal = target.transform.position + Vector3.up * 0.9f;
        if (age < PopDuration) velocity += Physics.gravity * Time.deltaTime; // fırlama
        else velocity = Vector3.MoveTowards(velocity, (goal - transform.position).normalized * MaxSpeed, HomingAcceleration * Time.deltaTime); // oyuncuya uçma
        Vector3 pos = transform.position + velocity * Time.deltaTime;
        pos.y = Mathf.Max(pos.y, floorY);
        transform.position = pos;
        if (age < PopDuration || (goal - pos).sqrMagnitude > CollectRadius * CollectRadius) return;
        target.Gain(BloodAmount);
        Collected?.Invoke();
        Destroy(gameObject);
    }
}
