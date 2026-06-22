using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerData
{
    public const int PasswordLength = 5;

    private readonly List<CollectedFile> inventory;
    private readonly bool[] password = new bool[PasswordLength];

    public PlayerData(int personalFileCount, int darkWebScore)
    {
        PersonalFileCount = personalFileCount;
        DarkWebScore = darkWebScore;
        inventory = new List<CollectedFile>();
        RandomizePassword();
    }

    public int PersonalFileCount { get; private set; }

    public int InventoryFileCount => inventory.Count;

    public int DarkWebScore { get; private set; }

    public IReadOnlyList<CollectedFile> Inventory => inventory;

    // 흑(true)/백(false) 5칸 암호. 외부에는 복사본을 노출한다.
    public bool[] GetPassword()
    {
        return (bool[])password.Clone();
    }

    public bool MatchesPassword(bool[] attempt)
    {
        if (attempt == null || attempt.Length != PasswordLength)
        {
            return false;
        }

        for (int i = 0; i < PasswordLength; i++)
        {
            if (attempt[i] != password[i])
            {
                return false;
            }
        }

        return true;
    }

    // 암호 재설정: 흑/백을 서로 반대로 뒤집는다(숫자 칸은 영향 없음 — 현재는 흑백만).
    public void ResetPassword()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            password[i] = !password[i];
        }
    }

    public void RandomizePassword()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            password[i] = Random.value >= 0.5f;
        }
    }

    // 플레이어가 지정한 초기 암호로 설정한다.
    public void SetPassword(bool[] newPassword)
    {
        if (newPassword == null || newPassword.Length != PasswordLength)
        {
            return;
        }

        for (int i = 0; i < PasswordLength; i++)
        {
            password[i] = newPassword[i];
        }
    }

    public void AddFile(CollectedFile file)
    {
        inventory.Add(file);
    }

    public void ClearInventory()
    {
        inventory.Clear();
    }

    // 지정한 인덱스의 파일들만 인벤토리에서 제거한다(업그레이드 부분 소비용).
    public void RemoveFilesAt(IReadOnlyList<int> indices)
    {
        if (indices == null || indices.Count == 0)
        {
            return;
        }

        var sorted = new List<int>(indices);
        sorted.Sort();

        // 뒤에서부터 제거해 인덱스가 밀리지 않게 한다.
        for (int i = sorted.Count - 1; i >= 0; i--)
        {
            int idx = sorted[i];
            if (idx >= 0 && idx < inventory.Count)
            {
                inventory.RemoveAt(idx);
            }
        }
    }

    public void AddDarkWebScore(int score)
    {
        DarkWebScore += score;
    }

    public void AddPersonalFiles(int count)
    {
        PersonalFileCount += count;
    }
}
