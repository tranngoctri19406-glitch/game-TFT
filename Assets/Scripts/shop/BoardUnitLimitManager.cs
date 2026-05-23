using System.Reflection;
using UnityEngine;

public class BoardUnitLimitManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid boardGrid;
    [SerializeField] private MonoBehaviour playerLevelComponent;

    [Header("Fallback")]
    [SerializeField] private int fallbackBoardUnitLimit = 1;

    [Header("Debug")]
    [SerializeField] private bool printDebug = true;

    public int BoardUnitLimit => GetBoardUnitLimit();
    public int CurrentPlayerUnitsOnBoard => CountPlayerUnitsOnBoard();

    private void Awake()
    {
        AutoFindReferences();
    }

    private void AutoFindReferences()
    {
        if (boardGrid == null)
        {
            TFTGrid[] grids = FindObjectsOfType<TFTGrid>();

            foreach (TFTGrid grid in grids)
            {
                if (grid != null && grid.name.ToLower().Contains("board"))
                {
                    boardGrid = grid;
                    break;
                }
            }
        }

        // Nếu đang gán nhầm PlayerGold thì bỏ ra và tự tìm PlayerLevel.
        if (playerLevelComponent != null)
        {
            string assignedTypeName = playerLevelComponent.GetType().Name.ToLower();

            if (!assignedTypeName.Contains("playerlevel"))
            {
                playerLevelComponent = null;
            }
        }

        if (playerLevelComponent == null)
        {
            MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>();

            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour == null)
                {
                    continue;
                }

                string typeName = behaviour.GetType().Name.ToLower();

                if (typeName.Contains("playerlevel"))
                {
                    playerLevelComponent = behaviour;
                    break;
                }
            }
        }
    }

    public bool CanAddUnitToBoard(TFTGrid originalGrid, TFTGrid targetGrid)
    {
        AutoFindReferences();

        if (targetGrid == null)
        {
            return false;
        }

        if (boardGrid == null)
        {
            Debug.LogWarning("[BoardUnitLimit] Missing BoardGridSystem. Allow placement.");
            return true;
        }

        // Không đặt vào BoardGridSystem thì không giới hạn.
        if (targetGrid != boardGrid)
        {
            return true;
        }

        // Kéo quân đã ở trên board sang ô khác thì cho phép.
        if (originalGrid == boardGrid)
        {
            return true;
        }

        int currentPlayerUnits = CountPlayerUnitsOnBoard();
        int limit = GetBoardUnitLimit();

        if (printDebug)
        {
            Debug.Log($"[BoardUnitLimit] Player units on board: {currentPlayerUnits}/{limit}");
        }

        if (currentPlayerUnits >= limit)
        {
            if (printDebug)
            {
                Debug.Log($"[BoardUnitLimit] Không thể đặt thêm. Đã đạt giới hạn {currentPlayerUnits}/{limit}.");
            }

            return false;
        }

        return true;
    }

    public int CountPlayerUnitsOnBoard()
    {
        AutoFindReferences();

        if (boardGrid == null)
        {
            return 0;
        }

        int count = 0;

        GridOccupant[] occupants = FindObjectsOfType<GridOccupant>();

        foreach (GridOccupant occupant in occupants)
        {
            if (occupant == null)
            {
                continue;
            }

            if (occupant.CurrentGrid != boardGrid)
            {
                continue;
            }

            UnitTeam team = occupant.GetComponent<UnitTeam>();

            // Enemy không tính vào giới hạn quân của người chơi.
            if (team != null && team.Team == BattleTeamType.Enemy)
            {
                continue;
            }

            count++;
        }

        return count;
    }

    private int GetBoardUnitLimit()
    {
        AutoFindReferences();

        int level = TryReadPlayerLevel();

        if (level <= 0)
        {
            level = fallbackBoardUnitLimit;
        }

        return Mathf.Max(1, level);
    }

    private int TryReadPlayerLevel()
    {
        if (playerLevelComponent == null)
        {
            if (printDebug)
            {
                Debug.LogWarning("[BoardUnitLimit] Missing PlayerLevel. Using fallback limit.");
            }

            return fallbackBoardUnitLimit;
        }

        object target = playerLevelComponent;
        System.Type type = target.GetType();

        string[] possibleNames =
        {
            "CurrentLevel",
            "Level",
            "PlayerLevel",
            "currentLevel",
            "level",
            "playerLevel"
        };

        foreach (string name in possibleNames)
        {
            PropertyInfo property = type.GetProperty(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (property != null && property.PropertyType == typeof(int))
            {
                return (int)property.GetValue(target);
            }

            FieldInfo field = type.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (field != null && field.FieldType == typeof(int))
            {
                return (int)field.GetValue(target);
            }
        }

        Debug.LogWarning($"[BoardUnitLimit] Không đọc được level từ {type.Name}. Using fallback limit.");
        return fallbackBoardUnitLimit;
    }
}