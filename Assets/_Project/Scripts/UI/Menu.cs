using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BloodyBullet.UI
{
    /// <summary>Base of every menu: shows a panel, frees the cursor and stops player input. Buttons call the public methods.</summary>
    public abstract class Menu : MonoBehaviour
    {
        [SerializeField] protected GameObject panel;

        protected static InputActionMap PlayerInput => InputSystem.actions.FindActionMap("Player", true);

        protected virtual void Show(bool on)
        {
            panel.SetActive(on);
            Cursor.visible = on;
            Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
            if (on) PlayerInput.Disable();
            else PlayerInput.Enable();
        }

        public void Load(int scene)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene); // order: Build Settings, 0 = main menu
        }

        public void Restart() => Load(SceneManager.GetActiveScene().buildIndex);
        public void Next() => Load(SceneManager.GetActiveScene().buildIndex + 1);
        public void Quit() => Application.Quit();
    }
}
