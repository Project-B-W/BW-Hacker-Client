using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 로그인(게임 접속) 씬. 닉네임 입력 + 접속 버튼을 코드로 생성한다.
/// 접속 시 서버(<see cref="ServerClient"/>)에 닉네임을 보내고, 성공하면 인게임 씬으로 이동한다.
/// </summary>
public sealed class LoginSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private int nicknameMaxLength = 16;
    [SerializeField] private string serverHost = UdpGameClient.DefaultHost;
    [SerializeField] private ushort serverPort = UdpGameClient.DefaultPort;
    [SerializeField] private int roomSize = 4;

    private const float HeartbeatInterval = 0.03f; // 30ms, C_CURSOR 겸용

    private TMP_InputField nicknameInput;
    private Button connectButton;
    private TextMeshProUGUI statusText;
    private bool connecting;
    private bool waitingForMatch;
    private IServerClient serverClient;
    private float heartbeatElapsed;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        TextMeshProUGUI title = UiFactory.Text(root, "Title", 60f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 180f), new Vector2(800f, 100f));
        title.fontStyle = FontStyles.Bold;
        title.text = "흑백해커";

        TextMeshProUGUI label = UiFactory.Text(root, "NicknameLabel", 26f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(label.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 60f), new Vector2(520f, 36f));
        label.text = "닉네임";

        nicknameInput = BuildInputField(root, new Vector2(0f, 8f), new Vector2(520f, 64f), "닉네임을 입력하세요");
        nicknameInput.characterLimit = nicknameMaxLength;
        nicknameInput.onSubmit.AddListener(_ => OnConnect());

        connectButton = UiFactory.Button(root, "ConnectButton", new Color(0.15f, 0.15f, 0.15f, 1f));
        UiFactory.Place(connectButton.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -78f), new Vector2(520f, 64f));
        TextMeshProUGUI buttonLabel = UiFactory.Text(connectButton.image.rectTransform, "Label", 30f, Color.white, TextAlignmentOptions.Center);
        UiFactory.Stretch(buttonLabel.rectTransform, Vector2.zero, Vector2.zero);
        buttonLabel.fontStyle = FontStyles.Bold;
        buttonLabel.text = "접속";
        connectButton.onClick.AddListener(OnConnect);

        statusText = UiFactory.Text(root, "Status", 22f, new Color(0.8f, 0.1f, 0.1f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(statusText.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -148f), new Vector2(600f, 32f));
        statusText.text = string.Empty;

        if (!string.IsNullOrEmpty(GameSession.Nickname))
        {
            nicknameInput.text = GameSession.Nickname;
        }

        serverClient = ServerClient.Current;
    }

    private void Update()
    {
        // 대기방에서도 C_CURSOR(heartbeat)를 서버에 보내 세션이 타임아웃되지 않게 한다.
        if (!waitingForMatch || serverClient == null || serverClient is StubServerClient)
        {
            return;
        }

        heartbeatElapsed += Time.unscaledDeltaTime;
        if (heartbeatElapsed < HeartbeatInterval)
        {
            return;
        }

        heartbeatElapsed = 0f;
        byte[] payload = PacketSerializer.BuildCursor(0f, 0f);
        serverClient.SendPacket(PacketType.C_CURSOR, payload);
    }

    private void OnDestroy()
    {
        if (serverClient != null && waitingForMatch)
        {
            serverClient.OnMatchSuccess -= HandleMatchSuccess;
        }
    }

    private void OnConnect()
    {
        if (connecting)
        {
            return;
        }

        string nickname = nicknameInput.text.Trim();
        if (string.IsNullOrEmpty(nickname))
        {
            statusText.text = "닉네임을 입력하세요.";
            return;
        }

        connecting = true;
        connectButton.interactable = false;
        statusText.text = "접속 중...";

        GameSession.ClearMatch();
        serverClient.Connect(new ConnectRequest
        {
            Nickname = nickname,
            Host = serverHost,
            Port = serverPort,
        }, result =>
        {
            if (result != null && result.Success)
            {
                GameSession.Nickname = nickname;
                GameSession.UserId = serverClient.UserId;
                waitingForMatch = true;
                serverClient.OnMatchSuccess += HandleMatchSuccess;
                StartCoroutine(WaitForMatchLobby());
                return;
            }

            connecting = false;
            connectButton.interactable = true;
            statusText.text = result != null ? result.Message : "접속 실패";
        });
    }

    private void HandleMatchSuccess(MatchSuccessData match)
    {
        if (!waitingForMatch || match == null)
        {
            return;
        }

        waitingForMatch = false;
        serverClient.OnMatchSuccess -= HandleMatchSuccess;
        GameSession.ApplyMatch(serverClient.UserId, match);
        StartCoroutine(CountdownThenStart());
    }

    // 서버 S_MATCH_SUCCESS(152)를 받을 때까지 대기한다.
    private IEnumerator WaitForMatchLobby()
    {
        RectTransform root = UiRoot.Root;

        Image overlay = UiFactory.Panel(root, "LobbyOverlay", new Color(0.06f, 0.06f, 0.09f, 1f));
        UiFactory.Stretch(overlay.rectTransform, Vector2.zero, Vector2.zero);
        overlay.rectTransform.SetAsLastSibling();

        TextMeshProUGUI title = UiFactory.Text(overlay.rectTransform, "LobbyTitle", 56f, Color.white, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 200f), new Vector2(900f, 90f));
        title.fontStyle = FontStyles.Bold;
        title.text = "대기방";

        TextMeshProUGUI status = UiFactory.Text(overlay.rectTransform, "LobbyStatus", 34f, new Color(0.85f, 0.85f, 0.92f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(status.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 96f), new Vector2(900f, 56f));
        status.text = "플레이어 매칭 중...";

        TextMeshProUGUI sub = UiFactory.Text(overlay.rectTransform, "LobbySub", 26f, new Color(0.6f, 0.65f, 0.72f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(sub.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -170f), new Vector2(900f, 44f));
        sub.text = $"최대 {roomSize}인 매치 · 서버 {serverHost}:{serverPort}";

        while (waitingForMatch)
        {
            yield return null;
        }
    }

    private IEnumerator CountdownThenStart()
    {
        RectTransform root = UiRoot.Root;
        Transform overlay = root.Find("LobbyOverlay");
        if (overlay == null)
        {
            SceneManager.LoadScene(gameSceneName);
            yield break;
        }

        TextMeshProUGUI status = overlay.Find("LobbyStatus")?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI counter = overlay.Find("LobbyCountdown")?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI sub = overlay.Find("LobbySub")?.GetComponent<TextMeshProUGUI>();

        if (counter == null)
        {
            RectTransform overlayRect = overlay as RectTransform ?? overlay.GetComponent<RectTransform>();
            counter = UiFactory.Text(overlayRect, "LobbyCountdown", 140f, Color.white, TextAlignmentOptions.Center);
            UiFactory.Place(counter.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -40f), new Vector2(400f, 200f));
            counter.fontStyle = FontStyles.Bold;
        }

        if (status != null)
        {
            status.text = "매칭 완료!";
        }

        if (sub != null)
        {
            sub.text = "곧 게임을 시작합니다";
        }

        yield return new WaitForSeconds(0.8f);

        if (status != null)
        {
            status.text = "게임 시작";
        }

        for (int n = 3; n >= 1; n--)
        {
            counter.text = n.ToString();
            counter.rectTransform.DOKill();
            counter.rectTransform.localScale = Vector3.one * 0.6f;
            counter.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
            yield return new WaitForSeconds(1f);
        }

        counter.rectTransform.DOKill();
        counter.rectTransform.localScale = Vector3.one * 0.6f;
        counter.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        counter.text = "시작!";
        if (sub != null)
        {
            sub.text = string.Empty;
        }

        yield return new WaitForSeconds(0.6f);
        SceneManager.LoadScene(gameSceneName);
    }

    private static TMP_InputField BuildInputField(RectTransform parent, Vector2 position, Vector2 size, string placeholderText)
    {
        Image background = UiFactory.Panel(parent, "NicknameInput", Color.white);
        UiFactory.Place(background.rectTransform, UiFactory.Center, UiFactory.Center, position, size);
        var outline = background.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
        outline.effectDistance = new Vector2(2f, -2f);

        var input = background.gameObject.AddComponent<TMP_InputField>();
        input.targetGraphic = background;

        RectTransform textArea = UiFactory.Rect(background.rectTransform, "Text Area");
        UiFactory.Stretch(textArea, new Vector2(14f, 8f), new Vector2(-14f, -8f));
        textArea.gameObject.AddComponent<RectMask2D>();

        TextMeshProUGUI placeholder = UiFactory.Text(textArea, "Placeholder", 26f, new Color(0.5f, 0.5f, 0.5f, 1f), TextAlignmentOptions.MidlineLeft);
        UiFactory.Stretch(placeholder.rectTransform, Vector2.zero, Vector2.zero);
        placeholder.fontStyle = FontStyles.Italic;
        placeholder.text = placeholderText;

        TextMeshProUGUI text = UiFactory.Text(textArea, "Text", 26f, Color.black, TextAlignmentOptions.MidlineLeft);
        UiFactory.Stretch(text.rectTransform, Vector2.zero, Vector2.zero);

        input.textViewport = textArea;
        input.textComponent = text;
        input.placeholder = placeholder;
        input.text = string.Empty;
        input.lineType = TMP_InputField.LineType.SingleLine;

        return input;
    }
}
