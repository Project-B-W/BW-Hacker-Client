using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// uGUI 위젯 생성을 간결하게 하기 위한 헬퍼. 모든 텍스트는 TMP 기본 폰트
/// (난눔고딕 SDF)를 사용하므로 한글이 정상 렌더링된다.
/// </summary>
public static class UiFactory
{
    public static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    public static RectTransform Rect(RectTransform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    /// <summary>anchor/pivot을 한 점으로 고정하고 명시 크기로 배치한다.</summary>
    public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPosition;
    }

    /// <summary>부모 영역을 가득 채우도록 스트레치한다.</summary>
    public static void Stretch(RectTransform rt, Vector2 padMin, Vector2 padMax)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = Center;
        rt.offsetMin = padMin;
        rt.offsetMax = padMax;
    }

    public static Image Panel(RectTransform parent, string name, Color color)
    {
        RectTransform rt = Rect(parent, name);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return img;
    }

    public static TextMeshProUGUI Text(RectTransform parent, string name, float fontSize, Color color, TextAlignmentOptions align)
    {
        RectTransform rt = Rect(parent, name);
        var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = align;
        text.richText = false;
        text.raycastTarget = false;
        return text;
    }

    public static Button Button(RectTransform parent, string name, Color background)
    {
        Image image = Panel(parent, name, background);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        return button;
    }
}
