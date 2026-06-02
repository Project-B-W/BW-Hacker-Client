using UnityEngine;

public sealed class DownloadProgressView : MonoBehaviour
{
    private readonly GUIStyle labelStyle = new GUIStyle();
    private readonly GUIStyle backgroundStyle = new GUIStyle();
    private readonly GUIStyle fillStyle = new GUIStyle();

    private Texture2D backgroundTexture;
    private Texture2D fillTexture;

    private void Awake()
    {
        labelStyle.fontSize = 24;
        labelStyle.normal.textColor = Color.black;

        backgroundTexture = CreateTexture(new Color(0.82f, 0.82f, 0.82f, 1f));
        fillTexture = CreateTexture(Color.black);

        backgroundStyle.normal.background = backgroundTexture;
        fillStyle.normal.background = fillTexture;
    }

    private void OnGUI()
    {
        DownloadSystem downloadSystem = DownloadSystem.Instance;

        if (downloadSystem == null || !downloadSystem.IsDownloading || downloadSystem.CurrentFile == null)
        {
            return;
        }

        GUI.depth = 8;

        Rect labelRect = new Rect(16f, 150f, 420f, 36f);
        Rect backgroundRect = new Rect(16f, 190f, 320f, 22f);
        Rect fillRect = new Rect(
            backgroundRect.x,
            backgroundRect.y,
            backgroundRect.width * downloadSystem.Progress,
            backgroundRect.height);

        GUI.Label(
            labelRect,
            $"다운로드 중... 크기 {downloadSystem.CurrentFile.Size}",
            labelStyle);
        GUI.Box(backgroundRect, GUIContent.none, backgroundStyle);
        GUI.Box(fillRect, GUIContent.none, fillStyle);
    }

    private static Texture2D CreateTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
