using UnityEngine;

public class UnitCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnitChampionIdentity identity;
    [SerializeField] private UnitHealth health;
    [SerializeField] private UnitTeam unitTeam;

    [Header("Combat Settings")]
    [SerializeField] private float attackRange = 1.25f;
    [SerializeField] private float moveSpeed = 2.4f;
    [SerializeField] private float rotateSpeed = 12f;
    [SerializeField] private float targetSearchInterval = 0.2f;
    [SerializeField] private bool printDebug = true;

    private UnitCombat currentTarget;
    private float attackTimer;
    private float searchTimer;

    public BattleTeamType Team =>
        unitTeam != null ? unitTeam.Team : BattleTeamType.Player;

    public bool IsAlive =>
        health != null && !health.IsDead;

    private void Awake()
    {
        RefreshReferences();
    }

    private void OnEnable()
    {
        RefreshReferences();
    }

    private void RefreshReferences()
    {
        if (identity == null)
            identity = GetComponent<UnitChampionIdentity>();

        if (health == null)
            health = GetComponent<UnitHealth>();

        if (unitTeam == null)
            unitTeam = GetComponent<UnitTeam>();
    }

    private void Update()
    {
        RefreshReferences();

        if (!CombatManager.IsCombatRunning)
            return;

        if (!IsAlive)
            return;

        if (!IsAllowedToFight())
            return;

        attackTimer -= Time.deltaTime;
        searchTimer -= Time.deltaTime;

        if (currentTarget == null ||
            !currentTarget.IsAlive ||
            currentTarget.Team == Team)
        {
            currentTarget = null;
        }

        if (currentTarget == null && searchTimer <= 0f)
        {
            searchTimer = targetSearchInterval;
            currentTarget = FindNearestEnemy();

            if (currentTarget == null && printDebug)
            {
                Debug.LogWarning(
                    $"[UnitCombat] {name} không tìm thấy target. Team = {Team}"
                );
            }
        }

        if (currentTarget == null)
            return;

        FightTarget();
    }

    public void ResetCombatState()
    {
        currentTarget = null;
        attackTimer = 0f;
        searchTimer = 0f;

        RefreshReferences();
    }

    private bool IsAllowedToFight()
    {
        GridOccupant occupant = GetComponent<GridOccupant>();

        if (occupant == null || occupant.CurrentGrid == null)
            return true;

        string gridName =
            occupant.CurrentGrid.name.ToLower();

        if (gridName.Contains("bench"))
            return false;

        if (gridName.Contains("sell"))
            return false;

        return true;
    }

    private UnitCombat FindNearestEnemy()
    {
        UnitCombat[] allUnits =
            FindObjectsOfType<UnitCombat>();

        UnitCombat nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (UnitCombat unit in allUnits)
        {
            if (unit == null)
                continue;

            if (unit == this)
                continue;

            if (!unit.IsAlive)
                continue;

            if (unit.Team == Team)
                continue;

            if (!unit.IsAllowedToFight())
                continue;

            float distance =
                Vector3.Distance(
                    transform.position,
                    unit.transform.position
                );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = unit;
            }
        }

        return nearestEnemy;
    }

    private void FightTarget()
    {
        if (currentTarget == null)
            return;

        Vector3 direction =
            currentTarget.transform.position -
            transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up
                );

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotateSpeed * Time.deltaTime
                );
        }

        if (distance > attackRange)
        {
            transform.position +=
                direction.normalized *
                moveSpeed *
                Time.deltaTime;

            return;
        }

        TryAttack();
    }

    private void TryAttack()
    {
        if (attackTimer > 0f)
            return;

        float attackSpeed =
            identity != null
            ? identity.AttackSpeed
            : 0.75f;

        attackSpeed =
            Mathf.Max(0.1f, attackSpeed);

        attackTimer = 1f / attackSpeed;

        UnitHealth targetHealth =
            currentTarget.GetComponent<UnitHealth>();

        if (targetHealth == null)
            return;

        if (targetHealth.IsDead)
            return;

        int rawDamage =
            identity != null
            ? identity.AttackDamage
            : 10;

        int targetArmor =
            GetTargetArmor(currentTarget);

        int finalDamage =
            CalculatePhysicalDamage(
                rawDamage,
                targetArmor
            );

        targetHealth.TakeDamage(finalDamage);

        Debug.Log(
            $"[Combat] {name} đánh {currentTarget.name} gây {finalDamage} damage."
        );
    }

    private int GetTargetArmor(UnitCombat target)
    {
        if (target == null)
            return 0;

        if (target.identity == null)
            return 0;

        return target.identity.Armor;
    }

    private int CalculatePhysicalDamage(
        int rawDamage,
        int armor
    )
    {
        armor = Mathf.Max(0, armor);

        float multiplier =
            100f / (100f + armor);

        int damage =
            Mathf.RoundToInt(
                rawDamage * multiplier
            );

        return Mathf.Max(1, damage);
    }
}