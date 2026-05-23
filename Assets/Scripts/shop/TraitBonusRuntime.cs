using System.Collections.Generic;
using UnityEngine;

public static class TraitBonusRuntime
{
    private static readonly Dictionary<TraitType, int> traitCounts = new Dictionary<TraitType, int>();

    public static TFTGrid BoardGrid { get; private set; }

    public static void SetBoardGrid(TFTGrid boardGrid)
    {
        BoardGrid = boardGrid;
    }

    public static void SetTraitCount(TraitType trait, int count)
    {
        traitCounts[trait] = Mathf.Max(0, count);
    }

    public static int GetTraitCount(TraitType trait)
    {
        if (traitCounts.TryGetValue(trait, out int count))
        {
            return count;
        }

        return 0;
    }

    public static bool CanReceiveTraitBonus(UnitChampionIdentity identity)
    {
        if (identity == null)
        {
            return false;
        }

        UnitTeam team = identity.GetComponent<UnitTeam>();

        if (team != null && team.Team != BattleTeamType.Player)
        {
            return false;
        }

        GridOccupant occupant = identity.GetComponent<GridOccupant>();

        if (occupant == null || occupant.CurrentGrid == null)
        {
            return false;
        }

        if (BoardGrid != null && occupant.CurrentGrid != BoardGrid)
        {
            return false;
        }

        return true;
    }

    public static bool HasTrait(UnitChampionIdentity identity, TraitType trait)
    {
        if (identity == null || identity.ChampionData == null)
        {
            return false;
        }

        return identity.ChampionData.trait1 == trait || identity.ChampionData.trait2 == trait;
    }

    public static float GetDamageMultiplier(UnitChampionIdentity identity)
    {
        if (!CanReceiveTraitBonus(identity))
        {
            return 1f;
        }

        float multiplier = 1f;

        if (HasTrait(identity, TraitType.Mafia))
        {
            int mafiaCount = GetTraitCount(TraitType.Mafia);

            if (mafiaCount >= 5)
            {
                multiplier *= 1.35f;
            }
            else if (mafiaCount >= 3)
            {
                multiplier *= 1.20f;
            }
            else if (mafiaCount >= 2)
            {
                multiplier *= 1.10f;
            }
        }

        return multiplier;
    }

    public static float GetHealthMultiplier(UnitChampionIdentity identity)
    {
        if (!CanReceiveTraitBonus(identity))
        {
            return 1f;
        }

        float multiplier = 1f;

        if (HasTrait(identity, TraitType.Tycoon))
        {
            int tycoonCount = GetTraitCount(TraitType.Tycoon);

            if (tycoonCount >= 5)
            {
                multiplier *= 1.35f;
            }
            else if (tycoonCount >= 3)
            {
                multiplier *= 1.20f;
            }
            else if (tycoonCount >= 2)
            {
                multiplier *= 1.10f;
            }
        }

        return multiplier;
    }

    public static float GetArmorMultiplier(UnitChampionIdentity identity)
    {
        if (!CanReceiveTraitBonus(identity))
        {
            return 1f;
        }

        float multiplier = 1f;

        if (HasTrait(identity, TraitType.Tycoon))
        {
            int tycoonCount = GetTraitCount(TraitType.Tycoon);

            if (tycoonCount >= 5)
            {
                multiplier *= 1.30f;
            }
            else if (tycoonCount >= 3)
            {
                multiplier *= 1.20f;
            }
            else if (tycoonCount >= 2)
            {
                multiplier *= 1.10f;
            }
        }

        return multiplier;
    }

    public static float GetCritChance(UnitChampionIdentity identity)
    {
        if (!CanReceiveTraitBonus(identity))
        {
            return 0f;
        }

        if (!HasTrait(identity, TraitType.StreetAssassin))
        {
            return 0f;
        }

        int assassinCount = GetTraitCount(TraitType.StreetAssassin);

        if (assassinCount >= 5)
        {
            return 0.50f;
        }

        if (assassinCount >= 3)
        {
            return 0.30f;
        }

        if (assassinCount >= 2)
        {
            return 0.15f;
        }

        return 0f;
    }

    public static float GetCritDamageMultiplier(UnitChampionIdentity identity)
    {
        if (!CanReceiveTraitBonus(identity))
        {
            return 1.5f;
        }

        if (!HasTrait(identity, TraitType.StreetAssassin))
        {
            return 1.5f;
        }

        int assassinCount = GetTraitCount(TraitType.StreetAssassin);

        if (assassinCount >= 5)
        {
            return 2.2f;
        }

        if (assassinCount >= 3)
        {
            return 1.9f;
        }

        if (assassinCount >= 2)
        {
            return 1.6f;
        }

        return 1.5f;
    }
}