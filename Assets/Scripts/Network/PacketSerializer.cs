using System;

/// <summary>
/// C++ UdpPacketHeader / BufferWriter 와 동일한 리틀엔디안 바이너리 직렬화.
/// [ sessionId:8 ][ sequence:4 ][ id:2 ][ payload... ]
/// </summary>
public static class PacketSerializer
{
    public const int HeaderSize = 14;

    public static byte[] BuildPacket(ulong sessionId, uint sequence, PacketType type, byte[] payload = null)
    {
        int payloadLength = payload?.Length ?? 0;
        byte[] buffer = new byte[HeaderSize + payloadLength];

        WriteUInt64(buffer, 0, sessionId);
        WriteUInt32(buffer, 8, sequence);
        WriteUInt16(buffer, 12, (ushort)type);

        if (payloadLength > 0)
        {
            Buffer.BlockCopy(payload, 0, buffer, HeaderSize, payloadLength);
        }

        return buffer;
    }

    public static bool TryParseHeader(byte[] buffer, int length, out UdpPacketHeader header, out int payloadOffset, out int payloadLength)
    {
        header = default;
        payloadOffset = 0;
        payloadLength = 0;

        if (buffer == null || length < HeaderSize)
        {
            return false;
        }

        header = new UdpPacketHeader();
        header.SessionId = ReadUInt64(buffer, 0);
        header.Sequence  = ReadUInt32(buffer, 8);
        header.Id        = (PacketType)ReadUInt16(buffer, 12);

        payloadOffset = HeaderSize;
        payloadLength = length - HeaderSize;
        return true;
    }

    public static byte[] BuildLoginPacket(uint sequence)
    {
        return BuildPacket(0, sequence, PacketType.C_LOGIN);
    }

    public static byte[] BuildLoginSuccessPayload(ulong userId)
    {
        byte[] payload = new byte[8];
        WriteUInt64(payload, 0, userId);
        return payload;
    }

    public static bool TryParseMatchSuccessPayload(byte[] buffer, int offset, int length, out uint roomId, out byte playerSlot, out byte password)
    {
        roomId = 0;
        playerSlot = 0;
        password = 0;

        if (length < 6)
        {
            return false;
        }

        roomId = ReadUInt32(buffer, offset);
        playerSlot = buffer[offset + 4];
        password = buffer[offset + 5];
        return true;
    }

    // ── C_GET_FILE (101): [ fileId:4 ] ──────────────────────────────────────
    public static byte[] BuildGetFile(uint fileId)
    {
        byte[] p = new byte[4];
        WriteUInt32(p, 0, fileId);
        return p;
    }

    // S_GET_FILE_SUCCESS (155): [ fileId:4 ]
    public static bool TryParseGetFileSuccess(byte[] buf, int off, int len, out uint fileId, out uint newScore)
    {
        fileId = 0; newScore = 0;
        if (len < 4) return false;
        fileId = ReadUInt32(buf, off);
        return true;
    }

    // S_GET_FILE_FAIL (156): [ fileId:4 ][ takenByPlayerSlot:1 ]
    public static bool TryParseGetFileFail(byte[] buf, int off, int len, out uint fileId, out ulong ownerUserId)
    {
        fileId = 0; ownerUserId = 0;
        if (len < 5) return false;
        fileId      = ReadUInt32(buf, off);
        ownerUserId = buf[off + 4]; // playerSlot (uint8)
        return true;
    }

    // S_OTHER_PLAYER_GET_FILE (157): [ fileId:4 ][ playerSlot:1 ]
    public static bool TryParseOtherPlayerGetFile(byte[] buf, int off, int len, out uint fileId, out ulong userId)
    {
        fileId = 0; userId = 0;
        if (len < 5) return false;
        fileId = ReadUInt32(buf, off);
        userId = buf[off + 4]; // playerSlot (uint8)
        return true;
    }

