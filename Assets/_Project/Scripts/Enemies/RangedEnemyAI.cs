using UnityEngine;
using UnityEngine.AI;

// Kültist: mesafesini korur, oyuncu yaklaşınca geri çekilir, yavaş (kaçılabilir ve vurulabilir) kan mermileri atar.
public class RangedEnemyAI : EnemyBrain {
    [SerializeField] Transform castPoint;
    float nextCastTime;
    bool fired;

    protected override void Tick(float dist) {
        if (state == State.Attack) {
            FacePlayer();
            if (!fired && stateTimer >= data.castWindup) { fired = true; Fire(); }
            if (stateTimer >= data.castWindup + 0.35f) Enter(State.Chase);
        }
        else if (!CanSeePlayer() || dist > data.preferredRange) agent.SetDestination(player.transform.position); // yaklaş
        else if (dist < data.minRange) Retreat();
        else { // ideal mesafede: dur, dön, büyü at
            agent.ResetPath();
            FacePlayer();
            if (Time.time >= nextCastTime) Enter(State.Attack);
        }
    }

    protected override void OnEnter(State next) {
        if (next != State.Attack) return;
        fired = false;
        nextCastTime = Time.time + data.attackCooldown;
        animator.SetTrigger("Attack");
    }

    void Retreat() {
        Vector3 away = Vector3.ProjectOnPlane(transform.position - player.transform.position, Vector3.up);
        if (NavMesh.SamplePosition(transform.position + away.normalized * 4f, out NavMeshHit hit, 2f, NavMesh.AllAreas)) agent.SetDestination(hit.position);
    }

    protected virtual void Fire() => Launch(0f);

    // Oyuncunun gideceği yere (hareketini tahmin ederek) yaw derece sapmış bir mermi atar.
    protected void Launch(float yaw) {
        Vector3 aim = PlayerAimPoint();
        if (player.TryGetComponent(out CharacterController cc))
            aim += cc.velocity * (Vector3.Distance(castPoint.position, aim) / data.projectileSpeed * data.aimLead);
        var rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.LookRotation(aim - castPoint.position);
        Instantiate(data.projectilePrefab, castPoint.position, rot).GetComponent<Projectile>().Launch(data.projectileSpeed, data.projectileDamage, gameObject);
    }
}
