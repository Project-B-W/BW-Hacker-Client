using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 소유자(플레이어/더미) 머리 위에 보유 개인정보 파일 수만큼 자물쇠 배지를 띄운다.
/// 배지는 소유자 스케일의 영향을 받지 않도록 별도 최상위 오브젝트로 두고 매 프레임 위치만 따라간다.
/// </summary>
public sealed class PersonalFileBadges : MonoBehaviour
{
    private const int MaxBadges = 10;
    private const float BadgeSize = 0.22f;
    private const float BadgeGap = 0.06f;

    private Transform follow;
    private System.Func<int> countProvider;
    private float yOffset = 0.7f;
    private Color badgeColor = new Color(1f, 0.82f, 0.1f, 1f);

    private readonly List<SpriteRenderer> badges = new List<SpriteRenderer>();
    private int shownCount = -1;

    public void Initialize(Transform target, System.Func<int> provider, float verticalOffset, Color color)
    {
        follow = target;
        countProvider = provider;
        yOffset = verticalOffset;
        badgeColor = color;
    }

    private void LateUpdate()
    {
        if (follow == null || countProvider == null)
        {
            return;
        }

        transform.position = follow.position + Vector3.up * yOffset;

        int count = Mathf.Clamp(countProvider(), 0, MaxBadges);
        if (count != shownCount)
        {
            Rebuild(count);
            shownCount = count;
        }
    }

    private void Rebuild(int count)
    {
        while (badges.Count < count)
        {
            var badgeObject = new GameObject("Badge" + badges.Count);
            badgeObject.transform.SetParent(transform, false);
            badgeObject.transform.localScale = new Vector3(BadgeSize, BadgeSize, 1f);

            var renderer = badgeObject.AddComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.GetLockSprite();
            renderer.color = badgeColor;
            renderer.sortingOrder = 30;

            badges.Add(renderer);
        }

        float step = BadgeSize + BadgeGap;
        float startX = -((count - 1) * step) * 0.5f;

        for (int i = 0; i < badges.Count; i++)
        {
            bool active = i < count;
            badges[i].gameObject.SetActive(active);
            if (active)
            {
                badges[i].transform.localPosition = new Vector3(startX + i * step, 0f, 0f);
            }
        }
    }
}
