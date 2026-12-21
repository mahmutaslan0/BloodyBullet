using UnityEngine;

// Ghoul: oyuncuya koşar, menzile girince vurur.
public class MeleeEnemyAI : EnemyBrain {
    float nextAttackTime;
    bool hitApplied;

    protected override void Tick(float dist) {
        if (state == State.Chase) {
            agent.SetDestination(player.transform.position);
            if (dist <= data.attackRange && Time.time >= nextAttackTime) Enter(State.Attack);
            return;
        }
        FacePlayer(); // Attack: vuruş animasyonun ortasında bir kez uygulanır
        if (!hitApplied && stateTimer >= data.attackHitDelay) {
            hitApplied = true;
            if (dist <= data.attackRange + 0.5f) player.TakeDamage(data.attackDamage, player.transform.position, -transform.forward);
        }
        if (stateTimer >= data.attackCooldown * 0.6f) Enter(State.Chase);
    }

    protected override void OnEnter(State next) {
        if (next != State.Attack) return;
        hitApplied = false;
        nextAttackTime = Time.time + data.attackCooldown;
        animator.SetTrigger("Attack");
    }
}
