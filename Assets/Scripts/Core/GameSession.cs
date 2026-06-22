/// <summary>
/// 씬 간(로그인 → 인게임) 전달되는 세션 데이터. 정적이라 씬 로드에도 유지된다.
/// </summary>
public static class GameSession
{
    public static string Nickname = string.Empty;
    public static ulong UserId;
    public static uint RoomId;
    public static byte PlayerSlot;
    public static bool[] ServerPassword;

    public static void ClearMatch()
    {
        UserId = 0;
        RoomId = 0;
        PlayerSlot = 0;
        ServerPassword = null;
    }

    public static void ApplyMatch(ulong userId, MatchSuccessData match)
    {
        UserId = userId;
        RoomId = match.RoomId;
        PlayerSlot = match.PlayerSlot;
        ServerPassword = match.Password;
    }
}
