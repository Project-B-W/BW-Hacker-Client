using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 파일 획득 전 무작위 문자열 입력을 요구하는 검증 모달.
/// </summary>
public sealed class NotARobotChallengeView : MonoBehaviour
{
    private const int ChallengeLength = 8;
    private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";

    public static NotARobotChallengeView Instance { get; private set; }

    public bool IsOpen { get; private set; }

    private GameObject modalRoot;
    private TextMeshProUGUI challengeLabel;
    private TextMeshProUGUI feedbackLabel;
    private TMP_InputField inputField;
    private string expectedText;
    private Action onVerified;
    private Action onCancelled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        Build();
        modalRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Open(Action verified, Action cancelled)
    {
        onVerified = verified;
        onCancelled = cancelled;
        expectedText = GenerateChallengeText();
        challengeLabel.text = expectedText;
        feedbackLabel.text = "";
        inputField.text = "";

        IsOpen = true;
        modalRoot.SetActive(true);
        modalRoot.transform.SetAsLastSibling();
        StartCoroutine(FocusInputNextFrame());
    }

    public void Dismiss()
    {
        IsOpen = false;
        modalRoot.SetActive(false);
        onVerified = null;
        onCancelled = null;
    }

    private void Verify()
    {
        if (!IsOpen)
        {
            return;
        }

        if (!string.Equals(inputField.text, expectedText, StringComparison.Ordinal))
        {
            feedbackLabel.text = "문자열이 일치하지 않습니다.";
            inputField.text = "";
            inputField.ActivateInputField();
            return;
        }

        Action callback = onVerified;
        Dismiss();
        callback?.Invoke();
    }

    private void Cancel()
    {
        if (!IsOpen)
        {
            return;
        }

        Action callback = onCancelled;
        Dismiss();
        callback?.Invoke();
    }

    private void Build()
    {
        RectTransform root = UiRoot.Root;

        Image dim = UiFactory.Panel(root, "NotARobotModal", new Color(0f, 0f, 0f, 0.6f));
        UiFactory.Stretch(dim.rectTransform, Vector2.zero, Vector2.zero);
        modalRoot = dim.gameObject;

        Image panel = UiFactory.Panel(dim.rectTransform, "Panel", Color.white);
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(720f, 470f));

        TextMeshProUGUI title = UiFactory.Text(panel.rectTransform, "Title", 42f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 176f), new Vector2(660f, 60f));
        title.fontStyle = FontStyles.Bold;
        title.text = "I'm not a robot";

        TextMeshProUGUI hint = UiFactory.Text(panel.rectTransform, "Hint", 23f, new Color(0.25f, 0.25f, 0.25f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(hint.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 124f), new Vector2(650f, 38f));
        hint.text = "아래 문자열을 그대로 입력하세요. (대소문자 구분)";

        Image challengeBox = UiFactory.Panel(panel.rectTransform, "Challenge", new Color(0.93f, 0.93f, 0.93f, 1f));
        UiFactory.Place(challengeBox.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 58f), new Vector2(440f, 72f));
        AddOutline(challengeBox.gameObject, 0.35f);

        challengeLabel = UiFactory.Text(challengeBox.rectTransform, "Text", 38f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Stretch(challengeLabel.rectTransform, Vector2.zero, Vector2.zero);
        challengeLabel.fontStyle = FontStyles.Bold;
        challengeLabel.characterSpacing = 8f;

        BuildInputField(panel.rectTransform);

        feedbackLabel = UiFactory.Text(panel.rectTransform, "Feedback", 20f, new Color(0.8f, 0.1f, 0.1f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(feedbackLabel.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -88f), new Vector2(620f, 30f));

        Button cancel = UiFactory.Button(panel.rectTransform, "Cancel", new Color(0.82f, 0.82f, 0.82f, 1f));
        UiFactory.Place(cancel.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(-130f, -164f), new Vector2(190f, 58f));
        SetButtonLabel(cancel, "취소", Color.black);
        cancel.onClick.AddListener(Cancel);

        Button confirm = UiFactory.Button(panel.rectTransform, "Confirm", new Color(0.12f, 0.12f, 0.12f, 1f));
        UiFactory.Place(confirm.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(130f, -164f), new Vector2(220f, 58f));
        SetButtonLabel(confirm, "확인", Color.white);
        confirm.onClick.AddListener(Verify);
    }

    private void BuildInputField(RectTransform parent)
    {
        Image background = UiFactory.Panel(parent, "Input", Color.white);
        UiFactory.Place(background.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -38f), new Vector2(440f, 58f));
        AddOutline(background.gameObject, 0.55f);

        inputField = background.gameObject.AddComponent<TMP_InputField>();
        inputField.targetGraphic = background;
        inputField.lineType = TMP_InputField.LineType.SingleLine;
        inputField.contentType = TMP_InputField.ContentType.Standard;
        inputField.characterLimit = ChallengeLength;

        TextMeshProUGUI text = UiFactory.Text(background.rectTransform, "Text", 29f, Color.black, TextAlignmentOptions.MidlineLeft);
        UiFactory.Stretch(text.rectTransform, new Vector2(18f, 6f), new Vector2(-18f, -6f));
        text.raycastTarget = true;
        inputField.textViewport = text.rectTransform;
        inputField.textComponent = text;

        TextMeshProUGUI placeholder = UiFactory.Text(background.rectTransform, "Placeholder", 24f, new Color(0.5f, 0.5f, 0.5f, 1f), TextAlignmentOptions.MidlineLeft);
        UiFactory.Stretch(placeholder.rectTransform, new Vector2(18f, 6f), new Vector2(-18f, -6f));
        placeholder.fontStyle = FontStyles.Italic;
        placeholder.text = "문자열 입력";
        inputField.placeholder = placeholder;
        inputField.onSubmit.AddListener(_ => Verify());
    }

    private static void SetButtonLabel(Button button, string value, Color color)
    {
        TextMeshProUGUI label = UiFactory.Text((RectTransform)button.transform, "Label", 26f, color, TextAlignmentOptions.Center);
        UiFactory.Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
        label.fontStyle = FontStyles.Bold;
        label.text = value;
    }

    private static void AddOutline(GameObject target, float alpha)
    {
        var outline = target.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, alpha);
        outline.effectDistance = new Vector2(2f, -2f);
    }

    private static string GenerateChallengeText()
    {
        var builder = new StringBuilder(ChallengeLength);
        for (int i = 0; i < ChallengeLength; i++)
        {
            builder.Append(Characters[UnityEngine.Random.Range(0, Characters.Length)]);
        }

        return builder.ToString();
    }

    private IEnumerator FocusInputNextFrame()
    {
        yield return null;
        inputField.Select();
        inputField.ActivateInputField();
    }
}
