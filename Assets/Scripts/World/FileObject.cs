using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class FileObject : MonoBehaviour
{
    [SerializeField] private Color fileColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private float sideLength = 0.45f;

    public CollectedFile File { get; private set; }

    public void Initialize(CollectedFile file)
    {
        File = file;
        gameObject.name = $"File_Value{file.Value}_Size{file.Size}";
    }

    private void OnMouseDown()
    {
        HandleClick();
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            File == null ||
            DownloadSystem.Instance == null)
        {
            return;
        }

        DownloadSystem.Instance.TryStartDownload(this);
    }

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetSquareSprite();
        spriteRenderer.color = fileColor;
        spriteRenderer.sortingOrder = 20;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        boxCollider.size = Vector2.one;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);
    }
}
