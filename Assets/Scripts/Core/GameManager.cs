using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    private const int InitialPersonalFileCount = 3;
    private const int InitialDarkWebScore = 0;

    [SerializeField] private int winDarkWebScore = 100;

    public static GameManager Instance { get; private set; }

    // 내 플레이어 데이터
    public PlayerData PlayerData { get; private set; }

    // 내 플레이어 액터
    public PlayerActor LocalPlayerActor { get; private set; }

    // 슬롯 번호 → RemotePlayerActor (내 슬롯 제외)
    public IReadOnlyDictionary<int, RemotePlayerActor> RemotePlayers => remotePlayers;
    private readonly Dictionary<int, RemotePlayerActor> remotePlayers = new Dictionary<int, RemotePlayerActor>();

    public string PlayerNickname { get; private set; }
    public int MySlot => GameSession.PlayerSlot;

    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;
    public int TargetDarkWebScore => winDarkWebScore;

    private bool winSentToServer;

    // 실제로 참여한 상대 슬롯 / 탈락한 슬롯 (빈 슬롯 폴더와 구분)
    private readonly HashSet<int> activeOpponentSlots = new HashSet<int>();
    private readonly HashSet<int> eliminatedSlots = new HashSet<int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        PlayerNickname = string.IsNullOrWhiteSpace(GameSession.Nickname) ? "Player" : GameSession.Nickname;
        PlayerData = new PlayerData(InitialPersonalFileCount, InitialDarkWebScore);
        if (GameSession.ServerPassword != null)
        {
            PlayerData.SetPassword(GameSession.ServerPassword);
        }
    }

    private void Start()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnLose += HandleServerLose;
            sc.OnPlayerEliminated += HandlePlayerEliminated;
            sc.OnPlayerInfo += HandlePlayerInfo;
        }

        // 내 플레이어 오브젝트를 슬롯 위치로 이동
        LocalPlayerActor = FindFirstObjectByType<PlayerActor>();
        if (LocalPlayerActor != null)
        {
            LocalPlayerActor.transform.position = PlayerSlotLayout.GetPosition(MySlot);
            SpriteRenderer sr = LocalPlayerActor.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = PlayerSlotLayout.GetColor(MySlot);
            }
        }

        // 나 제외 나머지 3슬롯에 원격 플레이어 폴더 생성
        SpawnRemotePlayers();

        // 다크웹·보안·해킹 시스템 오브젝트가 씬에 없으면 런타임으로 생성
        SpawnSystemObjects();

        if (GetComponent<CursorSyncSystem>() == null)
        {
            gameObject.AddComponent<CursorSyncSystem>();
        }

        // 다크웹 업로드 진행 UI (씬에 없으면 동적 생성)
        if (FindFirstObjectByType<DarkWebUploadView>() == null)
        {
            new GameObject("DarkWebUploadView").AddComponent<DarkWebUploadView>();
        }

        // 해킹 경고 오버레이 (씬에 없으면 동적 생성)
        if (FindFirstObjectByType<HackedAlertOverlay>() == null)
        {
            new GameObject("HackedAlertOverlay").AddComponent<HackedAlertOverlay>();
        }

        // 해킹 피격 오버레이 (씬에 없으면 동적 생성)
        if (FindFirstObjectByType<HackedVictimOverlay>() == null)
        {
            new GameObject("HackedVictimOverlay").AddComponent<HackedVictimOverlay>();
        }
    }

    // 다크웹 / 보안 강화 / 해킹 강화 클릭 오브젝트를 화면 하단 중앙에 배치한다.
    private static void SpawnSystemObjects()
    {
        if (FindFirstObjectByType<SystemObject>() != null)
        {
            return; // 이미 씬에 존재하면 중복 생성하지 않는다.
        }

        // BW_icon_list2 스프라이트 시트에서 서브 스프라이트를 사용한다.
        const string iconSheet = "Assets/ICON_image/BW_icon_list2.png";
        var configs = new (SystemObjectType type, string sheetPath, string spriteName, Color tint)[]
        {
            (SystemObjectType.Security, iconSheet, "BW_icon_list2_1",  Color.white), // ENCRYPTED
            (SystemObjectType.DarkWeb,  iconSheet, "BW_icon_list2_0",  Color.white), // ANONYMOUS
            (SystemObjectType.Hacking,  iconSheet, "BW_icon_list2_39", Color.white), // DATA BREACH
        };

        float spacing = 2.2f;
        float startX  = -(spacing * (configs.Length - 1) * 0.5f) - 0.9f;
        float y       = -4.2f;

        for (int i = 0; i < configs.Length; i++)
        {
            var (type, sheetPath, spriteName, tint) = configs[i];

            Sprite sprite = LoadSpriteFromSheet(sheetPath, spriteName);

            var go = new GameObject(type.ToString());
            var sr = go.AddComponent<SpriteRenderer>();
            sr.color = tint;
            sr.sortingOrder = 15;
            go.AddComponent<BoxCollider2D>().size = Vector2.one;

            SystemObject so = go.AddComponent<SystemObject>();
            so.SetType(type, sprite);

            go.transform.position   = new Vector3(startX + i * spacing, y, 0f);
            go.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
        }
    }

    private static Sprite LoadSpriteFromSheet(string sheetAssetPath, string spriteName)
    {
#if UNITY_EDITOR
        UnityEngine.Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(sheetAssetPath);
        foreach (UnityEngine.Object asset in assets)
        {
            if (asset is Sprite sp && sp.name == spriteName)
            {
                return sp;
            }
        }
#endif

        // 빌드: Resources에 넣은 스프라이트 시트에서 서브 스프라이트를 찾는다.
        string sheetResourceName = Path.GetFileNameWithoutExtension(sheetAssetPath);
        Sprite[] sprites = Resources.LoadAll<Sprite>($"ICON_image/{sheetResourceName}");
        foreach (Sprite sp in sprites)
        {
            if (sp.name == spriteName)
            {
                return sp;
            }
        }

        Debug.LogWarning($"[GameManager] 스프라이트 로드 실패: {sheetResourceName}/{spriteName}");
        return null;
    }

    private void OnDestroy()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnLose -= HandleServerLose;
            sc.OnPlayerEliminated -= HandlePlayerEliminated;
            sc.OnPlayerInfo -= HandlePlayerInfo;
        }
    }

    private void Update()
    {
        EvaluateEndConditions();
    }

    // 슬롯 1~4 중 내 슬롯을 제외하고 RemotePlayerActor를 생성한다.
    // StubServerClient(로컬 테스트)일 때는 슬롯 2~4를 채워 화면에 표시한다.
    private void SpawnRemotePlayers()
    {
        int mySlot = MySlot > 0 ? MySlot : 1;

        for (int slot = 1; slot <= 4; slot++)
        {
            if (slot == mySlot)
            {
                continue;
            }

            var go = new GameObject($"RemotePlayer_Slot{slot}");
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<CircleCollider2D>();
            RemotePlayerActor actor = go.AddComponent<RemotePlayerActor>();
            actor.Initialize(slot, 0); // userId는 서버가 알려줄 때까지 0
            remotePlayers[slot] = actor;
        }
    }

    // 원격 플레이어의 UserId를 등록한다 (서버에서 플레이어 정보를 받으면 호출).
    public void RegisterRemoteUserId(int slot, ulong userId)
    {
        if (remotePlayers.TryGetValue(slot, out RemotePlayerActor actor))
        {
            actor.Initialize(slot, userId);
        }
    }

    // 특정 슬롯의 PlayerData를 가져온다 (내 슬롯이면 PlayerData, 아니면 원격).
    public PlayerData GetPlayerData(int slot)
    {
        if (slot == MySlot)
        {
            return PlayerData;
        }

        if (remotePlayers.TryGetValue(slot, out RemotePlayerActor actor))
        {
            return actor.Data;
        }

        return null;
    }

    // 다크웹 점수 달성 시 승리, 개인정보 0개 시 패배.
    // 서버에 연결된 경우 S_LOSE broadcast로 다른 플레이어들도 패배 처리된다.
    public void EvaluateEndConditions()
    {
        if (!IsPlaying || PlayerData == null)
        {
            return;
        }

        if (PlayerData.DarkWebScore >= winDarkWebScore)
        {
            SetWin();
            return;
        }

        if (PlayerData.PersonalFileCount <= 0)
        {
            SetLose();
        }
    }

    // S_LOSE: 다른 플레이어가 승리해 내가 패배.
    private void HandleServerLose(LoseData data)
    {
        Debug.Log($"[GameManager] S_LOSE 수신 — 승리자 슬롯={data.WinnerUserId}");
        SetLose();
    }

    // S_PLAYER_INFO: 커서 동기화 수신 — 해당 슬롯에 실제 플레이어가 있음을 기록
    private void HandlePlayerInfo(PlayerInfoData data)
    {
        if (data.PlayerSlot != MySlot)
        {
            activeOpponentSlots.Add(data.PlayerSlot);
        }
    }

    // S_PLAYER_ELIMINATED (163): 특정 슬롯 플레이어가 탈락 — 전원에게 브로드캐스트
    private void HandlePlayerEliminated(PlayerEliminatedData data)
    {
        byte slot = data.EliminatedSlot;
        Debug.Log($"[GameManager] S_PLAYER_ELIMINATED 수신 — 탈락 슬롯={slot}");

        if (slot == MySlot)
        {
            SetLose();
            return;
        }

        activeOpponentSlots.Add(slot);
        eliminatedSlots.Add(slot);

        if (remotePlayers.TryGetValue(slot, out RemotePlayerActor actor))
        {
            remotePlayers.Remove(slot);
            actor.PlayEliminated();
        }

        TryWinIfLastPlayerStanding();
    }

    // 참여 중이던 모든 상대가 탈락했으면 승리
    private void TryWinIfLastPlayerStanding()
    {
        if (!IsPlaying || activeOpponentSlots.Count == 0)
        {
            return;
        }

        foreach (int opponentSlot in activeOpponentSlots)
        {
            if (!eliminatedSlots.Contains(opponentSlot))
            {
                return;
            }
        }

        Debug.Log("[GameManager] 마지막 생존자 — 승리");
        SetWin();
    }

    private void SetWin()
    {
        if (State == GameState.Win) return;
        State = GameState.Win;

        if (!winSentToServer && !(ServerClient.Current is StubServerClient))
        {
            winSentToServer = true;
            byte[] payload = PacketSerializer.BuildPlayerWin(GameSession.UserId);
            ServerClient.Current.SendPacket(PacketType.C_PLAYER_WIN, payload);
            Debug.Log("[GameManager] C_PLAYER_WIN 전송");
        }
    }

    private void SetLose()
    {
        if (State == GameState.Lose) return;
        State = GameState.Lose;
    }
}
