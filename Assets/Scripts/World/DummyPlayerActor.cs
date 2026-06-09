using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class DummyPlayerActor : MonoBehaviour
{
    [SerializeField] private Color dummyColor = new Color(0.15f, 0.35f, 1f, 1f);
    [SerializeField] private float diameter = 0.8f;

    // 더미는 일정 간격으로 월드에 있는 '일반 파일'을 하나씩 집어간다(개인정보 목숨과는 별개의 전리품).
    [SerializeField] private float collectIntervalSeconds = 2.5f;
    [SerializeField] private int maxCollectedFiles = 15;

    // 상대(더미)의 다크웹 진행: uploadIntervalSeconds마다 모은 파일을 점수로 환산해 업로드한다.
    [SerializeField] private float uploadIntervalSeconds = 9f;
    [SerializeField] private int scorePerCollectedFile = 4;

    // 상대(더미)의 해킹: attackIntervalSeconds마다 플레이어의 개인정보(자물쇠) 1개를 훔친다.
    [SerializeField] private float attackIntervalSeconds = 14f;

    public static DummyPlayerActor Instance { get; private set; }

    // 현재 더미가 모아둔 일반 파일 수(해킹 성공 시 월드로 쏟아진다).
    public int CollectedFiles { get; private set; }

    private float collectElapsed;
    private float uploadElapsed;
    private float attackElapsed;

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

        AttachPersonalFileBadges();
    }

    // 더미 머리 위에 보유 개인정보 파일 배지를 표시한다.
    private void AttachPersonalFileBadges()
    {
        var badgeObject = new GameObject("DummyPersonalFileBadges");
        var badges = badgeObject.AddComponent<PersonalFileBadges>();
        badges.Initialize(
            transform,
            () => GameManager.Instance != null && GameManager.Instance.DummyPlayerData != null
                ? GameManager.Instance.DummyPlayerData.PersonalFileCount
                : 0,
            0.7f,
            new Color(1f, 0.82f, 0.1f, 1f));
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

        TickCollect();
        TickUpload();
        TickAttack();
    }

    // 월드 파일을 주워 전리품을 모은다(상한까지).
    private void TickCollect()
    {
        if (CollectedFiles >= maxCollectedFiles)
        {
            return;
        }

        collectElapsed += Time.deltaTime;
        if (collectElapsed < collectIntervalSeconds)
        {
            return;
        }

        collectElapsed = 0f;
        TryCollectWorldFile();
    }

    // 모은 파일을 다크웹에 업로드해 더미의 점수를 올린다(상대의 승리 진행). 털리기 전에 막아야 한다.
    private void TickUpload()
    {
        uploadElapsed += Time.deltaTime;
        if (uploadElapsed < uploadIntervalSeconds)
        {
            return;
        }

        uploadElapsed = 0f;

        if (CollectedFiles <= 0)
        {
            return;
        }

        PlayerData dummy = GameManager.Instance.DummyPlayerData;
        if (dummy == null)
        {
            return;
        }

        dummy.AddDarkWebScore(CollectedFiles * scorePerCollectedFile);
        ClearCollectedFiles();
    }

    // 더미가 플레이어의 개인정보(자물쇠) 1개를 훔쳐 자신의 전리품으로 만든다(상대의 해킹).
    private void TickAttack()
    {
        attackElapsed += Time.deltaTime;
        if (attackElapsed < attackIntervalSeconds)
        {
            return;
        }

        attackElapsed = 0f;

        PlayerData player = GameManager.Instance.PlayerData;
        if (player == null || player.PersonalFileCount <= 0)
        {
            return;
        }

        player.AddPersonalFiles(-1);
        if (CollectedFiles < maxCollectedFiles)
        {
            CollectedFiles++;
        }
    }

    // 월드에서 가장 가까운 파일을 집어와 전리품에 더한다(파일은 더미 쪽으로 빨려들어가며 사라진다).
    private void TryCollectWorldFile()
    {
        if (FileSpawner.Instance == null)
        {
            return;
        }

        FileObject file = FileSpawner.Instance.TakeNearestFile(transform.position);
        if (file == null)
        {
            return; // 월드에 가져갈 파일이 없으면 이번 주기는 건너뛴다.
        }

        CollectedFiles++;
        AnimateFileIntoDummy(file);
    }

    private void AnimateFileIntoDummy(FileObject file)
    {
        // 빨려가는 동안 플레이어가 드래그/다운로드하지 못하도록 콜라이더를 끈다.
        if (file.TryGetComponent(out Collider2D collider))
        {
            collider.enabled = false;
        }

        Transform fileTransform = file.transform;
        fileTransform.DOKill();
        fileTransform.DOMove(transform.position, 0.45f).SetEase(Ease.InQuad);
        fileTransform.DOScale(Vector3.zero, 0.45f).SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                if (fileTransform != null)
                {
                    Destroy(fileTransform.gameObject);
                }
            });
    }

    // 해킹으로 전리품을 털릴 때 호출 — 모아둔 일반 파일을 비운다.
    public void ClearCollectedFiles()
    {
        CollectedFiles = 0;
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
