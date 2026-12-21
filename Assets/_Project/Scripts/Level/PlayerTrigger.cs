using System;
using UnityEngine;

// Oyuncu içine girince tepki veren her şeyin temeli (pickup'lar, kapı).
// Tek başına kullanılırsa bir kerelik ipucudur: mesajını gösterir ve kaybolur.
[RequireComponent(typeof(Collider))]
public class PlayerTrigger : MonoBehaviour {
    [SerializeField] protected string message;
    public static event Action<string> Message; // HUD ekranda gösterir

    protected void Say(string text) => Message?.Invoke(text);

    protected virtual void OnPlayer(GameObject player) {
        Say(message);
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other) {
        if (other.TryGetComponent(out BloodResource player)) OnPlayer(player.gameObject);
    }
}
