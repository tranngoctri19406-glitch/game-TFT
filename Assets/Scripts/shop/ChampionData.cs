using UnityEngine;

[CreateAssetMenu(fileName = "New Champion Data", menuName = "TFT/Champion Data")]
public class ChampionData : ScriptableObject
{
    [Header("Basic Info")]
    public string championName = "Mafia Thug";
    public int cost = 1;

    [Header("Traits")]
    public TraitType trait1 = TraitType.Mafia;
    public TraitType trait2 = TraitType.StreetAssassin;

    [Header("Visual")]
    public Sprite portrait;
    public Color traitColor = Color.white;

    [Header("Base Stats")]
    public int maxHealth = 600;
    public int attackDamage = 55;
    public int armor = 25;
    public int magicResist = 25;
    public float attackSpeed = 0.75f;
    public float attackRange = 1.5f;

    [Header("Mana")]
    public int startingMana = 0;
    public int maxMana = 100;

    [Header("Skill")]
    public string skillName = "Street Punch";
    [TextArea(2, 5)]
    public string skillDescription = "Gây sát thương vật lý lên mục tiêu hiện tại.";

    [Header("Prefab")]
    public GameObject unitPrefab;
}