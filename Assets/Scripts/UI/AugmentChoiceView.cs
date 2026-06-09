using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 업그레이드 시 3개의 증강 선택지를 카드로 보여주고, 플레이어가 고른 증강을 콜백으로 돌려준다.
/// 런타임에 AugmentSystem이 필요 시 생성한다(씬 배치 불필요).
/// </summary>
public sealed class AugmentChoiceView : MonoBehaviour
{
    private const int MaxCards = 3;

    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);

    public static AugmentChoiceView Instance { get; private set; }

    public bool IsOpen { get; private set; }

    private GameObject modalRoot;
    private RectTransform panelRect;
    private readonly GameObject[] cards = new GameObject[MaxCards];
    private readonly Image[] cardHeaders = new Image[MaxCards];
    private readonly TextMeshProUGUI[] cardNames = new TextMeshProUGUI[MaxCards];
    private readonly TextMeshProUGUI[] cardDescs = new TextMeshProUGUI[MaxCards];
    private readonly AugmentDefinition[] current = new AugmentDefinition[MaxCards];
    private Action<AugmentDefinition> onPick;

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

    public void Open(AugmentCategory category, IReadOnlyList<AugmentDefinition> choices, Action<AugmentDefinition> pick)
    {
        onPick = pick;
        IsOpen = true;

        Color headerColor = category == AugmentCategory.Security
            ? new Color(0.95f, 0.55f, 0.15f, 1f)   // 주황 - 보안
            : new Color(0.85f, 0.25f, 0.25f, 1f);  // 빨강 - 해킹

        for (int i = 0; i < MaxCards; i++)
        {
            bool has = i < choices.Count && choices[i] != null;
            cards[i].SetActive(has);
            if (!has)
            {
                current[i] = null;
                continue;
            }

            current[i] = choices[i];
            cardHeaders[i].color = headerColor;
            cardNames[i].text = choices[i].AugmentName;
            cardDescs[i].text = choices[i].Description;
        }

        modalRoot.SetActive(true);
        modalRoot.transform.SetAsLastSibling();

        panelRect.DOKill();
        panelRect.localScale = Vector3.one * 0.85f;
        panelRect.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
    }

    private void Choose(int index)
    {
        if (!IsOpen)
        {
            return;
        }

        AugmentDefinition picked = current[index];
        IsOpen = false;
        modalRoot.SetActive(false);

        Action<AugmentDefinition> callback = onPick;
        onPick = null;
        callback?.Invoke(picked);
    }

    private void Build()
    {
        RectTransform root = UiRoot.Root;

        Image dim = UiFactory.Panel(root, "AugmentChoiceModal", new Color(0f, 0f, 0f, 0.55f));
        UiFactory.Stretch(dim.rectTransform, Vector2.zero, Vector2.zero);
        modalRoot = dim.gameObject;

        Image panel = UiFactory.Panel(dim.rectTransform, "Panel", Color.white);
        UiFactory.Place(panel.rectTransform, UiFactory.Center, UiFactory.Center, Vector2.zero, new Vector2(960f, 520f));
        panelRect = panel.rectTransform;

        TextMeshProUGUI title = UiFactory.Text(panel.rectTransform, "Title", 40f, Color.black, TextAlignmentOptions.Center);
        UiFactory.Place(title.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 205f), new Vector2(900f, 56f));
        title.fontStyle = FontStyles.Bold;
        title.text = "증강 선택";

        TextMeshProUGUI hint = UiFactory.Text(panel.rectTransform, "Hint", 22f, new Color(0.35f, 0.35f, 0.35f, 1f), TextAlignmentOptions.Center);
        UiFactory.Place(hint.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, 160f), new Vector2(900f, 32f));
        hint.text = "원하는 증강 하나를 선택하세요.";

        const float cardWidth = 280f;
        const float cardHeight = 360f;
        const float gap = 24f;
        float totalWidth = MaxCards * cardWidth + (MaxCards - 1) * gap;
        float startX = -totalWidth * 0.5f + cardWidth * 0.5f;

        for (int i = 0; i < MaxCards; i++)
        {
            int index = i;

            Button card = UiFactory.Button(panel.rectTransform, "Card" + i, new Color(0.96f, 0.96f, 0.97f, 1f));
            UiFactory.Place(card.image.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(startX + i * (cardWidth + gap), -20f), new Vector2(cardWidth, cardHeight));
            var outline = card.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.25f);
            outline.effectDistance = new Vector2(2f, -2f);
            card.onClick.AddListener(() => Choose(index));
            cards[i] = card.gameObject;

            Image header = UiFactory.Panel(card.image.rectTransform, "Header", Color.white);
            UiFactory.Place(header.rectTransform, TopCenter, TopCenter, Vector2.zero, new Vector2(cardWidth, 64f));
            header.raycastTarget = false;
            cardHeaders[i] = header;

            TextMeshProUGUI name = UiFactory.Text(card.image.rectTransform, "Name", 28f, Color.white, TextAlignmentOptions.Center);
            UiFactory.Place(name.rectTransform, TopCenter, TopCenter, new Vector2(0f, -12f), new Vector2(cardWidth - 24f, 40f));
            name.fontStyle = FontStyles.Bold;
            cardNames[i] = name;

            TextMeshProUGUI desc = UiFactory.Text(card.image.rectTransform, "Desc", 22f, new Color(0.2f, 0.2f, 0.2f, 1f), TextAlignmentOptions.Center);
            UiFactory.Place(desc.rectTransform, UiFactory.Center, UiFactory.Center, new Vector2(0f, -10f), new Vector2(cardWidth - 36f, 200f));
            cardDescs[i] = desc;
        }
    }
}
