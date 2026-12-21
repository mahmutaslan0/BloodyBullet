using UnityEngine;
using UnityEngine.InputSystem;

// Esc ile açılıp kapanır. Bitiş ekranının üstünde açılmaz (orada oyuncu kontrolü zaten kapalı).
public class PauseMenu : Menu {
    void Update() {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && (panel.activeSelf || PlayerInput.enabled)) Show(!panel.activeSelf);
    }

    protected override void Show(bool on) {
        base.Show(on);
        Time.timeScale = on ? 0f : 1f;
    }

    public void Resume() => Show(false);
}
