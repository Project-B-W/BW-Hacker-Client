using TMPro;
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
        AttachNameLabel();
    }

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

    // 폴더 아래에 "나 · 닉네임" 레이블을 띄워 내 폴더임을 표시한다.
    private void AttachNameLabel()
    {
        string nickname = GameManager.Instance != null ? GameManager.Instance.PlayerNickname : "나";

        var labelObj = new GameObject("MyLabel");

        // 월드 공간 텍스트 — 스케일 보정(diameter로 나눔)으로 항상 동일한 크기 유지
        var tmp = labelObj.AddComponent<TextMeshPro>();
        tmp.text = $"나  ·  {nickname}";
        tmp.fontSize = 2.8f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.black;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.sortingOrder = 20;

        // 아웃라인으로 가독성 확보
        tmp.outlineWidth = 0.18f;
        tmp.outlineColor = new Color(1f, 1f, 1f, 0.9f);

        labelObj.transform.SetParent(transform, false);
        // diameter=0.8이므로 로컬 스케일을 1/diameter로 보정해 월드 크기 고정
        float s = 1f / diameter;
        labelObj.transform.localScale = new Vector3(s, s, 1f);
        // 폴더 아이콘 바로 아래(-0.65 월드 유닛)에 배치
        labelObj.transform.localPosition = new Vector3(0f, -0.65f, 0f);
    }

}
