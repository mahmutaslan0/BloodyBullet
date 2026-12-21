using UnityEngine;
using UnityEngine.UI;

// Oyun ekranı: kan barı, silah adı, isabet işareti, [E] yazıları, mesajlar ve boss barı.
public class HUD : MonoBehaviour {
    [SerializeField] BloodResource blood;
    [SerializeField] ExecuteAbility execute;
    [SerializeField] WeaponInventory weapons;
    [SerializeField] RectTransform bloodFill, bossFill;
    [SerializeField] GameObject bossBar, hitMarker;
    [SerializeField] Text bloodText, weaponText, prompt, message;
    float hitMarkerUntil, messageUntil;

    void OnEnable() {
        Weapon.Fired += OnFired; PlayerTrigger.Message += ShowMessage; BloodAltar.AnyUsed += OnAltarUsed;
        LevelExit.Blocked += OnExitBlocked; LevelExit.Opened += OnExitOpened;
    }

    void OnDisable() {
        Weapon.Fired -= OnFired; PlayerTrigger.Message -= ShowMessage; BloodAltar.AnyUsed -= OnAltarUsed;
        LevelExit.Blocked -= OnExitBlocked; LevelExit.Opened -= OnExitOpened;
    }

    void OnFired(WeaponData weapon, bool hitEnemy) { if (hitEnemy) hitMarkerUntil = Time.time + 0.12f; }
    void OnAltarUsed() => ShowMessage($"+{BloodAltar.BloodAmount:0} KAN");
    void OnExitBlocked(int remaining) => ShowMessage($"Çıkış mühürlü. Önce {remaining} düşmanı öldür.");
    void OnExitOpened() => ShowMessage("Çıkış açıldı.");

    void ShowMessage(string text) {
        message.text = text;
        messageUntil = Time.time + 3.5f;
    }

    void Update() {
        bloodFill.anchorMax = new Vector2(Mathf.MoveTowards(bloodFill.anchorMax.x, blood.Normalized, 2f * Time.deltaTime), 1f); // bar yumuşak iner
        bloodText.text = $"{blood.Current:0}";
        weaponText.text = weapons.Current.Data.displayName;
        hitMarker.SetActive(Time.time < hitMarkerUntil);
        message.enabled = Time.time < messageUntil;
        prompt.text = execute.CurrentTarget != null ? "[E]  İNFAZ ET"
                    : BloodAltar.Focused == null ? ""
                    : BloodAltar.Focused.PlayerIsFull ? "KANIN ZATEN DOLU" : "[E]  KAN SUNAĞI";
        bossBar.SetActive(BossAI.Active != null);
        if (BossAI.Active != null) bossFill.anchorMax = new Vector2(BossAI.Active.Health, 1f);
    }
}
