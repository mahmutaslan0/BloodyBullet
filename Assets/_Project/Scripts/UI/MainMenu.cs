using UnityEngine;

namespace BloodyBullet.UI
{
    public class MainMenu : Menu
    {
        /// <summary>Every launch starts full screen at the monitor's resolution, whatever the PC remembered. Alt+Enter still works.</summary>
        [RuntimeInitializeOnLoadMethod]
        static void GoFullScreen() =>
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);

        void Start() => Show(true);
    }
}
