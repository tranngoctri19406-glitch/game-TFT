using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MafiaCharacterPrefabGenerator
{
    private class Data
    {
        public string name, faction, role, primary, secondary, accent, weapon;
        public int cost, hp, ad, armor;
        public float aspd, height;
        public bool monster, female;
    }

    private static readonly Data[] all = new Data[]
    {
        D("Mafia Thug","Mafia","Melee Tank",1,650,55,0.75f,25,false,false,"Mat_Shirt","Mat_Pants","Mat_AccentRed","Bat",1.00f),
        D("Tommy Two Guns","Mafia","Marksman",2,600,70,0.85f,20,false,false,"Mat_MafiaBlack","Mat_Pants","Mat_MafiaGold","DoublePistol",1.00f),
        D("Don Vito","Mafia","Tank",3,900,50,0.65f,40,false,false,"Mat_MafiaBlack","Mat_TycoonWhite","Mat_MafiaGold","Cane",1.12f),
        D("Silent Luca","Mafia","Assassin",4,700,85,1.05f,18,false,false,"Mat_MafiaBlack","Mat_Pants","Mat_AccentRed","Knife",1.00f),
        D("Crimson Boss","Mafia","Frontliner",5,1100,90,0.80f,45,false,false,"Mat_AccentRed","Mat_MafiaBlack","Mat_MafiaGold","Bat",1.15f),

        D("Rookie Spy","Undercover","Scout",1,550,45,0.90f,18,false,false,"Mat_UndercoverNavy","Mat_Pants","Mat_UndercoverSilver","Pistol",0.96f),
        D("Agent Mina","Undercover","Support",2,620,60,0.90f,22,false,true,"Mat_UndercoverNavy","Mat_UndercoverGray","Mat_UndercoverSilver","Pistol",0.98f),
        D("Inspector Kane","Undercover","Bruiser",3,820,65,0.80f,30,false,false,"Mat_UndercoverGray","Mat_Pants","Mat_UndercoverSilver","Baton",1.05f),
        D("Ghost Badge","Undercover","Assassin",4,700,80,1.00f,20,false,false,"Mat_UndercoverNavy","Mat_UndercoverGray","Mat_AssassinNeon","Knife",1.00f),
        D("Chief Raven","Undercover","Tank",5,1000,75,0.75f,38,false,false,"Mat_UndercoverNavy","Mat_UndercoverSilver","Mat_MafiaGold","Tonfa",1.08f),

        D("Street Dealer","Smuggler","Support",1,580,50,0.85f,20,false,false,"Mat_SmugglerGreen","Mat_Pants","Mat_SmugglerOrange","Briefcase",1.00f),
        D("Dock Runner","Smuggler","Bruiser",2,700,55,0.80f,28,false,false,"Mat_SmugglerOrange","Mat_Pants","Mat_SmugglerGold","Bat",1.00f),
        D("Black Market Doc","Smuggler","Support",3,650,60,0.85f,22,false,false,"Mat_Shirt","Mat_SmugglerGreen","Mat_SmugglerOrange","Syringe",1.02f),
        D("Cargo Queen","Smuggler","Controller",4,780,75,0.88f,26,false,true,"Mat_SmugglerGold","Mat_SmugglerGreen","Mat_SmugglerOrange","Briefcase",1.04f),
        D("Golden Shark","Smuggler","Boss",5,1050,90,0.90f,35,false,false,"Mat_SmugglerGold","Mat_SmugglerGreen","Mat_MafiaGold","Rifle",1.08f),

        D("Alley Blade","Street Assassin","Assassin",1,500,60,1.05f,15,false,false,"Mat_AssassinBlack","Mat_Pants","Mat_AssassinRed","Knife",0.98f),
        D("Neon Fang","Street Assassin","Assassin",2,560,70,1.10f,18,false,false,"Mat_AssassinBlack","Mat_Pants","Mat_AssassinNeon","Claws",1.00f),
        D("Razor Kid","Street Assassin","Skirmisher",3,620,78,1.00f,20,false,false,"Mat_AssassinNeon","Mat_AssassinBlack","Mat_AssassinRed","Knife",1.00f),
        D("Night Panther","Street Assassin","Assassin",4,720,85,1.10f,22,false,false,"Mat_AssassinBlack","Mat_AssassinNeon","Mat_AssassinRed","Claws",1.04f),
        D("King Of Streets","Street Assassin","Carry",5,950,100,1.00f,30,false,false,"Mat_AssassinBlack","Mat_AccentRed","Mat_AssassinNeon","Knife",1.10f),

        D("Rich Guard","Tycoon","Tank",1,750,45,0.70f,35,false,false,"Mat_TycoonWhite","Mat_MafiaBlack","Mat_TycoonGold","Shield",1.05f),
        D("Bankroller","Tycoon","Support",2,680,50,0.75f,28,false,false,"Mat_TycoonWhite","Mat_MafiaBlack","Mat_TycoonSilver","Briefcase",1.00f),
        D("Lady Sterling","Tycoon","Support",3,720,60,0.82f,26,false,true,"Mat_TycoonWhite","Mat_TycoonGold","Mat_TycoonSilver","Cane",1.02f),
        D("Iron Investor","Tycoon","Bruiser",4,900,80,0.78f,40,false,false,"Mat_TycoonSilver","Mat_MafiaBlack","Mat_TycoonGold","Shield",1.08f),
        D("The Chairman","Tycoon","Boss",5,1150,95,0.80f,48,false,false,"Mat_TycoonWhite","Mat_MafiaBlack","Mat_TycoonGold","Cane",1.12f),

        D("Monster Thug","Monster","Bruiser",1,450,35,0.65f,10,true,false,"Mat_MonsterDark","Mat_MonsterSteel","Mat_MonsterRed","Bat",1.05f),
        D("Monster Dealer","Monster","Marksman",2,520,50,0.70f,18,true,false,"Mat_MonsterDark","Mat_MonsterPurple","Mat_MonsterRed","Pistol",1.02f),
        D("Monster Blade","Monster","Assassin",3,600,65,0.90f,22,true,false,"Mat_MonsterPurple","Mat_MonsterDark","Mat_MonsterRed","Knife",1.05f),
        D("Monster Guard","Monster","Tank",4,800,60,0.65f,35,true,false,"Mat_MonsterSteel","Mat_MonsterDark","Mat_MonsterRed","Shield",1.10f),
        D("Monster Enforcer","Monster","Bruiser",5,900,72,0.75f,40,true,false,"Mat_MonsterDark","Mat_MonsterSteel","Mat_MonsterPurple","Baton",1.12f),
        D("Monster Shadow","Monster","Assassin",6,720,85,1.00f,20,true,false,"Mat_MonsterDark","Mat_MonsterPurple","Mat_MonsterRed","Claws",1.06f),
        D("Monster Tank","Monster","Tank",7,1200,70,0.55f,55,true,false,"Mat_MonsterSteel","Mat_MonsterDark","Mat_MonsterRed","Shield",1.20f),
        D("Monster Police","Monster","Controller",8,860,75,0.75f,34,true,false,"Mat_MonsterSteel","Mat_MonsterDark","Mat_MonsterPurple","Rifle",1.10f),
        D("Monster Underboss","Monster","Boss",9,1100,92,0.80f,45,true,false,"Mat_MonsterDark","Mat_MonsterPurple","Mat_MonsterRed","DoublePistol",1.15f),
        D("Final Boss","Monster","Final Boss",10,1600,120,0.75f,60,true,false,"Mat_MonsterSteel","Mat_MonsterDark","Mat_MonsterPurple","Claws",1.28f),
    };

    private static Data D(string name,string faction,string role,int cost,int hp,int ad,float aspd,int armor,bool monster,bool female,string primary,string secondary,string accent,string weapon,float height)
    {
        return new Data { name=name, faction=faction, role=role, cost=cost, hp=hp, ad=ad, aspd=aspd, armor=armor, monster=monster, female=female, primary=primary, secondary=secondary, accent=accent, weapon=weapon, height=height };
    }

    [MenuItem("Tools/Mafia Auto Battler/Generate Everything")]
    public static void GenerateEverything()
    {
        EnsureFolders();
        GenerateMaterials();
        GeneratePrefabs();
        GenerateScene();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Mafia Auto Battler", "Done. Prefabs and CharacterShowcase scene generated.", "OK");
    }

    [MenuItem("Tools/Mafia Auto Battler/Generate Materials Only")]
    public static void GenerateMaterials()
    {
        EnsureFolders();
        Mat("Mat_Skin","#C98258"); Mat("Mat_Shirt","#F2F2E8"); Mat("Mat_Pants","#111111"); Mat("Mat_Leather","#1A1A1A");
        Mat("Mat_Metal","#B8B8B8"); Mat("Mat_Bat","#6B3F1F"); Mat("Mat_Hair","#0B0B0B"); Mat("Mat_AccentRed","#8B0000");
        Mat("Mat_MafiaBlack","#151515"); Mat("Mat_MafiaGold","#C9A227");
        Mat("Mat_UndercoverNavy","#23364A"); Mat("Mat_UndercoverGray","#5A6168"); Mat("Mat_UndercoverSilver","#A8B0B7");
        Mat("Mat_SmugglerGold","#D9A441"); Mat("Mat_SmugglerOrange","#D96C1F"); Mat("Mat_SmugglerGreen","#2F8F4E");
        Mat("Mat_AssassinBlack","#101015"); Mat("Mat_AssassinNeon","#8A2BE2"); Mat("Mat_AssassinRed","#A60F2D");
        Mat("Mat_TycoonGold","#D4AF37"); Mat("Mat_TycoonSilver","#C0C0C0"); Mat("Mat_TycoonWhite","#F5F3EB");
        Mat("Mat_MonsterDark","#2A2A35"); Mat("Mat_MonsterRed","#7F1D1D"); Mat("Mat_MonsterPurple","#5B3A8E"); Mat("Mat_MonsterSteel","#6D7682");
    }

    [MenuItem("Tools/Mafia Auto Battler/Generate Prefabs Only")]
    public static void GeneratePrefabs()
    {
        EnsureFolders();
        foreach (Data data in all)
        {
            GameObject go = Build(data);
            string file = Clean(data.name) + ".prefab";

            string mainFolder = data.monster ? "Assets/Characters/Monsters/" : "Assets/Characters/Heroes/";
            string copyFolder = data.monster ? "Assets/Prefabs/Monsters/" : "Assets/Prefabs/Heroes/";

            PrefabUtility.SaveAsPrefabAsset(go, mainFolder + file);
            PrefabUtility.SaveAsPrefabAsset(go, copyFolder + file);

            Object.DestroyImmediate(go);
        }
    }

    [MenuItem("Tools/Mafia Auto Battler/Create Showcase Scene Only")]
    public static void GenerateScene()
    {
        EnsureFolders();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

        GameObject camGO = new GameObject("Main Camera");
        Camera cam = camGO.AddComponent<Camera>();
        camGO.tag = "MainCamera";
        cam.orthographic = true;
        cam.orthographicSize = 11.5f;
        camGO.transform.position = new Vector3(8f, 11f, -15f);
        camGO.transform.rotation = Quaternion.Euler(38f, -28f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Showcase_Ground";
        ground.transform.position = new Vector3(6f, 0f, 7f);
        ground.transform.localScale = new Vector3(6f, 1f, 6f);
        ApplyMat(ground, "Mat_MonsterDark");

        for (int i = 0; i < all.Length; i++)
        {
            Data data = all[i];
            string path = data.monster ? "Assets/Characters/Monsters/" + Clean(data.name) + ".prefab" : "Assets/Characters/Heroes/" + Clean(data.name) + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                GeneratePrefabs();
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }

            if (prefab == null) continue;

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            int col = i % 5;
            int row = i / 5;
            inst.transform.position = new Vector3(col * 2.6f, 0f, row * 2.6f);
            inst.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            MakeLabel(inst.transform, data.name);
        }

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/CharacterShowcase.unity");
    }

    private static GameObject Build(Data d)
    {
        GameObject root = new GameObject(d.name);
        root.transform.position = Vector3.zero;

        MafiaCharacterInfo info = root.AddComponent<MafiaCharacterInfo>();
        info.characterName = d.name; info.faction = d.faction; info.role = d.role; info.cost = d.cost;
        info.maxHealth = d.hp; info.attackDamage = d.ad; info.attackSpeed = d.aspd; info.armor = d.armor;

        BoxCollider box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.95f * d.height, 0f);
        box.size = new Vector3(0.9f * d.height, 1.9f * d.height, 0.7f * d.height);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        if (d.name == "Mafia Thug") BuildMafiaThugExact(root.transform);
        else BuildGeneric(root.transform, d);

        return root;
    }

    private static void BuildMafiaThugExact(Transform root)
    {
        GameObject model = new GameObject("MafiaThug_Model");
        model.transform.SetParent(root, false);

        Part(PrimitiveType.Capsule,"Body",model.transform,V(0,1.05f,0),V(0,0,0),V(0.55f,0.65f,0.35f),"Mat_Shirt");
        Part(PrimitiveType.Cube,"LeftLeg",model.transform,V(-0.18f,0.45f,0),V(0,0,0),V(0.18f,0.75f,0.22f),"Mat_Pants");
        Part(PrimitiveType.Cube,"RightLeg",model.transform,V(0.18f,0.45f,0),V(0,0,0),V(0.18f,0.75f,0.22f),"Mat_Pants");
        Part(PrimitiveType.Cube,"LeftShoe",model.transform,V(-0.18f,0.08f,0.08f),V(0,0,0),V(0.22f,0.12f,0.35f),"Mat_Leather");
        Part(PrimitiveType.Cube,"RightShoe",model.transform,V(0.18f,0.08f,0.08f),V(0,0,0),V(0.22f,0.12f,0.35f),"Mat_Leather");
        Part(PrimitiveType.Sphere,"Head",model.transform,V(0,1.85f,0),V(0,0,0),V(0.33f,0.36f,0.33f),"Mat_Skin");
        Part(PrimitiveType.Cube,"Hair",model.transform,V(0,2.08f,-0.02f),V(0,0,0),V(0.36f,0.12f,0.32f),"Mat_Hair");
        Part(PrimitiveType.Cube,"FrontHair",model.transform,V(0.05f,2.12f,0.12f),V(15,0,-10),V(0.22f,0.08f,0.16f),"Mat_Hair");
        Part(PrimitiveType.Capsule,"LeftArm",model.transform,V(-0.48f,1.15f,0),V(0,0,20),V(0.14f,0.45f,0.14f),"Mat_Shirt");
        Part(PrimitiveType.Sphere,"LeftFist",model.transform,V(-0.62f,0.75f,0.08f),V(0,0,0),V(0.18f,0.18f,0.18f),"Mat_Leather");
        Part(PrimitiveType.Cube,"MetalKnuckle_L",model.transform,V(-0.62f,0.82f,0.23f),V(0,0,0),V(0.08f,0.05f,0.04f),"Mat_Metal");
        Part(PrimitiveType.Capsule,"RightArm",model.transform,V(0.48f,1.25f,0),V(0,0,-35),V(0.14f,0.5f,0.14f),"Mat_Shirt");
        Part(PrimitiveType.Sphere,"RightHand",model.transform,V(0.68f,1.55f,0.08f),V(0,0,0),V(0.16f,0.16f,0.16f),"Mat_Leather");
        Part(PrimitiveType.Cube,"LeftSuspender",model.transform,V(-0.18f,1.25f,0.23f),V(0,0,-12),V(0.06f,0.75f,0.04f),"Mat_Leather");
        Part(PrimitiveType.Cube,"RightSuspender",model.transform,V(0.18f,1.25f,0.23f),V(0,0,12),V(0.06f,0.75f,0.04f),"Mat_Leather");
        Part(PrimitiveType.Cube,"Belt",model.transform,V(0,0.85f,0.23f),V(0,0,0),V(0.65f,0.08f,0.06f),"Mat_Leather");
        Part(PrimitiveType.Cube,"BeltBuckle",model.transform,V(0,0.86f,0.28f),V(0,0,0),V(0.14f,0.1f,0.03f),"Mat_Metal");
        Part(PrimitiveType.Cylinder,"BaseballBat",model.transform,V(0.35f,1.75f,-0.18f),V(0,0,75),V(0.07f,0.75f,0.07f),"Mat_Bat");
        Part(PrimitiveType.Sphere,"BatEnd",model.transform,V(-0.35f,1.95f,-0.18f),V(0,0,0),V(0.1f,0.1f,0.1f),"Mat_Bat");
    }

    private static void BuildGeneric(Transform root, Data d)
    {
        GameObject model = new GameObject("ModelRoot");
        model.transform.SetParent(root, false);

        float h = d.height;
        float bw = d.female ? 0.46f : 0.55f;
        if (d.monster) bw *= 1.12f;

        Part(PrimitiveType.Capsule,"Body",model.transform,V(0,1.05f*h,0),V(0,0,0),V(bw,0.68f*h,0.36f),d.primary);
        Part(PrimitiveType.Cube,"ChestColor",model.transform,V(0,1.12f*h,0.22f),V(0,0,0),V(bw+0.06f,0.16f,0.04f),d.accent);
        Part(PrimitiveType.Cube,"LeftLeg",model.transform,V(-0.18f,0.45f*h,0),V(0,0,0),V(0.18f,0.75f*h,0.22f),d.secondary);
        Part(PrimitiveType.Cube,"RightLeg",model.transform,V(0.18f,0.45f*h,0),V(0,0,0),V(0.18f,0.75f*h,0.22f),d.secondary);
        Part(PrimitiveType.Cube,"LeftShoe",model.transform,V(-0.18f,0.08f,0.08f),V(0,0,0),V(0.22f,0.12f,0.35f),"Mat_Leather");
        Part(PrimitiveType.Cube,"RightShoe",model.transform,V(0.18f,0.08f,0.08f),V(0,0,0),V(0.22f,0.12f,0.35f),"Mat_Leather");
        Part(PrimitiveType.Sphere,"Head",model.transform,V(0,1.86f*h,0),V(0,0,0),V(0.34f*h,0.37f*h,0.34f*h),d.monster ? "Mat_MonsterSteel" : "Mat_Skin");
        Part(PrimitiveType.Cube,d.female?"HairBack":"Hair",model.transform,V(0,2.08f*h,-0.02f),V(0,0,0),V(0.36f*h,d.female?0.22f:0.12f,0.32f*h),d.monster ? "Mat_MonsterDark" : "Mat_Hair");
        Part(PrimitiveType.Capsule,"LeftArm",model.transform,V(-0.48f,1.15f*h,0),V(0,0,22),V(0.14f,0.45f*h,0.14f),d.primary);
        Part(PrimitiveType.Capsule,"RightArm",model.transform,V(0.48f,1.25f*h,0),V(0,0,-32),V(0.14f,0.50f*h,0.14f),d.primary);
        Part(PrimitiveType.Sphere,"LeftHand",model.transform,V(-0.62f,0.78f*h,0.08f),V(0,0,0),V(0.16f,0.16f,0.16f),"Mat_Leather");
        Part(PrimitiveType.Sphere,"RightHand",model.transform,V(0.68f,1.02f*h,0.08f),V(0,0,0),V(0.16f,0.16f,0.16f),"Mat_Leather");
        Part(PrimitiveType.Cube,"Belt",model.transform,V(0,0.85f*h,0.23f),V(0,0,0),V(0.65f,0.08f,0.06f),"Mat_Leather");
        Part(PrimitiveType.Cube,"BeltBuckle",model.transform,V(0,0.86f*h,0.28f),V(0,0,0),V(0.14f,0.1f,0.03f),"Mat_Metal");

        if (d.role.Contains("Tank") || d.role.Contains("Boss") || d.weapon == "Shield")
        {
            Part(PrimitiveType.Cube,"ShoulderPad_L",model.transform,V(-0.35f,1.42f*h,0),V(0,0,18),V(0.22f,0.12f,0.25f),d.accent);
            Part(PrimitiveType.Cube,"ShoulderPad_R",model.transform,V(0.35f,1.42f*h,0),V(0,0,-18),V(0.22f,0.12f,0.25f),d.accent);
        }

        Weapon(model.transform, d.weapon, d.accent, d.primary, d.secondary);
    }

    private static void Weapon(Transform parent, string type, string accent, string primary, string secondary)
    {
        if (type == "Bat")
        {
            Part(PrimitiveType.Cylinder,"Weapon_Bat",parent,V(0.35f,1.75f,-0.18f),V(0,0,75),V(0.07f,0.72f,0.07f),"Mat_Bat");
        }
        else if (type == "Pistol")
        {
            Part(PrimitiveType.Cube,"Weapon_Pistol",parent,V(0.68f,1.10f,0.16f),V(0,0,-25),V(0.28f,0.10f,0.08f),"Mat_Metal");
        }
        else if (type == "DoublePistol")
        {
            Part(PrimitiveType.Cube,"Weapon_Pistol_L",parent,V(-0.64f,0.95f,0.16f),V(0,0,25),V(0.28f,0.10f,0.08f),"Mat_Metal");
            Part(PrimitiveType.Cube,"Weapon_Pistol_R",parent,V(0.68f,1.10f,0.16f),V(0,0,-25),V(0.28f,0.10f,0.08f),"Mat_Metal");
        }
        else if (type == "Cane")
        {
            Part(PrimitiveType.Cylinder,"Weapon_Cane",parent,V(0.55f,1.20f,0.06f),V(0,0,10),V(0.04f,0.78f,0.04f),"Mat_Metal");
            Part(PrimitiveType.Sphere,"Weapon_CaneTop",parent,V(0.42f,1.92f,0.06f),V(0,0,0),V(0.10f,0.10f,0.10f),accent);
        }
        else if (type == "Knife")
        {
            Part(PrimitiveType.Cube,"Weapon_Blade",parent,V(0.68f,1.15f,0.16f),V(0,0,-48),V(0.08f,0.42f,0.05f),"Mat_Metal");
            Part(PrimitiveType.Cube,"Weapon_Handle",parent,V(0.55f,0.98f,0.16f),V(0,0,-48),V(0.07f,0.16f,0.05f),accent);
        }
        else if (type == "Briefcase")
        {
            Part(PrimitiveType.Cube,"Weapon_Briefcase",parent,V(0.62f,0.90f,0.15f),V(0,0,-8),V(0.34f,0.26f,0.12f),primary);
        }
        else if (type == "Syringe")
        {
            Part(PrimitiveType.Cylinder,"Weapon_Syringe",parent,V(0.65f,1.05f,0.16f),V(90,0,42),V(0.03f,0.25f,0.03f),"Mat_Metal");
        }
        else if (type == "Baton" || type == "Tonfa")
        {
            Part(PrimitiveType.Cylinder,"Weapon_Baton",parent,V(0.62f,1.12f,0.14f),V(0,0,-35),V(0.04f,0.42f,0.04f),secondary);
        }
        else if (type == "Shield")
        {
            Part(PrimitiveType.Cube,"Weapon_Shield",parent,V(0.67f,1.05f,0.14f),V(0,0,-12),V(0.36f,0.48f,0.08f),"Mat_Metal");
            Part(PrimitiveType.Cube,"Weapon_ShieldStripe",parent,V(0.67f,1.05f,0.20f),V(0,0,-12),V(0.09f,0.48f,0.03f),accent);
        }
        else if (type == "Rifle")
        {
            Part(PrimitiveType.Cube,"Weapon_Rifle",parent,V(0.43f,1.50f,-0.12f),V(0,0,70),V(0.10f,0.72f,0.08f),"Mat_Metal");
        }
        else if (type == "Claws")
        {
            Part(PrimitiveType.Cube,"Claw_L",parent,V(-0.70f,0.82f,0.18f),V(0,0,15),V(0.18f,0.04f,0.04f),accent);
            Part(PrimitiveType.Cube,"Claw_R",parent,V(0.70f,0.98f,0.18f),V(0,0,-15),V(0.18f,0.04f,0.04f),accent);
        }
    }

    private static GameObject Part(PrimitiveType type,string name,Transform parent,Vector3 pos,Vector3 rot,Vector3 scale,string matName)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent,false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(rot);
        go.transform.localScale = scale;
        ApplyMat(go, matName);
        Collider col = go.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        return go;
    }

    private static void MakeLabel(Transform parent, string text)
    {
        GameObject label = new GameObject("TextLabel_" + text);
        label.transform.SetParent(parent, false);
        label.transform.localPosition = new Vector3(0f, -0.18f, -0.65f);
        label.transform.localRotation = Quaternion.Euler(60f, 180f, 0f);
        TextMesh tm = label.AddComponent<TextMesh>();
        tm.text = text;
        tm.fontSize = 42;
        tm.characterSize = 0.045f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
    }

    private static void Mat(string name,string hex)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m,path);
        }
        Color color;
        if (ColorUtility.TryParseHtmlString(hex, out color))
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            m.color = color;
            EditorUtility.SetDirty(m);
        }
    }

    private static void ApplyMat(GameObject go,string matName)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r == null) return;
        Material m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + matName + ".mat");
        if (m != null) r.sharedMaterial = m;
    }

    private static void EnsureFolders()
    {
        Folder("Assets/Characters"); Folder("Assets/Characters/Heroes"); Folder("Assets/Characters/Monsters");
        Folder("Assets/Materials"); Folder("Assets/Prefabs"); Folder("Assets/Prefabs/Heroes"); Folder("Assets/Prefabs/Monsters");
        Folder("Assets/Scenes"); Folder("Assets/Scripts"); Folder("Assets/Scripts/Editor");
    }

    private static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\","/");
        string name = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) Folder(parent);
        AssetDatabase.CreateFolder(parent,name);
    }

    private static string Clean(string s)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(c.ToString(),"");
        return s.Replace(" ","").Replace("'","");
    }

    private static Vector3 V(float x,float y,float z) { return new Vector3(x,y,z); }
}
