using UnityEngine;

// Silah ayarları (Data/WD_* dosyaları). Hasar, kan maliyeti ve atış hızı buradan ayarlanır.
[CreateAssetMenu(menuName = "BloodyBullet/Weapon Data", fileName = "WD_NewWeapon")]
public class WeaponData : ScriptableObject {
    public string displayName;
    public AudioClip shotSound;
    public float shotPitch = 1f, bloodCost = 4f, damage = 25f, fireInterval = 0.18f, range = 80f, impactForce = 6f;
    public float kick = 1f; // ekran sarsıntısı, bakış tepmesi ve silah tepmesinin çarpanı
}
