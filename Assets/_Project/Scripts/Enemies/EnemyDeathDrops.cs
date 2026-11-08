using UnityEngine;

namespace BloodyBullet.Enemies
{
    /// <summary>On death: spawns the blood burst VFX and the blood orbs the player collects.</summary>
    [RequireComponent(typeof(EnemyHealth))]
    public class EnemyDeathDrops : MonoBehaviour
    {
        [SerializeField] GameObject deathVfxPrefab;
        [SerializeField] GameObject orbPrefab;
        [SerializeField, Min(0)] int orbCount = 3;
        [SerializeField] Vector3 spawnOffset = new(0f, 1f, 0f);

        void Awake() => GetComponent<EnemyHealth>().Died += Spawn;

        void Spawn()
        {
            Vector3 pos = transform.position + spawnOffset;
            if (deathVfxPrefab != null) Destroy(Instantiate(deathVfxPrefab, pos, Quaternion.identity), 4f);
            if (orbPrefab == null) return;
            for (int i = 0; i < orbCount; i++) Instantiate(orbPrefab, pos, Quaternion.identity);
        }
    }
}
