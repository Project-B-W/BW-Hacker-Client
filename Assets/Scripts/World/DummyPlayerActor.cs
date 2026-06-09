using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class DummyPlayerActor : MonoBehaviour
{
    [SerializeField] private Color dummyColor = new Color(0.15f, 0.35f, 1f, 1f);
    [SerializeField] private float diameter = 0.8f;

    // 더미의 파일 자동 수집: collectIntervalSeconds 마다 개인정보 파일 1개씩,
    // maxCollectedFiles 상한까지 누적한다.
    [SerializeField] private float collectIntervalSeconds = 1.5f;
    [SerializeField] private int maxCollectedFiles = 20;

    public static DummyPlayerActor Instance { get; private set; }

    private float collectElapsed;

    private void Awake()
    {
        Instance = this;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFolderSprite();
        spriteRenderer.color = dummyColor;
        spriteRenderer.sortingOrder = 10;

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();
        circleCollider.isTrigger = false;

        transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        PlayerData dummyData = GameManager.Instance.DummyPlayerData;
        if (dummyData == null || dummyData.PersonalFileCount >= maxCollectedFiles)
        {
            return;
        }

        collectElapsed += Time.deltaTime;
        if (collectElapsed < collectIntervalSeconds)
        {
            return;
        }

        collectElapsed = 0f;
        dummyData.AddPersonalFiles(1);
    }

    // 해킹당해 파일을 뱉어낼 때의 피격 반응: 살짝 부풀었다가 떨리며 제자리로 돌아온다.
    public void PlayHackedReaction()
    {
        Vector3 baseScale = new Vector3(diameter, diameter, 1f);
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(baseScale * 0.45f, 0.4f, 10, 0.9f);
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            HackingSystem.Instance == null)
        {
            return;
        }

        HackingSystem.Instance.OpenHackingPanel();
    }
}
