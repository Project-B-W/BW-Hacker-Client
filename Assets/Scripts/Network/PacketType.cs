/// <summary>
/// C++ 서버 packetTypes.h 와 동일한 패킷 ID.
/// </summary>
public enum PacketType : ushort
{
    // Client
    C_LOGIN = 100,
    C_GET_FILE = 101,
    C_TRY_HACKING = 102,
    C_HACK_PASSWORD = 103,
    C_CHANGE_PASSWORD = 104,
    C_CURSOR = 105,
    C_PLAYER_WIN = 106,

    // Server
    S_LOGIN_FAIL = 150,
    S_LOGIN_SUCCESS = 151,
    S_MATCH_SUCCESS = 152,
    S_PLAYER_INFO = 153,
    S_FILE_INFO = 154,
    S_GET_FILE_SUCCESS = 155,
    S_GET_FILE_FAIL = 156,
    S_OTHER_PLAYER_GET_FILE = 157,
    S_HACK_SUCCESS = 158,
    S_HACK_FAIL = 159,
    S_HAKCED_ALERT = 160,
    S_HACKED = 161,
    S_LOSE = 162,
    S_PLAYER_ELIMINATED = 163,
}
