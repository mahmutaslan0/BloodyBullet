using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.Player;
using BloodyBullet.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace BloodyBullet.UI
{
    /// <summary>In-game screen: blood bar, weapon name, hit marker, prompts, messages and the boss bar.</summary>
    public class HUD : MonoBehaviour
    {
        [SerializeField] BloodResource blood;
        [SerializeField] ExecuteAbility execute;
        [SerializeField] WeaponInventory weapons;
        [SerializeField] RectTransform bloodFill, bossFill;
        [SerializeField] GameObject bossBar, hitMarker;
        [SerializeField] Text bloodText, weaponText, prompt, message;

        float hitMarkerUntil, messageUntil;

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
        void OnFired(WeaponData weapon, bool hitEnemy) { if (hitEnemy) hitMarkerUntil = Time.time + 0.12f; }

        void ShowMessage(string text)
        {
            message.text = text;
            messageUntil = Time.time + 3.5f;
        }

        void Update()
        {
            bloodFill.anchorMax = new Vector2(Mathf.MoveTowards(bloodFill.anchorMax.x, blood.Normalized, 2f * Time.deltaTime), 1f);
            bloodText.text = $"{blood.Current:0}";
            weaponText.text = weapons.Current.Data.displayName;
            hitMarker.SetActive(Time.time < hitMarkerUntil);
            message.enabled = Time.time < messageUntil;

            if (execute.CurrentTarget != null) prompt.text = "[E]  İNFAZ ET";
            else if (BloodAltar.Focused != null) prompt.text = BloodAltar.Focused.PlayerIsFull ? "KANIN ZATEN DOLU" : "[E]  KAN SUNAĞI";
            else prompt.text = "";

            bossBar.SetActive(BossAI.Active != null);
            if (BossAI.Active != null) bossFill.anchorMax = new Vector2(BossAI.Active.Health, 1f);
        }
    }
}
