using System;
using UnityEngine;

public static class UnitDragEvents
{
    public static event Action<GridDraggableUnit> DragStarted;
    public static event Action<GridDraggableUnit> DragEnded;

    private static int activeDragCount = 0;

    public static bool IsAnyUnitBeingDragged => activeDragCount > 0;

    public static void NotifyDragStarted(GridDraggableUnit unit)
    {
        activeDragCount++;
        DragStarted?.Invoke(unit);
    }

    public static void NotifyDragEnded(GridDraggableUnit unit)
    {
        activeDragCount = Mathf.Max(0, activeDragCount - 1);
        DragEnded?.Invoke(unit);
    }
}