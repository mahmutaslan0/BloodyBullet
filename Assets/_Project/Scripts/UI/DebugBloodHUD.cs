using BloodyBullet.Core;
using BloodyBullet.Player;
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

        Texture2D pixel;
        GUIStyle promptStyle;

        void Awake()
        {
            if (blood == null) blood = FindAnyObjectByType<BloodResource>();
            if (execute == null) execute = FindAnyObjectByType<ExecuteAbility>();
            pixel = Texture2D.whiteTexture;
        }

        void OnGUI()
        {
            if (blood == null) return;

            const float w = 300f, h = 22f;
            var back = new Rect(20f, Screen.height - h - 20f, w, h);
            DrawRect(back, new Color(0f, 0f, 0f, 0.6f));
            DrawRect(new Rect(back.x + 2f, back.y + 2f, (w - 4f) * blood.Normalized, h - 4f), new Color(0.7f, 0.02f, 0.05f));
            GUI.Label(new Rect(back.x + 8f, back.y + 2f, w, h), $"KAN {blood.Current:0}");

            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            DrawRect(new Rect(cx - 1f, cy - 8f, 2f, 16f), Color.white);
            DrawRect(new Rect(cx - 8f, cy - 1f, 16f, 2f), Color.white);

            if (execute != null && execute.CurrentTarget != null)
            {
                promptStyle ??= new GUIStyle(GUI.skin.label)
                {
                    fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.15f, 0.15f) }
                };
                GUI.Label(new Rect(0f, cy + 30f, Screen.width, 40f), "[E] İNFAZ ET", promptStyle);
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
