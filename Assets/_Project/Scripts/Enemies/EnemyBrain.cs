using UnityEngine;
using UnityEngine.AI;

// Düşmanların ortak durum makinesi: oyuncuyu görene kadar bekle, vurulunca sendele, öl.
// Alt sınıflar sadece Kovala (Chase) ve Saldır (Attack) durumlarında ne yapılacağını yazar.
[RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
public abstract class EnemyBrain : MonoBehaviour {
    public enum State { Idle, Chase, Attack, Stunned, Dead }

    [SerializeField] protected EnemyData data;
    [SerializeField] protected Animator animator;
    [SerializeField] protected Transform eye;
    protected NavMeshAgent agent;
    protected EnemyHealth health;
    protected BloodResource player;
    protected State state;
    protected float stateTimer;
    float nextAttackTime;
    bool attackDone;

    protected virtual bool Staggers => true; // ağır düşmanlar bunu false yapar, vurulunca durmaz

    protected virtual void Awake() {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        agent.speed = data.moveSpeed;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    protected virtual void Start() => player = FindAnyObjectByType<BloodResource>();

    void Update() {
        if (state == State.Dead) return;
        if (player == null || player.IsEmpty) Enter(State.Idle); // oyuncu öldü
        else Think();
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    void Think() {
        stateTimer += Time.deltaTime;
        float dist = Vector3.Distance(transform.position, player.transform.position);
        if (state == State.Idle) { if (dist <= data.detectRange && CanSeePlayer()) Enter(State.Chase); }
        else if (state == State.Stunned) { if (stateTimer >= data.hitStunDuration) Enter(State.Chase); }
        else if (state == State.Chase) Chase(dist);
        else { // Attack: oyuncuya dön, vuruş anında saldırıyı bir kez uygula, bitince kovalamaya dön
            FacePlayer();
            if (!attackDone && stateTimer >= HitTime) { attackDone = true; PerformAttack(dist); }
            if (stateTimer >= AttackEnd) Enter(State.Chase);
        }
    }

    // Alt sınıfların cevapladığı sorular:
    protected abstract void Chase(float dist);         // kovalarken nasıl hareket eder, ne zaman saldırır
    protected abstract float HitTime { get; }           // saldırı başladıktan kaç saniye sonra vurur
    protected abstract float AttackEnd { get; }         // saldırı kaç saniye sürer
    protected abstract void PerformAttack(float dist);  // vuruş anında ne olur
    protected virtual void OnEnter(State next) { }
    protected bool AttackReady => Time.time >= nextAttackTime;

    protected void Enter(State next, bool force = false) {
        if (state == next && !force) return;
        state = next;
        stateTimer = 0f;
        if (!agent.isOnNavMesh) return;
        agent.isStopped = next != State.Chase; // sadece kovalarken yürür
        if (agent.isStopped) agent.velocity = Vector3.zero;
        if (next == State.Attack) {
            attackDone = false;
            nextAttackTime = Time.time + data.attackCooldown;
            animator.SetTrigger("Attack");
        }
        OnEnter(next);
    }

    protected bool CanSeePlayer() => // arada duvar yoksa ya da ilk çarpılan şey oyuncuysa görür
        !Physics.Linecast(eye.position, PlayerAimPoint(), out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore)
        || hit.collider.GetComponentInParent<BloodResource>() == player;

    protected Vector3 PlayerAimPoint() => player.transform.position + Vector3.up * 0.6f;

    protected void FacePlayer() {
        Vector3 dir = Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up);
        if (dir.sqrMagnitude >= 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
    }

    void OnDamaged() {
        if (health.IsDead) return;
        if (Staggers) animator.SetTrigger("Hit");
        if (state != State.Attack) Enter(Staggers ? State.Stunned : State.Chase, Staggers);
    }

    void OnDied() {
        state = State.Dead;
        agent.enabled = false;
        foreach (var col in GetComponentsInChildren<Collider>()) col.enabled = false;
        animator.SetBool("Dead", true);
        Destroy(gameObject, data.corpseLifetime);
    }
}
