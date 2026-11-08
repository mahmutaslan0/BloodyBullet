using BloodyBullet.Pickups;
using BloodyBullet.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BloodyBullet.Editor
{
    /// <summary>
    /// Builds the first pass of particle prefabs (muzzle flash, impacts, death burst),
    /// the blood bolt projectile and the blood orb pickup. Menu: BloodyBullet > Build VFX Prefabs
    /// Re-running keeps asset GUIDs, so references in scenes and prefabs stay valid.
    /// Tweak the prefabs freely afterwards, but note that re-running overwrites them.
    /// </summary>
    public static class VFXBuilder
    {
        const string Dir = "Assets/_Project/VFX/";
        const string MatDir = Dir + "Materials/";

        public const string MuzzleFlashPath = Dir + "VFX_MuzzleFlash.prefab";
        public const string BloodSprayPath = Dir + "VFX_BloodSpray.prefab";
        public const string SurfaceImpactPath = Dir + "VFX_SurfaceImpact.prefab";
        public const string DeathBurstPath = Dir + "VFX_DeathBurst.prefab";
        public const string ProjectileImpactPath = Dir + "VFX_ProjectileImpact.prefab";
        public const string TracerPath = Dir + "Tracer_Blood.prefab";
        public const string ProjectilePath = "Assets/_Project/Prefabs/Projectile_BloodBolt.prefab";
        public const string OrbPath = "Assets/_Project/Prefabs/Pickup_BloodOrb.prefab";

        static Material additive, blood, glow;

        static readonly Color BloodRed = new(0.45f, 0.01f, 0.02f, 1f);
        static readonly Color BrightRed = new(1f, 0.12f, 0.08f, 1f);

        [MenuItem("BloodyBullet/Build VFX Prefabs", priority = 10)]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(MatDir.TrimEnd('/')))
                AssetDatabase.CreateFolder(Dir.TrimEnd('/'), "Materials");

            additive = ParticleMaterial(MatDir + "M_VFX_Additive.mat", isAdditive: true);
            blood = ParticleMaterial(MatDir + "M_VFX_Blood.mat", isAdditive: false);
            glow = GlowMaterial(MatDir + "M_VFX_Glow.mat");

            Save(MuzzleFlash(), MuzzleFlashPath);
            Save(BloodSpray(), BloodSprayPath);
            Save(SurfaceImpact(), SurfaceImpactPath);
            Save(DeathBurst(), DeathBurstPath);
            var impact = Save(ProjectileImpact(), ProjectileImpactPath);
            Save(Tracer(), TracerPath);
            Save(Projectile(impact), ProjectilePath);
            Save(Orb(), OrbPath);

            AssetDatabase.SaveAssets();
            Debug.Log("[BloodyBullet] VFX prefabs built in " + Dir);
        }

        // ---------- Effects ----------

        static GameObject MuzzleFlash()
        {
            var flash = System("VFX_MuzzleFlash", additive, null);
            var main = flash.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = 0.05f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.28f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = BrightRed;
            Burst(flash, 1, 1);
            flash.GetComponent<ParticleSystemRenderer>().alignment = ParticleSystemRenderSpace.View;
            var shape = flash.shape;
            shape.enabled = false;

            var sparks = System("Sparks", additive, flash.transform);
            var sm = sparks.main;
            sm.playOnAwake = false;
            sm.startLifetime = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            sm.startSpeed = new ParticleSystem.MinMaxCurve(6f, 11f);
            sm.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.03f);
            sm.startColor = new Color(1f, 0.35f, 0.2f);
            Burst(sparks, 4, 8);
            Cone(sparks, 12f, 0.01f);
            Stretch(sparks, 0.04f);
            return flash.gameObject;
        }

        static GameObject BloodSpray()
        {
            var drops = System("VFX_BloodSpray", blood, null);
            var main = drops.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
            main.startColor = BloodRed;
            main.gravityModifier = 1.3f;
            Burst(drops, 18, 28);
            Cone(drops, 35f, 0.05f);
            Stretch(drops, 0.06f);
            FadeOut(drops, BloodRed);
            Collide(drops);

            var mist = System("Mist", blood, drops.transform);
            var mm = mist.main;
            mm.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            mm.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1.2f);
            mm.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
            mm.startColor = new Color(0.6f, 0.02f, 0.03f, 0.6f);
            Burst(mist, 2, 4);
            Cone(mist, 40f, 0.05f);
            FadeOut(mist, new Color(0.6f, 0.02f, 0.03f, 0.6f));
            Grow(mist);
            return drops.gameObject;
        }

        static GameObject SurfaceImpact()
        {
            var sparks = System("VFX_SurfaceImpact", additive, null);
            var main = sparks.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.035f);
            main.startColor = new Color(1f, 0.45f, 0.25f);
            main.gravityModifier = 0.6f;
            Burst(sparks, 6, 10);
            Cone(sparks, 45f, 0.02f);
            Stretch(sparks, 0.04f);

            var dust = System("Dust", blood, sparks.transform);
            var dm = dust.main;
            dm.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
            dm.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 0.8f);
            dm.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
            var dustColor = new Color(0.55f, 0.5f, 0.45f, 0.5f);
            dm.startColor = dustColor;
            Burst(dust, 2, 4);
            Cone(dust, 30f, 0.05f);
            FadeOut(dust, dustColor);
            Grow(dust);
            return sparks.gameObject;
        }

        static GameObject DeathBurst()
        {
            var drops = System("VFX_DeathBurst", blood, null);
            var main = drops.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.12f);
            main.startColor = BloodRed;
            main.gravityModifier = 1.5f;
            Burst(drops, 40, 60);
            var shape = drops.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;
            Stretch(drops, 0.05f);
            FadeOut(drops, BloodRed);
            Collide(drops);

            var mist = System("Mist", blood, drops.transform);
            var mm = mist.main;
            mm.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1f);
            mm.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            mm.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            var mistColor = new Color(0.5f, 0.01f, 0.02f, 0.5f);
            mm.startColor = mistColor;
            Burst(mist, 5, 8);
            var ms = mist.shape;
            ms.shapeType = ParticleSystemShapeType.Sphere;
            ms.radius = 0.4f;
            FadeOut(mist, mistColor);
            Grow(mist);
            return drops.gameObject;
        }

        static GameObject ProjectileImpact()
        {
            var drops = System("VFX_ProjectileImpact", blood, null);
            var main = drops.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
            main.startColor = BloodRed;
            main.gravityModifier = 1f;
            Burst(drops, 15, 22);
            Cone(drops, 60f, 0.1f);
            Stretch(drops, 0.05f);
            FadeOut(drops, BloodRed);

            var flash = System("Flash", additive, drops.transform);
            var fm = flash.main;
            fm.startLifetime = 0.1f;
            fm.startSpeed = 0f;
            fm.startSize = 0.8f;
            fm.startColor = BrightRed;
            Burst(flash, 1, 1);
            var fs = flash.shape;
            fs.enabled = false;
            FadeOut(flash, BrightRed);
            return drops.gameObject;
        }

        static GameObject Tracer()
        {
            var go = new GameObject("Tracer_Blood");
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.widthMultiplier = 0.035f;
            line.widthCurve = new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(1f, 1f));
            line.numCapVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = additive;
            line.startColor = BrightRed;
            line.endColor = new Color(1f, 0.3f, 0.2f, 0.6f);
            go.AddComponent<BulletTracer>();
            return go;
        }

        static GameObject Projectile(GameObject impactPrefab)
        {
            var root = new GameObject("Projectile_BloodBolt");
            var col = root.AddComponent<SphereCollider>();
            col.radius = 0.2f;
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            GlowSphere(root.transform, 0.28f);

            var trail = System("Trail", additive, root.transform);
            var tm = trail.main;
            tm.loop = true;
            tm.duration = 1f;
            tm.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            tm.startSpeed = 0f;
            tm.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.25f);
            tm.startColor = BrightRed;
            var em = trail.emission;
            em.rateOverDistance = 25f;
            var ts = trail.shape;
            ts.shapeType = ParticleSystemShapeType.Sphere;
            ts.radius = 0.05f;
            FadeOut(trail, BrightRed);
            Shrink(trail);

            var proj = root.AddComponent<Projectile>();
            var so = new SerializedObject(proj);
            so.FindProperty("impactPrefab").objectReferenceValue = impactPrefab;
            so.FindProperty("trail").objectReferenceValue = trail;
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        static GameObject Orb()
        {
            var root = new GameObject("Pickup_BloodOrb");
            GlowSphere(root.transform, 0.14f);
            var trail = root.AddComponent<TrailRenderer>();
            trail.time = 0.25f;
            trail.widthMultiplier = 0.12f;
            trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
            trail.sharedMaterial = additive;
            trail.startColor = BrightRed;
            trail.endColor = new Color(0.6f, 0f, 0f, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            root.AddComponent<BloodOrb>();
            return root;
        }

        // ---------- Helpers ----------

        static ParticleSystem System(string name, Material mat, Transform parent)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.duration = 0.5f;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 200;

            var em = ps.emission;
            em.rateOverTime = 0f;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        static void Burst(ParticleSystem ps, int min, int max)
        {
            var em = ps.emission;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)min, (short)max) });
        }

        static void Cone(ParticleSystem ps, float angle, float radius)
        {
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = angle;
            shape.radius = radius;
        }

        static void Stretch(ParticleSystem ps, float velocityScale)
        {
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = velocityScale;
            r.lengthScale = 1.5f;
        }

        static void FadeOut(ParticleSystem ps, Color c)
        {
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);
        }

        static void Grow(ParticleSystem ps)
        {
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.4f));
        }

        static void Shrink(ParticleSystem ps)
        {
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        }

        static void Collide(ParticleSystem ps)
        {
            var c = ps.collision;
            c.enabled = true;
            c.type = ParticleSystemCollisionType.World;
            c.mode = ParticleSystemCollisionMode.Collision3D;
            c.quality = ParticleSystemCollisionQuality.Low;
            c.dampen = 0.6f;
            c.bounce = 0.1f;
            c.lifetimeLoss = 0.2f;
        }

        static void GlowSphere(Transform parent, float diameter)
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Core";
            Object.DestroyImmediate(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(parent, false);
            sphere.transform.localScale = Vector3.one * diameter;
            var r = sphere.GetComponent<MeshRenderer>();
            r.sharedMaterial = glow;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        static GameObject Save(GameObject go, string path)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        static Material ParticleMaterial(string path, bool isAdditive)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = mat == null;
            if (isNew) mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));

            mat.SetFloat("_Surface", 1f);                    // Transparent
            mat.SetFloat("_Blend", isAdditive ? 2f : 0f);    // 2 = Additive, 0 = Alpha
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)(isAdditive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha", (float)(isAdditive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            mat.SetColor("_BaseColor", isAdditive ? new Color(2f, 2f, 2f, 1f) : Color.white);

            var tex = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
            if (tex != null) mat.SetTexture("_BaseMap", tex);

            if (isNew) AssetDatabase.CreateAsset(mat, path);
            else EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material GlowMaterial(string path)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = mat == null;
            if (isNew) mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetColor("_BaseColor", new Color(4f, 0.25f, 0.15f, 1f));
            if (isNew) AssetDatabase.CreateAsset(mat, path);
            else EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
