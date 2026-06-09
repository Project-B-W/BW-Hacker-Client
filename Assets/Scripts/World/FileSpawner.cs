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
    // 화면 우측 UI(폴더 패널)가 가리는 가로 비율. 이 영역에는 파일을 생성하지 않는다.
    [SerializeField, Range(0f, 0.6f)] private float rightUiReservedFraction = 0.25f;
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
        float maxLocalX = EffectiveMaxLocalX();

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            float x = Mathf.Clamp(localCenter.x + offset.x, spawnMin.x, maxLocalX);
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

    // 더미가 가장 가까운 월드 파일을 '가져갈' 수 있도록 목록에서 빼서 넘겨준다.
    // 목록에서 제거하므로 더 이상 앰비언트 카운트나 플레이어 다운로드 대상이 아니다.
    public FileObject TakeNearestFile(Vector3 worldPosition)
    {
        RemoveMissingFiles();

        int bestIndex = -1;
        float bestSqr = float.MaxValue;
        for (int i = 0; i < spawnedFiles.Count; i++)
        {
            FileObject file = spawnedFiles[i];
            if (file == null || file.IsClaimed)
            {
                // 플레이어가 드래그/다운로드 중인 파일은 가로채지 않는다.
                continue;
            }

            float sqr = ((Vector2)file.transform.position - (Vector2)worldPosition).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                bestIndex = i;
            }
        }

        if (bestIndex < 0)
        {
            return null;
        }

        FileObject nearest = spawnedFiles[bestIndex];
        spawnedFiles.RemoveAt(bestIndex);
        return nearest;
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
        float x = Random.Range(spawnMin.x, EffectiveMaxLocalX());
        float y = Random.Range(spawnMin.y, spawnMax.y);
        return new Vector3(x, y, 0f);
    }

    // 우측 UI 영역을 제외한 실제 스폰 가능한 오른쪽 경계(로컬 X)를 카메라 기준으로 계산한다.
    private float EffectiveMaxLocalX()
    {
        Camera cam = Camera.main;
        if (cam == null || rightUiReservedFraction <= 0f)
        {
            return spawnMax.x;
        }

        float allowedFraction = Mathf.Clamp01(1f - rightUiReservedFraction);
        float depth = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector3 worldEdge = cam.ScreenToWorldPoint(new Vector3(cam.pixelWidth * allowedFraction, cam.pixelHeight * 0.5f, depth));
        float localEdgeX = transform.InverseTransformPoint(worldEdge).x;
        return Mathf.Clamp(localEdgeX, spawnMin.x, spawnMax.x);
    }
}
