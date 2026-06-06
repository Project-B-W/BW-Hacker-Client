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

    // 보유 파일 전체를 해당 시스템에 업로드. 누적이 cost를 넘을 때마다 증강 부여.
    public int UploadToSystem(AugmentCategory category)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null)
        {
            return 0;
        }

        int value = InventorySystem.Instance.UploadAllFiles();
        if (value <= 0)
        {
            return 0;
        }

        AugmentPool pool = category == AugmentCategory.Security ? securityPool : hackingPool;

        if (category == AugmentCategory.Security)
        {
            securityProgress += value;
            while (securityProgress >= upgradeCost)
            {
                securityProgress -= upgradeCost;
                Grant(pool);
            }
        }
        else
        {
            hackingProgress += value;
            while (hackingProgress >= upgradeCost)
            {
                hackingProgress -= upgradeCost;
                Grant(pool);
            }
        }

        return value;
    }

    private void Grant(AugmentPool pool)
    {
        if (pool == null)
        {
            return;
        }

        AugmentDefinition augment = pool.GetRandom();
        if (augment == null)
        {
            return;
        }

        augment.Apply();
        owned.Add(augment);
        AugmentGained?.Invoke(augment);
    }
}
