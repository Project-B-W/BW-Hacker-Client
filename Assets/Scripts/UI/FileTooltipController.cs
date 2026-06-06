using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 마우스 아래의 파일을 Physics2D로 감지해 파일 메타데이터 툴팁(uGUI/TMP)을 표시한다.
/// 기존 FileObject.OnGUI 툴팁을 대체한다.
/// </summary>
public sealed class FileTooltipController : MonoBehaviour
{
    private RectTransform canvasRect;
    private GameObject tooltip;
    private RectTransform tooltipRect;
    private TextMeshProUGUI tooltipText;

    private void Start()
    {
        canvasRect = UiRoot.Root;

        Image background = UiFactory.Panel(canvasRect, "FileTooltip", new Color(1f, 1f, 1f, 0.96f));
        background.raycastTarget = false;
        tooltipRect = background.rectTransform;
        UiFactory.Place(tooltipRect, UiFactory.Center, UiFactory.TopLeft, Vector2.zero, new Vector2(300f, 180f));

        var outline = background.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.5f);
        outline.effectDistance = new Vector2(2f, -2f);
        tooltip = background.gameObject;

        tooltipText = UiFactory.Text(tooltipRect, "Text", 24f, Color.black, TextAlignmentOptions.TopLeft);
        RectTransform textRect = tooltipText.rectTransform;
        UiFactory.Stretch(textRect, new Vector2(14f, 12f), new Vector2(-14f, -12f));

        tooltip.SetActive(false);
    }

    private void Update()
    {
        if (Camera.main == null || Mouse.current == null)
        {
            Hide();
            return;
        }

        if (HackingPanelView.Instance != null && HackingPanelView.Instance.IsOpen)
        {
            Hide();
            return;
        }

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Collider2D hit = Physics2D.OverlapPoint(new Vector2(worldPosition.x, worldPosition.y));
        FileObject file = hit != null ? hit.GetComponent<FileObject>() : null;

        if (file == null || file.File == null)
        {
            Hide();
            return;
        }

        CollectedFile data = file.File;
        tooltipText.text = $"{data.FileName}\n크기: {data.Size}\n가치: {data.Value}\n위험도: {data.Risk}";

        if (!tooltip.activeSelf)
        {
            tooltip.SetActive(true);
        }

        tooltip.transform.SetAsLastSibling();
        PositionTooltip(screenPosition);
    }

    private void PositionTooltip(Vector2 screenPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 local);

        Vector2 position = local + new Vector2(18f, -18f);
        Vector2 size = tooltipRect.sizeDelta;
        float halfWidth = canvasRect.rect.width * 0.5f;
        float halfHeight = canvasRect.rect.height * 0.5f;

        if (position.x + size.x > halfWidth)
        {
            position.x = local.x - 18f - size.x;
        }

        if (position.y - size.y < -halfHeight)
        {
            position.y = local.y + 18f + size.y;
        }

        tooltipRect.anchoredPosition = position;
    }

    private void Hide()
    {
        if (tooltip != null && tooltip.activeSelf)
        {
            tooltip.SetActive(false);
        }
    }
}
