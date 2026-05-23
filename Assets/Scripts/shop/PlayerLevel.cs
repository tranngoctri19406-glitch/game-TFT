using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    [Header("Level")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXP = 0;

    [Header("XP Settings")]
    [SerializeField] private int buyXPCost = 4;
    [SerializeField] private int xpPerBuy = 4;

    private readonly int[] xpToNextLevel =
    {
        0,  // level 0 unused
        2,  // level 1 -> 2
        6,  // level 2 -> 3
        10, // level 3 -> 4
        20, // level 4 -> 5
        36, // level 5 -> 6
        56, // level 6 -> 7
        80, // level 7 -> 8
        100 // level 8 -> 9
    };

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;
    public int BuyXPCost => buyXPCost;

    public int XPNeeded
    {
        get
        {
            if (currentLevel >= xpToNextLevel.Length)
            {
                return 0;
            }

            return xpToNextLevel[currentLevel];
        }
    }

    public bool IsMaxLevel => currentLevel >= 9;

    public bool TryBuyXP(PlayerGold playerGold)
    {
        if (playerGold == null)
        {
            Debug.LogWarning("[PlayerLevel] Missing PlayerGold.");
            return false;
        }

        if (IsMaxLevel)
        {
            Debug.Log("[PlayerLevel] Already max level.");
            return false;
        }

        if (!playerGold.TrySpendGold(buyXPCost))
        {
            return false;
        }

        AddXP(xpPerBuy);
        return true;
    }

    public void AddXP(int amount)
    {
        if (IsMaxLevel)
        {
            return;
        }

        currentXP += amount;

        while (!IsMaxLevel && currentXP >= XPNeeded)
        {
            currentXP -= XPNeeded;
            currentLevel++;

            Debug.Log($"[PlayerLevel] Level up! Current level: {currentLevel}");
        }

        Debug.Log($"[PlayerLevel] XP: {currentXP}/{XPNeeded}");
    }
}