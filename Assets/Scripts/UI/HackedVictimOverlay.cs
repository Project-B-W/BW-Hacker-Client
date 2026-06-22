using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 내가 해킹 피해를 입었을 때(S_HACKED, victimSlot == 내 슬롯) 표시하는 피격 UI.
/// 화면 전체 빨간 플래시 + "해킹당했습니다!" 큰 텍스트 + 카메라 흔들림.
/// </summary>
public sealed class HackedVictimOverlay : MonoBehaviour
{
    private static HackedVictimOverlay instance;

    private Image flashImage;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI subText;
    private GameObject root;
    private Sequence seq;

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

        // ── 루트 (전체화면, raycasts 차단 안 함) ──────────────────────────
        var rootGo = new GameObject("HackedVictimOverlay", typeof(RectTransform));
        root = rootGo;
        var rootRt = (RectTransform)rootGo.transform;
        rootRt.SetParent(uiRoot, false);
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        var rootCg = rootGo.AddComponent<CanvasGroup>();
        rootCg.blocksRaycasts = false;
        rootCg.interactable = false;

        // ── 전체화면 빨간 플래시 ──────────────────────────────────────────
        var flashGo = new GameObject("Flash", typeof(Image));
        var flashRt = (RectTransform)flashGo.transform;
        flashRt.SetParent(rootRt, false);
        flashRt.anchorMin = Vector2.zero;
        flashRt.anchorMax = Vector2.one;
        flashRt.offsetMin = Vector2.zero;
        flashRt.offsetMax = Vector2.zero;
        flashImage = flashGo.GetComponent<Image>();
        flashImage.color = new Color(0.9f, 0f, 0f, 0f);
        var flashCg = flashGo.AddComponent<CanvasGroup>();
        flashCg.blocksRaycasts = false;
        flashCg.interactable = false;

        // ── "해킹당했습니다!" 타이틀 ──────────────────────────────────────
        var titleGo = new GameObject("Title", typeof(RectTransform));
        var titleRt = (RectTransform)titleGo.transform;
        titleRt.SetParent(rootRt, false);
        titleRt.anchorMin = new Vector2(0f, 0.5f);
        titleRt.anchorMax = new Vector2(1f, 0.75f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        titleText = titleGo.AddComponent<TextMeshProUGUI>();
        titleText.text = "해킹당했습니다!";
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.fontSize = 110f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = new Color(1f, 1f, 1f, 1f);
        titleText.outlineWidth = 0.3f;
        titleText.outlineColor = new Color(0.6f, 0f, 0f, 1f);

        // ── 서브 텍스트 (개인정보 파일 1개 유실) ─────────────────────────
        var subGo = new GameObject("Sub", typeof(RectTransform));
        var subRt = (RectTransform)subGo.transform;
        subRt.SetParent(rootRt, false);
        subRt.anchorMin = new Vector2(0f, 0.38f);
        subRt.anchorMax = new Vector2(1f, 0.52f);
        subRt.offsetMin = Vector2.zero;
        subRt.offsetMax = Vector2.zero;

        subText = subGo.AddComponent<TextMeshProUGUI>();
        subText.text = "개인정보 파일 1개를 잃었습니다";
        subText.alignment = TextAlignmentOptions.Center;
        subText.fontSize = 48f;
        subText.fontStyle = FontStyles.Bold;
        subText.color = new Color(1f, 0.7f, 0.7f, 1f);
        subText.outlineWidth = 0.2f;
        subText.outlineColor = new Color(0f, 0f, 0f, 1f);
    }

    public static void Show()
    {
        if (instance == null)
        {
            var go = new GameObject("HackedVictimOverlay");
            instance = go.AddComponent<HackedVictimOverlay>();
        }

        instance.PlayHit();
    }

    private void PlayHit()
    {
        seq?.Kill();

        root.SetActive(true);
        root.transform.SetAsLastSibling();

        // 초기 상태
        flashImage.color = new Color(0.9f, 0f, 0f, 0f);
        titleText.color = new Color(1f, 1f, 1f, 0f);
        subText.color = new Color(1f, 0.7f, 0.7f, 0f);
        titleText.transform.localScale = Vector3.one * 1.4f;

        seq = DOTween.Sequence();

        // 0.0s — 빨간 플래시 순간 점등 (알파 0 → 0.75)
        seq.Append(flashImage.DOFade(0.75f, 0.08f).SetEase(Ease.OutQuad));

        // 0.08s — 타이틀 텍스트 등장 + 스케일 1.4 → 1.0 (쿵 하는 느낌)
        seq.Join(titleText.DOFade(1f, 0.12f));
        seq.Join(titleText.transform.DOScale(1f, 0.18f).SetEase(Ease.OutBack));

        // 0.2s — 플래시 점점 어두워짐 (0.75 → 0.35), 서브텍스트 등장
        seq.Append(flashImage.DOFade(0.35f, 0.15f));
        seq.Join(subText.DOFade(1f, 0.2f));

        // 0.4s — 0.25초 깜빡임 (2회)
        seq.Append(flashImage.DOFade(0.55f, 0.12f).SetLoops(4, LoopType.Yoyo));

        // 1.2s — 전체 페이드아웃 (1.2초간)
        seq.Append(flashImage.DOFade(0f, 1.2f));
        seq.Join(titleText.DOFade(0f, 1.0f).SetDelay(0.2f));
        seq.Join(subText.DOFade(0f, 0.9f).SetDelay(0.3f));

        seq.OnComplete(() => root.SetActive(false));

        // 카메라 흔들림 (월드 카메라)
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.DOShakePosition(0.45f, 0.25f, 18, 90f)
               .SetLink(cam.gameObject);
        }
    }

    private void OnDestroy()
    {
        seq?.Kill();
        if (instance == this) instance = null;
    }
}
