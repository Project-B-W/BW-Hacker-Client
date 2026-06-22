using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 다운로드 중일 때만 표시되는 진행 바 UI(uGUI/TMP).
/// </summary>
public sealed class DownloadProgressView : MonoBehaviour
{
    private const float BarWidth = 360f;

    private GameObject container;
    private TextMeshProUGUI label;
    private RectTransform fill;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        Image background = UiFactory.Panel(root, "DownloadPanel", new Color(1f, 1f, 1f, 0f));
        background.raycastTarget = false;
        UiFactory.Place(background.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(16f, -184f), new Vector2(560f, 80f));
        container = background.gameObject;

        label = UiFactory.Text(background.rectTransform, "Label", 26f, Color.black, TextAlignmentOptions.MidlineLeft);
        UiFactory.Place(label.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(4f, -2f), new Vector2(556f, 36f));

        Image barBackground = UiFactory.Panel(background.rectTransform, "BarBg", new Color(0.82f, 0.82f, 0.82f, 1f));
        barBackground.raycastTarget = false;
        UiFactory.Place(barBackground.rectTransform, UiFactory.TopLeft, UiFactory.TopLeft, new Vector2(4f, -44f), new Vector2(BarWidth, 26f));

        Image fillImage = UiFactory.Panel(barBackground.rectTransform, "Fill", Color.black);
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
        DownloadSystem downloadSystem = DownloadSystem.Instance;
        bool active = downloadSystem != null && downloadSystem.IsDownloading && downloadSystem.CurrentFile != null;

        if (container.activeSelf != active)
        {
            container.SetActive(active);
        }

        if (!active)
        {
            return;
        }

        label.text = $"다운로드 중... 크기 {downloadSystem.CurrentFile.Size}";
        fill.sizeDelta = new Vector2(BarWidth * Mathf.Clamp01(downloadSystem.Progress), 0f);
    }
}
