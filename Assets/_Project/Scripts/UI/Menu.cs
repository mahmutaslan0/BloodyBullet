using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Bütün menülerin temeli: paneli açar, imleci serbest bırakır, oyuncu kontrolünü durdurur. Butonlar public metotları çağırır.
public abstract class Menu : MonoBehaviour {
    [SerializeField] protected GameObject panel;
    protected static InputActionMap PlayerInput => InputSystem.actions.FindActionMap("Player", true);

    protected virtual void Show(bool on) {
        panel.SetActive(on);
        Cursor.visible = on;
        Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
        if (on) PlayerInput.Disable();
        else PlayerInput.Enable();
    }

    public void Load(int scene) { // sahne numaraları Build Profiles listesinden: 0 = ana menü
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    public void Restart() => Load(SceneManager.GetActiveScene().buildIndex);
    public void Next() => Load(SceneManager.GetActiveScene().buildIndex + 1);
    public void Quit() => Application.Quit();
}
