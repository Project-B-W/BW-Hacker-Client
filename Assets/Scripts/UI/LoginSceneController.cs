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
                SceneManager.LoadScene(gameSceneName);
                return;
            }

            connecting = false;
            connectButton.interactable = true;
            statusText.text = result != null ? result.Message : "접속 실패";
        });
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
