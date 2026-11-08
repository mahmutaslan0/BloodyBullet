using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Player;
using BloodyBullet.UI;
using BloodyBullet.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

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

            BuildLevel();
            var player = BuildPlayer(GetOrCreateWeapon());
            new GameObject("HUD").AddComponent<DebugBloodHUD>();
            SetRef(Object.FindAnyObjectByType<DebugBloodHUD>(), "blood", player.GetComponent<BloodResource>());

            for (int i = 0; i < 4; i++)
                CreateDummy(new Vector3(-6f + i * 4f, 0f, 12f + (i % 2) * 4f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[BloodyBullet] Greybox scene saved to {ScenePath}. Press Play to test.");
        }

        static void BuildLevel()
        {
            var level = new GameObject("Level").transform;
            Box("Floor", level, new Vector3(0f, -0.5f, 10f), new Vector3(30f, 1f, 40f));
            Box("Wall_L", level, new Vector3(-15f, 2f, 10f), new Vector3(1f, 5f, 40f));
            Box("Wall_R", level, new Vector3(15f, 2f, 10f), new Vector3(1f, 5f, 40f));
            Box("Wall_Back", level, new Vector3(0f, 2f, 30f), new Vector3(30f, 5f, 1f));
            Box("Cover_A", level, new Vector3(-4f, 0.75f, 6f), new Vector3(3f, 1.5f, 1f));
            Box("Cover_B", level, new Vector3(5f, 0.75f, 8f), new Vector3(2f, 1.5f, 2f));
            Box("Pillar", level, new Vector3(0f, 2f, 18f), new Vector3(1.5f, 5f, 1.5f));

            var crate = Box("PhysicsCrate", level, new Vector3(2f, 0.5f, 4f), Vector3.one);
            crate.gameObject.AddComponent<Rigidbody>().mass = 2f;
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

            var controller = player.AddComponent<FPSController>();
            SetRef(controller, "cameraPivot", camGo.transform);

            var gun = camGo.AddComponent<BloodGun>();
            SetRef(gun, "data", weapon);
            SetRef(gun, "blood", blood);
            SetRef(gun, "aimOrigin", camGo.transform);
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
