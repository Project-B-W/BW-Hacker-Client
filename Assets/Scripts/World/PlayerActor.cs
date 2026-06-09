using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class PlayerActor : MonoBehaviour
{
    [SerializeField] private Color playerColor = Color.black;
    [SerializeField] private float diameter = 0.8f;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFolderSprite();
        spriteRenderer.color = playerColor;
        spriteRenderer.sortingOrder = 10;

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();

        if (circleCollider == null)
        {
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        circleCollider.isTrigger = false;

        transform.localScale = new Vector3(diameter, diameter, 1f);

        AttachPersonalFileBadges();
    }

    // 플레이어 머리 위에 보유 개인정보 파일 배지를 표시한다.
    private void AttachPersonalFileBadges()
    {
        var badgeObject = new GameObject("PlayerPersonalFileBadges");
        var badges = badgeObject.AddComponent<PersonalFileBadges>();
        badges.Initialize(
            transform,
            () => GameManager.Instance != null && GameManager.Instance.PlayerData != null
                ? GameManager.Instance.PlayerData.PersonalFileCount
                : 0,
            0.7f,
            new Color(1f, 0.82f, 0.1f, 1f));
    }
}
