using UnityEngine;

public class LittleLegendClickMover : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;

    [Header("Click Movement")]
    [SerializeField] private int moveMouseButton = 0; // 0 = chuột trái
    [SerializeField] private float groundY = 0f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float stopDistance = 0.08f;

    [Header("Allowed Area")]
    [SerializeField] private Vector3 areaCenter = new Vector3(0f, 0f, -0.3f);
    [SerializeField] private Vector2 areaSize = new Vector2(9.5f, 6.2f);
    [SerializeField] private bool clampInsideArea = true;

    [Header("Pause When Dragging Unit")]
    [SerializeField] private bool pauseWhenDraggingUnit = true;

    [Header("Visual Rotation")]
    [SerializeField] private float visualYawOffset = 0f;

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;

    private Vector3 targetPosition;
    private bool hasTarget;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        targetPosition = transform.position;
    }

    private void Update()
    {
        if (pauseWhenDraggingUnit && UnitDragEvents.IsAnyUnitBeingDragged)
        {
            return;
        }

        HandleMoveClick();
        MoveToTarget();
    }

    private void HandleMoveClick()
    {
        if (!Input.GetMouseButtonDown(moveMouseButton))
        {
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("[LittleLegendClickMover] Missing camera.");
            return;
        }

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, groundY, 0f));

        if (!groundPlane.Raycast(ray, out float distance))
        {
            return;
        }

        targetPosition = ray.GetPoint(distance);
        targetPosition.y = groundY;

        if (clampInsideArea)
        {
            targetPosition = ClampToArea(targetPosition);
        }

        hasTarget = true;

        Debug.Log($"[LittleLegend] Move target: {targetPosition}");
    }

    private void MoveToTarget()
    {
        if (!hasTarget)
        {
            return;
        }

        Vector3 currentPosition = transform.position;
        Vector3 direction = targetPosition - currentPosition;
        direction.y = 0f;

        if (direction.magnitude <= stopDistance)
        {
            hasTarget = false;
            return;
        }

        transform.position = Vector3.MoveTowards(
            currentPosition,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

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

    private Vector3 ClampToArea(Vector3 position)
    {
        float halfWidth = areaSize.x * 0.5f;
        float halfDepth = areaSize.y * 0.5f;

        float minX = areaCenter.x - halfWidth;
        float maxX = areaCenter.x + halfWidth;

        float minZ = areaCenter.z - halfDepth;
        float maxZ = areaCenter.z + halfDepth;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);

        return position;
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos)
        {
            return;
        }

        float halfWidth = areaSize.x * 0.5f;
        float halfDepth = areaSize.y * 0.5f;

        Vector3 bottomLeft = new Vector3(areaCenter.x - halfWidth, groundY, areaCenter.z - halfDepth);
        Vector3 bottomRight = new Vector3(areaCenter.x + halfWidth, groundY, areaCenter.z - halfDepth);
        Vector3 topRight = new Vector3(areaCenter.x + halfWidth, groundY, areaCenter.z + halfDepth);
        Vector3 topLeft = new Vector3(areaCenter.x - halfWidth, groundY, areaCenter.z + halfDepth);

        Gizmos.color = Color.magenta;

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);

        Gizmos.DrawSphere(targetPosition, 0.15f);
    }
}