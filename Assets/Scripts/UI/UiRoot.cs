using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// 런타임에 화면 UI용 Canvas와 EventSystem을 보장하는 공용 진입점.
/// 모든 uGUI 뷰는 <see cref="Root"/> 아래에 위젯을 생성한다.
/// </summary>
public static class UiRoot
{
    private static RectTransform root;

    public static RectTransform Root
    {
        get
        {
            if (root == null)
            {
                Build();
            }

            return root;
        }
    }

    private static void Build()
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        var canvasObject = new GameObject("UICanvas");

        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        root = (RectTransform)canvasObject.transform;
    }
}
