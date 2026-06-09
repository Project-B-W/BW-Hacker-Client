using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 한 카테고리(보안/해킹)에서 뽑힐 수 있는 증강 목록. 인스펙터에서 증강 에셋을 채운다.
/// </summary>
[CreateAssetMenu(fileName = "AugmentPool", menuName = "BWHacker/Augment Pool")]
public sealed class AugmentPool : ScriptableObject
{
    [SerializeField] private List<AugmentDefinition> augments = new List<AugmentDefinition>();

    public AugmentDefinition GetRandom()
    {
        if (augments == null || augments.Count == 0)
        {
            return null;
        }

        return augments[Random.Range(0, augments.Count)];
    }

    // 서로 다른 증강을 최대 count개까지 무작위로 뽑아 선택지로 제공한다.
    public List<AugmentDefinition> GetChoices(int count)
    {
        var result = new List<AugmentDefinition>();
        if (augments == null || augments.Count == 0)
        {
            return result;
        }

        var remaining = new List<AugmentDefinition>(augments);
        int take = Mathf.Min(count, remaining.Count);
        for (int i = 0; i < take; i++)
        {
            int index = Random.Range(0, remaining.Count);
            result.Add(remaining[index]);
            remaining.RemoveAt(index);
        }

        return result;
    }
}
