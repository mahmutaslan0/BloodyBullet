using System;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    /// <summary>
    /// Blood dropped by dead enemies. Pops out, then homes in on the player and refills blood.
    /// </summary>
    public class BloodOrb : MonoBehaviour
    {
        [SerializeField] float bloodAmount = 3f;
        [SerializeField] float popDuration = 0.35f;
        [SerializeField] float popSpeed = 4f;
        [SerializeField] float homingAcceleration = 45f;
        [SerializeField] float maxSpeed = 22f;
        [SerializeField] float collectRadius = 0.7f;
        [SerializeField] float lifetime = 12f;

        /// <summary>Raised for every collected orb (audio, HUD pulse).</summary>
        public static event Action<BloodOrb> Collected;

        BloodResource target;
        Vector3 velocity;
        float age, floorY;

        void Start()
        {
            target = FindAnyObjectByType<BloodResource>();
            var spread = UnityEngine.Random.insideUnitSphere;
            spread.y = Mathf.Abs(spread.y);
            velocity = (spread + Vector3.up) * popSpeed;
            floorY = transform.position.y - 0.8f;
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime || target == null) { Destroy(gameObject); return; }

            Vector3 goal = target.transform.position + Vector3.up * 0.9f;
            if (age < popDuration)
            {
                velocity += Physics.gravity * Time.deltaTime;
            }
            else
            {
                Vector3 desired = (goal - transform.position).normalized * maxSpeed;
                velocity = Vector3.MoveTowards(velocity, desired, homingAcceleration * Time.deltaTime);
            }

            Vector3 pos = transform.position + velocity * Time.deltaTime;
            pos.y = Mathf.Max(pos.y, floorY);
            transform.position = pos;

            if (age >= popDuration && (goal - pos).sqrMagnitude <= collectRadius * collectRadius)
            {
                target.Gain(bloodAmount);
                Collected?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }
}
