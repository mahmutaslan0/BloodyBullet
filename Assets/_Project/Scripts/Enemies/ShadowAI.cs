using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>Gölge: a fast melee enemy that is half invisible until it attacks or gets hit.</summary>
    public class ShadowAI : MeleeEnemyAI
    {
        [SerializeField, Range(0f, 1f)] float fade = 0.5f;

        protected override void Start()
        {
            base.Start();
            OnEnter(state);
        }

        protected override void OnEnter(State next)
        {
            base.OnEnter(next);
            GetComponent<EnemyVisuals>().Fade = next is State.Attack or State.Stunned ? 0f : fade;
        }
    }
}
