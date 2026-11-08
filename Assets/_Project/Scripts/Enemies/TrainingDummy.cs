using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>
    /// Greybox stand-in for real enemies. Flashes on hit, tints when executable, hides on death.
    /// The real versions of these effects will be the HitFlash, ExecuteGlow and Dissolve shaders.
    /// </summary>
    [RequireComponent(typeof(EnemyHealth))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] Color baseColor = new(0.45f, 0.45f, 0.45f);
        [SerializeField] Color flashColor = Color.white;
        [SerializeField] Color executableColor = new(0.8f, 0.05f, 0.05f);
        [SerializeField] float flashDuration = 0.08f;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        EnemyHealth health;
        Renderer rend;
        MaterialPropertyBlock block;
        float flashUntil;

        void Awake()
        {
            health = GetComponent<EnemyHealth>();
            rend = GetComponentInChildren<Renderer>();
            block = new MaterialPropertyBlock();
            health.Damaged += (_, _, _) => flashUntil = Time.time + flashDuration;
            health.Died += () => gameObject.SetActive(false);
        }

        void Update()
        {
            if (rend == null) return;
            Color c = health.IsExecutable ? executableColor : baseColor;
            if (Time.time < flashUntil) c = flashColor;
            block.SetColor(BaseColorId, c);
            rend.SetPropertyBlock(block);
        }
    }
}
