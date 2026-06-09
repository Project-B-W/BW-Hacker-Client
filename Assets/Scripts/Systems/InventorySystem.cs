using System.Collections.Generic;
using UnityEngine;

public sealed class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    private PlayerData PlayerData => GameManager.Instance.PlayerData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public void AddFile(CollectedFile file)
    {
        if (file == null)
        {
            return;
        }

        PlayerData.AddFile(file);
    }

    public int GetFileCount()
    {
        return PlayerData.InventoryFileCount;
    }

    // 현재 인벤토리에 보유한 파일들의 가치 합계.
    public int GetHeldValue()
    {
        int total = 0;
        foreach (CollectedFile file in PlayerData.Inventory)
        {
            total += file.Value;
        }

        return total;
    }

    public int UploadAllFiles()
    {
        int totalValue = 0;

        foreach (CollectedFile file in PlayerData.Inventory)
        {
            totalValue += file.Value;
        }

        PlayerData.ClearInventory();
        return totalValue;
    }

    // 배낭문제(subset-sum): cost 이상이 되는 '최소 합'의 파일 부분집합만 소비한다.
    // 소비한 가치 합(>= cost)을 반환하며, 그 초과분이 곧 최소 손해다.
    // 보유 총가치가 cost 미만이면 아무것도 소비하지 않고 0을 반환한다.
    public int SpendClosestTo(int cost)
    {
        IReadOnlyList<CollectedFile> inventory = PlayerData.Inventory;
        int count = inventory.Count;
        if (count == 0 || cost <= 0)
        {
            return 0;
        }

        int maxSum = 0;
        var values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = Mathf.Max(0, inventory[i].Value);
            maxSum += values[i];
        }

        // 전부 합쳐도 cost에 못 미치면 업그레이드 불가.
        if (maxSum < cost)
        {
            return 0;
        }

        // 도달 가능한 합과, 복원을 위한 (사용 아이템 / 이전 합) 추적.
        var reachable = new bool[maxSum + 1];
        var itemUsed = new int[maxSum + 1];
        var prevSum = new int[maxSum + 1];
        reachable[0] = true;

        for (int i = 0; i < count; i++)
        {
            int v = values[i];
            if (v <= 0)
            {
                continue;
            }

            for (int s = maxSum; s >= v; s--)
            {
                if (!reachable[s] && reachable[s - v])
                {
                    reachable[s] = true;
                    itemUsed[s] = i;
                    prevSum[s] = s - v;
                }
            }
        }

        // cost 이상인 가장 작은 합을 찾는다(maxSum은 항상 도달 가능하므로 반드시 존재).
        int chosenSum = -1;
        for (int s = cost; s <= maxSum; s++)
        {
            if (reachable[s])
            {
                chosenSum = s;
                break;
            }
        }

        if (chosenSum < 0)
        {
            return 0;
        }

        // 선택된 합을 이루는 파일 인덱스를 복원해 그 파일들만 제거한다.
        var indices = new List<int>();
        int current = chosenSum;
        while (current > 0)
        {
            int idx = itemUsed[current];
            indices.Add(idx);
            current = prevSum[current];
        }

        PlayerData.RemoveFilesAt(indices);
        return chosenSum;
    }
}
