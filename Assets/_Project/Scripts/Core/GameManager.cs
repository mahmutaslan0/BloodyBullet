using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.Player;
using BloodyBullet.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BloodyBullet.Core
{
    /// <summary>
    /// Level flow: player death and restart, level completion and moving on to the next scene.
    /// Scenes load in Build Settings order (BloodyBullet > Sync Build Settings).
    /// Temporary IMGUI screens for the greybox phase.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        enum State { Playing, Dead, Complete }

        [SerializeField] BloodResource playerBlood;

        State state;
        float startTime, completeTime;
        int kills;
        GUIStyle titleStyle;

        bool HasNextLevel => SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;

        void Awake()
        {
            Time.timeScale = 1f; // a restart during hitstop must not stay slowed down
            if (playerBlood == null) playerBlood = FindAnyObjectByType<BloodResource>();
            if (playerBlood != null) playerBlood.Depleted += OnPlayerDied;
            startTime = Time.time;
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

        void OnEnemyDied(EnemyHealth enemy)
        {
            if (state == State.Playing && !enemy.TryGetComponent(out TrainingDummy _)) kills++;
        }

        void OnPlayerDied()
        {
            if (state != State.Playing) return;
            state = State.Dead;
            DisablePlayerInput();
        }

        void OnExitReached(LevelExit exit)
        {
            if (state != State.Playing) return;
            state = State.Complete;
            completeTime = Time.time - startTime;
            DisablePlayerInput();
        }

        void DisablePlayerInput()
        {
            if (playerBlood == null) return;
            var p = playerBlood.gameObject;
            if (p.TryGetComponent(out FPSController move)) move.InputEnabled = false;
            if (p.TryGetComponent(out ExecuteAbility exec)) exec.InputEnabled = false;
            if (p.TryGetComponent(out WeaponInventory weapons)) weapons.enabled = false;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || state == State.Playing) return;

            if (kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // scene must be in Build Settings
            else if (state == State.Complete && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                SceneManager.LoadScene(HasNextLevel ? SceneManager.GetActiveScene().buildIndex + 1 : 0);
        }

        void OnGUI()
        {
            if (state == State.Playing) return;
            titleStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 42, richText = true, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.8f, 0.05f, 0.05f) }
            };

            string text;
            if (state == State.Dead)
            {
                text = "KANIN TÜKENDİ\n<size=22>Yeniden başlamak için R</size>";
            }
            else
            {
                int min = (int)(completeTime / 60f), sec = (int)(completeTime % 60f);
                string next = HasNextLevel ? "Sonraki bölüm için Enter" : "Oyun bitti, kazandın! Baştan başlamak için Enter";
                text = $"BÖLÜM TAMAMLANDI\n<size=24><color=#d9c8c8>Süre {min}:{sec:00}    Öldürülen {kills}</color></size>" +
                       $"\n<size=22>{next}    Tekrar oynamak için R</size>";
            }

            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text, titleStyle);
        }
    }
}
