using UnityEngine;

public class BenchUnitSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid benchGrid;
    [SerializeField] private UnitMergeManager mergeManager;

    private void Awake()
    {
        if (mergeManager == null)
        {
            mergeManager = FindObjectOfType<UnitMergeManager>();
        }
    }

    public bool TrySpawnToBench(ChampionData championData, out GameObject spawnedUnit)
    {
        spawnedUnit = null;

        if (championData == null)
        {
            Debug.LogWarning("[BenchUnitSpawner] Missing ChampionData.");
            return false;
        }

        if (championData.unitPrefab == null)
        {
            Debug.LogWarning($"[BenchUnitSpawner] {championData.championName} is missing unit prefab.");
            return false;
        }

        if (benchGrid == null)
        {
            Debug.LogWarning("[BenchUnitSpawner] Missing Bench Grid.");
            return false;
        }

        if (mergeManager == null)
        {
            mergeManager = FindObjectOfType<UnitMergeManager>();
        }

        for (int y = 0; y < benchGrid.Rows; y++)
        {
            for (int x = 0; x < benchGrid.Columns; x++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);
                GridCell cell = benchGrid.GetCell(coordinate);

                if (cell == null || cell.IsOccupied)
                {
                    continue;
                }

                spawnedUnit = Instantiate(championData.unitPrefab);
                spawnedUnit.name = $"Unit_{championData.championName}";

                UnitChampionIdentity identity = spawnedUnit.GetComponent<UnitChampionIdentity>();

                if (identity != null)
                {
                    identity.SetChampionData(championData);
                    identity.SetStarLevel(1);
                }
                else
                {
                    Debug.LogWarning("[BenchUnitSpawner] Spawned unit missing UnitChampionIdentity.");
                }

                GridOccupant occupant = spawnedUnit.GetComponent<GridOccupant>();

                if (occupant == null)
                {
                    Debug.LogWarning("[BenchUnitSpawner] Spawned unit missing GridOccupant.");
                    Destroy(spawnedUnit);
                    spawnedUnit = null;
                    return false;
                }

                bool placed = benchGrid.TryPlace(occupant, coordinate, true);

                if (!placed)
                {
                    Destroy(spawnedUnit);
                    spawnedUnit = null;
                    return false;
                }

                if (mergeManager != null && identity != null)
                {
                    mergeManager.TryMergeAfterPurchase(identity);
                }

                Debug.Log($"[BenchUnitSpawner] Spawned {championData.championName} on Bench cell {coordinate}");
                return true;
            }
        }

        Debug.Log("[BenchUnitSpawner] Bench is full.");
        return false;
    }
}