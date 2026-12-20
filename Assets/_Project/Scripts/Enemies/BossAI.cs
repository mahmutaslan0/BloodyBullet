using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>Baş Kültist: a Cultist that throws a fan of bolts, and at half health summons Ghouls and speeds up.</summary>
    public class BossAI : RangedEnemyAI
    {
        [SerializeField] GameObject minionPrefab;
        [SerializeField] int bolts = 5, minions = 3;
        [SerializeField] float fanAngle = 60f;

        bool enraged;

        /// <summary>The boss that noticed the player, for the HUD health bar.</summary>
        public static BossAI Active { get; private set; }
        public float Health => health.Normalized;

        protected override bool Staggers => false;

        protected override void OnEnter(State next)
        {
            base.OnEnter(next);
            Active = this;
            if (enraged || health.Normalized > 0.5f) return;
            enraged = true;
            agent.speed *= 1.6f;
            for (int i = 0; i < minions; i++)
                Instantiate(minionPrefab, transform.position + Quaternion.Euler(0f, i * 360f / minions, 0f) * Vector3.forward * 2.5f, transform.rotation);
        }

        protected override void Fire()
        {
            for (int i = 0; i < bolts; i++) Launch(fanAngle * (i / (bolts - 1f) - 0.5f));
        }
    }
}
