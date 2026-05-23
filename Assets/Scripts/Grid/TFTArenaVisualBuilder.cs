using UnityEngine;

public class TFTArenaVisualBuilder : MonoBehaviour
{
    [Header("Logic Grids")]
    [SerializeField] private TFTGrid boardGrid;
    [SerializeField] private TFTGrid benchGrid;

    [Header("Build Settings")]
    [SerializeField] private bool buildOnStart = true;
    [SerializeField] private bool clearOldVisualsBeforeBuild = true;

    [Header("Board Floor")]
    [SerializeField] private bool createBoardFloor = true;
    [SerializeField] private Vector3 boardFloorPosition = new Vector3(0f, -0.08f, 0.8f);
    [SerializeField] private Vector3 boardFloorSize = new Vector3(9f, 0.12f, 5.5f);
    [SerializeField] private Color boardFloorColor = new Color(0.35f, 0.52f, 0.34f, 1f);

    [Header("Bench Floor")]
    [SerializeField] private bool createBenchFloor = true;
    [SerializeField] private Vector3 benchFloorPosition = new Vector3(0f, -0.06f, -2.8f);
    [SerializeField] private Vector3 benchFloorSize = new Vector3(8.5f, 0.12f, 1.1f);
    [SerializeField] private Color benchFloorColor = new Color(0.28f, 0.24f, 0.20f, 1f);

    [Header("Cell Tiles")]
    [SerializeField] private bool createBoardTiles = true;
    [SerializeField] private bool createBenchTiles = true;
    [SerializeField, Min(0f)] private float tileGap = 0.06f;
    [SerializeField, Min(0.01f)] private float tileHeight = 0.04f;
    [SerializeField] private float tileYOffset = 0.02f;

    [Header("Board Tile Colors")]
    [SerializeField] private Color boardTileColorA = new Color(0.50f, 0.62f, 0.43f, 1f);
    [SerializeField] private Color boardTileColorB = new Color(0.43f, 0.55f, 0.38f, 1f);

    [Header("Bench Tile Colors")]
    [SerializeField] private Color benchTileColorA = new Color(0.34f, 0.29f, 0.24f, 1f);
    [SerializeField] private Color benchTileColorB = new Color(0.27f, 0.23f, 0.19f, 1f);

    [Header("Border")]
    [SerializeField] private bool createBorder = true;
    [SerializeField] private Color borderColor = new Color(0.20f, 0.15f, 0.10f, 1f);
    [SerializeField] private float borderHeight = 0.22f;
    [SerializeField] private float borderThickness = 0.22f;

    private Transform visualRoot;

    private void Start()
    {
        if (buildOnStart)
        {
            BuildArenaVisuals();
        }
    }

    [ContextMenu("Build Arena Visuals")]
    public void BuildArenaVisuals()
    {
        if (clearOldVisualsBeforeBuild)
        {
            ClearArenaVisuals();
        }

        visualRoot = new GameObject("TFT Arena Visuals").transform;
        visualRoot.SetParent(transform, false);

        if (createBoardFloor)
        {
            CreateCube(
                "Board Floor",
                boardFloorPosition,
                boardFloorSize,
                boardFloorColor
            );
        }

        if (createBenchFloor)
        {
            CreateCube(
                "Bench Floor",
                benchFloorPosition,
                benchFloorSize,
                benchFloorColor
            );
        }

        if (createBorder)
        {
            CreateBoardBorder();
        }

        if (createBoardTiles && boardGrid != null)
        {
            CreateGridTiles(
                boardGrid,
                "Board Tile",
                boardTileColorA,
                boardTileColorB
            );
        }

        if (createBenchTiles && benchGrid != null)
        {
            CreateGridTiles(
                benchGrid,
                "Bench Tile",
                benchTileColorA,
                benchTileColorB
            );
        }
    }

    [ContextMenu("Clear Arena Visuals")]
    public void ClearArenaVisuals()
    {
        Transform oldRoot = transform.Find("TFT Arena Visuals");

        if (oldRoot != null)
        {
            if (Application.isPlaying)
            {
                Destroy(oldRoot.gameObject);
            }
            else
            {
                DestroyImmediate(oldRoot.gameObject);
            }
        }

        visualRoot = null;
    }

    private void CreateGridTiles(
        TFTGrid grid,
        string tileName,
        Color colorA,
        Color colorB
    )
    {
        for (int y = 0; y < grid.Rows; y++)
        {
            for (int x = 0; x < grid.Columns; x++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);

                Vector3 worldPosition = grid.GetCellWorldPosition(coordinate);
                worldPosition += Vector3.up * tileYOffset;

                float tileSize = Mathf.Max(0.1f, grid.CellSize - tileGap);

                Vector3 scale = new Vector3(
                    tileSize,
                    tileHeight,
                    tileSize
                );

                bool useColorA = (x + y) % 2 == 0;
                Color tileColor = useColorA ? colorA : colorB;

                GameObject tile = CreateCube(
                    $"{tileName} {x},{y}",
                    worldPosition,
                    scale,
                    tileColor
                );

                tile.transform.rotation = grid.transform.rotation;
            }
        }
    }

    private void CreateBoardBorder()
    {
        Vector3 center = boardFloorPosition;

        float width = boardFloorSize.x;
        float depth = boardFloorSize.z;

        float y = center.y + borderHeight * 0.5f;

        CreateCube(
            "Border Front",
            new Vector3(center.x, y, center.z - depth * 0.5f),
            new Vector3(width + borderThickness * 2f, borderHeight, borderThickness),
            borderColor
        );

        CreateCube(
            "Border Back",
            new Vector3(center.x, y, center.z + depth * 0.5f),
            new Vector3(width + borderThickness * 2f, borderHeight, borderThickness),
            borderColor
        );

        CreateCube(
            "Border Left",
            new Vector3(center.x - width * 0.5f, y, center.z),
            new Vector3(borderThickness, borderHeight, depth),
            borderColor
        );

        CreateCube(
            "Border Right",
            new Vector3(center.x + width * 0.5f, y, center.z),
            new Vector3(borderThickness, borderHeight, depth),
            borderColor
        );
    }

    private GameObject CreateCube(
        string objectName,
        Vector3 position,
        Vector3 scale,
        Color color
    )
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

        cube.name = objectName;
        cube.transform.SetParent(visualRoot, true);
        cube.transform.position = position;
        cube.transform.localScale = scale;

        MeshRenderer meshRenderer = cube.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = CreateMaterial(objectName + " Material", color);

        Collider collider = cube.GetComponent<Collider>();

        if (collider != null)
        {
            DestroyImmediate(collider);
        }

        return cube;
    }

    private Material CreateMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        material.name = materialName;
        material.color = color;

        return material;
    }
}