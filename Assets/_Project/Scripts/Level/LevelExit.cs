using System;
using UnityEngine;

// Bölüm çıkışı. Sahnedeki bütün düşmanlar ölene kadar mühürlüdür (koyu kırmızı);
// açıldığında parlar ve oyuncu içine girerse bölüm biter.
[RequireComponent(typeof(Collider))]
public class LevelExit : MonoBehaviour {
    [SerializeField] Renderer portal;
    [SerializeField] Light portalLight;

    public static event Action Reached;       // GameManager bitiş ekranını açar
    public static event Action<int> Blocked;  // mühürlüyken girildi: kalan düşman sayısı
    public static event Action Opened;        // son düşman öldü

    bool isOpen, reached;
    int remaining;
    float nextCheck;

    void Awake() {
        GetComponent<Collider>().isTrigger = true;
        Refresh(false);
    }

    void Update() {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + 0.25f;
        Refresh(true);
    }

    // Kalan düşmanları sayar; mühür durumu değiştiyse portalın rengini ve ışığını günceller.
    void Refresh(bool notify) {
        remaining = 0;
        foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)) if (!e.IsDead) remaining++;
        bool open = remaining == 0;
        if (notify && open == isOpen) return;
        isOpen = open;
        var block = new MaterialPropertyBlock();
        portal.GetPropertyBlock(block);
        block.SetColor("_BaseColor", open ? new Color(4f, 0.3f, 0.15f) : new Color(0.6f, 0.02f, 0.02f));
        portal.SetPropertyBlock(block);
        portalLight.intensity = open ? 3f : 0.6f;
        if (notify && open) Opened?.Invoke();
    }

    void OnTriggerEnter(Collider other) {
        if (!IsPlayer(other)) return;
        Refresh(true);
        if (!isOpen) Blocked?.Invoke(remaining);
    }

    // Stay: oyuncu kapıda beklerken son düşman ölürse de bölüm biter.
    void OnTriggerStay(Collider other) {
        if (reached || !isOpen || !IsPlayer(other)) return;
        reached = true;
        Reached?.Invoke();
    }

    static bool IsPlayer(Collider other) => other.GetComponentInParent<BloodResource>() != null;
}
