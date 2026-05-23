using UnityEngine;

public class UnitPortraitVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnitChampionIdentity championIdentity;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Camera targetCamera;

    [Header("Visual Settings")]
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 1.05f, 0f);
    [SerializeField] private Vector3 localScale = new Vector3(0.75f, 1.1f, 1f);
    [SerializeField] private float yawOffset = 180f;

    [Header("Billboard")]
    [SerializeField] private bool faceCameraOnYOnly = true;

    private Transform parentTransform;

    private void Awake()
    {
        parentTransform = transform.parent;

        if (championIdentity == null)
        {
            championIdentity = GetComponentInParent<UnitChampionIdentity>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Start()
    {
        RefreshVisual();
    }

    private void LateUpdate()
    {
        if (parentTransform == null)
        {
            return;
        }

        transform.position = parentTransform.position + localOffset;
        transform.localScale = localScale;

        if (!faceCameraOnYOnly)
        {
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            return;
        }

        Vector3 directionToCamera = targetCamera.transform.position - transform.position;
        directionToCamera.y = 0f;

        if (directionToCamera.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion lookRotation = Quaternion.LookRotation(directionToCamera.normalized, Vector3.up);
        transform.rotation = lookRotation * Quaternion.Euler(0f, yawOffset, 0f);
    }

    public void RefreshVisual()
    {
        if (championIdentity == null)
        {
            championIdentity = GetComponentInParent<UnitChampionIdentity>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (championIdentity == null || championIdentity.ChampionData == null || spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.sprite = championIdentity.ChampionData.portrait;
        spriteRenderer.sortingOrder = 10;
    }
}