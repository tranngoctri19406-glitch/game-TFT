#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class GameViewHarmonyTool
{
    [MenuItem("Tools/Mafia Auto Battler/UI/Apply Balanced Game View V2")]
    public static void ApplyBalancedGameView()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[GameViewHarmonyTool] Hãy tắt Play Mode trước khi chỉnh UI.");
            return;
        }

        SetupCamera();
        SetupCanvas();
        SetupArenaVisual();
        SetupMainTexts();
        SetupTraitPanel();
        SetupBottomShopUI();
        SetupCombatButton();
        SetupResultPanel();
        HideOldBoardRenderer();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[GameViewHarmonyTool] Đã áp dụng layout V2.");
    }

    [MenuItem("Tools/Mafia Auto Battler/UI/Hide Old Board Visual")]
    public static void HideOldBoardRenderer()
    {
        GameObject board = FindSceneObject("Board");
        if (board == null) return;

        MeshRenderer mr = board.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            Undo.RecordObject(mr, "Hide Board Renderer");
            mr.enabled = false;
            EditorUtility.SetDirty(mr);
        }
    }

    // =========================
    // CAMERA
    // =========================
    private static void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[GameViewHarmonyTool] Không tìm thấy Main Camera.");
            return;
        }

        Undo.RecordObject(cam, "Setup Camera");
        Undo.RecordObject(cam.transform, "Setup Camera Transform");

        cam.orthographic = true;

        // Zoom gần hơn 1 chút để arena to hơn
        cam.orthographicSize = 4.45f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Hex("#111827");

        cam.transform.position = new Vector3(0f, 8.55f, -7.55f);
        cam.transform.rotation = Quaternion.Euler(48f, 0f, 0f);

        EditorUtility.SetDirty(cam);
    }

    // =========================
    // CANVAS
    // =========================
    private static void SetupCanvas()
    {
        GameObject canvasObject = FindSceneObject("ShopCanvas");
        if (canvasObject == null)
        {
            Debug.LogWarning("[GameViewHarmonyTool] Không tìm thấy ShopCanvas.");
            return;
        }

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        GraphicRaycaster raycaster = canvasObject.GetComponent<GraphicRaycaster>();

        if (canvas == null) canvas = canvasObject.AddComponent<Canvas>();
        if (scaler == null) scaler = canvasObject.AddComponent<CanvasScaler>();
        if (raycaster == null) raycaster = canvasObject.AddComponent<GraphicRaycaster>();

        Undo.RecordObject(canvas, "Setup Canvas");
        Undo.RecordObject(scaler, "Setup Canvas Scaler");

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;
        canvas.sortingOrder = 0;

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        EditorUtility.SetDirty(canvas);
        EditorUtility.SetDirty(scaler);
    }

    // =========================
    // ARENA VISUAL
    // =========================
    private static void SetupArenaVisual()
    {
        GameObject lunar = FindSceneObject("ArenaVisual_LunarFestival");
        GameObject mobile = FindSceneObject("ArenaVisual_MobileExpansion");

        if (lunar != null)
        {
            Undo.RecordObject(lunar.transform, "Setup Lunar Arena");
            lunar.transform.position = new Vector3(0f, -0.05f, 0f);
            lunar.transform.rotation = Quaternion.identity;
            lunar.transform.localScale = new Vector3(1.08f, 1.08f, 1.08f); // to hơn chút
            lunar.SetActive(true);
            EditorUtility.SetDirty(lunar);
        }

        if (mobile != null)
        {
            Undo.RecordObject(mobile.transform, "Setup Mobile Arena");
            mobile.transform.position = new Vector3(0f, -0.12f, 0f);
            mobile.transform.rotation = Quaternion.identity;
            mobile.transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
            mobile.SetActive(true);
            EditorUtility.SetDirty(mobile);
        }
    }

    // =========================
    // TOP TEXTS
    // =========================
    private static void SetupMainTexts()
    {
        // Màn
        SetRect(
            "StageText",
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -38f),
            new Vector2(360f, 58f)
        );
        SetTMP("StageText", 42, "#FFFFFF", TextAlignmentOptions.Center);

        // PhaseText: Chuẩn bị / Đang đánh
        SetRect(
            "PhaseText",
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -86f),
            new Vector2(380f, 48f)
        );
        SetTMP("PhaseText", 30, "#7CFF83", TextAlignmentOptions.Center);

        // Tổng sát thương
        SetRect(
            "DamageText",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-35f, -38f),
            new Vector2(420f, 42f)
        );
        SetTMP("DamageText", 29, "#FFA0A0", TextAlignmentOptions.Right);

        // Máu linh thú
        SetRect(
            "LivesText",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-35f, -78f),
            new Vector2(420f, 42f)
        );
        SetTMP("LivesText", 29, "#FFD966", TextAlignmentOptions.Right);
    }

    // =========================
    // TRAIT PANEL
    // =========================
    private static void SetupTraitPanel()
    {
        GameObject traitPanel = FindSceneObject("TraitPanel");
        if (traitPanel == null) return;

        // Khung tộc hệ to hơn
        SetRect(
            "TraitPanel",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(28f, -40f),
            new Vector2(360f, 430f)
        );

        SetImageColor("TraitPanel", "#111827", 0.76f);

        // Tăng size text trong toàn bộ panel
        TMP_Text[] texts = traitPanel.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text t in texts)
        {
            Undo.RecordObject(t, "Resize Trait Panel Text");

            // nếu text có nhiều dòng, font nhỏ hơn nhẹ
            if (t.text != null && t.text.Length > 14)
                t.fontSize = 18f;
            else
                t.fontSize = 22f;

            t.color = Hex("#F3F4F6");
            t.enableWordWrapping = true;

            EditorUtility.SetDirty(t);
        }

        // Tăng size các ô con trong trait panel nếu có
        RectTransform[] rects = traitPanel.GetComponentsInChildren<RectTransform>(true);
        foreach (RectTransform r in rects)
        {
            if (r == traitPanel.GetComponent<RectTransform>()) continue;

            if (r.name.ToLower().Contains("item") ||
                r.name.ToLower().Contains("row") ||
                r.name.ToLower().Contains("trait"))
            {
                Undo.RecordObject(r, "Resize Trait Row");
                Vector2 size = r.sizeDelta;
                if (size.y < 58f) size.y = 58f;
                if (size.x < 300f) size.x = 300f;
                r.sizeDelta = size;
                EditorUtility.SetDirty(r);
            }
        }
    }

    // =========================
    // SHOP / SETUP BAR
    // =========================
    private static void SetupBottomShopUI()
    {
        // Panel dưới to hơn
        SetRect(
            "ShopPanel",
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 220f)
        );
        SetImageColor("ShopPanel", "#0B1220", 0.90f);

        // Khu 5 ô tướng shop to hơn, nhìn rõ hơn
        SetRect(
            "ShopSlotsContainer",
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(290f, 24f),
            new Vector2(1280f, 180f)
        );

        // Khu gold, level, refresh, buyXP to hơn
        SetRect(
            "ShopControlsContainer",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(24f, 20f),
            new Vector2(400f, 180f)
        );

        SetRect(
            "GoldText",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(20f, 140f),
            new Vector2(330f, 40f)
        );
        SetTMP("GoldText", 30, "#FFD700", TextAlignmentOptions.Left);

        SetRect(
            "LevelText",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(20f, 100f),
            new Vector2(330f, 34f)
        );
        SetTMP("LevelText", 24, "#FFFFFF", TextAlignmentOptions.Left);

        SetRect(
            "RefreshButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(20f, 26f),
            new Vector2(165f, 54f)
        );

        SetRect(
            "BuyXPButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(195f, 26f),
            new Vector2(165f, 54f)
        );

        // Nếu có các slot con thì phóng to từng ô
        GameObject slotsContainer = FindSceneObject("ShopSlotsContainer");
        if (slotsContainer != null)
        {
            RectTransform[] children = slotsContainer.GetComponentsInChildren<RectTransform>(true);
            foreach (RectTransform child in children)
            {
                if (child == slotsContainer.GetComponent<RectTransform>()) continue;

                if (child.name.ToLower().Contains("slot"))
                {
                    Undo.RecordObject(child, "Resize Shop Slot");
                    child.sizeDelta = new Vector2(185f, 165f);
                    EditorUtility.SetDirty(child);
                }
            }

            TMP_Text[] slotTexts = slotsContainer.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text txt in slotTexts)
            {
                Undo.RecordObject(txt, "Resize Shop Slot Text");

                if (txt.name.ToLower().Contains("name"))
                    txt.fontSize = 20f;
                else
                    txt.fontSize = 16f;

                txt.alignment = TextAlignmentOptions.Center;
                txt.enableWordWrapping = true;
                EditorUtility.SetDirty(txt);
            }
        }
    }

    // =========================
    // COMBAT BUTTON
    // =========================
    private static void SetupCombatButton()
    {
        SetRect(
            "CombatButton",
            new Vector2(1f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(-36f, -24f),
            new Vector2(142f, 64f)
        );

        SetImageColor("CombatButton", "#B91C1C", 1f);

        TMP_Text text = FindChildTMP("CombatButton");
        if (text != null)
        {
            Undo.RecordObject(text, "Setup Combat Button Text");
            text.fontSize = 32f;
            text.color = Hex("#FFFFFF");
            text.alignment = TextAlignmentOptions.Center;
            EditorUtility.SetDirty(text);
        }
    }

    // =========================
    // RESULT PANEL
    // =========================
    private static void SetupResultPanel()
    {
        SetRect(
            "ResultPanel",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 35f),
            new Vector2(760f, 420f)
        );
        SetImageColor("ResultPanel", "#111827", 0.92f);

        SetRect(
            "ResultText",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 60f),
            new Vector2(650f, 220f)
        );
        SetTMP("ResultText", 36, "#FFFFFF", TextAlignmentOptions.Center);

        SetRect(
            "RestartButton",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -128f),
            new Vector2(230f, 66f)
        );
        SetImageColor("RestartButton", "#B91C1C", 1f);

        TMP_Text restartText = FindChildTMP("RestartButton");
        if (restartText != null)
        {
            Undo.RecordObject(restartText, "Setup Restart Text");
            restartText.fontSize = 28f;
            restartText.color = Hex("#FFFFFF");
            restartText.alignment = TextAlignmentOptions.Center;
            EditorUtility.SetDirty(restartText);
        }
    }

    // =========================
    // HELPERS
    // =========================
    private static void SetRect(
        string objectName,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 sizeDelta)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        RectTransform rect = go.GetComponent<RectTransform>();
        if (rect == null) return;

        Undo.RecordObject(rect, "Set Rect " + objectName);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
        EditorUtility.SetDirty(rect);
    }

    private static void SetTMP(string objectName, float fontSize, string hexColor, TextAlignmentOptions alignment)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        TMP_Text text = go.GetComponent<TMP_Text>();
        if (text == null) text = go.GetComponentInChildren<TMP_Text>(true);
        if (text == null) return;

        Undo.RecordObject(text, "Set TMP " + objectName);
        text.fontSize = fontSize;
        text.color = Hex(hexColor);
        text.alignment = alignment;
        text.enableWordWrapping = true;
        EditorUtility.SetDirty(text);
    }

    private static void SetImageColor(string objectName, string hexColor, float alpha)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        Image image = go.GetComponent<Image>();
        if (image == null) return;

        Undo.RecordObject(image, "Set Image Color " + objectName);
        Color c = Hex(hexColor);
        c.a = alpha;
        image.color = c;
        EditorUtility.SetDirty(image);
    }

    private static TMP_Text FindChildTMP(string objectName)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return null;
        return go.GetComponentInChildren<TMP_Text>(true);
    }

    private static GameObject FindSceneObject(string objectName)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject go in allObjects)
        {
            if (go == null) continue;
            if (!go.scene.IsValid()) continue;
            if (go.name == objectName) return go;
        }

        return null;
    }

    private static Color Hex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
            return color;

        return Color.white;
    }
}
#endif