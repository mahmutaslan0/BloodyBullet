using UnityEngine;

public class MainMenu : Menu {
    // Oyun her açılışta monitör çözünürlüğünde tam ekran başlar (Alt+Enter yine çalışır).
    [RuntimeInitializeOnLoadMethod]
    static void GoFullScreen() =>
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);

    void Start() => Show(true);
}
