using UnityEngine;

public class MafiaCharacterInfo : MonoBehaviour
{
    [Header("Basic Info")]
    public string characterName;
    public string faction;
    public string role;
    public int cost;

    [Header("Stats")]
    public int maxHealth;
    public int attackDamage;
    public float attackSpeed;
    public int armor;
}
