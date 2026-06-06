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

    private void Awake()
    {
        // 스프라이트/색/스케일은 에디터에서 직접 지정한다(런타임 자동 주입/강제 스케일 제거).
        GetComponent<SpriteRenderer>().sortingOrder = 15;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        // 콜라이더가 (0,0)이면 클릭이 안 되므로 클릭 판정용으로 보장.
        boxCollider.size = Vector2.one;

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

        var label = labelObject.AddComponent<TextMeshPro>();
        label.text = GetLabel();
        label.fontSize = 4f;
        label.color = Color.black;
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta = new Vector2(14f, 2f);
        label.GetComponent<MeshRenderer>().sortingOrder = 16;
    }
}
