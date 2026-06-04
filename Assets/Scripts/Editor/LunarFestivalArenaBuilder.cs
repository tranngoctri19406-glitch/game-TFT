#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LunarFestivalArenaBuilder
{
    private const string RootName = "ArenaVisual_LunarFestival";
    private const string MaterialFolder = "Assets/Materials/GeneratedArena";

    private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

    [MenuItem("Tools/Mafia Auto Battler/Arena/Build Lunar Festival Arena")]
    public static void BuildArena()
    {
        PrepareMaterials();

        GameObject old = GameObject.Find(RootName);
        if (old != null)
        {
            Undo.DestroyObjectImmediate(old);
        }

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Lunar Festival Arena");

        BuildMainBoard(root.transform);
        BuildGoldenFrame(root.transform);
        BuildGridTiles(root.transform);
        BuildDragonMedallion(root.transform);
        BuildCloudPatterns(root.transform);
        BuildBorderMotifs(root.transform);
        BuildOverflowOrnaments(root.transform);
        BuildSidePlatforms(root.transform);
        BuildBlueRoofs(root.transform);
        BuildLanterns(root.transform);
        BuildCornerDecorations(root.transform);
        BuildFrontGate(root.transform);

        int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
        if (ignoreRaycastLayer != -1)
        {
            SetLayerRecursively(root, ignoreRaycastLayer);
        }

        Selection.activeGameObject = root;
        EditorGUIUtility.PingObject(root);

        Debug.Log("[LunarFestivalArenaBuilder] Arena created successfully.");
    }

    // =========================
    // BUILD MAIN
    // =========================

    private static void BuildMainBoard(Transform parent)
    {
        GameObject root = new GameObject("Main_Board");
        root.transform.SetParent(parent, false);

        Cube("Base_Platform", root.transform,
            new Vector3(0f, -0.15f, 0f),
            Vector3.zero,
            new Vector3(10.4f, 0.35f, 7.4f),
            "Mat_Lunar_BasePurple");

        Cube("Stone_Frame", root.transform,
            new Vector3(0f, 0.02f, 0f),
            Vector3.zero,
            new Vector3(10.0f, 0.10f, 7.0f),
            "Mat_Lunar_Stone");

        Cube("Inner_Red_Bed", root.transform,
            new Vector3(0f, 0.04f, 0f),
            Vector3.zero,
            new Vector3(8.8f, 0.08f, 5.8f),
            "Mat_Lunar_Red");

        Plane("Main_Surface", root.transform,
            new Vector3(0f, 0.055f, 0f),
            Vector3.zero,
            new Vector3(0.82f, 1f, 0.52f),
            "Mat_Lunar_Cream");
    }

    private static void BuildGoldenFrame(Transform parent)
    {
        GameObject root = new GameObject("Golden_Frame");
        root.transform.SetParent(parent, false);

        // outer gold bars
        Cube("Top_Frame", root.transform,
            new Vector3(0f, 0.09f, 2.72f),
            Vector3.zero,
            new Vector3(8.55f, 0.08f, 0.18f),
            "Mat_Lunar_BrightGold");

        Cube("Bottom_Frame", root.transform,
            new Vector3(0f, 0.09f, -2.42f),
            Vector3.zero,
            new Vector3(8.55f, 0.08f, 0.18f),
            "Mat_Lunar_BrightGold");

        Cube("Left_Frame", root.transform,
            new Vector3(-4.18f, 0.09f, 0.15f),
            Vector3.zero,
            new Vector3(0.18f, 0.08f, 5.36f),
            "Mat_Lunar_BrightGold");

        Cube("Right_Frame", root.transform,
            new Vector3(4.18f, 0.09f, 0.15f),
            Vector3.zero,
            new Vector3(0.18f, 0.08f, 5.36f),
            "Mat_Lunar_BrightGold");

        // inner red trims
        Cube("Top_Trim", root.transform,
            new Vector3(0f, 0.10f, 2.55f),
            Vector3.zero,
            new Vector3(8.05f, 0.03f, 0.09f),
            "Mat_Lunar_DeepRed");

        Cube("Bottom_Trim", root.transform,
            new Vector3(0f, 0.10f, -2.25f),
            Vector3.zero,
            new Vector3(8.05f, 0.03f, 0.09f),
            "Mat_Lunar_DeepRed");

        Cube("Left_Trim", root.transform,
            new Vector3(-4.00f, 0.10f, 0.15f),
            Vector3.zero,
            new Vector3(0.08f, 0.03f, 4.90f),
            "Mat_Lunar_DeepRed");

        Cube("Right_Trim", root.transform,
            new Vector3(4.00f, 0.10f, 0.15f),
            Vector3.zero,
            new Vector3(0.08f, 0.03f, 4.90f),
            "Mat_Lunar_DeepRed");
    }

    private static void BuildGridTiles(Transform parent)
    {
        GameObject root = new GameObject("Decorative_Tiles");
        root.transform.SetParent(parent, false);

        int rows = 5;
        int cols = 8;

        float tileW = 0.95f;
        float tileH = 0.52f;
        float startX = -3.32f;
        float startZ = 1.78f;

        for (int r = 0; r < rows; r++)
        {
            bool offset = r % 2 == 1;
            float rowOffset = offset ? tileW * 0.5f : 0f;

            for (int c = 0; c < cols; c++)
            {
                float x = startX + c * tileW + rowOffset;
                float z = startZ - r * tileH;

                if (x > 3.55f) continue;

                string mat = ((r + c) % 2 == 0) ? "Mat_Lunar_CreamWarm" : "Mat_Lunar_Cream";
                Cube("Tile_" + r + "_" + c, root.transform,
                    new Vector3(x, 0.075f, z),
                    Vector3.zero,
                    new Vector3(0.90f, 0.035f, 0.45f),
                    mat);
            }
        }
    }

    private static void BuildDragonMedallion(Transform parent)
    {
        GameObject root = new GameObject("Dragon_Medallion");
        root.transform.SetParent(parent, false);

        Cylinder("Disc_Red", root.transform,
            new Vector3(0f, 0.09f, 0.05f),
            Vector3.zero,
            new Vector3(1.50f, 0.02f, 1.50f),
            "Mat_Lunar_Red");

        Cylinder("Outer_Gold_Ring", root.transform,
            new Vector3(0f, 0.095f, 0.05f),
            Vector3.zero,
            new Vector3(1.75f, 0.01f, 1.75f),
            "Mat_Lunar_Gold");

        Cylinder("Inner_Gold_Ring", root.transform,
            new Vector3(0f, 0.100f, 0.05f),
            Vector3.zero,
            new Vector3(1.18f, 0.01f, 1.18f),
            "Mat_Lunar_Gold");

        // stylized "dragon swirl"
        CreateArc(root.transform, "Arc_1", new Vector3(-0.20f, 0.11f, 0.18f), 0f, 0.85f);
        CreateArc(root.transform, "Arc_2", new Vector3(0.25f, 0.11f, -0.15f), 180f, 0.78f);

        Sphere("Dragon_Head", root.transform,
            new Vector3(0.55f, 0.13f, -0.10f),
            Vector3.zero,
            new Vector3(0.20f, 0.10f, 0.16f),
            "Mat_Lunar_BrightGold");

        Cube("Dragon_Snout", root.transform,
            new Vector3(0.70f, 0.13f, -0.10f),
            new Vector3(0f, 0f, 12f),
            new Vector3(0.10f, 0.04f, 0.08f),
            "Mat_Lunar_BrightGold");

        Sphere("Dragon_Tail", root.transform,
            new Vector3(-0.60f, 0.12f, 0.30f),
            Vector3.zero,
            new Vector3(0.13f, 0.06f, 0.13f),
            "Mat_Lunar_BrightGold");
    }

    private static void CreateArc(Transform parent, string name, Vector3 center, float rotationY, float radius)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = center;
        root.transform.localRotation = Quaternion.Euler(0f, rotationY, 0f);

        int count = 8;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float angle = Mathf.Lerp(-110f, 110f, t) * Mathf.Deg2Rad;

            float x = Mathf.Cos(angle) * radius * 0.35f;
            float z = Mathf.Sin(angle) * radius * 0.35f;

            Sphere("Seg_" + i, root.transform,
                new Vector3(x, 0f, z),
                Vector3.zero,
                new Vector3(0.18f, 0.045f, 0.12f),
                "Mat_Lunar_BrightGold");
        }
    }

    private static void BuildCloudPatterns(Transform parent)
    {
        GameObject root = new GameObject("Cloud_Patterns");
        root.transform.SetParent(parent, false);

        BuildCloudMotif(root.transform, "Cloud_TL", new Vector3(-2.2f, 0.085f, 1.4f), 20f, 1f);
        BuildCloudMotif(root.transform, "Cloud_TR", new Vector3(2.0f, 0.085f, 1.2f), -10f, 0.9f);
        BuildCloudMotif(root.transform, "Cloud_BL", new Vector3(-1.9f, 0.085f, -1.3f), 190f, 0.95f);
        BuildCloudMotif(root.transform, "Cloud_BR", new Vector3(2.2f, 0.085f, -1.4f), 170f, 0.95f);
        BuildCloudMotif(root.transform, "Cloud_CT", new Vector3(0.0f, 0.085f, 1.75f), 0f, 0.85f);
        BuildCloudMotif(root.transform, "Cloud_CB", new Vector3(0.0f, 0.085f, -1.7f), 180f, 0.85f);
    }

    private static void BuildBorderMotifs(Transform parent)
    {
        GameObject root = new GameObject("Border_Motifs");
        root.transform.SetParent(parent, false);

        BuildHorizontalMotifRow(root.transform, "Top_Motifs", 2.72f, false);
        BuildHorizontalMotifRow(root.transform, "Bottom_Motifs", -2.42f, true);
        BuildVerticalMotifRow(root.transform, "Left_Motifs", -4.78f);
        BuildVerticalMotifRow(root.transform, "Right_Motifs", 4.78f);

        BuildCornerMotif(root.transform, "Corner_TL", new Vector3(-4.35f, 0.12f, 2.45f));
        BuildCornerMotif(root.transform, "Corner_TR", new Vector3( 4.35f, 0.12f, 2.45f));
        BuildCornerMotif(root.transform, "Corner_BL", new Vector3(-4.35f, 0.12f,-2.15f));
        BuildCornerMotif(root.transform, "Corner_BR", new Vector3( 4.35f, 0.12f,-2.15f));
    }

    private static void BuildHorizontalMotifRow(Transform parent, string name, float z, bool flip)
    {
        GameObject row = new GameObject(name);
        row.transform.SetParent(parent, false);

        float[] xs = { -3.6f, -2.4f, -1.2f, 0f, 1.2f, 2.4f, 3.6f };

        for (int i = 0; i < xs.Length; i++)
        {
            BuildCloudMotif(
                row.transform,
                "Motif_" + i,
                new Vector3(xs[i], 0.13f, z),
                flip ? 180f : 0f,
                0.7f
            );
        }
    }

    private static void BuildVerticalMotifRow(Transform parent, string name, float x)
    {
        GameObject col = new GameObject(name);
        col.transform.SetParent(parent, false);

        float[] zs = { -1.55f, -0.55f, 0.45f, 1.45f };

        for (int i = 0; i < zs.Length; i++)
        {
            BuildCloudMotif(
                col.transform,
                "Motif_" + i,
                new Vector3(x, 0.13f, zs[i]),
                90f,
                0.62f
            );
        }
    }

    private static void BuildCornerMotif(Transform parent, string name, Vector3 pos)
    {
        GameObject motif = new GameObject(name);
        motif.transform.SetParent(parent, false);
        motif.transform.localPosition = pos;

        Sphere("Base_A", motif.transform,
            new Vector3(-0.14f, 0f, 0f),
            Vector3.zero,
            new Vector3(0.18f, 0.03f, 0.10f),
            "Mat_Lunar_BrightGold");

        Sphere("Base_B", motif.transform,
            new Vector3(0.05f, 0f, 0f),
            Vector3.zero,
            new Vector3(0.24f, 0.03f, 0.14f),
            "Mat_Lunar_BrightGold");

        Sphere("Base_C", motif.transform,
            new Vector3(0.23f, 0f, 0f),
            Vector3.zero,
            new Vector3(0.16f, 0.03f, 0.09f),
            "Mat_Lunar_BrightGold");

        Cube("Diamond", motif.transform,
            new Vector3(0.05f, 0.015f, 0f),
            new Vector3(0f, 45f, 0f),
            new Vector3(0.12f, 0.025f, 0.12f),
            "Mat_Lunar_Red");
    }

    private static void BuildCloudMotif(Transform parent, string name, Vector3 localPos, float yRot, float scaleMul)
    {
        GameObject cloud = new GameObject(name);
        cloud.transform.SetParent(parent, false);
        cloud.transform.localPosition = localPos;
        cloud.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
        cloud.transform.localScale = Vector3.one * scaleMul;

        Sphere("Cloud_A", cloud.transform,
            new Vector3(-0.22f, 0f, 0f),
            Vector3.zero,
            new Vector3(0.24f, 0.02f, 0.12f),
            "Mat_Lunar_GoldSoft");

        Sphere("Cloud_B", cloud.transform,
            new Vector3(0.00f, 0f, 0.01f),
            Vector3.zero,
            new Vector3(0.32f, 0.02f, 0.15f),
            "Mat_Lunar_GoldSoft");

        Sphere("Cloud_C", cloud.transform,
            new Vector3(0.23f, 0f, -0.01f),
            Vector3.zero,
            new Vector3(0.22f, 0.02f, 0.11f),
            "Mat_Lunar_GoldSoft");

        Cube("Cloud_Core", cloud.transform,
            new Vector3(0.0f, 0.002f, 0f),
            Vector3.zero,
            new Vector3(0.36f, 0.01f, 0.08f),
            "Mat_Lunar_Cream");
    }

    private static void BuildOverflowOrnaments(Transform parent)
    {
        GameObject root = new GameObject("Overflow_Ornaments");
        root.transform.SetParent(parent, false);

        BuildTopOverflow(root.transform);
        BuildBottomOverflow(root.transform);
        BuildSideJewels(root.transform);
    }

    private static void BuildTopOverflow(Transform parent)
    {
        GameObject top = new GameObject("Top_Overflow");
        top.transform.SetParent(parent, false);

        float[] xs = { -3.8f, -2.6f, -1.4f, 0f, 1.4f, 2.6f, 3.8f };

        for (int i = 0; i < xs.Length; i++)
        {
            Cube("Top_Post_" + i, top.transform,
                new Vector3(xs[i], 0.18f, 2.82f),
                Vector3.zero,
                new Vector3(0.05f, 0.18f, 0.05f),
                "Mat_Lunar_Gold");

            Sphere("Top_Gem_" + i, top.transform,
                new Vector3(xs[i], 0.34f, 2.84f),
                Vector3.zero,
                new Vector3(0.10f, 0.10f, 0.10f),
                i % 2 == 0 ? "Mat_Lunar_BrightGold" : "Mat_Lunar_LanternGlow");

            Cube("Top_Tassel_" + i, top.transform,
                new Vector3(xs[i], 0.25f, 2.93f),
                Vector3.zero,
                new Vector3(0.025f, 0.14f, 0.025f),
                "Mat_Lunar_Red");
        }
    }

    private static void BuildBottomOverflow(Transform parent)
    {
        GameObject bottom = new GameObject("Bottom_Overflow");
        bottom.transform.SetParent(parent, false);

        float[] xs = { -3.2f, -1.6f, 0f, 1.6f, 3.2f };

        for (int i = 0; i < xs.Length; i++)
        {
            Cube("Bottom_Trim_" + i, bottom.transform,
                new Vector3(xs[i], 0.09f, -2.62f),
                Vector3.zero,
                new Vector3(0.65f, 0.03f, 0.10f),
                "Mat_Lunar_BrightGold");

            Cube("Bottom_Tassel_" + i, bottom.transform,
                new Vector3(xs[i], -0.02f, -2.72f),
                Vector3.zero,
                new Vector3(0.03f, 0.18f, 0.03f),
                "Mat_Lunar_Red");
        }
    }

    private static void BuildSideJewels(Transform parent)
    {
        GameObject side = new GameObject("Side_Jewels");
        side.transform.SetParent(parent, false);

        float[] zs = { -1.6f, -0.7f, 0.2f, 1.1f, 2.0f };

        for (int i = 0; i < zs.Length; i++)
        {
            Sphere("Left_Jewel_" + i, side.transform,
                new Vector3(-4.92f, 0.18f, zs[i]),
                Vector3.zero,
                new Vector3(0.08f, 0.12f, 0.08f),
                i % 2 == 0 ? "Mat_Lunar_BrightGold" : "Mat_Lunar_RedGlow");

            Sphere("Right_Jewel_" + i, side.transform,
                new Vector3(4.92f, 0.18f, zs[i]),
                Vector3.zero,
                new Vector3(0.08f, 0.12f, 0.08f),
                i % 2 == 0 ? "Mat_Lunar_BrightGold" : "Mat_Lunar_RedGlow");
        }
    }

    private static void BuildSidePlatforms(Transform parent)
    {
        GameObject root = new GameObject("Side_Platforms");
        root.transform.SetParent(parent, false);

        // top-left platform
        Cube("TL_Platform", root.transform,
            new Vector3(-5.2f, 0.25f, 2.8f),
            new Vector3(0f, 0f, 10f),
            new Vector3(1.5f, 0.4f, 1.0f),
            "Mat_Lunar_BasePurple");

        // top-right platform
        Cube("TR_Platform", root.transform,
            new Vector3(5.25f, 0.28f, 2.65f),
            new Vector3(0f, 0f, -12f),
            new Vector3(1.5f, 0.42f, 1.05f),
            "Mat_Lunar_Red");

        // left-bottom deck
        Cube("LB_Deck", root.transform,
            new Vector3(-5.0f, 0.10f, -2.55f),
            new Vector3(0f, 0f, -25f),
            new Vector3(1.8f, 0.18f, 1.1f),
            "Mat_Lunar_DarkWood");

        // right-bottom deck
        Cube("RB_Deck", root.transform,
            new Vector3(5.15f, 0.10f, -2.35f),
            new Vector3(0f, 0f, 25f),
            new Vector3(1.9f, 0.18f, 1.1f),
            "Mat_Lunar_DarkWood");
    }

    private static void BuildBlueRoofs(Transform parent)
    {
        GameObject root = new GameObject("Blue_Roofs");
        root.transform.SetParent(parent, false);

        Cube("Roof_Right", root.transform,
            new Vector3(4.95f, 0.55f, 0.30f),
            new Vector3(0f, 0f, 18f),
            new Vector3(0.7f, 0.18f, 2.8f),
            "Mat_Lunar_BlueRoof");

        Cube("Roof_Right_Ridge", root.transform,
            new Vector3(4.95f, 0.67f, 0.30f),
            new Vector3(0f, 0f, 18f),
            new Vector3(0.16f, 0.12f, 2.9f),
            "Mat_Lunar_DeepBlue");

        Cube("Roof_Front", root.transform,
            new Vector3(0f, 0.22f, -3.45f),
            Vector3.zero,
            new Vector3(2.2f, 0.18f, 0.7f),
            "Mat_Lunar_BlueRoof");

        Cube("Roof_Front_Ridge", root.transform,
            new Vector3(0f, 0.34f, -3.45f),
            Vector3.zero,
            new Vector3(2.3f, 0.10f, 0.16f),
            "Mat_Lunar_DeepBlue");
    }

    private static void BuildLanterns(Transform parent)
    {
        GameObject root = new GameObject("Lanterns");
        root.transform.SetParent(parent, false);

        Vector3[] positions =
        {
            new Vector3(-3.8f, 0.38f, 2.95f),
            new Vector3(-1.9f, 0.38f, 2.95f),
            new Vector3( 0.0f, 0.38f, 2.95f),
            new Vector3( 1.9f, 0.38f, 2.95f),
            new Vector3( 3.8f, 0.38f, 2.95f),
            new Vector3(-5.55f, 0.45f, 2.25f),
            new Vector3( 5.55f, 0.45f, 2.25f),
            new Vector3(-5.55f, 0.22f,-2.10f),
            new Vector3( 5.55f, 0.22f,-2.10f),
        };

        for (int i = 0; i < positions.Length; i++)
        {
            BuildLantern(root.transform, "Lantern_" + i, positions[i]);
        }
    }

    private static void BuildLantern(Transform parent, string name, Vector3 pos)
    {
        GameObject lantern = new GameObject(name);
        lantern.transform.SetParent(parent, false);
        lantern.transform.localPosition = pos;

        Cube("Hook", lantern.transform,
            new Vector3(0f, 0.10f, 0f),
            Vector3.zero,
            new Vector3(0.04f, 0.16f, 0.04f),
            "Mat_Lunar_Gold");

        Sphere("Body", lantern.transform,
            new Vector3(0f, -0.05f, 0f),
            Vector3.zero,
            new Vector3(0.18f, 0.24f, 0.18f),
            "Mat_Lunar_LanternGlow");

        Cube("TopCap", lantern.transform,
            new Vector3(0f, 0.07f, 0f),
            Vector3.zero,
            new Vector3(0.11f, 0.04f, 0.11f),
            "Mat_Lunar_Gold");

        Cube("BottomCap", lantern.transform,
            new Vector3(0f, -0.18f, 0f),
            Vector3.zero,
            new Vector3(0.09f, 0.03f, 0.09f),
            "Mat_Lunar_Gold");

        Cube("Tassel", lantern.transform,
            new Vector3(0f, -0.29f, 0f),
            Vector3.zero,
            new Vector3(0.03f, 0.16f, 0.03f),
            "Mat_Lunar_Red");
    }

    private static void BuildCornerDecorations(Transform parent)
    {
        GameObject root = new GameObject("Corner_Decorations");
        root.transform.SetParent(parent, false);

        BuildCornerPlate(root.transform, "TL_Plate", new Vector3(-3.75f, 0.08f, 2.20f), 0f);
        BuildCornerPlate(root.transform, "TR_Plate", new Vector3( 3.75f, 0.08f, 2.20f), 90f);
        BuildCornerPlate(root.transform, "BL_Plate", new Vector3(-3.75f, 0.08f,-1.90f), -90f);
        BuildCornerPlate(root.transform, "BR_Plate", new Vector3( 3.75f, 0.08f,-1.90f), 180f);
    }

    private static void BuildCornerPlate(Transform parent, string name, Vector3 pos, float yRot)
    {
        GameObject plate = new GameObject(name);
        plate.transform.SetParent(parent, false);
        plate.transform.localPosition = pos;
        plate.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);

        Cube("Base", plate.transform,
            Vector3.zero,
            Vector3.zero,
            new Vector3(0.55f, 0.02f, 0.55f),
            "Mat_Lunar_BrightGold");

        Cube("Diamond_1", plate.transform,
            new Vector3(-0.12f, 0.01f, 0.00f),
            new Vector3(0f, 45f, 0f),
            new Vector3(0.10f, 0.015f, 0.10f),
            "Mat_Lunar_Red");

        Cube("Diamond_2", plate.transform,
            new Vector3(0.12f, 0.01f, 0.00f),
            new Vector3(0f, 45f, 0f),
            new Vector3(0.10f, 0.015f, 0.10f),
            "Mat_Lunar_Red");
    }

    private static void BuildFrontGate(Transform parent)
    {
        GameObject root = new GameObject("Front_Gate");
        root.transform.SetParent(parent, false);

        Cube("Gate_Base", root.transform,
            new Vector3(0f, -0.02f, -3.20f),
            Vector3.zero,
            new Vector3(2.8f, 0.18f, 0.65f),
            "Mat_Lunar_BasePurple");

        Cube("Gate_Roof", root.transform,
            new Vector3(0f, 0.20f, -3.42f),
            Vector3.zero,
            new Vector3(2.45f, 0.18f, 0.45f),
            "Mat_Lunar_BlueRoof");

        Cube("Gate_Ridge", root.transform,
            new Vector3(0f, 0.31f, -3.42f),
            Vector3.zero,
            new Vector3(2.55f, 0.10f, 0.10f),
            "Mat_Lunar_DeepBlue");

        Cube("Gate_Left_Post", root.transform,
            new Vector3(-1.0f, 0.06f, -3.20f),
            Vector3.zero,
            new Vector3(0.18f, 0.50f, 0.18f),
            "Mat_Lunar_Red");

        Cube("Gate_Right_Post", root.transform,
            new Vector3(1.0f, 0.06f, -3.20f),
            Vector3.zero,
            new Vector3(0.18f, 0.50f, 0.18f),
            "Mat_Lunar_Red");

        Sphere("Gate_Orb_L", root.transform,
            new Vector3(-0.8f, 0.18f, -3.05f),
            Vector3.zero,
            new Vector3(0.10f, 0.10f, 0.10f),
            "Mat_Lunar_BrightGold");

        Sphere("Gate_Orb_R", root.transform,
            new Vector3(0.8f, 0.18f, -3.05f),
            Vector3.zero,
            new Vector3(0.10f, 0.10f, 0.10f),
            "Mat_Lunar_BrightGold");
    }

    // =========================
    // MATERIALS
    // =========================

    private static void PrepareMaterials()
    {
        Mats.Clear();

        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets/Materials", "GeneratedArena");

        CreateMat("Mat_Lunar_Cream",       "#F7E7B9", 0.05f, 0.45f);
        CreateMat("Mat_Lunar_CreamWarm",   "#F2DFA4", 0.05f, 0.42f);
        CreateMat("Mat_Lunar_Gold",        "#E0B24E", 0.35f, 0.55f);
        CreateMat("Mat_Lunar_BrightGold",  "#FFD86B", 0.35f, 0.65f);
        CreateMat("Mat_Lunar_GoldSoft",    "#EBCD79", 0.18f, 0.45f);
        CreateMat("Mat_Lunar_Red",         "#C94B3D", 0.08f, 0.40f);
        CreateMat("Mat_Lunar_DeepRed",     "#8B2E2C", 0.08f, 0.35f);
        CreateMat("Mat_Lunar_RedGlow",     "#D94B45", 0.10f, 0.45f, "#FF6E5F", 1.2f);
        CreateMat("Mat_Lunar_BasePurple",  "#5B3A63", 0.05f, 0.35f);
        CreateMat("Mat_Lunar_Stone",       "#866E68", 0.02f, 0.28f);
        CreateMat("Mat_Lunar_DarkWood",    "#6A3F2B", 0.03f, 0.32f);
        CreateMat("Mat_Lunar_BlueRoof",    "#385C8A", 0.05f, 0.35f);
        CreateMat("Mat_Lunar_DeepBlue",    "#223E66", 0.05f, 0.38f);
        CreateMat("Mat_Lunar_LanternGlow", "#FFB347", 0.05f, 0.55f, "#FFBA52", 2.2f);
    }

    private static void CreateMat(string matName, string hex, float metallic, float smoothness, string emissionHex = null, float emissionIntensity = 0f)
    {
        string path = $"{MaterialFolder}/{matName}.mat";

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        Color baseColor = ParseHex(hex, Color.white);
        ApplyBaseColor(mat, baseColor);

        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

        if (!string.IsNullOrEmpty(emissionHex) && emissionIntensity > 0f)
        {
            Color e = ParseHex(emissionHex, Color.white) * emissionIntensity;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", e);
            }
        }

        EditorUtility.SetDirty(mat);
        Mats[matName] = mat;
    }

    private static void ApplyBaseColor(Material mat, Color color)
    {
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.color = color;
    }

    private static Color ParseHex(string hex, Color fallback)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString(hex, out c)) return c;
        return fallback;
    }

    // =========================
    // HELPERS
    // =========================

    private static void EnsureFolder(string parent, string folderName)
    {
        string full = parent + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(full))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static void SetLayerRecursively(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform child in go.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        return CreatePrimitive(PrimitiveType.Cube, name, parent, pos, rot, scale, matName);
    }

    private static GameObject Sphere(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        return CreatePrimitive(PrimitiveType.Sphere, name, parent, pos, rot, scale, matName);
    }

    private static GameObject Cylinder(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        return CreatePrimitive(PrimitiveType.Cylinder, name, parent, pos, rot, scale, matName);
    }

    private static GameObject Plane(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        return CreatePrimitive(PrimitiveType.Plane, name, parent, pos, rot, scale, matName);
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, string matName)
    {
        GameObject go = GameObject.CreatePrimitive(type);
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

        Renderer rd = go.GetComponent<Renderer>();
        if (rd != null && Mats.ContainsKey(matName))
        {
            rd.sharedMaterial = Mats[matName];
        }

        return go;
    }
}
#endif