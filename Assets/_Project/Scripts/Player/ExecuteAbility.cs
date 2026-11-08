using System;
using BloodyBullet.Core;
using BloodyBullet.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Player
{
    /// <summary>
    /// Executes a nearby low-health enemy in front of the player and drains its blood.
    /// Bound to the Interact action (E).
    /// </summary>
    public class ExecuteAbility : MonoBehaviour
    {
        [SerializeField] BloodResource blood;
        [SerializeField] Transform view;
        [SerializeField] float range = 2.6f;
        [SerializeField, Range(0f, 180f)] float maxAngle = 60f;
        [SerializeField] float bloodGain = 25f;

        readonly Collider[] buffer = new Collider[16];
        InputAction interactAction;

        public bool InputEnabled { get; set; } = true;
        public EnemyHealth CurrentTarget { get; private set; }

        /// <summary>Raised after a successful execution (for hitstop, shake, VFX).</summary>
        public event Action<EnemyHealth> Executed;

        void Awake()
        {
            if (blood == null) blood = GetComponent<BloodResource>();
            if (view == null && Camera.main != null) view = Camera.main.transform;
            interactAction = InputSystem.actions.FindAction("Player/Interact", true);
        }

        void Update()
        {
            CurrentTarget = InputEnabled ? FindTarget() : null;
            if (CurrentTarget != null && interactAction.WasPressedThisFrame()) Execute(CurrentTarget);
        }

        EnemyHealth FindTarget()
        {
            int count = Physics.OverlapSphereNonAlloc(view.position, range, buffer, ~0, QueryTriggerInteraction.Ignore);
            EnemyHealth best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                var enemy = buffer[i].GetComponentInParent<EnemyHealth>();
                if (enemy == null || !enemy.IsExecutable) continue;

                Vector3 to = enemy.transform.position - view.position;
                to.y = 0f;
                Vector3 fwd = view.forward;
                fwd.y = 0f;
                if (Vector3.Angle(fwd, to) > maxAngle) continue;

                float d = to.sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = enemy; }
            }
            return best;
        }

        void Execute(EnemyHealth target)
        {
            target.Execute();
            blood.Gain(bloodGain);
            Executed?.Invoke(target);
        }
    }
}
