using System.Linq;
using UnityEngine;

public class GridVisualStyler : MonoBehaviour
{
    [Header("Tile Materials")]
    [SerializeField] private Material lightMaterial;
    [SerializeField] private Material darkMaterial;
    [SerializeField] private Material singleMaterial;

    [Header("Style")]
    [SerializeField] private bool useCheckerboard = true;
    [SerializeField] private bool useSingleMaterial = false;

    [Header("Border")]
    [SerializeField] private bool createBorder = true;
    [SerializeField] private Material borderMaterial;
    [SerializeField] private float borderThickness = 0.08f;
    [SerializeField] private float borderHeight = 0.12f;
    [SerializeField] private float borderYOffset = 0.08f;

    [ContextMenu("Apply Grid Style")]
    public void ApplyGridStyle()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>()
            .Where(r => !r.gameObject.name.Contains("_Border"))
            .OrderBy(r => r.transform.position.z)
            .ThenBy(r => r.transform.position.x)
            .ToArray();

        if (renderers.Length == 0)
        {
            Debug.LogWarning("[GridVisualStyler] Không tìm thấy Renderer trong grid: " + name);
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];

            if (useSingleMaterial)
            {
                if (singleMaterial != null)
                {
                    renderer.sharedMaterial = singleMaterial;
                }

                continue;
            }

            if (useCheckerboard)
            {
                bool isLight = i % 2 == 0;

                if (isLight && lightMaterial != null)
                {
                    renderer.sharedMaterial = lightMaterial;
                }
                else if (!isLight && darkMaterial != null)
                {
                    renderer.sharedMaterial = darkMaterial;
                }
            }
        }

        if (createBorder)
        {
            CreateBorder(renderers);
        }

        Debug.Log("[GridVisualStyler] Đã apply style cho: " + name);
    }

    private void CreateBorder(Renderer[] renderers)
    {
        Transform oldBorder = transform.Find("_BorderGroup");

        if (oldBorder != null)
        {
            if (Application.isPlaying)
            {
                Destroy(oldBorder.gameObject);
            }
            else
            {
                DestroyImmediate(oldBorder.gameObject);
            }
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        GameObject borderGroup = new GameObject("_BorderGroup");
        borderGroup.transform.SetParent(transform);
        borderGroup.transform.position = Vector3.zero;
        borderGroup.transform.rotation = Quaternion.identity;

        Vector3 center = bounds.center;
        float width = bounds.size.x;
        float depth = bounds.size.z;
        float y = bounds.max.y + borderYOffset;

        CreateBorderCube(
            "Border_Top",
            borderGroup.transform,
            new Vector3(center.x, y, bounds.max.z + borderThickness),
            new Vector3(width + borderThickness * 2f, borderHeight, borderThickness)
        );

        CreateBorderCube(
            "Border_Bottom",
            borderGroup.transform,
            new Vector3(center.x, y, bounds.min.z - borderThickness),
            new Vector3(width + borderThickness * 2f, borderHeight, borderThickness)
        );

        CreateBorderCube(
            "Border_Left",
            borderGroup.transform,
            new Vector3(bounds.min.x - borderThickness, y, center.z),
            new Vector3(borderThickness, borderHeight, depth + borderThickness * 2f)
        );

        CreateBorderCube(
            "Border_Right",
            borderGroup.transform,
            new Vector3(bounds.max.x + borderThickness, y, center.z),
            new Vector3(borderThickness, borderHeight, depth + borderThickness * 2f)
        );
    }

    private void CreateBorderCube(string objectName, Transform parent, Vector3 position, Vector3 scale)
    {
        GameObject border = GameObject.CreatePrimitive(PrimitiveType.Cube);
        border.name = objectName;
        border.transform.SetParent(parent);
        border.transform.position = position;
        border.transform.localScale = scale;

        Renderer renderer = border.GetComponent<Renderer>();

        if (renderer != null && borderMaterial != null)
        {
            renderer.sharedMaterial = borderMaterial;
        }
    }
}