using System;
using UnityEngine;

/// <summary>
/// 실제 서버가 없을 때 쓰는 스텁. 닉네임을 로그로 "전송"하고 즉시 성공을 반환한다.
/// 실제 연동 시 이 클래스만 교체하면 된다.
/// </summary>
public sealed class StubServerClient : IServerClient
{
    public void Connect(ConnectRequest request, Action<ConnectResult> onComplete)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Nickname))
        {
            onComplete?.Invoke(ConnectResult.Fail("닉네임을 입력하세요."));
            return;
        }

        // TODO: 실제 서버 전송 위치. 지금은 로컬 스텁.
        Debug.Log($"[StubServerClient] connect 요청 전송: nickname='{request.Nickname}'");
        onComplete?.Invoke(ConnectResult.Ok());
    }
}
