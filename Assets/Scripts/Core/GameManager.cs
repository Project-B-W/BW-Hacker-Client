using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    private const int InitialPlayerPersonalFileCount = 3;
    private const int InitialDummyPersonalFileCount = 3;
    private const int InitialDarkWebScore = 0;

    // 승리 목표 점수 — 인스펙터에서 임의 조정 가능.
    [SerializeField] private int winDarkWebScore = 100;

    public static GameManager Instance { get; private set; }

    public PlayerData PlayerData { get; private set; }

    public PlayerData DummyPlayerData { get; private set; }

    // 로그인 씬에서 입력한 닉네임(세션). 직접 GameScene 실행 시 기본값.
    public string PlayerNickname { get; private set; }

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
        PlayerNickname = string.IsNullOrWhiteSpace(GameSession.Nickname) ? "Player" : GameSession.Nickname;
        PlayerData = new PlayerData(InitialPlayerPersonalFileCount, InitialDarkWebScore);
        DummyPlayerData = new PlayerData(InitialDummyPersonalFileCount, InitialDarkWebScore);
    }

    private void Update()
    {
        EvaluateEndConditions();
    }

    // 승리: 내가 다크웹 기준치 도달, 또는 본인 제외 모든 상대(현재 더미) 탈락(자물쇠 0).
    // 패배: 내 자물쇠가 모두 털림(탈락), 또는 상대가 먼저 기준치 도달.
    public void EvaluateEndConditions()
    {
        if (!IsPlaying || PlayerData == null || DummyPlayerData == null)
        {
            return;
        }

        bool iReachedGoal = PlayerData.DarkWebScore >= winDarkWebScore;
        bool opponentEliminated = DummyPlayerData.PersonalFileCount <= 0;
        if (iReachedGoal || opponentEliminated)
        {
            State = GameState.Win;
            return;
        }

        bool iAmEliminated = PlayerData.PersonalFileCount <= 0;
        bool opponentReachedGoal = DummyPlayerData.DarkWebScore >= winDarkWebScore;
        if (iAmEliminated || opponentReachedGoal)
        {
            State = GameState.Lose;
        }
    }
}
