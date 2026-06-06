using UnityEngine;

/// <summary>
/// 증강 1개 = 아이콘 + 이름 + 효과. 데이터 기반이라 인스펙터에서 에셋을 만들어
/// 얼마든지 추가할 수 있다. 아이콘이 비어 있으면 UI가 카테고리 기본 아이콘으로 폴백한다.
/// </summary>
[CreateAssetMenu(fileName = "Augment", menuName = "BWHacker/Augment")]
public sealed class AugmentDefinition : ScriptableObject
{
    [SerializeField] private string augmentName = "이름 없음";
    [SerializeField, TextArea] private string description = "";
    [SerializeField] private Sprite icon;
    [SerializeField] private AugmentCategory category = AugmentCategory.Hacking;
    [SerializeField] private AugmentEffectType effectType = AugmentEffectType.HackingCooldownReduction;
    [SerializeField] private float magnitude = 1f;

    public string AugmentName => augmentName;

    public string Description => description;

    public Sprite Icon => icon;

    public AugmentCategory Category => category;

    public void Apply()
    {
        AugmentEffects.Apply(effectType, magnitude);
    }
}
