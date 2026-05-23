using System;
using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private UnitChampionIdentity identity;
    [SerializeField] private int currentHealth;

    private bool hasDied;

    public event Action<UnitHealth> Died;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => identity != null ? identity.MaxHealth : 1;
    public bool IsDead => hasDied || currentHealth <= 0;

    private void Awake()
    {
        if (identity == null)
        {
            identity = GetComponent<UnitChampionIdentity>();
        }
    }

    private void Start()
    {
        RefreshFromIdentity(true);
    }

    public void RefreshFromIdentity(bool healToFull)
    {
        if (identity == null)
        {
            identity = GetComponent<UnitChampionIdentity>();
        }

        hasDied = false;
        SetUnitVisible(true);

        if (healToFull || currentHealth <= 0)
        {
            currentHealth = MaxHealth;
        }
        else
        {
            currentHealth = Mathf.Clamp(currentHealth, 1, MaxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
        {
            return;
        }

        int healthBeforeDamage = currentHealth;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        int actualDamage = healthBeforeDamage - currentHealth;
        RegisterDamageIfEnemy(actualDamage);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, MaxHealth);
    }

    private void RegisterDamageIfEnemy(int actualDamage)
    {
        if (actualDamage <= 0)
        {
            return;
        }

        UnitTeam team = GetComponent<UnitTeam>();

        if (team != null && team.Team == BattleTeamType.Enemy)
        {
            DamageStatsManager.AddDamageToEnemy(actualDamage);
        }
    }

    private void Die()
    {
        if (hasDied)
        {
            return;
        }

        hasDied = true;
        currentHealth = 0;

        GridOccupant occupant = GetComponent<GridOccupant>();

        if (occupant != null && occupant.CurrentGrid != null)
        {
            occupant.CurrentGrid.ClearOccupant(occupant);
        }

        SetUnitVisible(false);

        Debug.Log($"[UnitHealth] {gameObject.name} died.");

        Died?.Invoke(this);
    }

    private void SetUnitVisible(bool visible)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer unitRenderer in renderers)
        {
            unitRenderer.enabled = visible;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>(true);

        foreach (Collider unitCollider in colliders)
        {
            unitCollider.enabled = visible;
        }

        Canvas[] canvases = GetComponentsInChildren<Canvas>(true);

        foreach (Canvas canvas in canvases)
        {
            canvas.enabled = visible;
        }
    }
}