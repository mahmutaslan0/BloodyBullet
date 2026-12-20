using UnityEngine;

namespace BloodyBullet.Weapons
{
    /// <summary>Kan Saçması: many weak rays in a cone, deadly up close.</summary>
    public class BloodShotgun : Weapon
    {
        [SerializeField] int pellets = 8;
        [SerializeField] float spread = 6f;

        protected override bool Shoot()
        {
            bool hitEnemy = false;
            for (int i = 0; i < pellets; i++) hitEnemy |= ShootRay(spread);
            return hitEnemy;
        }
    }
}
