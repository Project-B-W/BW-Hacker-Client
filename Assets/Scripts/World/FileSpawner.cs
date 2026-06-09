using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public sealed class FileSpawner : MonoBehaviour
{
    private const int MinFileValue = 5;
    private const int MaxFileValue = 10;
    private const int MinFileSize = 1;
    private const int MaxFileSize = 3;

    private static readonly string[] FileNames =
    {
        "personal_data.zip",
        "password_note.txt",
        "client_list.csv",
        "account_backup.dat",
        "secret_photo.png",
        "access_token.key",
        "tax_report.pdf",
        "mail_archive.eml",
        "browser_cookie.db",
        "server_config.ini"
    };

    private static readonly string[] Risks =
    {
        "낮음",
        "보통",
        "높음",
        "치명적"
    };

    [SerializeField] private float spawnIntervalSeconds = 3f;
    [SerializeField] private int maxFileCount = 10;
    [SerializeField] private Vector2 spawnMin = new Vector2(-7.5f, -3f);
    [SerializeField] private Vector2 spawnMax = new Vector2(7.5f, 3f);
    [SerializeField] private FileSpritePool spritePool;

    private readonly List<FileObject> spawnedFiles = new List<FileObject>();
    private float elapsedSeconds;

    public static FileSpawner Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        elapsedSeconds += Time.deltaTime;

        if (elapsedSeconds < spawnIntervalSeconds)
        {
            return;
        }

        elapsedSeconds = 0f;
        TrySpawnFile();
    }

    private void TrySpawnFile()
    {
        RemoveMissingFiles();

        if (spawnedFiles.Count >= maxFileCount)
        {
            return;
        }

        SpawnFileAt(GetRandomSpawnPosition());
    }

    // 해킹 성공 시 더미가 '뱉어낸' 파일을 월드 중심점 주변에 흩뿌린다.
    // 앰비언트 상한(maxFileCount)과 무관하게 즉시 생성하는 이벤트성 스폰.
    public void SpawnFilesAround(Vector3 worldCenter, int count, float radius = 1.2f)
    {
        if (count <= 0)
        {
            return;
        }

        RemoveMissingFiles();

        Vector3 localCenter = transform.InverseTransformPoint(worldCenter);

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            float x = Mathf.Clamp(localCenter.x + offset.x, spawnMin.x, spawnMax.x);
            float y = Mathf.Clamp(localCenter.y + offset.y, spawnMin.y, spawnMax.y);
            Vector3 target = new Vector3(x, y, 0f);
            FileObject file = SpawnFileAt(target);
            AnimateBurst(file.transform, localCenter, target, i);
        }
    }

    // 더미 중심에서 목표 지점으로 튀어나오는 연출: 0 → 본래 크기로 팝(OutBack),
    // 살짝 오버슈트하며 이동(OutBack), 한 바퀴 회전 후 정렬. 인덱스마다 살짝 지연해 폭발하듯 퍼진다.
    private static void AnimateBurst(Transform target, Vector3 fromLocal, Vector3 toLocal, int index)
    {
        Vector3 finalScale = target.localScale;
        target.localPosition = fromLocal;
        target.localScale = Vector3.zero;

        float delay = index * 0.04f;

        target.DOLocalMove(toLocal, 0.55f).SetDelay(delay).SetEase(Ease.OutBack);
        target.DOScale(finalScale, 0.4f).SetDelay(delay).SetEase(Ease.OutBack);
        target.DOLocalRotate(new Vector3(0f, 0f, 360f), 0.55f, RotateMode.FastBeyond360)
            .SetDelay(delay)
            .SetEase(Ease.OutCubic);
    }

    private FileObject SpawnFileAt(Vector3 localPosition)
    {
        int value = Random.Range(MinFileValue, MaxFileValue + 1);
        int size = Random.Range(MinFileSize, MaxFileSize + 1);
        string fileName = FileNames[Random.Range(0, FileNames.Length)];
        string risk = Risks[Random.Range(0, Risks.Length)];
        var file = new CollectedFile(fileName, risk, value, size);

        var fileObject = new GameObject("File");
        fileObject.transform.SetParent(transform, false);
        fileObject.transform.localPosition = localPosition;

        Sprite sprite = spritePool != null ? spritePool.GetRandom() : null;

        FileObject fileComponent = fileObject.AddComponent<FileObject>();
        fileComponent.Initialize(file, sprite);

        spawnedFiles.Add(fileComponent);
        return fileComponent;
    }

    private void RemoveMissingFiles()
    {
        for (int i = spawnedFiles.Count - 1; i >= 0; i--)
        {
            if (spawnedFiles[i] == null)
            {
                spawnedFiles.RemoveAt(i);
            }
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(spawnMin.x, spawnMax.x);
        float y = Random.Range(spawnMin.y, spawnMax.y);
        return new Vector3(x, y, 0f);
    }
}
