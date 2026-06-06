using TMPro;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class FileObject : MonoBehaviour
{
    [SerializeField] private Color fileColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private float sideLength = 0.45f;

    private SpriteRenderer spriteRenderer;
    private TextMeshPro nameLabel;

    public CollectedFile File { get; private set; }

    // sprite가 주어지면 그것을, 없으면 임시 파일 스프라이트를 사용한다.
    public void Initialize(CollectedFile file, Sprite sprite = null)
    {
        File = file;
        gameObject.name = $"File_{file.FileName}_Value{file.Value}_Size{file.Size}_Risk{file.Risk}";

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite != null ? sprite : RuntimeSpriteFactory.GetFileSprite();
        }

        if (nameLabel != null)
        {
            nameLabel.text = file.FileName;
        }
    }

    public void SetDragging(bool isDragging)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = isDragging ? 40 : 20;
        }

        if (nameLabel != null)
        {
            var meshRenderer = nameLabel.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.sortingOrder = isDragging ? 41 : 30;
            }
        }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFileSprite();
        spriteRenderer.color = fileColor;
        spriteRenderer.sortingOrder = 20;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        boxCollider.size = Vector2.one;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);

        CreateNameLabel();
    }

    // 파일명을 아래에 월드 스페이스 TMP로 표시한다. 부모 스케일을 상쇄해
    // 일정한 크기로 보이게 하고, 드래그 시 파일과 함께 이동한다.
    private void CreateNameLabel()
    {
        var labelObject = new GameObject("NameLabel");
        labelObject.transform.SetParent(transform, false);

        float inverseScale = sideLength > 0.0001f ? 1f / sideLength : 1f;
        labelObject.transform.localScale = new Vector3(inverseScale, inverseScale, 1f) * 0.09f;
        labelObject.transform.localPosition = new Vector3(0f, -0.95f, 0f);

        nameLabel = labelObject.AddComponent<TextMeshPro>();
        nameLabel.text = File != null ? File.FileName : string.Empty;
        nameLabel.fontSize = 4f;
        nameLabel.color = Color.black;
        nameLabel.alignment = TextAlignmentOptions.Center;
        nameLabel.rectTransform.sizeDelta = new Vector2(12f, 2f);

        var meshRenderer = nameLabel.GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = 30;
    }
}
