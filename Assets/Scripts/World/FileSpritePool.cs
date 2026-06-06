using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 파일에 사용할 스프라이트 풀. 추후 지정된 에셋들을 인스펙터에서 채워 넣으면
/// 파일 생성 시 랜덤으로 하나가 선택된다. 비어 있으면 런타임 임시 파일 스프라이트로 폴백한다.
/// </summary>
[CreateAssetMenu(fileName = "FileSpritePool", menuName = "BWHacker/File Sprite Pool")]
public sealed class FileSpritePool : ScriptableObject
{
    [SerializeField] private List<Sprite> sprites = new List<Sprite>();

    public Sprite GetRandom()
    {
        if (sprites == null || sprites.Count == 0)
        {
            return null;
        }

        return sprites[Random.Range(0, sprites.Count)];
    }
}
