using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 중앙 승/패 결과 패널만 담당한다. 상시 상태 정보는 우측 <see cref="MyFolderPanelView"/>로 통합됨.
/// </summary>
public sealed class HudView : MonoBehaviour
{
    private GameObject resultPanel;
    private TextMeshProUGUI resultTitle;
    private TextMeshProUGUI resultScore;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        Image panel = UiFactory.Panel(root, "ResultPanel", new Color(1f, 1f, 1f, 0.96f));
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(560f, 240f));
        resultPanel = panel.gameObject;

        resultTitle = UiFactory.Text(panel.rectTransform, "Title", 64f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(resultTitle.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 44f), new Vector2(540f, 96f));
        resultTitle.fontStyle = FontStyles.Bold;

        resultScore = UiFactory.Text(panel.rectTransform, "Score", 30f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(resultScore.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -54f), new Vector2(540f, 50f));

        resultPanel.SetActive(false);
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null || gameManager.PlayerData == null)
        {
            return;
        }

        bool gameOver = gameManager.State != GameState.Playing;
        if (resultPanel.activeSelf != gameOver)
        {
            resultPanel.SetActive(gameOver);
        }

        if (gameOver)
        {
            resultTitle.text = gameManager.State == GameState.Win ? "승리" : "패배";
            resultScore.text = $"다크웹 점수: {gameManager.PlayerData.DarkWebScore}/{gameManager.TargetDarkWebScore}";
        }
    }
}
