using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

/// <summary>
/// UDP 소켓 송수신. C++ UdpService 와 동일한 패킷 헤더를 사용한다.
/// [ sessionId:8 ][ sequence:4 ][ id:2 ][ payload... ]
/// </summary>
public sealed class UdpGameClient : IDisposable
{
    public const string DefaultHost = "3.36.159.29";
    public const ushort DefaultPort = 7777;

    private readonly object sendLock = new object();
    private UdpClient udpClient;
    private IPEndPoint remoteEndPoint;
    private Thread receiveThread;
    private volatile bool receiving;
    private int sendSequence;

    public ulong SessionId { get; private set; }
    public bool IsConnected => udpClient != null;

    // 로비
    public event Action<ConnectResult>   LoginCompleted;
    public event Action<MatchSuccessData> MatchCompleted;

    // 파일
    public event Action<FileInfoData>           FileInfoReceived;
    public event Action<GetFileSuccessData>     GetFileSuccessReceived;
    public event Action<GetFileFailData>        GetFileFailReceived;
    public event Action<OtherPlayerGetFileData> OtherPlayerGetFileReceived;

    // 해킹
    public event Action<HackSuccessData>  HackSuccessReceived;
    public event Action<HackFailData>     HackFailReceived;
    public event Action<HackedAlertData>  HackedAlertReceived;
    public event Action<HackedData>       HackedReceived;

    // 커서 동기화
    public event Action<PlayerInfoData> PlayerInfoReceived;

    // 게임 종료 / 탈락
    public event Action<LoseData>             LoseReceived;
    public event Action<PlayerEliminatedData> PlayerEliminatedReceived;

    // ─── 연결 ────────────────────────────────────────────────────────────────

