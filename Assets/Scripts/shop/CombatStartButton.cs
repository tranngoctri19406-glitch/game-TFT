using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatStartButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossRunManager bossRunManager;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;

    [Header("Text")]
    [SerializeField] private string planningText = "Đánh";
    [SerializeField] private string combatText = "Đang đánh";

    private void Awake()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TMP_Text>();
        }

        if (bossRunManager == null)
        {
            bossRunManager = FindObjectOfType<BossRunManager>();
        }

        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    private void Update()
    {
        RefreshButtonUI();
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    public void OnButtonClicked()
    {
        if (bossRunManager == null)
        {
            Debug.LogError("[CombatStartButton] BossRunManager NULL.");
            return;
        }

        // Chỉ gọi nút đánh.
        // Không được gọi ForceEndCurrentCombat ở đây.
        bossRunManager.OnCombatButtonPressed();
    }

    private void RefreshButtonUI()
    {
        if (bossRunManager == null)
        {
            return;
        }

        if (buttonText != null)
        {
            if (bossRunManager.CurrentState == RoundState.Combat)
            {
                buttonText.text = combatText;
            }
            else
            {
                buttonText.text = planningText;
            }
        }

        if (button != null)
        {
            button.interactable = bossRunManager.CurrentState != RoundState.Combat;
        }
    }
}