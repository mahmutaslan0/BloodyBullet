using UnityEngine;

namespace BloodyBullet.Level
{
    /// <summary>Shows its message while locked; swings open when the player returns with the key.</summary>
    public class LockedDoor : PlayerTrigger
    {
        [SerializeField] Transform leaf;

        bool open;

        public bool Unlocked { get; set; }

        protected override void OnPlayer(GameObject player)
        {
            if (!Unlocked) { Say(message); return; }
            open = true;
            leaf.GetComponent<Collider>().enabled = false; // never traps the player while swinging
        }

        void Update()
        {
            if (open) leaf.localRotation = Quaternion.RotateTowards(leaf.localRotation, Quaternion.Euler(0f, 100f, 0f), 180f * Time.deltaTime);
        }
    }
}
