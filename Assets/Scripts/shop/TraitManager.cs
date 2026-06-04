using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TraitManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TFTGrid boardGrid;
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private RectTransform panelRoot;

    [Header("UI Layout")]
    [SerializeField] private Vector2 panelPosition = new Vector2(12f, 60f);
    [SerializeField] private Vector2 panelSize = new Vector2(280f, 500f);   // FIX: panel rộng và cao hơn
    [SerializeField] private Vector2 rowSize = new Vector2(260f, 90f);      // FIX: row cao hơn (44 → 90)

    [Header("Update")]
    [SerializeField] private float refreshInterval = 0.25f;

    private readonly Dictionary<TraitType, TraitRowView> traitRows = new Dictionary<TraitType, TraitRowView>();
    private float refreshTimer;

    private readonly TraitType[] traitOrder =
    {
        TraitType.Mafia,
        TraitType.UndercoverCop,
        TraitType.Smuggler,
        TraitType.StreetAssassin,
        TraitType.Tycoon
    };

    private void Awake()
    {
        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }

        BuildUI();
    }

    private void Start()
    {
        RefreshTraitUI();
    }

    private void Update()
    {
        refreshTimer += Time.deltaTime;

        if (refreshTimer >= refreshInterval)
        {
            refreshTimer = 0f;
            RefreshTraitUI();
        }
    }

    private void BuildUI()
    {
        if (targetCanvas == null)
        {
            Debug.LogWarning("[TraitManager] Missing target Canvas.");
            return;
        }

        if (panelRoot == null)
        {
            GameObject panelObject = new GameObject("TraitPanel", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            panelObject.transform.SetParent(targetCanvas.transform, false);

            panelRoot = panelObject.GetComponent<RectTransform>();
            panelRoot.anchorMin = new Vector2(0f, 0.5f);
            panelRoot.anchorMax = new Vector2(0f, 0.5f);
            panelRoot.pivot = new Vector2(0f, 0.5f);
            panelRoot.anchoredPosition = panelPosition;
            panelRoot.sizeDelta = panelSize;

            Image panelImage = panelObject.GetComponent<Image>();
            panelImage.color = HexToColor("#0F172ACC");

            VerticalLayoutGroup layout = panelObject.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 8;                          // FIX: spacing tăng nhẹ
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        traitRows.Clear();

        foreach (TraitType trait in traitOrder)
        {
            TraitRowView row = CreateTraitRow(trait);
            traitRows.Add(trait, row);
        }
    }

    private TraitRowView CreateTraitRow(TraitType trait)
    {
        GameObject rowObject = new GameObject($"TraitRow_{trait}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
        rowObject.transform.SetParent(panelRoot, false);

        RectTransform rowRect = rowObject.GetComponent<RectTransform>();
        rowRect.sizeDelta = rowSize;

        Image rowBackground = rowObject.GetComponent<Image>();
        rowBackground.color = HexToColor("#1E293BAA");

        HorizontalLayoutGroup rowLayout = rowObject.GetComponent<HorizontalLayoutGroup>();
        rowLayout.padding = new RectOffset(10, 10, 8, 8);
        rowLayout.spacing = 10;
        rowLayout.childControlWidth = false;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = true;
        rowLayout.childAlignment = TextAnchor.MiddleLeft;

        // FIX: icon 48x48 thay vì 28x28
        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(rowObject.transform, false);

        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.sizeDelta = new Vector2(48f, 48f);      // FIX: 28 → 48

        Image iconImage = iconObject.GetComponent<Image>();
        iconImage.color = GetTraitColor(trait);

        // FIX: text rect và font lớn hơn
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(rowObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(190f, 74f);     // FIX: 165x36 → 190x74

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.fontSize = 24f;                             // FIX: 12 → 18
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.color = HexToColor("#F8FAFCFF");
        text.richText = true;
        text.enableWordWrapping = true;
        text.text = "";

        return new TraitRowView
        {
            background = rowBackground,
            icon = iconImage,
            text = text
        };
    }

    private void RefreshTraitUI()
    {
        Dictionary<TraitType, HashSet<string>> uniqueChampionsByTrait = new Dictionary<TraitType, HashSet<string>>();

        foreach (TraitType trait in traitOrder)
        {
            uniqueChampionsByTrait[trait] = new HashSet<string>();
        }

        GridOccupant[] occupants = FindObjectsOfType<GridOccupant>();

        foreach (GridOccupant occupant in occupants)
        {
            if (occupant == null)
            {
                continue;
            }

            if (boardGrid != null && occupant.CurrentGrid != boardGrid)
            {
                continue;
            }

            UnitChampionIdentity identity = occupant.GetComponent<UnitChampionIdentity>();

            if (identity == null || identity.ChampionData == null)
            {
                continue;
            }

            UnitTeam team = occupant.GetComponent<UnitTeam>();

            if (team != null && team.Team != BattleTeamType.Player)
            {
                continue;
            }

            string championKey = identity.ChampionData.championName;

            if (string.IsNullOrWhiteSpace(championKey))
            {
                championKey = identity.ChampionData.name;
            }

            AddTrait(uniqueChampionsByTrait, identity.ChampionData.trait1, championKey);
            AddTrait(uniqueChampionsByTrait, identity.ChampionData.trait2, championKey);
        }

        foreach (TraitType trait in traitOrder)
        {
            int count = uniqueChampionsByTrait[trait].Count;

            TraitBonusRuntime.SetTraitCount(trait, count);
            UpdateTraitRow(trait, count);
        }

        RefreshBoardUnitHealth();
    }

    private void AddTrait(Dictionary<TraitType, HashSet<string>> dictionary, TraitType trait, string championKey)
    {
        if (!dictionary.ContainsKey(trait))
        {
            dictionary[trait] = new HashSet<string>();
        }

        dictionary[trait].Add(championKey);
    }

    private void UpdateTraitRow(TraitType trait, int count)
    {
        if (!traitRows.ContainsKey(trait))
        {
            return;
        }

        TraitRowView row = traitRows[trait];

        int nextMilestone = GetNextMilestone(trait, count);
        bool active = IsTraitActive(trait, count);

        string countText = nextMilestone > 0
            ? $"{count}/{nextMilestone}"
            : $"{count}/MAX";

        string effectText = GetTraitEffectText(trait, count);

        row.text.text =
            $"<b>{GetTraitDisplayName(trait)}</b>  {countText}\n" +
            $"<size=17>{effectText}</size>";              // FIX: size tag 10 → 14

        row.background.color = active ? HexToColor("#1E293BE6") : HexToColor("#0F172A99");
        row.icon.color = active ? GetTraitColor(trait) : HexToColor("#475569FF");
        row.text.color = active ? HexToColor("#F8FAFCFF") : HexToColor("#94A3B8FF");
    }

    private bool IsTraitActive(TraitType trait, int count)
    {
        int[] milestones = GetTraitMilestones(trait);

        foreach (int milestone in milestones)
        {
            if (count >= milestone)
            {
                return true;
            }
        }

        return false;
    }

    private int GetNextMilestone(TraitType trait, int count)
    {
        int[] milestones = GetTraitMilestones(trait);

        foreach (int milestone in milestones)
        {
            if (count < milestone)
            {
                return milestone;
            }
        }

        return 0;
    }

    private int[] GetTraitMilestones(TraitType trait)
    {
        switch (trait)
        {
            case TraitType.Mafia:
                return new int[] { 2, 3, 5 };

            case TraitType.UndercoverCop:
                return new int[] { 2, 3, 5 };

            case TraitType.Smuggler:
                return new int[] { 2, 3, 5 };

            case TraitType.StreetAssassin:
                return new int[] { 2, 3, 5 };

            case TraitType.Tycoon:
                return new int[] { 2, 3, 5 };

            default:
                return new int[] { 2, 3, 5 };
        }
    }

    private string GetTraitEffectText(TraitType trait, int count)
    {
        int tier = GetTraitTier(trait, count);

        switch (trait)
        {
            case TraitType.Mafia:
                if (tier == 1) return "Damage +10%";
                if (tier == 2) return "Damage +20%";
                if (tier == 3) return "Damage +35%";
                return "Buff damage";

            case TraitType.UndercoverCop:
                if (tier == 1) return "Khống chế +10%";
                if (tier == 2) return "Khống chế +20%";
                if (tier == 3) return "Khống chế +35%";
                return "Khống chế";

            case TraitType.Smuggler:
                if (tier == 1) return "Nhận thêm vàng";
                if (tier == 2) return "Vàng + vật phẩm";
                if (tier == 3) return "Lợi tức lớn";
                return "Kiếm tiền";

            case TraitType.StreetAssassin:
                if (tier == 1) return "Chí mạng +15%";
                if (tier == 2) return "Chí mạng +30%";
                if (tier == 3) return "Chí mạng +50%";
                return "Chí mạng";

            case TraitType.Tycoon:
                if (tier == 1) return "Tank + tài nguyên";
                if (tier == 2) return "Giáp + vàng";
                if (tier == 3) return "Siêu chống chịu";
                return "Tank + tài nguyên";

            default:
                return "";
        }
    }

    private int GetTraitTier(TraitType trait, int count)
    {
        int[] milestones = GetTraitMilestones(trait);
        int tier = 0;

        foreach (int milestone in milestones)
        {
            if (count >= milestone)
            {
                tier++;
            }
        }

        return tier;
    }

    private string GetTraitDisplayName(TraitType trait)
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

    private Color GetTraitColor(TraitType trait)
    {
        switch (trait)
        {
            case TraitType.Mafia:
                return HexToColor("#B22222FF");

            case TraitType.UndercoverCop:
                return HexToColor("#2F80EDFF");

            case TraitType.Smuggler:
                return HexToColor("#D4AF37FF");

            case TraitType.StreetAssassin:
                return HexToColor("#8A2BE2FF");

            case TraitType.Tycoon:
                return HexToColor("#2E8B57FF");

            default:
                return Color.white;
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

    private class TraitRowView
    {
        public Image background;
        public Image icon;
        public TextMeshProUGUI text;
    }

    private void RefreshBoardUnitHealth()
    {
        GridOccupant[] occupants = FindObjectsOfType<GridOccupant>();

        foreach (GridOccupant occupant in occupants)
        {
            if (occupant == null)
            {
                continue;
            }

            if (boardGrid != null && occupant.CurrentGrid != boardGrid)
            {
                continue;
            }

            UnitTeam team = occupant.GetComponent<UnitTeam>();

            if (team != null && team.Team != BattleTeamType.Player)
            {
                continue;
            }

            UnitHealth health = occupant.GetComponent<UnitHealth>();

            if (health != null)
            {
                bool healToFull = !CombatManager.IsCombatRunning;
                health.RefreshFromIdentity(healToFull);
            }
        }
    }
}