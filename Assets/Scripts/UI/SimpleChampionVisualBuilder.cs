using UnityEngine;

public class SimpleChampionVisualBuilder : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material skinMaterial;
    [SerializeField] private Material bodyMaterial;
    [SerializeField] private Material weaponMaterial;

    [Header("Shape")]
    [SerializeField] private float heightScale = 1f;
    [SerializeField] private float widthScale = 1f;

    [Header("Weapon")]
    [SerializeField] private bool hasWeapon = true;
    [SerializeField] private bool hasHat = false;

    [ContextMenu("Build Champion Visual")]
    public void BuildChampionVisual()
    {
        ClearChildren();

        CreatePart(
            "Body",
            PrimitiveType.Capsule,
            new Vector3(0f, 1.0f * heightScale, 0f),
            new Vector3(0.65f * widthScale, 0.9f * heightScale, 0.45f * widthScale),
            bodyMaterial
        );

        CreatePart(
            "Head",
            PrimitiveType.Sphere,
            new Vector3(0f, 2.0f * heightScale, 0f),
            new Vector3(0.5f * widthScale, 0.5f * widthScale, 0.5f * widthScale),
            skinMaterial
        );

        CreatePart(
            "Arm_L",
            PrimitiveType.Capsule,
            new Vector3(-0.55f * widthScale, 1.2f * heightScale, 0f),
            new Vector3(0.16f, 0.55f * heightScale, 0.16f),
            bodyMaterial,
            new Vector3(0f, 0f, 25f)
        );

        CreatePart(
            "Arm_R",
            PrimitiveType.Capsule,
            new Vector3(0.55f * widthScale, 1.2f * heightScale, 0f),
            new Vector3(0.16f, 0.55f * heightScale, 0.16f),
            bodyMaterial,
            new Vector3(0f, 0f, -25f)
        );

        CreatePart(
            "Leg_L",
            PrimitiveType.Capsule,
            new Vector3(-0.2f * widthScale, 0.35f * heightScale, 0f),
            new Vector3(0.18f, 0.45f * heightScale, 0.18f),
            bodyMaterial
        );

        CreatePart(
            "Leg_R",
            PrimitiveType.Capsule,
            new Vector3(0.2f * widthScale, 0.35f * heightScale, 0f),
            new Vector3(0.18f, 0.45f * heightScale, 0.18f),
            bodyMaterial
        );

        CreatePart(
            "Eye_L",
            PrimitiveType.Sphere,
            new Vector3(-0.12f * widthScale, 2.05f * heightScale, 0.38f),
            new Vector3(0.05f, 0.05f, 0.05f),
            weaponMaterial
        );

        CreatePart(
            "Eye_R",
            PrimitiveType.Sphere,
            new Vector3(0.12f * widthScale, 2.05f * heightScale, 0.38f),
            new Vector3(0.05f, 0.05f, 0.05f),
            weaponMaterial
        );

        if (hasWeapon)
        {
            CreatePart(
                "Weapon",
                PrimitiveType.Cube,
                new Vector3(0.72f * widthScale, 1.2f * heightScale, 0.2f),
                new Vector3(0.08f, 0.55f, 0.08f),
                weaponMaterial,
                new Vector3(0f, 0f, -35f)
            );
        }

        if (hasHat)
        {
            CreatePart(
                "Hat_Brim",
                PrimitiveType.Cube,
                new Vector3(0f, 2.33f * heightScale, 0f),
                new Vector3(0.8f * widthScale, 0.08f, 0.8f * widthScale),
                weaponMaterial
            );

            CreatePart(
                "Hat_Top",
                PrimitiveType.Cylinder,
                new Vector3(0f, 2.52f * heightScale, 0f),
                new Vector3(0.45f * widthScale, 0.25f, 0.45f * widthScale),
                weaponMaterial
            );
        }

        Debug.Log("[SimpleChampionVisualBuilder] Đã build visual cho: " + name);
    }

    private GameObject CreatePart(
        string partName,
        PrimitiveType primitiveType,
        Vector3 localPosition,
        Vector3 localScale,
        Material material,
        Vector3 localRotation = default
    )
    {
        GameObject part = GameObject.CreatePrimitive(primitiveType);
        part.name = partName;
        part.transform.SetParent(transform);
        part.transform.localPosition = localPosition;
        part.transform.localEulerAngles = localRotation;
        part.transform.localScale = localScale;

        Collider collider = part.GetComponent<Collider>();

        if (collider != null)
        {
            DestroyImmediate(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        return part;
    }

    private void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
            else
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }
}