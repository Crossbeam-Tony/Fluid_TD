using UnityEngine;

public class CircleGenerator : MonoBehaviour
{
    [Header("Circle Settings")]
    public int resolution = 32;
    public float radius = 0.15f; // Much smaller default size
    public Color circleColor = Color.white;
    
    void Start()
    {
        GenerateCircleSprite();
    }
    
    void GenerateCircleSprite()
    {
        // Create a circle texture
        int textureSize = 64;
        Texture2D texture = new Texture2D(textureSize, textureSize);
        
        Vector2 center = new Vector2(textureSize / 2f, textureSize / 2f);
        float maxRadius = textureSize / 2f;
        
        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float normalizedDistance = distance / maxRadius;
                
                if (normalizedDistance <= 1f)
                {
                    // Create a soft circle edge
                    float alpha = 1f - Mathf.Clamp01((normalizedDistance - 0.8f) * 5f);
                    texture.SetPixel(x, y, new Color(circleColor.r, circleColor.g, circleColor.b, alpha));
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }
        
        texture.Apply();
        
        // Create sprite from texture
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f));
        
        // Apply to sprite renderer
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = gameObject.AddComponent<SpriteRenderer>();
        }
        
        renderer.sprite = sprite;
        renderer.sortingOrder = 10;
        
        // Add collider
        CircleCollider2D collider = GetComponent<CircleCollider2D>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<CircleCollider2D>();
        }
        collider.radius = radius;
        collider.isTrigger = true;
    }
} 