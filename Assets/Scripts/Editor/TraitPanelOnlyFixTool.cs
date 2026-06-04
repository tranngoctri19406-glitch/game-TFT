#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class TraitPanelOnlyFixTool
{
    // CHỈNH Ở ĐÂY NẾU MUỐN TO/NHỎ HƠN
    private const float PanelWidth = 470f;
    private const float PanelHeight = 560f;
    private const float PanelPosX = 24f;
    private const float PanelPosY = -105f;

    private const float RowHeight = 88f;
    private const float IconSize = 42f;

    private const float TraitNameFontSize = 25f;
    private const float TraitDescFontSize = 20f;

    [MenuItem("Tools/Mafia Auto Battler/UI/Fix Trait Panel Bigger Only")]
    public static void FixTraitPanelBiggerOnly()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[TraitPanelOnlyFixTool] Tắt Play Mode trước khi chạy.");
            return;
        }

        FixTraitBackground();
        FixTraitPanel();
        FixTraitChildren();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[TraitPanelOnlyFixTool] Đã phóng to riêng thanh tộc hệ.");
    }

    private static void FixTraitBackground()
    {
        GameObject bg = FindSceneObject("HUD_Trait_BG");

        if (bg == null)
        {
            return;
        }

        RectTransform rect = bg.GetComponent<RectTransform>();

        if (rect == null)
        {
            rect = bg.AddComponent<RectTransform>();
        }

        Undo.RecordObject(rect, "Resize Trait BG");

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(PanelPosX - 8f, PanelPosY + 8f);
        rect.sizeDelta = new Vector2(PanelWidth + 24f, PanelHeight + 24f);
        rect.localScale = Vector3.one;

        Image img = bg.GetComponent<Image>();

        if (img != null)
        {
            Undo.RecordObject(img, "Style Trait BG");
            img.color = HexAlpha("#070B14", 0.82f);
            img.raycastTarget = false;
            EditorUtility.SetDirty(img);
        }

        EditorUtility.SetDirty(rect);
    }

    private static void FixTraitPanel()
    {
        GameObject panel = FindSceneObject("TraitPanel");

        if (panel == null)
        {
            Debug.LogWarning("[TraitPanelOnlyFixTool] Không tìm thấy TraitPanel.");
            return;
        }

        RectTransform rect = panel.GetComponent<RectTransform>();

        if (rect == null)
        {
            rect = panel.AddComponent<RectTransform>();
        }

        Undo.RecordObject(rect, "Resize TraitPanel");

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(PanelPosX, PanelPosY);
        rect.sizeDelta = new Vector2(PanelWidth, PanelHeight);
        rect.localScale = Vector3.one;

        Image img = panel.GetComponent<Image>();

        if (img != null)
        {
            Undo.RecordObject(img, "Style TraitPanel Image");
            img.color = HexAlpha("#0F172A", 0.72f);
            EditorUtility.SetDirty(img);
        }

        VerticalLayoutGroup vertical = panel.GetComponent<VerticalLayoutGroup>();

        if (vertical != null)
        {
            Undo.RecordObject(vertical, "Style Trait Vertical Layout");
            vertical.padding.left = 16;
            vertical.padding.right = 16;
            vertical.padding.top = 14;
            vertical.padding.bottom = 14;
            vertical.spacing = 10f;
            vertical.childControlWidth = true;
            vertical.childControlHeight = false;
            vertical.childForceExpandWidth = true;
            vertical.childForceExpandHeight = false;
            EditorUtility.SetDirty(vertical);
        }

        ContentSizeFitter fitter = panel.GetComponent<ContentSizeFitter>();

        if (fitter != null)
        {
            Undo.RecordObject(fitter, "Disable Trait ContentSizeFitter");
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            EditorUtility.SetDirty(fitter);
        }

        EditorUtility.SetDirty(rect);
    }

    private static void FixTraitChildren()
    {
        GameObject panel = FindSceneObject("TraitPanel");

        if (panel == null)
        {
            return;
        }

        RectTransform panelRect = panel.GetComponent<RectTransform>();

        RectTransform[] rects = panel.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rect in rects)
        {
            if (rect == panelRect)
            {
                continue;
            }

            string lower = rect.name.ToLower();

            if (lower.Contains("row") ||
                lower.Contains("item") ||
                lower.Contains("trait") ||
                lower.Contains("slot"))
            {
                Undo.RecordObject(rect, "Resize Trait Row");

                rect.localScale = Vector3.one;
                rect.sizeDelta = new Vector2(
                    Mathf.Max(rect.sizeDelta.x, PanelWidth - 32f),
                    Mathf.Max(rect.sizeDelta.y, RowHeight)
                );

                LayoutElement layout = rect.GetComponent<LayoutElement>();

                if (layout == null)
                {
                    layout = rect.gameObject.AddComponent<LayoutElement>();
                }

                Undo.RecordObject(layout, "Trait Row LayoutElement");
                layout.minHeight = RowHeight;
                layout.preferredHeight = RowHeight;
                layout.flexibleHeight = 0f;
                layout.minWidth = PanelWidth - 32f;
                layout.preferredWidth = PanelWidth - 32f;

                EditorUtility.SetDirty(layout);
                EditorUtility.SetDirty(rect);
            }

            if (lower.Contains("icon") ||
                lower.Contains("color") ||
                lower.Contains("image"))
            {
                Undo.RecordObject(rect, "Resize Trait Icon");

                rect.sizeDelta = new Vector2(
                    Mathf.Max(rect.sizeDelta.x, IconSize),
                    Mathf.Max(rect.sizeDelta.y, IconSize)
                );

                EditorUtility.SetDirty(rect);
            }
        }

        TMP_Text[] tmps = panel.GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text txt in tmps)
        {
            Undo.RecordObject(txt, "Resize Trait TMP Text");

            string lower = txt.name.ToLower();

            if (lower.Contains("name") ||
                lower.Contains("title") ||
                lower.Contains("trait"))
            {
                txt.fontSize = TraitNameFontSize;
            }
            else
            {
                txt.fontSize = TraitDescFontSize;
            }

            txt.color = Hex("#F8FAFC");
            txt.alignment = TextAlignmentOptions.Left;
            txt.enableWordWrapping = true;
            txt.overflowMode = TextOverflowModes.Overflow;
            txt.enableAutoSizing = false;

            AddShadow(txt.gameObject);

            RectTransform textRect = txt.GetComponent<RectTransform>();

            if (textRect != null)
            {
                Undo.RecordObject(textRect, "Resize Trait Text Rect");

                textRect.localScale = Vector3.one;
                textRect.sizeDelta = new Vector2(
                    Mathf.Max(textRect.sizeDelta.x, PanelWidth - 100f),
                    Mathf.Max(textRect.sizeDelta.y, 32f)
                );

                EditorUtility.SetDirty(textRect);
            }

            EditorUtility.SetDirty(txt);
        }

        Text[] legacyTexts = panel.GetComponentsInChildren<Text>(true);

        foreach (Text txt in legacyTexts)
        {
            Undo.RecordObject(txt, "Resize Trait Legacy Text");

            txt.fontSize = Mathf.RoundToInt(TraitDescFontSize);
            txt.color = Hex("#F8FAFC");
            txt.alignment = TextAnchor.MiddleLeft;
            txt.resizeTextForBestFit = false;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;

            AddShadow(txt.gameObject);

            EditorUtility.SetDirty(txt);
        }
    }

    private static void AddShadow(GameObject go)
    {
        Shadow shadow = go.GetComponent<Shadow>();

        if (shadow == null)
        {
            shadow = go.AddComponent<Shadow>();
        }

        Undo.RecordObject(shadow, "Add Trait Text Shadow");

        shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
        shadow.effectDistance = new Vector2(1.6f, -1.6f);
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