using UnityEngine;

public enum TFTGridAreaType
{
    Board,
    Bench
}

public enum TFTGridLayoutType
{
    Square,
    StaggeredRows
}

public class TFTGrid : MonoBehaviour
{
    [Header("Grid Identity")]
    [SerializeField] private TFTGridAreaType areaType = TFTGridAreaType.Board;

    [Header("Grid Layout")]
    [SerializeField] private TFTGridLayoutType layoutType = TFTGridLayoutType.StaggeredRows;
    [SerializeField] private bool staggerOddRows = true;

    [Header("Grid Size")]
    [SerializeField, Min(1)] private int columns = 7;
    [SerializeField, Min(1)] private int rows = 4;
    [SerializeField, Min(0.1f)] private float cellSize = 1f;

    [Header("Grid Position")]
    [SerializeField] private Vector3 localOffset = Vector3.zero;
    [SerializeField] private float surfaceYOffset = 0.05f;

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;
    [SerializeField] private Color emptyCellColor = new Color(0f, 1f, 1f, 0.75f);
    [SerializeField] private Color occupiedCellColor = new Color(1f, 0.25f, 0.25f, 0.9f);

    private GridCell[,] cells;

    public TFTGridAreaType AreaType => areaType;
    public TFTGridLayoutType LayoutType => layoutType;

    public int Columns => columns;
    public int Rows => rows;
    public float CellSize => cellSize;

    private void Awake()
    {
        BuildGrid();
    }

    private void OnValidate()
    {
        columns = Mathf.Max(1, columns);
        rows = Mathf.Max(1, rows);
        cellSize = Mathf.Max(0.1f, cellSize);
    }

    public void BuildGrid()
    {
        cells = new GridCell[columns, rows];

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);
                Vector3 worldPosition = GetCellWorldPosition(coordinate);

                cells[x, y] = new GridCell(coordinate, worldPosition);
            }
        }

        Debug.Log($"[TFTGrid] Built {areaType} grid: {columns} x {rows} | Layout: {layoutType}");
    }

    public Vector3 GetCellWorldPosition(Vector2Int coordinate)
    {
        float startX = GetStartX();
        float startZ = GetStartZ();

        float rowOffset = GetRowOffset(coordinate.y);

        Vector3 localPosition = new Vector3(
            startX + rowOffset + coordinate.x * cellSize,
            surfaceYOffset,
            startZ + coordinate.y * cellSize
        );

        localPosition += localOffset;

        return transform.TransformPoint(localPosition);
    }

    private float GetStartX()
    {
        if (layoutType == TFTGridLayoutType.StaggeredRows)
        {
            return -((columns - 0.5f) * cellSize) / 2f;
        }

        return -((columns - 1) * cellSize) / 2f;
    }

    private float GetStartZ()
    {
        return -((rows - 1) * cellSize) / 2f;
    }

    private float GetRowOffset(int row)
    {
        if (layoutType != TFTGridLayoutType.StaggeredRows)
        {
            return 0f;
        }

        bool shouldOffset = staggerOddRows
            ? row % 2 != 0
            : row % 2 == 0;

        return shouldOffset ? cellSize * 0.5f : 0f;
    }

    public bool IsInside(Vector2Int coordinate)
    {
        return coordinate.x >= 0 &&
               coordinate.x < columns &&
               coordinate.y >= 0 &&
               coordinate.y < rows;
    }

    public GridCell GetCell(Vector2Int coordinate)
    {
        EnsureGridBuilt();

        if (!IsInside(coordinate))
        {
            return null;
        }

        return cells[coordinate.x, coordinate.y];
    }

    public bool TryGetCoordinateFromWorld(Vector3 worldPosition, out Vector2Int coordinate)
    {
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
        localPosition -= localOffset;

        float startZ = GetStartZ();
        float minZ = startZ - cellSize * 0.5f;

        int y = Mathf.FloorToInt((localPosition.z - minZ) / cellSize);

        if (y < 0 || y >= rows)
        {
            coordinate = new Vector2Int(-1, -1);
            return false;
        }

        float startX = GetStartX();
        float rowOffset = GetRowOffset(y);
        float minX = startX + rowOffset - cellSize * 0.5f;

        int x = Mathf.FloorToInt((localPosition.x - minX) / cellSize);

        coordinate = new Vector2Int(x, y);

        return IsInside(coordinate);
    }

    public bool IsCellOccupied(Vector2Int coordinate)
    {
        GridCell cell = GetCell(coordinate);

        if (cell == null)
        {
            return false;
        }

        return cell.IsOccupied;
    }

    public bool TryPlace(GridOccupant occupant, Vector2Int coordinate, bool snapToCenter = true)
    {
        EnsureGridBuilt();

        if (occupant == null)
        {
            Debug.LogWarning("[TFTGrid] Cannot place null occupant.");
            return false;
        }

        GridCell targetCell = GetCell(coordinate);

        if (targetCell == null)
        {
            Debug.LogWarning($"[TFTGrid] Coordinate {coordinate} is outside {areaType} grid.");
            return false;
        }

        if (!targetCell.CanPlace(occupant))
        {
            Debug.LogWarning($"[TFTGrid] Cell {coordinate} is already occupied by {targetCell.Occupant.name}.");
            return false;
        }

        if (occupant.CurrentGrid != null)
        {
            occupant.CurrentGrid.ClearOccupant(occupant);
        }

        targetCell.RefreshWorldPosition(GetCellWorldPosition(coordinate));
        targetCell.SetOccupant(occupant);

        occupant.SetGridPosition(this, targetCell);

        if (snapToCenter)
        {
            occupant.transform.position = targetCell.WorldPosition;
        }

        Debug.Log($"[TFTGrid] Placed {occupant.name} on {areaType} cell {coordinate}");

        return true;
    }

    public void ClearOccupant(GridOccupant occupant)
    {
        if (occupant == null)
        {
            return;
        }

        if (occupant.CurrentGrid != this)
        {
            return;
        }

        GridCell currentCell = occupant.CurrentCell;

        if (currentCell == null)
        {
            return;
        }

        currentCell.ClearOccupant(occupant);
        occupant.ClearGridPosition(this, currentCell);
    }

    private void EnsureGridBuilt()
    {
        if (cells == null ||
            cells.GetLength(0) != columns ||
            cells.GetLength(1) != rows)
        {
            BuildGrid();
        }
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos)
        {
            return;
        }

        int safeColumns = Mathf.Max(1, columns);
        int safeRows = Mathf.Max(1, rows);
        float safeCellSize = Mathf.Max(0.1f, cellSize);

        Vector3 gizmoSize = new Vector3(safeCellSize, 0.02f, safeCellSize);

        for (int x = 0; x < safeColumns; x++)
        {
            for (int y = 0; y < safeRows; y++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);

                bool occupied = Application.isPlaying &&
                                cells != null &&
                                x < cells.GetLength(0) &&
                                y < cells.GetLength(1) &&
                                cells[x, y] != null &&
                                cells[x, y].IsOccupied;

                Gizmos.color = occupied ? occupiedCellColor : emptyCellColor;
                Gizmos.DrawWireCube(GetCellWorldPosition(coordinate), gizmoSize);
            }
        }
    }
}