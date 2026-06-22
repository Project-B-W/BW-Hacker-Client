using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보안/해킹 시스템에 업로드된 가치를 누적해, 누적이 <see cref="upgradeCost"/>를 넘을 때마다
/// 해당 카테고리 풀에서 증강을 1개 부여하고 효과를 적용한다.
/// </summary>
public sealed class AugmentSystem : MonoBehaviour
{
    [SerializeField] private int upgradeCost = 50;
    [SerializeField] private AugmentPool securityPool;
    [SerializeField] private AugmentPool hackingPool;

    public static AugmentSystem Instance { get; private set; }

    public event Action<AugmentDefinition> AugmentGained;

    private readonly List<AugmentDefinition> owned = new List<AugmentDefinition>();
    private int securityProgress;
    private int hackingProgress;

    public IReadOnlyList<AugmentDefinition> Owned => owned;

    public int UpgradeCost => upgradeCost;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public int GetProgress(AugmentCategory category)
    {
        return category == AugmentCategory.Security ? securityProgress : hackingProgress;
    }

    // 업그레이드 1회: upgradeCost(50) '이상이 되는 최소 가치'만큼의 파일만 소비(배낭문제)하고
    // 증강 1개를 부여한다. 50으로 딱 떨어지지 않으면 그 초과분이 최소 손해다.
    // 보유 가치가 upgradeCost 미만이면 아무것도 소비하지 않고 0을 반환한다.
    public int UploadToSystem(AugmentCategory category)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null)
        {
            return 0;
        }

        // 증강 선택 모달이 떠 있는 동안에는 새 업로드를 막아 중복 소비를 방지한다.
        if (AugmentChoiceView.Instance != null && AugmentChoiceView.Instance.IsOpen)
        {
            return 0;
        }

        int spent = InventorySystem.Instance.SpendClosestTo(upgradeCost);
        if (spent <= 0)
        {
            // 보유 가치가 50 미만 → 업그레이드할 수 없음.
            return 0;
        }

        // 누적은 기록용(소비 총량). 업로드 1회당 증강 1개만 부여한다.
        if (category == AugmentCategory.Security)
        {
            securityProgress += spent;
        }
        else
        {
            hackingProgress += spent;
        }

        AugmentPool pool = category == AugmentCategory.Security ? securityPool : hackingPool;
        var choices = pool != null ? pool.GetChoices(3) : null;

        if (choices == null || choices.Count == 0)
        {
            return spent;
        }

        if (choices.Count == 1)
        {
            // 선택지가 하나뿐이면 바로 부여한다.
            ApplyAugment(choices[0]);
            return spent;
        }

        // 3개 선택지를 띄우고, 플레이어가 고른 증강을 적용한다.
        EnsureChoiceView();
        AugmentChoiceView.Instance.Open(category, choices, ApplyAugment);
        return spent;
    }

    private static void EnsureChoiceView()
    {
        if (AugmentChoiceView.Instance == null)
        {
            new GameObject("AugmentChoiceView").AddComponent<AugmentChoiceView>();
        }
    }

    private void ApplyAugment(AugmentDefinition augment)
    {
        if (augment == null)
        {
            return;
        }

        augment.Apply();
        owned.Add(augment);
        AugmentGained?.Invoke(augment);
    }
}
