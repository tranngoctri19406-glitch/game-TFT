using UnityEngine;

public class UnitCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnitChampionIdentity identity;
    [SerializeField] private UnitHealth health;
    [SerializeField] private UnitTeam unitTeam;
    [SerializeField] private UnitCombatAnimator combatAnimator;

    [Header("Combat Settings")]
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float moveSpeed = 3.2f;
    [SerializeField] private float rotateSpeed = 12f;
    [SerializeField] private float targetSearchInterval = 0.15f;
    [SerializeField] private bool printDebug = true;

    private UnitCombat currentTarget;
    private float attackTimer;
    private float searchTimer;
    private bool deathAnimationPlayed;

    public BattleTeamType Team
    {
        get
        {
            RefreshReferences();
            return unitTeam != null ? unitTeam.Team : BattleTeamType.Player;
        }
    }

    public bool IsAlive
    {
        get
        {
            RefreshReferences();
            return health != null && !health.IsDead;
        }
    }

    public float AttackRange => attackRange;
    public float MoveSpeed => moveSpeed;

    private void Awake()
    {
        RefreshReferences();
    }

    private void OnEnable()
    {
        RefreshReferences();
        ResetCombatState();
    }

    private void Update()
    {
        RefreshReferences();

        if (!CombatManager.IsCombatRunning)
        {
            return;
        }

        if (health == null)
        {
            if (printDebug)
                Debug.LogWarning("[UnitCombat] " + name + " thiếu UnitHealth.");

            return;
        }

        if (unitTeam == null)
        {
            if (printDebug)
                Debug.LogWarning("[UnitCombat] " + name + " thiếu UnitTeam.");

            return;
        }

        if (!IsAlive)
        {
            PlayDeathOnce();
            return;
        }

        if (!IsAllowedToFight())
        {
            return;
        }

        attackTimer -= Time.deltaTime;
        searchTimer -= Time.deltaTime;

        ValidateCurrentTarget();

        if (currentTarget == null && searchTimer <= 0f)
        {
            searchTimer = targetSearchInterval;
            currentTarget = FindNearestEnemy();
        }

        if (currentTarget == null)
        {
            if (combatAnimator != null)
            {
                combatAnimator.PlayIdle();
            }

            return;
        }

        MoveAndAttackTarget();
    }

    public void ResetCombatState()
    {
        RefreshReferences();

        currentTarget = null;
        attackTimer = 0f;
        searchTimer = 0f;
        deathAnimationPlayed = false;

        if (combatAnimator != null)
        {
            combatAnimator.ResetPose();
            combatAnimator.PlayIdle();
        }
    }

    private void RefreshReferences()
    {
        if (identity == null)
        {
            identity = GetComponent<UnitChampionIdentity>();
        }

        if (health == null)
        {
            health = GetComponent<UnitHealth>();
        }

        if (unitTeam == null)
        {
            unitTeam = GetComponent<UnitTeam>();
        }

        if (combatAnimator == null)
        {
            combatAnimator = GetComponent<UnitCombatAnimator>();

            if (combatAnimator == null)
            {
                combatAnimator = GetComponentInChildren<UnitCombatAnimator>();
            }
        }
    }

    private void ValidateCurrentTarget()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (!currentTarget.IsAlive)
        {
            currentTarget = null;
            return;
        }

        if (currentTarget.Team == Team)
        {
            currentTarget = null;
            return;
        }

        if (!currentTarget.IsAllowedToFight())
        {
            currentTarget = null;
        }
    }

    private bool IsAllowedToFight()
    {
        GridOccupant occupant = GetComponent<GridOccupant>();

        if (occupant == null || occupant.CurrentGrid == null)
        {
            return true;
        }

        string gridName = occupant.CurrentGrid.name.ToLower();

        if (gridName.Contains("bench"))
        {
            return false;
        }

        if (gridName.Contains("sell"))
        {
            return false;
        }

        return true;
    }

    private UnitCombat FindNearestEnemy()
    {
        UnitCombat[] allUnits = FindObjectsOfType<UnitCombat>();

        UnitCombat nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (UnitCombat unit in allUnits)
        {
            if (unit == null)
            {
                continue;
            }

            if (unit == this)
            {
                continue;
            }

            if (!unit.IsAlive)
            {
                continue;
            }

            if (unit.Team == Team)
            {
                continue;
            }

            if (!unit.IsAllowedToFight())
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, unit.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = unit;
            }
        }

        if (nearestEnemy != null && printDebug)
        {
            Debug.Log("[UnitCombat] " + name + " chọn target: " + nearestEnemy.name);
        }

        return nearestEnemy;
    }

    private void MoveAndAttackTarget()
    {
        if (currentTarget == null)
        {
            return;
        }

        Vector3 targetPosition = currentTarget.transform.position;
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );
        }

        if (distance > attackRange)
        {
            Vector3 nextPosition = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            nextPosition.y = transform.position.y;
            transform.position = nextPosition;

            if (combatAnimator != null)
            {
                combatAnimator.PlayMove();
            }

            return;
        }

        if (combatAnimator != null)
        {
            combatAnimator.PlayIdle();
        }

        TryAttack();
    }

    private void TryAttack()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (attackTimer > 0f)
        {
            return;
        }

        UnitHealth targetHealth = currentTarget.GetComponent<UnitHealth>();

        if (targetHealth == null || targetHealth.IsDead)
        {
            currentTarget = null;
            return;
        }

        float attackSpeed = identity != null ? identity.AttackSpeed : 1f;
        attackSpeed = Mathf.Max(0.1f, attackSpeed);

        attackTimer = 1f / attackSpeed;

        int rawDamage = identity != null ? identity.AttackDamage : 10;
        int targetArmor = GetTargetArmor(currentTarget);
        int finalDamage = CalculatePhysicalDamage(rawDamage, targetArmor);

        if (combatAnimator != null)
        {
            combatAnimator.PlayAttack(currentTarget.transform, attackRange);
        }

        targetHealth.TakeDamage(finalDamage);

        PlayTargetHitAnimation(currentTarget);

        if (targetHealth.IsDead)
        {
            PlayTargetDeathAnimation(currentTarget);
            currentTarget = null;
        }

        if (printDebug)
        {
            Debug.Log("[Combat] " + name + " đánh gây " + finalDamage + " damage.");
        }
    }

    private void PlayTargetHitAnimation(UnitCombat target)
    {
        if (target == null)
        {
            return;
        }

        UnitCombatAnimator targetAnimator = target.GetComponent<UnitCombatAnimator>();

        if (targetAnimator == null)
        {
            targetAnimator = target.GetComponentInChildren<UnitCombatAnimator>();
        }

        if (targetAnimator != null)
        {
            targetAnimator.PlayHit();
        }
    }

    private void PlayTargetDeathAnimation(UnitCombat target)
    {
        if (target == null)
        {
            return;
        }

        UnitCombatAnimator targetAnimator = target.GetComponent<UnitCombatAnimator>();

        if (targetAnimator == null)
        {
            targetAnimator = target.GetComponentInChildren<UnitCombatAnimator>();
        }

        if (targetAnimator != null)
        {
            targetAnimator.PlayDeath();
        }
    }

    private void PlayDeathOnce()
    {
        if (deathAnimationPlayed)
        {
            return;
        }

        deathAnimationPlayed = true;

        if (combatAnimator != null)
        {
            combatAnimator.PlayDeath();
        }
    }

    private int GetTargetArmor(UnitCombat target)
    {
        if (target == null)
        {
            return 0;
        }

        UnitChampionIdentity targetIdentity = target.GetComponent<UnitChampionIdentity>();

        if (targetIdentity == null)
        {
            return 0;
        }

        return targetIdentity.Armor;
    }

    private int CalculatePhysicalDamage(int rawDamage, int armor)
    {
        armor = Mathf.Max(0, armor);

        float multiplier = 100f / (100f + armor);
        int damage = Mathf.RoundToInt(rawDamage * multiplier);

        return Mathf.Max(1, damage);
    }
}