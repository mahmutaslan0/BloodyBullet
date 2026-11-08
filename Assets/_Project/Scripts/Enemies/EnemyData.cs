using UnityEngine;

namespace BloodyBullet.Enemies
{
    [CreateAssetMenu(menuName = "BloodyBullet/Enemy Data", fileName = "ED_NewEnemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Movement")]
        [Min(0f)] public float moveSpeed = 3.5f;
        [Min(0f)] public float detectRange = 15f;

        [Header("Attack (shared)")]
        [Min(0.1f)] public float attackCooldown = 1.4f;

        [Header("Melee")]
        [Min(0f)] public float attackRange = 1.8f;
        [Min(0f)] public float attackDamage = 10f;
        [Tooltip("Seconds after the attack starts when the hit lands.")]
        [Min(0f)] public float attackHitDelay = 0.4f;

        [Header("Ranged")]
        public GameObject projectilePrefab;
        [Min(0.1f)] public float projectileSpeed = 9f;
        [Min(0f)] public float projectileDamage = 12f;
        [Tooltip("Backs off when the player is closer than this.")]
        [Min(0f)] public float minRange = 6f;
        [Tooltip("Moves closer when the player is further than this.")]
        [Min(0f)] public float preferredRange = 12f;
        [Tooltip("Seconds into the cast animation when the bolt leaves the hand.")]
        [Min(0f)] public float castWindup = 0.45f;
        [Tooltip("0 = aim at the player, 1 = fully predict their movement.")]
        [Range(0f, 1f)] public float aimLead = 0.5f;

        [Header("Reactions")]
        [Min(0f)] public float hitStunDuration = 0.25f;
        [Min(0f)] public float corpseLifetime = 2.5f;
    }
}
