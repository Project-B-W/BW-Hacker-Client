using System;
using UnityEngine;

/// <summary>
/// 실제 서버가 없을 때 쓰는 스텁. 인터페이스를 만족하지만 아무것도 보내지 않는다.
/// </summary>
public sealed class StubServerClient : IServerClient
{
    public ulong UserId => 1;
    public bool IsConnected => true;

#pragma warning disable CS0067
    public event Action<MatchSuccessData> OnMatchSuccess;
    public event Action<FileInfoData> OnFileInfo;
    public event Action<GetFileSuccessData> OnGetFileSuccess;
    public event Action<GetFileFailData> OnGetFileFail;
    public event Action<OtherPlayerGetFileData> OnOtherPlayerGetFile;
    public event Action<HackSuccessData> OnHackSuccess;
    public event Action<HackFailData> OnHackFail;
    public event Action<HackedAlertData> OnHackedAlert;
    public event Action<HackedData> OnHacked;
    public event Action<PlayerInfoData> OnPlayerInfo;
    public event Action<LoseData> OnLose;
    public event Action<PlayerEliminatedData> OnPlayerEliminated;
#pragma warning restore CS0067

    public void Disconnect() { }

    public void SendPacket(PacketType type, byte[] payload = null)
    {
        Debug.Log($"[StubServerClient] SendPacket {type} (stub)");
    }

    public void Connect(ConnectRequest request, Action<ConnectResult> onComplete)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Nickname))
        {
            onComplete?.Invoke(ConnectResult.Fail("닉네임을 입력하세요."));
            return;
        }

        Debug.Log($"[StubServerClient] connect 요청 전송: nickname='{request.Nickname}'");
        onComplete?.Invoke(ConnectResult.Ok());
    }
}
