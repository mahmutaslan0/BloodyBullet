using UnityEngine;
using UnityEngine.AI;

// Kültist: mesafesini korur, oyuncu yaklaşınca geri çekilir, yavaş (kaçılabilir ve vurulabilir) kan mermileri atar.
public class RangedEnemyAI : EnemyBrain {
    [SerializeField] Transform castPoint;
    protected override float HitTime => data.castWindup; // büyü animasyonunda merminin elden çıktığı an
    protected override float AttackEnd => data.castWindup + 0.35f;

    protected override void Chase(float dist) {
        if (!CanSeePlayer() || dist > data.preferredRange) agent.SetDestination(player.transform.position); // yaklaş
        else if (dist < data.minRange) Retreat();
        else { // ideal mesafede: dur, dön, büyü at
            agent.ResetPath();
            FacePlayer();
            if (AttackReady) Enter(State.Attack);
        }
    }

    protected override void PerformAttack(float dist) => Launch(0f);

    void Retreat() {
        Vector3 away = Vector3.ProjectOnPlane(transform.position - player.transform.position, Vector3.up);
        if (NavMesh.SamplePosition(transform.position + away.normalized * 4f, out NavMeshHit hit, 2f, NavMesh.AllAreas)) agent.SetDestination(hit.position);
    }

    // Oyuncunun gideceği yere (hareketini tahmin ederek) yaw derece sapmış bir mermi atar.
    protected void Launch(float yaw) {
        Vector3 aim = PlayerAimPoint();
        if (player.TryGetComponent(out CharacterController cc))
            aim += cc.velocity * (Vector3.Distance(castPoint.position, aim) / data.projectileSpeed * data.aimLead);
        var rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.LookRotation(aim - castPoint.position);
        Instantiate(data.projectilePrefab, castPoint.position, rot).GetComponent<Projectile>().Launch(data.projectileSpeed, data.projectileDamage, gameObject);
    }
}
