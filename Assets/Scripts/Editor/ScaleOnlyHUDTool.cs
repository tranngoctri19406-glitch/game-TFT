#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ScaleOnlyHUDTool
{
    // CHỈ CHỈNH 2 THÔNG SỐ NÀY
    private const float TraitPanelScale = 1.25f;
    private const float ShopSlotsScale = 1.20f;

    [MenuItem("Tools/Mafia Auto Battler/UI/Scale Only Trait And Shop")]
    public static void ScaleOnlyTraitAndShop()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[ScaleOnlyHUDTool] Tắt Play Mode trước khi chạy.");
            return;
        }

        ScaleObject("TraitPanel", TraitPanelScale);
        ScaleObject("ShopSlotsContainer", ShopSlotsScale);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[ScaleOnlyHUDTool] Đã phóng to TraitPanel và ShopSlotsContainer. Không chỉnh gì khác.");
    }

    [MenuItem("Tools/Mafia Auto Battler/UI/Reset Scale Trait And Shop")]
    public static void ResetScaleTraitAndShop()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[ScaleOnlyHUDTool] Tắt Play Mode trước khi chạy.");
            return;
        }

        ScaleObject("TraitPanel", 1f);
        ScaleObject("ShopSlotsContainer", 1f);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[ScaleOnlyHUDTool] Đã reset scale về 1.");
    }

    private static void ScaleObject(string objectName, float scale)
    {
        GameObject obj = FindSceneObject(objectName);

        if (obj == null)
        {
            Debug.LogWarning("[ScaleOnlyHUDTool] Không tìm thấy object: " + objectName);
            return;
        }

        RectTransform rect = obj.GetComponent<RectTransform>();

        if (rect == null)
        {
            Debug.LogWarning("[ScaleOnlyHUDTool] Object không có RectTransform: " + objectName);
            return;
        }

        Undo.RecordObject(rect, "Scale " + objectName);

        rect.localScale = new Vector3(scale, scale, 1f);

        EditorUtility.SetDirty(rect);
    }

    private static GameObject FindSceneObject(string objectName)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject go in allObjects)
        {
            if (go == null) continue;
            if (!go.scene.IsValid()) continue;

            if (go.name == objectName)
            {
                return go;
            }
        }

        return null;
    }
}
#endif