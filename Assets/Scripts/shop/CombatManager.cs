using System;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public static bool IsCombatRunning { get; private set; }

    [SerializeField] private bool printCombatLog = true;

    public event Action<CombatResult> CombatEnded;

    public void StartCombat()
    {
        IsCombatRunning = true;

        foreach (UnitCombat combat in FindObjectsOfType<UnitCombat>())
        {
            combat.ResetCombatState();
        }

        Debug.Log("[CombatManager] Combat started.");
    }

    public void ForceEndCombat()
    {
        IsCombatRunning = false;
        Debug.Log("[CombatManager] Combat stopped.");
    }
}