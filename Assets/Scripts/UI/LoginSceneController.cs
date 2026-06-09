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
    [SerializeField] private float waitingSeconds = 3f;
    [SerializeField] private int roomSize = 4;

    private TMP_InputField nicknameInput;
    private Button connectButton;
    private TextMeshProUGUI statusText;
    private bool connecting;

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

        ServerClient.Current.Connect(new ConnectRequest { Nickname = nickname }, result =>
        {
            if (result != null && result.Success)
            {
                GameSession.Nickname = nickname;
                // 바로 입장하지 않고 대기방 → 카운트다운 후 게임 시작.
                StartCoroutine(LobbyThenStart());
                return;
            }

            connecting = false;
            connectButton.interactable = true;
            statusText.text = result != null ? result.Message : "접속 실패";
        });
    }

    // 대기방: 플레이어가 차오르는 연출 → 방 가득참 → 3..2..1 카운트다운 → 본게임 로드.
    // 서버가 없으므로 인원 충원은 로컬에서 시간 경과로 시뮬레이션한다.
    private IEnumerator LobbyThenStart()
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

        TextMeshProUGUI counter = UiFactory.Text(overlay.rectTransform, "LobbyCountdown", 140f, Color.white, TextAlignmentOptions.Center);
        UiFactory.Place(counter.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -40f), new Vector2(400f, 200f));
        counter.fontStyle = FontStyles.Bold;
        counter.text = string.Empty;

        TextMeshProUGUI sub = UiFactory.Text(overlay.rectTransform, "LobbySub", 26f, new Color(0.6f, 0.65f, 0.72f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(sub.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -170f), new Vector2(900f, 44f));

        // 1) 인원 충원 대기
        status.text = "플레이어 대기중...";
        sub.text = $"1 / {roomSize} 접속";
        float perPlayer = roomSize > 1 ? waitingSeconds / roomSize : waitingSeconds;
        for (int joined = 2; joined <= roomSize; joined++)
        {
            yield return new WaitForSeconds(perPlayer);
            sub.text = $"{joined} / {roomSize} 접속";
        }

        // 2) 방 가득참
        yield return new WaitForSeconds(0.6f);
        status.text = "방이 가득 찼습니다!";
        sub.text = "곧 게임을 시작합니다";
        yield return new WaitForSeconds(0.8f);

        // 3) 카운트다운
        status.text = "게임 시작";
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
        sub.text = string.Empty;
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
