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
}
