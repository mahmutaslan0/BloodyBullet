using System;
using System.Collections.Generic;
using System.Linq;
using BloodyBullet.Enemies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds enemy prefabs from KayKit Skeletons models and the shared Rig_Medium animations.
    /// Menu: BloodyBullet > Build Enemy Prefabs. A new enemy = one entry in Specs.
    /// Enemy data assets are only filled with defaults when first created, so tuning is kept.
    /// </summary>
    public static class EnemyPrefabBuilder
    {
        const string SkelDir = "Assets/ThirdParty/KayKit_Skeletons/";
        const string TexturePath = SkelDir + "skeleton_texture.png";
        static readonly string[] AnimFiles = { SkelDir + "Rig_Medium_General.fbx", SkelDir + "Rig_Medium_MovementBasic.fbx" };
        static readonly string[] LoopingClips = { "Idle_A", "Idle_B", "Walking_A", "Walking_B", "Walking_C", "Running_A", "Running_B" };

        public static string PrefabPath(string enemy) => $"Assets/_Project/Prefabs/Enemy_{enemy}.prefab";
        const string ControllerPath = "Assets/_Project/Data/AC_Skeleton.controller";
        const string OldControllerPath = "Assets/_Project/Data/AC_Ghoul.controller";
        const string MaterialPath = "Assets/_Project/Materials/M_Skeleton.mat";

        static readonly EnemySpec[] Specs =
        {
            new() { Name = "Ghoul", Model = "Skeleton_Minion", Brain = typeof(MeleeEnemyAI), MaxHealth = 100f, OrbCount = 3 },
            new()
            {
                Name = "Cultist", Model = "Skeleton_Mage", Prop = "Skeleton_Staff", Brain = typeof(RangedEnemyAI), MaxHealth = 70f, OrbCount = 4,
                InitData = d => { d.moveSpeed = 2.8f; d.detectRange = 22f; d.attackCooldown = 2.2f; d.preferredRange = 13f; },
            },
            new()
            {
                Name = "Knight", Model = "Skeleton_Warrior", Prop = "Skeleton_Axe", Offhand = "Skeleton_Shield_Large_A", Brain = typeof(KnightAI), MaxHealth = 220f, OrbCount = 6,
                InitData = d => { d.moveSpeed = 2.4f; d.detectRange = 18f; d.attackRange = 2.3f; d.attackDamage = 25f; d.attackCooldown = 2f; d.attackHitDelay = 0.65f; },
            },
            new()
            {
                Name = "Shadow", Model = "Skeleton_Rogue", Prop = "Skeleton_Blade", Material = "Assets/_Project/Materials/M_Shadow.mat", Brain = typeof(ShadowAI), MaxHealth = 60f, OrbCount = 3,
                InitData = d => { d.moveSpeed = 5.2f; d.detectRange = 14f; d.attackDamage = 8f; d.attackCooldown = 1.1f; d.attackHitDelay = 0.3f; },
            },
            new()
            {
                Name = "Boss", Model = "Skeleton_Mage", Prop = "Skeleton_Staff", Scale = 1.25f, Brain = typeof(BossAI), MaxHealth = 900f, ExecuteThreshold = 0.1f, OrbCount = 12,
                InitData = d => { d.moveSpeed = 2.6f; d.detectRange = 28f; d.attackCooldown = 2f; d.projectileSpeed = 11f; d.projectileDamage = 14f; d.minRange = 0f; d.preferredRange = 14f; d.aimLead = 0.3f; },
            },
        };

        [MenuItem("BloodyBullet/Build Enemy Prefabs", priority = 20)]
        public static void Build()
        {
            foreach (var spec in Specs) BuildEnemy(spec);
        }

        class EnemySpec
        {
            public string Name, Model, Prop, Offhand, Material;
            public Type Brain;
            public float MaxHealth, ExecuteThreshold = 0.3f, Scale = 1f;
            public int OrbCount;
            public Action<EnemyData> InitData;
        }

        static void BuildEnemy(EnemySpec spec)
        {
            string modelPath = $"{SkelDir}{spec.Model}.fbx";
            ConfigureModelImport(modelPath);
            ConfigureAnimationImports();

            var controller = GetOrBuildController();
            var material = spec.Material != null ? AssetDatabase.LoadAssetAtPath<Material>(spec.Material) : GetOrCreateMaterial();
            var data = GetOrCreateData(spec);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null) { Debug.LogError($"[BloodyBullet] Model not found at {modelPath}"); return; }

            var root = new GameObject("Enemy_" + spec.Name);
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            visual.name = "Model";
            visual.transform.localScale *= spec.Scale;

            if (!visual.TryGetComponent(out Animator animator)) animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            Bounds b = CalculateBounds(visual); // measure before attaching props
            float height = Mathf.Max(1f, b.size.y);

            Hold(visual.transform, "handslot.r", spec.Prop);
            Hold(visual.transform, "handslot.l", spec.Offhand);

            foreach (var r in visual.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = Enumerable.Repeat(material, r.sharedMaterials.Length).ToArray();

            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.height = height;
            capsule.radius = Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) * 0.6f, 0.3f, 0.6f);
            capsule.center = new Vector3(0f, height * 0.5f, 0f);

            var agent = root.AddComponent<NavMeshAgent>();
            agent.height = height;
            agent.radius = capsule.radius;
            agent.angularSpeed = 540f;
            agent.acceleration = 20f;
            agent.stoppingDistance = typeof(MeleeEnemyAI).IsAssignableFrom(spec.Brain) ? 1.2f : 0.5f;

            var eye = new GameObject("Eye").transform;
            eye.SetParent(root.transform, false);
            eye.localPosition = new Vector3(0f, height * 0.85f, 0f);

            var health = root.AddComponent<EnemyHealth>();
            SetFields(health, ("maxHealth", spec.MaxHealth), ("executeThreshold", spec.ExecuteThreshold));

            var brain = (EnemyBrain)root.AddComponent(spec.Brain);
            SetRefs(brain, ("data", data), ("animator", animator), ("eye", eye));
            if (brain is RangedEnemyAI)
            {
                var cast = new GameObject("CastPoint").transform;
                cast.SetParent(root.transform, false);
                cast.localPosition = new Vector3(0.3f, height * 0.7f, 0.5f);
                SetRefs(brain, ("castPoint", cast));
            }

            if (brain is BossAI) SetRefs(brain, ("minionPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath("Ghoul"))));

            root.AddComponent<EnemyVisuals>();

            var drops = root.AddComponent<EnemyDeathDrops>();
            SetRefs(drops,
                ("deathVfxPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.DeathBurstPath)),
                ("orbPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.OrbPath)));
            var dso = new SerializedObject(drops);
            dso.FindProperty("orbCount").intValue = spec.OrbCount;
            dso.FindProperty("spawnOffset").vector3Value = new Vector3(0f, height * 0.6f, 0f);
            dso.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath(spec.Name));
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log($"[BloodyBullet] {spec.Name} saved to {PrefabPath(spec.Name)} (height {height:0.00}m).");
        }

        static void Hold(Transform model, string slot, string prop)
        {
            if (prop != null) PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{SkelDir}{prop}.fbx"), FindDeep(model, slot));
        }

        // ---------- Import settings ----------

        static void ConfigureModelImport(string path)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            if (importer == null) return;
            if (importer.animationType == ModelImporterAnimationType.Generic
                && importer.avatarSetup == ModelImporterAvatarSetup.CreateFromThisModel
                && !importer.optimizeBones) return;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            // Keep unweighted bones such as handslot.r; props like the Cultist's staff attach to them.
            importer.optimizeBones = false;
            importer.SaveAndReimport();
        }

        static void ConfigureAnimationImports()
        {
            foreach (var path in AnimFiles)
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                if (importer == null) { Debug.LogWarning($"[BloodyBullet] Missing animation file {path}"); continue; }

                bool hasCustom = importer.clipAnimations.Length > 0;
                var clips = hasCustom ? importer.clipAnimations : importer.defaultClipAnimations;
                bool changed = !hasCustom || importer.animationType != ModelImporterAnimationType.Generic;
                foreach (var clip in clips)
                {
                    bool loop = LoopingClips.Contains(clip.name);
                    if (clip.loopTime != loop) { clip.loopTime = loop; changed = true; }
                }
                if (!changed) continue;

                importer.animationType = ModelImporterAnimationType.Generic;
                importer.clipAnimations = clips;
                importer.SaveAndReimport();
            }
        }

        // ---------- Animator ----------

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

        static AnimatorController GetOrBuildController()
        {
            // Older builds named it AC_Ghoul; move it so the GUID (and references) survive.
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) == null
                && AssetDatabase.LoadAssetAtPath<AnimatorController>(OldControllerPath) != null)
                AssetDatabase.MoveAsset(OldControllerPath, ControllerPath);

            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (existing != null) return existing;

            var clips = LoadClips();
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
            // The pack has no melee clip; Throw reads as a swipe for the Ghoul and a cast for the Cultist.
            var attack = sm.AddState("Attack");
            attack.motion = Pick(clips, "Throw", "Interact");
            var hit = sm.AddState("Hit");
            hit.motion = Pick(clips, "Hit_A", "Hit_B");
            var death = sm.AddState("Death");
            death.motion = Pick(clips, "Death_A", "Death_B");
            sm.defaultState = idle;

            Quick(idle.AddTransition(run), 0.15f).AddCondition(AnimatorConditionMode.Greater, 0.2f, "Speed");
            Quick(run.AddTransition(idle), 0.15f).AddCondition(AnimatorConditionMode.Less, 0.2f, "Speed");

            var anyAttack = Quick(sm.AddAnyStateTransition(attack), 0.05f);
            anyAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
            anyAttack.AddCondition(AnimatorConditionMode.IfNot, 0f, "Dead");
            anyAttack.canTransitionToSelf = false;

            var anyHit = Quick(sm.AddAnyStateTransition(hit), 0.05f);
            anyHit.AddCondition(AnimatorConditionMode.If, 0f, "Hit");
            anyHit.AddCondition(AnimatorConditionMode.IfNot, 0f, "Dead");
            anyHit.canTransitionToSelf = true;

            var anyDeath = Quick(sm.AddAnyStateTransition(death), 0.1f);
            anyDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");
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

        // ---------- Assets ----------

        static Material GetOrCreateMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat != null) return mat; // keeps the team's SG_EnemyFX setup
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            mat.SetFloat("_Smoothness", 0.2f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
            AssetDatabase.CreateAsset(mat, MaterialPath);
            return mat;
        }

        static EnemyData GetOrCreateData(EnemySpec spec)
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>($"Assets/_Project/Data/ED_{spec.Name}.asset");
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<EnemyData>();
                spec.InitData?.Invoke(data);
                AssetDatabase.CreateAsset(data, $"Assets/_Project/Data/ED_{spec.Name}.asset");
            }
            if (typeof(RangedEnemyAI).IsAssignableFrom(spec.Brain) && data.projectilePrefab == null)
            {
                data.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.ProjectilePath);
                EditorUtility.SetDirty(data);
            }
            return data;
        }

        // ---------- Utils ----------

        static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name.Equals(name, StringComparison.OrdinalIgnoreCase)) return child;
                var found = FindDeep(child, name);
                if (found != null) return found;
            }
            return null;
        }

        static void SetRefs(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in refs) so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetFields(Object target, params (string field, float value)[] fields)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in fields) so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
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
