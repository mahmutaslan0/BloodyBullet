using UnityEngine;

namespace BloodyBullet.Enemies
{
    [CreateAssetMenu(menuName = "BloodyBullet/Enemy Data", fileName = "ED_NewEnemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Movement")]
        [Min(0f)] public float moveSpeed = 3.5f;
        [Min(0f)] public float detectRange = 15f;

        [Header("Melee attack")]
        [Min(0f)] public float attackRange = 1.8f;
        [Min(0f)] public float attackDamage = 10f;
        [Min(0.1f)] public float attackCooldown = 1.4f;
        [Tooltip("Seconds after the attack starts when the hit lands.")]
        [Min(0f)] public float attackHitDelay = 0.4f;

        [Header("Reactions")]
        [Min(0f)] public float hitStunDuration = 0.25f;
        [Min(0f)] public float corpseLifetime = 2.5f;
    }
}
