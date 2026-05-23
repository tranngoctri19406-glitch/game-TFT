using UnityEngine;

[ExecuteAlways]
public class ResultPanelAutoLayout : MonoBehaviour
{
    [Header("Panel Size")]
    [SerializeField] private float width = 520f;
    [SerializeField] private float height = 280f;

    [Header("Panel Position")]
    [SerializeField] private Vector2 anchoredPosition = new Vector2(0f, 80f);

    [Header("Apply")]
    [SerializeField] private bool applyNow;

    private void OnValidate()
    {
        if (applyNow)
        {
            applyNow = false;
            ApplyLayout();
        }
    }

    private void Reset()
    {
        ApplyLayout();
    }

    public void ApplyLayout()
    {
        RectTransform rect = GetComponent<RectTransform>();

        if (rect == null)
        {
            return;
        }

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(width, height);
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
    }
}