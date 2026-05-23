using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitWorldStatusUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnitChampionIdentity identity;
    [SerializeField] private UnitHealth health;
    [SerializeField] private Camera targetCamera;

    [Header("Position")]
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 2.05f, 0f);
    [SerializeField] private float canvasScale = 0.01f;

    [Header("UI")]
    [SerializeField] private RectTransform statusRoot;
    [SerializeField] private Image healthFill;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI hpText;

    private void Awake()
    {
        if (identity == null)
        {
            identity = GetComponent<UnitChampionIdentity>();
        }

        if (health == null)
        {
            health = GetComponent<UnitHealth>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        BuildUIIfNeeded();
    }

    private void Start()
    {
        Refresh();
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (statusRoot != null)
        {
            statusRoot.position = transform.position + worldOffset;

            if (targetCamera != null)
            {
                statusRoot.rotation = targetCamera.transform.rotation;
            }
        }

        Refresh();
    }

    private void BuildUIIfNeeded()
    {
        if (statusRoot != null && healthFill != null && nameText != null && hpText != null)
        {
            return;
        }

        GameObject canvasObject = new GameObject("WorldStatusUI", typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);

        statusRoot = canvasObject.GetComponent<RectTransform>();
        statusRoot.localPosition = worldOffset;
        statusRoot.localScale = Vector3.one * canvasScale;
        statusRoot.sizeDelta = new Vector2(180f, 55f);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 50;

        GameObject nameObject = new GameObject("NameText", typeof(RectTransform), typeof(TextMeshProUGUI));
        nameObject.transform.SetParent(canvasObject.transform, false);

        RectTransform nameRect = nameObject.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 0.55f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.offsetMin = new Vector2(0f, 0f);
        nameRect.offsetMax = new Vector2(0f, 0f);

        nameText = nameObject.GetComponent<TextMeshProUGUI>();
        nameText.fontSize = 16f;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.color = HexToColor("#F8FAFCFF");
        nameText.richText = true;

        GameObject barBackgroundObject = new GameObject("HealthBarBackground", typeof(RectTransform), typeof(Image));
        barBackgroundObject.transform.SetParent(canvasObject.transform, false);

        RectTransform bgRect = barBackgroundObject.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.1f, 0.25f);
        bgRect.anchorMax = new Vector2(0.9f, 0.5f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = barBackgroundObject.GetComponent<Image>();
        bgImage.color = HexToColor("#111827FF");

        GameObject fillObject = new GameObject("HealthFill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(barBackgroundObject.transform, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        healthFill = fillObject.GetComponent<Image>();
        healthFill.color = HexToColor("#22C55EFF");
        healthFill.type = Image.Type.Filled;
        healthFill.fillMethod = Image.FillMethod.Horizontal;
        healthFill.fillOrigin = 0;
        healthFill.fillAmount = 1f;

        GameObject hpObject = new GameObject("HPText", typeof(RectTransform), typeof(TextMeshProUGUI));
        hpObject.transform.SetParent(canvasObject.transform, false);

        RectTransform hpRect = hpObject.GetComponent<RectTransform>();
        hpRect.anchorMin = new Vector2(0f, 0f);
        hpRect.anchorMax = new Vector2(1f, 0.25f);
        hpRect.offsetMin = Vector2.zero;
        hpRect.offsetMax = Vector2.zero;

        hpText = hpObject.GetComponent<TextMeshProUGUI>();
        hpText.fontSize = 11f;
        hpText.alignment = TextAlignmentOptions.Center;
        hpText.color = HexToColor("#CBD5E1FF");
    }

    public void Refresh()
    {
        if (identity == null)
        {
            identity = GetComponent<UnitChampionIdentity>();
        }

        if (health == null)
        {
            health = GetComponent<UnitHealth>();
        }

        if (identity == null || identity.ChampionData == null)
        {
            return;
        }

        int currentHp = health != null ? health.CurrentHealth : identity.MaxHealth;
        int maxHp = health != null ? health.MaxHealth : identity.MaxHealth;

        float hpPercent = maxHp > 0 ? (float)currentHp / maxHp : 0f;

        if (healthFill != null)
        {
            healthFill.fillAmount = Mathf.Clamp01(hpPercent);

            if (hpPercent > 0.6f)
            {
                healthFill.color = HexToColor("#22C55EFF");
            }
            else if (hpPercent > 0.3f)
            {
                healthFill.color = HexToColor("#FACC15FF");
            }
            else
            {
                healthFill.color = HexToColor("#EF4444FF");
            }
        }

        if (nameText != null)
        {
            nameText.text = $"<b>{identity.ChampionData.championName}</b>  <color=#FACC15>{identity.GetStarText()}</color>";
        }

        if (hpText != null)
        {
            hpText.text = $"{currentHp}/{maxHp}";
        }
    }

    private Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }

        return Color.white;
    }
}