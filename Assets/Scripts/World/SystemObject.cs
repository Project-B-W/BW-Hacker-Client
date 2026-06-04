using UnityEngine;

public enum SystemObjectType
{
    Security,
    Hacking,
    DarkWeb
}

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class SystemObject : MonoBehaviour
{
    [SerializeField] private SystemObjectType systemType = SystemObjectType.DarkWeb;
    [SerializeField] private Color objectColor = Color.black;
    [SerializeField] private float sideLength = 1f;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetSquareSprite();
        spriteRenderer.color = objectColor;
        spriteRenderer.sortingOrder = 15;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = false;

        transform.localScale = new Vector3(sideLength, sideLength, 1f);
    }

    private void OnMouseDown()
    {
        HandleClick();
    }

    public void HandleClick()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (systemType == SystemObjectType.DarkWeb && DarkWebSystem.Instance != null)
        {
            DarkWebSystem.Instance.UploadHeldFiles();
        }
    }
}
