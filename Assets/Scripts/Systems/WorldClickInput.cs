using UnityEngine;
using UnityEngine.InputSystem;

public sealed class WorldClickInput : MonoBehaviour
{
    [SerializeField] private bool logClicks;
    [SerializeField] private float clickRadius = 0.25f;
    [SerializeField] private float dropRadius = 0.45f;

    private Camera mainCamera;
    private FileObject draggedFile;
    private Vector3 draggedFileStartPosition;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        bool modalOpen =
            (HackingPanelView.Instance != null && HackingPanelView.Instance.IsOpen) ||
            (InitialPasswordSetupView.Instance != null && InitialPasswordSetupView.Instance.IsOpen);

        if (modalOpen)
        {
            CancelDrag();
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandlePointerDown(worldPosition);
        }

        if (draggedFile != null && Mouse.current.leftButton.isPressed)
        {
            draggedFile.transform.position = worldPosition;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            HandlePointerUp(worldPosition);
        }
    }

    private void HandlePointerDown(Vector3 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, clickRadius);

        if (logClicks)
        {
            Debug.Log($"World click at {worldPosition}, radius: {clickRadius}, hits: {hits.Length}");
        }

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out FileObject fileObject))
            {
                BeginDrag(fileObject);
                return;
            }
        }

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out DummyPlayerActor dummyPlayerActor))
            {
                dummyPlayerActor.HandleClick();
                return;
            }
        }

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out SystemObject systemObject))
            {
                systemObject.HandleClick();
                return;
            }
        }
    }

    private void HandlePointerUp(Vector3 worldPosition)
    {
        if (draggedFile == null)
        {
            return;
        }

        FileObject fileToDrop = draggedFile;
        draggedFile = null;
        fileToDrop.SetDragging(false);

        if (IsOverPlayer(worldPosition) &&
            DownloadSystem.Instance != null &&
            DownloadSystem.Instance.TryStartDownload(fileToDrop))
        {
            return;
        }
    }

    private void BeginDrag(FileObject fileObject)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            fileObject == null ||
            fileObject.File == null ||
            DownloadSystem.Instance == null ||
            DownloadSystem.Instance.IsDownloading)
        {
            return;
        }

        draggedFile = fileObject;
        draggedFileStartPosition = fileObject.transform.position;
        draggedFile.SetDragging(true);
    }

    private void CancelDrag()
    {
        if (draggedFile == null)
        {
            return;
        }

        draggedFile.transform.position = draggedFileStartPosition;
        draggedFile.SetDragging(false);
        draggedFile = null;
    }

    private bool IsOverPlayer(Vector3 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, dropRadius);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out PlayerActor _))
            {
                return true;
            }
        }

        return false;
    }
}
