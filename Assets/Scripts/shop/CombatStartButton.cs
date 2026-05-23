using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatStartButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossRunManager bossRunManager;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;

    [Header("Auto Find")]
    [SerializeField] private string combatButtonObjectName = "CombatButton";

    [Header("Text")]
    [SerializeField] private string planningText = "Đánh";
    [SerializeField] private string combatText = "Dừng";

    private void Awake()
    {
        FindReferences();
        SetupButton();
        RefreshText();
    }

    private void OnEnable()
    {
        FindReferences();
        SetupButton();
        RefreshText();
    }

    private void Update()
    {
        RefreshText();
    }

    private void FindReferences()
    {
        if (bossRunManager == null)
        {
            bossRunManager = FindObjectOfType<BossRunManager>();
        }

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button == null)
        {
            GameObject buttonObject = GameObject.Find(combatButtonObjectName);

            if (buttonObject != null)
            {
                button = buttonObject.GetComponent<Button>();
            }
        }

        if (buttonText == null && button != null)
        {
            buttonText = button.GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void SetupButton()
    {
        if (button == null)
        {
            Debug.LogWarning("[CombatStartButton] Missing Button. Hãy gắn script này vào CombatButton hoặc gán Button thủ công.");
            return;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        FindReferences();

        if (bossRunManager == null)
        {
            Debug.LogWarning("[CombatStartButton] Missing BossRunManager.");
            return;
        }

        if (CombatManager.IsCombatRunning)
        {
            Debug.Log("[CombatStartButton] Stop combat by BossRunManager.");
            bossRunManager.ForceEndCurrentCombat();
        }
        else
        {
            Debug.Log("[CombatStartButton] Start combat by BossRunManager.");
            bossRunManager.StartCurrentStage();
        }
    }

    private void RefreshText()
    {
        if (buttonText == null)
        {
            return;
        }

        buttonText.text = CombatManager.IsCombatRunning ? combatText : planningText;
    }
}