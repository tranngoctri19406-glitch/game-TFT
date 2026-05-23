using UnityEngine;

public class UnitSellManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerGold playerGold;

    [Header("Sell Settings")]
    [SerializeField] private bool fullRefundByStar = true;

    [Header("Debug")]
    [SerializeField] private bool printDebug = true;

    private void Awake()
    {
        if (playerGold == null)
        {
            playerGold = FindObjectOfType<PlayerGold>();
        }
    }

    public bool TrySellUnit(GameObject unitObject)
    {
        if (CombatManager.IsCombatRunning)
        {
            Debug.Log("[UnitSellManager] Không thể bán khi đang combat.");
            return false;
        }

        if (unitObject == null)
        {
            return false;
        }

        UnitChampionIdentity identity = unitObject.GetComponent<UnitChampionIdentity>();

        if (identity == null || identity.ChampionData == null)
        {
            Debug.LogWarning("[UnitSellManager] Unit thiếu UnitChampionIdentity hoặc ChampionData.");
            return false;
        }

        UnitTeam team = unitObject.GetComponent<UnitTeam>();

        if (team != null && team.Team == BattleTeamType.Enemy)
        {
            Debug.Log("[UnitSellManager] Không thể bán quái/enemy.");
            return false;
        }

        GridOccupant occupant = unitObject.GetComponent<GridOccupant>();

        if (occupant != null && occupant.CurrentGrid != null)
        {
            occupant.CurrentGrid.ClearOccupant(occupant);
        }

        int sellValue = CalculateSellValue(identity);

        if (playerGold != null)
        {
            playerGold.AddGold(sellValue);
        }
        else
        {
            Debug.LogWarning("[UnitSellManager] Missing PlayerGold.");
        }

        if (printDebug)
        {
            Debug.Log($"[UnitSellManager] Sold {identity.ChampionData.championName} {identity.StarLevel} sao for {sellValue} gold.");
        }

        Destroy(unitObject);
        return true;
    }

    private int CalculateSellValue(UnitChampionIdentity identity)
    {
        int baseCost = Mathf.Max(1, identity.ChampionData.cost);
        int starLevel = Mathf.Clamp(identity.StarLevel, 1, 4);

        if (!fullRefundByStar)
        {
            return baseCost;
        }

        int multiplier = 1;

        for (int i = 1; i < starLevel; i++)
        {
            multiplier *= 3;
        }

        return baseCost * multiplier;
    }
}