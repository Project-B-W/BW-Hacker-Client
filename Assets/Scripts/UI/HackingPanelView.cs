using UnityEngine;

public sealed class HackingPanelView : MonoBehaviour
{
    private const int PasswordLength = 5;

    public static HackingPanelView Instance { get; private set; }

    public bool IsOpen { get; private set; }

    private readonly bool[] input = new bool[PasswordLength];
    private readonly GUIStyle titleStyle = new GUIStyle();
    private readonly GUIStyle labelStyle = new GUIStyle();
    private readonly GUIStyle buttonStyle = new GUIStyle();
    private readonly GUIStyle blackPasswordStyle = new GUIStyle();
    private readonly GUIStyle whitePasswordStyle = new GUIStyle();
    private readonly GUIStyle resultStyle = new GUIStyle();
    private readonly GUIStyle panelStyle = new GUIStyle();
    private Texture2D blackTexture;
    private Texture2D whiteTexture;
    private Texture2D grayTexture;
    private Texture2D panelTexture;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        titleStyle.fontSize = 36;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.black;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        labelStyle.fontSize = 24;
        labelStyle.normal.textColor = Color.black;
        labelStyle.alignment = TextAnchor.MiddleCenter;

        buttonStyle.fontSize = 24;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.normal.textColor = Color.black;
        buttonStyle.alignment = TextAnchor.MiddleCenter;

        resultStyle.fontSize = 22;
        resultStyle.normal.textColor = Color.black;
        resultStyle.alignment = TextAnchor.MiddleCenter;

        blackTexture = CreateTexture(Color.black);
        whiteTexture = CreateTexture(Color.white);
        grayTexture = CreateTexture(new Color(0.76f, 0.76f, 0.76f, 1f));
        panelTexture = CreateTexture(Color.white);

        panelStyle.normal.background = panelTexture;
        panelStyle.border = new RectOffset(2, 2, 2, 2);

        ConfigurePasswordStyle(blackPasswordStyle, blackTexture);
        ConfigurePasswordStyle(whitePasswordStyle, whiteTexture);
    }

    public void Open()
    {
        IsOpen = true;
        ResetInput();
    }

    public void Close()
    {
        IsOpen = false;
    }

    private void OnGUI()
    {
        if (!IsOpen)
        {
            return;
        }

        GUI.depth = -100;

        Rect panelRect = new Rect((Screen.width - 620f) * 0.5f, (Screen.height - 400f) * 0.5f, 620f, 400f);
        GUI.Box(panelRect, GUIContent.none, panelStyle);

        GUI.Label(new Rect(panelRect.x + 24f, panelRect.y + 18f, 572f, 48f), "해킹 암호 입력", titleStyle);

        for (int i = 0; i < PasswordLength; i++)
        {
            Rect buttonRect = new Rect(panelRect.x + 95f + (i * 86f), panelRect.y + 96f, 68f, 68f);
            GUIStyle passwordStyle = input[i] ? blackPasswordStyle : whitePasswordStyle;

            if (GUI.Button(buttonRect, GUIContent.none, passwordStyle))
            {
                input[i] = !input[i];
            }
        }

        DrawResults(panelRect);

        if (GUI.Button(new Rect(panelRect.x + 120f, panelRect.y + 322f, 150f, 46f), "제출", buttonStyle))
        {
            HackingSystem.Instance.SubmitAttempt(input);
        }

        if (GUI.Button(new Rect(panelRect.x + 350f, panelRect.y + 322f, 150f, 46f), "닫기", buttonStyle))
        {
            Close();
        }
    }

    private void DrawResults(Rect panelRect)
    {
        HackingSystem hackingSystem = HackingSystem.Instance;

        if (hackingSystem == null)
        {
            return;
        }

        string message = hackingSystem.IsOnCooldown
            ? $"{hackingSystem.LastMessage} ({hackingSystem.CooldownRemaining:0.0}초)"
            : hackingSystem.LastMessage;

        GUI.Label(new Rect(panelRect.x + 32f, panelRect.y + 192f, 556f, 34f), message, labelStyle);

        if (hackingSystem.LastResults == null)
        {
            return;
        }

        string resultText = string.Join(" / ", hackingSystem.LastResults);
        GUI.Label(new Rect(panelRect.x + 32f, panelRect.y + 238f, 556f, 34f), resultText, resultStyle);
    }

    private void ResetInput()
    {
        for (int i = 0; i < input.Length; i++)
        {
            input[i] = false;
        }
    }

    private void ConfigurePasswordStyle(GUIStyle style, Texture2D texture)
    {
        style.normal.background = texture;
        style.hover.background = texture;
        style.active.background = grayTexture;
        style.focused.background = texture;
        style.border = new RectOffset(2, 2, 2, 2);
        style.margin = new RectOffset(0, 0, 0, 0);
        style.padding = new RectOffset(0, 0, 0, 0);
    }

    private static Texture2D CreateTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
