using BloodyBullet.Player;
using BloodyBullet.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BloodyBullet.Core
{
    /// <summary>
    /// Handles player death and restart. Temporary IMGUI death screen for the greybox phase.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] BloodResource playerBlood;

        bool isDead;

        void Awake()
        {
            Time.timeScale = 1f; // a restart during hitstop must not stay slowed down
            if (playerBlood == null) playerBlood = FindAnyObjectByType<BloodResource>();
            if (playerBlood != null) playerBlood.Depleted += OnPlayerDied;
        }

        void OnPlayerDied()
        {
            isDead = true;
            var p = playerBlood.gameObject;
            if (p.TryGetComponent(out FPSController move)) move.InputEnabled = false;
            if (p.TryGetComponent(out ExecuteAbility exec)) exec.InputEnabled = false;
            foreach (var gun in p.GetComponentsInChildren<BloodGun>()) gun.InputEnabled = false;
        }

        void Update()
        {
            if (isDead && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // scene must be in Build Settings
        }

        void OnGUI()
        {
            if (!isDead) return;
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 42, richText = true, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.8f, 0.05f, 0.05f) }
            };
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "KANIN TÜKENDİ\n<size=22>Yeniden başlamak için R</size>", style);
        }
    }
}
