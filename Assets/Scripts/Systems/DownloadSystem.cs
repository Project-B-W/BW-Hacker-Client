using System.Collections;
using UnityEngine;

public sealed class DownloadSystem : MonoBehaviour
{
    [SerializeField] private float baseDownloadSecondsPerSize = 0.5f;
    [SerializeField] private float minDownloadSecondsPerSize = 0.1f;

    public static DownloadSystem Instance { get; private set; }

    // 증강으로 조정되는 런타임 값(작을수록 빠름).
    private float downloadSecondsPerSize;

    public bool IsDownloading { get; private set; }

    public float Progress { get; private set; }

    public CollectedFile CurrentFile { get; private set; }

    private FileObject currentFileObject;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        downloadSecondsPerSize = baseDownloadSecondsPerSize;
    }

    // === 증강 효과 훅 === multiplier < 1 이면 다운로드가 빨라진다.
    public void ApplySpeedMultiplier(float multiplier)
    {
        downloadSecondsPerSize = Mathf.Max(minDownloadSecondsPerSize, downloadSecondsPerSize * multiplier);
    }

    public bool TryStartDownload(FileObject fileObject)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            IsDownloading ||
            fileObject == null ||
            fileObject.File == null)
        {
            return false;
        }

        currentFileObject = fileObject;
        CurrentFile = fileObject.File;
        StartCoroutine(DownloadRoutine());
        return true;
    }

    private IEnumerator DownloadRoutine()
    {
        IsDownloading = true;
        Progress = 0f;

        float duration = CurrentFile.Size * downloadSecondsPerSize;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            Progress = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        CompleteDownload();
    }

    private void CompleteDownload()
    {
        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.AddFile(CurrentFile);
        }

        if (currentFileObject != null)
        {
            Destroy(currentFileObject.gameObject);
        }

        currentFileObject = null;
        CurrentFile = null;
        Progress = 0f;
        IsDownloading = false;
    }
}
