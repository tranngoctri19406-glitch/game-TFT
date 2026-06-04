#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ScaleSelectedUIX5Tool
{
    private const float ScaleValue = 5f;

    [MenuItem("Tools/Mafia Auto Battler/UI/Scale Selected UI X5")]
    [MenuItem("Tools/Mafia Auto Battler/Fix/Scale Selected UI X5")]
    public static void ScaleSelectedUIX5()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Tắt Play Mode trước khi chạy.");
            return;
        }

        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Hãy chọn object UI trong Hierarchy trước.");
            return;
        }

        RectTransform rect = selected.GetComponent<RectTransform>();

        if (rect == null)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Object đang chọn không phải UI RectTransform: " + selected.name);
            return;
        }

        Undo.RecordObject(rect, "Scale Selected UI X5");

        rect.localScale = new Vector3(ScaleValue, ScaleValue, 1f);

        EditorUtility.SetDirty(rect);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[ScaleSelectedUIX5Tool] Đã phóng to x5: " + selected.name);
    }

    [MenuItem("Tools/Mafia Auto Battler/UI/Reset Selected UI Scale")]
    [MenuItem("Tools/Mafia Auto Battler/Fix/Reset Selected UI Scale")]
    public static void ResetSelectedUIScale()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Tắt Play Mode trước khi chạy.");
            return;
        }

        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Hãy chọn object UI trong Hierarchy trước.");
            return;
        }

        RectTransform rect = selected.GetComponent<RectTransform>();

        if (rect == null)
        {
            Debug.LogWarning("[ScaleSelectedUIX5Tool] Object đang chọn không phải UI RectTransform: " + selected.name);
            return;
        }

        Undo.RecordObject(rect, "Reset Selected UI Scale");

        rect.localScale = Vector3.one;

        EditorUtility.SetDirty(rect);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[ScaleSelectedUIX5Tool] Đã reset scale về 1: " + selected.name);
    }
}
#endif