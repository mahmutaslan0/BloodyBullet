using BloodyBullet.Level;
using BloodyBullet.Pickups;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds a dungeon level from a text map. One letter = one 4x4 m cell, top row = far end.
    /// Each level is a subclass that only supplies its map and texts (see Levels.cs).
    /// </summary>
    public abstract class LevelBuilder
    {
        // space: rock   .: floor   P: player   g: ghoul   c: cultist   k: knight   h: shadow   M: boss
        // b: blood barrel   B: crates   o: pillar   A: altar   s: shotgun   r: repeater
        // K: key   D: locked door   X: exit   2/3: hints (the first hint is at P)
        protected abstract string SceneName { get; }
        protected abstract int Weapons { get; } // how many weapons the player already has
        protected abstract string[] Map { get; }
        protected abstract string[] Hints { get; }

        const float Cell = 4f;
        static Material dungeon;

        [MenuItem("BloodyBullet/Build Levels (Bolum 1-3)", priority = 1)]
        public static void BuildAll()
        {
            foreach (var level in new LevelBuilder[] { new Bolum3(), new Bolum2(), new Bolum1() }) level.Build();
            UIBuilder.BuildMainMenu(new Bolum3().BuildLevel); // ends with the menu open
        }

        void Build() =>
            GreyboxSceneBuilder.BuildScene($"Assets/_Project/Scenes/{SceneName}.unity", Find('P') + Vector3.up, Weapons, BuildLevel, Populate);

        int Columns => Map.Max(row => row.Length);
        char At(int x, int z) => z >= 0 && z < Map.Length && x >= 0 && x < Map[Map.Length - 1 - z].Length ? Map[Map.Length - 1 - z][x] : ' ';
        static Vector3 Pos(int x, int z) => new(x * Cell, 0f, z * Cell);

        Vector3 Find(char c)
        {
            Vector3 found = default;
            Each((x, z, cell) => { if (cell == c) found = Pos(x, z); });
            return found;
        }

        void Each(System.Action<int, int, char> visit)
        {
            for (int z = 0; z < Map.Length; z++)
                for (int x = 0; x < Columns; x++)
                    if (At(x, z) != ' ') visit(x, z, At(x, z));
        }

        // ---------- Static geometry (baked into the NavMesh) ----------

        internal Transform BuildLevel()
        {
            dungeon = AssetDatabase.LoadAssetAtPath<Material>(LevelPropsBuilder.DungeonMaterialPath);
            SetMood();
            var level = new GameObject("Level").transform;
            var size = new Vector3(Columns * Cell, 1f, Map.Length * Cell);
            Slab("Floor", level, size, -0.5f);
            Slab("Ceiling", null, size, 4.5f); // outside Level, so nothing is baked on top of it

            Each((x, z, c) =>
            {
                Part((x * 7 + z * 3) % 5 == 0 ? "floor_tile_large_rocks" : "floor_tile_large", level, Pos(x, z) + Vector3.down * 0.05f, 0f, false);
                Part("ceiling_tile", level, Pos(x, z) + Vector3.up * 4f, 0f, false);
                for (int side = 0; side < 4; side++) Wall(level, x, z, side);
                if (c == 'o')
                {
                    Part("pillar", level, Pos(x, z), 0f, true);
                    Torch(level, Pos(x, z) + Vector3.back * 0.5f, 180f);
                }
                if (c == 'B') Part("crates_stacked", level, Pos(x, z), 20f, true);
                if (c == 'A') GreyboxSceneBuilder.PlaceProp(LevelPropsBuilder.AltarPrefabPath, level, Pos(x, z), Quaternion.identity);
            });
            return level;
        }

        void Wall(Transform level, int x, int z, int side)
        {
            var rot = Quaternion.Euler(0f, side * 90f, 0f);
            Vector3 outward = rot * Vector3.forward, along = rot * Vector3.right;
            int ox = Mathf.RoundToInt(outward.x), oz = Mathf.RoundToInt(outward.z), ax = Mathf.RoundToInt(along.x), az = Mathf.RoundToInt(along.z);
            Vector3 edge = Pos(x, z) + outward * (Cell * 0.5f);
            float inward = side * 90f + 180f;

            if (At(x + ox, z + oz) == ' ')
            {
                Part((x + z) % 4 == 1 ? "wall_cracked" : "wall", level, edge, inward, true);
                if ((x + z) % 3 == 0) Torch(level, edge - outward * 0.5f, inward);
                else if ((x + z) % 3 == 1) Part("banner_patternA_red", level, edge, inward, false);
            }
            // A room corner sticking out into the floor: cover the joint of the two walls with a pillar.
            else if (At(x + ax, z + az) != ' ' && At(x + ox + ax, z + oz + az) == ' ' ||
                     At(x + ax, z + az) == ' ' && At(x + ox + ax, z + oz + az) != ' ')
                Part("pillar", level, edge + along * (Cell * 0.5f), 0f, true);
        }

        static void Torch(Transform level, Vector3 wallFace, float yaw)
        {
            var torch = Part("torch_mounted", level, wallFace + Vector3.up * 2.2f, yaw, false);
            var light = new GameObject("TorchLight").AddComponent<Light>();
            light.transform.SetParent(torch.transform, false);
            light.transform.localPosition = new Vector3(0f, 0.8f, 0.7f);
            light.color = new Color(1f, 0.55f, 0.25f);
            light.range = 14f;
            light.intensity = 14f;
        }

        static void SetMood()
        {
            Object.DestroyImmediate(GameObject.Find("Directional Light"));
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.34f, 0.4f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.05f, 0.02f, 0.03f);
            RenderSettings.fogStartDistance = 10f;
            RenderSettings.fogEndDistance = 55f;
        }

        static void Slab(string name, Transform parent, Vector3 size, float y)
        {
            var slab = GreyboxSceneBuilder.Box(name, parent, new Vector3(size.x - Cell, y * 2f, size.z - Cell) * 0.5f, size);
            Object.DestroyImmediate(slab.GetComponent<Renderer>()); // collision only, the tiles are the visuals
        }

        static GameObject Part(string model, Transform parent, Vector3 position, float yaw, bool solid)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(LevelPropsBuilder.DungeonDir + model + ".fbx"), parent);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            go.isStatic = true;
            go.GetComponent<Renderer>().sharedMaterial = dungeon;
            if (solid) go.AddComponent<BoxCollider>();
            return go;
        }

        // ---------- Gameplay objects (placed after the bake) ----------

        void Populate()
        {
            GameObject key = null, door = null;
            Each((x, z, c) =>
            {
                Vector3 p = Pos(x, z);
                GameObject Prop(string path, Vector3 offset) => GreyboxSceneBuilder.PlaceProp(path, null, p + offset, Quaternion.identity);
                switch (c)
                {
                    case 'g': GreyboxSceneBuilder.SpawnEnemies("Ghoul", p); break;
                    case 'c': GreyboxSceneBuilder.SpawnEnemies("Cultist", p); break;
                    case 'k': GreyboxSceneBuilder.SpawnEnemies("Knight", p); break;
                    case 'h': GreyboxSceneBuilder.SpawnEnemies("Shadow", p); break;
                    case 'M': GreyboxSceneBuilder.SpawnEnemies("Boss", p); break;
                    case 'b': Prop(LevelPropsBuilder.BarrelPath, Vector3.zero); break;
                    case 's': Prop(LevelPropsBuilder.ShotgunPickupPath, Vector3.up * 0.9f); break;
                    case 'r': Prop(LevelPropsBuilder.RepeaterPickupPath, Vector3.up * 0.9f); break;
                    case 'K': key = Prop(LevelPropsBuilder.KeyPickupPath, Vector3.up * 1.1f); break;
                    case 'D': door = Prop(LevelPropsBuilder.DoorPath, Vector3.zero); break;
                    case 'X': Prop(LevelPropsBuilder.ExitPrefabPath, Vector3.forward * 0.9f); break;
                    case 'P': Hint(p, 0); break;
                    case '2' or '3': Hint(p, c - '1'); break;
                }
            });
            if (key != null) GreyboxSceneBuilder.SetRef(key.GetComponent<KeyPickup>(), "door", door.GetComponent<LockedDoor>());
        }

        void Hint(Vector3 position, int index)
        {
            var go = new GameObject("Hint");
            go.transform.position = position + Vector3.up;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3f, 2f, 1f);
            LevelPropsBuilder.SetMessage(go.AddComponent<PlayerTrigger>(), Hints[index]);
        }
    }
}
