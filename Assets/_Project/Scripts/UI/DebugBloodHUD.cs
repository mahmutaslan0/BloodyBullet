using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.Player;
using BloodyBullet.Weapons;
using UnityEngine;

namespace BloodyBullet.UI
{
    /// <summary>
    /// Temporary IMGUI HUD for the greybox phase: blood bar and crosshair.
    /// Will be replaced by the real HUD (UGUI) later.
    /// </summary>
    public class DebugBloodHUD : MonoBehaviour
    {
        [SerializeField] BloodResource blood;
        [SerializeField] ExecuteAbility execute;
        [SerializeField] float hitMarkerDuration = 0.12f;

        [SerializeField] float messageDuration = 2.5f;

        Texture2D pixel;
        GUIStyle promptStyle, messageStyle;
        float hitMarkerUntil;
        string message;
        float messageUntil;

        void Awake()
        {
            if (blood == null) blood = FindAnyObjectByType<BloodResource>();
            if (execute == null) execute = FindAnyObjectByType<ExecuteAbility>();
            pixel = Texture2D.whiteTexture;
        }

        void OnEnable()
        {
            Weapon.Fired += OnFired;
            LevelExit.Blocked += OnExitBlocked;
            LevelExit.Opened += OnExitOpened;
            BloodAltar.AnyUsed += OnAltarUsed;
            PlayerTrigger.Message += ShowMessage;
        }

        void OnDisable()
        {
            Weapon.Fired -= OnFired;
            LevelExit.Blocked -= OnExitBlocked;
            LevelExit.Opened -= OnExitOpened;
            BloodAltar.AnyUsed -= OnAltarUsed;
            PlayerTrigger.Message -= ShowMessage;
        }

        void OnExitBlocked(int remaining) => ShowMessage($"Çıkış mühürlü. Önce {remaining} düşmanı öldür.");
        void OnExitOpened(LevelExit exit) => ShowMessage("Çıkış açıldı.");
        void OnAltarUsed(BloodAltar altar) => ShowMessage($"+{altar.BloodAmount:0} KAN");

        void ShowMessage(string text)
        {
            message = text;
            messageUntil = Time.unscaledTime + messageDuration;
        }

        void OnFired(WeaponData weapon, bool hitEnemy)
        {
            if (hitEnemy)
                hitMarkerUntil = Time.unscaledTime + hitMarkerDuration;
        }

        void OnGUI()
        {
            if (blood == null) return;

            const float w = 300f, h = 22f;
            var back = new Rect(20f, Screen.height - h - 20f, w, h);
            DrawRect(back, new Color(0f, 0f, 0f, 0.6f));
            DrawRect(new Rect(back.x + 2f, back.y + 2f, (w - 4f) * blood.Normalized, h - 4f), new Color(0.7f, 0.02f, 0.05f));
            GUI.Label(new Rect(back.x + 8f, back.y + 2f, w, h), $"KAN {blood.Current:0}");

            if (BossAI.Active != null)
            {
                var bar = new Rect(Screen.width * 0.25f, 30f, Screen.width * 0.5f, 18f);
                DrawRect(bar, new Color(0f, 0f, 0f, 0.6f));
                DrawRect(new Rect(bar.x, bar.y, bar.width * BossAI.Active.Health, bar.height), new Color(0.6f, 0f, 0.1f));
                GUI.Label(new Rect(bar.x, bar.yMax, bar.width, h), "BAŞ KÜLTİST");
            }

            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            DrawRect(new Rect(cx - 1f, cy - 8f, 2f, 16f), Color.white);
            DrawRect(new Rect(cx - 8f, cy - 1f, 16f, 2f), Color.white);

            if (Time.unscaledTime < hitMarkerUntil)
            {
                var matrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(45f, new Vector2(cx, cy));
                var red = new Color(1f, 0.2f, 0.15f);
                DrawRect(new Rect(cx - 1.5f, cy - 16f, 3f, 8f), red);
                DrawRect(new Rect(cx - 1.5f, cy + 8f, 3f, 8f), red);
                DrawRect(new Rect(cx - 16f, cy - 1.5f, 8f, 3f), red);
                DrawRect(new Rect(cx + 8f, cy - 1.5f, 8f, 3f), red);
                GUI.matrix = matrix;
            }

            promptStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.15f, 0.15f) }
            };
            var promptRect = new Rect(0f, cy + 30f, Screen.width, 40f);
            if (execute != null && execute.CurrentTarget != null)
                GUI.Label(promptRect, "[E] İNFAZ ET", promptStyle);
            else if (BloodAltar.Focused != null)
                GUI.Label(promptRect, BloodAltar.Focused.PlayerIsFull ? "KANIN ZATEN DOLU" : "[E] KAN SUNAĞI", promptStyle);

            if (message != null && Time.unscaledTime < messageUntil)
            {
                messageStyle ??= new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.95f, 0.85f, 0.85f) }
                };
                GUI.Label(new Rect(0f, Screen.height * 0.22f, Screen.width, 40f), message, messageStyle);
            }
        }

        void DrawRect(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, pixel);
            GUI.color = old;
        }
    }
}
