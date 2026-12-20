using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.UI
{
    /// <summary>Esc opens and closes it. It does not open over the end screen, where player input is already off.</summary>
    public class PauseMenu : Menu
    {
        void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame && (panel.activeSelf || PlayerInput.enabled)) Show(!panel.activeSelf);
        }

        protected override void Show(bool on)
        {
            base.Show(on);
            Time.timeScale = on ? 0f : 1f;
        }

        public void Resume() => Show(false);
    }
}
