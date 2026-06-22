using DG.Tweening;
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

    private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.45f);

    private GameObject modalRoot;
    private RectTransform panelRect;
    private Image dimImage;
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

        // 등장 연출: 딤이 페이드 인되고 패널이 살짝 작은 상태에서 통통 튀듯 커진다.
        panelRect.DOKill();
        dimImage.DOKill();
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.localScale = Vector3.one * 0.8f;
        dimImage.color = new Color(DimColor.r, DimColor.g, DimColor.b, 0f);
        panelRect.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        dimImage.DOFade(DimColor.a, 0.25f);
    }

    public void Close()
    {
        IsOpen = false;
        panelRect.DOKill();
        dimImage.DOKill();
        modalRoot.SetActive(false);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.localScale = Vector3.one;
        dimImage.color = DimColor;
    }

    // 해킹 성공 시: 패널이 아래로 떨어지듯 사라지고(딤도 페이드아웃) 닫힘이 끝나면
    // 더미가 파일을 월드로 뱉어내는 연출(PerformPendingDrop)을 시작한다.
    private void PlaySuccessClose()
    {
        IsOpen = false;
        panelRect.DOKill();
        dimImage.DOKill();

        float canvasHeight = ((RectTransform)panelRect.parent).rect.height;
        float fallY = -(canvasHeight * 0.5f + panelRect.sizeDelta.y);

        Sequence seq = DOTween.Sequence();
        seq.Append(panelRect.DOAnchorPosY(fallY, 0.45f).SetEase(Ease.InBack));
        seq.Join(dimImage.DOFade(0f, 0.45f));
        seq.OnComplete(() =>
        {
            modalRoot.SetActive(false);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.localScale = Vector3.one;
            dimImage.color = DimColor;

            if (HackingSystem.Instance != null)
            {
                HackingSystem.Instance.PerformPendingDrop();
            }
        });
    }

    private void Build()
    {
        RectTransform root = UiRoot.Root;

        // 전체 화면 딤(클릭 차단)
        Image dim = UiFactory.Panel(root, "HackingModal", DimColor);
        UiFactory.Stretch(dim.rectTransform, Vector2.zero, Vector2.zero);
        modalRoot = dim.gameObject;
        dimImage = dim;

        Image panel = UiFactory.Panel(dim.rectTransform, "Panel", Color.white);
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(680f, 460f));
        panelRect = panel.rectTransform;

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
        if (HackingSystem.Instance == null)
        {
            return;
        }

        if (HackingSystem.Instance.IsOnCooldown)
        {
            PlayCooldownShake();
            return;
        }

        if (HackingSystem.Instance.IsWaitingServerResponse)
        {
            return;
        }

        bool localSuccess = HackingSystem.Instance.SubmitAttempt(input);
        // 스텁(로컬) 모드에서는 SubmitAttempt가 성공/실패를 즉시 반환한다.
        if (localSuccess)
        {
            PlaySuccessClose();
        }
        // 서버 모드에서는 결과가 HackingSystem 콜백에서 ShowResultThenClose를 호출한다.
    }

    // 서버 응답 수신 후 HackingSystem이 호출 — 성공/실패에 따라 패널을 닫는다.
    public void ShowResultThenClose()
    {
        if (!IsOpen) return;

        string[] results = HackingSystem.Instance?.LastResults;
        bool success = results != null && System.Array.TrueForAll(results, r => r == "Hit");

        if (success)
        {
            PlaySuccessClose();
        }
        else
        {
            PlayCooldownShake();
        }
    }

    // 쿨타임 중 제출 거부 연출: 패널을 좌우로 짧게 흔든다.
    private void PlayCooldownShake()
    {
        panelRect.DOKill();
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.DOShakeAnchorPos(0.4f, new Vector2(24f, 0f), 18, 90, false, true);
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

        if (hackingSystem.IsOnCooldown)
        {
            messageText.text = $"쿨타임 {hackingSystem.CooldownRemaining:0.0}초";
            messageText.color = new Color(0.85f, 0.2f, 0.2f, 1f);
        }
        else
        {
            messageText.text = "해킹 가능";
            messageText.color = new Color(0.15f, 0.6f, 0.2f, 1f);
        }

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
