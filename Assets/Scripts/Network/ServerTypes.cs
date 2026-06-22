using System;

/// <summary>
/// 서버 접속 요청 DTO.
/// </summary>
public sealed class ConnectRequest
{
    public string Nickname;
    public string Host = UdpGameClient.DefaultHost;
    public ushort Port = UdpGameClient.DefaultPort;
}

public sealed class ConnectResult
{
    public bool Success;
    public string Message;

    public static ConnectResult Ok() => new ConnectResult { Success = true, Message = string.Empty };
    public static ConnectResult Fail(string message) => new ConnectResult { Success = false, Message = message };
}

/// <summary>
/// S_MATCH_SUCCESS(152) 수신 데이터.
/// </summary>
public sealed class MatchSuccessData
{
    public uint RoomId;
    public byte PlayerSlot;
    public bool[] Password;
}

// ── 인게임 수신 이벤트 DTO ───────────────────────────────────────────────────

public sealed class FileInfoData
{
    public uint FileId;
    public byte FileSize;
    public ushort FileValue;
}

public sealed class GetFileSuccessData
{
    public uint FileId;
    public uint NewScore;
}

public sealed class GetFileFailData
{
    public uint FileId;
    public ulong OwnerUserId;
}

public sealed class OtherPlayerGetFileData
{
    public uint FileId;
    public ulong UserId;
}

public sealed class HackSuccessData
{
    public ulong VictimUserId;
}

public sealed class HackFailData
{
    public byte VictimPassword; // 피해자의 현재 암호 (힌트)
}

public sealed class HackedAlertData
{
    public ulong HackerUserId;
}

public sealed class HackedData
{
    public ulong HackerUserId;
}

public sealed class LoseData
{
    public ulong WinnerUserId;
}

public sealed class PlayerEliminatedData
{
    public byte EliminatedSlot;
}

/// <summary>
/// S_PLAYER_INFO(153) — 다른 플레이어의 커서 위치.
/// </summary>
public sealed class PlayerInfoData
{
    public byte PlayerSlot;
    public float X;
    public float Y;
}

/// <summary>
/// 서버 통신 추상화. UDP 구현은 <see cref="UdpServerClient"/>.
/// </summary>
public interface IServerClient
{
    ulong UserId { get; }
    bool IsConnected { get; }

    void Connect(ConnectRequest request, Action<ConnectResult> onComplete);
    void Disconnect();
    void SendPacket(PacketType type, byte[] payload = null);

    // 로비
    event Action<MatchSuccessData> OnMatchSuccess;

    // 파일
    event Action<FileInfoData> OnFileInfo;
    event Action<GetFileSuccessData> OnGetFileSuccess;
    event Action<GetFileFailData> OnGetFileFail;
    event Action<OtherPlayerGetFileData> OnOtherPlayerGetFile;

    // 해킹
    event Action<HackSuccessData> OnHackSuccess;
    event Action<HackFailData> OnHackFail;
    event Action<HackedAlertData> OnHackedAlert;
    event Action<HackedData> OnHacked;

    // 커서 동기화
    event Action<PlayerInfoData> OnPlayerInfo;

    // 게임 종료
    event Action<LoseData> OnLose;

    // 탈락
    event Action<PlayerEliminatedData> OnPlayerEliminated;
}
