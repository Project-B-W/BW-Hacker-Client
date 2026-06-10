using System;
using UnityEngine;

/// <summary>
/// 실제 UDP 게임 서버와 통신하는 <see cref="IServerClient"/> 구현.
/// </summary>
public sealed class UdpServerClient : IServerClient
{
    private readonly UdpGameClient client = new UdpGameClient();
    private Action<ConnectResult> pendingLoginCallback;

    public ulong UserId => client.SessionId;
    public bool IsConnected => client.IsConnected;

    // 로비
    public event Action<MatchSuccessData> OnMatchSuccess;

    // 파일
    public event Action<FileInfoData> OnFileInfo;
    public event Action<GetFileSuccessData> OnGetFileSuccess;
    public event Action<GetFileFailData> OnGetFileFail;
    public event Action<OtherPlayerGetFileData> OnOtherPlayerGetFile;

    // 해킹
    public event Action<HackSuccessData> OnHackSuccess;
    public event Action<HackFailData> OnHackFail;
    public event Action<HackedAlertData> OnHackedAlert;
    public event Action<HackedData> OnHacked;

    // 커서 동기화
    public event Action<PlayerInfoData> OnPlayerInfo;

    // 게임 종료 / 탈락
    public event Action<LoseData> OnLose;
    public event Action<PlayerEliminatedData> OnPlayerEliminated;

    public UdpServerClient()
    {
        client.LoginCompleted  += HandleLoginCompleted;
        client.MatchCompleted  += match => OnMatchSuccess?.Invoke(match);
        client.FileInfoReceived          += d => OnFileInfo?.Invoke(d);
        client.GetFileSuccessReceived    += d => OnGetFileSuccess?.Invoke(d);
        client.GetFileFailReceived       += d => OnGetFileFail?.Invoke(d);
        client.OtherPlayerGetFileReceived += d => OnOtherPlayerGetFile?.Invoke(d);
        client.HackSuccessReceived       += d => OnHackSuccess?.Invoke(d);
        client.HackFailReceived          += d => OnHackFail?.Invoke(d);
        client.HackedAlertReceived       += d => OnHackedAlert?.Invoke(d);
        client.HackedReceived            += d => OnHacked?.Invoke(d);
        client.PlayerInfoReceived        += d => OnPlayerInfo?.Invoke(d);
        client.LoseReceived                  += d => OnLose?.Invoke(d);
        client.PlayerEliminatedReceived      += d => OnPlayerEliminated?.Invoke(d);
    }

    public void Connect(ConnectRequest request, Action<ConnectResult> onComplete)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Nickname))
        {
            onComplete?.Invoke(ConnectResult.Fail("닉네임을 입력하세요."));
            return;
        }

        if (pendingLoginCallback != null)
        {
            onComplete?.Invoke(ConnectResult.Fail("이미 접속 중입니다."));
            return;
        }

        string host = string.IsNullOrWhiteSpace(request.Host) ? UdpGameClient.DefaultHost : request.Host.Trim();
        ushort port = request.Port == 0 ? UdpGameClient.DefaultPort : request.Port;

        if (!client.Connect(host, port))
        {
            onComplete?.Invoke(ConnectResult.Fail($"서버({host}:{port})에 연결할 수 없습니다."));
            return;
        }

        pendingLoginCallback = onComplete;
        client.SendLogin();
    }

    public void Disconnect()
    {
        pendingLoginCallback = null;
        client.Disconnect();
    }

    public void SendPacket(PacketType type, byte[] payload = null)
    {
        client.SendPacket(type, payload);
    }

    private void HandleLoginCompleted(ConnectResult result)
    {
        Action<ConnectResult> callback = pendingLoginCallback;
        pendingLoginCallback = null;
        callback?.Invoke(result);
    }
}
