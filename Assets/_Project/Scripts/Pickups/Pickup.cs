using System;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    /// <summary>Base of items collected by walking over them. Subclasses only write Collect().</summary>
    [RequireComponent(typeof(SphereCollider))]
    public abstract class Pickup : MonoBehaviour
    {
        [SerializeField] string message;

        /// <summary>Carries the text the HUD shows.</summary>
        public static event Action<string> Collected;

        protected abstract void Collect(GameObject player);

        void Update() => transform.Rotate(0f, 90f * Time.deltaTime, 0f);

        void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out BloodResource player)) return;
            Collect(player.gameObject);
            Collected?.Invoke(message);
            Destroy(gameObject);
        }
    }
}
