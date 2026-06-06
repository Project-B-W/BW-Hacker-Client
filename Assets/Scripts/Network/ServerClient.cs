/// <summary>
/// 현재 사용할 <see cref="IServerClient"/> 제공자. 기본은 로컬 스텁이며,
/// 실제 서버 클라이언트가 생기면 <see cref="Current"/>에 주입해 교체한다.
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
                current = new StubServerClient();
            }

            return current;
        }
        set => current = value;
    }
}
