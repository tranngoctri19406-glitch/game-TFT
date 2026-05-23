using System.Collections.Generic;
using UnityEngine;

public class ChampionShop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerGold playerGold;
    [SerializeField] private PlayerLevel playerLevel;
    [SerializeField] private BenchUnitSpawner benchUnitSpawner;

    [Header("Shop UI")]
    [SerializeField] private ShopSlotUI[] shopSlots;

    [Header("Shop Settings")]
    [SerializeField] private ChampionData[] championPool;
    [SerializeField] private int shopSlotCount = 5;
    [SerializeField] private int refreshCost = 2;

    private ChampionData[] currentShop;

    private void Awake()
    {
        if (playerGold == null)
        {
            playerGold = GetComponent<PlayerGold>();
        }

        if (playerLevel == null)
        {
            playerLevel = GetComponent<PlayerLevel>();
        }

        if (benchUnitSpawner == null)
        {
            benchUnitSpawner = GetComponent<BenchUnitSpawner>();
        }

        currentShop = new ChampionData[shopSlotCount];
    }

    private void Start()
    {
        InitializeSlots();
        RefreshShop(false);
    }

    private void InitializeSlots()
    {
        if (shopSlots == null)
        {
            return;
        }

        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (shopSlots[i] != null)
            {
                shopSlots[i].Initialize(this, i);
            }
        }
    }

    public void RefreshShop(bool chargeGold)
    {
        if (chargeGold)
        {
            if (playerGold == null)
            {
                Debug.LogWarning("[Shop] Missing PlayerGold.");
                return;
            }

            if (!playerGold.TrySpendGold(refreshCost))
            {
                Debug.Log("[Shop] Not enough gold to refresh.");
                return;
            }
        }

        for (int i = 0; i < shopSlotCount; i++)
        {
            ChampionData champion = GetRandomChampionByLevel();
            currentShop[i] = champion;

            if (shopSlots != null && i < shopSlots.Length && shopSlots[i] != null)
            {
                shopSlots[i].SetChampion(champion);
            }
        }

        Debug.Log("[Shop] Refreshed shop.");
    }

    public void BuySlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= currentShop.Length)
        {
            return;
        }

        ChampionData champion = currentShop[slotIndex];

        if (champion == null)
        {
            Debug.Log($"[Shop] Slot {slotIndex} is empty.");
            return;
        }

        if (playerGold == null || benchUnitSpawner == null)
        {
            Debug.LogWarning("[Shop] Missing PlayerGold or BenchUnitSpawner.");
            return;
        }

        if (!playerGold.TrySpendGold(champion.cost))
        {
            Debug.Log($"[Shop] Not enough gold to buy {champion.championName}.");
            return;
        }

        bool spawned = benchUnitSpawner.TrySpawnToBench(champion, out GameObject spawnedUnit);

        if (!spawned)
        {
            playerGold.AddGold(champion.cost);
            Debug.Log("[Shop] Purchase failed. Gold refunded.");
            return;
        }

        currentShop[slotIndex] = null;

        if (shopSlots != null && slotIndex < shopSlots.Length && shopSlots[slotIndex] != null)
        {
            shopSlots[slotIndex].SetChampion(null);
        }

        Debug.Log($"[Shop] Bought {champion.championName}.");
    }

    private ChampionData GetRandomChampionByLevel()
    {
        if (championPool == null || championPool.Length == 0)
        {
            Debug.LogWarning("[Shop] Champion pool is empty.");
            return null;
        }

        int level = playerLevel != null ? playerLevel.CurrentLevel : 1;
        int targetCost = RollChampionCost(level);

        List<ChampionData> candidates = new List<ChampionData>();

        foreach (ChampionData champion in championPool)
        {
            if (champion == null)
            {
                continue;
            }

            if (champion.cost == targetCost)
            {
                candidates.Add(champion);
            }
        }

        if (candidates.Count == 0)
        {
            return championPool[Random.Range(0, championPool.Length)];
        }

        return candidates[Random.Range(0, candidates.Count)];
    }

    private int RollChampionCost(int level)
    {
        int[] odds = GetCostOdds(level);

        int roll = Random.Range(1, 101);
        int total = 0;

        for (int i = 0; i < odds.Length; i++)
        {
            total += odds[i];

            if (roll <= total)
            {
                return i + 1;
            }
        }

        return 1;
    }

    private int[] GetCostOdds(int level)
    {
        switch (level)
        {
            case 1:
                return new int[] { 100, 0, 0, 0, 0 };

            case 2:
                return new int[] { 100, 0, 0, 0, 0 };

            case 3:
                return new int[] { 75, 25, 0, 0, 0 };

            case 4:
                return new int[] { 55, 30, 15, 0, 0 };

            case 5:
                return new int[] { 45, 33, 20, 2, 0 };

            case 6:
                return new int[] { 30, 40, 25, 5, 0 };

            case 7:
                return new int[] { 19, 30, 35, 15, 1 };

            case 8:
                return new int[] { 18, 25, 32, 22, 3 };

            case 9:
                return new int[] { 10, 15, 30, 30, 15 };

            default:
                return new int[] { 100, 0, 0, 0, 0 };
        }
    }
}