#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FinalTraitAndShopSizeTool
{
    [MenuItem("Tools/Mafia Auto Battler/UI/Final Resize Trait And Shop Slots")]
    [MenuItem("Tools/Mafia Auto Battler/Fix/Final Resize Trait And Shop Slots")]
    public static void ResizeTraitAndShopSlots()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[FinalTraitAndShopSizeTool] Tắt Play Mode trước khi chạy tool.");
            return;
        }

        ResizeTraitPanel();
        ResizeShopSlots();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[FinalTraitAndShopSizeTool] Đã phóng to TraitPanel và 5 ShopSlot.");
    }

    // =====================================================
    // 1. FIX THANH TỘC HỆ BÊN TRÁI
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
                new Vector2(18f, -95f),
                new Vector2(380f, 455f)
            );

            Image bgImage = traitBg.GetComponent<Image>();
            if (bgImage != null)
            {
                Undo.RecordObject(bgImage, "Style Trait BG");
                bgImage.color = HexAlpha("#070B14", 0.82f);
                bgImage.raycastTarget = false;
                EditorUtility.SetDirty(bgImage);
            }
        }

        if (traitPanel == null)
        {
            Debug.LogWarning("[FinalTraitAndShopSizeTool] Không tìm thấy TraitPanel.");
            return;
        }

        SetRect(
            traitPanel,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(30f, -108f),
            new Vector2(350f, 420f)
        );

        Image panelImage = traitPanel.GetComponent<Image>();
        if (panelImage != null)
        {
            Undo.RecordObject(panelImage, "Style TraitPanel Image");
            panelImage.color = HexAlpha("#0F172A", 0.72f);
            EditorUtility.SetDirty(panelImage);
        }

        VerticalLayoutGroup vertical = traitPanel.GetComponent<VerticalLayoutGroup>();
        if (vertical != null)
        {
            Undo.RecordObject(vertical, "Fix TraitPanel VerticalLayoutGroup");

            vertical.padding.left = 12;
            vertical.padding.right = 12;
            vertical.padding.top = 12;
            vertical.padding.bottom = 12;
            vertical.spacing = 8f;

            vertical.childControlWidth = true;
            vertical.childControlHeight = true;
            vertical.childForceExpandWidth = true;
            vertical.childForceExpandHeight = false;

            EditorUtility.SetDirty(vertical);
        }

        ContentSizeFitter fitter = traitPanel.GetComponent<ContentSizeFitter>();
        if (fitter != null)
        {
            Undo.RecordObject(fitter, "Disable TraitPanel ContentSizeFitter");
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            EditorUtility.SetDirty(fitter);
        }

        string[] rows =
        {
            "TraitRow_Mafia",
            "TraitRow_Smuggler",
            "TraitRow_StreetAssassin",
            "TraitRow_Tycoon",
            "TraitRow_UndercoverCop"
        };

        foreach (string rowName in rows)
        {
            GameObject row = FindSceneObject(rowName);
            if (row == null) continue;

            SetRectSizeOnly(row, new Vector2(326f, 72f));

            LayoutElement layout = row.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = row.AddComponent<LayoutElement>();
            }

            Undo.RecordObject(layout, "Fix Trait Row LayoutElement");

            layout.minWidth = 326f;
            layout.preferredWidth = 326f;
            layout.minHeight = 72f;
            layout.preferredHeight = 72f;
            layout.flexibleHeight = 0f;

            EditorUtility.SetDirty(layout);

            HorizontalLayoutGroup horizontal = row.GetComponent<HorizontalLayoutGroup>();
            if (horizontal != null)
            {
                Undo.RecordObject(horizontal, "Fix Trait Row HorizontalLayoutGroup");

                horizontal.padding.left = 6;
                horizontal.padding.right = 6;
                horizontal.padding.top = 4;
                horizontal.padding.bottom = 4;
                horizontal.spacing = 8f;

                horizontal.childControlWidth = true;
                horizontal.childControlHeight = true;
                horizontal.childForceExpandWidth = false;
                horizontal.childForceExpandHeight = false;

                EditorUtility.SetDirty(horizontal);
            }

            FixTraitRowChildren(row);
        }
    }

    private static void FixTraitRowChildren(GameObject row)
    {
        Image[] images = row.GetComponentsInChildren<Image>(true);
        foreach (Image img in images)
        {
            RectTransform rt = img.GetComponent<RectTransform>();
            if (rt == null) continue;

            string lower = img.gameObject.name.ToLower();

            if (lower.Contains("icon") ||
                lower.Contains("color") ||
                lower.Contains("image") ||
                img.transform.parent == row.transform)
            {
                Undo.RecordObject(rt, "Resize Trait Icon");
                rt.sizeDelta = new Vector2(36f, 36f);
                rt.localScale = Vector3.one;
                EditorUtility.SetDirty(rt);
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
                text.fontSize = 19f;
            }
            else
            {
                text.fontSize = 14.5f;
            }

            text.color = Hex("#F8FAFC");
            text.alignment = TextAlignmentOptions.Left;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.enableAutoSizing = false;

            AddShadow(text.gameObject, new Vector2(1.3f, -1.3f));

            RectTransform textRt = text.GetComponent<RectTransform>();
            if (textRt != null)
            {
                Undo.RecordObject(textRt, "Fix Trait Text Rect");
                textRt.localScale = Vector3.one;
                textRt.sizeDelta = new Vector2(Mathf.Max(textRt.sizeDelta.x, 230f), Mathf.Max(textRt.sizeDelta.y, 28f));
                EditorUtility.SetDirty(textRt);
            }

            EditorUtility.SetDirty(text);
        }

        Text[] legacyTexts = row.GetComponentsInChildren<Text>(true);
        foreach (Text text in legacyTexts)
        {
            Undo.RecordObject(text, "Resize Legacy Trait Text");

            text.fontSize = 15;
            text.color = Hex("#F8FAFC");
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            AddShadow(text.gameObject, new Vector2(1.3f, -1.3f));

            EditorUtility.SetDirty(text);
        }
    }

    // =====================================================
    // 2. FIX 5 Ô TƯỚNG SHOP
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
                new Vector2(0f, 265f)
            );

            Image bgImage = shopBg.GetComponent<Image>();
            if (bgImage != null)
            {
                Undo.RecordObject(bgImage, "Style Shop BG");
                bgImage.color = HexAlpha("#050914", 0.94f);
                bgImage.raycastTarget = false;
                EditorUtility.SetDirty(bgImage);
            }
        }

        if (slotsContainer == null)
        {
            Debug.LogWarning("[FinalTraitAndShopSizeTool] Không tìm thấy ShopSlotsContainer.");
            return;
        }

        SetRect(
            slotsContainer,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(330f, 28f),
            new Vector2(1320f, 220f)
        );

        HorizontalLayoutGroup horizontal = slotsContainer.GetComponent<HorizontalLayoutGroup>();
        if (horizontal != null)
        {
            Undo.RecordObject(horizontal, "Fix ShopSlots HorizontalLayoutGroup");

            horizontal.padding.left = 8;
            horizontal.padding.right = 8;
            horizontal.padding.top = 8;
            horizontal.padding.bottom = 8;
            horizontal.spacing = 16f;

            horizontal.childControlWidth = true;
            horizontal.childControlHeight = true;
            horizontal.childForceExpandWidth = true;
            horizontal.childForceExpandHeight = true;

            EditorUtility.SetDirty(horizontal);
        }

        GridLayoutGroup grid = slotsContainer.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            Undo.RecordObject(grid, "Fix ShopSlots GridLayoutGroup");

            grid.cellSize = new Vector2(245f, 195f);
            grid.spacing = new Vector2(16f, 0f);
            grid.padding.left = 8;
            grid.padding.right = 8;
            grid.padding.top = 8;
            grid.padding.bottom = 8;

            EditorUtility.SetDirty(grid);
        }

        for (int i = 0; i < 5; i++)
        {
            GameObject slot = FindSceneObject("ShopSlot_" + i);
            if (slot == null) continue;

            SetRectSizeOnly(slot, new Vector2(245f, 195f));

            LayoutElement layout = slot.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = slot.AddComponent<LayoutElement>();
            }

            Undo.RecordObject(layout, "Fix ShopSlot LayoutElement");

            layout.minWidth = 230f;
            layout.preferredWidth = 245f;
            layout.minHeight = 180f;
            layout.preferredHeight = 195f;
            layout.flexibleWidth = 1f;
            layout.flexibleHeight = 1f;

            EditorUtility.SetDirty(layout);

            Image slotImage = slot.GetComponent<Image>();
            if (slotImage != null)
            {
                Undo.RecordObject(slotImage, "Style ShopSlot Image");
                slotImage.color = HexAlpha("#132238", 0.97f);
                EditorUtility.SetDirty(slotImage);
            }

            FixShopSlotChildren(slot);
        }
    }

    private static void FixShopSlotChildren(GameObject slot)
    {
        Transform portrait = slot.transform.Find("PortraitImage");
        Transform nameText = slot.transform.Find("NameText");
        Transform costText = slot.transform.Find("CostText");
        Transform statsText = slot.transform.Find("StatsText");

        if (portrait != null)
        {
            RectTransform rt = portrait.GetComponent<RectTransform>();
            if (rt != null)
            {
                Undo.RecordObject(rt, "Fix PortraitImage Rect");

                rt.anchorMin = new Vector2(0.08f, 0.47f);
                rt.anchorMax = new Vector2(0.92f, 0.98f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.offsetMin = new Vector2(0f, 0f);
                rt.offsetMax = new Vector2(0f, 0f);
                rt.localScale = Vector3.one;

                EditorUtility.SetDirty(rt);
            }
        }

        if (nameText != null)
        {
            RectTransform rt = nameText.GetComponent<RectTransform>();
            if (rt != null)
            {
                Undo.RecordObject(rt, "Fix NameText Rect");

                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 76f);
                rt.sizeDelta = new Vector2(-12f, 34f);
                rt.localScale = Vector3.one;

                EditorUtility.SetDirty(rt);
            }
        }

        if (costText != null)
        {
            RectTransform rt = costText.GetComponent<RectTransform>();
            if (rt != null)
            {
                Undo.RecordObject(rt, "Fix CostText Rect");

                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(12f, 24f);
                rt.sizeDelta = new Vector2(44f, 28f);
                rt.localScale = Vector3.one;

                EditorUtility.SetDirty(rt);
            }
        }

        if (statsText != null)
        {
            RectTransform rt = statsText.GetComponent<RectTransform>();
            if (rt != null)
            {
                Undo.RecordObject(rt, "Fix StatsText Rect");

                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 18f);
                rt.sizeDelta = new Vector2(-16f, 54f);
                rt.localScale = Vector3.one;

                EditorUtility.SetDirty(rt);
            }
        }

        TMP_Text[] texts = slot.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            Undo.RecordObject(text, "Style ShopSlot TMP");

            string lower = text.gameObject.name.ToLower();

            if (lower.Contains("name"))
            {
                text.fontSize = 18.5f;
                text.color = Hex("#FFFFFF");
                text.alignment = TextAlignmentOptions.Center;
            }
            else if (lower.Contains("cost"))
            {
                text.fontSize = 17.5f;
                text.color = Hex("#FFD700");
                text.alignment = TextAlignmentOptions.Left;
            }
            else
            {
                text.fontSize = 14.2f;
                text.color = Hex("#E2E8F0");
                text.alignment = TextAlignmentOptions.Center;
            }

            text.enableAutoSizing = false;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;

            AddShadow(text.gameObject, new Vector2(1.2f, -1.2f));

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

    private static void SetRectSizeOnly(GameObject go, Vector2 sizeDelta)
    {
        if (go == null) return;

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) return;

        Undo.RecordObject(rt, "Set Size Only " + go.name);

        rt.sizeDelta = sizeDelta;
        rt.localScale = Vector3.one;

        EditorUtility.SetDirty(rt);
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

    private static Color HexAlpha(string hex, float alpha)
    {
        Color color = Hex(hex);
        color.a = alpha;
        return color;
    }
}
#endif