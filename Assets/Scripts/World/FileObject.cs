using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class FileObject : MonoBehaviour
{
    [SerializeField] private float sideLength = 0.45f;

    // 용량(Size) → 아이콘 크기 배율 범위. FileSpawner의 Size 생성 범위(1~3)에 대응.
    private const int MinSize = 1;
    private const int MaxSize = 3;
    private const float MinSizeScale = 1.2f;
    private const float MaxSizeScale = 2.2f;

    private SpriteRenderer spriteRenderer;

    public CollectedFile File { get; private set; }

    // 서버가 발행한 파일 ID. 서버 없이 로컬 스폰된 파일은 0.
    public uint ServerId { get; private set; }

    // 플레이어가 드래그/다운로드 중인 파일은 점유됨으로 표시해 더미가 가로채지 못하게 한다.
    public bool IsClaimed { get; private set; }

    public void SetClaimed(bool claimed)
    {
        IsClaimed = claimed;
    }

    // sprite가 주어지면 그것을, 없으면 임시 파일 스프라이트를 사용한다.
    public void Initialize(CollectedFile file, Sprite sprite = null, uint serverId = 0)
    {
        File = file;
        ServerId = serverId;
        gameObject.name = serverId != 0
            ? $"File_{serverId}_{file.FileName}"
            : $"File_{file.FileName}_Value{file.Value}_Size{file.Size}_Risk{file.Risk}";

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite != null ? sprite : RuntimeSpriteFactory.GetFileSprite();
        }

        ApplyVisuals(file.Value, file.Size);
    }

    // 용량은 아이콘 크기로, 가치는 희귀도 색으로 시각화한다.
    private void ApplyVisuals(int value, int size)
    {
        float sizeScale = Mathf.Lerp(MinSizeScale, MaxSizeScale, Mathf.InverseLerp(MinSize, MaxSize, size));
        float iconScale = sideLength * sizeScale;
        transform.localScale = new Vector3(iconScale, iconScale, 1f);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = GetRarityColor(value);
        }
    }

    // 가치(Value) → 게임에서 보편적인 희귀도 색상(회색→초록→파랑→보라→주황→금색).
    private static Color GetRarityColor(int value)
    {
        if (value <= 5)
        {
            return new Color(0.61f, 0.61f, 0.61f, 1f); // 회색 - 흔함
        }

        if (value == 6)
        {
            return new Color(0.12f, 1f, 0f, 1f); // 초록 - 일반
        }

        if (value == 7)
        {
            return new Color(0f, 0.44f, 0.87f, 1f); // 파랑 - 희귀
        }

        if (value == 8)
        {
            return new Color(0.64f, 0.21f, 0.93f, 1f); // 보라 - 영웅
        }

        if (value == 9)
        {
            return new Color(1f, 0.5f, 0f, 1f); // 주황 - 전설
        }

        return new Color(1f, 0.84f, 0f, 1f); // 금색 - 최상급(10+)
    }

    public void SetDragging(bool isDragging)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = isDragging ? 40 : 20;
        }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFileSprite();
        spriteRenderer.sortingOrder = 20;
        // 실제 색/크기는 Initialize의 ApplyVisuals에서 가치·용량에 맞춰 적용된다.

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;
        boxCollider.size = Vector2.one;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);
    }
}
