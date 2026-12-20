using BloodyBullet.Weapons;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    public class WeaponPickup : Pickup
    {
        [SerializeField] int slot = 1;

        protected override void OnPlayer(GameObject player)
        {
            player.GetComponent<WeaponInventory>().Give(slot);
            base.OnPlayer(player);
        }
    }
}
