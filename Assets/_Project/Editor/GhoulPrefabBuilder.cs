using System.Collections.Generic;
using System.Linq;
using BloodyBullet.Enemies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds the Ghoul enemy prefab from the KayKit Skeleton_Minion model and the
    /// KayKit Rig_Medium animation files. Menu: BloodyBullet > Build Ghoul Prefab
    /// </summary>
    public static class GhoulPrefabBuilder
    {
        const string SkelDir = "Assets/ThirdParty/KayKit_Skeletons/";
        const string ModelPath = SkelDir + "Skeleton_Minion.fbx";
        const string TexturePath = SkelDir + "skeleton_texture.png";
        static readonly string[] AnimFiles = { SkelDir + "Rig_Medium_General.fbx", SkelDir + "Rig_Medium_MovementBasic.fbx" };
        static readonly string[] LoopingClips = { "Idle_A", "Idle_B", "Walking_A", "Walking_B", "Walking_C", "Running_A", "Running_B" };

        public const string PrefabPath = "Assets/_Project/Prefabs/Enemy_Ghoul.prefab";
        const string ControllerPath = "Assets/_Project/Data/AC_Ghoul.controller";
        const string MaterialPath = "Assets/_Project/Materials/M_Skeleton.mat";
        const string DataPath = "Assets/_Project/Data/ED_Ghoul.asset";

        [MenuItem("BloodyBullet/Build Ghoul Prefab")]
        public static void Build()
        {
            ConfigureModelImport();
            ConfigureAnimationImports();

            var clips = LoadClips();
            var controller = BuildController(clips);
            var material = GetOrCreateMaterial();
            var data = GetOrCreateAsset<EnemyData>(DataPath);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null) { Debug.LogError($"[BloodyBullet] Model not found at {ModelPath}"); return; }

            var root = new GameObject("Enemy_Ghoul");
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            visual.name = "Model";

            if (!visual.TryGetComponent(out Animator animator)) animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            foreach (var r in visual.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = Enumerable.Repeat(material, r.sharedMaterials.Length).ToArray();

            Bounds b = CalculateBounds(visual);
            float height = Mathf.Max(1f, b.size.y);

            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.height = height;
            capsule.radius = Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) * 0.6f, 0.3f, 0.6f);
            capsule.center = new Vector3(0f, height * 0.5f, 0f);

            var agent = root.AddComponent<NavMeshAgent>();
            agent.height = height;
            agent.radius = capsule.radius;
            agent.angularSpeed = 540f;
            agent.acceleration = 20f;
            agent.stoppingDistance = 1.2f;

            var eye = new GameObject("Eye").transform;
            eye.SetParent(root.transform, false);
            eye.localPosition = new Vector3(0f, height * 0.85f, 0f);

            root.AddComponent<EnemyHealth>();
            var ai = root.AddComponent<EnemyAI>();
            var so = new SerializedObject(ai);
            so.FindProperty("data").objectReferenceValue = data;
            so.FindProperty("animator").objectReferenceValue = animator;
            so.FindProperty("eye").objectReferenceValue = eye;
            so.ApplyModifiedPropertiesWithoutUndo();
            root.AddComponent<EnemyVisuals>();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log($"[BloodyBullet] Ghoul prefab saved to {PrefabPath} (height {height:0.00}m, {clips.Count} clips).");
        }

        static void ConfigureModelImport()
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            if (importer == null) return;
            if (importer.animationType == ModelImporterAnimationType.Generic
                && importer.avatarSetup == ModelImporterAvatarSetup.CreateFromThisModel) return;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.SaveAndReimport();
        }

        static void ConfigureAnimationImports()
        {
            foreach (var path in AnimFiles)
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                if (importer == null) { Debug.LogWarning($"[BloodyBullet] Missing animation file {path}"); continue; }

                importer.animationType = ModelImporterAnimationType.Generic;
                var source = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
                foreach (var clip in source)
                    clip.loopTime = LoopingClips.Contains(clip.name);
                importer.clipAnimations = source;
                importer.SaveAndReimport();
            }
        }

        static Dictionary<string, AnimationClip> LoadClips()
        {
            var result = new Dictionary<string, AnimationClip>();
            foreach (var path in AnimFiles)
                foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                    if (!clip.name.StartsWith("__preview__")) result[clip.name] = clip;
            return result;
        }

        static AnimationClip Pick(Dictionary<string, AnimationClip> clips, params string[] names)
        {
            foreach (var n in names)
                if (clips.TryGetValue(n, out var c)) return c;
            return null;
        }

        static AnimatorController BuildController(Dictionary<string, AnimationClip> clips)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
            var ac = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Dead", AnimatorControllerParameterType.Bool);

            var sm = ac.layers[0].stateMachine;
            var idle = sm.AddState("Idle");
            idle.motion = Pick(clips, "Idle_A", "Idle_B");
            var run = sm.AddState("Run");
            run.motion = Pick(clips, "Running_A", "Running_B", "Walking_A");
            // No melee clip in the copied files; Throw reads as a swipe. Swap in a
            // Rig_Medium_CombatMelee clip later if the team adds it.
            var attack = sm.AddState("Attack");
            attack.motion = Pick(clips, "Melee_1H_Attack_Chop", "Throw", "Interact");
            var hit = sm.AddState("Hit");
            hit.motion = Pick(clips, "Hit_A", "Hit_B");
            var death = sm.AddState("Death");
            death.motion = Pick(clips, "Death_A", "Death_B");
            sm.defaultState = idle;

            var toRun = idle.AddTransition(run);
            Quick(toRun, 0.15f).AddCondition(AnimatorConditionMode.Greater, 0.2f, "Speed");
            var toIdle = run.AddTransition(idle);
            Quick(toIdle, 0.15f).AddCondition(AnimatorConditionMode.Less, 0.2f, "Speed");

            var anyAttack = sm.AddAnyStateTransition(attack);
            Quick(anyAttack, 0.05f).AddCondition(AnimatorConditionMode.If, 0f, "Attack");
            anyAttack.AddCondition(AnimatorConditionMode.IfNot, 0f, "Dead");
            anyAttack.canTransitionToSelf = false;

            var anyHit = sm.AddAnyStateTransition(hit);
            Quick(anyHit, 0.05f).AddCondition(AnimatorConditionMode.If, 0f, "Hit");
            anyHit.AddCondition(AnimatorConditionMode.IfNot, 0f, "Dead");
            anyHit.canTransitionToSelf = true;

            var anyDeath = sm.AddAnyStateTransition(death);
            Quick(anyDeath, 0.1f).AddCondition(AnimatorConditionMode.If, 0f, "Dead");
            anyDeath.canTransitionToSelf = false;

            foreach (var state in new[] { attack, hit })
            {
                var back = state.AddTransition(idle);
                back.hasExitTime = true;
                back.exitTime = 0.85f;
                back.duration = 0.15f;
            }

            AssetDatabase.SaveAssets();
            return ac;
        }

        static AnimatorStateTransition Quick(AnimatorStateTransition t, float duration)
        {
            t.hasExitTime = false;
            t.duration = duration;
            return t;
        }

        static Material GetOrCreateMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            mat.SetFloat("_Smoothness", 0.2f);
            mat.EnableKeyword("_EMISSION"); // fallback hit flash / execute glow use emission
            mat.SetColor("_EmissionColor", Color.black);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            AssetDatabase.CreateAsset(mat, MaterialPath);
            return mat;
        }

        static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static Bounds CalculateBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one * 1.8f);
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b;
        }
    }
}
