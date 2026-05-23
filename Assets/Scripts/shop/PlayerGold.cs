using UnityEngine;

public class PlayerGold : MonoBehaviour
{
    [SerializeField] private int currentGold = 10;

    public int CurrentGold => currentGold;

    public bool CanAfford(int amount)
    {
        return currentGold >= amount;
    }

    public bool TrySpendGold(int amount)
    {
        if (!CanAfford(amount))
        {
            Debug.Log($"[Gold] Not enough gold. Need {amount}, current {currentGold}");
            return false;
        }

        currentGold -= amount;
        Debug.Log($"[Gold] Spent {amount}. Remaining gold: {currentGold}");

        return true;
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        Debug.Log($"[Gold] Added {amount}. Current gold: {currentGold}");
    }
}