using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// S_HAKCED_ALERT 수신 시 3초간 화면 가장자리를 빨간색으로 깜빡이며
/// 어떤 플레이어가 해킹하고 있는지 텍스트를 표시한다.
/// </summary>
public sealed class HackedAlertOverlay : MonoBehaviour
{
    private static HackedAlertOverlay instance;

    private Image borderImage;
    private TextMeshProUGUI alertText;
    private GameObject root;
    private Tween blinkTween;
    private Tween timerTween;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        Build();
        root.SetActive(false);
    }

    private void Build()
    {
        RectTransform uiRoot = UiRoot.Root;

        // 전체 화면을 덮는 루트 (레이캐스트 차단 없음)
        var rootGo = new GameObject("HackedAlertOverlay", typeof(RectTransform));
        root = rootGo;
        var rootRt = (RectTransform)rootGo.transform;
        rootRt.SetParent(uiRoot, false);
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        // 반투명 빨간 테두리 (이미지를 full-stretch로 깔고 alpha만 제어)
        var borderGo = new GameObject("Border", typeof(Image));
        var borderRt = (RectTransform)borderGo.transform;
        borderRt.SetParent(rootRt, false);
        borderRt.anchorMin = Vector2.zero;
        borderRt.anchorMax = Vector2.one;
        borderRt.offsetMin = Vector2.zero;
        borderRt.offsetMax = Vector2.zero;
        borderImage = borderGo.GetComponent<Image>();
        borderImage.color = new Color(1f, 0f, 0f, 0f);
        // 테두리 효과: 가장자리만 빨갛게 — Filled Type을 쓰거나 단순히 반투명 오버레이로 처리
        // 여기서는 전체 오버레이지만 alpha를 0.25로 제한해 배경이 보이도록 한다.
        var canvasGroup = borderGo.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        // 경고 텍스트 (화면 상단 중앙)
        var textGo = new GameObject("AlertText", typeof(RectTransform));
        var textRt = (RectTransform)textGo.transform;
        textRt.SetParent(rootRt, false);
        textRt.anchorMin = new Vector2(0f, 0.75f);
        textRt.anchorMax = new Vector2(1f, 1f);
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        alertText = textGo.AddComponent<TextMeshProUGUI>();
        alertText.alignment = TextAlignmentOptions.Center;
        alertText.fontSize = 42f;
        alertText.fontStyle = FontStyles.Bold;
        alertText.color = new Color(1f, 0.2f, 0.2f, 1f);
        alertText.outlineWidth = 0.2f;
        alertText.outlineColor = new Color(0f, 0f, 0f, 1f);
    }

    public static void Show(byte hackerSlot)
    {
        if (instance == null)
        {
            // 씬에 없으면 동적 생성
            var go = new GameObject("HackedAlertOverlay");
            instance = go.AddComponent<HackedAlertOverlay>();
        }

        instance.PlayAlert(hackerSlot);
    }

    private void PlayAlert(byte hackerSlot)
    {
        // 이전 트윈 종료
        blinkTween?.Kill();
        timerTween?.Kill();

        string slotName = $"플레이어 {hackerSlot}";
        alertText.text = $"⚠ {slotName}이(가) 해킹 시도 중!";

        root.SetActive(true);
        root.transform.SetAsLastSibling();

        // 빨간 오버레이 깜빡임 (0.4초 주기로 반복)
        borderImage.color = new Color(1f, 0f, 0f, 0f);
        blinkTween = borderImage
            .DOFade(0.28f, 0.4f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        // 3초 후 자동 종료
        timerTween = DOVirtual.DelayedCall(3f, Hide);
    }

    private void Hide()
    {
        blinkTween?.Kill();
        blinkTween = null;
        borderImage.color = new Color(1f, 0f, 0f, 0f);
        root.SetActive(false);
    }

    private void OnDestroy()
    {
        blinkTween?.Kill();
        timerTween?.Kill();
        if (instance == this) instance = null;
    }
}
