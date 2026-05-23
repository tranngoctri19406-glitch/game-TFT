using UnityEngine;

[RequireComponent(typeof(GridOccupant))]
[RequireComponent(typeof(Collider))]
public class GridDraggableUnit : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private TFTGrid[] validGrids;
    [SerializeField] private BoardUnitLimitManager boardUnitLimitManager;

    [Header("Input")]
    [SerializeField] private int dragMouseButton = 1; // 1 = chuột phải

    [Header("Drag Settings")]
    [SerializeField] private float dragPlaneY = 0f;
    [SerializeField] private float dragLiftY = 0.75f;

    [Header("Rotation Lock")]
    [SerializeField] private bool keepUprightWhileDragging = true;
    [SerializeField] private Vector3 uprightEulerRotation = Vector3.zero;

    private GridOccupant occupant;

    private TFTGrid originalGrid;
    private Vector2Int originalCoordinate;
    private Vector3 originalPosition;

    private bool isDragging;

    private void Awake()
    {
        occupant = GetComponent<GridOccupant>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (validGrids == null || validGrids.Length == 0)
        {
            validGrids = FindObjectsOfType<TFTGrid>();
        }

        if (boardUnitLimitManager == null)
        {
            boardUnitLimitManager = FindObjectOfType<BoardUnitLimitManager>();
        }
    }

    private void Update()
    {
        // Không cho kéo tướng trong lúc combat.
        if (CombatManager.IsCombatRunning)
        {
            if (isDragging)
            {
                CancelDragAndReturn();
            }

            return;
        }

        if (Input.GetMouseButtonDown(dragMouseButton))
        {
            TryBeginDragFromMouse();
        }

        if (isDragging && Input.GetMouseButton(dragMouseButton))
        {
            Drag();
        }

        if (isDragging && Input.GetMouseButtonUp(dragMouseButton))
        {
            EndDrag();
        }
    }

    private void OnDisable()
    {
        if (isDragging)
        {
            isDragging = false;
            UnitDragEvents.NotifyDragEnded(this);
        }
    }

    private void TryBeginDragFromMouse()
    {
        if (CombatManager.IsCombatRunning)
        {
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("[GridDraggableUnit] Missing camera.");
            return;
        }

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, 1000f);

        bool clickedThisUnit = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                clickedThisUnit = true;
                break;
            }
        }

        if (!clickedThisUnit)
        {
            Debug.Log("[Drag] Right click did not hit this unit.");
            return;
        }

        BeginDrag();
    }

    private void BeginDrag()
    {
        if (CombatManager.IsCombatRunning)
        {
            return;
        }

        if (isDragging || occupant == null)
        {
            return;
        }

        isDragging = true;

        originalGrid = occupant.CurrentGrid;
        originalCoordinate = occupant.CurrentCoordinate;
        originalPosition = transform.position;

        if (originalGrid != null)
        {
            originalGrid.ClearOccupant(occupant);
        }

        KeepUpright();

        UnitDragEvents.NotifyDragStarted(this);

        Debug.Log($"[Drag] Started dragging {name}");
    }

    private void Drag()
    {
        if (CombatManager.IsCombatRunning)
        {
            CancelDragAndReturn();
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            return;
        }

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        Plane dragPlane = new Plane(Vector3.up, new Vector3(0f, dragPlaneY, 0f));

        if (dragPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            hitPoint.y = dragLiftY;

            transform.position = hitPoint;
            KeepUpright();
        }
    }

    private void EndDrag()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        bool snapped = TrySnapToValidGrid();

        if (!snapped)
        {
            ReturnToOriginalCell();
        }

        KeepUpright();

        UnitDragEvents.NotifyDragEnded(this);

        Debug.Log($"[Drag] Ended dragging {name}");
    }

    private void CancelDragAndReturn()
    {
        isDragging = false;

        ReturnToOriginalCell();
        KeepUpright();

        UnitDragEvents.NotifyDragEnded(this);

        Debug.Log($"[Drag] Cancelled dragging {name} because combat is running.");
    }

    private bool TrySnapToValidGrid()
{
    if (validGrids == null || validGrids.Length == 0)
    {
        validGrids = FindObjectsOfType<TFTGrid>();
    }

    foreach (TFTGrid grid in validGrids)
    {
        if (grid == null)
        {
            continue;
        }

        if (!grid.TryGetCoordinateFromWorld(transform.position, out Vector2Int coordinate))
        {
            continue;
        }

        string gridName = grid.name.ToLower();

        if (gridName.Contains("sell"))
        {
            UnitSellManager sellManager = FindObjectOfType<UnitSellManager>();

            if (sellManager == null)
            {
                Debug.LogWarning("[GridDraggableUnit] Missing UnitSellManager.");
                return false;
            }

            bool sold = sellManager.TrySellUnit(gameObject);

            if (sold)
            {
                UnitDragEvents.NotifyDragEnded(this);
                return true;
            }

            return false;
        }

        GridCell targetCell = grid.GetCell(coordinate);

        if (targetCell == null)
        {
            continue;
        }

        if (targetCell.IsOccupied)
        {
            Debug.Log($"[Drag] Cell {coordinate} is occupied.");
            return false;
        }

        if (boardUnitLimitManager == null)
        {
            boardUnitLimitManager = FindObjectOfType<BoardUnitLimitManager>();
        }

        if (boardUnitLimitManager != null)
        {
            bool canPlace = boardUnitLimitManager.CanAddUnitToBoard(originalGrid, grid);

            if (!canPlace)
            {
                Debug.Log("[Drag] Không thể đặt unit vì đã đạt giới hạn quân theo level.");
                return false;
            }
        }

        return grid.TryPlace(occupant, coordinate, true);
    }

    return false;
}

    private void ReturnToOriginalCell()
    {
        if (originalGrid != null && originalGrid.IsInside(originalCoordinate))
        {
            bool returned = originalGrid.TryPlace(occupant, originalCoordinate, true);

            if (returned)
            {
                return;
            }
        }

        transform.position = originalPosition;
    }

    private void KeepUpright()
    {
        if (!keepUprightWhileDragging)
        {
            return;
        }

        transform.rotation = Quaternion.Euler(uprightEulerRotation);
    }
}