    // ── C_TRY_HACKING (102): [ hackerUserId:8 ][ victimUserId:8 ] ───────────
    public static byte[] BuildTryHacking(ulong hackerUserId, ulong victimUserId)
    {
        byte[] p = new byte[16];
        WriteUInt64(p, 0, hackerUserId);
        WriteUInt64(p, 8, victimUserId);
        return p;
    }

    // ── C_HACK_PASSWORD (103): [ victimSlot:1 ][ guessedPassword:1 ] ──────────
    public static byte[] BuildHackPassword(ulong hackerUserId, ulong victimSlot, byte guessedPassword)
    {
        byte[] p = new byte[2];
        p[0] = (byte)victimSlot;
        p[1] = guessedPassword;
        return p;
    }

    // S_HACK_SUCCESS (158): payload 없음
    public static bool TryParseHackSuccess(byte[] buf, int off, int len, out ulong victimUserId)
    {
        victimUserId = 0;
        return true;
    }

    // S_HACK_FAIL (159): [ password:1 ] ← 피해자의 현재 암호
    public static bool TryParseHackFail(byte[] buf, int off, int len, out byte victimPassword)
    {
        victimPassword = 0;
        if (len < 1) return false;
        victimPassword = buf[off];
        return true;
    }

    // S_HAKCED_ALERT (160): [ hackerSlot:1 ]
    public static bool TryParseHackedAlert(byte[] buf, int off, int len, out ulong hackerUserId)
    {
        hackerUserId = 0;
        if (len < 1) return false;
        hackerUserId = buf[off]; // playerSlot
        return true;
    }

    // S_HACKED (161): [ victimSlot:1 ]
    public static bool TryParseHacked(byte[] buf, int off, int len, out ulong hackerUserId)
    {
        hackerUserId = 0;
        if (len < 1) return false;
        hackerUserId = buf[off]; // victimSlot
        return true;
    }

    // ── C_CHANGE_PASSWORD (104): [ userId:8 ] ───────────────────────────────
    public static byte[] BuildChangePassword(ulong userId)
    {
        byte[] p = new byte[8];
        WriteUInt64(p, 0, userId);
        return p;
    }

    // ── C_PLAYER_WIN (105): [ userId:8 ] ────────────────────────────────────
    public static byte[] BuildPlayerWin(ulong userId)
    {
        byte[] p = new byte[8];
        WriteUInt64(p, 0, userId);
        return p;
    }

    // S_LOSE (162): [ winnerPlayerSlot:1 ] (payload 없을 수도 있음)
    public static bool TryParseLose(byte[] buf, int off, int len, out ulong winnerUserId)
    {
        winnerUserId = 0;
        if (len >= 1)
        {
            winnerUserId = buf[off]; // playerSlot (uint8)
        }
        return true;
    }

    // S_PLAYER_ELIMINATED (163): [ eliminatedSlot:1 ]
    public static bool TryParsePlayerEliminated(byte[] buf, int off, int len, out byte eliminatedSlot)
    {
        eliminatedSlot = 0;
        if (len < 1) return false;
        eliminatedSlot = buf[off];
        return true;
    }

    // ── C_CURSOR (105): [ x:4 ][ y:4 ] ─────────────────────────────────────
    public static byte[] BuildCursor(float x, float y)
    {
        byte[] p = new byte[8];
        WriteFloat(p, 0, x);
        WriteFloat(p, 4, y);
        return p;
    }

    // S_PLAYER_INFO (153): [ playerSlot:1 ][ x:4 ][ y:4 ]
    public static bool TryParsePlayerInfo(byte[] buf, int off, int len,
        out byte playerSlot, out float x, out float y)
    {
        playerSlot = 0; x = 0f; y = 0f;
        if (len < 9) return false;
        playerSlot = buf[off];
        x = ReadFloat(buf, off + 1);
        y = ReadFloat(buf, off + 5);
        return true;
    }

