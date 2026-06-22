using UnityEngine;

public sealed class HackingSystem : MonoBehaviour
{
    private const int PasswordLength = PlayerData.PasswordLength;

    [SerializeField] private float baseCooldownSeconds = 5f;
    [SerializeField] private float minCooldownSeconds = 1f;
    [SerializeField] private int baseStealAmount = 1;

    public static HackingSystem Instance { get; private set; }

    public bool IsOnCooldown => CooldownRemaining > 0f;
    public float CooldownRemaining { get; private set; }
    public string[] LastResults { get; private set; }
    public string LastMessage { get; private set; } = string.Empty;

    public bool IsWaitingServerResponse { get; private set; }

    private float cooldownSeconds;
    private int stealAmount;
    private int pendingDropAmount;

    // 현재 해킹 대상 playerSlot (서버 연동)
    private byte targetSlot;

    // 마지막으로 제출한 입력 (S_HACK_FAIL 수신 시 Hit/Miss 계산에 사용)
    private bool[] lastSubmittedAttempt;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        cooldownSeconds = baseCooldownSeconds;
        stealAmount = baseStealAmount;
    }

    private void Start()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnHackSuccess  += HandleHackSuccess;
            sc.OnHackFail     += HandleHackFail;
            sc.OnHackedAlert  += HandleHackedAlert;
            sc.OnHacked       += HandleHacked;
        }
    }

    private void OnDestroy()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnHackSuccess  -= HandleHackSuccess;
            sc.OnHackFail     -= HandleHackFail;
            sc.OnHackedAlert  -= HandleHackedAlert;
            sc.OnHacked       -= HandleHacked;
        }
    }

    private void Update()
    {
        if (CooldownRemaining > 0f)
        {
            CooldownRemaining = Mathf.Max(0f, CooldownRemaining - Time.deltaTime);
        }
    }

    // === 증강 효과 훅 ===
    public void ReduceCooldown(float seconds)
    {
        cooldownSeconds = Mathf.Max(minCooldownSeconds, cooldownSeconds - seconds);
    }

    public void AddStealBonus(int amount)
    {
        stealAmount += amount;
    }

    public void OpenHackingPanel()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            HackingPanelView.Instance == null)
        {
            return;
        }

        HackingPanelView.Instance.Open();
    }

    public void PerformPendingDrop()
    {
        if (pendingDropAmount <= 0) return;

        int amount = pendingDropAmount;
        pendingDropAmount = 0;

        if (FileSpawner.Instance == null) return;

        Vector3 dropPos = GetRemoteActorPosition(targetSlot);
        FileSpawner.Instance.SpawnFilesAround(dropPos, amount);
    }

    // 현재 해킹 대상을 playerSlot으로 설정한다.
    public void SetHackTarget(byte victimSlot)
    {
        targetSlot = victimSlot;
    }

    /// <summary>
    /// 해킹 패널에서 '제출' 버튼을 눌렀을 때 호출.
    /// 서버 연동 모드: C_HACK_PASSWORD 를 서버에 전송한다.
    /// 스텁 모드: 기존 로컬 판정.
    /// </summary>
    public bool SubmitAttempt(bool[] attempt)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            LastMessage = "게임이 종료되었습니다.";
            return false;
        }

        if (attempt == null || attempt.Length != PasswordLength)
        {
            LastMessage = "잘못된 암호 입력입니다.";
            return false;
        }

        if (IsOnCooldown)
        {
            LastMessage = $"쿨타임 {CooldownRemaining:0.0}초";
            return false;
        }

        if (IsWaitingServerResponse)
        {
            LastMessage = "서버 응답 대기 중...";
            return false;
        }

        // 스텁(로컬) 모드
        if (ServerClient.Current is StubServerClient)
        {
            return SubmitAttemptLocal(attempt);
        }

        // 서버 연동 모드: C_HACK_PASSWORD (103) [ victimSlot:1 ][ guessedPassword:1 ]
        lastSubmittedAttempt = (bool[])attempt.Clone();
        byte guessedPw = PacketSerializer.PasswordByteFromBits(attempt);
        byte[] payload = PacketSerializer.BuildHackPassword(0, targetSlot, guessedPw);
        ServerClient.Current.SendPacket(PacketType.C_HACK_PASSWORD, payload);
        IsWaitingServerResponse = true;
        LastMessage = "서버 검증 중...";
        return false;
    }

    // ── 서버 응답 핸들러 ────────────────────────────────────────────────────

    // S_HACK_SUCCESS (158): 해킹 성공 — 피해자 파일은 S_HACKED 브로드캐스트로 처리됨
    private void HandleHackSuccess(HackSuccessData data)
    {
        IsWaitingServerResponse = false;
        LastResults = BuildAllHitResults();
        LastMessage = "해킹 성공!";
        HackingPanelView.Instance?.ShowResultThenClose();
    }

    // S_HACK_FAIL (159): 해킹 실패 — 피해자의 실제 암호로 Hit/Miss 계산
    private void HandleHackFail(HackFailData data)
    {
        IsWaitingServerResponse = false;
        CooldownRemaining = cooldownSeconds;

        // 마지막으로 제출했던 입력과 서버가 알려준 정답을 비교
        LastResults = BuildResultsFromAnswer(data.VictimPassword);
        LastMessage = $"해킹 실패: 쿨타임 {cooldownSeconds:0.#}초";

        HackingPanelView.Instance?.ShowResultThenClose();
    }

    // S_HAKCED_ALERT (160): 내가 해킹당하고 있다는 경고 — hackerSlot이 옴
    private void HandleHackedAlert(HackedAlertData data)
    {
        byte hackerSlot = (byte)data.HackerUserId;
        Debug.Log($"[HackingSystem] 해킹 경고! 공격자 슬롯={hackerSlot}");
        HackedAlertOverlay.Show(hackerSlot);
    }

    // S_HACKED (161): 전원에게 브로드캐스트 — victimSlot이 옴
    private void HandleHacked(HackedData data)
    {
        byte victimSlot = (byte)data.HackerUserId; // HackedData 재사용 (victimSlot)
        byte mySlot = GameSession.PlayerSlot;

        Debug.Log($"[HackingSystem] S_HACKED victimSlot={victimSlot}, 내 슬롯={mySlot}");

        if (victimSlot == mySlot)
        {
            // 내가 피해자: 개인정보 파일 1개 월드로 드롭
            DropOneLocalFile();
        }
        else
        {
            // 원격 플레이어가 피해자: 해당 RemotePlayerActor에서 파일 1개 드롭
            DropOneRemotePlayerFile(victimSlot);
        }
    }

    // ── 파일 드롭 로직 ──────────────────────────────────────────────────────

    // S_HACKED: 개인정보 배지 1개 차감 + 인벤토리 파일 전부 월드로 드롭
    private void DropOneLocalFile()
    {
        PlayerData pd = GameManager.Instance?.PlayerData;
        if (pd == null) return;

        // 배지(개인정보 파일) 1개 차감
        pd.AddPersonalFiles(-1);

        Vector3 myPos = Vector3.zero;
        var pa = GameManager.Instance?.LocalPlayerActor;
        if (pa != null) myPos = pa.transform.position;

        if (FileSpawner.Instance != null)
        {
            // 인벤토리 파일이 있으면 데이터를 살려 전부 월드로 쏟아냄
            var inventory = pd.Inventory;
            if (inventory.Count > 0)
            {
                // 스폰 전에 리스트를 복사해둠 (ClearInventory 호출 전)
                var snapshot = new System.Collections.Generic.List<CollectedFile>(inventory);
                pd.ClearInventory();
                FileSpawner.Instance.SpawnInventoryFilesAround(myPos, snapshot);
            }
            else
            {
                // 인벤토리가 없어도 배지 손실을 파일 1개로 시각화
                FileSpawner.Instance.SpawnFilesAround(myPos, 1);
            }
        }

        // 업로드 중이었으면 강제 취소
        DarkWebSystem.Instance?.CancelUpload();

        // 피격 UI 연출
        HackedVictimOverlay.Show();

        Debug.Log($"[HackingSystem] 해킹 피격: 배지 -1, 인벤토리 {pd.InventoryFileCount}개 드롭");

        // 배지가 모두 사라지면 패배 판정
        GameManager.Instance?.EvaluateEndConditions();
    }

    private void DropOneRemotePlayerFile(byte victimSlot)
    {
        if (GameManager.Instance == null) return;

        RemotePlayerActor actor = null;
        foreach (var kv in GameManager.Instance.RemotePlayers)
        {
            if (kv.Value.PlayerSlot == victimSlot)
            {
                actor = kv.Value;
                break;
            }
        }

        if (actor == null) return;

        PlayerData pd = actor.Data;
        pd?.AddPersonalFiles(-1);

        // 인벤토리 스냅샷을 넘기고 비움
        System.Collections.Generic.List<CollectedFile> snapshot = null;
        if (pd != null && pd.InventoryFileCount > 0)
        {
            snapshot = new System.Collections.Generic.List<CollectedFile>(pd.Inventory);
            pd.ClearInventory();
        }

        actor.PlayHackedDrop(snapshot);
        Debug.Log($"[HackingSystem] 원격 슬롯={victimSlot} 배지 -1, 인벤토리 {snapshot?.Count ?? 0}개 드롭");
    }

    // ── 유틸 ──────────────────────────────────────────────────────────────

    private Vector3 GetRemoteActorPosition(byte slot)
    {
        if (GameManager.Instance == null) return Vector3.zero;
        foreach (var kv in GameManager.Instance.RemotePlayers)
        {
            if (kv.Value.PlayerSlot == slot)
                return kv.Value.transform.position;
        }
        return Vector3.zero;
    }

    private static string PasswordBitsString(byte pw)
    {
        var sb = new System.Text.StringBuilder(PasswordLength);
        for (int i = PasswordLength - 1; i >= 0; i--)
            sb.Append((pw >> i & 1) == 1 ? '1' : '0');
        return sb.ToString();
    }

    // ── 로컬(스텁) 판정 ─────────────────────────────────────────────────────

    private bool SubmitAttemptLocal(bool[] attempt)
    {
        PlayerData target = null;
        RemotePlayerActor targetActor = null;
        foreach (var kv in GameManager.Instance.RemotePlayers)
        {
            target = kv.Value.Data;
            targetActor = kv.Value;
            break;
        }

        if (target == null) return false;

        bool[] answer = target.GetPassword();
        LastResults = new string[PasswordLength];
        bool success = true;

        for (int i = 0; i < PasswordLength; i++)
        {
            bool hit = attempt[i] == answer[i];
            LastResults[i] = hit ? "Hit" : "Miss";
            if (!hit) success = false;
        }

        if (success)
        {
            int lockSteal = Mathf.Min(stealAmount, target.PersonalFileCount);

            if (lockSteal > 0 && FileSpawner.Instance != null)
            {
                target.AddPersonalFiles(-lockSteal);
                pendingDropAmount = lockSteal;
                LastMessage = $"해킹 성공: 파일 {lockSteal}개를 탈취했습니다!";
            }
            else
            {
                pendingDropAmount = 0;
                LastMessage = "해킹 성공: 탈취할 파일이 없습니다.";
            }

            target.RandomizePassword();
        }
        else
        {
            CooldownRemaining = cooldownSeconds;
            LastMessage = $"해킹 실패: 쿨타임 {cooldownSeconds:0.#}초";
        }

        return success;
    }

    private string[] BuildAllHitResults()
    {
        string[] r = new string[PasswordLength];
        for (int i = 0; i < PasswordLength; i++) r[i] = "Hit";
        return r;
    }

    private string[] BuildAllMissResults()
    {
        string[] r = new string[PasswordLength];
        for (int i = 0; i < PasswordLength; i++) r[i] = "Miss";
        return r;
    }

    // 서버가 알려준 정답 바이트와 마지막 제출값을 비트 단위로 비교해 Hit/Miss 배열 반환
    private string[] BuildResultsFromAnswer(byte answerByte)
    {
        string[] r = new string[PasswordLength];
        for (int i = 0; i < PasswordLength; i++)
        {
            // 비트 순서: MSB 쪽이 index 0 (PasswordByteFromBits와 동일한 순서)
            int bitIndex = PasswordLength - 1 - i;
            bool answerBit = ((answerByte >> bitIndex) & 1) == 1;
            bool myBit = lastSubmittedAttempt != null ? lastSubmittedAttempt[i] : false;
            r[i] = myBit == answerBit ? "Hit" : "Miss";
        }
        return r;
    }
}
