using BloodyBullet.Level;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    public class KeyPickup : Pickup
    {
        [SerializeField] LockedDoor door;

        protected override void OnPlayer(GameObject player)
        {
            door.Unlocked = true;
            base.OnPlayer(player);
        }
    }
}
