using System;

/// <summary>
/// 서버 접속 요청 DTO. 추후 필드를 늘려 그대로 직렬화해 서버에 보낼 수 있다.
/// </summary>
public sealed class ConnectRequest
{
    public string Nickname;
}

public sealed class ConnectResult
{
    public bool Success;
    public string Message;

    public static ConnectResult Ok() => new ConnectResult { Success = true, Message = string.Empty };
    public static ConnectResult Fail(string message) => new ConnectResult { Success = false, Message = message };
}

/// <summary>
/// 서버 통신 추상화. 실제 서버 연동(REST/WebSocket 등)은 이 인터페이스를 구현해 교체한다.
/// 콜백 기반이라 동기 스텁과 비동기 실제 구현을 모두 수용한다.
/// </summary>
public interface IServerClient
{
    void Connect(ConnectRequest request, Action<ConnectResult> onComplete);
}
