using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Player;
using BloodyBullet.UI;
using BloodyBullet.Weapons;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds a greybox test scene with a working player, blood pistol and training dummies.
    /// Menu: BloodyBullet > Build Greybox Test Scene
    /// </summary>
    public static class GreyboxSceneBuilder
    {
        const string ScenePath = "Assets/_Project/Scenes/Greybox_Test.unity";
        const string WeaponPath = "Assets/_Project/Data/WD_BloodPistol.asset";

        [MenuItem("BloodyBullet/Build Greybox Test Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var defaultCam = GameObject.Find("Main Camera");
            if (defaultCam != null) Object.DestroyImmediate(defaultCam); // the player brings its own camera

            var level = BuildLevel();
            var player = BuildPlayer(GetOrCreateWeapon());
            var blood = player.GetComponent<BloodResource>();

            var hud = new GameObject("HUD").AddComponent<DebugBloodHUD>();
            SetRef(hud, "blood", blood);
            SetRef(hud, "execute", player.GetComponent<ExecuteAbility>());
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            SetRef(gm, "playerBlood", blood);

            var surface = level.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.BuildNavMesh();
            surface.navMeshData.name = "Greybox_NavMesh";

            // Two dummies near the start for shooting practice, enemies further in.
            CreateDummy(new Vector3(-6f, 0f, 6f));
            CreateDummy(new Vector3(8f, 0f, 4f));
            SpawnEnemies(EnemyPrefabBuilder.GhoulPrefabPath, new Vector3(-8f, 0f, 20f), new Vector3(0f, 0f, 23f), new Vector3(8f, 0f, 20f));
            SpawnEnemies(EnemyPrefabBuilder.CultistPrefabPath, new Vector3(-10f, 0f, 28f), new Vector3(10f, 0f, 28f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            string navPath = ScenePath.Replace(".unity", "_NavMesh.asset");
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navPath);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Debug.Log($"[BloodyBullet] Greybox scene saved to {ScenePath}. Press Play to test.");
        }

        [MenuItem("BloodyBullet/Build All (VFX, Enemies, Scene)", priority = 0)]
        public static void BuildAll()
        {
            VFXBuilder.Build();
            EnemyPrefabBuilder.BuildGhoul();
            EnemyPrefabBuilder.BuildCultist();
            Build();
        }

        static void SpawnEnemies(string prefabPath, params Vector3[] positions)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[BloodyBullet] {prefabPath} missing. Run BloodyBullet > Build All first.");
                return;
            }
            foreach (var pos in positions)
            {
                var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, 180f, 0f));
            }
        }

        static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes) if (s.path == path) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes) { new(path, true) };
            EditorBuildSettings.scenes = list.ToArray();
        }

        static Transform BuildLevel()
        {
            var level = new GameObject("Level").transform;
            Box("Floor", level, new Vector3(0f, -0.5f, 10f), new Vector3(30f, 1f, 40f));
            Box("Wall_L", level, new Vector3(-15f, 2f, 10f), new Vector3(1f, 5f, 40f));
            Box("Wall_R", level, new Vector3(15f, 2f, 10f), new Vector3(1f, 5f, 40f));
            Box("Wall_Back", level, new Vector3(0f, 2f, 30f), new Vector3(30f, 5f, 1f));
            Box("Cover_A", level, new Vector3(-4f, 0.75f, 6f), new Vector3(3f, 1.5f, 1f));
            Box("Cover_B", level, new Vector3(5f, 0.75f, 8f), new Vector3(2f, 1.5f, 2f));
            Box("Pillar", level, new Vector3(0f, 2f, 18f), new Vector3(1.5f, 5f, 1.5f));
            Box("Cover_C", level, new Vector3(-7f, 0.75f, 25f), new Vector3(3f, 1.5f, 1f));
            Box("Cover_D", level, new Vector3(7f, 0.75f, 25f), new Vector3(3f, 1.5f, 1f));

            var crate = Box("PhysicsCrate", level, new Vector3(2f, 0.5f, 4f), Vector3.one);
            crate.gameObject.AddComponent<Rigidbody>().mass = 2f;
            crate.gameObject.isStatic = false;
            crate.SetParent(null); // keep the movable crate out of the NavMesh bake
            return level;
        }

        static GameObject BuildPlayer(WeaponData weapon)
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1f, 0f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            var blood = player.AddComponent<BloodResource>();

            var camGo = new GameObject("PlayerCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(player.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 75f;
            camGo.AddComponent<AudioListener>();
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true; // bloom makes HDR blood glow

            var controller = player.AddComponent<FPSController>();
            SetRef(controller, "cameraPivot", camGo.transform);

            var gun = camGo.AddComponent<BloodGun>();
            SetRef(gun, "data", weapon);
            SetRef(gun, "blood", blood);
            SetRef(gun, "aimOrigin", camGo.transform);

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(camGo.transform, false);
            muzzle.localPosition = new Vector3(0.22f, -0.18f, 0.55f);
            SetRef(gun, "muzzle", muzzle);

            var flashPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.MuzzleFlashPath);
            if (flashPrefab != null)
            {
                var flash = (GameObject)PrefabUtility.InstantiatePrefab(flashPrefab, muzzle);
                SetRef(gun, "muzzleFlash", flash.GetComponent<ParticleSystem>());
            }
            SetRef(gun, "tracerPrefab", AssetDatabase.LoadAssetAtPath<BulletTracer>(VFXBuilder.TracerPath));
            SetRef(gun, "surfaceImpactPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.SurfaceImpactPath));
            SetRef(gun, "fleshImpactPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.BloodSprayPath));

            var exec = player.AddComponent<ExecuteAbility>();
            SetRef(exec, "blood", blood);
            SetRef(exec, "view", camGo.transform);
            return player;
        }

        static void CreateDummy(Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "TrainingDummy";
            go.transform.position = position + Vector3.up;
            go.AddComponent<EnemyHealth>();
            go.AddComponent<TrainingDummy>();
        }

        static Transform Box(string name, Transform parent, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.isStatic = true;
            return go.transform;
        }

        static WeaponData GetOrCreateWeapon()
        {
            var data = AssetDatabase.LoadAssetAtPath<WeaponData>(WeaponPath);
            if (data != null) return data;
            data = ScriptableObject.CreateInstance<WeaponData>();
            AssetDatabase.CreateAsset(data, WeaponPath);
            AssetDatabase.SaveAssets();
            return data;
        }

        static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
