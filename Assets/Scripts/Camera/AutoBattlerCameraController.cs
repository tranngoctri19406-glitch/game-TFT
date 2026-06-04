using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class AutoBattlerCameraController : MonoBehaviour
{
    [Header("Camera View")]
    [SerializeField] private bool lockCamera = true;

    [SerializeField] private Vector3 cameraPosition = new Vector3(0f, 8.2f, -7.4f);
    [SerializeField] private Vector3 cameraRotation = new Vector3(48f, 0f, 0f);

    [Header("Orthographic Size")]
    [SerializeField] private float baseOrthographicSize = 4.9f;
    [SerializeField] private float minOrthographicSize = 4.6f;
    [SerializeField] private float maxOrthographicSize = 6.2f;

    [Header("Aspect Ratio Fix")]
    [SerializeField] private float referenceAspect = 16f / 9f;
    [SerializeField] private bool expandViewOnNarrowScreen = true;

    [Header("Camera Background")]
    [SerializeField] private Color backgroundColor = new Color(0.08f, 0.09f, 0.18f, 1f);

    private Camera cam;

    private void Awake()
    {
        ApplyCameraSettings();
    }

    private void OnEnable()
    {
        ApplyCameraSettings();
    }

    private void LateUpdate()
    {
        if (lockCamera)
        {
            ApplyCameraSettings();
        }
    }

    private void ApplyCameraSettings()
    {
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }

        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = backgroundColor;

        transform.position = cameraPosition;
        transform.rotation = Quaternion.Euler(cameraRotation);

        float currentAspect = GetCurrentAspect();
        float finalSize = baseOrthographicSize;

        if (expandViewOnNarrowScreen && currentAspect < referenceAspect)
        {
            float ratio = referenceAspect / currentAspect;
            finalSize = baseOrthographicSize * ratio;
        }

        finalSize = Mathf.Clamp(finalSize, minOrthographicSize, maxOrthographicSize);
        cam.orthographicSize = finalSize;
    }

    private float GetCurrentAspect()
    {
        if (Screen.height <= 0)
        {
            return referenceAspect;
        }

        return (float)Screen.width / Screen.height;
    }

    public void SetDefaultMobileView()
    {
        cameraPosition = new Vector3(0f, 8.2f, -7.4f);
        cameraRotation = new Vector3(48f, 0f, 0f);
        baseOrthographicSize = 4.9f;
        minOrthographicSize = 4.6f;
        maxOrthographicSize = 6.2f;
    }

    public void SetWideDesktopView()
    {
        cameraPosition = new Vector3(0f, 8.4f, -7.8f);
        cameraRotation = new Vector3(48f, 0f, 0f);
        baseOrthographicSize = 5.2f;
        minOrthographicSize = 4.8f;
        maxOrthographicSize = 6.5f;
    }
}