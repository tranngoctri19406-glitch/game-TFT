using UnityEngine;

[System.Serializable]
public class GridCell
{
    public Vector2Int Coordinate { get; private set; }
    public Vector3 WorldPosition { get; private set; }

    public GridOccupant Occupant { get; private set; }

    public bool IsOccupied => Occupant != null;

    public GridCell(Vector2Int coordinate, Vector3 worldPosition)
    {
        Coordinate = coordinate;
        WorldPosition = worldPosition;
    }

    public void RefreshWorldPosition(Vector3 worldPosition)
    {
        WorldPosition = worldPosition;
    }

    public bool CanPlace(GridOccupant occupant)
    {
        return Occupant == null || Occupant == occupant;
    }

    public void SetOccupant(GridOccupant occupant)
    {
        Occupant = occupant;
    }

    public void ClearOccupant(GridOccupant occupant)
    {
        if (Occupant == occupant)
        {
            Occupant = null;
        }
    }
}