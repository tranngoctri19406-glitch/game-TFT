#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class BatchAttachUnitAnimators
{
    [MenuItem("Tools/Mafia Auto Battler/Fix/Add Combat Animators To 35 Units")]
    public static void AddAnimators()
    {
        string[] folders =
        {
            "Assets/Characters/Heroes",
            "Assets/Characters/Monsters",
            "Assets/Prefabs/Heroes",
            "Assets/Prefabs/Monsters",
            "Assets/Prefabs"
        };

        int fixedCount = 0;

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                continue;

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject root = PrefabUtility.LoadPrefabContents(path);

                if (root == null)
                    continue;

                UnitCombat combat = root.GetComponent<UnitCombat>();
                UnitCombatAnimator animator = root.GetComponent<UnitCombatAnimator>();

                if (animator == null)
                {
                    animator = root.AddComponent<UnitCombatAnimator>();
                }

                if (combat != null)
                {
                    SerializedObject so = new SerializedObject(combat);
                    SerializedProperty prop = so.FindProperty("combatAnimator");

                    if (prop != null)
                    {
                        prop.objectReferenceValue = animator;
                        so.ApplyModifiedProperties();
                    }
                }

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);

                fixedCount++;
                Debug.Log("[BatchAttachUnitAnimators] Fixed: " + path);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Done",
            "Đã gắn UnitCombatAnimator cho " + fixedCount + " prefab.",
            "OK"
        );
    }
}
#endif