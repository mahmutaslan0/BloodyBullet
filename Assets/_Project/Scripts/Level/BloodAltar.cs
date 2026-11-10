using System;
using BloodyBullet.Core;
using BloodyBullet.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Level
{
    /// <summary>
    /// Single-use blood refill point. Look at it from close range and press Interact (E).
    /// Execution has priority: while an executable enemy is targeted, E executes instead.
    /// The altar cannot be used while blood is already full, so it is never wasted.
    /// </summary>
    public class BloodAltar : MonoBehaviour
    {
        [SerializeField] float bloodAmount = 60f;
        [SerializeField] float useRange = 2.4f;
        [SerializeField, Range(0f, 180f)] float maxAngle = 45f;

        [Header("Visuals (faded out after use)")]
        [SerializeField] Transform bowl;
        [SerializeField] Light glowLight;
        [SerializeField] float fadeDuration = 0.6f;

        /// <summary>The altar the player is currently looking at, for the HUD prompt.</summary>
        public static BloodAltar Focused { get; private set; }
        /// <summary>Raised when any altar is used (audio, feedback).</summary>
        public static event Action<BloodAltar> AnyUsed;

        public bool Used { get; private set; }
        public float BloodAmount => bloodAmount;
        public bool PlayerIsFull => blood != null && blood.Normalized >= 0.999f;

        BloodResource blood;
        ExecuteAbility execute;
        Transform view;
        InputAction interactAction;
        Vector3 bowlScale;
        float lightIntensity, fadeT;

        void Awake()
        {
            interactAction = InputSystem.actions.FindAction("Player/Interact", true);
            if (bowl != null) bowlScale = bowl.localScale;
            if (glowLight != null) lightIntensity = glowLight.intensity;
        }

        void Start()
        {
            blood = FindAnyObjectByType<BloodResource>();
            execute = FindAnyObjectByType<ExecuteAbility>();
            if (Camera.main != null) view = Camera.main.transform;
        }

        void OnDisable()
        {
            if (Focused == this) Focused = null;
        }

        void Update()
        {
            if (Used) { Fade(); return; }

            bool focused = CanInteract();
            if (focused) Focused = this;
            else if (Focused == this) Focused = null;

            bool executing = execute != null && execute.CurrentTarget != null;
            if (focused && !executing && !PlayerIsFull && interactAction.WasPressedThisFrame()) Use();
        }

        bool CanInteract()
        {
            if (blood == null || view == null || blood.Pool.IsDepleted) return false;
            if (execute != null && !execute.InputEnabled) return false; // dead or level complete

            Vector3 to = transform.position - view.position;
            to.y = 0f;
            if (to.sqrMagnitude > useRange * useRange) return false;
            Vector3 fwd = view.forward;
            fwd.y = 0f;
            return to.sqrMagnitude < 0.01f || Vector3.Angle(fwd, to) <= maxAngle;
        }

        void Use()
        {
            Used = true;
            if (Focused == this) Focused = null;
            blood.Gain(bloodAmount);
            AnyUsed?.Invoke(this);
        }

        void Fade()
        {
            if (fadeT >= 1f) return;
            fadeT = Mathf.Min(1f, fadeT + Time.deltaTime / Mathf.Max(0.01f, fadeDuration));
            float k = 1f - fadeT;
            if (bowl != null)
            {
                bowl.localScale = new Vector3(bowlScale.x, bowlScale.y * k, bowlScale.z);
                if (fadeT >= 1f) bowl.gameObject.SetActive(false);
            }
            if (glowLight != null) glowLight.intensity = lightIntensity * k;
        }
    }
}
