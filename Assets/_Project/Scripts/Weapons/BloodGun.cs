namespace BloodyBullet.Weapons
{
    /// <summary>Blood pistol: one precise ray.</summary>
    public class BloodGun : Weapon
    {
        protected override bool Shoot() => ShootRay();
    }
}
