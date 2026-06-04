using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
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

        transform.localScale = new Vector3(diameter, diameter, 1f);
    }
}
