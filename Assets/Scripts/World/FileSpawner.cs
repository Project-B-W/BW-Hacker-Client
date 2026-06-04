using System.Collections.Generic;
using UnityEngine;

public sealed class FileSpawner : MonoBehaviour
{
    private const int MinFileValue = 5;
    private const int MaxFileValue = 10;
    private const int MinFileSize = 1;
    private const int MaxFileSize = 3;

    [SerializeField] private float spawnIntervalSeconds = 3f;
    [SerializeField] private int maxFileCount = 10;
    [SerializeField] private Vector2 spawnMin = new Vector2(-7.5f, -3f);
    [SerializeField] private Vector2 spawnMax = new Vector2(7.5f, 3f);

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
        var file = new CollectedFile(value, size);

        var fileObject = new GameObject("File");
        fileObject.transform.SetParent(transform, false);
        fileObject.transform.localPosition = GetRandomSpawnPosition();

        FileObject fileComponent = fileObject.AddComponent<FileObject>();
        fileComponent.Initialize(file);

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
