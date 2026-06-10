using System.Collections;
using UnityEngine;

public sealed class DarkWebSystem : MonoBehaviour
{
    // 가치 1당 대기 시간 기준 (초). 총 가치 × 이 값이 실제 대기 시간.
    private const float SecondsPerValue = 0.06f;
    // 최소/최대 대기 시간
    private const float MinUploadSeconds = 1f;
    private const float MaxUploadSeconds = 8f;

    public static DarkWebSystem Instance { get; private set; }

    // 업로드 진행 상태 (0~1), -1이면 대기 중 아님
    public float UploadProgress { get; private set; } = -1f;
    public bool IsUploading => UploadProgress >= 0f;

    private float scoreMultiplier = 1f;
    private Coroutine uploadCoroutine;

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

    // 업로드 시작 — 이미 진행 중이면 무시
    public void UploadHeldFiles()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            InventorySystem.Instance == null)
        {
            return;
        }

        if (IsUploading) return;

        int rawScore = InventorySystem.Instance.GetHeldValue();
        if (rawScore <= 0) return;

        float waitSeconds = Mathf.Clamp(rawScore * SecondsPerValue, MinUploadSeconds, MaxUploadSeconds);
        uploadCoroutine = StartCoroutine(UploadRoutine(rawScore, waitSeconds));
    }

    // 해킹 피격 등 외부에서 강제 취소
    public void CancelUpload()
    {
        if (!IsUploading) return;

        if (uploadCoroutine != null)
        {
            StopCoroutine(uploadCoroutine);
            uploadCoroutine = null;
        }

        UploadProgress = -1f;
        Debug.Log("[DarkWebSystem] 업로드 취소됨");
    }

    private IEnumerator UploadRoutine(int rawScore, float duration)
    {
        UploadProgress = 0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            UploadProgress = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        UploadProgress = -1f;
        uploadCoroutine = null;

        // 실제 파일 소비 및 점수 반영
        int consumed = InventorySystem.Instance.UploadAllFiles();
        int score = Mathf.RoundToInt(consumed * scoreMultiplier);

        if (score > 0)
        {
            GameManager.Instance.PlayerData.AddDarkWebScore(score);
            GameManager.Instance.EvaluateEndConditions();
            Debug.Log($"[DarkWebSystem] 업로드 완료: +{score} 다크웹 점수");
        }
    }
}
