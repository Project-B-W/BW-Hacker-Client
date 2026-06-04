using UnityEngine;

public sealed class DarkWebSystem : MonoBehaviour
{
    public static DarkWebSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public int UploadHeldFiles()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null)
        {
            return 0;
        }

        int score = InventorySystem.Instance.UploadAllFiles();

        if (score > 0)
        {
            GameManager.Instance.PlayerData.AddDarkWebScore(score);
            GameManager.Instance.EvaluateWinCondition();
        }

        return score;
    }
}
