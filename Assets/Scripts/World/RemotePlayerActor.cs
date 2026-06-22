using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 원격 플레이어(다른 슬롯)의 폴더 아이콘.
/// GameManager가 매치 시작 시 슬롯 수만큼 생성한다.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class RemotePlayerActor : MonoBehaviour
{
    private const float Diameter = 0.8f;

    public int PlayerSlot { get; private set; }
    public ulong RemoteUserId { get; private set; }
    public PlayerData Data { get; private set; }

    private SpriteRenderer spriteRenderer;
    private TextMeshPro nameLabel;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetFolderSprite();
        spriteRenderer.sortingOrder = 10;

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        col.isTrigger = false;
        transform.localScale = new Vector3(Diameter, Diameter, 1f);
    }

    public void Initialize(int playerSlot, ulong remoteUserId)
    {
        PlayerSlot = playerSlot;
        RemoteUserId = remoteUserId;
        Data = new PlayerData(3, 0);

        spriteRenderer.color = PlayerSlotLayout.GetColor(playerSlot);
        transform.position = PlayerSlotLayout.GetPosition(playerSlot);
        gameObject.name = $"RemotePlayer_Slot{playerSlot}";

        AttachBadges();
        AttachNameLabel(playerSlot);
    }

    private void AttachBadges()
    {
        var badgeObj = new GameObject("RemotePersonalFileBadges");
        var badges = badgeObj.AddComponent<PersonalFileBadges>();
        badges.Initialize(
            transform,
            () => Data != null ? Data.PersonalFileCount : 0,
            0.7f,
            PlayerSlotLayout.GetColor(PlayerSlot));
    }

    private void AttachNameLabel(int playerSlot)
    {
        var labelObj = new GameObject("RemoteLabel");

        nameLabel = labelObj.AddComponent<TextMeshPro>();
        nameLabel.text = $"플레이어 {playerSlot}";
        nameLabel.fontSize = 2.8f;
        nameLabel.fontStyle = FontStyles.Bold;
        nameLabel.color = PlayerSlotLayout.GetColor(playerSlot);
        nameLabel.alignment = TextAlignmentOptions.Center;
        nameLabel.sortingOrder = 20;
        nameLabel.outlineWidth = 0.18f;
        nameLabel.outlineColor = new Color(1f, 1f, 1f, 0.9f);

        labelObj.transform.SetParent(transform, false);
        float s = 1f / Diameter;
        labelObj.transform.localScale = new Vector3(s, s, 1f);
        labelObj.transform.localPosition = new Vector3(0f, -0.65f, 0f);
    }

    // 서버에서 실제 닉네임을 받으면 레이블을 업데이트한다.
    public void SetNickname(string nickname)
    {
        if (nameLabel != null)
        {
            nameLabel.text = nickname;
        }
    }

    // 다른 플레이어가 파일을 먹었을 때: 파일이 이 폴더로 빨려들어가는 연출.
    // onAbsorbed: 흡수 완료 시 호출할 콜백 (인벤토리 추가 등)
    public void AnimateFileAbsorb(FileObject fileObject, System.Action onAbsorbed = null)
    {
        if (fileObject == null)
        {
            return;
        }

        // 드래그/다운로드 방해 방지
        if (fileObject.TryGetComponent(out Collider2D col))
        {
            col.enabled = false;
        }

        Transform ft = fileObject.transform;
        ft.DOKill();
        ft.DOMove(transform.position, 0.4f).SetEase(Ease.InQuad);
        ft.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                onAbsorbed?.Invoke();
                if (ft != null)
                {
                    Destroy(ft.gameObject);
                }
            });

        // 폴더가 살짝 부풀었다가 원래 크기로 복귀 (흡수 피드백)
        Vector3 baseScale = new Vector3(Diameter, Diameter, 1f);
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(baseScale * 0.3f, 0.35f, 8, 0.8f);
    }

    // S_HACKED: 이 원격 플레이어가 피해자일 때 인벤토리 파일들이 폴더에서 쏟아지는 연출
    public void PlayHackedDrop(System.Collections.Generic.List<CollectedFile> inventory)
    {
        Vector3 pos = transform.position;
        Vector3 baseScale = new Vector3(Diameter, Diameter, 1f);
        transform.DOKill();
        transform.localScale = baseScale;

        transform.DOShakeScale(0.45f, 0.5f, 14, 90f)
            .OnComplete(() =>
            {
                transform.localScale = baseScale;
                if (FileSpawner.Instance == null) return;

                if (inventory != null && inventory.Count > 0)
                    FileSpawner.Instance.SpawnInventoryFilesAround(pos, inventory);
                else
                    FileSpawner.Instance.SpawnFilesAround(pos, 1); // 인벤토리 없어도 시각 피드백
            });
    }

    // S_PLAYER_ELIMINATED: 이 플레이어가 탈락 — 폴더가 흔들리며 페이드아웃 후 Destroy
    public void PlayEliminated()
    {
        // 충돌체 비활성화 (더 이상 클릭/접촉 불가)
        if (TryGetComponent(out Collider2D col)) col.enabled = false;

        Vector3 baseScale = new Vector3(Diameter, Diameter, 1f);
        transform.DOKill();

        Sequence seq = DG.Tweening.DOTween.Sequence();
        seq.Append(transform.DOShakeScale(0.4f, 0.5f, 14, 90f));
        seq.Append(spriteRenderer.DOFade(0f, 0.6f));
        seq.Join(transform.DOScale(Vector3.zero, 0.6f).SetEase(Ease.InBack));
        seq.OnComplete(() => Destroy(gameObject));
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            HackingSystem.Instance == null)
        {
            return;
        }

        HackingSystem.Instance.SetHackTarget((byte)PlayerSlot);
        HackingSystem.Instance.OpenHackingPanel();
    }
}
