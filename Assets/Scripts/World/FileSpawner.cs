using System.Collections.Generic;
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

        int value = Random.Range(MinFileValue, MaxFileValue + 1);
        int size = Random.Range(MinFileSize, MaxFileSize + 1);
        string fileName = FileNames[Random.Range(0, FileNames.Length)];
        string risk = Risks[Random.Range(0, Risks.Length)];
        var file = new CollectedFile(fileName, risk, value, size);

        var fileObject = new GameObject("File");
        fileObject.transform.SetParent(transform, false);
        fileObject.transform.localPosition = GetRandomSpawnPosition();

        Sprite sprite = spritePool != null ? spritePool.GetRandom() : null;

        FileObject fileComponent = fileObject.AddComponent<FileObject>();
        fileComponent.Initialize(file, sprite);

        spawnedFiles.Add(fileComponent);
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
