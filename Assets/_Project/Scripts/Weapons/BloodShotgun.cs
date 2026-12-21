// Kan Saçması: koni içinde 8 zayıf ışın, yakında öldürücü.
public class BloodShotgun : Weapon {
    protected override bool Shoot() {
        bool hitEnemy = false;
        for (int i = 0; i < 8; i++) hitEnemy |= ShootRay(6f);
        return hitEnemy;
    }
}
