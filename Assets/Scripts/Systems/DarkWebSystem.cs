using UnityEngine;

public sealed class DarkWebSystem : MonoBehaviour
{
    public static DarkWebSystem Instance { get; private set; }

    // 증강으로 조정되는 업로드 점수 배수.
    private float scoreMultiplier = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    // === 증강 효과 훅 ===
    public void AddScoreBonus(float bonus)
    {
        scoreMultiplier += bonus;
    }

    public int UploadHeldFiles()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null)
        {
            return 0;
        }

        int rawScore = InventorySystem.Instance.UploadAllFiles();
        int score = Mathf.RoundToInt(rawScore * scoreMultiplier);

        if (score > 0)
        {
            GameManager.Instance.PlayerData.AddDarkWebScore(score);
            GameManager.Instance.EvaluateEndConditions();
        }

        return score;
    }
}
