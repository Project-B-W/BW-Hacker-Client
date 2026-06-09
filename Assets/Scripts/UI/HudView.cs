using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 중앙 승/패 결과 패널만 담당한다. 상시 상태 정보는 우측 <see cref="MyFolderPanelView"/>로 통합됨.
/// 결과 화면에서 다시하기(로그인 씬으로)·종료(게임 종료) 버튼을 제공한다.
/// </summary>
public sealed class HudView : MonoBehaviour
{
    [SerializeField] private string loginSceneName = "LoginScene";

    private GameObject resultPanel;
    private TextMeshProUGUI resultTitle;
    private TextMeshProUGUI resultScore;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        Image panel = UiFactory.Panel(root, "ResultPanel", new Color(1f, 1f, 1f, 0.97f));
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(580f, 360f));
        resultPanel = panel.gameObject;

        resultTitle = UiFactory.Text(panel.rectTransform, "Title", 64f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(resultTitle.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 110f), new Vector2(540f, 96f));
        resultTitle.fontStyle = FontStyles.Bold;

        resultScore = UiFactory.Text(panel.rectTransform, "Score", 30f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(resultScore.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 20f), new Vector2(540f, 50f));

        BuildButton(panel.rectTransform, "Restart", "다시하기", new Vector2(-130f, -90f), new Color(0.15f, 0.15f, 0.15f, 1f), Color.white, Restart);
        BuildButton(panel.rectTransform, "Quit", "종료", new Vector2(130f, -90f), new Color(0.78f, 0.2f, 0.2f, 1f), Color.white, QuitGame);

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
            if (gameOver)
            {
                resultPanel.transform.SetAsLastSibling();
            }
        }

        if (gameOver)
        {
            resultTitle.text = gameManager.State == GameState.Win ? "승리" : "패배";
            resultScore.text = $"다크웹 점수: {gameManager.PlayerData.DarkWebScore}/{gameManager.TargetDarkWebScore}";
        }
    }

    private void Restart()
    {
        // 처음 닉네임 입력 화면으로 돌아간다.
        SceneManager.LoadScene(loginSceneName);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void BuildButton(RectTransform parent, string name, string label, Vector2 position, Color background, Color textColor, UnityEngine.Events.UnityAction onClick)
    {
        Button button = UiFactory.Button(parent, name, background);
        UiFactory.Place(button.image.rectTransform, UiFactory.Center, UiFactory.Center, position, new Vector2(220f, 64f));

        TextMeshProUGUI text = UiFactory.Text(button.image.rectTransform, "Label", 28f, textColor, TextAlignmentOptions.Center);
        UiFactory.Stretch(text.rectTransform, Vector2.zero, Vector2.zero);
        text.fontStyle = FontStyles.Bold;
        text.text = label;

        button.onClick.AddListener(onClick);
    }
}
