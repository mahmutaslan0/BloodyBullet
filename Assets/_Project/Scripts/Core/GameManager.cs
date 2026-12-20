using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BloodyBullet.Core
{
    /// <summary>Ends the level: shows the end screen when the player dies or reaches the exit.</summary>
    public class GameManager : Menu
    {
        [SerializeField] BloodResource playerBlood;
        [SerializeField] Text title, stats;
        [SerializeField] GameObject nextButton;

        float startTime;
        int kills;

        void Awake()
        {
            startTime = Time.time;
            playerBlood.Depleted += () => End("Kanın Tükendi", false);
        }

        // Static events outlive the scene, so subscriptions must be removed on unload.
        void OnEnable()
        {
            LevelExit.Reached += OnExitReached;
            EnemyHealth.AnyDied += OnEnemyDied;
        }

        void OnDisable()
        {
            LevelExit.Reached -= OnExitReached;
            EnemyHealth.AnyDied -= OnEnemyDied;
        }

        void OnEnemyDied(EnemyHealth enemy) => kills++;

        void OnExitReached(LevelExit exit)
        {
            bool last = SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1;
            End(last ? "Kurtuldun" : "Bölüm Tamamlandı", !last);
        }

        void End(string text, bool hasNext)
        {
            if (panel.activeSelf) return;
            int time = (int)(Time.time - startTime);
            title.text = text;
            stats.text = $"Süre {time / 60}:{time % 60:00}     Öldürülen {kills}";
            nextButton.SetActive(hasNext);
            Show(true);
        }
    }
}
