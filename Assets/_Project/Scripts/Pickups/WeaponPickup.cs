using BloodyBullet.Weapons;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    public class WeaponPickup : Pickup
    {
        [SerializeField] int slot = 1;

        protected override void Collect(GameObject player) => player.GetComponent<WeaponInventory>().Give(slot);
    }
}
