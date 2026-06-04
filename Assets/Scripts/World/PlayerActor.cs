using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class PlayerActor : MonoBehaviour
{
    [SerializeField] private Color playerColor = Color.black;
    [SerializeField] private float diameter = 0.8f;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSpriteFactory.GetCircleSprite();
        spriteRenderer.color = playerColor;
        spriteRenderer.sortingOrder = 10;

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();

        if (circleCollider == null)
        {
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        circleCollider.isTrigger = false;

        transform.localScale = new Vector3(diameter, diameter, 1f);
    }
}
