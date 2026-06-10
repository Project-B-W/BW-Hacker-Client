using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 30ms(약 33fps)마다 내 커서 월드 좌표를 C_CURSOR(105)로 서버에 전송하고,
/// 다른 플레이어의 S_PLAYER_INFO(153)를 받아 원격 커서를 화면에 표시한다.
/// GameManager 오브젝트에 부착한다.
/// </summary>
public sealed class CursorSyncSystem : MonoBehaviour
{
    private const float SendIntervalSeconds = 0.03f;   // 30ms
    private const int MaxPlayers = 4;

    private float sendElapsed;
    private Camera mainCamera;

    // 원격 플레이어 커서 오브젝트 (slot 1~4, index = slot-1)
    private readonly GameObject[] remoteCursors = new GameObject[MaxPlayers];

    private void Start()
    {
        mainCamera = Camera.main;

        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnPlayerInfo += HandlePlayerInfo;
        }

        CreateRemoteCursors();
    }

    private void OnDestroy()
    {
        IServerClient sc = ServerClient.Current;
        if (sc != null)
        {
            sc.OnPlayerInfo -= HandlePlayerInfo;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (ServerClient.Current is StubServerClient || !ServerClient.Current.IsConnected)
        {
            return;
        }

        sendElapsed += Time.unscaledDeltaTime;
        if (sendElapsed < SendIntervalSeconds)
        {
            return;
        }

        sendElapsed = 0f;
        SendCursorPosition();
    }

    private void SendCursorPosition()
    {
        if (Mouse.current == null || mainCamera == null)
        {
            return;
        }

        Vector2 screen = Mouse.current.position.ReadValue();
        Vector3 world = mainCamera.ScreenToWorldPoint(screen);

        byte[] payload = PacketSerializer.BuildCursor(world.x, world.y);
        ServerClient.Current.SendPacket(PacketType.C_CURSOR, payload);
    }

    // 다른 플레이어의 커서 위치를 수신해 원격 커서 오브젝트를 이동시킨다.
    private void HandlePlayerInfo(PlayerInfoData data)
    {
        if (data.PlayerSlot < 1 || data.PlayerSlot > MaxPlayers)
        {
            return;
        }

        // 내 슬롯은 표시하지 않는다.
        if (data.PlayerSlot == GameSession.PlayerSlot)
        {
            return;
        }

        int idx = data.PlayerSlot - 1;
        if (remoteCursors[idx] == null)
        {
            return;
        }

        remoteCursors[idx].transform.position = new Vector3(data.X, data.Y, 0f);
        remoteCursors[idx].SetActive(true);
    }

    private void CreateRemoteCursors()
    {
        for (int i = 0; i < MaxPlayers; i++)
        {
            int slot = i + 1;
            var go = new GameObject($"RemoteCursor_Slot{slot}");
            go.SetActive(false);

            // 폴더 색상과 동일하게 맞춰 어느 플레이어의 커서인지 바로 알 수 있다.
            Color color = PlayerSlotLayout.GetColor(slot);
            color.a = 0.85f;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = RuntimeSpriteFactory.GetCircleSprite();
            sr.color = color;
            sr.sortingOrder = 50;
            go.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

            remoteCursors[i] = go;
        }
    }
}
