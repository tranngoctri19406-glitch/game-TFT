using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BossRunManager : MonoBehaviour
{
    private class SavedUnitSlot
    {
        public TFTGrid grid;
        public Vector2Int coordinate;
        public Vector3 position;
        public Quaternion rotation;
    }

    [Header("References")]
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private MonsterSpawner monsterSpawner;
    [SerializeField] private PlayerGold playerGold;

    [Header("Boss Stages")]
    [SerializeField] private BossStageData[] bossStages;

    [Header("Player Lives")]
    [SerializeField] private int maxLives = 2;
    [SerializeField] private int currentLives = 2;

    [Header("Combat Check")]
    [SerializeField] private float combatStartCheckDelay = 1f;
    private float combatElapsedTime;

    [Header("UI")]
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text phaseText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameObject resultPanel;

    [Header("Debug")]
    [SerializeField] private bool printDebug = true;

    private int currentStageIndex;
    private RoundState currentState = RoundState.Planning;
    private bool runEnded;
    private bool isResolvingCombat;

    private readonly Dictionary<GameObject, SavedUnitSlot> savedPlayerSlots =
        new Dictionary<GameObject, SavedUnitSlot>();

    public RoundState CurrentState => currentState;
    public int CurrentStageNumber => currentStageIndex + 1;
    public int CurrentLives => currentLives;

    private void Awake()
    {
        if (combatManager == null)
        {
            combatManager = FindObjectOfType<CombatManager>();
        }

        if (monsterSpawner == null)
        {
            monsterSpawner = FindObjectOfType<MonsterSpawner>();
        }

        if (playerGold == null)
        {
            playerGold = FindObjectOfType<PlayerGold>();
        }

        if (combatManager != null)
        {
            combatManager.CombatEnded += OnCombatEnded;
        }

        currentLives = maxLives;
        currentStageIndex = 0;
        runEnded = false;
        isResolvingCombat = false;
        combatElapsedTime = 0f;

        DamageStatsManager.ResetRunDamage();

        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }

        SetState(RoundState.Planning);
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (combatManager != null)
        {
            combatManager.CombatEnded -= OnCombatEnded;
        }
    }

    private void Update()
    {
        RefreshUI();

        if (runEnded)
        {
            return;
        }

        if (currentState != RoundState.Combat)
        {
            return;
        }

        combatElapsedTime += Time.deltaTime;

        if (combatElapsedTime < combatStartCheckDelay)
        {
            return;
        }

        AutoCheckCombatEnd();
    }

    public void OnCombatButtonPressed()
    {
        Debug.Log("[BossRunManager] Combat button pressed.");

        if (runEnded)
        {
            return;
        }

        if (currentState == RoundState.Planning)
        {
            StartCurrentStage();
            return;
        }

        if (currentState == RoundState.Combat)
        {
            Debug.Log("[BossRunManager] Combat đang chạy, không bấm Đánh thêm.");
            return;
        }

        if (currentState == RoundState.Result)
        {
            Debug.Log("[BossRunManager] Đang ở trạng thái kết quả, không bắt đầu combat.");
            return;
        }
    }

    public void StartCurrentStage()
    {
        if (runEnded)
        {
            return;
        }

        if (currentState != RoundState.Planning)
        {
            return;
        }

        if (!HasAlivePlayerOnBoard())
        {
            Debug.LogWarning("[BossRunManager] Chưa có tướng nào trên bàn cờ. Hãy kéo tướng từ hàng chờ lên bàn trước khi đánh.");
            return;
        }

        BossStageData stageData = GetCurrentStageData();

        if (stageData == null)
        {
            Debug.LogWarning("[BossRunManager] Missing current boss stage data.");
            return;
        }

        if (combatManager == null)
        {
            Debug.LogError("[BossRunManager] CombatManager NULL - chưa gán CombatManager.");
            return;
        }

        if (monsterSpawner == null)
        {
            Debug.LogError("[BossRunManager] MonsterSpawner NULL - chưa gán MonsterSpawner.");
            return;
        }

        isResolvingCombat = false;
        combatElapsedTime = 0f;

        SavePlayerUnitSlots();
        HealPlayerUnitsOnly();

        bool spawnedSuccessfully = monsterSpawner.SpawnStage(stageData);

        if (!spawnedSuccessfully)
        {
            Debug.LogWarning("[BossRunManager] Spawn quái thất bại. Không bắt đầu combat và không qua màn.");
            ClearEnemies();
            SetState(RoundState.Planning);
            return;
        }

        if (!HasAliveEnemy())
        {
            Debug.LogWarning("[BossRunManager] Không tìm thấy enemy sau khi spawn. Không bắt đầu combat và không qua màn.");
            ClearEnemies();
            SetState(RoundState.Planning);
            return;
        }

        SetState(RoundState.Combat);

        if (printDebug)
        {
            UnitCombat[] allCombats = FindObjectsOfType<UnitCombat>();
            Debug.Log("[DEBUG] Tổng UnitCombat tìm thấy: " + allCombats.Length);

            foreach (UnitCombat unitCombat in allCombats)
            {
                if (unitCombat != null)
                {
                    Debug.Log($"[DEBUG] {unitCombat.name} | Team: {unitCombat.Team} | Alive: {unitCombat.IsAlive}");
                }
            }
        }

        Debug.Log("[BossRunManager] Gọi CombatManager.StartCombat()");
        combatManager.StartCombat();

        if (printDebug)
        {
            Debug.Log($"[BossRunManager] Start stage {CurrentStageNumber}: {stageData.stageName}");
        }
    }

    public void ForceEndCurrentCombat()
    {
        if (currentState != RoundState.Combat)
        {
            return;
        }

        Debug.Log("[BossRunManager] ForceEndCurrentCombat được gọi.");

        if (combatManager != null)
        {
            combatManager.EndCombat(CombatResult.Draw);
        }
        else
        {
            FinishStage(false, CombatResult.Draw);
        }
    }

    private void AutoCheckCombatEnd()
    {
        if (isResolvingCombat)
        {
            return;
        }

        bool hasPlayerAlive = HasAlivePlayerOnBoard();
        bool hasEnemyAlive = HasAliveEnemy();

        if (printDebug)
        {
            Debug.Log($"[BossRunManager] CheckCombatEnd | PlayerAlive: {hasPlayerAlive} | EnemyAlive: {hasEnemyAlive}");
        }

        if (hasPlayerAlive && hasEnemyAlive)
        {
            return;
        }

        if (hasPlayerAlive && !hasEnemyAlive)
        {
            FinishStage(false, CombatResult.PlayerWin);
            return;
        }

        if (!hasPlayerAlive && hasEnemyAlive)
        {
            FinishStage(true, CombatResult.EnemyWin);
            return;
        }

        Debug.LogWarning("[BossRunManager] Không tìm thấy cả player lẫn enemy. Không cho qua màn để tránh lỗi nhảy vòng.");
    }

    private void OnCombatEnded(CombatResult result)
    {
        // Không xử lý thắng/thua ở event này.
        // BossRunManager tự kiểm tra trong Update bằng AutoCheckCombatEnd().
    }

    private bool HasAlivePlayerOnBoard()
    {
        GridOccupant[] occupants = FindObjectsOfType<GridOccupant>();

        foreach (GridOccupant occupant in occupants)
        {
            if (occupant == null || occupant.CurrentGrid == null)
            {
                continue;
            }

            UnitTeam team = occupant.GetComponent<UnitTeam>();

            if (team != null && team.Team == BattleTeamType.Enemy)
            {
                continue;
            }

            UnitHealth health = occupant.GetComponent<UnitHealth>();

            if (health == null || health.IsDead)
            {
                continue;
            }

            string gridName = occupant.CurrentGrid.name.ToLower();

            bool isBoard =
                gridName.Contains("board") &&
                !gridName.Contains("enemy") &&
                !gridName.Contains("bench") &&
                !gridName.Contains("sell");

            if (isBoard)
            {
                return true;
            }
        }

        return false;
    }

    private bool HasAliveEnemy()
    {
        UnitTeam[] teams = FindObjectsOfType<UnitTeam>();

        foreach (UnitTeam team in teams)
        {
            if (team == null)
            {
                continue;
            }

            if (team.Team != BattleTeamType.Enemy)
            {
                continue;
            }

            UnitHealth health = team.GetComponent<UnitHealth>();

            if (health == null)
            {
                return true;
            }

            if (!health.IsDead)
            {
                return true;
            }
        }

        return false;
    }

    private void FinishStage(bool playerLost, CombatResult result)
    {
        if (isResolvingCombat)
        {
            return;
        }

        isResolvingCombat = true;
        SetState(RoundState.Result);

        BossStageData stageData = GetCurrentStageData();

        if (printDebug)
        {
            Debug.Log($"[BossRunManager] Combat result: {result}. Player lost: {playerLost}");
        }

        if (combatManager != null && CombatManager.IsCombatRunning)
        {
            combatManager.EndCombat(result);
        }

        if (playerLost)
        {
            currentLives--;

            if (printDebug)
            {
                Debug.Log($"[BossRunManager] Player lost 1 life. Lives left: {currentLives}/{maxLives}");
            }
        }

        ClearEnemies();
        RestorePlayerUnitsAfterCombat();

        if (currentLives <= 0)
        {
            LoseGame();
            return;
        }

        GiveReward(stageData);

        if (bossStages == null || bossStages.Length == 0)
        {
            Debug.LogWarning("[BossRunManager] Boss stages is empty.");
            SetState(RoundState.Planning);
            isResolvingCombat = false;
            return;
        }

        if (currentStageIndex >= bossStages.Length - 1)
        {
            WinGame();
            return;
        }

        currentStageIndex++;
        SetState(RoundState.Planning);
        isResolvingCombat = false;
        combatElapsedTime = 0f;

        if (printDebug)
        {
            Debug.Log($"[BossRunManager] Go to next stage: {CurrentStageNumber}");
        }

        RefreshUI();
    }

    private void GiveReward(BossStageData stageData)
    {
        if (stageData == null)
        {
            return;
        }

        if (playerGold != null)
        {
            playerGold.AddGold(stageData.rewardGold);
        }

        if (printDebug)
        {
            Debug.Log($"[BossRunManager] Reward gold: {stageData.rewardGold}");
        }
    }

    private void SavePlayerUnitSlots()
    {
        savedPlayerSlots.Clear();

        GridOccupant[] occupants = FindObjectsOfType<GridOccupant>();

        foreach (GridOccupant occupant in occupants)
        {
            if (occupant == null || occupant.CurrentGrid == null)
            {
                continue;
            }

            UnitTeam team = occupant.GetComponent<UnitTeam>();

            if (team != null && team.Team == BattleTeamType.Enemy)
            {
                continue;
            }

            SavedUnitSlot slot = new SavedUnitSlot
            {
                grid = occupant.CurrentGrid,
                coordinate = occupant.CurrentCoordinate,
                position = occupant.transform.position,
                rotation = occupant.transform.rotation
            };

            savedPlayerSlots[occupant.gameObject] = slot;
        }
    }

    private void RestorePlayerUnitsAfterCombat()
    {
        foreach (KeyValuePair<GameObject, SavedUnitSlot> pair in savedPlayerSlots)
        {
            GameObject unitObject = pair.Key;
            SavedUnitSlot slot = pair.Value;

            if (unitObject == null || slot == null)
            {
                continue;
            }

            GridOccupant occupant = unitObject.GetComponent<GridOccupant>();
            UnitHealth health = unitObject.GetComponent<UnitHealth>();
            UnitCombat combat = unitObject.GetComponent<UnitCombat>();

            if (health != null)
            {
                health.RefreshFromIdentity(true);
            }

            if (combat != null)
            {
                combat.ResetCombatState();
            }

            if (occupant == null)
            {
                unitObject.transform.position = slot.position;
                unitObject.transform.rotation = slot.rotation;
                continue;
            }

            if (occupant.CurrentGrid != null)
            {
                occupant.CurrentGrid.ClearOccupant(occupant);
            }

            bool restored = false;

            if (slot.grid != null && slot.grid.IsInside(slot.coordinate))
            {
                restored = slot.grid.TryPlace(occupant, slot.coordinate, true);
            }

            if (!restored)
            {
                unitObject.transform.position = slot.position;
            }

            unitObject.transform.rotation = slot.rotation;
        }

        savedPlayerSlots.Clear();
    }

    private void HealPlayerUnitsOnly()
    {
        UnitHealth[] allHealths = FindObjectsOfType<UnitHealth>();

        foreach (UnitHealth health in allHealths)
        {
            if (health == null)
            {
                continue;
            }

            UnitTeam team = health.GetComponent<UnitTeam>();

            if (team != null && team.Team == BattleTeamType.Enemy)
            {
                continue;
            }

            health.RefreshFromIdentity(true);
        }
    }

    private void ClearEnemies()
    {
        if (monsterSpawner != null)
        {
            monsterSpawner.ClearExistingMonsters();
            return;
        }

        UnitTeam[] teams = FindObjectsOfType<UnitTeam>();

        foreach (UnitTeam team in teams)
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

    private void WinGame()
    {
        runEnded = true;
        SetState(RoundState.Result);

        string message =
            "CHIẾN THẮNG!\n" +
            $"Bạn đã vượt qua toàn bộ {bossStages.Length} màn.\n" +
            $"Máu linh thú còn lại: {currentLives}/{maxLives}\n" +
            $"Tổng sát thương gây lên quái: {DamageStatsManager.TotalDamageToEnemies}";

        ShowResult(message);
    }

    private void LoseGame()
    {
        runEnded = true;
        SetState(RoundState.Result);

        string message =
            "THẤT BẠI!\n" +
            "Linh thú đã hết máu.\n" +
            $"Bạn dừng lại ở màn {CurrentStageNumber}.\n" +
            $"Tổng sát thương gây lên quái: {DamageStatsManager.TotalDamageToEnemies}";

        ShowResult(message);
    }

    private void ShowResult(string message)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }

        if (resultText != null)
        {
            resultText.text = message;
        }
    }

    private BossStageData GetCurrentStageData()
    {
        if (bossStages == null || bossStages.Length == 0)
        {
            return null;
        }

        if (currentStageIndex < 0 || currentStageIndex >= bossStages.Length)
        {
            return null;
        }

        return bossStages[currentStageIndex];
    }

    private void SetState(RoundState newState)
    {
        currentState = newState;
        RefreshUI();
    }

    private void RefreshUI()
    {
        BossStageData stageData = GetCurrentStageData();
        int totalStages = bossStages != null && bossStages.Length > 0 ? bossStages.Length : 10;

        if (stageText != null)
        {
            stageText.text = stageData != null
                ? $"Màn {CurrentStageNumber}/{totalStages}"
                : "Màn ?/?";
        }

        if (livesText != null)
        {
            livesText.text = $"Máu linh thú: {currentLives}/{maxLives}";
        }

        if (damageText != null)
        {
            damageText.text = $"Tổng sát thương: {DamageStatsManager.TotalDamageToEnemies}";
        }

        if (phaseText != null)
        {
            switch (currentState)
            {
                case RoundState.Planning:
                    phaseText.text = "Chuẩn bị";
                    break;

                case RoundState.Combat:
                    phaseText.text = "Đang đánh";
                    break;

                case RoundState.Result:
                    phaseText.text = runEnded ? "Kết thúc" : "Kết quả";
                    break;
            }
        }
    }
}