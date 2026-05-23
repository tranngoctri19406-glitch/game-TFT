using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid enemyGrid;

    [Header("Debug")]
    [SerializeField] private bool printDebug = true;

    private readonly List<GameObject> spawnedMonsters = new List<GameObject>();

    private void Awake()
    {
        if (enemyGrid == null)
        {
            GameObject enemyGridObject = GameObject.Find("EnemyGridSystem");

            if (enemyGridObject != null)
            {
                enemyGrid = enemyGridObject.GetComponent<TFTGrid>();
            }
        }
    }

    public bool SpawnStage(BossStageData stageData)
    {
        ClearExistingMonsters();

        if (stageData == null)
        {
            Debug.LogWarning("[MonsterSpawner] Missing BossStageData.");
            return false;
        }

        if (enemyGrid == null)
        {
            Debug.LogWarning("[MonsterSpawner] Missing EnemyGrid.");
            return false;
        }

        SpawnBoss(stageData);
        SpawnNormalMonsters(stageData);

        if (printDebug)
        {
            Debug.Log($"[MonsterSpawner] Spawned {spawnedMonsters.Count} monster(s) for {stageData.stageName}.");
        }

        return spawnedMonsters.Count > 0;
    }

    private void SpawnBoss(BossStageData stageData)
    {
        if (stageData.bossMonster == null)
        {
            Debug.LogWarning($"[MonsterSpawner] {stageData.stageName} missing bossMonster.");
            return;
        }

        Vector2Int bossCoordinate = stageData.bossCoordinate;

        if (!enemyGrid.IsInside(bossCoordinate))
        {
            bossCoordinate = FindFirstEmptyCell();

            if (bossCoordinate.x < 0)
            {
                Debug.LogWarning("[MonsterSpawner] EnemyGrid full. Cannot spawn boss.");
                return;
            }
        }

        SpawnMonster(stageData.bossMonster, stageData.bossStarLevel, bossCoordinate);
    }

    private void SpawnNormalMonsters(BossStageData stageData)
    {
        if (stageData.normalMonsterCount <= 0)
        {
            return;
        }

        if (stageData.normalMonsters == null || stageData.normalMonsters.Length == 0)
        {
            Debug.LogWarning($"[MonsterSpawner] {stageData.stageName} has normalMonsterCount but normalMonsters is empty.");
            return;
        }

        for (int i = 0; i < stageData.normalMonsterCount; i++)
        {
            ChampionData monsterData = stageData.normalMonsters[i % stageData.normalMonsters.Length];

            if (monsterData == null)
            {
                continue;
            }

            Vector2Int coordinate = FindFirstEmptyCell();

            if (coordinate.x < 0)
            {
                Debug.LogWarning("[MonsterSpawner] EnemyGrid full. Cannot spawn normal monster.");
                return;
            }

            SpawnMonster(monsterData, stageData.normalMonsterStarLevel, coordinate);
        }
    }

    private void SpawnMonster(ChampionData monsterData, int starLevel, Vector2Int coordinate)
    {
        if (monsterData == null)
        {
            return;
        }

        if (monsterData.unitPrefab == null)
        {
            Debug.LogWarning($"[MonsterSpawner] {monsterData.championName} missing unitPrefab.");
            return;
        }

        GameObject monsterObject = Instantiate(monsterData.unitPrefab);
        monsterObject.name = $"Enemy_{monsterData.championName}_{starLevel}Star";

        UnitTeam team = monsterObject.GetComponent<UnitTeam>();

        if (team == null)
        {
            team = monsterObject.AddComponent<UnitTeam>();
        }

        team.SetTeam(BattleTeamType.Enemy);

        UnitChampionIdentity identity = monsterObject.GetComponent<UnitChampionIdentity>();

        if (identity != null)
        {
            identity.SetChampionData(monsterData);
            identity.SetStarLevel(starLevel);
        }
        else
        {
            Debug.LogWarning($"[MonsterSpawner] {monsterObject.name} missing UnitChampionIdentity.");
        }

        UnitHealth health = monsterObject.GetComponent<UnitHealth>();

        if (health == null)
        {
            health = monsterObject.AddComponent<UnitHealth>();
        }

        health.RefreshFromIdentity(true);

        UnitCombat combat = monsterObject.GetComponent<UnitCombat>();

        if (combat == null)
        {
            combat = monsterObject.AddComponent<UnitCombat>();
        }

        combat.ResetCombatState();

        GridDraggableUnit draggable = monsterObject.GetComponent<GridDraggableUnit>();

        if (draggable != null)
        {
            draggable.enabled = false;
        }

        GridOccupant occupant = monsterObject.GetComponent<GridOccupant>();

        if (occupant == null)
        {
            Debug.LogWarning($"[MonsterSpawner] {monsterObject.name} missing GridOccupant.");
            Destroy(monsterObject);
            return;
        }

        bool placed = enemyGrid.TryPlace(occupant, coordinate, true);

        if (!placed)
        {
            Debug.LogWarning($"[MonsterSpawner] Failed to place {monsterObject.name} at {coordinate}.");
            Destroy(monsterObject);
            return;
        }

        spawnedMonsters.Add(monsterObject);

        if (printDebug)
        {
            Debug.Log($"[MonsterSpawner] Spawned {monsterObject.name} at {coordinate}.");
        }
    }

    private Vector2Int FindFirstEmptyCell()
    {
        if (enemyGrid == null)
        {
            return new Vector2Int(-1, -1);
        }

        for (int y = 0; y < enemyGrid.Rows; y++)
        {
            for (int x = 0; x < enemyGrid.Columns; x++)
            {
                Vector2Int coordinate = new Vector2Int(x, y);
                GridCell cell = enemyGrid.GetCell(coordinate);

                if (cell != null && !cell.IsOccupied)
                {
                    return coordinate;
                }
            }
        }

        return new Vector2Int(-1, -1);
    }

    public void ClearExistingMonsters()
    {
        for (int i = spawnedMonsters.Count - 1; i >= 0; i--)
        {
            GameObject monsterObject = spawnedMonsters[i];

            if (monsterObject == null)
            {
                spawnedMonsters.RemoveAt(i);
                continue;
            }

            GridOccupant occupant = monsterObject.GetComponent<GridOccupant>();

            if (occupant != null && occupant.CurrentGrid != null)
            {
                occupant.CurrentGrid.ClearOccupant(occupant);
            }

            Destroy(monsterObject);
            spawnedMonsters.RemoveAt(i);
        }

        UnitTeam[] allTeams = FindObjectsOfType<UnitTeam>();

        foreach (UnitTeam team in allTeams)
        {
            if (team == null || team.Team != BattleTeamType.Enemy)
            {
                continue;
            }

            GridOccupant occupant = team.GetComponent<GridOccupant>();

            if (occupant != null && occupant.CurrentGrid != null)
            {
                occupant.CurrentGrid.ClearOccupant(occupant);
            }

            Destroy(team.gameObject);
        }
    }
}