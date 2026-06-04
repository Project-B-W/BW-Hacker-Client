using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class DummyPlayerActor : MonoBehaviour
{
    [SerializeField] private Color dummyColor = new Color(0.15f, 0.35f, 1f, 1f);
    [SerializeField] private float diameter = 0.8f;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetCircleSprite();
        spriteRenderer.color = dummyColor;
        spriteRenderer.sortingOrder = 10;

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();
        circleCollider.isTrigger = false;

        transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    private void OnMouseDown()
    {
        HandleClick();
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
