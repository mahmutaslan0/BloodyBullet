using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Feel;
using BloodyBullet.Player;
using BloodyBullet.UI;
using BloodyBullet.Weapons;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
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
        const string ProfilePath = "Assets/_Project/Data/VP_Game.asset";
        // Placeholder viewmodels from KayKit Skeletons; swap for other credited weapon models any time.
        const string PistolModel = "Assets/ThirdParty/KayKit_Skeletons/Skeleton_Crossbow.fbx";
        public const string ShotgunModel = "Assets/ThirdParty/KayKit_Skeletons/Skeleton_Quiver.fbx";

        [MenuItem("BloodyBullet/Build Greybox Test Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var defaultCam = GameObject.Find("Main Camera");
            if (defaultCam != null) Object.DestroyImmediate(defaultCam); // the player brings its own camera

            var level = BuildLevel();
            var rig = BuildPlayer();
            BuildFeedback(rig);

            var hud = new GameObject("HUD").AddComponent<DebugBloodHUD>();
            SetRef(hud, "blood", rig.Blood);
            SetRef(hud, "execute", rig.Execute);
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            SetRef(gm, "playerBlood", rig.Blood);

            // Altar sits inside Level so the NavMesh bake carves around it.
            PlaceProp(LevelPropsBuilder.AltarPrefabPath, level, new Vector3(-12f, 0f, 12f), Quaternion.Euler(0f, 90f, 0f));

            var surface = level.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.BuildNavMesh();
            surface.navMeshData.name = "Greybox_NavMesh";

            // Two dummies near the start for shooting practice, enemies further in.
            CreateDummy(new Vector3(-6f, 0f, 6f));
            CreateDummy(new Vector3(8f, 0f, 4f));
            PlaceProp(LevelPropsBuilder.ShotgunPickupPath, null, new Vector3(3f, 0.9f, 3f), Quaternion.identity);
            SpawnEnemies(EnemyPrefabBuilder.GhoulPrefabPath, new Vector3(-8f, 0f, 20f), new Vector3(0f, 0f, 23f), new Vector3(8f, 0f, 20f));
            SpawnEnemies(EnemyPrefabBuilder.CultistPrefabPath, new Vector3(-10f, 0f, 28f), new Vector3(10f, 0f, 28f));

            // Exit against the back wall; sealed until all enemies are dead.
            PlaceProp(LevelPropsBuilder.ExitPrefabPath, null, new Vector3(0f, 0f, 28.9f), Quaternion.identity);

            EditorSceneManager.SaveScene(scene, ScenePath);
            string navPath = ScenePath.Replace(".unity", "_NavMesh.asset");
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navPath);
            EditorSceneManager.SaveScene(scene, ScenePath);
            BuildSettingsSync.Sync();
            Debug.Log($"[BloodyBullet] Greybox scene saved to {ScenePath}. Press Play to test.");
        }

        [MenuItem("BloodyBullet/Build All (VFX, Enemies, Scene)", priority = 0)]
        public static void BuildAll()
        {
            VFXBuilder.Build();
            EnemyPrefabBuilder.BuildGhoul();
            EnemyPrefabBuilder.BuildCultist();
            LevelPropsBuilder.Build();
            Build();
        }

        static void PlaceProp(string prefabPath, Transform parent, Vector3 position, Quaternion rotation)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[BloodyBullet] {prefabPath} missing. Run BloodyBullet > Build Level Props first.");
                return;
            }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            g.transform.SetPositionAndRotation(position, rotation);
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

        class PlayerRig
        {
            public GameObject Root;
            public BloodResource Blood;
            public FPSController Controller;
            public ExecuteAbility Execute;
            public CinemachineCamera Vcam;
            public Camera OutputCamera;
        }

        static PlayerRig BuildPlayer()
        {
            var rig = new PlayerRig();
            var player = rig.Root = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1f, 0f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            var blood = rig.Blood = player.AddComponent<BloodResource>();

            // The player rotates this Cinemachine camera; the real camera copies it plus impulse shake.
            // Aiming uses the pivot, so screen shake never moves the crosshair target.
            var pivotGo = new GameObject("CameraPivot");
            pivotGo.transform.SetParent(player.transform, false);
            pivotGo.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            var vcam = rig.Vcam = pivotGo.AddComponent<CinemachineCamera>();
            var lens = LensSettings.Default;
            lens.FieldOfView = 75f;
            lens.NearClipPlane = 0.03f;
            lens.FarClipPlane = 500f;
            vcam.Lens = lens;
            pivotGo.AddComponent<CinemachineImpulseListener>();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetPositionAndRotation(pivotGo.transform.position, pivotGo.transform.rotation);
            var cam = rig.OutputCamera = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.03f;
            cam.fieldOfView = 75f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CinemachineBrain>();
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true; // bloom makes HDR blood glow

            var controller = rig.Controller = player.AddComponent<FPSController>();
            SetRef(controller, "cameraPivot", pivotGo.transform);

            // Viewmodel: lives under the real camera so it shakes with the view.
            var holder = new GameObject("WeaponHolder").transform;
            holder.SetParent(camGo.transform, false);
            holder.localPosition = new Vector3(0.22f, -0.2f, 0.4f);
            var feel = holder.gameObject.AddComponent<WeaponFeel>();
            SetRef(feel, "controller", controller);

            var pistol = AddWeapon<BloodGun>(rig, pivotGo.transform, holder, "WD_BloodPistol", PistolModel, 0.6f, 0f);
            pistol.Owned = true;
            var shotgun = AddWeapon<BloodShotgun>(rig, pivotGo.transform, holder, "WD_BloodShotgun", ShotgunModel, 0.4f, 80f);
            var inventory = new SerializedObject(player.AddComponent<WeaponInventory>());
            var slots = inventory.FindProperty("weapons");
            slots.arraySize = 2;
            slots.GetArrayElementAtIndex(0).objectReferenceValue = pistol;
            slots.GetArrayElementAtIndex(1).objectReferenceValue = shotgun;
            inventory.ApplyModifiedPropertiesWithoutUndo();

            var exec = rig.Execute = player.AddComponent<ExecuteAbility>();
            SetRef(exec, "blood", blood);
            SetRef(exec, "view", pivotGo.transform);
            return rig;
        }

        static void BuildFeedback(PlayerRig rig)
        {
            // Screen shake, hitstop, FOV kicks
            var hubGo = new GameObject("FeedbackHub");
            var source = hubGo.AddComponent<CinemachineImpulseSource>();
            source.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            source.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            source.ImpulseDefinition.ImpulseDuration = 0.18f;
            var hub = hubGo.AddComponent<FeedbackHub>();
            SetRef(hub, "vcam", rig.Vcam);
            SetRef(hub, "blood", rig.Blood);
            SetRef(hub, "execute", rig.Execute);
            SetRef(hub, "controller", rig.Controller);

            // Post-processing volume + blood vignette
            var volumeGo = new GameObject("PostProcessVolume");
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = GetOrCreateProfile();
            var vignette = volumeGo.AddComponent<BloodVignette>();
            SetRef(vignette, "volume", volume);
            SetRef(vignette, "blood", rig.Blood);
            // Softer URP vignette pulse now that SG_BloodVignette also reacts to low blood.
            var vso = new SerializedObject(vignette);
            vso.FindProperty("lowBloodIntensity").floatValue = 0.45f;
            vso.ApplyModifiedPropertiesWithoutUndo();

            // 2D sound effects on the listener
            var audioGo = rig.OutputCamera.gameObject;
            var src = audioGo.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            var audio = audioGo.AddComponent<AudioFeedback>();
            SetRef(audio, "blood", rig.Blood);
            SetRef(audio, "execute", rig.Execute);
            SetRef(audio, "vignette", vignette);
        }

        static VolumeProfile GetOrCreateProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile != null) return profile;

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.9f);
            bloom.scatter.Override(0.6f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.25f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.35f, 0f, 0.02f));

            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(-15f);
            color.contrast.Override(10f);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            foreach (var component in profile.components) AssetDatabase.AddObjectToAsset(component, profile);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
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

        /// <summary>One weapon = one child of the holder with its own model, muzzle and data asset.</summary>
        static T AddWeapon<T>(PlayerRig rig, Transform aim, Transform holder, string dataName, string modelPath, float scale, float pitch) where T : Weapon
        {
            var weapon = new GameObject(typeof(T).Name).AddComponent<T>();
            weapon.transform.SetParent(holder, false);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath), weapon.transform);
            model.transform.localScale = Vector3.one * scale;
            model.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/M_Skeleton.mat");
            }

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(weapon.transform, false);
            muzzle.localPosition = new Vector3(0f, 0.05f, 0.35f);
            var flash = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.MuzzleFlashPath), muzzle);

            SetRef(weapon, "data", AssetDatabase.LoadAssetAtPath<WeaponData>($"Assets/_Project/Data/{dataName}.asset"));
            SetRef(weapon, "blood", rig.Blood);
            SetRef(weapon, "aimOrigin", aim);
            SetRef(weapon, "muzzle", muzzle);
            SetRef(weapon, "muzzleFlash", flash.GetComponent<ParticleSystem>());
            SetRef(weapon, "tracerPrefab", AssetDatabase.LoadAssetAtPath<BulletTracer>(VFXBuilder.TracerPath));
            SetRef(weapon, "surfaceImpactPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.SurfaceImpactPath));
            SetRef(weapon, "fleshImpactPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.BloodSprayPath));
            return weapon;
        }

        static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
