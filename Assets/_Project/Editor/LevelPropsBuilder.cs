using System.Linq;
using BloodyBullet.Level;
using BloodyBullet.Pickups;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds gameplay props for levels: the single-use blood altar and the level exit.
    /// Menu: BloodyBullet > Build Level Props (Altar, Exit)
    /// Re-running keeps asset GUIDs but overwrites manual edits to the prefabs.
    /// M_Dungeon (KayKit Dungeon texture) is created once and then kept, like M_Skeleton.
    /// </summary>
    public static class LevelPropsBuilder
    {
        public const string DungeonDir = "Assets/ThirdParty/KayKit_DungeonRemastered/";
        const string GlowMaterialPath = "Assets/_Project/VFX/Materials/M_VFX_Glow.mat";

        public const string AltarPrefabPath = "Assets/_Project/Prefabs/Prop_BloodAltar.prefab";
        public const string ExitPrefabPath = "Assets/_Project/Prefabs/Prop_LevelExit.prefab";
        public const string ShotgunPickupPath = "Assets/_Project/Prefabs/Pickup_Shotgun.prefab";
        public const string RepeaterPickupPath = "Assets/_Project/Prefabs/Pickup_Repeater.prefab";
        public const string KeyPickupPath = "Assets/_Project/Prefabs/Pickup_Key.prefab";
        public const string BarrelPath = "Assets/_Project/Prefabs/Prop_BloodBarrel.prefab";
        public const string DoorPath = "Assets/_Project/Prefabs/Prop_LockedDoor.prefab";
        public const string DungeonMaterialPath = "Assets/_Project/Materials/M_Dungeon.mat";

        static readonly Color BloodLight = new(1f, 0.12f, 0.06f);

        [MenuItem("BloodyBullet/Build Level Props (Altar, Exit)", priority = 22)]
        public static void Build()
        {
            var dungeon = GetOrCreateDungeonMaterial();
            var glow = AssetDatabase.LoadAssetAtPath<Material>(GlowMaterialPath);
            if (glow == null) Debug.LogWarning("[BloodyBullet] M_VFX_Glow missing. Run BloodyBullet > Build VFX Prefabs first.");

            Save(BuildAltar(dungeon, glow), AltarPrefabPath);
            Save(BuildExit(dungeon, glow), ExitPrefabPath);
            Save(BuildPickup<WeaponPickup>(GreyboxSceneBuilder.ShotgunModel, null, 0.35f, "KAN SAÇMASI ALINDI  [2]"), ShotgunPickupPath);
            var repeater = BuildPickup<WeaponPickup>(GreyboxSceneBuilder.CrossbowModel, null, 0.4f, "KAN ARBALETİ ALINDI  [3]");
            var slot = new SerializedObject(repeater.GetComponent<WeaponPickup>());
            slot.FindProperty("slot").intValue = 2;
            slot.ApplyModifiedPropertiesWithoutUndo();
            Save(repeater, RepeaterPickupPath);
            Save(BuildPickup<KeyPickup>(DungeonDir + "key.fbx", DungeonMaterialPath, 0.3f, "ANAHTAR ALINDI. Kilitli kapıya dön."), KeyPickupPath);
            Save(BuildBarrel(dungeon, glow), BarrelPath);
            Save(BuildDoor(dungeon), DoorPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BloodyBullet] Level props built.");
        }

        // ---------- Pickups ----------

        static GameObject BuildPickup<T>(string modelPath, string materialPath, float height, string message) where T : Pickup
        {
            var root = new GameObject(typeof(T).Name);
            var trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1f;
            var material = materialPath != null ? AssetDatabase.LoadAssetAtPath<Material>(materialPath) : null;
            PaintGun(Model(modelPath, "Model", root.transform, height, material, out _).gameObject);
            Glow(root.transform, 0.6f, new Color(1f, 0.7f, 0.3f));
            SetMessage(root.AddComponent<T>(), message);
            return root;
        }

        internal static void SetMessage(PlayerTrigger trigger, string message)
        {
            var so = new SerializedObject(trigger);
            so.FindProperty("message").stringValue = message;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Glow(Transform parent, float height, Color color)
        {
            var light = new GameObject("Glow").AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = Vector3.up * height;
            light.color = color;
            light.range = 3f;
            light.intensity = 2f;
        }

        // ---------- Barrel and door ----------

        static GameObject BuildBarrel(Material dungeon, Material glow)
        {
            var root = new GameObject("Prop_BloodBarrel");
            Model(DungeonDir + "barrel_small.fbx", "Model", root.transform, 1.3f, dungeon, out var b);
            var top = Primitive(PrimitiveType.Sphere, "Blood", root.transform, glow); // glowing blood marks it as explosive
            top.localPosition = Vector3.up * 1.28f;
            top.localScale = new Vector3(b.size.x * 0.75f, 0.12f, b.size.z * 0.75f);
            Glow(root.transform, 1.6f, BloodLight);
            var col = root.AddComponent<BoxCollider>();
            col.center = b.center;
            col.size = b.size;
            SetRefs(root.AddComponent<BloodBarrel>(), ("explosionPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(VFXBuilder.DeathBurstPath)));
            return root;
        }

        static GameObject BuildDoor(Material dungeon)
        {
            var root = new GameObject("Prop_LockedDoor");
            var model = Model(DungeonDir + "wall_doorway.fbx", "Model", root.transform, 4f, dungeon, out _);
            PrefabUtility.UnpackPrefabInstance(model.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            var leaf = model.Find("wall_doorway_door");
            model.gameObject.AddComponent<MeshCollider>();
            leaf.gameObject.AddComponent<BoxCollider>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = Vector3.up * 1.5f;
            trigger.size = new Vector3(3f, 3f, 4f);
            var door = root.AddComponent<LockedDoor>();
            SetRefs(door, ("leaf", leaf));
            SetMessage(door, "KAPI KİLİTLİ. Önce anahtarı bul.");
            return root;
        }

        // ---------- Blood altar ----------

        static GameObject BuildAltar(Material dungeon, Material glow)
        {
            const float pedestalHeight = 1.0f;
            var root = new GameObject("Prop_BloodAltar");

            var pedestal = Model(DungeonDir + "pillar.fbx", "Pedestal", root.transform, pedestalHeight, dungeon, out var pb);
            float width = pedestal != null ? Mathf.Max(pb.size.x, pb.size.z) : 0.6f;
            if (pedestal == null)
            {
                var cube = Primitive(PrimitiveType.Cube, "Pedestal", root.transform, dungeon);
                cube.localPosition = new Vector3(0f, pedestalHeight * 0.5f, 0f);
                cube.localScale = new Vector3(width, pedestalHeight, width);
            }

            // A shallow basin of glowing blood on top; wider than a thin pillar so it reads as an altar.
            float bowlWidth = Mathf.Max(0.6f, width * 1.15f);
            var bowl = Primitive(PrimitiveType.Sphere, "BloodBowl", root.transform, glow);
            bowl.localPosition = new Vector3(0f, pedestalHeight + 0.03f, 0f);
            bowl.localScale = new Vector3(bowlWidth, 0.14f, bowlWidth);

            var light = new GameObject("Glow").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(0f, pedestalHeight + 0.5f, 0f);
            light.type = LightType.Point;
            light.color = BloodLight;
            light.range = 4f;
            light.intensity = 2.5f;
            light.shadows = LightShadows.None;

            // Solid so the player cannot walk through it; the bake also carves it out of the NavMesh.
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, (pedestalHeight + 0.1f) * 0.5f, 0f);
            col.size = new Vector3(bowlWidth, pedestalHeight + 0.1f, bowlWidth);

            var altar = root.AddComponent<BloodAltar>();
            SetRefs(altar, ("bowl", bowl), ("glowLight", light));
            return root;
        }

        // ---------- Level exit ----------

        static GameObject BuildExit(Material dungeon, Material glow)
        {
            const float w = 2.6f, h = 3f;
            var root = new GameObject("Prop_LevelExit");

            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, h * 0.5f, 0f);
            trigger.size = new Vector3(w, h, 1.2f);

            // The portal faces -Z: place the exit with its back against a wall, player approaching from the front.
            var portal = Primitive(PrimitiveType.Quad, "Portal", root.transform, glow);
            portal.localPosition = new Vector3(0f, h * 0.5f, 0.55f);
            portal.localScale = new Vector3(w, h, 1f);

            foreach (float x in new[] { -w * 0.5f - 0.3f, w * 0.5f + 0.3f })
            {
                var column = Model(DungeonDir + "column.fbx", x < 0f ? "Column_L" : "Column_R", root.transform, h + 0.3f, dungeon, out _);
                if (column != null) column.localPosition += new Vector3(x, 0f, 0.55f);
            }

            var light = new GameObject("Glow").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(0f, h * 0.5f, -0.6f);
            light.type = LightType.Point;
            light.color = BloodLight;
            light.range = 6f;
            light.intensity = 3f;
            light.shadows = LightShadows.None;

            var exit = root.AddComponent<LevelExit>();
            SetRefs(exit, ("portal", portal.GetComponent<Renderer>()), ("portalLight", light));
            return root;
        }

        // ---------- Assets ----------

        static Material GetOrCreateDungeonMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(DungeonMaterialPath);
            if (mat != null) return mat; // keep team tweaks
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(DungeonDir + "dungeon_texture.png"));
            mat.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(mat, DungeonMaterialPath);
            return mat;
        }

        /// <summary>The Quaternius guns come without colors: paint their parts as wood, iron and blood red.</summary>
        internal static void PaintGun(GameObject model)
        {
            foreach (var r in model.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = r.sharedMaterials.Select(m => m.name switch
                {
                    "Wood" or "DarkWood" or "Material.001" or "Material.002" => GunMaterial("M_GunWood", new Color(0.3f, 0.13f, 0.06f), 0f),
                    "Bright Color" or "Material.003" => GunMaterial("M_GunBlood", new Color(0.55f, 0.02f, 0.03f), 0.3f),
                    "DarkColor" or "Material" or "Material.004" => GunMaterial("M_GunIron", new Color(0.3f, 0.3f, 0.34f), 0.6f),
                    _ => m, // already textured
                }).ToArray();
        }

        static Material GunMaterial(string name, Color color, float metallic)
        {
            string path = $"Assets/_Project/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        // ---------- Utils ----------

        /// <summary>
        /// Instantiates a model, scales it uniformly to <paramref name="height"/> and puts its base
        /// centred on the parent's origin. Returns null (and a warning) if the model is missing.
        /// </summary>
        static Transform Model(string path, string name, Transform parent, float height, Material material, out Bounds bounds)
        {
            bounds = default;
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
            {
                Debug.LogWarning($"[BloodyBullet] {path} missing, using a placeholder. Run 'git lfs pull'?");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            go.name = name;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;

            var b = LocalBounds(go, parent);
            if (b.size.y > 0.001f) go.transform.localScale *= height / b.size.y;
            b = LocalBounds(go, parent);
            go.transform.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z);

            if (material != null)
                foreach (var r in go.GetComponentsInChildren<Renderer>())
                    r.sharedMaterials = Enumerable.Repeat(material, r.sharedMaterials.Length).ToArray();
            bounds = LocalBounds(go, parent);
            return go.transform;
        }

        internal static Bounds LocalBounds(GameObject go, Transform space)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(Vector3.zero, Vector3.one);
            Bounds b = default;
            bool first = true;
            foreach (var r in renderers)
            {
                var wb = r.bounds;
                var lb = new Bounds(space.InverseTransformPoint(wb.center), wb.size); // props are built unrotated
                if (first) { b = lb; first = false; } else b.Encapsulate(lb);
            }
            return b;
        }

        static Transform Primitive(PrimitiveType type, string name, Transform parent, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<Renderer>();
            if (material != null) r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        static void Save(GameObject go, string path)
        {
            go.transform.position = Vector3.zero;
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        static void SetRefs(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in refs) so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
