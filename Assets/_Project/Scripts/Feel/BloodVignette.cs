using System;
using BloodyBullet.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BloodyBullet.Feel
{
    /// <summary>
    /// Screen-edge blood feedback. Low blood darkens the edges with a heartbeat pulse,
    /// and taking damage flashes them.
    ///
    /// Drives the URP Vignette override now, and publishes global shader values
    /// (_BloodLow, _BloodPulse, _DamageFlash) for the SG_BloodVignette full-screen graph.
    /// </summary>
    public class BloodVignette : MonoBehaviour
    {
        [SerializeField] Volume volume;
        [SerializeField] BloodResource blood;

        [Header("Vignette")]
        [SerializeField] Color color = new(0.35f, 0f, 0.02f);
        [SerializeField, Range(0f, 1f)] float baseIntensity = 0.25f;
        [SerializeField, Range(0f, 1f)] float lowBloodIntensity = 0.55f;
        [Tooltip("Below this fraction of blood the low-blood effect starts.")]
        [SerializeField, Range(0f, 1f)] float lowThreshold = 0.35f;

        [Header("Heartbeat")]
        [SerializeField] float calmBeatsPerSecond = 1f;
        [SerializeField] float panicBeatsPerSecond = 2.2f;

        [Header("Damage flash")]
        [SerializeField, Range(0f, 1f)] float damageFlashIntensity = 0.25f;
        [SerializeField] float damageFlashDecay = 3f;

        static readonly int BloodLowId = Shader.PropertyToID("_BloodLow");
        static readonly int BloodPulseId = Shader.PropertyToID("_BloodPulse");
        static readonly int DamageFlashId = Shader.PropertyToID("_DamageFlash");

        /// <summary>Raised on each heartbeat while blood is low (sync the heartbeat sound to it).</summary>
        public event Action Beat;

        /// <summary>0 = enough blood, 1 = almost empty.</summary>
        public float LowBlood { get; private set; }

        Vignette vignette;
        float flash, phase;

        void Start()
        {
            if (volume != null && volume.profile.TryGet(out vignette)) // .profile clones, so the asset is untouched
                vignette.color.Override(color);
            if (blood != null) blood.Damaged += _ => flash = 1f;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            LowBlood = blood == null ? 0f : 1f - Mathf.Clamp01(blood.Normalized / lowThreshold);

            phase += dt * Mathf.Lerp(calmBeatsPerSecond, panicBeatsPerSecond, LowBlood);
            if (phase >= 1f)
            {
                phase -= 1f;
                if (LowBlood > 0f && !blood.Pool.IsDepleted) Beat?.Invoke();
            }
            float pulse = LowBlood > 0f ? Mathf.Exp(-phase * 6f) : 0f; // sharp thump, slow release

            flash = Mathf.MoveTowards(flash, 0f, damageFlashDecay * dt);

            if (vignette != null)
            {
                float intensity = baseIntensity
                                  + (lowBloodIntensity - baseIntensity) * LowBlood * (0.75f + 0.25f * pulse)
                                  + damageFlashIntensity * flash;
                vignette.intensity.Override(Mathf.Clamp01(intensity));
            }

            Shader.SetGlobalFloat(BloodLowId, LowBlood);
            Shader.SetGlobalFloat(BloodPulseId, pulse);
            Shader.SetGlobalFloat(DamageFlashId, flash);
        }
    }
}
