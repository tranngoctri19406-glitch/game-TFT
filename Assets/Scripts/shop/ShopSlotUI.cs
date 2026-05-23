using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button button;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text statsText;

    private ChampionShop shop;
    private int slotIndex;
    private ChampionData currentChampion;

    public void Initialize(ChampionShop ownerShop, int index)
    {
        shop = ownerShop;
        slotIndex = index;

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (backgroundImage == null)
        {
            backgroundImage = GetComponent<Image>();
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClicked);
        }
    }

    public void SetChampion(ChampionData champion)
    {
        currentChampion = champion;
        bool hasChampion = currentChampion != null;

        if (portraitImage != null)
        {
            portraitImage.enabled = hasChampion;
            portraitImage.sprite = hasChampion ? currentChampion.portrait : null;
            portraitImage.color = Color.white;
            portraitImage.preserveAspect = true;
        }

        if (nameText != null)
        {
            nameText.text = hasChampion ? GetDisplayName(currentChampion) : "";
            nameText.color = HexToColor("#F8FAFCFF");
        }

        if (costText != null)
        {
            costText.text = hasChampion ? currentChampion.cost.ToString() : "";
            costText.color = hasChampion ? GetCostTextColor(currentChampion.cost) : Color.white;
        }

        if (statsText != null)
        {
            if (hasChampion)
            {
                statsText.text =
                    $"HP {currentChampion.maxHealth} | AD {currentChampion.attackDamage}\n" +
                    $"{GetTraitName(currentChampion.trait1)} / {GetTraitName(currentChampion.trait2)}";
            }
            else
            {
                statsText.text = "";
            }

            statsText.color = HexToColor("#CBD5E1FF");
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = hasChampion ? GetCostBackgroundColor(currentChampion.cost) : HexToColor("#1E293BFF");
        }

        if (button != null)
        {
            button.interactable = hasChampion;
        }
    }

    private void OnClicked()
    {
        if (shop == null)
        {
            Debug.LogWarning("[ShopSlotUI] Missing ChampionShop reference.");
            return;
        }

        shop.BuySlot(slotIndex);
    }

    private string GetDisplayName(ChampionData champion)
    {
        if (champion == null)
        {
            return "";
        }

        string rawName = champion.championName;

        if (string.IsNullOrWhiteSpace(rawName))
        {
            rawName = champion.name;
        }

        rawName = rawName.Replace("Data", "");

        // RichGuard -> Rich Guard
        rawName = Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");

        return rawName.Trim();
    }

    private string GetTraitName(TraitType trait)
    {
        switch (trait)
        {
            case TraitType.Mafia:
                return "Mafia";

            case TraitType.UndercoverCop:
                return "CS ngầm";

            case TraitType.Smuggler:
                return "Buôn lậu";

            case TraitType.StreetAssassin:
                return "Sát thủ";

            case TraitType.Tycoon:
                return "Tài phiệt";

            default:
                return trait.ToString();
        }
    }

    private Color GetCostBackgroundColor(int cost)
    {
        switch (cost)
        {
            case 1:
                return HexToColor("#1E293BFF");

            case 2:
                return HexToColor("#14532DFF");

            case 3:
                return HexToColor("#1E3A8AFF");

            case 4:
                return HexToColor("#581C87FF");

            case 5:
                return HexToColor("#78350FFF");

            default:
                return HexToColor("#1E293BFF");
        }
    }

    private Color GetCostTextColor(int cost)
    {
        switch (cost)
        {
            case 1:
                return HexToColor("#D1D5DBFF");

            case 2:
                return HexToColor("#22C55EFF");

            case 3:
                return HexToColor("#3B82F6FF");

            case 4:
                return HexToColor("#A855F7FF");

            case 5:
                return HexToColor("#F59E0BFF");

            default:
                return HexToColor("#FACC15FF");
        }
    }

    private Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }

        return Color.white;
    }
}