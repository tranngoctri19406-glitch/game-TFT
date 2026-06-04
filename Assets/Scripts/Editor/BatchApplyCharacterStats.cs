using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BatchApplyCharacterStats
{
    private const float DefaultRotateSpeed = 12f;
    private const float DefaultTargetSearchInterval = 0.15f;

    private struct StatRow
    {
        public string name;
        public int cost;
        public int hp;
        public int ad;
        public int armor;
        public float attackSpeed;
        public float attackRange;
        public float moveSpeed;

        public StatRow(
            string name,
            int cost,
            int hp,
            int ad,
            int armor,
            float attackSpeed,
            float attackRange,
            float moveSpeed
        )
        {
            this.name = name;
            this.cost = cost;
            this.hp = hp;
            this.ad = ad;
            this.armor = armor;
            this.attackSpeed = attackSpeed;
            this.attackRange = attackRange;
            this.moveSpeed = moveSpeed;
        }
    }

    private static readonly StatRow[] Stats =
    {
        // =======================
        // 25 TƯỚNG
        // =======================

        new StatRow("Mafia Thug", 1, 650, 55, 25, 0.75f, 1.8f, 3.2f),
        new StatRow("Tommy Two Guns", 2, 600, 70, 20, 0.90f, 4.2f, 2.8f),
        new StatRow("Don Vito", 3, 900, 55, 40, 0.65f, 1.8f, 2.7f),
        new StatRow("Silent Luca", 4, 700, 90, 20, 1.05f, 1.6f, 3.6f),
        new StatRow("Crimson Boss", 5, 1100, 95, 45, 0.80f, 1.8f, 3.0f),

        new StatRow("Rookie Spy", 1, 550, 45, 18, 0.90f, 4.0f, 3.0f),
        new StatRow("Agent Mina", 2, 620, 60, 22, 0.90f, 4.0f, 3.0f),
        new StatRow("Inspector Kane", 3, 820, 65, 32, 0.78f, 1.8f, 3.1f),
        new StatRow("Ghost Badge", 4, 720, 85, 22, 1.00f, 1.6f, 3.7f),
        new StatRow("Chief Raven", 5, 1050, 80, 42, 0.75f, 2.0f, 2.9f),

        new StatRow("Street Dealer", 1, 580, 50, 20, 0.85f, 4.0f, 3.0f),
        new StatRow("Dock Runner", 2, 700, 58, 28, 0.80f, 1.8f, 3.3f),
        new StatRow("Black Market Doc", 3, 680, 45, 22, 0.80f, 4.0f, 2.9f),
        new StatRow("Cargo Queen", 4, 820, 75, 30, 0.85f, 4.2f, 2.9f),
        new StatRow("Golden Shark", 5, 1050, 95, 38, 0.90f, 4.5f, 2.8f),

        new StatRow("Alley Blade", 1, 520, 60, 16, 1.05f, 1.6f, 3.7f),
        new StatRow("Neon Fang", 2, 580, 72, 18, 1.10f, 1.6f, 3.8f),
        new StatRow("Razor Kid", 3, 650, 82, 22, 1.00f, 1.6f, 3.6f),
        new StatRow("Night Panther", 4, 760, 92, 24, 1.10f, 1.6f, 3.8f),
        new StatRow("King Of Streets", 5, 980, 110, 32, 1.00f, 1.8f, 3.5f),

        new StatRow("Rich Guard", 1, 750, 45, 35, 0.70f, 1.8f, 2.8f),
        new StatRow("Bankroller", 2, 700, 52, 30, 0.75f, 4.0f, 2.7f),
        new StatRow("Lady Sterling", 3, 760, 65, 28, 0.82f, 4.0f, 2.8f),
        new StatRow("Iron Investor", 4, 950, 80, 45, 0.78f, 1.8f, 2.8f),
        new StatRow("The Chairman", 5, 1200, 100, 50, 0.80f, 2.0f, 2.7f),

        // =======================
        // 10 QUÁI / BOSS
        // =======================

        new StatRow("Monster Thug", 1, 450, 35, 10, 0.65f, 1.8f, 2.8f),
        new StatRow("Monster Dealer", 2, 550, 45, 15, 0.70f, 3.8f, 2.7f),
        new StatRow("Monster Blade", 3, 650, 60, 18, 0.85f, 1.6f, 3.3f),
        new StatRow("Monster Guard", 4, 800, 60, 32, 0.65f, 1.8f, 2.6f),
        new StatRow("Monster Enforcer", 5, 950, 75, 38, 0.75f, 1.8f, 2.8f),
        new StatRow("Monster Shadow", 6, 850, 90, 24, 1.00f, 1.6f, 3.6f),
        new StatRow("Monster Tank", 7, 1300, 75, 55, 0.55f, 1.8f, 2.4f),
        new StatRow("Monster Police", 8, 1050, 85, 36, 0.80f, 4.0f, 2.7f),
        new StatRow("Monster Underboss", 9, 1350, 105, 45, 0.85f, 2.0f, 3.0f),
        new StatRow("Final Boss", 10, 1800, 130, 60, 0.75f, 2.2f, 2.8f),
    };

    [MenuItem("Tools/Mafia Auto Battler/Fix/Apply Stats To 25 Heroes + 10 Bosses")]
    public static void ApplyStatsToAll()
    {
        Dictionary<string, StatRow> statMap = new Dictionary<string, StatRow>();

        foreach (StatRow stat in Stats)
        {
            statMap[Normalize(stat.name)] = stat;
        }

        int championDataUpdated = UpdateChampionDataAssets(statMap);
        int prefabUpdated = UpdatePrefabCombatSettings(statMap);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(
            "[BatchApplyCharacterStats] DONE | ChampionData updated: " +
            championDataUpdated +
            " | Prefab UnitCombat updated: " +
            prefabUpdated
        );

        EditorUtility.DisplayDialog(
            "Apply Stats Done",
            "Đã cập nhật:\n" +
            "- ChampionData: " + championDataUpdated + "\n" +
            "- Prefab UnitCombat: " + prefabUpdated,
            "OK"
        );
    }

    private static int UpdateChampionDataAssets(Dictionary<string, StatRow> statMap)
    {
        int updated = 0;

        string[] guids = AssetDatabase.FindAssets("t:ChampionData", new[] { "Assets" });

        if (guids.Length == 0)
        {
            guids = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets" });
        }

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);

            if (asset == null)
                continue;

            SerializedObject so = new SerializedObject(asset);

            string key = GetStatKeyFromAsset(asset, so, statMap);

            if (string.IsNullOrEmpty(key))
                continue;

            StatRow stat = statMap[key];

            bool changed = false;

            changed |= SetString(so, new[] { "championName", "characterName", "unitName" }, stat.name);
            changed |= SetNumber(so, new[] { "cost", "unitCost" }, stat.cost);
            changed |= SetNumber(so, new[] { "maxHealth", "hp", "health" }, stat.hp);
            changed |= SetNumber(so, new[] { "attackDamage", "ad", "damage" }, stat.ad);
            changed |= SetNumber(so, new[] { "armor" }, stat.armor);
            changed |= SetNumber(so, new[] { "attackSpeed", "as" }, stat.attackSpeed);
            changed |= SetNumber(so, new[] { "attackRange", "range" }, stat.attackRange);

            if (changed)
            {
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(asset);
                updated++;

                Debug.Log("[ChampionData] Updated " + stat.name + " at " + path);
            }
        }

        return updated;
    }

    private static int UpdatePrefabCombatSettings(Dictionary<string, StatRow> statMap)
    {
        int updated = 0;

        string[] prefabFolders =
        {
            "Assets/Characters/Heroes",
            "Assets/Characters/Monsters",
            "Assets/Prefabs/Heroes",
            "Assets/Prefabs/Monsters",
            "Assets/Prefabs"
        };

        HashSet<string> processedPaths = new HashSet<string>();

        foreach (string folder in prefabFolders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                continue;

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (processedPaths.Contains(path))
                    continue;

                processedPaths.Add(path);

                string prefabName = Path.GetFileNameWithoutExtension(path);
                string key = GetStatKeyFromName(prefabName, statMap);

                if (string.IsNullOrEmpty(key))
                    continue;

                StatRow stat = statMap[key];

                if (UpdateOnePrefab(path, stat))
                {
                    updated++;
                    Debug.Log("[Prefab] Updated UnitCombat: " + stat.name + " at " + path);
                }
            }
        }

        return updated;
    }

    private static bool UpdateOnePrefab(string prefabPath, StatRow stat)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);

        if (root == null)
            return false;

        bool changed = false;

        UnitCombat[] combats = root.GetComponentsInChildren<UnitCombat>(true);

        if (combats == null || combats.Length == 0)
        {
            Debug.LogWarning("[Prefab] Missing UnitCombat: " + prefabPath);
        }
        else
        {
            foreach (UnitCombat combat in combats)
            {
                SerializedObject so = new SerializedObject(combat);

                bool localChanged = false;

                localChanged |= SetNumber(so, new[] { "attackRange" }, stat.attackRange);
                localChanged |= SetNumber(so, new[] { "moveSpeed" }, stat.moveSpeed);
                localChanged |= SetNumber(so, new[] { "rotateSpeed" }, DefaultRotateSpeed);
                localChanged |= SetNumber(so, new[] { "targetSearchInterval" }, DefaultTargetSearchInterval);

                if (localChanged)
                {
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(combat);
                    changed = true;
                }
            }
        }

        if (changed)
        {
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }

        PrefabUtility.UnloadPrefabContents(root);

        return changed;
    }

    private static string GetStatKeyFromAsset(
        UnityEngine.Object asset,
        SerializedObject so,
        Dictionary<string, StatRow> statMap
    )
    {
        string displayName = GetString(so, new[] { "championName", "characterName", "unitName" });

        if (!string.IsNullOrWhiteSpace(displayName))
        {
            string keyFromDisplayName = GetStatKeyFromName(displayName, statMap);

            if (!string.IsNullOrEmpty(keyFromDisplayName))
                return keyFromDisplayName;
        }

        return GetStatKeyFromName(asset.name, statMap);
    }

    private static string GetStatKeyFromName(string rawName, Dictionary<string, StatRow> statMap)
    {
        string normalized = Normalize(rawName);

        if (statMap.ContainsKey(normalized))
            return normalized;

        foreach (string key in statMap.Keys)
        {
            if (normalized.Contains(key))
                return key;

            if (key.Contains(normalized))
                return key;
        }

        return null;
    }

    private static string Normalize(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        value = value.ToLowerInvariant();
        value = value.Replace(" ", "");
        value = value.Replace("_", "");
        value = value.Replace("-", "");
        value = value.Replace("'", "");
        value = value.Replace("data", "");

        string result = "";

        foreach (char c in value)
        {
            if (!char.IsDigit(c))
                result += c;
        }

        return result;
    }

    private static string GetString(SerializedObject so, string[] propertyNames)
    {
        foreach (string propertyName in propertyNames)
        {
            SerializedProperty property = so.FindProperty(propertyName);

            if (property != null && property.propertyType == SerializedPropertyType.String)
                return property.stringValue;
        }

        return null;
    }

    private static bool SetString(SerializedObject so, string[] propertyNames, string value)
    {
        foreach (string propertyName in propertyNames)
        {
            SerializedProperty property = so.FindProperty(propertyName);

            if (property != null && property.propertyType == SerializedPropertyType.String)
            {
                if (property.stringValue != value)
                {
                    property.stringValue = value;
                    return true;
                }
            }
        }

        return false;
    }

    private static bool SetNumber(SerializedObject so, string[] propertyNames, float value)
    {
        foreach (string propertyName in propertyNames)
        {
            SerializedProperty property = so.FindProperty(propertyName);

            if (property == null)
                continue;

            if (property.propertyType == SerializedPropertyType.Integer)
            {
                int intValue = Mathf.RoundToInt(value);

                if (property.intValue != intValue)
                {
                    property.intValue = intValue;
                    return true;
                }
            }

            if (property.propertyType == SerializedPropertyType.Float)
            {
                if (!Mathf.Approximately(property.floatValue, value))
                {
                    property.floatValue = value;
                    return true;
                }
            }
        }

        return false;
    }
}