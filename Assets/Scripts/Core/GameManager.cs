using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    private const int InitialPlayerPersonalFileCount = 5;
    private const int InitialDummyPersonalFileCount = 5;
    private const int InitialDarkWebScore = 0;

    // 승리 목표 점수 — 인스펙터에서 임의 조정 가능.
    [SerializeField] private int winDarkWebScore = 100;

    public static GameManager Instance { get; private set; }

    public PlayerData PlayerData { get; private set; }

    public PlayerData DummyPlayerData { get; private set; }

    public GameState State { get; private set; } = GameState.Playing;

    public bool IsPlaying => State == GameState.Playing;

    public int TargetDarkWebScore => winDarkWebScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        PlayerData = new PlayerData(InitialPlayerPersonalFileCount, InitialDarkWebScore);
        DummyPlayerData = new PlayerData(InitialDummyPersonalFileCount, InitialDarkWebScore);
    }

    public void EvaluateWinCondition()
    {
        if (!IsPlaying || PlayerData == null)
        {
            return;
        }

        if (PlayerData.DarkWebScore >= winDarkWebScore)
        {
            State = GameState.Win;
        }
    }
}
