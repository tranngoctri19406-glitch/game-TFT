using System.Collections.Generic;
using UnityEngine;

public class UnitMergeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid boardGrid;

    [Header("Merge Settings")]
    [SerializeField] private int requiredCopies = 3;
    [SerializeField] private int maxStarLevel = 4;

    public void TryMergeAfterPurchase(UnitChampionIdentity newestUnit)
    {
        if (newestUnit == null || newestUnit.ChampionData == null)
        {
            return;
        }

        bool merged;

        do
        {
            merged = TryMergeOneStep(newestUnit);
        }
        while (merged && newestUnit != null && newestUnit.StarLevel < maxStarLevel);
    }

    private bool TryMergeOneStep(UnitChampionIdentity newestUnit)
    {
        if (newestUnit == null || newestUnit.ChampionData == null)
        {
            return false;
        }

        if (newestUnit.StarLevel >= maxStarLevel)
        {
            return false;
        }

        List<UnitChampionIdentity> matches = FindMatchingUnits(
            newestUnit.ChampionData,
            newestUnit.StarLevel
        );

        if (matches.Count < requiredCopies)
        {
            return false;
        }

        UnitChampionIdentity anchorUnit = PickAnchorUnit(matches, newestUnit);

        if (anchorUnit == null)
        {
            return false;
        }

        int oldStar = anchorUnit.StarLevel;
        int destroyedCount = 0;

        foreach (UnitChampionIdentity unit in matches)
        {
            if (unit == null || unit == anchorUnit)
            {
                continue;
            }

            GridOccupant occupant = unit.GetComponent<GridOccupant>();

            if (occupant != null && occupant.CurrentGrid != null)
            {
                occupant.CurrentGrid.ClearOccupant(occupant);
            }

            Destroy(unit.gameObject);
            destroyedCount++;

            if (destroyedCount >= requiredCopies - 1)
            {
                break;
            }
        }

        anchorUnit.SetStarLevel(oldStar + 1);

        Debug.Log($"[Merge] {anchorUnit.ChampionData.championName}: {oldStar}★ -> {anchorUnit.StarLevel}★");

        return true;
    }

    private List<UnitChampionIdentity> FindMatchingUnits(ChampionData championData, int starLevel)
    {
        List<UnitChampionIdentity> result = new List<UnitChampionIdentity>();

        UnitChampionIdentity[] allUnits = FindObjectsOfType<UnitChampionIdentity>();

        foreach (UnitChampionIdentity unit in allUnits)
        {
            if (unit == null || unit.ChampionData == null)
            {
                continue;
            }

            if (unit.ChampionData != championData)
            {
                continue;
            }

            if (unit.StarLevel != starLevel)
            {
                continue;
            }

            GridOccupant occupant = unit.GetComponent<GridOccupant>();

            if (occupant == null || occupant.CurrentGrid == null)
            {
                continue;
            }

            result.Add(unit);
        }

        return result;
    }

    private UnitChampionIdentity PickAnchorUnit(List<UnitChampionIdentity> matches, UnitChampionIdentity newestUnit)
    {
        if (boardGrid != null)
        {
            foreach (UnitChampionIdentity unit in matches)
            {
                GridOccupant occupant = unit.GetComponent<GridOccupant>();

                if (occupant != null && occupant.CurrentGrid == boardGrid)
                {
                    return unit;
                }
            }
        }

        if (matches.Contains(newestUnit))
        {
            return newestUnit;
        }

        return matches.Count > 0 ? matches[0] : null;
    }
}