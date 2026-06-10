using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 다크웹 업로드 대기 중일 때 표시되는 진행 바 UI.
/// DownloadProgressView 바로 아래에 배치해 동일한 스타일을 유지한다.
/// </summary>
public sealed class DarkWebUploadView : MonoBehaviour
{
    private const float BarWidth = 360f;

    private GameObject container;
    private TextMeshProUGUI label;
    private RectTransform fill;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        // DownloadProgressView(y=-184)보다 아래 배치
        Image background = UiFactory.Panel(root, "DarkWebUploadPanel", new Color(1f, 1f, 1f, 0f));
        background.raycastTarget = false;
        UiFactory.Place(background.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(16f, -278f), new Vector2(560f, 80f));
        container = background.gameObject;

        label = UiFactory.Text(background.rectTransform, "Label", 26f, Color.black, TextAlignmentOptions.MidlineLeft);
        UiFactory.Place(label.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(4f, -2f), new Vector2(556f, 36f));

        Image barBackground = UiFactory.Panel(background.rectTransform, "BarBg", new Color(0.82f, 0.82f, 0.82f, 1f));
        barBackground.raycastTarget = false;
        UiFactory.Place(barBackground.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(4f, -44f), new Vector2(BarWidth, 26f));

        Image fillImage = UiFactory.Panel(barBackground.rectTransform, "Fill", new Color(0.1f, 0.75f, 0.2f, 1f));
        fillImage.raycastTarget = false;
        fill = fillImage.rectTransform;
        fill.anchorMin = new Vector2(0f, 0f);
        fill.anchorMax = new Vector2(0f, 1f);
        fill.pivot = new Vector2(0f, 0.5f);
        fill.anchoredPosition = Vector2.zero;
        fill.sizeDelta = new Vector2(0f, 0f);

        container.SetActive(false);
    }

    private void Update()
    {
        DarkWebSystem ds = DarkWebSystem.Instance;
        bool active = ds != null && ds.IsUploading;

        if (container.activeSelf != active)
        {
            container.SetActive(active);
        }

        if (!active) return;

        label.text = "다크웹 업로드 중...";
        fill.sizeDelta = new Vector2(BarWidth * ds.UploadProgress, 0f);
    }
}
