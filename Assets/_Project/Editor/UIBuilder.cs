using BloodyBullet.Core;
using BloodyBullet.Player;
using BloodyBullet.UI;
using BloodyBullet.Weapons;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Menu = BloodyBullet.UI.Menu;

namespace BloodyBullet.Editor
{
    /// <summary>Builds the HUD, pause menu and end screen of a level, and the main menu scene. Called by the scene builders.</summary>
    public static class UIBuilder
    {
        public const string AudioDir = "Assets/ThirdParty/Audio/";
        const string TitleFont = "Assets/ThirdParty/Fonts/GrenzeGotisch/GrenzeGotisch-SemiBold.ttf", TextFont = "Assets/ThirdParty/Fonts/Grenze/Grenze-SemiBold.ttf";

        static readonly Color Blood = new(0.65f, 0.02f, 0.05f), Title = new(0.85f, 0.03f, 0.05f), Bone = new(0.93f, 0.87f, 0.78f), Shade = new(0.03f, 0f, 0.01f, 0.85f);
        static readonly Vector2 Center = new(0.5f, 0.5f), Top = new(0.5f, 1f), BottomLeft = new(0f, 0f), BottomRight = new(1f, 0f);

        public static void BuildGameUI(BloodResource blood, ExecuteAbility execute, WeaponInventory weapons)
        {
            var canvas = Canvas("HUD");
            var hud = canvas.gameObject.AddComponent<HUD>();

            Box(canvas, Center, Vector2.zero, new Vector2(3, 18), Bone);
            Box(canvas, Center, Vector2.zero, new Vector2(18, 3), Bone);
            var marker = new GameObject("HitMarker", typeof(RectTransform)).transform;
            marker.SetParent(canvas, false);
            marker.localRotation = Quaternion.Euler(0f, 0f, 45f);
            foreach (var dir in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
                Box(marker, Center, dir * 20f, dir.x == 0f ? new Vector2(4, 14) : new Vector2(14, 4), Color.red);

            var boss = Bar(canvas, Top, new Vector2(0, -70), new Vector2(900, 26));
            Label(boss.parent, Top, new Vector2(0, 52), new Vector2(900, 50), 40, "Baş Kültist", TextAnchor.MiddleCenter);

            Refs(hud, ("blood", blood), ("execute", execute), ("weapons", weapons),
                ("hitMarker", marker.gameObject), ("bossFill", boss), ("bossBar", boss.parent.gameObject),
                ("bloodFill", Bar(canvas, BottomLeft, new Vector2(40, 40), new Vector2(460, 34))),
                ("bloodText", Label(canvas, BottomLeft, new Vector2(40, 78), new Vector2(460, 70), 60, "100", TextAnchor.LowerLeft)),
                ("weaponText", Label(canvas, BottomRight, new Vector2(-40, 36), new Vector2(600, 60), 44, "", TextAnchor.LowerRight)),
                ("prompt", Label(canvas, Center, new Vector2(0, -90), new Vector2(900, 60), 42, "", TextAnchor.MiddleCenter)),
                ("message", Label(canvas, Center, new Vector2(0, 260), new Vector2(1500, 70), 46, "", TextAnchor.MiddleCenter)));

            var pause = Canvas("PauseMenu").gameObject.AddComponent<PauseMenu>();
            var panel = Panel(pause, "Duraklatıldı", out _);
            MenuButton(panel, 0, "Devam Et", pause.Resume);
            MenuButton(panel, 1, "Baştan Başla", pause.Restart);
            LoadButton(panel, 2, "Ana Menü", pause, 0);

            var game = Canvas("GameManager").gameObject.AddComponent<GameManager>();
            panel = Panel(game, "", out var title);
            var stats = Label(panel, Center, new Vector2(0, 130), new Vector2(900, 60), 44, "", TextAnchor.MiddleCenter);
            var next = MenuButton(panel, 0, "Sonraki Bölüm", game.Next);
            MenuButton(panel, 1, "Tekrar Oyna", game.Restart);
            LoadButton(panel, 2, "Ana Menü", game, 0);
            Refs(game, ("playerBlood", blood), ("title", title), ("stats", stats), ("nextButton", next.gameObject));
            BuildEventSystem();
        }

        /// <summary>Main menu: the boss arena as a backdrop, title and two buttons.</summary>
        public static void BuildMainMenu(System.Func<Transform> buildBackdrop)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            buildBackdrop();

            // The boss only poses here: switch off its brain and agent.
            var boss = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabBuilder.PrefabPath("Boss")));
            boss.transform.SetPositionAndRotation(new Vector3(14.2f, 0f, 36.5f), Quaternion.Euler(0f, 200f, 0f));
            boss.GetComponent<Enemies.EnemyBrain>().enabled = false;
            boss.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;

            var cam = Camera.main;
            cam.transform.SetPositionAndRotation(new Vector3(12f, 1.5f, 31.5f), Quaternion.Euler(-4f, 0f, 0f));
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = 0.03f;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            new GameObject("PostProcessVolume").AddComponent<Volume>().sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/_Project/Data/VP_Game.asset");

