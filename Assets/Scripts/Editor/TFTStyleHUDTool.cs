#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class TFTStyleHUDTool
{
    private const string CanvasName = "ShopCanvas";

    [MenuItem("Tools/Mafia Auto Battler/UI/Fix TFT Readable HUD")]
    public static void FixTFTReadableHUD()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[TFTStyleHUDTool] Tắt Play Mode trước khi chạy tool.");
            return;
        }

        Canvas canvas = GetOrCreateCanvas();
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        SetupCanvas(canvas);
        SetupCamera();
        ResetArenaScale();

        CleanupOldHudPanels(canvasRect);
        BuildBackgroundPanels(canvasRect);

        SetupTopTexts();
        SetupRightTexts();
        SetupTraitPanel();
        SetupBottomShop();
        SetupShopButtons();
        SetupShopSlots();
        SetupCombatButton();
        SetupResultPanel();

        RemoveStrayButtons();
        HideOldBoardRenderer();
        HideMisalignedGridRenderers();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[TFTStyleHUDTool] Fixed readable TFT-like HUD hoàn chỉnh.");
    }

    // =========================================================
    // CANVAS / CAMERA / ARENA
    // =========================================================

    private static Canvas GetOrCreateCanvas()
    {
        GameObject canvasObj = FindSceneObject(CanvasName);

        if (canvasObj == null)
        {
            canvasObj = new GameObject(CanvasName);
            Undo.RegisterCreatedObjectUndo(canvasObj, "Create ShopCanvas");
            canvasObj.AddComponent<RectTransform>();
            canvasObj.AddComponent<Canvas>();
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        Canvas canvas = canvasObj.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = canvasObj.AddComponent<Canvas>();
        }

        return canvas;
    }

    private static void SetupCanvas(Canvas canvas)
    {
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        GraphicRaycaster raycaster = canvas.GetComponent<GraphicRaycaster>();

        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        }

        if (raycaster == null)
        {
            raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        Undo.RecordObject(canvas, "Setup Canvas");
        Undo.RecordObject(scaler, "Setup Canvas Scaler");

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;
        canvas.sortingOrder = 50;

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        EditorUtility.SetDirty(canvas);
        EditorUtility.SetDirty(scaler);
    }

    private static void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam, "Setup Camera");
        Undo.RecordObject(cam.transform, "Setup Camera Transform");

        cam.orthographic = true;
        cam.orthographicSize = 4.55f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Hex("#0B1024");

        cam.transform.position = new Vector3(0f, 8.45f, -7.55f);
        cam.transform.rotation = Quaternion.Euler(48f, 0f, 0f);

        EditorUtility.SetDirty(cam);
        EditorUtility.SetDirty(cam.transform);
    }

    private static void ResetArenaScale()
    {
        ResetArenaObject("ArenaVisual_LunarFestival", new Vector3(0f, -0.06f, 0f));
        ResetArenaObject("ArenaVisual_MobileExpansion", new Vector3(0f, -0.14f, 0f));
    }

    private static void ResetArenaObject(string name, Vector3 position)
    {
        GameObject go = FindSceneObject(name);
        if (go == null) return;

        Undo.RecordObject(go.transform, "Reset Arena " + name);

        go.transform.position = position;
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        go.SetActive(true);

        EditorUtility.SetDirty(go);
        EditorUtility.SetDirty(go.transform);
    }

    // =========================================================
    // CLEANUP OLD HUD
    // =========================================================

    private static void CleanupOldHudPanels(RectTransform canvasRect)
    {
        string[] importantObjects =
        {
            "StageText",
            "PhaseText",
            "DamageText",
            "LivesText",
            "TraitPanel",
            "ShopPanel",
            "ShopControlsContainer",
            "ShopSlotsContainer",
            "CombatButton",
            "ResultPanel",
            "ResultText",
            "RestartButton",
            "GoldText",
            "LevelText",
            "RefreshButton",
            "BuyXPButton"
        };

        foreach (string objName in importantObjects)
        {
            GameObject obj = FindSceneObject(objName);
            if (obj != null)
            {
                Undo.SetTransformParent(obj.transform, canvasRect, "Move " + objName + " Back To Canvas");
                obj.transform.SetAsLastSibling();
                EditorUtility.SetDirty(obj);
            }
        }

        string[] oldPanels =
        {
            "HUD_TopBar",
            "HUD_PhaseBar",
            "HUD_RightInfoPanel",
            "HUD_LeftTraitPanel",
            "HUD_BottomShopBar",
            "HUD_Top_Info_BG",
            "HUD_Right_Info_BG",
            "HUD_Shop_BG",
            "HUD_Trait_BG"
        };

        foreach (string panelName in oldPanels)
        {
            GameObject panel = FindSceneObject(panelName);
            if (panel != null)
            {
                Undo.DestroyObjectImmediate(panel);
            }
        }
    }

    private static void BuildBackgroundPanels(RectTransform canvasRect)
    {
        GameObject topBg = CreatePanel("HUD_Top_Info_BG", canvasRect, "#070B14", 0.78f);
        SetRect(topBg,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -12f),
            new Vector2(420f, 86f));

        GameObject rightBg = CreatePanel("HUD_Right_Info_BG", canvasRect, "#070B14", 0.78f);
        SetRect(rightBg,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-24f, -22f),
            new Vector2(430f, 112f));

        GameObject traitBg = CreatePanel("HUD_Trait_BG", canvasRect, "#070B14", 0.72f);
        SetRect(traitBg,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(18f, -95f),
            new Vector2(455f, 535f));

        GameObject shopBg = CreatePanel("HUD_Shop_BG", canvasRect, "#050914", 0.94f);
        SetRect(shopBg,
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 260f));

        topBg.transform.SetAsFirstSibling();
        rightBg.transform.SetAsFirstSibling();
        traitBg.transform.SetAsFirstSibling();
        shopBg.transform.SetAsFirstSibling();
    }

    // =========================================================
    // TOP / RIGHT TEXT
    // =========================================================

    private static void SetupTopTexts()
    {
        SetRectByName("StageText",
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -18f),
            new Vector2(390f, 42f));

        SetRectByName("PhaseText",
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -58f),
            new Vector2(330f, 34f));

        StyleText("StageText", 34f, "#FFFFFF", TextAlignmentOptions.Center, true);
        StyleText("PhaseText", 24f, "#7CFF83", TextAlignmentOptions.Center, true);
    }

    private static void SetupRightTexts()
    {
        SetRectByName("DamageText",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-42f, -24f),
            new Vector2(400f, 38f));

        SetRectByName("LivesText",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-42f, -66f),
            new Vector2(400f, 38f));

        StyleText("DamageText", 24f, "#FF9A9A", TextAlignmentOptions.Right, true);
        StyleText("LivesText", 24f, "#FFD966", TextAlignmentOptions.Right, true);
    }

    // =========================================================
    // TRAIT PANEL
    // =========================================================

    private static void SetupTraitPanel()
    {
        GameObject trait = FindSceneObject("TraitPanel");
        if (trait == null) return;

        SetRect(trait,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(28f, -108f),
            new Vector2(420f, 500f));

        SetImageColor(trait, "#0F172A", 0.58f);

        TMP_Text[] tmpTexts = trait.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text txt in tmpTexts)
        {
            Undo.RecordObject(txt, "Style Trait TMP");

            string lower = txt.name.ToLower();

            if (lower.Contains("name") || lower.Contains("title") || lower.Contains("trait"))
            {
                txt.fontSize = 22f;
            }
            else
            {
                txt.fontSize = 18f;
            }

            txt.color = Hex("#F8FAFC");
            txt.alignment = TextAlignmentOptions.Left;
            txt.enableWordWrapping = true;
            txt.overflowMode = TextOverflowModes.Overflow;

            AddShadow(txt.gameObject, new Vector2(1.6f, -1.6f));
            EditorUtility.SetDirty(txt);
        }

        Text[] legacyTexts = trait.GetComponentsInChildren<Text>(true);
        foreach (Text txt in legacyTexts)
        {
            Undo.RecordObject(txt, "Style Trait Legacy Text");

            txt.fontSize = 18;
            txt.color = Hex("#F8FAFC");
            txt.alignment = TextAnchor.MiddleLeft;

            AddShadow(txt.gameObject, new Vector2(1.6f, -1.6f));
            EditorUtility.SetDirty(txt);
        }

        RectTransform traitRootRect = trait.GetComponent<RectTransform>();
        RectTransform[] rects = trait.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rect in rects)
        {
            if (rect == traitRootRect) continue;

            string lower = rect.name.ToLower();

            if (lower.Contains("trait") || lower.Contains("row") || lower.Contains("item"))
            {
                Undo.RecordObject(rect, "Resize Trait Row");

                rect.sizeDelta = new Vector2(
                    Mathf.Max(rect.sizeDelta.x, 380f),
                    Mathf.Max(rect.sizeDelta.y, 82f)
                );

                EditorUtility.SetDirty(rect);
            }
        }

        LayoutGroup layout = trait.GetComponent<LayoutGroup>();
        if (layout != null)
        {
            Undo.RecordObject(layout, "Style Trait Layout");

            if (layout is VerticalLayoutGroup vertical)
            {
                vertical.spacing = 8f;
                vertical.padding.left = 12;
                vertical.padding.right = 12;
                vertical.padding.top = 12;
                vertical.padding.bottom = 12;
            }

            EditorUtility.SetDirty(layout);
        }
    }

    // =========================================================
    // SHOP / SETUP BAR
    // =========================================================

    private static void SetupBottomShop()
    {
        GameObject shopPanel = FindSceneObject("ShopPanel");
        GameObject controls = FindSceneObject("ShopControlsContainer");
        GameObject slots = FindSceneObject("ShopSlotsContainer");

        if (shopPanel != null)
        {
            SetRect(shopPanel,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 260f));

            SetImageColor(shopPanel, "#050914", 0.25f);
        }

        if (controls != null)
        {
            SetRect(controls,
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(24f, 24f),
                new Vector2(420f, 215f));
        }

        if (slots != null)
        {
            SetRect(slots,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(280f, 24f),
                new Vector2(1390f, 220f));
        }

        SetRectByName("GoldText",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, -2f),
            new Vector2(400f, 42f));

        SetRectByName("LevelText",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, -50f),
            new Vector2(400f, 38f));

        StyleText("GoldText", 31f, "#FFD700", TextAlignmentOptions.Left, true);
        StyleText("LevelText", 23f, "#FFFFFF", TextAlignmentOptions.Left, true);
    }

    private static void SetupShopButtons()
    {
        SetRectByName("RefreshButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 10f),
            new Vector2(190f, 68f));

        SetRectByName("BuyXPButton",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(205f, 10f),
            new Vector2(190f, 68f));

        StyleButton("RefreshButton", "#111827", "#FFFFFF", 24f);
        StyleButton("BuyXPButton", "#111827", "#FFFFFF", 24f);
    }

    private static void SetupShopSlots()
    {
        GameObject slots = FindSceneObject("ShopSlotsContainer");
        if (slots == null) return;

        SetRect(slots,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(280f, 24f),
            new Vector2(1390f, 220f));

        HorizontalLayoutGroup h = slots.GetComponent<HorizontalLayoutGroup>();
        if (h != null)
        {
            Undo.RecordObject(h, "Setup Shop Horizontal Layout");

            h.padding.left = 8;
            h.padding.right = 8;
            h.padding.top = 8;
            h.padding.bottom = 8;
            h.spacing = 16f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;

            EditorUtility.SetDirty(h);
        }

        GridLayoutGroup g = slots.GetComponent<GridLayoutGroup>();
        if (g != null)
        {
            Undo.RecordObject(g, "Setup Shop Grid Layout");

            g.cellSize = new Vector2(255f, 195f);
            g.spacing = new Vector2(16f, 0f);
            g.padding.left = 8;
            g.padding.right = 8;
            g.padding.top = 8;
            g.padding.bottom = 8;

            EditorUtility.SetDirty(g);
        }

        for (int i = 0; i < 5; i++)
        {
            GameObject slot = FindSceneObject("ShopSlot_" + i);
            if (slot == null) continue;

            SetRect(slot,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(i * 270f + 128f, 0f),
                new Vector2(250f, 192f));

            LayoutElement le = slot.GetComponent<LayoutElement>();
            if (le == null)
            {
                le = slot.AddComponent<LayoutElement>();
            }

            Undo.RecordObject(le, "Setup Shop Slot LayoutElement");

            le.preferredWidth = 250f;
            le.preferredHeight = 192f;
            le.minWidth = 235f;
            le.minHeight = 180f;
            le.flexibleWidth = 1f;
            le.flexibleHeight = 1f;

            EditorUtility.SetDirty(le);

            SetImageColor(slot, "#132238", 0.96f);

            TMP_Text[] texts = slot.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text txt in texts)
            {
                Undo.RecordObject(txt, "Style Shop Slot Text");

                string lower = txt.name.ToLower();

                if (lower.Contains("name"))
                {
                    txt.fontSize = 21f;
                    txt.color = Hex("#FFFFFF");
                }
                else if (lower.Contains("cost") || lower.Contains("gold"))
                {
                    txt.fontSize = 20f;
                    txt.color = Hex("#FFD700");
                }
                else
                {
                    txt.fontSize = 17f;
                    txt.color = Hex("#E2E8F0");
                }

                txt.alignment = TextAlignmentOptions.Center;
                txt.enableWordWrapping = true;
                txt.overflowMode = TextOverflowModes.Overflow;

                AddShadow(txt.gameObject, new Vector2(1.4f, -1.4f));
                EditorUtility.SetDirty(txt);
            }

            Text[] legacyTexts = slot.GetComponentsInChildren<Text>(true);
            foreach (Text txt in legacyTexts)
            {
                Undo.RecordObject(txt, "Style Shop Legacy Text");

                txt.fontSize = 17;
                txt.color = Hex("#FFFFFF");
                txt.alignment = TextAnchor.MiddleCenter;

                AddShadow(txt.gameObject, new Vector2(1.4f, -1.4f));
                EditorUtility.SetDirty(txt);
            }

            Image[] images = slot.GetComponentsInChildren<Image>(true);
            foreach (Image img in images)
            {
                Undo.RecordObject(img, "Style Shop Slot Image");

                if (img.gameObject == slot)
                {
                    img.color = HexAlpha("#132238", 0.96f);
                }
                else
                {
                    Color c = img.color;
                    c.a = Mathf.Max(c.a, 0.95f);
                    img.color = c;
                }

                EditorUtility.SetDirty(img);
            }
        }
    }

    // =========================================================
    // COMBAT / RESULT
    // =========================================================

    private static void SetupCombatButton()
    {
        GameObject button = FindSceneObject("CombatButton");
        if (button == null) return;

        SetRect(button,
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-36f, 285f),
            new Vector2(165f, 74f));

        StyleButton("CombatButton", "#B91C1C", "#FFFFFF", 31f);
    }

    private static void SetupResultPanel()
    {
        GameObject result = FindSceneObject("ResultPanel");
        if (result == null) return;

        SetRect(result,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 40f),
            new Vector2(760f, 400f));

        SetImageColor(result, "#111827", 0.92f);

        // Ẩn result panel lúc đang setup để không che giữa màn.
        result.SetActive(false);

        SetRectByName("ResultText",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 60f),
            new Vector2(650f, 220f));

        StyleText("ResultText", 36f, "#FFFFFF", TextAlignmentOptions.Center, true);

        SetRectByName("RestartButton",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -120f),
            new Vector2(240f, 68f));

        StyleButton("RestartButton", "#B91C1C", "#FFFFFF", 28f);
    }

    private static void RemoveStrayButtons()
    {
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject go in all)
        {
            if (go == null) continue;
            if (!go.scene.IsValid()) continue;

            // Chỉ xóa nút mặc định thừa tên đúng là "Button".
            // Không xóa CombatButton, RestartButton, BuyXPButton, RefreshButton.
            if (go.name == "Button")
            {
                Undo.DestroyObjectImmediate(go);
            }
        }
    }

    // =========================================================
    // GRID VISUAL FIX
    // =========================================================

    private static void HideOldBoardRenderer()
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

    private static void HideMisalignedGridRenderers()
    {
        string[] gridNames =
        {
            "GridSystem",
            "BoardGridSystem",
            "EnemyGridSystem"
        };

        foreach (string gridName in gridNames)
        {
            GameObject grid = FindSceneObject(gridName);
            if (grid == null) continue;

            Renderer[] renderers = grid.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer r in renderers)
            {
                Undo.RecordObject(r, "Hide Grid Renderer");
                r.enabled = false;
                EditorUtility.SetDirty(r);
            }
        }
    }

    // =========================================================
    // HELPERS
    // =========================================================

    private static GameObject CreatePanel(string name, RectTransform parent, string color, float alpha)
    {
        GameObject go = FindSceneObject(name);

        if (go == null)
        {
            go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            go.AddComponent<Image>();
        }
        else
        {
            Undo.SetTransformParent(go.transform, parent, "Move " + name);
        }

        Image img = go.GetComponent<Image>();
        if (img == null)
        {
            img = go.AddComponent<Image>();
        }

        Undo.RecordObject(img, "Set Panel Image Color");

        img.color = HexAlpha(color, alpha);
        img.raycastTarget = false;

        EditorUtility.SetDirty(img);
        EditorUtility.SetDirty(go);

        return go;
    }

    private static void SetRectByName(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        GameObject go = FindSceneObject(name);
        if (go == null) return;

        SetRect(go, anchorMin, anchorMax, pivot, pos, size);
    }

    private static void SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        if (rect == null)
        {
            rect = go.AddComponent<RectTransform>();
        }

        Undo.RecordObject(rect, "Set Rect " + go.name);

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        EditorUtility.SetDirty(rect);
    }

    private static void StyleText(string objectName, float size, string color, TextAlignmentOptions alignment, bool shadow)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        TMP_Text tmp = go.GetComponent<TMP_Text>();
        if (tmp == null)
        {
            tmp = go.GetComponentInChildren<TMP_Text>(true);
        }

        if (tmp != null)
        {
            Undo.RecordObject(tmp, "Style TMP " + objectName);

            tmp.fontSize = size;
            tmp.color = Hex(color);
            tmp.alignment = alignment;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;

            if (shadow)
            {
                AddShadow(tmp.gameObject, new Vector2(2f, -2f));
            }

            EditorUtility.SetDirty(tmp);
        }

        Text legacy = go.GetComponent<Text>();
        if (legacy == null)
        {
            legacy = go.GetComponentInChildren<Text>(true);
        }

        if (legacy != null)
        {
            Undo.RecordObject(legacy, "Style Text " + objectName);

            legacy.fontSize = Mathf.RoundToInt(size);
            legacy.color = Hex(color);
            legacy.alignment = TextAnchor.MiddleCenter;

            if (shadow)
            {
                AddShadow(legacy.gameObject, new Vector2(2f, -2f));
            }

            EditorUtility.SetDirty(legacy);
        }
    }

    private static void StyleButton(string objectName, string bg, string textColor, float textSize)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null) return;

        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            Undo.RecordObject(img, "Style Button Image");

            img.color = Hex(bg);
            img.raycastTarget = true;

            EditorUtility.SetDirty(img);
        }

        Button btn = go.GetComponent<Button>();
        if (btn != null)
        {
            Undo.RecordObject(btn, "Style Button Colors");

            ColorBlock colors = btn.colors;
            colors.normalColor = Hex(bg);
            colors.highlightedColor = Hex("#334155");
            colors.pressedColor = Hex("#7F1D1D");
            colors.selectedColor = Hex(bg);
            colors.disabledColor = Hex("#475569");

            btn.colors = colors;

            EditorUtility.SetDirty(btn);
        }

        TMP_Text[] tmps = go.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text txt in tmps)
        {
            Undo.RecordObject(txt, "Style Button TMP");

            txt.fontSize = textSize;
            txt.color = Hex(textColor);
            txt.alignment = TextAlignmentOptions.Center;
            txt.enableWordWrapping = true;
            txt.overflowMode = TextOverflowModes.Overflow;

            AddShadow(txt.gameObject, new Vector2(1.5f, -1.5f));
            EditorUtility.SetDirty(txt);
        }

        Text[] texts = go.GetComponentsInChildren<Text>(true);
        foreach (Text txt in texts)
        {
            Undo.RecordObject(txt, "Style Button Text");

            txt.fontSize = Mathf.RoundToInt(textSize);
            txt.color = Hex(textColor);
            txt.alignment = TextAnchor.MiddleCenter;

            AddShadow(txt.gameObject, new Vector2(1.5f, -1.5f));
            EditorUtility.SetDirty(txt);
        }
    }

    private static void SetImageColor(GameObject go, string hex, float alpha)
    {
        Image img = go.GetComponent<Image>();
        if (img == null) return;

        Undo.RecordObject(img, "Set Image Color " + go.name);

        Color c = Hex(hex);
        c.a = alpha;
        img.color = c;

        // Không tự tắt raycast ở đây để tránh làm hỏng button.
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

        shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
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