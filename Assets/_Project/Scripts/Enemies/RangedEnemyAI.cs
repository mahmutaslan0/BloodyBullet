using BloodyBullet.Weapons;
using UnityEngine;
using UnityEngine.AI;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Cultist: keeps its distance, backs off when the player gets close,
    /// and throws slow, dodgeable (and shootable) blood bolts.
    /// </summary>
    public class RangedEnemyAI : EnemyBrain
    {
        [SerializeField] Transform castPoint;

        float nextCastTime;
        bool fired;

        protected override void Awake()
        {
            base.Awake();
            if (castPoint == null) castPoint = eye;
        }

        protected override void Tick(float dist)
        {
            switch (state)
            {
                case State.Chase:
                    bool canSee = CanSeePlayer();
                    if (!canSee || dist > data.preferredRange)
                    {
                        agent.SetDestination(player.transform.position);
                    }
                    else if (dist < data.minRange)
                    {
                        Retreat();
                    }
                    else
                    {
                        agent.ResetPath();
                        FacePlayer();
                        if (Time.time >= nextCastTime) Enter(State.Attack);
                    }
                    break;

                case State.Attack:
                    FacePlayer();
                    if (!fired && stateTimer >= data.castWindup)
                    {
                        fired = true;
                        Fire();
                    }
                    if (stateTimer >= data.castWindup + 0.35f) Enter(State.Chase);
                    break;
            }
        }

        protected override void OnEnter(State next)
        {
            if (next != State.Attack) return;
            fired = false;
            nextCastTime = Time.time + data.attackCooldown;
            if (animator != null) animator.SetTrigger(AttackId);
        }

        void Retreat()
        {
            Vector3 away = transform.position - player.transform.position;
            away.y = 0f;
            Vector3 target = transform.position + away.normalized * 4f;
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
        }

        protected virtual void Fire() => Launch(0f);

        /// <summary>Throws one bolt, turned <paramref name="yaw"/> degrees away from the player.</summary>
        protected void Launch(float yaw)
        {
            if (data.projectilePrefab == null) return;

            Vector3 aim = PlayerAimPoint();
            if (player.TryGetComponent(out CharacterController cc))
            {
                float travelTime = Vector3.Distance(castPoint.position, aim) / data.projectileSpeed;
                aim += cc.velocity * (travelTime * data.aimLead);
            }

            var rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.LookRotation(aim - castPoint.position);
            var go = Instantiate(data.projectilePrefab, castPoint.position, rot);
            if (go.TryGetComponent(out Projectile proj))
                proj.Launch(data.projectileSpeed, data.projectileDamage, gameObject);
        }
    }
}
