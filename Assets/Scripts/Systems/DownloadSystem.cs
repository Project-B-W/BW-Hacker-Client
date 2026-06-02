using System.Collections;
using UnityEngine;

public sealed class DownloadSystem : MonoBehaviour
{
    private const float DownloadSecondsPerSize = 0.5f;

    public static DownloadSystem Instance { get; private set; }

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

        float duration = CurrentFile.Size * DownloadSecondsPerSize;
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
