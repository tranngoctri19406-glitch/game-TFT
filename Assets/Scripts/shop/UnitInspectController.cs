using UnityEngine;
using UnityEngine.EventSystems;

public class UnitInspectController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private UnitInfoTooltipUI tooltipUI;

    [Header("Input")]
    [SerializeField] private int inspectMouseButton = 1;
    [SerializeField] private float maxClickMoveDistance = 10f;

    private Vector2 mouseDownPosition;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }

        if (tooltipUI == null && targetCanvas != null)
        {
            tooltipUI = targetCanvas.GetComponent<UnitInfoTooltipUI>();

            if (tooltipUI == null)
            {
                tooltipUI = targetCanvas.gameObject.AddComponent<UnitInfoTooltipUI>();
            }
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(inspectMouseButton))
        {
            mouseDownPosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(inspectMouseButton))
        {
            Vector2 mouseUpPosition = Input.mousePosition;
            float moveDistance = Vector2.Distance(mouseDownPosition, mouseUpPosition);

            if (moveDistance > maxClickMoveDistance)
            {
                return;
            }

            TryInspectUnit(mouseUpPosition);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (tooltipUI != null)
            {
                tooltipUI.Hide();
            }
        }
    }

    private void TryInspectUnit(Vector2 screenPosition)
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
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

        Ray ray = targetCamera.ScreenPointToRay(screenPosition);

        if (!Physics.Raycast(ray, out RaycastHit hitInfo, 300f))
        {
            if (tooltipUI != null)
            {
                tooltipUI.Hide();
            }

            return;
        }

        UnitChampionIdentity identity = hitInfo.collider.GetComponentInParent<UnitChampionIdentity>();

        if (identity == null)
        {
            if (tooltipUI != null)
            {
                tooltipUI.Hide();
            }

            return;
        }

        if (tooltipUI != null)
        {
            tooltipUI.Show(identity, screenPosition);
        }
    }
}