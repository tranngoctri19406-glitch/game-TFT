using System.Collections;
using UnityEngine;

public class UnitCombatAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private Transform weaponRoot;

    [Header("Idle")]
    [SerializeField] private float idleBobAmount = 0.035f;
    [SerializeField] private float idleBobSpeed = 2.2f;

    [Header("Move")]
    [SerializeField] private float moveBobAmount = 0.07f;
    [SerializeField] private float moveBobSpeed = 9f;
    [SerializeField] private float moveTiltAmount = 5f;

    [Header("Attack")]
    [SerializeField] private float attackDuration = 0.22f;
    [SerializeField] private float meleeLungeDistance = 0.28f;
    [SerializeField] private float rangedRecoilDistance = 0.18f;
    [SerializeField] private float rangedAttackThreshold = 2.5f;
    [SerializeField] private float weaponSwingAngle = 55f;

    [Header("Hit")]
    [SerializeField] private float hitDuration = 0.12f;
    [SerializeField] private float hitShakeAmount = 0.08f;

    [Header("Death")]
    [SerializeField] private float deathDuration = 0.35f;
    [SerializeField] private float deathFallAngle = 82f;

    private Vector3 visualBaseLocalPosition;
    private Quaternion visualBaseLocalRotation;
    private Vector3 visualBaseLocalScale;

    private Vector3 weaponBaseLocalPosition;
    private Quaternion weaponBaseLocalRotation;
    private Vector3 weaponBaseLocalScale;

    private Coroutine attackRoutine;
    private Coroutine hitRoutine;
    private Coroutine deathRoutine;

    private bool isDead;
    private float lastMoveRequestTime;
    private const float MoveRequestKeepTime = 0.18f;

    private void Awake()
    {
        AutoFindReferences();
        CacheBasePose();
    }

    private void OnEnable()
    {
        isDead = false;
        AutoFindReferences();
        CacheBasePose();
        ResetPose();
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (attackRoutine != null || hitRoutine != null)
        {
            return;
        }

        bool isMoving = Time.time - lastMoveRequestTime <= MoveRequestKeepTime;

        if (isMoving)
        {
            ApplyMoveAnimation();
        }
        else
        {
            ApplyIdleAnimation();
        }
    }

    private void AutoFindReferences()
    {
        if (visualRoot == null)
        {
            Transform modelRoot = transform.Find("ModelRoot");

            if (modelRoot != null)
            {
                visualRoot = modelRoot;
            }
            else if (transform.childCount > 0)
            {
                visualRoot = transform.GetChild(0);
            }
            else
            {
                visualRoot = transform;
            }
        }

        if (weaponRoot == null)
        {
            weaponRoot = FindChildContainsName(transform, "Weapon");

            if (weaponRoot == null)
            {
                weaponRoot = FindChildContainsName(transform, "Bat");
            }

            if (weaponRoot == null)
            {
                weaponRoot = FindChildContainsName(transform, "Gun");
            }

            if (weaponRoot == null)
            {
                weaponRoot = FindChildContainsName(transform, "Blade");
            }

            if (weaponRoot == null)
            {
                weaponRoot = FindChildContainsName(transform, "Knife");
            }

            if (weaponRoot == null)
            {
                weaponRoot = FindChildContainsName(transform, "RightArm");
            }
        }
    }

    private Transform FindChildContainsName(Transform root, string keyword)
    {
        string lowerKeyword = keyword.ToLower();

        Transform[] children = root.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child == root)
            {
                continue;
            }

            if (child.name.ToLower().Contains(lowerKeyword))
            {
                return child;
            }
        }

        return null;
    }

    private void CacheBasePose()
    {
        if (visualRoot != null)
        {
            visualBaseLocalPosition = visualRoot.localPosition;
            visualBaseLocalRotation = visualRoot.localRotation;
            visualBaseLocalScale = visualRoot.localScale;
        }

        if (weaponRoot != null)
        {
            weaponBaseLocalPosition = weaponRoot.localPosition;
            weaponBaseLocalRotation = weaponRoot.localRotation;
            weaponBaseLocalScale = weaponRoot.localScale;
        }
    }

    public void ResetPose()
    {
        if (visualRoot != null)
        {
            visualRoot.localPosition = visualBaseLocalPosition;
            visualRoot.localRotation = visualBaseLocalRotation;
            visualRoot.localScale = visualBaseLocalScale;
        }

        if (weaponRoot != null)
        {
            weaponRoot.localPosition = weaponBaseLocalPosition;
            weaponRoot.localRotation = weaponBaseLocalRotation;
            weaponRoot.localScale = weaponBaseLocalScale;
        }
    }

    public void PlayIdle()
    {
        lastMoveRequestTime = -999f;
    }

    public void PlayMove()
    {
        if (isDead)
        {
            return;
        }

        lastMoveRequestTime = Time.time;
    }

    public void PlayAttack(Transform target, float attackRange)
    {
        if (isDead)
        {
            return;
        }

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        bool isRanged = attackRange >= rangedAttackThreshold;
        attackRoutine = StartCoroutine(AttackRoutine(isRanged));
    }

    public void PlayHit()
    {
        if (isDead)
        {
            return;
        }

        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
        }

        hitRoutine = StartCoroutine(HitRoutine());
    }

    public void PlayDeath()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
            hitRoutine = null;
        }

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
        }

        deathRoutine = StartCoroutine(DeathRoutine());
    }

    private void ApplyIdleAnimation()
    {
        if (visualRoot == null)
        {
            return;
        }

        float bob = Mathf.Sin(Time.time * idleBobSpeed) * idleBobAmount;

        visualRoot.localPosition = visualBaseLocalPosition + new Vector3(0f, bob, 0f);
        visualRoot.localRotation = visualBaseLocalRotation;
        visualRoot.localScale = visualBaseLocalScale;
    }

    private void ApplyMoveAnimation()
    {
        if (visualRoot == null)
        {
            return;
        }

        float bob = Mathf.Abs(Mathf.Sin(Time.time * moveBobSpeed)) * moveBobAmount;
        float tilt = Mathf.Sin(Time.time * moveBobSpeed) * moveTiltAmount;

        visualRoot.localPosition = visualBaseLocalPosition + new Vector3(0f, bob, 0f);
        visualRoot.localRotation = visualBaseLocalRotation * Quaternion.Euler(tilt, 0f, -tilt * 0.5f);
        visualRoot.localScale = visualBaseLocalScale;
    }

    private IEnumerator AttackRoutine(bool isRanged)
    {
        if (visualRoot == null)
        {
            attackRoutine = null;
            yield break;
        }

        float elapsed = 0f;

        Vector3 startPos = visualBaseLocalPosition;
        Quaternion startRot = visualBaseLocalRotation;

        Vector3 attackOffset;

        if (isRanged)
        {
            attackOffset = new Vector3(0f, 0f, -rangedRecoilDistance);
        }
        else
        {
            attackOffset = new Vector3(0f, 0f, meleeLungeDistance);
        }

        Quaternion attackRot;

        if (isRanged)
        {
            attackRot = visualBaseLocalRotation * Quaternion.Euler(-5f, 0f, 0f);
        }
        else
        {
            attackRot = visualBaseLocalRotation * Quaternion.Euler(10f, 0f, 0f);
        }

        Quaternion weaponAttackRot = weaponBaseLocalRotation * Quaternion.Euler(weaponSwingAngle, 0f, 0f);

        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / attackDuration);
            float curve;

            if (t < 0.5f)
            {
                curve = t / 0.5f;
            }
            else
            {
                curve = 1f - ((t - 0.5f) / 0.5f);
            }

            curve = Mathf.SmoothStep(0f, 1f, curve);

            visualRoot.localPosition = Vector3.Lerp(startPos, startPos + attackOffset, curve);
            visualRoot.localRotation = Quaternion.Slerp(startRot, attackRot, curve);

            if (weaponRoot != null)
            {
                weaponRoot.localRotation = Quaternion.Slerp(
                    weaponBaseLocalRotation,
                    weaponAttackRot,
                    curve
                );
            }

            yield return null;
        }

        ResetPose();
        attackRoutine = null;
    }

    private IEnumerator HitRoutine()
    {
        if (visualRoot == null)
        {
            hitRoutine = null;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < hitDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / hitDuration);
            float shakeX = Mathf.Sin(t * Mathf.PI * 8f) * hitShakeAmount;
            float shakeZ = Mathf.Cos(t * Mathf.PI * 6f) * hitShakeAmount;

            visualRoot.localPosition = visualBaseLocalPosition + new Vector3(shakeX, 0f, shakeZ);
            visualRoot.localScale = visualBaseLocalScale * (1f + Mathf.Sin(t * Mathf.PI) * 0.06f);

            yield return null;
        }

        ResetPose();
        hitRoutine = null;
    }

    private IEnumerator DeathRoutine()
    {
        if (visualRoot == null)
        {
            yield break;
        }

        float elapsed = 0f;

        Vector3 startPos = visualRoot.localPosition;
        Quaternion startRot = visualRoot.localRotation;

        Vector3 endPos = visualBaseLocalPosition + new Vector3(0f, -0.25f, 0f);
        Quaternion endRot = visualBaseLocalRotation * Quaternion.Euler(0f, 0f, deathFallAngle);

        Vector3 endScale = new Vector3(
            visualBaseLocalScale.x,
            visualBaseLocalScale.y * 0.65f,
            visualBaseLocalScale.z
        );

        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / deathDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            visualRoot.localPosition = Vector3.Lerp(startPos, endPos, t);
            visualRoot.localRotation = Quaternion.Slerp(startRot, endRot, t);
            visualRoot.localScale = Vector3.Lerp(visualBaseLocalScale, endScale, t);

            yield return null;
        }

        visualRoot.localPosition = endPos;
        visualRoot.localRotation = endRot;
        visualRoot.localScale = endScale;
    }
}