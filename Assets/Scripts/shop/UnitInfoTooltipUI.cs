using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitInfoTooltipUI : MonoBehaviour
{
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private RectTransform panelRoot;
    [SerializeField] private TextMeshProUGUI infoText;

    private void Awake()
    {
        if (targetCanvas == null)
        {
            targetCanvas = GetComponent<Canvas>();
        }

        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }

        BuildUIIfNeeded();
        Hide();
    }

    public void Show(UnitChampionIdentity identity, Vector2 screenPosition)
    {
        if (identity == null || identity.ChampionData == null)
        {
            Hide();
            return;
        }

        BuildUIIfNeeded();

        UnitHealth health = identity.GetComponent<UnitHealth>();

        int currentHP = health != null ? health.CurrentHealth : identity.MaxHealth;
        int maxHP = identity.MaxHealth;

        ChampionData data = identity.ChampionData;

        infoText.text =
            $"<b>{data.championName}</b>  <color=#FACC15>{identity.GetStarText()}</color>\n" +
            $"<color=#94A3B8>{GetTraitName(data.trait1)} / {GetTraitName(data.trait2)}</color>\n\n" +
            $"HP: <color=#22C55E>{currentHP}</color> / {maxHP}\n" +
            $"AD: {identity.AttackDamage}\n" +
            $"Armor: {identity.Armor}\n" +
            $"AS: {identity.AttackSpeed:0.00}\n" +
            $"Mana: {identity.MaxMana}\n" +
            $"Skill: <color=#60A5FA>{data.skillName}</color>";

        MoveToScreenPosition(screenPosition);
        panelRoot.gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.gameObject.SetActive(false);
        }
    }

    private void BuildUIIfNeeded()
    {
        if (targetCanvas == null)
        {
            return;
        }

        if (panelRoot != null && infoText != null)
        {
            return;
        }

        GameObject panelObject = new GameObject("UnitInfoTooltip", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(targetCanvas.transform, false);

        panelRoot = panelObject.GetComponent<RectTransform>();
        panelRoot.sizeDelta = new Vector2(230f, 190f);
        panelRoot.pivot = new Vector2(0f, 1f);

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = HexToColor("#0F172AF2");

        GameObject textObject = new GameObject("InfoText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(panelObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10f, 10f);
        textRect.offsetMax = new Vector2(-10f, -10f);

        infoText = textObject.GetComponent<TextMeshProUGUI>();
        infoText.fontSize = 13f;
        infoText.color = HexToColor("#F8FAFCFF");
        infoText.alignment = TextAlignmentOptions.TopLeft;
        infoText.richText = true;
    }

    private void MoveToScreenPosition(Vector2 screenPosition)
    {
        if (targetCanvas == null || panelRoot == null)
        {
            return;
        }

        RectTransform canvasRect = targetCanvas.transform as RectTransform;

        Camera uiCamera = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : targetCanvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            uiCamera,
            out Vector2 localPoint
        );

        panelRoot.anchoredPosition = localPoint + new Vector2(18f, -18f);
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

    private Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }

        return Color.white;
    }
}