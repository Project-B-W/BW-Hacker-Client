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
}
