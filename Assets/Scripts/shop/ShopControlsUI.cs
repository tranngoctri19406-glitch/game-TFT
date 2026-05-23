using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopControlsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChampionShop championShop;
    [SerializeField] private PlayerGold playerGold;
    [SerializeField] private PlayerLevel playerLevel;

    [Header("Buttons")]
    [SerializeField] private Button refreshButton;
    [SerializeField] private Button buyXPButton;

    [Header("Texts")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text refreshButtonText;
    [SerializeField] private TMP_Text buyXPButtonText;

    [Header("Costs")]
    [SerializeField] private int refreshCost = 2;

    private void Awake()
    {
        if (refreshButton != null)
        {
            refreshButton.onClick.RemoveAllListeners();
            refreshButton.onClick.AddListener(OnRefreshClicked);
        }

        if (buyXPButton != null)
        {
            buyXPButton.onClick.RemoveAllListeners();
            buyXPButton.onClick.AddListener(OnBuyXPClicked);
        }
    }

    private void Start()
    {
        RefreshTexts();
    }

    private void Update()
    {
        RefreshTexts();
    }

    private void OnRefreshClicked()
    {
        if (championShop == null)
        {
            Debug.LogWarning("[ShopControlsUI] Missing ChampionShop.");
            return;
        }

        championShop.RefreshShop(true);
        RefreshTexts();
    }

    private void OnBuyXPClicked()
    {
        if (playerLevel == null || playerGold == null)
        {
            Debug.LogWarning("[ShopControlsUI] Missing PlayerLevel or PlayerGold.");
            return;
        }

        playerLevel.TryBuyXP(playerGold);
        RefreshTexts();
    }

    private void RefreshTexts()
    {
        if (playerGold != null && goldText != null)
        {
            goldText.text = $"Gold: {playerGold.CurrentGold}";
        }

        if (playerLevel != null && levelText != null)
        {
            if (playerLevel.IsMaxLevel)
            {
                levelText.text = $"Level {playerLevel.CurrentLevel} | MAX";
            }
            else
            {
                levelText.text = $"Level {playerLevel.CurrentLevel} | XP {playerLevel.CurrentXP}/{playerLevel.XPNeeded}";
            }
        }

        if (refreshButtonText != null)
        {
            refreshButtonText.text = $"Đổi lại\n{refreshCost} vàng";
        }

        if (buyXPButtonText != null && playerLevel != null)
        {
            buyXPButtonText.text = $"Mua XP\n{playerLevel.BuyXPCost} vàng";
        }
    }
}