using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 인게임 진입 시 1회 뜨는 초기 암호 설정 모달.
/// 플레이어가 5칸 흑/백 초기 암호를 직접 지정한다(기존 랜덤 생성 대체).
/// </summary>
public sealed class InitialPasswordSetupView : MonoBehaviour
{
    private const int PasswordLength = PlayerData.PasswordLength;

    public static InitialPasswordSetupView Instance { get; private set; }

    public bool IsOpen { get; private set; }

    private readonly bool[] input = new bool[PasswordLength];
    private readonly Image[] cells = new Image[PasswordLength];
    private GameObject modalRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Build();

        if (GameSession.ServerPassword != null)
        {
            if (GameManager.Instance != null && GameManager.Instance.PlayerData != null)
            {
                GameManager.Instance.PlayerData.SetPassword(GameSession.ServerPassword);
            }

            IsOpen = false;
            modalRoot.SetActive(false);
            return;
        }

        Open();
    }

    public void Open()
    {
        IsOpen = true;
        ResetInput();
        RefreshCells();
        modalRoot.SetActive(true);
        modalRoot.transform.SetAsLastSibling();
    }

    private void Build()
    {
        RectTransform root = UiRoot.Root;

        Image dim = UiFactory.Panel(root, "InitialPasswordModal", new Color(0f, 0f, 0f, 0.55f));
        UiFactory.Stretch(dim.rectTransform, Vector2.zero, Vector2.zero);
        modalRoot = dim.gameObject;

        Image panel = UiFactory.Panel(dim.rectTransform, "Panel", Color.white);
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(680f, 420f));

        TextMeshProUGUI title = UiFactory.Text(panel.rectTransform, "Title", 40f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 150f), new Vector2(640f, 56f));
        title.fontStyle = FontStyles.Bold;
        title.text = "초기 암호 설정";

        TextMeshProUGUI hint = UiFactory.Text(panel.rectTransform, "Hint", 22f, new Color(0.3f, 0.3f, 0.3f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(hint.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 104f), new Vector2(640f, 32f));
        hint.text = "칸을 눌러 흑/백으로 나만의 암호를 정하세요.";

        const float cellSize = 78f;
        const float gap = 14f;
        float totalWidth = PasswordLength * cellSize + (PasswordLength - 1) * gap;
        float startX = -totalWidth * 0.5f + cellSize * 0.5f;

        for (int i = 0; i < PasswordLength; i++)
        {
            int index = i;
            Button cell = UiFactory.Button(panel.rectTransform, "Cell" + i, Color.white);
            UiFactory.Place(cell.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(startX + i * (cellSize + gap), 8f), new Vector2(cellSize, cellSize));

            var outline = cell.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(2f, -2f);

            cells[i] = cell.image;
            cell.onClick.AddListener(() => ToggleCell(index));
        }

        Button random = UiFactory.Button(panel.rectTransform, "Random", new Color(0.85f, 0.85f, 0.85f, 1f));
        UiFactory.Place(random.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(-150f, -120f), new Vector2(180f, 56f));
        Label(random, "랜덤", 26f, Color.black);
        random.onClick.AddListener(RandomizeInput);

        Button start = UiFactory.Button(panel.rectTransform, "Start", new Color(0.15f, 0.15f, 0.15f, 1f));
        UiFactory.Place(start.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(150f, -120f), new Vector2(220f, 56f));
        Label(start, "이 암호로 시작", 26f, Color.white);
        start.onClick.AddListener(Confirm);

        RefreshCells();
    }

    private static void Label(Button button, string text, float size, Color color)
    {
        TextMeshProUGUI label = UiFactory.Text((RectTransform)button.transform, "Label", size, color, TextAlignmentOptions.Center);
        UiFactory.Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
        label.fontStyle = FontStyles.Bold;
        label.text = text;
    }

    private void ToggleCell(int index)
    {
        input[index] = !input[index];
        RefreshCells();
    }

    private void RandomizeInput()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            input[i] = Random.value >= 0.5f;
        }

        RefreshCells();
    }

    private void Confirm()
    {
        if (GameManager.Instance != null && GameManager.Instance.PlayerData != null)
        {
            GameManager.Instance.PlayerData.SetPassword(input);
        }

        IsOpen = false;
        modalRoot.SetActive(false);
    }

    private void RefreshCells()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            if (cells[i] != null)
            {
                cells[i].color = input[i] ? Color.black : Color.white;
            }
        }
    }

    private void ResetInput()
    {
        for (int i = 0; i < input.Length; i++)
        {
            input[i] = false;
        }
    }
}