    public bool Connect(string host, ushort port)
    {
        Disconnect();

        try
        {
            remoteEndPoint = new IPEndPoint(IPAddress.Parse(host), port);
            udpClient = new UdpClient();
            udpClient.Connect(remoteEndPoint);

            receiving = true;
            receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true,
                Name = "UdpGameClientReceive",
            };
            receiveThread.Start();

            NetworkMainThreadDispatcher.EnsureExists();
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[UdpGameClient] connect failed: {ex.Message}");
            Disconnect();
            return false;
        }
    }

    public void Disconnect()
    {
        receiving = false;

        if (udpClient != null)
        {
            try { udpClient.Close(); } catch { }
            udpClient = null;
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(200);
            receiveThread = null;
        }

        SessionId = 0;
        System.Threading.Interlocked.Exchange(ref sendSequence, 0);
        remoteEndPoint = null;
    }

    public void Dispose() => Disconnect();

    // ─── 송신 ────────────────────────────────────────────────────────────────

    public void SendLogin()
    {
        if (!IsConnected) return;
        uint seq = (uint)Interlocked.Increment(ref sendSequence);
        SendRaw(PacketSerializer.BuildLoginPacket(seq));
        Debug.Log($"[UdpGameClient] C_LOGIN sent (seq={seq})");
    }

    public void SendPacket(PacketType type, byte[] payload = null)
    {
        if (!IsConnected) return;
        uint seq = (uint)Interlocked.Increment(ref sendSequence);
        SendRaw(PacketSerializer.BuildPacket(SessionId, seq, type, payload));
    }

    private void SendRaw(byte[] packet)
    {
        if (udpClient == null || packet == null) return;
        lock (sendLock)
        {
            udpClient.Send(packet, packet.Length);
        }
    }

    // ─── 수신 ────────────────────────────────────────────────────────────────

    private void ReceiveLoop()
    {
        while (receiving && udpClient != null)
        {
            try
            {
                IPEndPoint sender = remoteEndPoint;
                byte[] data = udpClient.Receive(ref sender);
                HandlePacket(data, data?.Length ?? 0);
            }
            catch (SocketException ex) when (!receiving || ex.SocketErrorCode == SocketError.Interrupted)
            {
                break;
            }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex)
            {
                Debug.LogError($"[UdpGameClient] receive error: {ex.Message}");
            }
        }
    }

    private void HandlePacket(byte[] buf, int len)
    {
        if (!PacketSerializer.TryParseHeader(buf, len, out UdpPacketHeader header, out int off, out int pLen))
            return;

        if (header.Id != PacketType.S_PLAYER_INFO)
        {
            Debug.Log($"[UdpGameClient] recv {header}");
        }

        switch (header.Id)
        {
            // ── 로그인 ──────────────────────────────────────────────────────
            case PacketType.S_LOGIN_FAIL:
                Dispatch(() => LoginCompleted?.Invoke(ConnectResult.Fail("로그인에 실패했습니다.")));
                break;

            case PacketType.S_LOGIN_SUCCESS:
                if (pLen < 8) { Dispatch(() => LoginCompleted?.Invoke(ConnectResult.Fail("응답 오류"))); break; }
                ulong userId = PacketSerializer.ReadUInt64(buf, off);
                SessionId = userId;
                Debug.Log($"[UdpGameClient] login ok userId={userId}");
                Dispatch(() => LoginCompleted?.Invoke(ConnectResult.Ok()));
                break;

            case PacketType.S_MATCH_SUCCESS:
                if (!PacketSerializer.TryParseMatchSuccessPayload(buf, off, pLen,
                        out uint roomId, out byte slot, out byte pw)) break;
                var match = new MatchSuccessData { RoomId = roomId, PlayerSlot = slot,
                    Password = PacketSerializer.PasswordBitsFromByte(pw) };
                Debug.Log($"[UdpGameClient] match ok room={roomId} slot={slot} pw={pw}");
                Dispatch(() => MatchCompleted?.Invoke(match));
                break;

            // ── 파일 ────────────────────────────────────────────────────────
            case PacketType.S_FILE_INFO:
                if (!PacketSerializer.TryParseFileInfo(buf, off, pLen,
                        out uint fid, out byte fsz, out ushort fval)) break;
                var fi = new FileInfoData { FileId = fid, FileSize = fsz, FileValue = fval };
                Dispatch(() => FileInfoReceived?.Invoke(fi));
                break;

            case PacketType.S_GET_FILE_SUCCESS:
                if (!PacketSerializer.TryParseGetFileSuccess(buf, off, pLen,
                        out uint gfid, out uint score)) break;
                var gfs = new GetFileSuccessData { FileId = gfid, NewScore = score };
                Dispatch(() => GetFileSuccessReceived?.Invoke(gfs));
                break;

            case PacketType.S_GET_FILE_FAIL:
                if (!PacketSerializer.TryParseGetFileFail(buf, off, pLen,
                        out uint gffid, out ulong owner)) break;
                var gff = new GetFileFailData { FileId = gffid, OwnerUserId = owner };
                Dispatch(() => GetFileFailReceived?.Invoke(gff));
                break;

            case PacketType.S_OTHER_PLAYER_GET_FILE:
                if (!PacketSerializer.TryParseOtherPlayerGetFile(buf, off, pLen,
                        out uint opfid, out ulong opuid)) break;
                var opf = new OtherPlayerGetFileData { FileId = opfid, UserId = opuid };
                Dispatch(() => OtherPlayerGetFileReceived?.Invoke(opf));
                break;

            // ── 해킹 ────────────────────────────────────────────────────────
            case PacketType.S_HACK_SUCCESS:
                if (!PacketSerializer.TryParseHackSuccess(buf, off, pLen, out ulong victim)) break;
                var hs = new HackSuccessData { VictimUserId = victim };
                Dispatch(() => HackSuccessReceived?.Invoke(hs));
                break;

            case PacketType.S_HACK_FAIL:
                if (!PacketSerializer.TryParseHackFail(buf, off, pLen, out byte victimPw)) break;
                var hf = new HackFailData { VictimPassword = victimPw };
                Dispatch(() => HackFailReceived?.Invoke(hf));
                break;

            case PacketType.S_HAKCED_ALERT:
                if (!PacketSerializer.TryParseHackedAlert(buf, off, pLen, out ulong alertHacker)) break;
                var ha = new HackedAlertData { HackerUserId = alertHacker };
                Dispatch(() => HackedAlertReceived?.Invoke(ha));
                break;

            case PacketType.S_HACKED:
                if (!PacketSerializer.TryParseHacked(buf, off, pLen, out ulong hacker)) break;
                var hd = new HackedData { HackerUserId = hacker };
                Dispatch(() => HackedReceived?.Invoke(hd));
                break;

            // ── 커서 동기화 ──────────────────────────────────────────────────
            case PacketType.S_PLAYER_INFO:
                if (!PacketSerializer.TryParsePlayerInfo(buf, off, pLen,
                        out byte pSlot, out float cx, out float cy)) break;
                var pi = new PlayerInfoData { PlayerSlot = pSlot, X = cx, Y = cy };
                Dispatch(() => PlayerInfoReceived?.Invoke(pi));
                break;

            // ── 게임 종료 ────────────────────────────────────────────────────
            case PacketType.S_LOSE:
                if (!PacketSerializer.TryParseLose(buf, off, pLen, out ulong winner)) break;
                var ld = new LoseData { WinnerUserId = winner };
                Dispatch(() => LoseReceived?.Invoke(ld));
                break;

            case PacketType.S_PLAYER_ELIMINATED:
                if (!PacketSerializer.TryParsePlayerEliminated(buf, off, pLen, out byte elimSlot)) break;
                var pe = new PlayerEliminatedData { EliminatedSlot = elimSlot };
                Dispatch(() => PlayerEliminatedReceived?.Invoke(pe));
                break;
        }
    }

    private void Dispatch(Action action)
    {
        NetworkMainThreadDispatcher.Enqueue(action);
    }
}
