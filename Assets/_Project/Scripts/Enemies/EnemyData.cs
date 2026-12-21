using UnityEngine;

// Düşman ayarları (Data/ED_* dosyaları): hız, görüş, yakın dövüş ve menzilli saldırı değerleri.
[CreateAssetMenu(menuName = "BloodyBullet/Enemy Data", fileName = "ED_NewEnemy")]
public class EnemyData : ScriptableObject {
    public float moveSpeed = 3.5f, detectRange = 15f, attackCooldown = 1.4f, hitStunDuration = 0.25f, corpseLifetime = 2.5f;
    public float attackRange = 1.8f, attackDamage = 10f, attackHitDelay = 0.4f; // yakın dövüş
    public GameObject projectilePrefab; // menzilli
    public float projectileSpeed = 9f, projectileDamage = 12f, minRange = 6f, preferredRange = 12f, castWindup = 0.45f, aimLead = 0.5f;
}
