using UnityEngine;

// Baş Kültist: yelpaze şeklinde 5 mermi atar; canı yarıya inince 3 Ghoul çağırır ve hızlanır.
public class BossAI : RangedEnemyAI {
    [SerializeField] GameObject minionPrefab;
    bool enraged;

    public static BossAI Active { get; private set; } // oyuncuyu fark eden boss, HUD'daki boss barı için
    public float Health => health.Normalized;
    protected override bool Staggers => false;

    protected override void OnEnter(State next) {
        Active = this;
        if (enraged || health.Normalized > 0.5f) return;
        enraged = true;
        agent.speed *= 1.6f;
        for (int i = 0; i < 3; i++)
            Instantiate(minionPrefab, transform.position + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 2.5f, transform.rotation);
    }

    protected override void PerformAttack(float dist) { // tek mermi yerine 60 derecelik yelpaze
        for (int i = 0; i < 5; i++) Launch(60f * (i / 4f - 0.5f));
    }
}
