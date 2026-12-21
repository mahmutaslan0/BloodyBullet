using UnityEngine;

// Kan Arbaleti: çok hızlı atar, tetik basılı kaldıkça isabeti düşer.
public class BloodRepeater : Weapon {
    float spread, lastShot;

    protected override bool Shoot() {
        spread = Time.time - lastShot > 0.25f ? 0f : Mathf.Min(spread + 0.35f, 4f);
        lastShot = Time.time;
        return ShootRay(spread);
    }
}
