using UnityEngine;

// Anahtar: bağlı olduğu kilitli kapıyı açılabilir yapar.
public class KeyPickup : Pickup {
    [SerializeField] LockedDoor door;

    protected override void OnPlayer(GameObject player) {
        door.Unlocked = true;
        base.OnPlayer(player);
    }
}
