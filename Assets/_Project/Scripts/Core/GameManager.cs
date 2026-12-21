using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölüm sonu: oyuncu ölünce ya da açık çıkışa girince bitiş ekranını süre ve öldürme sayısıyla gösterir.
public class GameManager : Menu {
    [SerializeField] BloodResource playerBlood;
    [SerializeField] Text title, stats;
    [SerializeField] GameObject nextButton;
    float startTime;
    int kills;

    void Awake() {
        startTime = Time.time;
        playerBlood.Depleted += () => End("Kanın Tükendi", false);
    }

    // Statik olaylar sahneden uzun yaşar, bu yüzden sahne kapanırken aboneliği bırakırız.
    void OnEnable() { LevelExit.Reached += OnExitReached; EnemyHealth.AnyDied += OnEnemyDied; }
    void OnDisable() { LevelExit.Reached -= OnExitReached; EnemyHealth.AnyDied -= OnEnemyDied; }

    void OnEnemyDied(EnemyHealth enemy) => kills++;

    void OnExitReached() {
        bool last = SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1;
        End(last ? "Kurtuldun" : "Bölüm Tamamlandı", !last);
    }

    void End(string text, bool hasNext) {
        if (panel.activeSelf) return;
        int time = (int)(Time.time - startTime);
        title.text = text;
        stats.text = $"Süre {time / 60}:{time % 60:00}     Öldürülen {kills}";
        nextButton.SetActive(hasNext);
        Show(true);
    }
}
