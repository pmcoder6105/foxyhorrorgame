using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DistanceFadeWindow : MonoBehaviour
{
    public Transform player;             // Assign your player transform here
    public float minDistance = 2f;       // Too close = invisible
    public float maxDistance = 8f;       // Too far = invisible

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propBlock;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        float alpha = 0f;

        if (dist > minDistance && dist < maxDistance)
        {
            float middle = (minDistance + maxDistance) / 2f;
            float halfRange = (maxDistance - minDistance) / 2f;
            alpha = 1f - Mathf.Abs(dist - middle) / halfRange;
        }
        else
        {
            alpha = 0f;
        }

        alpha = Mathf.Clamp01(alpha);

        spriteRenderer.GetPropertyBlock(propBlock);
        Color color = Color.white;
        if (spriteRenderer.material.HasProperty("_Color"))
            color = spriteRenderer.material.GetColor("_Color");

        color.a = alpha;
        propBlock.SetColor("_Color", color);
        spriteRenderer.SetPropertyBlock(propBlock);
    }
}