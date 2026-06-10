using System.Collections;
using UnityEngine;

public sealed class DownloadSystem : MonoBehaviour
{
    [SerializeField] private float baseDownloadSecondsPerSize = 0.5f;
    [SerializeField] private float minDownloadSecondsPerSize = 0.1f;

    public static DownloadSystem Instance { get; private set; }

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

    private void Start()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnGetFileSuccess += HandleGetFileSuccess;
            sc.OnGetFileFail    += HandleGetFileFail;
        }
    }

    private void OnDestroy()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnGetFileSuccess -= HandleGetFileSuccess;
            sc.OnGetFileFail    -= HandleGetFileFail;
        }
    }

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

        // 스텁 모드: 서버 없이 즉시 로컬 다운로드.
        if (ServerClient.Current is StubServerClient)
        {
            currentFileObject = fileObject;
            CurrentFile = fileObject.File;
            StartCoroutine(DownloadRoutine());
            return true;
        }

        // 서버 연동 모드: C_GET_FILE 전송 후 서버 응답 대기.
        currentFileObject = fileObject;
        CurrentFile = fileObject.File;
        IsDownloading = true;
        Progress = 0f;
        fileObject.gameObject.SetActive(false);

        byte[] payload = PacketSerializer.BuildGetFile(fileObject.ServerId);
        ServerClient.Current.SendPacket(PacketType.C_GET_FILE, payload);
        return true;
    }

    private void HandleGetFileSuccess(GetFileSuccessData data)
    {
        if (currentFileObject == null)
        {
            return;
        }

        if (currentFileObject.ServerId != 0 && currentFileObject.ServerId != data.FileId)
        {
            return;
        }

        StartCoroutine(DownloadRoutine());
    }

    private void HandleGetFileFail(GetFileFailData data)
    {
        if (currentFileObject == null)
        {
            return;
        }

        if (currentFileObject.ServerId != 0 && currentFileObject.ServerId != data.FileId)
        {
            return;
        }

        FileObject fo = currentFileObject;
        int takenBySlot = (int)data.OwnerUserId;

        currentFileObject = null;
        CurrentFile = null;
        Progress = 0f;
        IsDownloading = false;

        // 선점한 플레이어 폴더로 흡수 모션 재생.
        fo.gameObject.SetActive(true);
        fo.SetClaimed(false);

        RemotePlayerActor actor = GameManager.Instance != null
            ? GameManager.Instance.RemotePlayers.TryGetValue(takenBySlot, out RemotePlayerActor a) ? a : null
            : null;

        if (actor != null)
        {
            actor.AnimateFileAbsorb(fo);
        }
        else
        {
            Destroy(fo.gameObject);
        }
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
            if (currentFileObject.ServerId != 0)
            {
                FileSpawner.Instance?.UnregisterFile(currentFileObject.ServerId);
            }

            Destroy(currentFileObject.gameObject);
        }

        currentFileObject = null;
        CurrentFile = null;
        Progress = 0f;
        IsDownloading = false;
    }
}
