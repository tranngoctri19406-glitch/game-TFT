using UnityEditor;
using UnityEngine;

public static class ArenaFloorAutoBuilder
{
    private const string ArenaRootName = "ArenaVisual_New";

    [MenuItem("Tools/Mafia Auto Battler/Arena/Build Clean Arena Floor")]
    public static void BuildCleanArenaFloor()
    {
        CreateMaterials();

        GameObject oldArena = GameObject.Find(ArenaRootName);
        if (oldArena != null)
        {
            Object.DestroyImmediate(oldArena);
        }

        GameObject root = new GameObject(ArenaRootName);
        root.transform.position = Vector3.zero;

        CreateBaseFloor(root.transform);
        CreateBattleTiles(root.transform);
        CreateBorders(root.transform);
        CreateNeonLines(root.transform);

        Selection.activeGameObject = root;

        Debug.Log("[ArenaFloorAutoBuilder] Đã tạo sàn đấu mới sạch, không có collider gây cản.");
    }

    private static void CreateBaseFloor(Transform parent)
    {
        GameObject floor = CreateCube(
            "Arena_BaseFloor",
            parent,
            new Vector3(0f, -0.08f, 0.15f),
            Vector3.zero,
            new Vector3(9.8f, 0.05f, 5.6f),
            "Mat_Arena_Asphalt"
        );

        RemoveCollider(floor);
    }

    private static void CreateBattleTiles(Transform parent)
    {
        int columns = 9;
        int rows = 5;
        float cellSize = 0.85f;

        float startX = -((columns - 1) * cellSize) / 2f;
        float startZ = -1.55f;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                float offsetX = y % 2 == 1 ? cellSize * 0.5f : 0f;

                Vector3 position = new Vector3(
                    startX + x * cellSize + offsetX,
                    -0.04f,
                    startZ + y * cellSize
                );

                string matName = (x + y) % 2 == 0
                    ? "Mat_Arena_Tile_A"
                    : "Mat_Arena_Tile_B";

                GameObject tile = CreateCube(
                    "Arena_Tile_" + x + "_" + y,
                    parent,
                    position,
                    Vector3.zero,
                    new Vector3(0.78f, 0.035f, 0.78f),
                    matName
                );

                RemoveCollider(tile);
            }
        }
    }

    private static void CreateBorders(Transform parent)
    {
        CreateBorder(
            "Arena_Border_Back",
            parent,
            new Vector3(0f, 0.05f, 3.15f),
            new Vector3(10.2f, 0.25f, 0.18f)
        );

        CreateBorder(
            "Arena_Border_Front",
            parent,
            new Vector3(0f, 0.05f, -2.85f),
            new Vector3(10.2f, 0.25f, 0.18f)
        );

        CreateBorder(
            "Arena_Border_Left",
            parent,
            new Vector3(-5.05f, 0.05f, 0.15f),
            new Vector3(0.18f, 0.25f, 5.8f)
        );

        CreateBorder(
            "Arena_Border_Right",
            parent,
            new Vector3(5.05f, 0.05f, 0.15f),
            new Vector3(0.18f, 0.25f, 5.8f)
        );
    }

    private static void CreateBorder(
        string name,
        Transform parent,
        Vector3 position,
        Vector3 scale
    )
    {
        GameObject border = CreateCube(
            name,
            parent,
            position,
            Vector3.zero,
            scale,
            "Mat_Arena_Border"
        );

        RemoveCollider(border);
    }

    private static void CreateNeonLines(Transform parent)
    {
        CreateNeon(
            "Arena_Neon_Front",
            parent,
            new Vector3(0f, 0.02f, -2.55f),
            new Vector3(8.8f, 0.03f, 0.06f)
        );

        CreateNeon(
            "Arena_Neon_Back",
            parent,
            new Vector3(0f, 0.02f, 2.85f),
            new Vector3(8.8f, 0.03f, 0.06f)
        );

        CreateNeon(
            "Arena_Neon_Left",
            parent,
            new Vector3(-4.7f, 0.02f, 0.15f),
            new Vector3(0.06f, 0.03f, 5.1f)
        );

        CreateNeon(
            "Arena_Neon_Right",
            parent,
            new Vector3(4.7f, 0.02f, 0.15f),
            new Vector3(0.06f, 0.03f, 5.1f)
        );
    }

    private static void CreateNeon(
        string name,
        Transform parent,
        Vector3 position,
        Vector3 scale
    )
    {
        GameObject neon = CreateCube(
            name,
            parent,
            position,
            Vector3.zero,
            scale,
            "Mat_Arena_Neon"
        );

        RemoveCollider(neon);
    }

    private static GameObject CreateCube(
        string name,
        Transform parent,
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        string materialName
    )
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = position;
        obj.transform.localRotation = Quaternion.Euler(rotation);
        obj.transform.localScale = scale;

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Materials/" + materialName + ".mat"
        );

        if (mat != null)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
        }

        return obj;
    }

    private static void RemoveCollider(GameObject obj)
    {
        Collider col = obj.GetComponent<Collider>();

        if (col != null)
        {
            Object.DestroyImmediate(col);
        }
    }

    private static void CreateMaterials()
    {
        CreateMaterial("Mat_Arena_Asphalt", "#211A24");
        CreateMaterial("Mat_Arena_Tile_A", "#3A3232");
        CreateMaterial("Mat_Arena_Tile_B", "#4A4038");
        CreateMaterial("Mat_Arena_Border", "#0D0D12");
        CreateMaterial("Mat_Arena_Neon", "#C000FF");
    }

    private static void CreateMaterial(string name, string hex)
    {
        string path = "Assets/Materials/" + name + ".mat";

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }

            if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", color);
            }

            mat.color = color;
            EditorUtility.SetDirty(mat);
        }
    }
}