using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>Ghoul: runs at the player and swings when in range.</summary>
    public class MeleeEnemyAI : EnemyBrain
    {
        float nextAttackTime;
        bool hitApplied;

        protected override void Tick(float dist)
        {
            switch (state)
            {
                case State.Chase:
                    agent.SetDestination(player.transform.position);
                    if (dist <= data.attackRange && Time.time >= nextAttackTime) Enter(State.Attack);
                    break;

                case State.Attack:
                    FacePlayer();
                    if (!hitApplied && stateTimer >= data.attackHitDelay)
                    {
                        hitApplied = true;
                        if (dist <= data.attackRange + 0.5f)
                            player.TakeDamage(data.attackDamage, player.transform.position, -transform.forward);
                    }
                    if (stateTimer >= data.attackCooldown * 0.6f) Enter(State.Chase);
                    break;
            }
        }

        protected override void OnEnter(State next)
        {
            if (next != State.Attack) return;
            hitApplied = false;
            nextAttackTime = Time.time + data.attackCooldown;
            if (animator != null) animator.SetTrigger(AttackId);
        }
    }
}
