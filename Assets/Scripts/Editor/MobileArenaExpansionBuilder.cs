#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class MobileArenaExpansionBuilder
{
    private const string RootName = "ArenaVisual_MobileExpansion";
    private const string MatFolder = "Assets/Materials/GeneratedArena";

    [MenuItem("Tools/Mafia Auto Battler/Arena/Build Mobile Full Screen Expansion")]
    public static void BuildMobileExpansion()
    {
        EnsureMaterialFolder();
        CreateMaterials();

        DeleteOld(RootName);

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Mobile Arena Expansion");

        HideOldBoardVisualOnly();

        BuildFullScreenBackdrop(root.transform);
        BuildOuterFloatingBase(root.transform);
        BuildFarMountains(root.transform);
        BuildLeftFestivalArea(root.transform);
        BuildRightFestivalArea(root.transform);
        BuildBottomUIBridge(root.transform);
        BuildFloatingLanterns(root.transform);
        BuildPetalsAndSparkles(root.transform);
        BuildDragonSpirits(root.transform);

        SetupMainCameraForMobile();

        Selection.activeGameObject = root;
        EditorGUIUtility.PingObject(root);

        Debug.Log("[MobileArenaExpansionBuilder] Đã build background/mobile arena mở rộng.");
    }

    // =========================
    // FIX MÀU HỒNG BOARD CŨ
    // =========================

    private static void HideOldBoardVisualOnly()
    {
        GameObject board = GameObject.Find("Board");

        if (board == null)
        {
            Debug.LogWarning("[MobileArenaExpansionBuilder] Không tìm thấy object Board.");
            return;
        }

        MeshRenderer renderer = board.GetComponent<MeshRenderer>();

        if (renderer != null)
        {
            renderer.enabled = false;
            Debug.Log("[MobileArenaExpansionBuilder] Đã ẩn MeshRenderer của Board, collider vẫn giữ.");
        }
    }

    // =========================
    // CAMERA
    // =========================

    private static void SetupMainCameraForMobile()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogWarning("[MobileArenaExpansionBuilder] Không tìm thấy Main Camera.");
            return;
        }

        cam.orthographic = true;
        cam.orthographicSize = 4.65f;
        cam.transform.position = new Vector3(0f, 7.8f, -7.2f);
        cam.transform.rotation = Quaternion.Euler(48f, 0f, 0f);

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Hex("#1B1C3A");

        Debug.Log("[MobileArenaExpansionBuilder] Đã chỉnh camera kiểu mobile/isometric.");
    }

    // =========================
    // BACKDROP FULL SCREEN
    // =========================

    private static void BuildFullScreenBackdrop(Transform parent)
    {
        GameObject root = new GameObject("FullScreen_Backdrop");
        root.transform.SetParent(parent, false);

        Cube("NightSky_Back", root.transform,
            new Vector3(0f, -0.65f, 1.6f),
            Vector3.zero,
            new Vector3(16.5f, 0.12f, 10.5f),
            "Mat_Mobile_NightSky");

        Cube("PurpleGlow_Center", root.transform,
            new Vector3(0f, -0.58f, 0.6f),
            Vector3.zero,
            new Vector3(11.0f, 0.04f, 5.8f),
            "Mat_Mobile_PurpleGlow");

        Cube("CityGlow_Left", root.transform,
            new Vector3(-6.6f, -0.52f, -1.8f),
            Vector3.zero,
            new Vector3(2.6f, 0.04f, 3.2f),
            "Mat_Mobile_OrangeGlow");

        Cube("CityGlow_Right", root.transform,
            new Vector3(6.6f, -0.52f, -1.8f),
            Vector3.zero,
            new Vector3(2.6f, 0.04f, 3.2f),
            "Mat_Mobile_OrangeGlow");
    }

    private static void BuildOuterFloatingBase(Transform parent)
    {
        GameObject root = new GameObject("Outer_Floating_Base");
        root.transform.SetParent(parent, false);

        Cube("Outer_Base_Main", root.transform,
            new Vector3(0f, -0.35f, 0.15f),
            Vector3.zero,
            new Vector3(11.8f, 0.35f, 7.2f),
            "Mat_Mobile_StoneDark");

        Cube("Outer_Base_Shadow", root.transform,
            new Vector3(0f, -0.72f, 0.3f),
            Vector3.zero,
            new Vector3(12.4f, 0.28f, 7.7f),
            "Mat_Mobile_DeepShadow");

        Cube("Top_Walkway", root.transform,
            new Vector3(0f, 0.04f, 3.05f),
            Vector3.zero,
            new Vector3(10.8f, 0.18f, 0.75f),
            "Mat_Mobile_StoneTrim");

        Cube("Bottom_Walkway", root.transform,
            new Vector3(0f, 0.03f, -3.15f),
            Vector3.zero,
            new Vector3(10.8f, 0.18f, 0.65f),
            "Mat_Mobile_StoneTrim");

        Cube("Left_Walkway", root.transform,
            new Vector3(-5.45f, 0.04f, 0f),
            Vector3.zero,
            new Vector3(0.75f, 0.18f, 5.8f),
            "Mat_Mobile_StoneTrim");

        Cube("Right_Walkway", root.transform,
            new Vector3(5.45f, 0.04f, 0f),
            Vector3.zero,
            new Vector3(0.75f, 0.18f, 5.8f),
            "Mat_Mobile_StoneTrim");
    }

    private static void BuildFarMountains(Transform parent)
    {
        GameObject root = new GameObject("Far_Mountains");
        root.transform.SetParent(parent, false);

        for (int i = 0; i < 9; i++)
        {
            float x = -7.2f + i * 1.8f;
            float z = 4.55f + (i % 2) * 0.25f;
            float h = 0.55f + (i % 3) * 0.25f;

            Cube("Mountain_" + i, root.transform,
                new Vector3(x, -0.30f, z),
                new Vector3(0f, 0f, 45f),
                new Vector3(1.1f, h, 1.1f),
                i % 2 == 0 ? "Mat_Mobile_MountainA" : "Mat_Mobile_MountainB");
        }
    }

    // =========================
    // LEFT / RIGHT DECOR
    // =========================

    private static void BuildLeftFestivalArea(Transform parent)
    {
        GameObject root = new GameObject("Left_Festival_Area");
        root.transform.SetParent(parent, false);

        Cube("Left_Tower_Base", root.transform,
            new Vector3(-6.25f, 0.25f, 2.25f),
            new Vector3(0f, 0f, -12f),
            new Vector3(1.3f, 0.38f, 1.25f),
            "Mat_Mobile_Wood");

        Cube("Left_Tower_Roof", root.transform,
            new Vector3(-6.25f, 0.70f, 2.25f),
            new Vector3(0f, 0f, -12f),
            new Vector3(1.55f, 0.22f, 1.05f),
            "Mat_Mobile_RoofBlue");

        Cylinder("Big_Drum", root.transform,
            new Vector3(-6.25f, 1.05f, 2.15f),
            new Vector3(90f, 0f, 0f),
            new Vector3(0.45f, 0.34f, 0.45f),
            "Mat_Mobile_DrumRed");

        Cylinder("Drum_Face", root.transform,
            new Vector3(-6.25f, 1.05f, 1.78f),
            new Vector3(90f, 0f, 0f),
            new Vector3(0.36f, 0.04f, 0.36f),
            "Mat_Mobile_Gold");

        BuildLantern(root.transform, "Left_Lantern_A", new Vector3(-6.95f, 0.62f, 1.55f), 0.20f);
        BuildLantern(root.transform, "Left_Lantern_B", new Vector3(-5.55f, 0.62f, 1.55f), 0.20f);

        for (int i = 0; i < 5; i++)
        {
            Cylinder("Left_DrumSmall_" + i, root.transform,
                new Vector3(-6.85f, 0.15f, -1.8f + i * 0.55f),
                new Vector3(90f, 0f, 0f),
                new Vector3(0.22f, 0.12f, 0.22f),
                "Mat_Mobile_DrumRed");
        }
    }

    private static void BuildRightFestivalArea(Transform parent)
    {
        GameObject root = new GameObject("Right_Festival_Area");
        root.transform.SetParent(parent, false);

        Cube("Right_House_Base", root.transform,
            new Vector3(6.25f, 0.20f, 1.55f),
            new Vector3(0f, 0f, 12f),
            new Vector3(1.45f, 0.42f, 1.4f),
            "Mat_Mobile_Red");

        Cube("Right_House_Roof", root.transform,
            new Vector3(6.15f, 0.66f, 1.55f),
            new Vector3(0f, 0f, 12f),
            new Vector3(1.6f, 0.22f, 1.05f),
            "Mat_Mobile_RoofBlue");

        Cube("Right_Bridge", root.transform,
            new Vector3(5.85f, 0.10f, -1.35f),
            new Vector3(0f, 0f, 18f),
            new Vector3(1.15f, 0.20f, 2.6f),
            "Mat_Mobile_Wood");

        for (int i = 0; i < 6; i++)
        {
            Cube("Firework_" + i, root.transform,
                new Vector3(6.05f + (i % 2) * 0.45f, 0.30f + i * 0.05f, -2.55f + i * 0.28f),
                new Vector3(0f, 0f, 20f),
                new Vector3(0.08f, 0.35f, 0.08f),
                i % 2 == 0 ? "Mat_Mobile_Gold" : "Mat_Mobile_Red");
        }

        BuildLantern(root.transform, "Right_Lantern_A", new Vector3(5.50f, 0.62f, 2.45f), 0.20f);
        BuildLantern(root.transform, "Right_Lantern_B", new Vector3(6.85f, 0.62f, 2.10f), 0.20f);
    }

    private static void BuildBottomUIBridge(Transform parent)
    {
        GameObject root = new GameObject("Bottom_Bridge_And_Roof");
        root.transform.SetParent(parent, false);

        Cube("Bottom_Roof_Main", root.transform,
            new Vector3(0f, 0.16f, -3.78f),
            Vector3.zero,
            new Vector3(3.4f, 0.24f, 0.78f),
            "Mat_Mobile_RoofBlue");

        Cube("Bottom_Roof_Ridge", root.transform,
            new Vector3(0f, 0.35f, -3.78f),
            Vector3.zero,
            new Vector3(3.1f, 0.12f, 0.24f),
            "Mat_Mobile_RoofDeep");

        for (int i = 0; i < 6; i++)
        {
            BuildLantern(root.transform, "Bottom_Lantern_" + i,
                new Vector3(-2.2f + i * 0.88f, 0.10f, -3.28f),
                0.13f);
        }
    }

    // =========================
    // FLOATING DECOR
    // =========================

    private static void BuildFloatingLanterns(Transform parent)
    {
        GameObject root = new GameObject("Floating_Lanterns");
        root.transform.SetParent(parent, false);

        Vector3[] positions =
        {
            new Vector3(-4.7f, 1.05f, 3.45f),
            new Vector3(-2.2f, 1.18f, 3.65f),
            new Vector3(0.2f, 1.05f, 3.55f),
            new Vector3(2.6f, 1.20f, 3.6f),
            new Vector3(4.8f, 1.08f, 3.35f),

            new Vector3(-6.7f, 0.90f, -1.7f),
            new Vector3(6.6f, 0.95f, -1.5f),
            new Vector3(-5.7f, 1.20f, 0.8f),
            new Vector3(5.8f, 1.18f, 0.5f),
        };

        for (int i = 0; i < positions.Length; i++)
        {
            BuildLantern(root.transform, "Floating_Lantern_" + i, positions[i], 0.16f);
        }
    }

    private static void BuildPetalsAndSparkles(Transform parent)
    {
        GameObject root = new GameObject("Petals_And_Sparkles");
        root.transform.SetParent(parent, false);

        for (int i = 0; i < 70; i++)
        {
            float x = RandomRangeStable(i, -7.4f, 7.4f);
            float z = RandomRangeStable(i + 200, -3.9f, 4.2f);
            float y = RandomRangeStable(i + 400, 0.45f, 1.35f);

            string mat = i % 3 == 0 ? "Mat_Mobile_PetalPink" :
                         i % 3 == 1 ? "Mat_Mobile_GoldGlow" :
                                      "Mat_Mobile_OrangeGlow";

            Cube("Floating_Petal_" + i, root.transform,
                new Vector3(x, y, z),
                new Vector3(0f, RandomRangeStable(i + 800, 0f, 180f), RandomRangeStable(i + 900, -30f, 30f)),
                new Vector3(0.08f, 0.018f, 0.035f),
                mat);
        }
    }

    private static void BuildDragonSpirits(Transform parent)
    {
        GameObject root = new GameObject("Dragon_Spirits");
        root.transform.SetParent(parent, false);

        BuildMiniDragon(root.transform, "Pink_Dragon_Left", new Vector3(-7.1f, 1.45f, 2.6f), "Mat_Mobile_PinkGlow", 1.0f, 25f);
        BuildMiniDragon(root.transform, "Green_Dragon_Right", new Vector3(7.1f, 1.40f, 2.6f), "Mat_Mobile_GreenGlow", 1.0f, -25f);
        BuildMiniDragon(root.transform, "Blue_Spirit_BottomLeft", new Vector3(-5.5f, 0.65f, -3.55f), "Mat_Mobile_BlueGlow", 0.55f, 0f);
        BuildMiniDragon(root.transform, "Orange_Spirit_Bottom", new Vector3(-3.7f, 0.62f, -3.65f), "Mat_Mobile_OrangeGlow", 0.50f, 0f);
    }

    private static void BuildMiniDragon(Transform parent, string name, Vector3 pos, string mat, float scale, float yRot)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = pos;
        root.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
        root.transform.localScale = Vector3.one * scale;

        for (int i = 0; i < 8; i++)
        {
            float t = i / 7f;
            float x = Mathf.Cos(t * Mathf.PI * 1.5f) * 0.25f + i * 0.12f;
            float z = Mathf.Sin(t * Mathf.PI * 1.5f) * 0.20f;

            Sphere("Body_" + i, root.transform,
                new Vector3(x, 0f, z),
                Vector3.zero,
                new Vector3(0.16f, 0.10f, 0.12f),
                mat);
        }

        Sphere("Head", root.transform,
            new Vector3(1.05f, 0.05f, 0.02f),
            Vector3.zero,
            new Vector3(0.25f, 0.16f, 0.18f),
            mat);

        Cube("Horn_L", root.transform,
            new Vector3(1.0f, 0.18f, 0.10f),
            new Vector3(0f, 25f, 25f),
            new Vector3(0.05f, 0.05f, 0.25f),
            "Mat_Mobile_Gold");

        Cube("Horn_R", root.transform,
            new Vector3(1.0f, 0.18f, -0.10f),
            new Vector3(0f, -25f, -25f),
            new Vector3(0.05f, 0.05f, 0.25f),
            "Mat_Mobile_Gold");
    }

    private static void BuildLantern(Transform parent, string name, Vector3 pos, float size)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = pos;

        Cube("String", root.transform,
            new Vector3(0f, size * 0.85f, 0f),
            Vector3.zero,
            new Vector3(size * 0.10f, size * 0.55f, size * 0.10f),
            "Mat_Mobile_Gold");

        Sphere("Body", root.transform,
            Vector3.zero,
            Vector3.zero,
            new Vector3(size * 0.85f, size * 1.10f, size * 0.85f),
            "Mat_Mobile_LanternGlow");

        Cube("TopCap", root.transform,
            new Vector3(0f, size * 0.65f, 0f),
            Vector3.zero,
            new Vector3(size * 0.75f, size * 0.15f, size * 0.75f),
            "Mat_Mobile_Gold");

        Cube("BottomCap", root.transform,
            new Vector3(0f, -size * 0.65f, 0f),
            Vector3.zero,
            new Vector3(size * 0.65f, size * 0.12f, size * 0.65f),
            "Mat_Mobile_Gold");

        Cube("Tassel", root.transform,
            new Vector3(0f, -size * 1.05f, 0f),
            Vector3.zero,
            new Vector3(size * 0.16f, size * 0.55f, size * 0.16f),
            "Mat_Mobile_Red");
    }

    // =========================
    // MATERIALS
    // =========================

    private static void CreateMaterials()
    {
        Mat("Mat_Mobile_NightSky", "#18224A");
        Mat("Mat_Mobile_PurpleGlow", "#4A1F73");
        Mat("Mat_Mobile_OrangeGlow", "#FF8A2A", "#FF7A1F", 1.4f);
        Mat("Mat_Mobile_GoldGlow", "#FFD66B", "#FFD66B", 1.3f);

        Mat("Mat_Mobile_StoneDark", "#3A3038");
        Mat("Mat_Mobile_StoneTrim", "#6D5A58");
        Mat("Mat_Mobile_DeepShadow", "#15131D");

        Mat("Mat_Mobile_MountainA", "#35446D");
        Mat("Mat_Mobile_MountainB", "#27375F");

        Mat("Mat_Mobile_Wood", "#6B3A2A");
        Mat("Mat_Mobile_DarkWood", "#4A251C");
        Mat("Mat_Mobile_Red", "#C94B3D");
        Mat("Mat_Mobile_RoofBlue", "#355D8F");
        Mat("Mat_Mobile_RoofDeep", "#203E68");
        Mat("Mat_Mobile_Gold", "#FFD36A");
        Mat("Mat_Mobile_DrumRed", "#8E2D2F");

        Mat("Mat_Mobile_LanternGlow", "#FF9138", "#FF7A1F", 2.0f);
        Mat("Mat_Mobile_PetalPink", "#FF7AC8", "#FF7AC8", 1.2f);

        Mat("Mat_Mobile_PinkGlow", "#FF6EC7", "#FF6EC7", 1.5f);
        Mat("Mat_Mobile_GreenGlow", "#50F06A", "#50F06A", 1.4f);
        Mat("Mat_Mobile_BlueGlow", "#47B8FF", "#47B8FF", 1.4f);
    }

    private static void Mat(string name, string hex, string emissionHex = null, float emissionPower = 0f)
    {
        string path = MatFolder + "/" + name + ".mat";

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        Color color = Hex(hex);

        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", color);
        }

        if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", color);
        }

        mat.color = color;

        if (!string.IsNullOrEmpty(emissionHex) && emissionPower > 0f)
        {
            Color emission = Hex(emissionHex) * emissionPower;
            mat.EnableKeyword("_EMISSION");

            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emission);
            }
        }

        EditorUtility.SetDirty(mat);
    }

    // =========================
    // HELPERS
    // =========================

    private static void EnsureMaterialFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }

        if (!AssetDatabase.IsValidFolder(MatFolder))
        {
            AssetDatabase.CreateFolder("Assets/Materials", "GeneratedArena");
        }
    }

    private static void DeleteOld(string name)
    {
        GameObject old = GameObject.Find(name);

        if (old != null)
        {
            Undo.DestroyObjectImmediate(old);
        }
    }

    private static float RandomRangeStable(int seed, float min, float max)
    {
        float v = Mathf.Sin(seed * 12.9898f) * 43758.5453f;
        v = v - Mathf.Floor(v);
        return Mathf.Lerp(min, max, v);
    }

    private static Color Hex(string hex)
    {
        Color color;
        ColorUtility.TryParseHtmlString(hex, out color);
        return color;
    }

    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Setup(go, name, parent, pos, rot, scale, matName);
        return go;
    }

    private static GameObject Sphere(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Setup(go, name, parent, pos, rot, scale, matName);
        return go;
    }

    private static GameObject Cylinder(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Setup(go, name, parent, pos, rot, scale, matName);
        return go;
    }

    private static void Setup(GameObject go, string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = rot;
        go.transform.localScale = scale;

        Collider col = go.GetComponent<Collider>();
        if (col != null)
        {
            Object.DestroyImmediate(col);
        }

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/" + matName + ".mat");
        Renderer renderer = go.GetComponent<Renderer>();

        if (renderer != null && mat != null)
        {
            renderer.sharedMaterial = mat;
        }
    }
}
#endif