using System.Collections.Generic;

public sealed class PlayerData
{
    private readonly List<CollectedFile> inventory;

    public PlayerData(int personalFileCount, int darkWebScore)
    {
        PersonalFileCount = personalFileCount;
        DarkWebScore = darkWebScore;
        inventory = new List<CollectedFile>();
    }

    public int PersonalFileCount { get; private set; }

    public int InventoryFileCount => inventory.Count;

    public int DarkWebScore { get; private set; }

    public IReadOnlyList<CollectedFile> Inventory => inventory;

    public void AddFile(CollectedFile file)
    {
        inventory.Add(file);
    }

    public void ClearInventory()
    {
        inventory.Clear();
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
