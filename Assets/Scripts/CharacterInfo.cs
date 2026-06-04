using UnityEngine;

public class CharacterInfo : MonoBehaviour
{
    [Header("Identity")]
    public string characterName;
    public string faction;
    public string role;
    public int cost;

    [Header("Combat Stats")]
    public int maxHealth;
    public int attackDamage;
    public float attackSpeed;
    public int armor;
}
