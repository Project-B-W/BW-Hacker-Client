using DG.Tweening;
using TMPro;
using UnityEngine;

public enum SystemObjectType
{
    Security,
    Hacking,
    DarkWeb
}

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class SystemObject : MonoBehaviour
{
    [SerializeField] private SystemObjectType systemType = SystemObjectType.DarkWeb;
    [SerializeField] private Sprite customSprite;

    private SpriteRenderer spriteRenderer;
    private TextMeshPro label;
    private Color baseColor;
    private Color baseLabelColor;
    private Vector3 homePosition;
    private bool interactable = true;


    // 보안/해킹만 업그레이드 비용(보유 가치 50)이 필요하다. 다크웹은 항상 활성.
    private bool RequiresUpgradeFunds =>
        systemType == SystemObjectType.Security || systemType == SystemObjectType.Hacking;

    // 코드에서 동적으로 생성할 때 타입과 스프라이트를 지정한다.
    public void SetType(SystemObjectType type, Sprite sprite = null)
    {
        systemType = type;
        customSprite = sprite;
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 15;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        boxCollider.size = Vector2.one;
    }

    private void Start()
    {
        // SetType()은 AddComponent 직후에 호출되므로 customSprite/systemType 모두 Start에서 사용 가능.
        spriteRenderer.sprite = customSprite != null
            ? customSprite
            : GetFallbackSprite(systemType);
        baseColor = spriteRenderer.color;
        homePosition = transform.localPosition;
        CreateLabel();

    }

    private void Update()
    {
        if (!RequiresUpgradeFunds)
        {
            return;
        }

        // 보유 가치가 업그레이드 비용 미만이면 비활성(회색·어둡게)으로 표시한다.
        SetInteractable(CanAfford());
    }

    private bool CanAfford()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null ||
            AugmentSystem.Instance == null)
        {
            return false;
        }

        return InventorySystem.Instance.GetHeldValue() >= AugmentSystem.Instance.UpgradeCost;
    }

    private void SetInteractable(bool value)
    {
        if (interactable == value)
        {
            return;
        }

        interactable = value;

        spriteRenderer.color = value
            ? baseColor
            : new Color(baseColor.r * 0.35f, baseColor.g * 0.35f, baseColor.b * 0.35f, baseColor.a);

        if (label != null)
        {
            label.color = value
                ? baseLabelColor
                : new Color(baseLabelColor.r, baseLabelColor.g, baseLabelColor.b, baseLabelColor.a * 0.35f);
        }
    }

    // 비활성 상태에서 클릭 시 '지금은 안 됨'을 알리는 거부 흔들림.
    private void PlayDeniedFeedback()
    {
        transform.DOKill();
        transform.localPosition = homePosition;
        transform.DOShakePosition(0.35f, new Vector3(0.12f, 0f, 0f), 16, 90, false, true);
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        // 업그레이드 비용이 부족하면 동작하지 않고 거부 피드백만 재생한다.
        if (RequiresUpgradeFunds && !CanAfford())
        {
            PlayDeniedFeedback();
            return;
        }

        switch (systemType)
        {
            case SystemObjectType.DarkWeb:
                if (DarkWebSystem.Instance != null)
                {
                    DarkWebSystem.Instance.UploadHeldFiles();
                }
                break;

            case SystemObjectType.Security:
                if (AugmentSystem.Instance != null)
                {
                    AugmentSystem.Instance.UploadToSystem(AugmentCategory.Security);
                }
                break;

            case SystemObjectType.Hacking:
                if (AugmentSystem.Instance != null)
                {
                    AugmentSystem.Instance.UploadToSystem(AugmentCategory.Hacking);
                }
                break;
        }
    }

    private static Sprite GetFallbackSprite(SystemObjectType type)
    {
        switch (type)
        {
            case SystemObjectType.Security:
                return RuntimeSpriteFactory.GetSecuritySprite();
            case SystemObjectType.Hacking:
                return RuntimeSpriteFactory.GetHackingSprite();
            default:
                return RuntimeSpriteFactory.GetDarkWebSprite();
        }
    }

    private string GetLabel()
    {
        switch (systemType)
        {
            case SystemObjectType.Security:
                return "보안 (Cloudflare)";
            case SystemObjectType.Hacking:
                return "해킹 시스템";
            default:
                return "다크웹";
        }
    }

    // 라벨을 시스템 오브젝트 아래에 표시. 부모 스케일을 상쇄해 일정한 크기로 보이게 한다.
    private void CreateLabel()
    {
        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(transform, false);

        float parentScale = Mathf.Abs(transform.localScale.x) > 0.0001f ? transform.localScale.x : 1f;
        float inverseScale = 1f / parentScale;
        labelObject.transform.localScale = new Vector3(inverseScale, inverseScale, 1f) * 0.12f;
        labelObject.transform.localPosition = new Vector3(0f, -0.62f, 0f);

        label = labelObject.AddComponent<TextMeshPro>();
        label.text = GetLabel();
        label.fontSize = 4f;
        label.color = Color.black;
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta = new Vector2(14f, 2f);
        label.GetComponent<MeshRenderer>().sortingOrder = 16;
        baseLabelColor = label.color;
    }
}
