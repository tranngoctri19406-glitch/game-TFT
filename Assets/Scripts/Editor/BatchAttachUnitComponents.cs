using UnityEditor;
using UnityEngine;

public static class BatchAttachUnitComponents
{
    [MenuItem("Tools/Mafia Auto Battler/Fix/Add Gameplay Components To Character Prefabs")]
    public static void AddGameplayComponentsToPrefabs()
    {
        string[] searchFolders =
        {
            "Assets/Characters/Heroes",
            "Assets/Characters/Monsters",
            "Assets/Prefabs/Heroes",
            "Assets/Prefabs/Monsters"
        };

        int fixedCount = 0;

        foreach (string folder in searchFolders)
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });

            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);

                if (prefabRoot == null)
                {
                    continue;
                }

                bool isMonster =
                    path.ToLower().Contains("monster") ||
                    prefabRoot.name.ToLower().Contains("monster") ||
                    prefabRoot.name.ToLower().Contains("boss");

                FixOnePrefab(prefabRoot, isMonster);

                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                PrefabUtility.UnloadPrefabContents(prefabRoot);

                fixedCount++;
                Debug.Log("[BatchAttachUnitComponents] Fixed prefab: " + path);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Done",
            "Đã gắn gameplay components cho " + fixedCount + " prefab.",
            "OK"
        );
    }

    private static void FixOnePrefab(GameObject root, bool isMonster)
    {
        BoxCollider boxCollider = GetOrAdd<BoxCollider>(root);
        boxCollider.center = new Vector3(0f, 0.95f, 0f);
        boxCollider.size = new Vector3(0.9f, 1.9f, 0.7f);

        Rigidbody rigidbody = GetOrAdd<Rigidbody>(root);
        rigidbody.useGravity = false;
        rigidbody.isKinematic = true;

        GridOccupant gridOccupant = GetOrAdd<GridOccupant>(root);
        GridDraggableUnit draggableUnit = GetOrAdd<GridDraggableUnit>(root);
        UnitChampionIdentity identity = GetOrAdd<UnitChampionIdentity>(root);
        UnitHealth health = GetOrAdd<UnitHealth>(root);
        UnitTeam unitTeam = GetOrAdd<UnitTeam>(root);
        UnitCombat unitCombat = GetOrAdd<UnitCombat>(root);

        SetTeam(unitTeam, isMonster ? BattleTeamType.Enemy : BattleTeamType.Player);

        LinkUnitCombat(unitCombat, identity, health, unitTeam);
        LinkUnitHealth(health, identity);

        EditorUtility.SetDirty(root);
    }

    private static T GetOrAdd<T>(GameObject root) where T : Component
    {
        T component = root.GetComponent<T>();

        if (component == null)
        {
            component = root.AddComponent<T>();
        }

        return component;
    }

    private static void SetTeam(UnitTeam unitTeam, BattleTeamType team)
    {
        SerializedObject so = new SerializedObject(unitTeam);

        SerializedProperty teamLower = so.FindProperty("team");
        SerializedProperty teamUpper = so.FindProperty("Team");

        if (teamLower != null)
        {
            teamLower.enumValueIndex = (int)team;
        }
        else if (teamUpper != null)
        {
            teamUpper.enumValueIndex = (int)team;
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(unitTeam);
    }

    private static void LinkUnitCombat(
        UnitCombat unitCombat,
        UnitChampionIdentity identity,
        UnitHealth health,
        UnitTeam unitTeam
    )
    {
        SerializedObject so = new SerializedObject(unitCombat);

        SetObjectReference(so, "identity", identity);
        SetObjectReference(so, "health", health);
        SetObjectReference(so, "unitTeam", unitTeam);

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(unitCombat);
    }

    private static void LinkUnitHealth(UnitHealth health, UnitChampionIdentity identity)
    {
        SerializedObject so = new SerializedObject(health);

        SetObjectReference(so, "identity", identity);

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(health);
    }

    private static void SetObjectReference(
        SerializedObject so,
        string propertyName,
        Object value
    )
    {
        SerializedProperty property = so.FindProperty(propertyName);

        if (property != null)
        {
            property.objectReferenceValue = value;
        }
    }
}