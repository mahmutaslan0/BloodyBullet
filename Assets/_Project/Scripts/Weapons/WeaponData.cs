using UnityEngine;

namespace BloodyBullet.Weapons
{
    [CreateAssetMenu(menuName = "BloodyBullet/Weapon Data", fileName = "WD_NewWeapon")]
    public class WeaponData : ScriptableObject
    {
        public string displayName;
        public AudioClip shotSound;
        [Range(0.3f, 2f)] public float shotPitch = 1f;
        [Min(0f)] public float bloodCost = 4f;
        [Min(0f)] public float damage = 25f;
        [Min(0.01f)] public float fireInterval = 0.18f;
        [Min(1f)] public float range = 80f;
        [Min(0f)] public float impactForce = 6f;
        [Tooltip("Multiplies screen shake, recoil and viewmodel kick.")]
        [Min(0f)] public float kick = 1f;
        public LayerMask hitMask = ~0;
    }
}
