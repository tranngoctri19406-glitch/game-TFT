using UnityEngine;

public class LittleLegendPatrol : MonoBehaviour
{
    [Header("Patrol Area")]
    [SerializeField] private Vector3 patrolCenter = new Vector3(0f, 0f, -0.3f);
    [SerializeField] private Vector2 patrolSize = new Vector2(8.5f, 5.5f);
    [SerializeField] private float fixedY = 0f;
    [SerializeField] private bool snapToFirstPointOnStart = true;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.8f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private float stopDistance = 0.08f;
    [SerializeField] private float waitAtCorner = 0.25f;
    [SerializeField] private bool moveClockwise = true;

    [Header("Pause")]
    [SerializeField] private bool pauseWhenDraggingUnit = true;

    [Header("Visual Rotation")]
    [SerializeField] private float visualYawOffset = 0f;

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;

    private Vector3[] patrolPoints;
    private int targetIndex;
    private float waitTimer;
    private bool isPaused;

    private void OnEnable()
    {
        UnitDragEvents.DragStarted += HandleUnitDragStarted;
        UnitDragEvents.DragEnded += HandleUnitDragEnded;
    }

    private void OnDisable()
    {
        UnitDragEvents.DragStarted -= HandleUnitDragStarted;
        UnitDragEvents.DragEnded -= HandleUnitDragEnded;
    }

    private void Start()
    {
        BuildPatrolPoints();

        if (snapToFirstPointOnStart && patrolPoints.Length > 0)
        {
            transform.position = patrolPoints[0];
            targetIndex = 1 % patrolPoints.Length;
        }
    }

    private void Update()
    {
        if (isPaused)
        {
            return;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            BuildPatrolPoints();
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        MoveToTargetPoint();
    }

    private void BuildPatrolPoints()
    {
        float halfWidth = patrolSize.x * 0.5f;
        float halfDepth = patrolSize.y * 0.5f;

        Vector3 bottomLeft = new Vector3(
            patrolCenter.x - halfWidth,
            fixedY,
            patrolCenter.z - halfDepth
        );

        Vector3 bottomRight = new Vector3(
            patrolCenter.x + halfWidth,
            fixedY,
            patrolCenter.z - halfDepth
        );

        Vector3 topRight = new Vector3(
            patrolCenter.x + halfWidth,
            fixedY,
            patrolCenter.z + halfDepth
        );

        Vector3 topLeft = new Vector3(
            patrolCenter.x - halfWidth,
            fixedY,
            patrolCenter.z + halfDepth
        );

        if (moveClockwise)
        {
            patrolPoints = new Vector3[]
            {
                bottomLeft,
                topLeft,
                topRight,
                bottomRight
            };
        }
        else
        {
            patrolPoints = new Vector3[]
            {
                bottomLeft,
                bottomRight,
                topRight,
                topLeft
            };
        }

        targetIndex = Mathf.Clamp(targetIndex, 0, patrolPoints.Length - 1);
    }

    private void MoveToTargetPoint()
    {
        Vector3 targetPosition = patrolPoints[targetIndex];

        Vector3 currentPosition = transform.position;
        Vector3 direction = targetPosition - currentPosition;
        direction.y = 0f;

        if (direction.magnitude <= stopDistance)
        {
            targetIndex = (targetIndex + 1) % patrolPoints.Length;
            waitTimer = waitAtCorner;
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(
            currentPosition,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        transform.position = nextPosition;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            Quaternion finalRotation = lookRotation * Quaternion.Euler(0f, visualYawOffset, 0f);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                finalRotation,
                turnSpeed * Time.deltaTime
            );
        }
    }

    private void HandleUnitDragStarted(GridDraggableUnit unit)
    {
        if (!pauseWhenDraggingUnit)
        {
            return;
        }

        isPaused = true;
    }

    private void HandleUnitDragEnded(GridDraggableUnit unit)
    {
        if (!pauseWhenDraggingUnit)
        {
            return;
        }

        isPaused = UnitDragEvents.IsAnyUnitBeingDragged;
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos)
        {
            return;
        }

        float halfWidth = patrolSize.x * 0.5f;
        float halfDepth = patrolSize.y * 0.5f;

        Vector3 bottomLeft = new Vector3(patrolCenter.x - halfWidth, fixedY, patrolCenter.z - halfDepth);
        Vector3 bottomRight = new Vector3(patrolCenter.x + halfWidth, fixedY, patrolCenter.z - halfDepth);
        Vector3 topRight = new Vector3(patrolCenter.x + halfWidth, fixedY, patrolCenter.z + halfDepth);
        Vector3 topLeft = new Vector3(patrolCenter.x - halfWidth, fixedY, patrolCenter.z + halfDepth);

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);

        Gizmos.DrawSphere(bottomLeft, 0.12f);
        Gizmos.DrawSphere(bottomRight, 0.12f);
        Gizmos.DrawSphere(topRight, 0.12f);
        Gizmos.DrawSphere(topLeft, 0.12f);
    }
}