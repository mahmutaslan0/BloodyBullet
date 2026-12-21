using UnityEngine;

// Yerdeki silah: oyuncunun envanterindeki yuvayı açar ve o silaha geçer.
public class WeaponPickup : Pickup {
    [SerializeField] int slot = 1;

    protected override void OnPlayer(GameObject player) {
        player.GetComponent<WeaponInventory>().Give(slot);
        base.OnPlayer(player);
    }
}
