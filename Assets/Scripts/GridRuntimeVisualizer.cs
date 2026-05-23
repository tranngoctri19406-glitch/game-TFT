using UnityEngine;

[RequireComponent(typeof(TFTGrid))]
public class GridRuntimeVisualizer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid grid;

    [Header("Visual Settings")]
    [SerializeField] private bool showOnStart = true;
    [SerializeField] private Color lineColor = Color.cyan;
    [SerializeField, Min(0.001f)] private float lineWidth = 0.03f;
    [SerializeField] private float extraYOffset = 0.08f;

    private Transform visualRoot;
    private Material lineMaterial;

    private void Reset()
    {
        grid = GetComponent<TFTGrid>();
    }

    private void Start()
    {
        if (grid == null)
        {
            grid = GetComponent<TFTGrid>();
        }

        if (showOnStart)
        {
            BuildVisualGrid();
        }
    }

    public void BuildVisualGrid()
    {
        ClearVisualGrid();

        if (grid == null)
        {
            Debug.LogWarning("[GridRuntimeVisualizer] Missing TFTGrid.");
            return;
        }

        visualRoot = new GameObject("Runtime Staggered Grid Visual").transform;
        visualRoot.SetParent(transform, false);

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        }

        lineMaterial = new Material(shader);
        lineMaterial.color = lineColor;

        for (int x = 0; x < grid.Columns; x++)
        {
            for (int y = 0; y < grid.Rows; y++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);
                CreateCellOutline(coordinate);
            }
        }
    }

    private void CreateCellOutline(Vector2Int coordinate)
    {
        GameObject cellObject = new GameObject($"Cell Outline {coordinate.x}, {coordinate.y}");
        cellObject.transform.SetParent(visualRoot, true);

        LineRenderer lineRenderer = cellObject.AddComponent<LineRenderer>();

        lineRenderer.positionCount = 5;
        lineRenderer.useWorldSpace = true;

        lineRenderer.material = lineMaterial;

        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        lineRenderer.numCapVertices = 2;
        lineRenderer.numCornerVertices = 2;

        Vector3 center = grid.GetCellWorldPosition(coordinate);

        Vector3 right = transform.right;
        Vector3 forward = transform.forward;
        Vector3 up = transform.up;

        float halfSize = grid.CellSize * 0.5f;

        center += up * extraYOffset;

        Vector3 bottomLeft = center - right * halfSize - forward * halfSize;
        Vector3 bottomRight = center + right * halfSize - forward * halfSize;
        Vector3 topRight = center + right * halfSize + forward * halfSize;
        Vector3 topLeft = center - right * halfSize + forward * halfSize;

        lineRenderer.SetPosition(0, bottomLeft);
        lineRenderer.SetPosition(1, bottomRight);
        lineRenderer.SetPosition(2, topRight);
        lineRenderer.SetPosition(3, topLeft);
        lineRenderer.SetPosition(4, bottomLeft);
    }

    private void ClearVisualGrid()
    {
        if (visualRoot == null)
        {
            return;
        }

        Destroy(visualRoot.gameObject);
        visualRoot = null;
    }

    private void OnDestroy()
    {
        if (lineMaterial != null)
        {
            Destroy(lineMaterial);
        }
    }
}