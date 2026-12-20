using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Drives enemy feedback: hit flash, execute glow and death dissolve.
    ///
    /// If the material uses the SG_EnemyFX Shader Graph (it has a _FlashAmount property),
    /// the graph's properties are driven. Otherwise it falls back to URP Lit emission
    /// and a shrink-on-death, so the game stays playable before the graph exists.
    /// Property contract: see docs/ShaderGraph_EnemyFX.md
    /// </summary>
    [RequireComponent(typeof(EnemyHealth))]
    public class EnemyVisuals : MonoBehaviour
    {
        [SerializeField] float flashDuration = 0.1f;
        [SerializeField] float dissolveDelay = 0.6f;
        [SerializeField] float dissolveDuration = 1.2f;
        [SerializeField] float glowPulseSpeed = 6f;

        [Header("Fallback colors (URP Lit only)")]
        [SerializeField, ColorUsage(false, true)] Color fallbackFlash = new(4f, 3f, 3f);
        [SerializeField, ColorUsage(false, true)] Color fallbackExecute = new(2f, 0f, 0f);

        static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");
        static readonly int DissolveAmountId = Shader.PropertyToID("_DissolveAmount");
        static readonly int ExecuteGlowId = Shader.PropertyToID("_ExecuteGlow");
        static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        /// <summary>0 = solid, 1 = invisible. Uses the dissolve effect; executable enemies are always visible.</summary>
        public float Fade { get; set; }

        EnemyHealth health;
        Renderer[] renderers;
        MaterialPropertyBlock block;
        bool useGraph;
        float flash, deathTime = -1f;
        Vector3 startScale;

        void Awake()
        {
            health = GetComponent<EnemyHealth>();
            renderers = GetComponentsInChildren<Renderer>();
            block = new MaterialPropertyBlock();
            startScale = transform.localScale;
            useGraph = renderers.Length > 0 && renderers[0].sharedMaterial != null
                       && renderers[0].sharedMaterial.HasProperty(FlashAmountId);

            health.Damaged += (_, _, _) => flash = 1f;
            health.Died += () => deathTime = Time.time;
        }

        void Update()
        {
            flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime / flashDuration);
            float glow = health.IsExecutable ? 0.5f + 0.5f * Mathf.Sin(Time.time * glowPulseSpeed) : 0f;
            float dissolve = deathTime < 0f ? (health.IsExecutable ? 0f : Fade) : Mathf.Clamp01((Time.time - deathTime - dissolveDelay) / dissolveDuration);

            foreach (var r in renderers)
            {
                r.GetPropertyBlock(block);
                if (useGraph)
                {
                    block.SetFloat(FlashAmountId, flash);
                    block.SetFloat(ExecuteGlowId, glow);
                    block.SetFloat(DissolveAmountId, dissolve);
                }
                else
                {
                    block.SetColor(EmissionColorId, fallbackFlash * flash + fallbackExecute * glow);
                }
                r.SetPropertyBlock(block);
            }

            if (!useGraph && dissolve > 0f)
                transform.localScale = startScale * (1f - dissolve);
        }
    }
}
