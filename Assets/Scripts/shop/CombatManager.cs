using System;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public static bool IsCombatRunning { get; private set; }

    public event Action<CombatResult> CombatEnded;

    [SerializeField] private bool printCombatLog = true;

    public void StartCombat()
    {
        if (IsCombatRunning)
        {
            if (printCombatLog)
            {
                Debug.Log("[CombatManager] Combat đã chạy rồi, không Start lại.");
            }

            return;
        }

        IsCombatRunning = true;

        UnitCombat[] allCombats = FindObjectsOfType<UnitCombat>();

        foreach (UnitCombat combat in allCombats)
        {
            if (combat != null)
            {
                combat.ResetCombatState();
            }
        }

        if (printCombatLog)
        {
            Debug.Log("[CombatManager] COMBAT STARTED. UnitCombat count = " + allCombats.Length);
        }
    }

    public void ForceEndCombat()
    {
        EndCombat(CombatResult.Draw);
    }

    public void EndCombat(CombatResult result)
    {
        if (!IsCombatRunning)
        {
            return;
        }

        IsCombatRunning = false;

        if (printCombatLog)
        {
            Debug.Log("[CombatManager] COMBAT ENDED: " + result);
        }

        CombatEnded?.Invoke(result);
    }

    public void StopCombatWithoutResult()
    {
        if (!IsCombatRunning)
        {
            return;
        }

        IsCombatRunning = false;

        if (printCombatLog)
        {
            Debug.Log("[CombatManager] COMBAT STOPPED WITHOUT RESULT.");
        }
    }
}