#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FinalShopUIFixTool
{
    [MenuItem("Tools/Mafia Auto Battler/UI/Final Fix Shop UI Only")]
    [MenuItem("Tools/Mafia Auto Battler/Fix/Final Fix Shop UI Only")]
    public static void FixShopUIOnly()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[FinalShopUIFixTool] Tắt Play Mode trước khi chạy.");
            return;
        }

        FixShopControls();
        FixShopButtons();
        FixShopSlots();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[FinalShopUIFixTool] Đã fix khu Gold / Level / Button / Shop card.");
    }

    private static void FixShopControls()
    {
        SetRect("ShopControlsContainer",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(28f, 28f),
            new Vector2(520f, 210f));

        SetRect("GoldText",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, -6f),
            new Vector2(500f, 48f));

        SetRect("LevelText",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, -62f),
            new Vector2(500f, 42f));

        StyleTMP("GoldText", 30f, "#FFD700", TextAlignmentOptions.Left, false);
        StyleTMP("LevelText", 23f, "#FFFFFF", TextAlignmentOptions.Left, false);
    }

    private static void FixShopButtons()
    {
        SetRect("RefreshButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 14f),
            new Vector2(210f, 64f));

        SetRect("BuyXPButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(230f, 14f),
            new Vector2(210f, 64f));

        StyleButton("RefreshButton", "#111827", "#FFFFFF", 22f);
        StyleButton("BuyXPButton", "#111827", "#FFFFFF", 22f);
    }

    private static void FixShopSlots()
    {
        SetRect("ShopSlotsContainer",
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(320f, 24f),
            new Vector2(1320f, 220f));

        for (int i = 0; i < 5; i++)
        {
            GameObject slot = FindSceneObject("ShopSlot_" + i);
            if (slot == null) continue;

            SetRect(slot,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(i * 260f + 125f, 0f),
                new Vector2(240f, 190f));

            Image slotImage = slot.GetComponent<Image>();
            if (slotImage != null)
            {
                Undo.RecordObject(slotImage, "Fix Shop Slot Color");
                slotImage.color = HexAlpha("#132238", 0.96f);
                EditorUtility.SetDirty(slotImage);
            }

            FixSlotChild(slot, "PortraitImage",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -8f),
                new Vector2(110f, 85f));

            FixSlotChild(slot, "NameText",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 74f),
                new Vector2(-16f, 34f));

            FixSlotChild(slot, "CostText",
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(14f, 24f),
                new Vector2(38f, 28f));

            FixSlotChild(slot, "StatsText",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 18f),
                new Vector2(-16f, 52f));

            StyleSlotTexts(slot);
        }
    }

    private static void FixSlotChild(
        GameObject slot,
        string childName,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 pos,
        Vector2 size)
    {
        Transform child = slot.transform.Find(childName);
        if (child == null) return;

        RectTransform rect = child.GetComponent<RectTransform>();
        if (rect == null) return;

        Undo.RecordObject(rect, "Fix " + childName);

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        EditorUtility.SetDirty(rect);
    }

    private static void StyleSlotTexts(GameObject slot)
    {
        TMP_Text[] texts = slot.GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text text in texts)
        {
            Undo.RecordObject(text, "Style Shop Slot Text");

            string lower = text.name.ToLower();

            if (lower.Contains("name"))
            {
                text.fontSize = 18f;
                text.color = Hex("#FFFFFF");
                text.alignment = TextAlignmentOptions.Center;
            }
            else if (lower.Contains("cost"))
            {
                text.fontSize = 18f;
                text.color = Hex("#FFD700");
                text.alignment = TextAlignmentOptions.Left;
            }
            else
            {
                text.fontSize = 14f;
                text.color = Hex("#E2E8F0");
                text.alignment = TextAlignmentOptions.Center;
            }

            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.enableAutoSizing = false;

            AddShadow(text.gameObject);

            EditorUtility.SetDirty(text);
        }
    }

    private static void SetRect(
        string objectName,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 pos,
        Vector2 size)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null)
        {
            Debug.LogWarning("[FinalShopUIFixTool] Không tìm thấy: " + objectName);
            return;
        }

        SetRect(go, anchorMin, anchorMax, pivot, pos, size);
    }

    private static void SetRect(
        GameObject go,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 pos,
        Vector2 size)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        if (rect == null) return;

        Undo.RecordObject(rect, "Fix Rect " + go.name);

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        EditorUtility.SetDirty(rect);
    }

    private static void StyleTMP(string objectName, float fontSize, string colorHex, TextAlignmentOptions alignment, bool wrap)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        TMP_Text tmp = go.GetComponent<TMP_Text>();
        if (tmp == null) tmp = go.GetComponentInChildren<TMP_Text>(true);
        if (tmp == null) return;

        Undo.RecordObject(tmp, "Style TMP " + objectName);

        tmp.fontSize = fontSize;
        tmp.color = Hex(colorHex);
        tmp.alignment = alignment;
        tmp.enableWordWrapping = wrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.enableAutoSizing = false;

        AddShadow(tmp.gameObject);

        EditorUtility.SetDirty(tmp);
    }

    private static void StyleButton(string objectName, string bgHex, string textHex, float fontSize)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            Undo.RecordObject(img, "Style Button Image");
            img.color = Hex(bgHex);
            img.raycastTarget = true;
            EditorUtility.SetDirty(img);
        }

        Button btn = go.GetComponent<Button>();
        if (btn != null)
        {
            Undo.RecordObject(btn, "Style Button");

            ColorBlock cb = btn.colors;
            cb.normalColor = Hex(bgHex);
            cb.highlightedColor = Hex("#334155");
            cb.pressedColor = Hex("#7F1D1D");
            cb.selectedColor = Hex(bgHex);
            cb.disabledColor = Hex("#475569");
            btn.colors = cb;

            EditorUtility.SetDirty(btn);
        }

        TMP_Text[] texts = go.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            Undo.RecordObject(text, "Style Button Text");

            text.fontSize = fontSize;
            text.color = Hex(textHex);
            text.alignment = TextAlignmentOptions.Center;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.enableAutoSizing = false;

            AddShadow(text.gameObject);

            EditorUtility.SetDirty(text);
        }

        Text[] legacyTexts = go.GetComponentsInChildren<Text>(true);
        foreach (Text text in legacyTexts)
        {
            Undo.RecordObject(text, "Style Legacy Button Text");

            text.fontSize = Mathf.RoundToInt(fontSize);
            text.color = Hex(textHex);
            text.alignment = TextAnchor.MiddleCenter;

            EditorUtility.SetDirty(text);
        }
    }

    private static void AddShadow(GameObject go)
    {
        Shadow shadow = go.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = go.AddComponent<Shadow>();
        }

        Undo.RecordObject(shadow, "Add Shadow");

        shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        shadow.effectDistance = new Vector2(1.4f, -1.4f);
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
            if (go.name == name) return go;
        }

        return null;
    }

    private static Color Hex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color c))
        {
            return c;
        }

        return Color.white;
    }

    private static Color HexAlpha(string hex, float alpha)
    {
        Color c = Hex(hex);
        c.a = alpha;
        return c;
    }
}
#endif