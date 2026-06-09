using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 우측에 상시 표시되는 통합 정보 패널.
/// 상태(개인정보/보유/다크웹/더미/해킹), 현재 암호(+재설정),
/// 보유 파일 목록(스크롤)과 총 가치/용량, 보유 증강을 보여준다.
/// </summary>
public sealed class MyFolderPanelView : MonoBehaviour
{
    private const int PasswordLength = PlayerData.PasswordLength;

    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);
    private static readonly Color SecurityColor = new Color(0.96f, 0.5f, 0.13f, 1f);
    private static readonly Color HackingColor = new Color(0.85f, 0.2f, 0.2f, 1f);

    private readonly Image[] cells = new Image[PasswordLength];

    private TextMeshProUGUI statusFiles;
    private TextMeshProUGUI statusDarkWeb;
    private TextMeshProUGUI statusDummy;
    private TextMeshProUGUI statusHacking;
    private TextMeshProUGUI totalsLabel;
    private RectTransform fileContent;
    private RectTransform augmentContent;

    private int lastInventorySignature = -1;
    private int lastAugmentCount = -1;

    private void Start()
    {
        RectTransform root = UiRoot.Root;

        Image panel = UiFactory.Panel(root, "MyFolderPanel", new Color(1f, 1f, 1f, 0.92f));
        UiFactory.Place(panel.rectTransform, TopRight, TopRight, new Vector2(-16f, -16f), new Vector2(380f, 1000f));
        RectTransform p = panel.rectTransform;

        string nickname = GameManager.Instance != null ? GameManager.Instance.PlayerNickname : "Player";
        Title(p, $"내 폴더 ({nickname})", -12f, 34f);

        statusFiles = StatusLine(p, -52f);
        statusDarkWeb = StatusLine(p, -80f);
        statusDummy = StatusLine(p, -108f);
        statusHacking = StatusLine(p, -136f);

        Header(p, "현재 암호", -174f);
        BuildPasswordCells(p, -206f);
        BuildResetButton(p, -264f);

        Header(p, "보유 파일", -320f);
        totalsLabel = UiFactory.Text(p, "Totals", 20f, new Color(0.25f, 0.25f, 0.25f, 1f), TextAlignmentOptions.MidlineLeft);
        UiFactory.Place(totalsLabel.rectTransform, TopLeft, TopLeft, new Vector2(14f, -350f), new Vector2(352f, 24f));

        fileContent = BuildScroll(p, "FileList", new Vector2(12f, -380f), new Vector2(356f, 300f));

        Header(p, "보유 증강", -690f);
        augmentContent = BuildScroll(p, "AugmentList", new Vector2(12f, -722f), new Vector2(356f, 266f));
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null || gameManager.PlayerData == null)
        {
            return;
        }

        PlayerData playerData = gameManager.PlayerData;
        PlayerData dummyData = gameManager.DummyPlayerData;

        statusFiles.text = $"개인정보 파일: {playerData.PersonalFileCount}    보유 파일: {playerData.InventoryFileCount}";
        statusDarkWeb.text = $"다크웹 점수: {playerData.DarkWebScore} / {gameManager.TargetDarkWebScore}";
        int dummyLocks = dummyData != null ? dummyData.PersonalFileCount : 0;
        int dummyStash = DummyPlayerActor.Instance != null ? DummyPlayerActor.Instance.CollectedFiles : 0;
        int dummyScore = dummyData != null ? dummyData.DarkWebScore : 0;
        statusDummy.text = $"더미 자물쇠 {dummyLocks} · 수집 {dummyStash} · 다크웹 {dummyScore}";
        statusHacking.text = GetHackingStatusText();

        RefreshPasswordCells(playerData);
        RefreshFiles(playerData);
        RefreshAugments();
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

    // === 구성 ===

    private static void Title(RectTransform parent, string text, float y, float height)
    {
        TextMeshProUGUI title = UiFactory.Text(parent, "Title", 30f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, TopLeft, TopLeft, new Vector2(12f, y), new Vector2(356f, height));
        title.fontStyle = FontStyles.Bold;
        title.text = text;
    }

    private static TextMeshProUGUI StatusLine(RectTransform parent, float y)
    {
        TextMeshProUGUI line = UiFactory.Text(parent, "Status", 21f, Color.black, TextAlignmentOptions.MidlineLeft);
        UiFactory.Place(line.rectTransform, TopLeft, TopLeft, new Vector2(14f, y), new Vector2(352f, 26f));
        return line;
    }

    private static void Header(RectTransform parent, string text, float y)
    {
        TextMeshProUGUI header = UiFactory.Text(parent, "H_" + text, 23f, new Color(0.1f, 0.1f, 0.1f, 1f), TextAlignmentOptions.MidlineLeft);
        UiFactory.Place(header.rectTransform, TopLeft, TopLeft, new Vector2(14f, y), new Vector2(352f, 28f));
        header.fontStyle = FontStyles.Bold;
        header.text = text;
    }

    private void BuildPasswordCells(RectTransform parent, float y)
    {
        const float size = 52f;
        const float gap = 8f;
        for (int i = 0; i < PasswordLength; i++)
        {
            Image cell = UiFactory.Panel(parent, "PwCell" + i, Color.white);
            UiFactory.Place(cell.rectTransform, TopLeft, TopLeft, new Vector2(16f + i * (size + gap), y), new Vector2(size, size));

            var outline = cell.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(2f, -2f);

            cells[i] = cell;
        }
    }

    private void BuildResetButton(RectTransform parent, float y)
    {
        Button button = UiFactory.Button(parent, "ResetPassword", new Color(0.85f, 0.85f, 0.85f, 1f));
        UiFactory.Place(button.image.rectTransform, TopLeft, TopLeft, new Vector2(16f, y), new Vector2(180f, 44f));

        TextMeshProUGUI label = UiFactory.Text(button.image.rectTransform, "Label", 24f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
        label.fontStyle = FontStyles.Bold;
        label.text = "암호 재설정";

        button.onClick.AddListener(OnReset);
    }

    private static RectTransform BuildScroll(RectTransform parent, string name, Vector2 position, Vector2 size)
    {
        RectTransform root = UiFactory.Rect(parent, name);
        UiFactory.Place(root, TopLeft, TopLeft, position, size);

        var scrollRect = root.gameObject.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 24f;

        Image viewport = UiFactory.Panel(root, "Viewport", new Color(0f, 0f, 0f, 0.05f));
        UiFactory.Stretch(viewport.rectTransform, Vector2.zero, Vector2.zero);
        viewport.gameObject.AddComponent<RectMask2D>();
        scrollRect.viewport = viewport.rectTransform;

        RectTransform content = UiFactory.Rect(viewport.rectTransform, "Content");
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.offsetMin = Vector2.zero;
        content.offsetMax = Vector2.zero;

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 4f;
        layout.padding = new RectOffset(4, 4, 4, 4);

        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.content = content;
        return content;
    }

    // === 갱신 ===

    private void RefreshPasswordCells(PlayerData playerData)
    {
        bool[] password = playerData.GetPassword();
        for (int i = 0; i < PasswordLength; i++)
        {
            if (cells[i] != null)
            {
                cells[i].color = password[i] ? Color.black : Color.white;
            }
        }
    }

    private void RefreshFiles(PlayerData playerData)
    {
        IReadOnlyList<CollectedFile> inventory = playerData.Inventory;

        int totalValue = 0;
        int totalSize = 0;
        foreach (CollectedFile file in inventory)
        {
            totalValue += file.Value;
            totalSize += file.Size;
        }

        int signature = inventory.Count * 1000003 + totalValue * 31 + totalSize;
        if (signature == lastInventorySignature)
        {
            return;
        }

        lastInventorySignature = signature;
        totalsLabel.text = $"총 가치 {totalValue} · 총 용량 {totalSize} · {inventory.Count}개";

        ClearChildren(fileContent);
        foreach (CollectedFile file in inventory)
        {
            RectTransform row = AddRow(fileContent, 34f);
            TextMeshProUGUI text = UiFactory.Text(row, "T", 20f, Color.black, TextAlignmentOptions.MidlineLeft);
            UiFactory.Stretch(text.rectTransform, new Vector2(8f, 0f), new Vector2(-8f, 0f));
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.text = $"{file.FileName}   (가치 {file.Value} · 용량 {file.Size})";
        }
    }

    private void RefreshAugments()
    {
        AugmentSystem system = AugmentSystem.Instance;
        int count = system != null ? system.Owned.Count : 0;
        if (count == lastAugmentCount)
        {
            return;
        }

        lastAugmentCount = count;
        ClearChildren(augmentContent);

        if (system == null)
        {
            return;
        }

        foreach (AugmentDefinition augment in system.Owned)
        {
            RectTransform row = AddRow(augmentContent, 54f);

            Color tint = augment.Category == AugmentCategory.Security ? SecurityColor : HackingColor;
            Sprite iconSprite = augment.Icon != null
                ? augment.Icon
                : (augment.Category == AugmentCategory.Security
                    ? RuntimeSpriteFactory.GetSecuritySprite()
                    : RuntimeSpriteFactory.GetHackingSprite());

            Image icon = UiFactory.Panel(row, "Icon", tint);
            icon.sprite = iconSprite;
            UiFactory.Place(icon.rectTransform, TopLeft, TopLeft, new Vector2(6f, -4f), new Vector2(44f, 44f));

            TextMeshProUGUI name = UiFactory.Text(row, "Name", 20f, Color.black, TextAlignmentOptions.TopLeft);
            UiFactory.Place(name.rectTransform, TopLeft, TopLeft, new Vector2(58f, -3f), new Vector2(286f, 26f));
            name.fontStyle = FontStyles.Bold;
            name.text = augment.AugmentName;

            TextMeshProUGUI desc = UiFactory.Text(row, "Desc", 17f, new Color(0.25f, 0.25f, 0.25f, 1f), TextAlignmentOptions.TopLeft);
            UiFactory.Place(desc.rectTransform, TopLeft, TopLeft, new Vector2(58f, -28f), new Vector2(286f, 24f));
            desc.text = augment.Description;
        }
    }

    private static RectTransform AddRow(RectTransform content, float height)
    {
        Image row = UiFactory.Panel(content, "Row", new Color(1f, 1f, 1f, 0.85f));
        var element = row.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = height;

        var outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.18f);
        outline.effectDistance = new Vector2(1f, -1f);

        return row.rectTransform;
    }

    private static void ClearChildren(RectTransform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    private void OnReset()
    {
        if (GameManager.Instance != null && GameManager.Instance.PlayerData != null)
        {
            GameManager.Instance.PlayerData.ResetPassword();
        }
    }
}
