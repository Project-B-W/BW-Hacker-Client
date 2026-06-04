using UnityEngine;

public sealed class HackingSystem : MonoBehaviour
{
    private const int PasswordLength = 5;
    private const float CooldownSeconds = 5f;

    public static HackingSystem Instance { get; private set; }

    public bool IsOnCooldown => CooldownRemaining > 0f;

    public float CooldownRemaining { get; private set; }

    public string[] LastResults { get; private set; }

    public string LastMessage { get; private set; } = string.Empty;

    private readonly bool[] password = new bool[PasswordLength];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        GeneratePassword();
    }

    private void Update()
    {
        if (CooldownRemaining <= 0f)
        {
            return;
        }

        CooldownRemaining = Mathf.Max(0f, CooldownRemaining - Time.deltaTime);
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

        LastResults = new string[PasswordLength];
        bool success = true;

        for (int i = 0; i < PasswordLength; i++)
        {
            bool isHit = attempt[i] == password[i];
            LastResults[i] = isHit ? "Hit" : "Miss";

            if (!isHit)
            {
                success = false;
            }
        }

        if (success)
        {
            GameManager.Instance.DummyPlayerData.AddPersonalFiles(-1);
            GameManager.Instance.PlayerData.AddPersonalFiles(1);
            LastMessage = "해킹 성공: 개인정보 파일 +1";
            GeneratePassword();
        }
        else
        {
            CooldownRemaining = CooldownSeconds;
            LastMessage = "해킹 실패: 쿨타임 5초";
        }

        return success;
    }

    private void GeneratePassword()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            password[i] = Random.value >= 0.5f;
        }

        LastResults = null;
    }
}
