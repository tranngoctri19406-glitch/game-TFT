using TMPro;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text phaseText;

    [Header("Round Settings")]
    [SerializeField] private int currentStage = 1;
    [SerializeField] private int currentRound = 1;

    public RoundState CurrentState { get; private set; } = RoundState.Planning;

    public int CurrentStage => currentStage;
    public int CurrentRound => currentRound;

    private void Awake()
    {
        if (combatManager == null)
        {
            combatManager = FindObjectOfType<CombatManager>();
        }

        RefreshUI();
    }

    public void StartCombatPhase()
    {
        if (CurrentState != RoundState.Planning)
        {
            return;
        }

        CurrentState = RoundState.Combat;

        if (combatManager != null)
        {
            combatManager.StartCombat();
        }

        RefreshUI();
    }

    public void ForceEndCombatPhase()
    {
        if (CurrentState != RoundState.Combat)
        {
            return;
        }

        if (combatManager != null)
        {
            combatManager.ForceEndCombat();
        }

        CurrentState = RoundState.Planning;
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (roundText != null)
        {
            roundText.text = $"Round {currentStage}-{currentRound}";
        }

        if (phaseText != null)
        {
            phaseText.text = CurrentState.ToString();
        }
    }
}