    private static void WriteFloat(byte[] buffer, int offset, float value)
    {
        byte[] bytes = System.BitConverter.GetBytes(value);
        if (!System.BitConverter.IsLittleEndian)
            System.Array.Reverse(bytes);
        System.Buffer.BlockCopy(bytes, 0, buffer, offset, 4);
    }

    private static float ReadFloat(byte[] buffer, int offset)
    {
        byte[] bytes = new byte[4];
        System.Buffer.BlockCopy(buffer, offset, bytes, 0, 4);
        if (!System.BitConverter.IsLittleEndian)
            System.Array.Reverse(bytes);
        return System.BitConverter.ToSingle(bytes, 0);
    }

    // ── S_FILE_INFO (154): [ fileId:4 ][ fileSize:1 ][ fileValue:2 ] ────────
    public static bool TryParseFileInfo(byte[] buf, int off, int len, out uint fileId, out byte fileSize, out ushort fileValue)
    {
        fileId = 0; fileSize = 0; fileValue = 0;
        if (len < 7) return false;
        fileId    = ReadUInt32(buf, off);
        fileSize  = buf[off + 4];
        fileValue = ReadUInt16(buf, off + 5);
        return true;
    }

    public static bool[] PasswordBitsFromByte(byte value)
    {
        bool[] bits = new bool[PlayerData.PasswordLength];
        for (int i = 0; i < PlayerData.PasswordLength; i++)
        {
            bits[i] = ((value >> (PlayerData.PasswordLength - 1 - i)) & 1) != 0;
        }

        return bits;
    }

    public static byte PasswordByteFromBits(bool[] bits)
    {
        if (bits == null || bits.Length != PlayerData.PasswordLength)
        {
            return 0;
        }

        byte value = 0;
        for (int i = 0; i < PlayerData.PasswordLength; i++)
        {
            if (bits[i])
            {
                value |= (byte)(1 << (PlayerData.PasswordLength - 1 - i));
            }
        }

        return value;
    }

    private static void WriteUInt16(byte[] buffer, int offset, ushort value)
    {
        buffer[offset] = (byte)value;
        buffer[offset + 1] = (byte)(value >> 8);
    }

    private static void WriteUInt32(byte[] buffer, int offset, uint value)
    {
        buffer[offset] = (byte)value;
        buffer[offset + 1] = (byte)(value >> 8);
        buffer[offset + 2] = (byte)(value >> 16);
        buffer[offset + 3] = (byte)(value >> 24);
    }

    private static void WriteUInt64(byte[] buffer, int offset, ulong value)
    {
        for (int i = 0; i < 8; i++)
        {
            buffer[offset + i] = (byte)(value >> (8 * i));
        }
    }

    private static ushort ReadUInt16(byte[] buffer, int offset)
    {
        return (ushort)(buffer[offset] | (buffer[offset + 1] << 8));
    }

    private static uint ReadUInt32(byte[] buffer, int offset)
    {
        return (uint)(buffer[offset]
                      | (buffer[offset + 1] << 8)
                      | (buffer[offset + 2] << 16)
                      | (buffer[offset + 3] << 24));
    }

    public static ulong ReadUInt64(byte[] buffer, int offset)
    {
        return (ulong)buffer[offset]
               | ((ulong)buffer[offset + 1] << 8)
               | ((ulong)buffer[offset + 2] << 16)
               | ((ulong)buffer[offset + 3] << 24)
               | ((ulong)buffer[offset + 4] << 32)
               | ((ulong)buffer[offset + 5] << 40)
               | ((ulong)buffer[offset + 6] << 48)
               | ((ulong)buffer[offset + 7] << 56);
    }
}

public struct UdpPacketHeader
{
    public ulong SessionId;
    public uint Sequence;
    public PacketType Id;

    public override string ToString()
    {
        return $"session={SessionId}, seq={Sequence}, id={Id}";
    }
}
