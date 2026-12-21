using UnityEngine;

// Ölünce kan patlaması efektini ve oyuncunun toplayacağı kan kürelerini çıkarır.
[RequireComponent(typeof(EnemyHealth))]
public class EnemyDeathDrops : MonoBehaviour {
    [SerializeField] GameObject deathVfxPrefab, orbPrefab;
    [SerializeField] int orbCount = 3;
    [SerializeField] Vector3 spawnOffset = new(0f, 1f, 0f);

    void Awake() => GetComponent<EnemyHealth>().Died += () => {
        Vector3 pos = transform.position + spawnOffset;
        Destroy(Instantiate(deathVfxPrefab, pos, Quaternion.identity), 4f);
        for (int i = 0; i < orbCount; i++) Instantiate(orbPrefab, pos, Quaternion.identity);
    };
}
