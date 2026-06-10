/// <summary>
/// 현재 사용할 <see cref="IServerClient"/> 제공자.
/// 기본은 UDP 서버 클라이언트이며, 오프라인 테스트 시 <see cref="StubServerClient"/>로 교체할 수 있다.
/// </summary>
public static class ServerClient
{
    private static IServerClient current;

    public static IServerClient Current
    {
        get
        {
            if (current == null)
            {
                current = new UdpServerClient();
            }

            return current;
        }
        set => current = value;
    }
}
