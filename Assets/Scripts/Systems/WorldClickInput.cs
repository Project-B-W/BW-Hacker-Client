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
            (InitialPasswordSetupView.Instance != null && InitialPasswordSetupView.Instance.IsOpen) ||
            (NotARobotChallengeView.Instance != null && NotARobotChallengeView.Instance.IsOpen);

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
            if (hits[i].TryGetComponent(out RemotePlayerActor remotePlayer))
            {
                remotePlayer.HandleClick();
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
            // 다운로드로 이어지면 완료(파괴)될 때까지 점유 유지.
            return;
        }

        // 플레이어에게 안 들어갔으면 점유 해제 — 더미가 다시 노릴 수 있다.
        fileToDrop.SetClaimed(false);
    }

    private void BeginDrag(FileObject fileObject)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            fileObject == null ||
            fileObject.File == null ||
            DownloadSystem.Instance == null ||
            DownloadSystem.Instance.IsBusy)
        {
            return;
        }

        draggedFile = fileObject;
        draggedFileStartPosition = fileObject.transform.position;
        draggedFile.SetDragging(true);
        draggedFile.SetClaimed(true);
    }

    private void CancelDrag()
    {
        if (draggedFile == null)
        {
            return;
        }

        draggedFile.transform.position = draggedFileStartPosition;
        draggedFile.SetDragging(false);
        draggedFile.SetClaimed(false);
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
