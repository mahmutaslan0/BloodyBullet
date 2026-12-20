using BloodyBullet.Core;
using UnityEngine;
using UnityEngine.AI;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Shared enemy state machine: Idle until the player is seen, hit stagger, death.
    /// Subclasses only decide what Chase and Attack mean (melee Ghoul, ranged Cultist).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
    public abstract class EnemyBrain : MonoBehaviour
    {
        public enum State { Idle, Chase, Attack, Stunned, Dead }

        [SerializeField] protected EnemyData data;
        [SerializeField] protected Animator animator;
        [SerializeField] protected Transform eye;
        [SerializeField] protected LayerMask sightBlockers = ~0;

        protected static readonly int SpeedId = Animator.StringToHash("Speed");
        protected static readonly int AttackId = Animator.StringToHash("Attack");
        static readonly int HitId = Animator.StringToHash("Hit");
        static readonly int DeadId = Animator.StringToHash("Dead");

        protected NavMeshAgent agent;
        protected EnemyHealth health;
        protected BloodResource player;
        protected State state;
        protected float stateTimer;

        public State CurrentState => state;

        /// <summary>Heavy enemies override this and keep coming when shot.</summary>
        protected virtual bool Staggers => true;

        protected virtual void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            health = GetComponent<EnemyHealth>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (eye == null) eye = transform;
            if (data != null) agent.speed = data.moveSpeed;

            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        protected virtual void Start() => player = FindAnyObjectByType<BloodResource>();

        void Update()
        {
            if (state == State.Dead || data == null) return;
            if (player == null || player.Pool.IsDepleted)
            {
                Enter(State.Idle);
                UpdateAnimator();
                return;
            }

            stateTimer += Time.deltaTime;
            float dist = Vector3.Distance(transform.position, player.transform.position);

            switch (state)
            {
                case State.Idle:
                    if (dist <= data.detectRange && CanSeePlayer()) Enter(State.Chase);
                    break;
                case State.Stunned:
                    if (stateTimer >= data.hitStunDuration) Enter(State.Chase);
                    break;
                default:
                    Tick(dist);
                    break;
            }

            UpdateAnimator();
        }

        /// <summary>Per-frame logic for the Chase and Attack states.</summary>
        protected abstract void Tick(float distanceToPlayer);

        protected virtual void OnEnter(State next) { }

        protected void Enter(State next, bool force = false)
        {
            if (state == next && !force) return;
            state = next;
            stateTimer = 0f;
            if (!agent.isOnNavMesh) return;
            agent.isStopped = next != State.Chase;
            if (agent.isStopped) agent.velocity = Vector3.zero;
            OnEnter(next);
        }

        protected bool CanSeePlayer()
        {
            Vector3 to = PlayerAimPoint();
            if (!Physics.Linecast(eye.position, to, out RaycastHit hit, sightBlockers, QueryTriggerInteraction.Ignore))
                return true;
            return hit.collider.GetComponentInParent<BloodResource>() == player;
        }

        protected Vector3 PlayerAimPoint() => player.transform.position + Vector3.up * 0.6f;

        protected void FacePlayer()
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
            if (Staggers && animator != null) animator.SetTrigger(HitId);
            if (state != State.Attack) Enter(Staggers ? State.Stunned : State.Chase, force: Staggers);
        }

        void OnDied()
        {
            state = State.Dead;
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.enabled = false;
            foreach (var col in GetComponentsInChildren<Collider>()) col.enabled = false;
            if (animator != null) animator.SetBool(DeadId, true);
            Destroy(gameObject, data != null ? data.corpseLifetime : 2.5f);
        }
    }
}
