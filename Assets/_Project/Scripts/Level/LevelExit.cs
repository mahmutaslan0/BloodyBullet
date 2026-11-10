using System;
using BloodyBullet.Core;
using BloodyBullet.Enemies;
using UnityEngine;

namespace BloodyBullet.Level
{
    /// <summary>
    /// End of a level. When the player walks into the trigger the level is complete.
    /// With <see cref="requireClear"/> the exit stays sealed until every real enemy in the scene is dead
    /// (training dummies do not count). <see cref="GameManager"/> listens to <see cref="Reached"/>.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] bool requireClear = true;
        [SerializeField] Renderer portal;
        [SerializeField] Light portalLight;
        [SerializeField, ColorUsage(false, true)] Color lockedColor = new(0.6f, 0.02f, 0.02f);
        [SerializeField, ColorUsage(false, true)] Color openColor = new(4f, 0.3f, 0.15f);
        [SerializeField] float lockedLightIntensity = 0.6f;
        [SerializeField] float openLightIntensity = 3f;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>The player entered an open exit.</summary>
        public static event Action<LevelExit> Reached;
        /// <summary>The player touched a sealed exit; the argument is the number of enemies left.</summary>
        public static event Action<int> Blocked;
        /// <summary>A sealed exit just opened because the last enemy died.</summary>
        public static event Action<LevelExit> Opened;

        public bool IsOpen { get; private set; }
        public int RemainingEnemies { get; private set; }

        MaterialPropertyBlock block;
        float nextCheck;
        bool initialized, reached;

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            block = new MaterialPropertyBlock();
            Refresh(raiseOpened: false);
        }

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + 0.25f;
            Refresh(raiseOpened: true);
        }

        void Refresh(bool raiseOpened)
        {
            RemainingEnemies = requireClear ? CountAliveEnemies() : 0;
            bool open = RemainingEnemies == 0;
            if (initialized && open == IsOpen) return;

            bool justOpened = initialized && open && !IsOpen;
            initialized = true;
            IsOpen = open;
            ApplyVisuals();
            if (justOpened && raiseOpened) Opened?.Invoke(this);
        }

        void ApplyVisuals()
        {
            if (portal != null)
            {
                portal.GetPropertyBlock(block);
                block.SetColor(BaseColorId, IsOpen ? openColor : lockedColor);
                portal.SetPropertyBlock(block);
            }
            if (portalLight != null) portalLight.intensity = IsOpen ? openLightIntensity : lockedLightIntensity;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;
            Refresh(raiseOpened: true);
            if (!IsOpen) Blocked?.Invoke(RemainingEnemies);
        }

        // Stay also covers the case where the player waits in the doorway until the last enemy dies.
        void OnTriggerStay(Collider other)
        {
            if (reached || !IsOpen || !IsPlayer(other)) return;
            reached = true;
            Reached?.Invoke(this);
        }

        static bool IsPlayer(Collider other) => other.GetComponentInParent<BloodResource>() != null;

        static int CountAliveEnemies()
        {
            int alive = 0;
            foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                if (!e.IsDead && !e.TryGetComponent(out TrainingDummy _)) alive++;
            return alive;
        }
    }
}
