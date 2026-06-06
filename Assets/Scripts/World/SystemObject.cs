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
    [SerializeField] private float sideLength = 1f;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetSprite();
        spriteRenderer.color = GetColor();
        spriteRenderer.sortingOrder = 15;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        // 런타임 생성 시 스프라이트가 없어 콜라이더가 (0,0)이 되는 것을 방지(클릭 판정용).
        boxCollider.size = Vector2.one;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);

        CreateLabel();
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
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

    private Sprite GetSprite()
    {
        switch (systemType)
        {
            case SystemObjectType.Security:
                return RuntimeSpriteFactory.GetSecuritySprite();
            case SystemObjectType.Hacking:
                return RuntimeSpriteFactory.GetHackingSprite();
            default:
                return RuntimeSpriteFactory.GetDarkWebSprite();
        }
    }

    private Color GetColor()
    {
        switch (systemType)
        {
            case SystemObjectType.Security:
                return new Color(0.96f, 0.5f, 0.13f, 1f); // Cloudflare 오렌지
            case SystemObjectType.Hacking:
                return new Color(0.85f, 0.2f, 0.2f, 1f);
            default:
                return new Color(0.12f, 0.08f, 0.16f, 1f); // 다크웹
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

    private void CreateLabel()
    {
        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(transform, false);

        float inverseScale = sideLength > 0.0001f ? 1f / sideLength : 1f;
        labelObject.transform.localScale = new Vector3(inverseScale, inverseScale, 1f) * 0.12f;
        labelObject.transform.localPosition = new Vector3(0f, -0.62f, 0f);

        var label = labelObject.AddComponent<TextMeshPro>();
        label.text = GetLabel();
        label.fontSize = 4f;
        label.color = Color.black;
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta = new Vector2(14f, 2f);
        label.GetComponent<MeshRenderer>().sortingOrder = 16;
    }
}
