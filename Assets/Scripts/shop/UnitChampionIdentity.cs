using UnityEngine;

public class UnitChampionIdentity : MonoBehaviour
{
    [SerializeField] private ChampionData championData;
    [SerializeField, Range(1, 4)] private int starLevel = 1;

    public ChampionData ChampionData => championData;
    public int StarLevel => starLevel;

    public TraitType Trait1 => championData != null ? championData.trait1 : TraitType.Mafia;
    public TraitType Trait2 => championData != null ? championData.trait2 : TraitType.Mafia;

    public int MaxHealth
    {
        get
        {
            if (championData == null)
            {
                return 1;
            }

            float value = championData.maxHealth;
            value *= GetHealthMultiplier();
            value *= TraitBonusRuntime.GetHealthMultiplier(this);

            return Mathf.RoundToInt(value);
        }
    }

    public int AttackDamage
    {
        get
        {
            if (championData == null)
            {
                return 1;
            }

            float value = championData.attackDamage;
            value *= GetDamageMultiplier();
            value *= TraitBonusRuntime.GetDamageMultiplier(this);

            return Mathf.RoundToInt(value);
        }
    }

    public int Armor
    {
        get
        {
            if (championData == null)
            {
                return 0;
            }

            float value = championData.armor;
            value *= GetArmorMultiplier();
            value *= TraitBonusRuntime.GetArmorMultiplier(this);

            return Mathf.RoundToInt(value);
        }
    }

    public float AttackSpeed
    {
        get
        {
            if (championData == null)
            {
                return 0.5f;
            }

            float value = championData.attackSpeed;
            value *= GetAttackSpeedMultiplier();

            return value;
        }
    }

    public int MaxMana
    {
        get
        {
            if (championData == null)
            {
                return 0;
            }

            return championData.maxMana;
        }
    }

    public float CritChance => TraitBonusRuntime.GetCritChance(this);
    public float CritDamageMultiplier => TraitBonusRuntime.GetCritDamageMultiplier(this);

    public void SetChampionData(ChampionData data)
    {
        championData = data;
        starLevel = Mathf.Clamp(starLevel, 1, 4);

        RefreshAllVisuals();
        RefreshHealth(true);
        RenameUnit();
    }

    public void SetStarLevel(int newStarLevel)
    {
        starLevel = Mathf.Clamp(newStarLevel, 1, 4);

        RefreshAllVisuals();
        RefreshHealth(true);
        RenameUnit();
    }

    public void UpgradeStar()
    {
        SetStarLevel(starLevel + 1);
    }

    public string GetStarText()
    {
        return $"{starLevel} sao";
    }

    private float GetHealthMultiplier()
    {
        switch (starLevel)
        {
            case 1: return 1f;
            case 2: return 1.8f;
            case 3: return 3.2f;
            case 4: return 5.0f;
            default: return 1f;
        }
    }

    private float GetDamageMultiplier()
    {
        switch (starLevel)
        {
            case 1: return 1f;
            case 2: return 1.7f;
            case 3: return 3.0f;
            case 4: return 4.6f;
            default: return 1f;
        }
    }

    private float GetArmorMultiplier()
    {
        switch (starLevel)
        {
            case 1: return 1f;
            case 2: return 1.35f;
            case 3: return 1.8f;
            case 4: return 2.4f;
            default: return 1f;
        }
    }

    private float GetAttackSpeedMultiplier()
    {
        switch (starLevel)
        {
            case 1: return 1f;
            case 2: return 1.12f;
            case 3: return 1.25f;
            case 4: return 1.4f;
            default: return 1f;
        }
    }

    private void RefreshAllVisuals()
    {
        UnitPortraitVisual[] portraitVisuals = GetComponentsInChildren<UnitPortraitVisual>(true);

        foreach (UnitPortraitVisual visual in portraitVisuals)
        {
            if (visual != null)
            {
                visual.RefreshVisual();
            }
        }
    }

    private void RefreshHealth(bool healToFull)
    {
        UnitHealth health = GetComponent<UnitHealth>();

        if (health != null)
        {
            health.RefreshFromIdentity(healToFull);
        }
    }

    private void RenameUnit()
    {
        if (championData == null)
        {
            return;
        }

        gameObject.name = $"Unit_{championData.championName}_{starLevel}Star";
    }
}