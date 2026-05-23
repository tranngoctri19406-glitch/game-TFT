using TMPro;
using UnityEngine;

[ExecuteAlways]
public class SellZoneVisual : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Color zoneColor = new Color(0.85f, 0.05f, 0.05f, 0.85f);
    [SerializeField] private Vector3 zoneScale = new Vector3(1.1f, 0.05f, 1.1f);

    [Header("Label")]
    [SerializeField] private string label = "BÁN TƯỚNG";
    [SerializeField] private Color labelColor = Color.yellow;
    [SerializeField] private float fontSize = 2.2f;

    private const string ZoneName = "SellZoneVisual";
    private const string LabelName = "SellZoneLabel";

    private void OnEnable()
    {
        ApplyVisual();
    }

    private void OnValidate()
    {
        ApplyVisual();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            ApplyVisual();
        }
#endif
    }

    private void ApplyVisual()
    {
        CreateZone();
        CreateLabel();
    }

    private void CreateZone()
    {
        Transform existing = transform.Find(ZoneName);
        GameObject zoneObject;

        if (existing != null)
        {
            zoneObject = existing.gameObject;
        }
        else
        {
            zoneObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zoneObject.name = ZoneName;
            zoneObject.transform.SetParent(transform, false);
        }

        zoneObject.transform.localPosition = new Vector3(0f, 0.03f, 0f);
        zoneObject.transform.localRotation = Quaternion.identity;
        zoneObject.transform.localScale = zoneScale;

        Collider zoneCollider = zoneObject.GetComponent<Collider>();
        if (zoneCollider != null)
        {
            DestroyImmediate(zoneCollider);
        }

        Renderer zoneRenderer = zoneObject.GetComponent<Renderer>();
        if (zoneRenderer != null)
        {
            Material material = zoneRenderer.sharedMaterial;

            if (material == null || material.name == "Default-Material")
            {
                material = new Material(Shader.Find("Standard"));
                zoneRenderer.sharedMaterial = material;
            }

            material.color = zoneColor;
        }
    }

    private void CreateLabel()
    {
        Transform existing = transform.Find(LabelName);
        GameObject labelObject;
        TextMeshPro labelText;

        if (existing != null)
        {
            labelObject = existing.gameObject;
            labelText = labelObject.GetComponent<TextMeshPro>();
        }
        else
        {
            labelObject = new GameObject(LabelName);
            labelObject.transform.SetParent(transform, false);
            labelText = labelObject.AddComponent<TextMeshPro>();
        }

        labelObject.transform.localPosition = new Vector3(0f, 0.18f, 0f);
        labelObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        labelObject.transform.localScale = Vector3.one;

        labelText.text = label;
        labelText.fontSize = fontSize;
        labelText.color = labelColor;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.enableWordWrapping = false;

        RectTransform rect = labelText.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(4f, 1f);
        }
    }
}