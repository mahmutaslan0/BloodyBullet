using System;
using BloodyBullet.Core;
using UnityEngine;

namespace BloodyBullet.Level
{
    /// <summary>
    /// Base of everything that reacts when the player walks into it: pickups and doors.
    /// On its own it is a one-time hint: shows its message and disappears.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PlayerTrigger : MonoBehaviour
    {
        [SerializeField] protected string message;

        /// <summary>Text for the HUD.</summary>
        public static event Action<string> Message;

        protected void Say(string text) => Message?.Invoke(text);

        protected virtual void OnPlayer(GameObject player)
        {
            Say(message);
            Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out BloodResource player)) OnPlayer(player.gameObject);
        }
    }
}
