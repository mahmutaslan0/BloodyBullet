using UnityEngine;

// Ghoul: oyuncuya koşar, menzile girince vurur. Vuruş animasyonun ortasında uygulanır.
public class MeleeEnemyAI : EnemyBrain {
    protected override float HitTime => data.attackHitDelay;
    protected override float AttackEnd => data.attackCooldown * 0.6f;

    protected override void Chase(float dist) {
        agent.SetDestination(player.transform.position);
        if (dist <= data.attackRange && AttackReady) Enter(State.Attack);
    }

    protected override void PerformAttack(float dist) { // oyuncu bu arada kaçtıysa ıskalar
        if (dist <= data.attackRange + 0.5f) player.TakeDamage(data.attackDamage, player.transform.position, -transform.forward);
    }
}
