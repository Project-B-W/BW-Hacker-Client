using UnityEngine;

public enum AugmentCategory
{
    Security,
    Hacking
}

/// <summary>
/// 증강 효과 종류. 새 효과를 추가하려면 여기에 항목을 더하고
/// <see cref="AugmentEffects.Apply"/>에 케이스를 추가하면 된다.
/// </summary>
public enum AugmentEffectType
{
    HackingCooldownReduction,
    HackingStealBonus,
    DownloadSpeedUp,
    DarkWebScoreBonus
}

/// <summary>
/// 효과 타입을 실제 시스템에 적용하는 중앙 디스패처.
/// </summary>
public static class AugmentEffects
{
    public static void Apply(AugmentEffectType effectType, float magnitude)
    {
        switch (effectType)
        {
            case AugmentEffectType.HackingCooldownReduction:
                if (HackingSystem.Instance != null)
                {
                    HackingSystem.Instance.ReduceCooldown(magnitude);
                }
                break;

            case AugmentEffectType.HackingStealBonus:
                if (HackingSystem.Instance != null)
                {
                    HackingSystem.Instance.AddStealBonus(Mathf.RoundToInt(magnitude));
                }
                break;

            case AugmentEffectType.DownloadSpeedUp:
                if (DownloadSystem.Instance != null)
                {
                    DownloadSystem.Instance.ApplySpeedMultiplier(magnitude);
                }
                break;

            case AugmentEffectType.DarkWebScoreBonus:
                if (DarkWebSystem.Instance != null)
                {
                    DarkWebSystem.Instance.AddScoreBonus(magnitude);
                }
                break;
        }
    }
}
