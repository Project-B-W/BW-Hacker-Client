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

    // 증강으로 조정되는 런타임 값.
    private float cooldownSeconds;
    private int stealAmount;

    // 해킹 성공 후 패널이 닫히면 월드로 뱉어낼 파일 수(연출 타이밍 분리용).
    private int pendingDropAmount;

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

    private void Update()
    {
        if (CooldownRemaining <= 0f)
        {
            return;
        }

        CooldownRemaining = Mathf.Max(0f, CooldownRemaining - Time.deltaTime);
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

    // 해킹 패널이 닫히는 연출이 끝난 뒤 호출된다. 더미 위치에서 파일이 터져 나오고
    // 더미가 피격 반응(흔들림)을 재생한다.
    public void PerformPendingDrop()
    {
        if (pendingDropAmount <= 0)
        {
            return;
        }

        int amount = pendingDropAmount;
        pendingDropAmount = 0;

        if (FileSpawner.Instance == null || DummyPlayerActor.Instance == null)
        {
            return;
        }

        DummyPlayerActor.Instance.PlayHackedReaction();
        FileSpawner.Instance.SpawnFilesAround(DummyPlayerActor.Instance.transform.position, amount);
    }

    public bool SubmitAttempt(bool[] attempt)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            LastMessage = "게임이 종료되었습니다.";
            return false;
        }

        PlayerData target = GameManager.Instance.DummyPlayerData;

        if (target == null || attempt == null || attempt.Length != PasswordLength)
        {
            LastMessage = "잘못된 암호 입력입니다.";
            return false;
        }

        if (IsOnCooldown)
        {
            LastMessage = $"쿨타임 {CooldownRemaining:0.0}초";
            return false;
        }

        bool[] answer = target.GetPassword();
        LastResults = new string[PasswordLength];
        bool success = true;

        for (int i = 0; i < PasswordLength; i++)
        {
            bool isHit = attempt[i] == answer[i];
            LastResults[i] = isHit ? "Hit" : "Miss";

            if (!isHit)
            {
                success = false;
            }
        }

        if (success)
        {
            // 자물쇠(개인정보 목숨) 일부 + 더미가 모아둔 일반 파일 전부가 전리품이 된다.
            int lockSteal = Mathf.Min(stealAmount, target.PersonalFileCount);
            int stash = DummyPlayerActor.Instance != null ? DummyPlayerActor.Instance.CollectedFiles : 0;
            int total = lockSteal + stash;
            bool canDrop = total > 0 && FileSpawner.Instance != null && DummyPlayerActor.Instance != null;

            if (canDrop)
            {
                // 데이터상 더미는 즉시 잃지만, 월드로 '뱉어내는' 연출은
                // 패널이 닫힌 뒤(PerformPendingDrop)로 미뤄 순서를 보장한다.
                target.AddPersonalFiles(-lockSteal);
                DummyPlayerActor.Instance.ClearCollectedFiles();
                pendingDropAmount = total;
                LastMessage = $"해킹 성공: 더미가 파일 {total}개를 뱉어냈습니다!";
            }
            else
            {
                pendingDropAmount = 0;
                LastMessage = "해킹 성공: 더미가 뱉어낼 파일이 없습니다.";
            }

            // 해킹당한 더미는 암호를 새로 바꾼다.
            target.RandomizePassword();
        }
        else
        {
            CooldownRemaining = cooldownSeconds;
            LastMessage = $"해킹 실패: 쿨타임 {cooldownSeconds:0.#}초";
        }

        return success;
    }
}
