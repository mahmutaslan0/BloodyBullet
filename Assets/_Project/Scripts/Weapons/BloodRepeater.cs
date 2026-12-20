using UnityEngine;

namespace BloodyBullet.Weapons
{
    /// <summary>Kan Arbaleti: very fast fire that gets less accurate while the trigger is held.</summary>
    public class BloodRepeater : Weapon
    {
        [SerializeField] float spreadPerShot = 0.35f, maxSpread = 4f;

        float spread, lastShot;

        protected override bool Shoot()
        {
            spread = Time.time - lastShot > 0.25f ? 0f : Mathf.Min(spread + spreadPerShot, maxSpread);
            lastShot = Time.time;
            return ShootRay(spread);
        }
    }
}