            var menu = Canvas("MainMenu").gameObject.AddComponent<MainMenu>();
            var panel = new GameObject("Panel", typeof(RectTransform)).GetComponent<RectTransform>();
            panel.SetParent(menu.transform, false);
            panel.anchoredPosition = new Vector2(-480, 0);
            Label(panel, Center, new Vector2(0, 270), new Vector2(900, 200), 170, "BloodyBullet", TextAnchor.MiddleCenter).color = Title;
            Label(panel, Center, new Vector2(0, 150), new Vector2(900, 60), 48, "Kanınla Ateş Et", TextAnchor.MiddleCenter);
            MenuButton(panel, 0, "Oyna", menu.Next);
            MenuButton(panel, 1, "Çıkış", menu.Quit);
            Label(panel, Center, new Vector2(0, -330), new Vector2(900, 110), 30,
                "WASD yürü   Shift koş   Boşluk zıpla   Sol tık ateş\nE infaz ve sunak   1 2 3 silah   Esc duraklat", TextAnchor.MiddleCenter);
            Refs(menu, ("panel", panel.gameObject));
            BuildEventSystem();
            Music("dungeon_ambience", 0.5f);

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/AnaMenu.unity");
            BuildSettingsSync.Sync();
        }

        public static void Music(string clip, float volume)
        {
            string path = $"{AudioDir}Music/{clip}.ogg";
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            var settings = importer.defaultSampleSettings;
            if (settings.loadType != AudioClipLoadType.Streaming)
            {
                settings.loadType = AudioClipLoadType.Streaming;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
            var source = new GameObject("Music").AddComponent<AudioSource>();
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            source.loop = true;
            source.volume = volume;
        }

        // ---------- Pieces ----------

        static RectTransform Canvas(string name)
        {
            var canvas = new GameObject(name).AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = name == "HUD" ? 0 : 1;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            return (RectTransform)canvas.transform;
        }

        static void BuildEventSystem() => new GameObject("EventSystem").AddComponent<EventSystem>().gameObject.AddComponent<InputSystemUIInputModule>();

        static T Place<T>(Transform parent, Vector2 anchor, Vector2 position, Vector2 size) where T : Graphic
        {
            var graphic = new GameObject(typeof(T).Name, typeof(RectTransform)).AddComponent<T>();
            graphic.raycastTarget = false;
            var rect = graphic.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return graphic;
        }

        static Image Box(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            var image = Place<Image>(parent, anchor, position, size);
            image.color = color;
            return image;
        }

        static Text Label(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, string text, TextAnchor align)
        {
            var label = Place<Text>(parent, anchor, position, size);
            label.font = AssetDatabase.LoadAssetAtPath<Font>(fontSize > 100 ? TitleFont : TextFont);
            label.fontSize = fontSize;
            label.text = text;
            label.alignment = align;
            label.color = Bone;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            return label;
        }

        /// <summary>Dark frame with a red fill; the returned fill is sized by its anchorMax.x (0-1).</summary>
        static RectTransform Bar(Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var frame = Box(parent, anchor, position, size, Shade).transform;
            var fill = Box(frame, Vector2.zero, Vector2.zero, Vector2.zero, Blood).rectTransform;
            fill.anchorMax = Vector2.one;
            return fill;
        }

        static RectTransform Panel(Menu menu, string titleText, out Text title)
        {
            var panel = Box(menu.transform, Center, Vector2.zero, new Vector2(4000, 4000), Shade).rectTransform;
            title = Label(panel, Center, new Vector2(0, 240), new Vector2(1600, 160), 130, titleText, TextAnchor.MiddleCenter);
            title.color = Title;
            Refs(menu, ("panel", panel.gameObject));
            panel.gameObject.SetActive(false);
            return panel;
        }

        static Button MenuButton(Transform panel, int row, string text, UnityAction onClick)
        {
            var button = BareButton(panel, row, text);
            UnityEventTools.AddPersistentListener(button.onClick, onClick);
            return button;
        }

        static void LoadButton(Transform panel, int row, string text, Menu menu, int scene) =>
            UnityEventTools.AddIntPersistentListener(BareButton(panel, row, text).onClick, menu.Load, scene);

        static Button BareButton(Transform panel, int row, string text)
        {
            var image = Box(panel, Center, new Vector2(0, 30 - row * 95), new Vector2(420, 78), Color.white);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.colors = new ColorBlock
            {
                normalColor = new Color(0.14f, 0.02f, 0.03f, 0.92f), highlightedColor = Blood, selectedColor = Blood,
                pressedColor = new Color(0.9f, 0.1f, 0.1f), colorMultiplier = 1f, fadeDuration = 0.08f,
            };
            Label(image.transform, Center, Vector2.zero, new Vector2(420, 78), 46, text, TextAnchor.MiddleCenter);
            return button;
        }

        static void Refs(Object target, params (string field, Object value)[] refs)
        {
            foreach (var (field, value) in refs) GreyboxSceneBuilder.SetRef(target, field, value);
        }
    }
}
