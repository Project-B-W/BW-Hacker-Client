using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class FileObject : MonoBehaviour
{
    [SerializeField] private Color fileColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private float sideLength = 0.45f;

    private readonly GUIStyle fileNameStyle = new GUIStyle();
    private readonly GUIStyle tooltipStyle = new GUIStyle();
    private readonly GUIStyle tooltipBoxStyle = new GUIStyle();

    private SpriteRenderer spriteRenderer;
    private Texture2D tooltipTexture;

    public CollectedFile File { get; private set; }

    public void Initialize(CollectedFile file)
    {
        File = file;
        gameObject.name = $"File_{file.FileName}_Value{file.Value}_Size{file.Size}_Risk{file.Risk}";
    }

    public void SetDragging(bool isDragging)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.sortingOrder = isDragging ? 40 : 20;
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFolderSprite();
        spriteRenderer.color = fileColor;
        spriteRenderer.sortingOrder = 20;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        boxCollider.size = Vector2.one;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);
    }

    private void Start()
    {
        fileNameStyle.fontSize = 14;
        fileNameStyle.alignment = TextAnchor.UpperCenter;
        fileNameStyle.normal.textColor = Color.black;
        fileNameStyle.wordWrap = true;

        tooltipStyle.fontSize = 16;
        tooltipStyle.normal.textColor = Color.black;
        tooltipStyle.padding = new RectOffset(8, 8, 6, 6);

        tooltipTexture = CreateTexture(new Color(1f, 1f, 1f, 0.95f));
        tooltipBoxStyle.normal.background = tooltipTexture;
    }

    private void OnGUI()
    {
        if (File == null || Camera.main == null)
        {
            return;
        }

        Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position);

        if (screenPosition.z < 0f)
        {
            return;
        }

        float guiX = screenPosition.x;
        float guiY = Screen.height - screenPosition.y;
        Rect iconRect = new Rect(guiX - 24f, guiY - 24f, 48f, 48f);
        Rect fileNameRect = new Rect(guiX - 58f, guiY + 28f, 116f, 42f);

        GUI.depth = 18;
        GUI.Label(fileNameRect, File.FileName, fileNameStyle);

        Vector2 mousePosition = Event.current.mousePosition;

        if (!iconRect.Contains(mousePosition) && !fileNameRect.Contains(mousePosition))
        {
            return;
        }

        DrawTooltip(mousePosition);
    }

    private void DrawTooltip(Vector2 mousePosition)
    {
        string tooltipText =
            $"{File.FileName}\n" +
            $"크기: {File.Size}\n" +
            $"가치: {File.Value}\n" +
            $"위험도: {File.Risk}";

        Rect tooltipRect = new Rect(mousePosition.x + 14f, mousePosition.y + 14f, 180f, 102f);

        if (tooltipRect.xMax > Screen.width)
        {
            tooltipRect.x = mousePosition.x - tooltipRect.width - 14f;
        }

        if (tooltipRect.yMax > Screen.height)
        {
            tooltipRect.y = mousePosition.y - tooltipRect.height - 14f;
        }

        GUI.depth = -20;
        GUI.Box(tooltipRect, GUIContent.none, tooltipBoxStyle);
        GUI.Label(tooltipRect, tooltipText, tooltipStyle);
    }

    private static Texture2D CreateTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
