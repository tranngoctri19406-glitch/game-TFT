using UnityEngine;

public class GridOccupant : MonoBehaviour
{
    [Header("Starting Cell")]
    [SerializeField] private TFTGrid startingGrid;
    [SerializeField] private Vector2Int startingCoordinate = new Vector2Int(3, 1);
    [SerializeField] private bool placeOnStart = true;

    public TFTGrid CurrentGrid { get; private set; }
    public GridCell CurrentCell { get; private set; }

    public Vector2Int CurrentCoordinate
    {
        get
        {
            if (CurrentCell == null)
            {
                return new Vector2Int(-1, -1);
            }

            return CurrentCell.Coordinate;
        }
    }

    private void Reset()
    {
        startingGrid = FindObjectOfType<TFTGrid>();
    }

    private void Start()
    {
        if (!placeOnStart)
        {
            return;
        }

        if (startingGrid == null)
        {
            startingGrid = FindObjectOfType<TFTGrid>();
        }

        if (startingGrid == null)
        {
            Debug.LogWarning($"[GridOccupant] {name} cannot find a TFTGrid.");
            return;
        }

        bool placed = startingGrid.TryPlace(this, startingCoordinate);

        if (!placed)
        {
            Debug.LogWarning($"[GridOccupant] Failed to place {name} at {startingCoordinate}");
        }
    }

    public void SetGridPosition(TFTGrid grid, GridCell cell)
    {
        CurrentGrid = grid;
        CurrentCell = cell;
    }

    public void ClearGridPosition(TFTGrid grid, GridCell cell)
    {
        if (CurrentGrid == grid && CurrentCell == cell)
        {
            CurrentGrid = null;
            CurrentCell = null;
        }
    }
}