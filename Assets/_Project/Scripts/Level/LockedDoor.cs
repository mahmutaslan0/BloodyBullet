using UnityEngine;

// Kilitliyken mesajını gösterir; oyuncu anahtarla gelince açılır.
public class LockedDoor : PlayerTrigger {
    [SerializeField] Transform leaf;
    bool open;
    public bool Unlocked { get; set; }

    protected override void OnPlayer(GameObject player) {
        if (!Unlocked) { Say(message); return; }
        open = true;
        leaf.GetComponent<Collider>().enabled = false; // dönerken oyuncuyu sıkıştırmasın
    }

    void Update() {
        if (open) leaf.localRotation = Quaternion.RotateTowards(leaf.localRotation, Quaternion.Euler(0f, 100f, 0f), 180f * Time.deltaTime);
    }
}
