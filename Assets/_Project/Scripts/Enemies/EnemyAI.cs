using BloodyBullet.Core;
using UnityEngine;
using UnityEngine.AI;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Melee enemy brain (Ghoul): Idle until it sees the player, then Chase and Attack.
    /// Getting shot alerts it immediately and briefly staggers it.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
    public class EnemyAI : MonoBehaviour
    {
        public enum State { Idle, Chase, Attack, Stunned, Dead }

        [SerializeField] EnemyData data;
        [SerializeField] Animator animator;
        [SerializeField] Transform eye;
        [SerializeField] LayerMask sightBlockers = ~0;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int AttackId = Animator.StringToHash("Attack");
        static readonly int HitId = Animator.StringToHash("Hit");
        static readonly int DeadId = Animator.StringToHash("Dead");

        NavMeshAgent agent;
        EnemyHealth health;
        BloodResource player;
        State state;
        float stateTimer, nextAttackTime;
        bool hitApplied;

        public State CurrentState => state;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            health = GetComponent<EnemyHealth>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (eye == null) eye = transform;
            agent.speed = data != null ? data.moveSpeed : agent.speed;

            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        void Start() => player = FindAnyObjectByType<BloodResource>();

        void Update()
        {
            if (state == State.Dead || data == null) return;
            if (player == null || player.Pool.IsDepleted) { Enter(State.Idle); UpdateAnimator(); return; }

            stateTimer += Time.deltaTime;
            float dist = Vector3.Distance(transform.position, player.transform.position);

            switch (state)
            {
                case State.Idle:
                    if (dist <= data.detectRange && CanSeePlayer()) Enter(State.Chase);
                    break;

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

                case State.Stunned:
                    if (stateTimer >= data.hitStunDuration) Enter(State.Chase);
                    break;
            }

            UpdateAnimator();
        }

        void Enter(State next)
        {
            if (state == next) return;
            state = next;
            stateTimer = 0f;
            agent.isStopped = next != State.Chase;
            if (agent.isStopped) agent.velocity = Vector3.zero;

            if (next == State.Attack)
            {
                hitApplied = false;
                nextAttackTime = Time.time + data.attackCooldown;
                if (animator != null) animator.SetTrigger(AttackId);
            }
        }

        bool CanSeePlayer()
        {
            Vector3 from = eye.position;
            Vector3 to = player.transform.position + Vector3.up * 0.6f;
            if (!Physics.Linecast(from, to, out RaycastHit hit, sightBlockers, QueryTriggerInteraction.Ignore))
                return true;
            return hit.collider.GetComponentInParent<BloodResource>() == player;
        }

        void FacePlayer()
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }

        void UpdateAnimator()
        {
            if (animator != null) animator.SetFloat(SpeedId, agent.velocity.magnitude);
        }

        void OnDamaged(float amount, Vector3 point, Vector3 normal)
        {
            if (health.IsDead) return;
            if (animator != null) animator.SetTrigger(HitId);
            if (state != State.Attack) { state = State.Idle; Enter(State.Stunned); }
        }

        void OnDied()
        {
            state = State.Dead;
            agent.isStopped = true;
            agent.enabled = false;
            foreach (var col in GetComponentsInChildren<Collider>()) col.enabled = false;
            if (animator != null) animator.SetBool(DeadId, true);
            Destroy(gameObject, data != null ? data.corpseLifetime : 2.5f);
        }
    }
}
