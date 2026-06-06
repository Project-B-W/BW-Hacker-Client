using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 해킹 입력 모달(uGUI/TMP). 5칸 흑백 토글, 결과 표시, 제출/닫기 버튼을 제공한다.
/// 공개 API(Instance/IsOpen/Open/Close)는 기존과 동일해 시스템 호출부를 바꾸지 않는다.
/// </summary>
public sealed class HackingPanelView : MonoBehaviour
{
    private const int PasswordLength = 5;

    public static HackingPanelView Instance { get; private set; }

    public bool IsOpen { get; private set; }

    private readonly bool[] input = new bool[PasswordLength];
    private readonly Image[] cells = new Image[PasswordLength];

    private GameObject modalRoot;
    private TextMeshProUGUI messageText;
    private TextMeshProUGUI resultText;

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
        modalRoot.SetActive(false);
    }

    public void Open()
    {
        IsOpen = true;
        ResetInput();
        RefreshCells();
        modalRoot.SetActive(true);
        modalRoot.transform.SetAsLastSibling();
    }

    public void Close()
    {
        IsOpen = false;
        modalRoot.SetActive(false);
    }

    private void Build()
    {
        RectTransform root = UiRoot.Root;

        // 전체 화면 딤(클릭 차단)
        Image dim = UiFactory.Panel(root, "HackingModal", new Color(0f, 0f, 0f, 0.45f));
        UiFactory.Stretch(dim.rectTransform, Vector2.zero, Vector2.zero);
        modalRoot = dim.gameObject;

        Image panel = UiFactory.Panel(dim.rectTransform, "Panel", Color.white);
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(680f, 460f));

        TextMeshProUGUI title = UiFactory.Text(panel.rectTransform, "Title", 40f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 178f), new Vector2(640f, 60f));
        title.fontStyle = FontStyles.Bold;
        title.text = "해킹 암호 입력";

        const float cellSize = 78f;
        const float gap = 14f;
        float totalWidth = PasswordLength * cellSize + (PasswordLength - 1) * gap;
        float startX = -totalWidth * 0.5f + cellSize * 0.5f;

        for (int i = 0; i < PasswordLength; i++)
        {
            int index = i;
            Button cell = UiFactory.Button(panel.rectTransform, "Cell" + i, Color.white);
            UiFactory.Place(cell.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(startX + i * (cellSize + gap), 70f), new Vector2(cellSize, cellSize));

            var outline = cell.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(2f, -2f);

            cells[i] = cell.image;
            cell.onClick.AddListener(() => ToggleCell(index));
        }

        messageText = UiFactory.Text(panel.rectTransform, "Message", 26f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(messageText.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -20f), new Vector2(640f, 40f));

        resultText = UiFactory.Text(panel.rectTransform, "Result", 24f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(resultText.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -64f), new Vector2(640f, 40f));

        BuildButton(panel.rectTransform, "Submit", "제출", new Vector2(-110f, -150f), OnSubmit);
        BuildButton(panel.rectTransform, "Close", "닫기", new Vector2(110f, -150f), Close);

        RefreshCells();
    }

    private static void BuildButton(RectTransform parent, string name, string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        Button button = UiFactory.Button(parent, name, new Color(0.85f, 0.85f, 0.85f, 1f));
        UiFactory.Place(button.image.rectTransform, UiFactory.Center, UiFactory.Center, position, new Vector2(170f, 56f));

        TextMeshProUGUI text = UiFactory.Text(button.image.rectTransform, "Label", 28f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Stretch(text.rectTransform, Vector2.zero, Vector2.zero);
        text.fontStyle = FontStyles.Bold;
        text.text = label;

        button.onClick.AddListener(onClick);
    }

    private void ToggleCell(int index)
    {
        input[index] = !input[index];
        RefreshCells();
    }

    private void RefreshCells()
    {
        for (int i = 0; i < PasswordLength; i++)
        {
            if (cells[i] == null)
            {
                continue;
            }

            cells[i].color = input[i] ? Color.black : Color.white;
        }
    }

    private void OnSubmit()
    {
        if (HackingSystem.Instance != null)
        {
            HackingSystem.Instance.SubmitAttempt(input);
        }
    }

    private void Update()
    {
        if (!IsOpen)
        {
            return;
        }

        HackingSystem hackingSystem = HackingSystem.Instance;
        if (hackingSystem == null)
        {
            return;
        }

        messageText.text = hackingSystem.IsOnCooldown
            ? $"{hackingSystem.LastMessage} ({hackingSystem.CooldownRemaining:0.0}초)"
            : hackingSystem.LastMessage;

        resultText.text = hackingSystem.LastResults != null
            ? string.Join(" / ", hackingSystem.LastResults)
            : string.Empty;
    }

    private void ResetInput()
    {
        for (int i = 0; i < input.Length; i++)
        {
            input[i] = false;
        }
    }
}
