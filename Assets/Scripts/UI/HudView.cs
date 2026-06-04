using UnityEngine;

public sealed class HudView : MonoBehaviour
{
    private readonly GUIStyle labelStyle = new GUIStyle();
    private readonly GUIStyle resultLabelStyle = new GUIStyle();
    private readonly GUIStyle panelStyle = new GUIStyle();
    private Texture2D panelTexture;

    private void Awake()
    {
        labelStyle.fontSize = 24;
        labelStyle.normal.textColor = Color.black;
        labelStyle.padding = new RectOffset(12, 12, 6, 6);

        resultLabelStyle.fontSize = 44;
        resultLabelStyle.fontStyle = FontStyle.Bold;
        resultLabelStyle.alignment = TextAnchor.MiddleCenter;
        resultLabelStyle.normal.textColor = Color.black;

        panelTexture = CreateTexture(new Color(1f, 1f, 1f, 0.88f));
        panelStyle.normal.background = panelTexture;
    }

    private void OnGUI()
    {
        if (GameManager.Instance == null || GameManager.Instance.PlayerData == null)
        {
            return;
        }

        PlayerData playerData = GameManager.Instance.PlayerData;
        PlayerData dummyData = GameManager.Instance.DummyPlayerData;

        GUI.depth = 10;
        GUI.Box(new Rect(12f, 10f, 720f, 132f), GUIContent.none, panelStyle);

        GUI.Label(
            new Rect(20f, 18f, 700f, 34f),
            $"개인정보 파일: {playerData.PersonalFileCount}    보유 파일: {playerData.InventoryFileCount}    다크웹 점수: {playerData.DarkWebScore}",
            labelStyle);

        GUI.Label(
            new Rect(20f, 58f, 700f, 34f),
            $"더미 개인정보 파일: {(dummyData != null ? dummyData.PersonalFileCount : 0)}",
            labelStyle);

        GUI.Label(
            new Rect(20f, 98f, 700f, 34f),
            GetHackingStatusText(),
            labelStyle);

        DrawResultPanel(GameManager.Instance);
    }

    private static string GetHackingStatusText()
    {
        if (HackingSystem.Instance == null)
        {
            return "해킹 상태: 준비 안 됨";
        }

        if (HackingSystem.Instance.IsOnCooldown)
        {
            return $"해킹 상태: 쿨타임 {HackingSystem.Instance.CooldownRemaining:0.0}초";
        }

        return "해킹 상태: 준비됨";
    }

    private void DrawResultPanel(GameManager gameManager)
    {
        if (gameManager.State == GameState.Playing)
        {
            return;
        }

        string resultText = gameManager.State == GameState.Win
            ? "승리"
            : "패배";

        float width = 420f;
        float height = 160f;
        float x = (Screen.width - width) * 0.5f;
        float y = (Screen.height - height) * 0.5f;

        GUI.Box(new Rect(x, y, width, height), GUIContent.none, panelStyle);
        GUI.Label(new Rect(x, y + 24f, width, 60f), resultText, resultLabelStyle);
        GUI.Label(
            new Rect(x, y + 96f, width, 40f),
            $"다크웹 점수: {gameManager.PlayerData.DarkWebScore}/{gameManager.TargetDarkWebScore}",
            labelStyle);
    }

    private static Texture2D CreateTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
