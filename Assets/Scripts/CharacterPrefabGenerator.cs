using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
#endif

/// <summary>
/// Procedural character pack generator for Unity 2022.3 LTS.
/// It creates 25 hero prefabs, 10 monster/boss prefabs, materials, and a demo scene.
/// Models are built from Unity primitive meshes only: capsule, sphere, cube, cylinder.
/// Root pivot is placed at the feet for board placement / drag-and-drop workflows.
/// </summary>
public class CharacterPrefabGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    private const string RootFolder = "Assets";
    private const string HeroesFolder = "Assets/Characters/Heroes";
    private const string MonstersFolder = "Assets/Characters/Monsters";
    private const string MaterialsFolder = "Assets/Materials";
    private const string PrefabsFolder = "Assets/Prefabs";
    private const string ScriptsFolder = "Assets/Scripts";
    private const string ScenePath = "Assets/CharacterShowcase.unity";

    private struct CharacterSpec
    {
        public string Name;
        public string Faction;
        public string Role;
        public int Cost;
        public int MaxHealth;
        public int AttackDamage;
        public float AttackSpeed;
        public int Armor;
        public string PrimaryHex;
        public string AccentHex;
        public string MetalHex;
        public bool IsMonster;
        public int Archetype;

        public CharacterSpec(
            string name,
            string faction,
            string role,
            int cost,
            int maxHealth,
            int attackDamage,
            float attackSpeed,
            int armor,
            string primaryHex,
            string accentHex,
            string metalHex,
            bool isMonster,
            int archetype)
        {
            Name = name;
            Faction = faction;
            Role = role;
            Cost = cost;
            MaxHealth = maxHealth;
            AttackDamage = attackDamage;
            AttackSpeed = attackSpeed;
            Armor = armor;
            PrimaryHex = primaryHex;
            AccentHex = accentHex;
            MetalHex = metalHex;
            IsMonster = isMonster;
            Archetype = archetype;
        }
    }

    [ContextMenu("Generate Mafia Auto-Battler Character Pack")]
    public void GenerateFromInspector()
    {
        GeneratePack();
    }

    [MenuItem("Tools/Mafia AutoBattler/Generate Character Pack")]
    public static void GeneratePack()
    {
        EnsureFolders();

        List<CharacterSpec> specs = BuildSpecs();
        List<GameObject> prefabs = new List<GameObject>();

        foreach (CharacterSpec spec in specs)
        {
            GameObject prefab = CreateCharacterPrefab(spec);
            prefabs.Add(prefab);
        }

        CreateShowcaseScene(prefabs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[CharacterPrefabGenerator] Done. Generated " + prefabs.Count + " prefabs and CharacterShowcase scene.");
    }

    private static void EnsureFolders()
    {
        CreateFolderIfMissing("Assets/Characters");
        CreateFolderIfMissing(HeroesFolder);
        CreateFolderIfMissing(MonstersFolder);
        CreateFolderIfMissing(MaterialsFolder);
        CreateFolderIfMissing(PrefabsFolder);
        CreateFolderIfMissing(PrefabsFolder + "/Heroes");
        CreateFolderIfMissing(PrefabsFolder + "/Monsters");
        CreateFolderIfMissing(ScriptsFolder);
    }

    private static void CreateFolderIfMissing(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
        {
            return;
        }

        string parent = System.IO.Path.GetDirectoryName(folder).Replace("\\", "/");
        string name = System.IO.Path.GetFileName(folder);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static List<CharacterSpec> BuildSpecs()
    {
        List<CharacterSpec> list = new List<CharacterSpec>();

        // Mafia: black, red, gold.
        list.Add(new CharacterSpec("Mafia Thug", "Mafia", "Melee Tank", 1, 650, 55, 0.75f, 25, "#1B1B1E", "#B71C1C", "#D4AF37", false, 0));
        list.Add(new CharacterSpec("Tommy Two Guns", "Mafia", "Ranged DPS", 2, 600, 65, 0.85f, 18, "#111111", "#8B0000", "#B8860B", false, 1));
        list.Add(new CharacterSpec("Don Vito", "Mafia", "Leader Tank", 3, 900, 50, 0.65f, 40, "#0E0E10", "#C9A227", "#A30000", false, 2));
        list.Add(new CharacterSpec("Silent Luca", "Mafia", "Assassin", 4, 700, 85, 1.00f, 22, "#151515", "#5C0000", "#C0C0C0", false, 3));
        list.Add(new CharacterSpec("Crimson Boss", "Mafia", "Final Carry", 5, 950, 95, 0.9f, 35, "#220000", "#E53935", "#FFD54F", false, 4));

        // Undercover cops: navy, gray, silver.
        list.Add(new CharacterSpec("Rookie Spy", "Undercover Cop", "Scout", 1, 550, 45, 0.75f, 20, "#0B1F3A", "#607D8B", "#B0BEC5", false, 5));
        list.Add(new CharacterSpec("Agent Mina", "Undercover Cop", "Control", 2, 620, 60, 0.85f, 25, "#102A43", "#2196F3", "#CFD8DC", false, 6));
        list.Add(new CharacterSpec("Inspector Kane", "Undercover Cop", "Bruiser", 3, 780, 70, 0.75f, 35, "#1A2634", "#90A4AE", "#ECEFF1", false, 7));
        list.Add(new CharacterSpec("Ghost Badge", "Undercover Cop", "Stealth", 4, 720, 75, 1.0f, 28, "#0D2538", "#00BCD4", "#B0BEC5", false, 8));
        list.Add(new CharacterSpec("Chief Raven", "Undercover Cop", "Commander", 5, 980, 80, 0.8f, 42, "#061A2B", "#455A64", "#FFFFFF", false, 9));

        // Smugglers: yellow, orange, green.
        list.Add(new CharacterSpec("Street Dealer", "Smuggler", "Economy", 1, 580, 50, 0.75f, 18, "#2E7D32", "#F9A825", "#5D4037", false, 10));
        list.Add(new CharacterSpec("Dock Runner", "Smuggler", "Skirmisher", 2, 700, 55, 0.7f, 30, "#00695C", "#FF8F00", "#78909C", false, 11));
        list.Add(new CharacterSpec("Black Market Doc", "Smuggler", "Support", 3, 750, 40, 0.7f, 26, "#1B5E20", "#FFB300", "#263238", false, 12));
        list.Add(new CharacterSpec("Cargo Queen", "Smuggler", "Carry", 4, 780, 85, 0.95f, 25, "#33691E", "#FF6F00", "#D7CCC8", false, 13));
        list.Add(new CharacterSpec("Golden Shark", "Smuggler", "Boss DPS", 5, 900, 95, 0.95f, 34, "#827717", "#FFD600", "#37474F", false, 14));

        // Street assassins: black, neon purple, red.
        list.Add(new CharacterSpec("Alley Blade", "Street Assassin", "Assassin", 1, 500, 60, 0.9f, 15, "#101010", "#7B1FA2", "#E53935", false, 15));
        list.Add(new CharacterSpec("Neon Fang", "Street Assassin", "Crit DPS", 2, 550, 70, 1.0f, 18, "#111111", "#D500F9", "#FF1744", false, 16));
        list.Add(new CharacterSpec("Razor Kid", "Street Assassin", "Duelist", 3, 650, 85, 1.1f, 22, "#212121", "#651FFF", "#F44336", false, 17));
        list.Add(new CharacterSpec("Night Panther", "Street Assassin", "Ambusher", 4, 750, 90, 1.05f, 26, "#000000", "#AA00FF", "#B71C1C", false, 18));
        list.Add(new CharacterSpec("King Of Streets", "Street Assassin", "Legendary Carry", 5, 850, 110, 1.1f, 30, "#050505", "#8E24AA", "#FF5252", false, 19));

        // Tycoons: gold, silver, white, black.
        list.Add(new CharacterSpec("Rich Guard", "Tycoon", "Tank", 1, 750, 45, 0.65f, 38, "#212121", "#D4AF37", "#C0C0C0", false, 20));
        list.Add(new CharacterSpec("Bankroller", "Tycoon", "Economy Tank", 2, 900, 50, 0.65f, 45, "#263238", "#FFC107", "#FFFFFF", false, 21));
        list.Add(new CharacterSpec("Lady Sterling", "Tycoon", "Backline Carry", 3, 850, 65, 0.9f, 30, "#F5F5F5", "#D4AF37", "#212121", false, 22));
        list.Add(new CharacterSpec("Iron Investor", "Tycoon", "Fortress", 4, 1050, 60, 0.7f, 55, "#424242", "#CFD8DC", "#FFC107", false, 23));
        list.Add(new CharacterSpec("The Chairman", "Tycoon", "Legendary Tank", 5, 1200, 75, 0.8f, 65, "#000000", "#FFD700", "#ECEFF1", false, 24));

        // Monsters / bosses: dark, red, purple, steel gray.
        list.Add(new CharacterSpec("Monster Thug", "Monster", "Wave Boss", 1, 450, 35, 0.65f, 10, "#2B2B2B", "#8B0000", "#616161", true, 25));
        list.Add(new CharacterSpec("Monster Dealer", "Monster", "Wave Boss", 2, 750, 50, 0.7f, 18, "#263238", "#6A1B9A", "#78909C", true, 26));
        list.Add(new CharacterSpec("Monster Blade", "Monster", "Wave Boss", 3, 850, 65, 0.85f, 22, "#212121", "#B71C1C", "#9E9E9E", true, 27));
        list.Add(new CharacterSpec("Monster Guard", "Monster", "Wave Boss", 4, 1050, 55, 0.6f, 40, "#37474F", "#D32F2F", "#B0BEC5", true, 28));
        list.Add(new CharacterSpec("Monster Enforcer", "Monster", "Wave Boss", 5, 1250, 75, 0.7f, 45, "#1C1C1C", "#C62828", "#757575", true, 29));
        list.Add(new CharacterSpec("Monster Shadow", "Monster", "Wave Boss", 6, 1100, 90, 1.0f, 30, "#0B0B0B", "#7B1FA2", "#424242", true, 30));
        list.Add(new CharacterSpec("Monster Tank", "Monster", "Wave Boss", 7, 1600, 70, 0.55f, 70, "#455A64", "#B71C1C", "#CFD8DC", true, 31));
        list.Add(new CharacterSpec("Monster Police", "Monster", "Wave Boss", 8, 1500, 95, 0.8f, 55, "#0D2538", "#D50000", "#90A4AE", true, 32));
        list.Add(new CharacterSpec("Monster Underboss", "Monster", "Wave Boss", 9, 1900, 110, 0.85f, 70, "#1A1A1A", "#9C27B0", "#D4AF37", true, 33));
        list.Add(new CharacterSpec("Final Boss", "Monster", "Final Boss", 10, 2600, 140, 0.9f, 90, "#000000", "#FF0000", "#FFD700", true, 34));

        return list;
    }

    private static GameObject CreateCharacterPrefab(CharacterSpec spec)
    {
        string cleanName = ToAssetName(spec.Name);
        string matFolder = MaterialsFolder + "/" + cleanName;
        CreateFolderIfMissing(matFolder);

        Material primary = CreateMaterial(matFolder + "/MAT_" + cleanName + "_Primary.mat", spec.PrimaryHex);
        Material accent = CreateMaterial(matFolder + "/MAT_" + cleanName + "_Accent.mat", spec.AccentHex);
        Material metal = CreateMaterial(matFolder + "/MAT_" + cleanName + "_Metal.mat", spec.MetalHex, 0.2f, 0.35f);
        Material skin = CreateMaterial(matFolder + "/MAT_" + cleanName + "_Skin.mat", spec.IsMonster ? "#6D4C41" : "#C68642");
        Material white = CreateMaterial(matFolder + "/MAT_" + cleanName + "_ClothLight.mat", "#ECECEC");

        GameObject root = new GameObject(cleanName);
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        CharacterInfo info = root.AddComponent<CharacterInfo>();
        info.characterName = spec.Name;
        info.faction = spec.Faction;
        info.role = spec.Role;
        info.cost = spec.Cost;
        info.maxHealth = spec.MaxHealth;
        info.attackDamage = spec.AttackDamage;
        info.attackSpeed = spec.AttackSpeed;
        info.armor = spec.Armor;

        CapsuleCollider collider = root.AddComponent<CapsuleCollider>();
        collider.center = new Vector3(0f, 0.95f, 0f);
        collider.height = 1.9f;
        collider.radius = spec.IsMonster ? 0.42f : 0.34f;

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        float heightScale = spec.IsMonster ? 1.12f : 1.0f;
        float widthScale = 1.0f + Mathf.Clamp(spec.Armor / 100f, 0f, 0.35f);

        // Body / torso.
        GameObject body = AddPrimitive(root, "Body", PrimitiveType.Capsule, primary,
            new Vector3(0f, 0.88f * heightScale, 0f),
            Quaternion.identity,
            new Vector3(0.55f * widthScale, 0.72f * heightScale, 0.42f * widthScale));

        // Shirt / armor front.
        AddPrimitive(root, "Clothes_Chest", PrimitiveType.Cube, spec.Faction == "Mafia" ? white : accent,
            new Vector3(0f, 1.02f * heightScale, -0.24f * widthScale),
            Quaternion.identity,
            new Vector3(0.46f * widthScale, 0.55f, 0.08f));

        // Head.
        AddPrimitive(root, "Head", PrimitiveType.Sphere, skin,
            new Vector3(0f, 1.72f * heightScale, 0f),
            Quaternion.identity,
            new Vector3(0.43f, 0.43f, 0.43f));

        // Hair or hat.
        if (spec.Archetype % 3 == 0)
        {
            AddPrimitive(root, "Hat_Brim", PrimitiveType.Cylinder, accent,
                new Vector3(0f, 1.95f * heightScale, -0.02f),
                Quaternion.identity,
                new Vector3(0.45f, 0.05f, 0.45f));
            AddPrimitive(root, "Hat_Top", PrimitiveType.Cylinder, primary,
                new Vector3(0f, 2.05f * heightScale, 0f),
                Quaternion.identity,
                new Vector3(0.32f, 0.16f, 0.32f));
        }
        else
        {
            AddPrimitive(root, "Hair", PrimitiveType.Sphere, primary,
                new Vector3(0f, 1.93f * heightScale, -0.04f),
                Quaternion.identity,
                new Vector3(0.46f, 0.18f, 0.42f));
        }

        // Legs.
        AddPrimitive(root, "Leg_L", PrimitiveType.Capsule, primary,
            new Vector3(-0.17f * widthScale, 0.38f, 0f),
            Quaternion.identity,
            new Vector3(0.18f, 0.42f, 0.18f));
        AddPrimitive(root, "Leg_R", PrimitiveType.Capsule, primary,
            new Vector3(0.17f * widthScale, 0.38f, 0f),
            Quaternion.identity,
            new Vector3(0.18f, 0.42f, 0.18f));

        // Arms.
        AddPrimitive(root, "Arm_L", PrimitiveType.Capsule, skin,
            new Vector3(-0.46f * widthScale, 1.05f * heightScale, -0.02f),
            Quaternion.Euler(0f, 0f, 22f),
            new Vector3(0.16f, 0.46f, 0.16f));
        AddPrimitive(root, "Arm_R", PrimitiveType.Capsule, skin,
            new Vector3(0.46f * widthScale, 1.05f * heightScale, -0.02f),
            Quaternion.Euler(0f, 0f, -22f),
            new Vector3(0.16f, 0.46f, 0.16f));

        // Shoulder straps / faction accent.
        AddPrimitive(root, "Strap_L", PrimitiveType.Cube, accent,
            new Vector3(-0.18f, 1.14f * heightScale, -0.29f),
            Quaternion.Euler(0f, 0f, 12f),
            new Vector3(0.08f, 0.65f, 0.06f));
        AddPrimitive(root, "Strap_R", PrimitiveType.Cube, accent,
            new Vector3(0.18f, 1.14f * heightScale, -0.29f),
            Quaternion.Euler(0f, 0f, -12f),
            new Vector3(0.08f, 0.65f, 0.06f));

        // Weapon varies by archetype.
        AddWeapon(root, spec, primary, accent, metal, widthScale, heightScale);

        // Feet marker / subtle base. It makes pivot-at-feet visible in scene.
        AddPrimitive(root, "Footprint_Base", PrimitiveType.Cylinder, CreateMaterial(MaterialsFolder + "/MAT_ShadowBase.mat", "#000000", 0f, 0.8f),
            new Vector3(0f, 0.025f, 0f),
            Quaternion.identity,
            new Vector3(0.62f, 0.025f, 0.62f));

        string prefabFolder = spec.IsMonster ? PrefabsFolder + "/Monsters" : PrefabsFolder + "/Heroes";
        string prefabPath = prefabFolder + "/" + cleanName + ".prefab";

        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            AssetDatabase.DeleteAsset(prefabPath);
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);

        return prefab;
    }

    private static void AddWeapon(GameObject root, CharacterSpec spec, Material primary, Material accent, Material metal, float widthScale, float heightScale)
    {
        int type = spec.Archetype % 5;

        if (spec.IsMonster)
        {
            type = spec.Archetype % 4;
        }

        switch (type)
        {
            case 0: // Bat / club.
                AddPrimitive(root, "Weapon_Bat", PrimitiveType.Cylinder, metal,
                    new Vector3(0.62f * widthScale, 1.25f * heightScale, -0.12f),
                    Quaternion.Euler(72f, 0f, 18f),
                    new Vector3(0.09f, 0.72f, 0.09f));
                break;
            case 1: // Dual pistols stylized.
                AddPrimitive(root, "Weapon_Gun_L", PrimitiveType.Cube, metal,
                    new Vector3(-0.58f * widthScale, 1.05f * heightScale, -0.38f),
                    Quaternion.identity,
                    new Vector3(0.12f, 0.12f, 0.36f));
                AddPrimitive(root, "Weapon_Gun_R", PrimitiveType.Cube, metal,
                    new Vector3(0.58f * widthScale, 1.05f * heightScale, -0.38f),
                    Quaternion.identity,
                    new Vector3(0.12f, 0.12f, 0.36f));
                break;
            case 2: // Cane / boss staff.
                AddPrimitive(root, "Weapon_Cane", PrimitiveType.Cylinder, metal,
                    new Vector3(0.5f * widthScale, 0.9f * heightScale, -0.18f),
                    Quaternion.Euler(15f, 0f, 8f),
                    new Vector3(0.05f, 0.85f, 0.05f));
                AddPrimitive(root, "Weapon_Cane_Top", PrimitiveType.Sphere, accent,
                    new Vector3(0.58f * widthScale, 1.36f * heightScale, -0.28f),
                    Quaternion.identity,
                    new Vector3(0.16f, 0.16f, 0.16f));
                break;
            case 3: // Blade.
                AddPrimitive(root, "Weapon_Blade", PrimitiveType.Cube, metal,
                    new Vector3(0.6f * widthScale, 1.12f * heightScale, -0.28f),
                    Quaternion.Euler(0f, 0f, -35f),
                    new Vector3(0.08f, 0.68f, 0.08f));
                AddPrimitive(root, "Weapon_Handle", PrimitiveType.Cube, primary,
                    new Vector3(0.46f * widthScale, 0.82f * heightScale, -0.14f),
                    Quaternion.Euler(0f, 0f, -35f),
                    new Vector3(0.12f, 0.22f, 0.12f));
                break;
            default: // Shield / briefcase.
                AddPrimitive(root, "Weapon_Briefcase_Shield", PrimitiveType.Cube, accent,
                    new Vector3(-0.55f * widthScale, 0.92f * heightScale, -0.25f),
                    Quaternion.identity,
                    new Vector3(0.32f, 0.48f, 0.12f));
                AddPrimitive(root, "Weapon_Handle", PrimitiveType.Cube, metal,
                    new Vector3(-0.55f * widthScale, 1.18f * heightScale, -0.34f),
                    Quaternion.identity,
                    new Vector3(0.22f, 0.06f, 0.06f));
                break;
        }
    }

    private static GameObject AddPrimitive(GameObject root, string name, PrimitiveType type, Material material, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(root.transform);
        obj.transform.localPosition = localPosition;
        obj.transform.localRotation = localRotation;
        obj.transform.localScale = localScale;

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }

        Collider collider = obj.GetComponent<Collider>();
        if (collider != null)
        {
            Object.DestroyImmediate(collider);
        }

        return obj;
    }

    private static Material CreateMaterial(string path, string hex, float metallic = 0f, float smoothness = 0.35f)
    {
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            existing.color = ParseHex(hex);
            existing.SetFloat("_Metallic", metallic);
            existing.SetFloat("_Glossiness", smoothness);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        Material material = new Material(Shader.Find("Standard"));
        material.color = ParseHex(hex);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Glossiness", smoothness);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static Color ParseHex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }

        return Color.magenta;
    }

    private static string ToAssetName(string value)
    {
        return value.Replace(" ", "").Replace("/", "_").Replace("-", "_");
    }

    private static void CreateShowcaseScene(List<GameObject> prefabs)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "CharacterShowcase";

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.12f, 0.14f);
        camera.orthographic = true;
        camera.orthographicSize = 10f;
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(8f, 10f, -12f);
        cameraObject.transform.rotation = Quaternion.Euler(55f, -35f, 0f);

        Material floorMaterial = CreateMaterial(MaterialsFolder + "/MAT_ShowcaseFloor.mat", "#2A2A2E");
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Showcase_Floor";
        floor.transform.position = new Vector3(7f, -0.05f, 3f);
        floor.transform.localScale = new Vector3(20f, 0.1f, 12f);
        floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

        int columns = 7;
        float spacingX = 2.2f;
        float spacingZ = 2.6f;
        Vector3 start = new Vector3(0f, 0f, 0f);

        for (int i = 0; i < prefabs.Count; i++)
        {
            int row = i / columns;
            int col = i % columns;
            Vector3 position = start + new Vector3(col * spacingX, 0f, row * spacingZ);

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[i]);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            CharacterInfo info = instance.GetComponent<CharacterInfo>();
            string label = info != null ? info.characterName : instance.name;
            CreateLabel(label, position + new Vector3(0f, 0.05f, -1f));
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    private static void CreateLabel(string text, Vector3 position)
    {
        GameObject labelObject = new GameObject("Label_" + ToAssetName(text));
        labelObject.transform.position = position;
        labelObject.transform.rotation = Quaternion.Euler(70f, 0f, 0f);

        TextMesh textMesh = labelObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = 42;
        textMesh.characterSize = 0.045f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = Color.white;
    }
#endif
}
