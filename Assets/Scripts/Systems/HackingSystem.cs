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
            int amount = Mathf.Min(stealAmount, target.PersonalFileCount);
            target.AddPersonalFiles(-amount);
            GameManager.Instance.PlayerData.AddPersonalFiles(amount);
            LastMessage = $"해킹 성공: 개인정보 파일 +{amount}";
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
