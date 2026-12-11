using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using LycheeHarvest;

public static class BuildFarmBlockout
{
    private const string ScenePath = "Assets/Game/Scenes/Farm_Blockout.unity";
    private const string GeometryPath = "Assets/Game/Art/Blockout/LycheeFarm_Blockout_v04_Geometry.fbx";
    private const string CollisionPath = "Assets/Game/Art/Blockout/LycheeFarm_Blockout_v04_Collision.fbx";
    private const string TreeModelPath = "Assets/Art/Models/SM_LycheeTree_Prototype.fbx";
    private const string TreePrefabPath = "Assets/Game/Prefabs/Environment/PF_LycheeTree_Prototype.prefab";
    private const string MaterialFolder = "Assets/Game/Materials";

    public static string Build()
    {
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Farm_Blockout";

        var geometryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GeometryPath);
        var collisionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CollisionPath);
        if (geometryPrefab == null || collisionPrefab == null)
            throw new InvalidOperationException("Blockout FBX assets have not finished importing.");

        var materials = CreateMaterials();
        var geometry = PrefabUtility.InstantiatePrefab(geometryPrefab) as GameObject;
        geometry.name = "ENV_Blockout_Geometry";
        geometry.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        PrefabUtility.UnpackPrefabInstance(geometry, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        ApplyMaterials(geometry, materials);
        ReplacePlaceholderTrees(geometry, materials);
        MarkStatic(geometry);

        var collision = PrefabUtility.InstantiatePrefab(collisionPrefab) as GameObject;
        collision.name = "COL_Blockout";
        collision.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        PrefabUtility.UnpackPrefabInstance(collision, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        ConfigureCollision(collision);

        CreateLightingAndVolume();
        CreateHarvestPrototype(materials);
        new GameObject("SYS_HarvestGameLoop").AddComponent<HarvestGameLoop>();
        CreatePlayer();
        CreateCrosshair();

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Palette.MorningSky;
        RenderSettings.ambientEquatorColor = new Color(0.48f, 0.55f, 0.48f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.19f, 0.14f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.61f, 0.70f, 0.69f);
        RenderSettings.fogStartDistance = 32f;
        RenderSettings.fogEndDistance = 75f;
        RenderSettings.skybox = CreateSkybox();

        QualitySettings.SetQualityLevel(0, true);
        QualitySettings.shadowDistance = 55f;
        Application.targetFrameRate = 60;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return $"Built {ScenePath}; renderers={geometry.GetComponentsInChildren<Renderer>(true).Length}; colliders={collision.GetComponentsInChildren<Collider>(true).Length}";
    }

    private static Dictionary<string, Material> CreateMaterials()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("URP Lit shader not found.");
        var map = new Dictionary<string, Color>
        {
            ["Grass"] = Palette.WetGrass, ["Leaf"] = Palette.DeepLeaf, ["LeafMid"] = Palette.MidLeaf,
            ["LeafYoung"] = Palette.YoungLeaf, ["Fruit"] = Palette.Lychee,
            ["Soil"] = Palette.WarmSoil, ["Roof"] = Palette.Terracotta, ["Wood"] = Palette.Bamboo,
            ["WoodDark"] = new Color(0.28f, 0.14f, 0.07f),
            ["Metal"] = Palette.MossMetal, ["Cream"] = Palette.AgedCream, ["Concrete"] = new Color(0.55f,0.57f,0.52f),
            ["Water"] = new Color(0.27f,0.58f,0.66f)
        };
        var result = new Dictionary<string, Material>();
        foreach (var pair in map)
        {
            string path = $"{MaterialFolder}/M_Blockout_{pair.Key}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = $"M_Blockout_{pair.Key}" };
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.SetColor("_BaseColor", pair.Value);
            material.SetFloat("_Smoothness", pair.Key == "Water" ? 0.6f : 0.18f);
            material.SetFloat("_Metallic", pair.Key == "Metal" ? 0.25f : 0f);
            result[pair.Key] = material;
        }
        return result;
    }

    private static void ApplyMaterials(GameObject root, Dictionary<string, Material> m)
    {
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            string n = renderer.gameObject.name.ToLowerInvariant();
            Material material = m["Cream"];
            if (n.Contains("ground") || n.Contains("grass")) material = m["Grass"];
            else if (n.Contains("canopy")) material = m["Leaf"];
            else if (n.Contains("fruit")) material = m["Fruit"];
            else if (n.Contains("path") || n.Contains("soil") || n.Contains("road")) material = m["Soil"];
            else if (n.Contains("roof")) material = m["Roof"];
            else if (n.Contains("trunk") || n.Contains("table") || n.Contains("post") || n.Contains("beam") || n.Contains("door")) material = m["Wood"];
            else if (n.Contains("tank") || n.Contains("scale") || n.Contains("vehicle")) material = m["Metal"];
            else if (n.Contains("floor") || n.Contains("platform") || n.Contains("porch")) material = m["Concrete"];
            renderer.sharedMaterial = material;
        }
    }

    private static void ReplacePlaceholderTrees(GameObject geometry, Dictionary<string, Material> materials)
    {
        var anchors = geometry.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("SM_Tree_", StringComparison.Ordinal) && t.name.EndsWith("_Trunk", StringComparison.Ordinal))
            .OrderBy(t => t.name, StringComparer.Ordinal)
            .ToArray();
        if (anchors.Length == 0)
            throw new InvalidOperationException("No tree anchors were found in the blockout geometry.");

        foreach (var renderer in geometry.GetComponentsInChildren<Renderer>(true))
            if (renderer.name.StartsWith("SM_Tree_", StringComparison.Ordinal)) renderer.enabled = false;

        var treePrefab = CreateLycheeTreePrefab(materials);
        var treeRoot = new GameObject("ENV_LycheeTrees_Prototype");
        treeRoot.transform.SetParent(geometry.transform, false);
        for (int i = 0; i < anchors.Length; i++)
        {
            var tree = PrefabUtility.InstantiatePrefab(treePrefab, treeRoot.transform) as GameObject;
            tree.name = $"PF_LycheeTree_{i + 1:00}";
            tree.transform.position = new Vector3(anchors[i].position.x, 0f, anchors[i].position.z);
            tree.transform.rotation = Quaternion.Euler(0f, (i * 47f) % 360f, 0f);
            float scale = 0.92f + (i % 4) * 0.045f;
            tree.transform.localScale = Vector3.one * scale;
            MarkStatic(tree);
        }
    }

    private static GameObject CreateLycheeTreePrefab(Dictionary<string, Material> materials)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(TreeModelPath);
        if (model == null)
            throw new InvalidOperationException($"Lychee tree FBX has not finished importing: {TreeModelPath}");

        string folder = System.IO.Path.GetDirectoryName(TreePrefabPath).Replace('\\', '/');
        if (!AssetDatabase.IsValidFolder("Assets/Game/Prefabs")) AssetDatabase.CreateFolder("Assets/Game", "Prefabs");
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Game/Prefabs", "Environment");

        var root = new GameObject("PF_LycheeTree_Prototype");
        var instance = PrefabUtility.InstantiatePrefab(model, root.transform) as GameObject;
        instance.name = "SM_LycheeTree_Prototype";
        PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            string n = renderer.name.ToLowerInvariant();
            if (n.Contains("canopy"))
            {
                int variant = renderer.transform.GetSiblingIndex() % 3;
                renderer.sharedMaterial = variant == 0 ? materials["Leaf"] : variant == 1 ? materials["LeafMid"] : materials["LeafYoung"];
            }
            else if (n.Contains("fruit_")) renderer.sharedMaterial = materials["Fruit"];
            else if (n.Contains("stem")) renderer.sharedMaterial = materials["Leaf"];
            else renderer.sharedMaterial = materials["WoodDark"];
        }
        var trunkCollider = root.AddComponent<CapsuleCollider>();
        trunkCollider.center = new Vector3(0f, 1.15f, 0f);
        trunkCollider.radius = 0.34f;
        trunkCollider.height = 2.3f;
        trunkCollider.direction = 1;
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, TreePrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    private static void ConfigureCollision(GameObject root)
    {
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true)) renderer.enabled = false;
        foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var box = filter.gameObject.GetComponent<BoxCollider>();
            if (box == null) box = filter.gameObject.AddComponent<BoxCollider>();
            box.center = filter.sharedMesh.bounds.center;
            box.size = filter.sharedMesh.bounds.size;
            filter.gameObject.isStatic = true;
        }
    }

    private static void CreateLightingAndVolume()
    {
        var sunObject = new GameObject("LGT_MorningSun");
        var sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = Palette.Sunlight;
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sunObject.transform.rotation = Quaternion.Euler(42f, -38f, 0f);
        RenderSettings.sun = sun;

        var volumeObject = new GameObject("PP_GlobalVolume");
        var volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        const string profilePath = "Assets/Game/Settings/Farm_Blockout_Volume.asset";
        if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) != null) AssetDatabase.DeleteAsset(profilePath);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, profilePath);
        volume.sharedProfile = profile;
        var tone = profile.Add<Tonemapping>(true); tone.mode.Override(TonemappingMode.ACES);
        var bloom = profile.Add<Bloom>(true); bloom.intensity.Override(0.3f); bloom.threshold.Override(1.1f);
        var vignette = profile.Add<Vignette>(true); vignette.intensity.Override(0.21f);
        var color = profile.Add<ColorAdjustments>(true); color.saturation.Override(8f); color.contrast.Override(5f);
    }

    private static void CreatePlayer()
    {
        var player = new GameObject("Player_FirstPerson");
        player.transform.position = new Vector3(0f, 0.05f, 20f);
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        var character = player.AddComponent<CharacterController>();
        character.height = 1.8f; character.radius = 0.32f; character.center = new Vector3(0f, 0.9f, 0f); character.stepOffset = 0.35f;

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f; camera.nearClipPlane = 0.08f; camera.farClipPlane = 120f; camera.allowHDR = true;
        var cameraData = camera.GetUniversalAdditionalCameraData();
        cameraData.renderPostProcessing = true;
        cameraData.renderShadows = true;
        player.AddComponent<HarvestInventory>();
        player.AddComponent<PlayerInteractor>();
        player.AddComponent<BranchCarryController>();
        player.AddComponent<FirstPersonController>();
    }

    private static void CreateCrosshair()
    {
        var canvasObject = new GameObject("UI_HUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();
        var cross = new GameObject("Crosshair");
        cross.transform.SetParent(canvasObject.transform, false);
        var rect = cross.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(6f, 6f);
        var image = cross.AddComponent<Image>();
        image.color = new Color(Palette.AgedCream.r, Palette.AgedCream.g, Palette.AgedCream.b, 0.9f);

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var status = CreateHudText("Status", canvasObject.transform, font, 24, TextAnchor.UpperCenter);
        status.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        status.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        status.rectTransform.pivot = new Vector2(0.5f, 1f);
        status.rectTransform.anchoredPosition = new Vector2(0f, -70f);
        status.rectTransform.sizeDelta = new Vector2(1100f, 100f);
        var prompt = CreateHudText("Prompt", canvasObject.transform, font, 28, TextAnchor.MiddleCenter);
        prompt.rectTransform.anchorMin = prompt.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        prompt.rectTransform.anchoredPosition = new Vector2(0f, -85f);
        prompt.rectTransform.sizeDelta = new Vector2(700f, 60f);
        canvasObject.AddComponent<HarvestHUD>().Initialize(status, prompt);
    }

    private static Text CreateHudText(string name, Transform parent, Font font, int size, TextAnchor alignment)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = Palette.AgedCream;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.08f, 0.12f, 0.10f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    private static void CreateHarvestPrototype(Dictionary<string, Material> materials)
    {
        var root = new GameObject("GAMEPLAY_HarvestPrototype");
        var branch = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        branch.name = "INT_HarvestableBranch_01";
        branch.transform.SetParent(root.transform);
        branch.transform.position = new Vector3(8f, 1.67f, 14f);
        branch.transform.localScale = new Vector3(0.10f, 0.75f, 0.10f);
        branch.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        branch.GetComponent<Renderer>().sharedMaterial = materials["Wood"];
        branch.AddComponent<HarvestableBranch>();
        for (int i = 0; i < 3; i++)
        {
            var fruit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fruit.name = $"Lychee_{i + 1}";
            fruit.transform.SetParent(branch.transform);
            fruit.transform.localPosition = new Vector3(0.45f + i * 0.35f, 0.7f + (i % 2) * 0.25f, 0f);
            fruit.transform.localScale = Vector3.one * 1.8f;
            fruit.GetComponent<Renderer>().sharedMaterial = materials["Fruit"];
            UnityEngine.Object.DestroyImmediate(fruit.GetComponent<Collider>());
        }
        var extraPositions = new[]
        {
            new Vector3(15f, 1.75f, 14f), new Vector3(22f, 1.70f, 14f),
            new Vector3(8f, 1.67f, 5f), new Vector3(15f, 1.75f, 5f), new Vector3(22f, 1.70f, 5f)
        };
        for (int i = 0; i < extraPositions.Length; i++)
        {
            var extra = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            extra.name = $"INT_HarvestableBranch_{i + 2:00}";
            extra.transform.SetParent(root.transform);
            extra.transform.position = extraPositions[i];
            extra.transform.localScale = new Vector3(0.10f, 0.75f, 0.10f);
            extra.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            extra.GetComponent<Renderer>().sharedMaterial = materials["Wood"];
            extra.AddComponent<HarvestableBranch>();
        }
        CreateStation(root.transform, "INT_StripLeaves", new Vector3(-9f, 0.55f, 4f), new Vector3(2.2f, 1.1f, 1.2f), materials["Wood"], WorkStationType.StripLeaves);
        CreateStation(root.transform, "INT_Pack", new Vector3(-10f, 0.55f, 0f), new Vector3(2.2f, 1.1f, 1.2f), materials["Cream"], WorkStationType.Pack);
        CreateStation(root.transform, "INT_Sell", new Vector3(-14f, 0.75f, 3f), new Vector3(1.4f, 1.5f, 1.4f), materials["Metal"], WorkStationType.Sell);
    }

    private static void CreateStation(Transform parent, string name, Vector3 position, Vector3 scale, Material material, WorkStationType type)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        go.AddComponent<HarvestWorkStation>().StationType = type;
    }

    private static Material CreateSkybox()
    {
        const string path = "Assets/Game/Materials/M_MorningSky.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky == null)
        {
            var shader = Shader.Find("Skybox/Procedural");
            if (shader == null) return null;
            sky = new Material(shader) { name = "M_MorningSky" };
            AssetDatabase.CreateAsset(sky, path);
        }
        sky.SetColor("_SkyTint", Palette.MorningSky);
        sky.SetColor("_GroundColor", new Color(0.31f,0.28f,0.21f));
        sky.SetFloat("_AtmosphereThickness", 0.85f);
        sky.SetFloat("_Exposure", 0.85f);
        return sky;
    }

    private static void MarkStatic(GameObject root)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = true;
    }
}
