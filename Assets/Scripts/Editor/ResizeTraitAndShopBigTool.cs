#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ResizeTraitAndShopBigTool
{
    // =========================
    // CHỈNH SIZE Ở ĐÂY
    // =========================

    private const float TraitPanelWidth = 480f;      // +60% row cần panel rộng hơn
    private const float TraitPanelHeight = 720f;     // +60%: 520 → ~720 để chứa các row lớn hơn
    private const float TraitRowWidth = 450f;        // +60%: 400 → 450
    private const float TraitRowHeight = 134f;       // +60%: 84 → 134
    private const float TraitIconSize = 67f;         // +60%: 42 → 67
    private const float TraitNameFont = 42f;         // +60%: 26 → 42
    private const float TraitDescFont = 32f;         // +60%: 20 → 32
    private const float TraitTextMinHeight = 80f;    // +60%: 50 → 80

    private const float ShopContainerWidth = 1500f;
    private const float ShopContainerHeight = 255f;
    private const float ShopSlotWidth = 275f;
    private const float ShopSlotHeight = 225f;
    private const float ShopSlotSpacing = 18f;
    private const float ShopNameFont = 28f;    // FIX: tăng từ 21 → 28
    private const float ShopCostFont = 24f;    // FIX: tăng từ 19 → 24
    private const float ShopStatsFont = 20f;   // FIX: tăng từ 15.5 → 20

    [MenuItem("Tools/Mafia Auto Battler/UI/Resize Trait And Shop BIG")]
    [MenuItem("Tools/Mafia Auto Battler/Fix/Resize Trait And Shop BIG")]
    public static void ResizeTraitAndShopBIG()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[ResizeTraitAndShopBigTool] Tắt Play Mode trước khi chạy tool.");
            return;
        }

        ResizeTraitPanel();
        ResizeShopSlots();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[ResizeTraitAndShopBigTool] Đã phóng to thanh tộc hệ và 5 ô tướng shop.");
    }

    // =====================================================
    // 1. THANH TỘC HỆ BÊN TRÁI
    // =====================================================

    private static void ResizeTraitPanel()
    {
        GameObject traitBg = FindSceneObject("HUD_Trait_BG");
        GameObject traitPanel = FindSceneObject("TraitPanel");

        if (traitBg != null)
        {
            SetRect(
                traitBg,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(14f, -88f),
                new Vector2(TraitPanelWidth + 26f, TraitPanelHeight + 26f)
            );

            SetImageColor(traitBg, "#070B14", 0.86f, false);
        }

        if (traitPanel == null)
        {
            Debug.LogWarning("[ResizeTraitAndShopBigTool] Không tìm thấy TraitPanel.");
            return;
        }

        SetRect(
            traitPanel,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(28f, -104f),
            new Vector2(TraitPanelWidth, TraitPanelHeight)
        );

        SetImageColor(traitPanel, "#0F172A", 0.76f, true);

        VerticalLayoutGroup vertical = traitPanel.GetComponent<VerticalLayoutGroup>();
        if (vertical != null)
        {
            Undo.RecordObject(vertical, "Resize Trait Vertical Layout");

            vertical.padding.left = 14;
            vertical.padding.right = 14;
            vertical.padding.top = 14;
            vertical.padding.bottom = 14;
            vertical.spacing = 10f;

            vertical.childControlWidth = true;
            vertical.childControlHeight = false;  // FIX: false để không override height của row
            vertical.childForceExpandWidth = true;
            vertical.childForceExpandHeight = false;

            EditorUtility.SetDirty(vertical);
        }

        ContentSizeFitter fitter = traitPanel.GetComponent<ContentSizeFitter>();
        if (fitter != null)
        {
            Undo.RecordObject(fitter, "Disable Trait ContentSizeFitter");

            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            EditorUtility.SetDirty(fitter);
        }

        ResizeTraitRows(traitPanel);
    }

    private static void ResizeTraitRows(GameObject traitPanel)
    {
        RectTransform[] allRects = traitPanel.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rect in allRects)
        {
            if (rect == traitPanel.GetComponent<RectTransform>()) continue;

            string lower = rect.name.ToLower();

            bool isRow =
                lower.Contains("traitrow") ||
                lower.Contains("trait_row") ||
                lower.Contains("row_") ||
                lower.Contains("row");

            if (isRow)
            {
                // FIX: Tắt ContentSizeFitter trên row nếu có (nó override sizeDelta)
                ContentSizeFitter rowFitter = rect.GetComponent<ContentSizeFitter>();
                if (rowFitter != null)
                {
                    Undo.RecordObject(rowFitter, "Disable Row ContentSizeFitter");
                    rowFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                    rowFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
                    EditorUtility.SetDirty(rowFitter);
                }

                Undo.RecordObject(rect, "Resize Trait Row");
                rect.sizeDelta = new Vector2(TraitRowWidth, TraitRowHeight);
                rect.localScale = Vector3.one;

                LayoutElement layout = rect.GetComponent<LayoutElement>();
                if (layout == null)
                {
                    layout = rect.gameObject.AddComponent<LayoutElement>();
                }

                Undo.RecordObject(layout, "Trait Row LayoutElement");
                layout.minWidth = TraitRowWidth;
                layout.preferredWidth = TraitRowWidth;
                layout.minHeight = TraitRowHeight;
                layout.preferredHeight = TraitRowHeight;
                layout.flexibleWidth = -1f;   // FIX: disable flexible
                layout.flexibleHeight = -1f;  // FIX: -1 = disabled, không bị stretch

                EditorUtility.SetDirty(layout);
                EditorUtility.SetDirty(rect);
            }
        }

        foreach (Transform child in traitPanel.transform)
        {
            FixTraitRowContent(child.gameObject);
        }
    }

    private static void FixTraitRowContent(GameObject row)
    {
        HorizontalLayoutGroup horizontal = row.GetComponent<HorizontalLayoutGroup>();
        if (horizontal != null)
        {
            Undo.RecordObject(horizontal, "Resize Trait Row Horizontal Layout");

            horizontal.padding.left = 8;
            horizontal.padding.right = 8;
            horizontal.padding.top = 6;
            horizontal.padding.bottom = 6;
            horizontal.spacing = 10f;

            horizontal.childControlWidth = true;
            horizontal.childControlHeight = true;
            horizontal.childForceExpandWidth = false;
            horizontal.childForceExpandHeight = false;

            EditorUtility.SetDirty(horizontal);
        }

        Image[] images = row.GetComponentsInChildren<Image>(true);
        foreach (Image img in images)
        {
            RectTransform imgRect = img.GetComponent<RectTransform>();
            if (imgRect == null) continue;

            string lower = img.gameObject.name.ToLower();

            if (lower.Contains("icon") ||
                lower.Contains("color") ||
                lower.Contains("image") ||
                img.transform.parent == row.transform)
            {
                Undo.RecordObject(imgRect, "Resize Trait Icon");

                imgRect.sizeDelta = new Vector2(TraitIconSize, TraitIconSize);
                imgRect.localScale = Vector3.one;

                EditorUtility.SetDirty(imgRect);
            }
        }

        TMP_Text[] texts = row.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            Undo.RecordObject(text, "Resize Trait Text");

            string lower = text.gameObject.name.ToLower();

            if (lower.Contains("name") ||
                lower.Contains("title") ||
                lower.Contains("trait"))
            {
                text.fontSize = TraitNameFont; // 26f
            }
            else
            {
                text.fontSize = TraitDescFont; // 20f
            }

            text.color = Hex("#F8FAFC");
            text.alignment = TextAlignmentOptions.Left;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.enableAutoSizing = false;

            AddShadow(text.gameObject, new Vector2(1.5f, -1.5f));

            RectTransform textRect = text.GetComponent<RectTransform>();
            if (textRect != null)
            {
                Undo.RecordObject(textRect, "Resize Trait Text Rect");

                // FIX: height tăng từ 34 → TraitTextMinHeight (50) để chữ không bị cắt
                textRect.sizeDelta = new Vector2(
                    Mathf.Max(textRect.sizeDelta.x, 280f),
                    Mathf.Max(textRect.sizeDelta.y, TraitTextMinHeight)
                );

                textRect.localScale = Vector3.one;
                EditorUtility.SetDirty(textRect);
            }

            EditorUtility.SetDirty(text);
        }
    }

    // =====================================================
    // 2. 5 Ô TƯỚNG SHOP
    // =====================================================

    private static void ResizeShopSlots()
    {
        GameObject shopBg = FindSceneObject("HUD_Shop_BG");
        GameObject slotsContainer = FindSceneObject("ShopSlotsContainer");

        if (shopBg != null)
        {
            SetRect(
                shopBg,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 285f)
            );

            SetImageColor(shopBg, "#050914", 0.95f, false);
        }

        if (slotsContainer == null)
        {
            Debug.LogWarning("[ResizeTraitAndShopBigTool] Không tìm thấy ShopSlotsContainer.");
            return;
        }

        SetRect(
            slotsContainer,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(330f, 30f),
            new Vector2(ShopContainerWidth, ShopContainerHeight)
        );

        GridLayoutGroup grid = slotsContainer.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            Undo.RecordObject(grid, "Resize Shop Grid Layout");

            grid.cellSize = new Vector2(ShopSlotWidth, ShopSlotHeight);
            grid.spacing = new Vector2(ShopSlotSpacing, 0f);
            grid.padding.left = 8;
            grid.padding.right = 8;
            grid.padding.top = 10;
            grid.padding.bottom = 10;

            EditorUtility.SetDirty(grid);
        }

        HorizontalLayoutGroup horizontal = slotsContainer.GetComponent<HorizontalLayoutGroup>();
        if (horizontal != null)
        {
            Undo.RecordObject(horizontal, "Resize Shop Horizontal Layout");

            horizontal.padding.left = 8;
            horizontal.padding.right = 8;
            horizontal.padding.top = 10;
            horizontal.padding.bottom = 10;
            horizontal.spacing = ShopSlotSpacing;

            horizontal.childControlWidth = true;
            horizontal.childControlHeight = true;
            horizontal.childForceExpandWidth = true;
            horizontal.childForceExpandHeight = true;

            EditorUtility.SetDirty(horizontal);
        }

        for (int i = 0; i < 5; i++)
        {
            GameObject slot = FindSceneObject("ShopSlot_" + i);
            if (slot == null) continue;

            ResizeSingleShopSlot(slot);
        }
    }

    private static void ResizeSingleShopSlot(GameObject slot)
    {
        RectTransform slotRect = slot.GetComponent<RectTransform>();
        if (slotRect != null)
        {
            Undo.RecordObject(slotRect, "Resize Shop Slot");

            slotRect.sizeDelta = new Vector2(ShopSlotWidth, ShopSlotHeight);
            slotRect.localScale = Vector3.one;

            EditorUtility.SetDirty(slotRect);
        }

        LayoutElement layout = slot.GetComponent<LayoutElement>();
        if (layout == null)
        {
            layout = slot.AddComponent<LayoutElement>();
        }

        Undo.RecordObject(layout, "Resize Shop Slot LayoutElement");

        layout.minWidth = ShopSlotWidth;
        layout.preferredWidth = ShopSlotWidth;
        layout.minHeight = ShopSlotHeight;
        layout.preferredHeight = ShopSlotHeight;
        layout.flexibleWidth = 1f;
        layout.flexibleHeight = 1f;

        EditorUtility.SetDirty(layout);

        SetImageColor(slot, "#132238", 0.98f, true);

        FixShopSlotChildren(slot);
    }

    private static void FixShopSlotChildren(GameObject slot)
    {
        Transform portrait = slot.transform.Find("PortraitImage");
        Transform name = slot.transform.Find("NameText");
        Transform cost = slot.transform.Find("CostText");
        Transform stats = slot.transform.Find("StatsText");

        if (portrait != null)
        {
            RectTransform rt = portrait.GetComponent<RectTransform>();
            if (rt != null)
            {
                Undo.RecordObject(rt, "Resize PortraitImage");

                rt.anchorMin = new Vector2(0.08f, 0.48f);
                rt.anchorMax = new Vector2(0.92f, 0.98f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                rt.localScale = Vector3.one;

                EditorUtility.SetDirty(rt);
            }

            Image img = portrait.GetComponent<Image>();
            if (img != null)
            {
                Undo.RecordObject(img, "Portrait Preserve Aspect");
                img.preserveAspect = true;
                EditorUtility.SetDirty(img);
            }
        }

        if (name != null)
        {
            SetChildRect(name.gameObject,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 88f),
                new Vector2(-16f, 38f));
        }

        if (cost != null)
        {
            SetChildRect(cost.gameObject,
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(14f, 26f),
                new Vector2(50f, 32f));
        }

        if (stats != null)
        {
            SetChildRect(stats.gameObject,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 22f),
                new Vector2(-16f, 62f));
        }

        TMP_Text[] texts = slot.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            Undo.RecordObject(text, "Resize Shop Slot Text");

            string lower = text.gameObject.name.ToLower();

            if (lower.Contains("name"))
            {
                text.fontSize = ShopNameFont;  // FIX: 28f thay vì 21f
                text.color = Hex("#FFFFFF");
                text.alignment = TextAlignmentOptions.Center;
            }
            else if (lower.Contains("cost"))
            {
                text.fontSize = ShopCostFont;  // FIX: 24f thay vì 19f
                text.color = Hex("#FFD700");
                text.alignment = TextAlignmentOptions.Left;
            }
            else
            {
                text.fontSize = ShopStatsFont; // FIX: 20f thay vì 15.5f
                text.color = Hex("#E2E8F0");
                text.alignment = TextAlignmentOptions.Center;
            }

            text.enableAutoSizing = false;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;

            AddShadow(text.gameObject, new Vector2(1.3f, -1.3f));

            EditorUtility.SetDirty(text);
        }
    }

    // =====================================================
    // HELPERS
    // =====================================================

    private static void SetRect(
        GameObject go,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 sizeDelta)
    {
        if (go == null) return;

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) return;

        Undo.RecordObject(rt, "Set Rect " + go.name);

        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = sizeDelta;
        rt.localScale = Vector3.one;

        EditorUtility.SetDirty(rt);
    }

    private static void SetChildRect(
        GameObject go,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 sizeDelta)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) return;

        Undo.RecordObject(rt, "Set Child Rect " + go.name);

        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = sizeDelta;
        rt.localScale = Vector3.one;

        EditorUtility.SetDirty(rt);
    }

    private static void SetImageColor(GameObject go, string hex, float alpha, bool raycastTarget)
    {
        Image img = go.GetComponent<Image>();
        if (img == null) return;

        Undo.RecordObject(img, "Set Image Color " + go.name);

        Color c = Hex(hex);
        c.a = alpha;
        img.color = c;
        img.raycastTarget = raycastTarget;

        EditorUtility.SetDirty(img);
    }

    private static void AddShadow(GameObject go, Vector2 distance)
    {
        Shadow shadow = go.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = go.AddComponent<Shadow>();
        }

        Undo.RecordObject(shadow, "Add Shadow");

        shadow.effectColor = new Color(0f, 0f, 0f, 0.68f);
        shadow.effectDistance = distance;
        shadow.useGraphicAlpha = true;

        EditorUtility.SetDirty(shadow);
    }

    private static GameObject FindSceneObject(string name)
    {
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject go in all)
        {
            if (go == null) continue;
            if (!go.scene.IsValid()) continue;

            if (go.name == name)
            {
                return go;
            }
        }

        return null;
    }

    private static Color Hex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }

        return Color.white;
    }
}
#endif