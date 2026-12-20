using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Keeps Build Settings equal to the game's scene list, in play order.
    /// The first scene is what a build opens with; GameManager moves to the next one on level complete.
    /// Menu: BloodyBullet > Sync Build Settings (scene builders also call it).
    /// </summary>
    public static class BuildSettingsSync
    {
        /// <summary>Play order. Scene 0 is the main menu. Add new levels at the end. Greybox_Test stays editor-only.</summary>
        public static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/AnaMenu.unity",
            "Assets/_Project/Scenes/Bolum_1.unity",
            "Assets/_Project/Scenes/Bolum_2.unity",
            "Assets/_Project/Scenes/Bolum_3.unity",
        };

        [MenuItem("BloodyBullet/Build PC Version", priority = 41)]
        public static void BuildPC()
        {
            Sync();
            var report = BuildPipeline.BuildPlayer(Scenes, "Builds/BloodyBullet/BloodyBullet.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log($"[BloodyBullet] PC build: {report.summary.result}, Builds/BloodyBullet");
        }

        [MenuItem("BloodyBullet/Sync Build Settings", priority = 40)]
        public static void Sync()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (var path in Scenes)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null) list.Add(new EditorBuildSettingsScene(path, true));
                else Debug.LogWarning($"[BloodyBullet] Scene {path} not found, skipped in Build Settings.");
            }

            var removed = EditorBuildSettings.scenes.Select(s => s.path).Where(p => !Scenes.Contains(p)).ToArray();
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();

            Debug.Log("[BloodyBullet] Build Settings: " + string.Join(" > ", list.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))) +
                      (removed.Length > 0 ? "   (removed: " + string.Join(", ", removed) + ")" : ""));
        }
    }
}
