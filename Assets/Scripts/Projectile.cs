using UnityEngine;

public class Projectile : MonoBehaviour
{
    private static Sprite sharedSprite; // cache one sprite for all projectiles to reduce allocations

    [Header("Projectile Settings")]
    public float speed = 10f;
    public int damage = 10;
    public float lifetime = 5f; // Auto-destroy after this time
    public LayerMask targetLayerMask = 1;
    
    [Header("Visual")]
    public Color hotColor = new Color(1f, 0.9f, 0.2f); // bright yellow-orange
    public Color coolColor = new Color(0.5f, 0.7f, 1f); // cool bluish
    public float size = 0.1f;
    public float coolDownDuration = 1f; // time for hot->cool transition
    
    private Vector2 direction;
    private float timeAlive = 0f;
    private Material projectileMaterial;
    private float baseScaleFactor = 1f;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    
    void Awake()
    {
        // Create visual representation
        CreateProjectileVisual();
        
        // Add physics
        rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // No gravity for projectiles
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // Smooth between physics steps
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // Safer for fast bullets
        
        // Add collider for hit detection
        CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
        collider.radius = size / 2f;
        collider.isTrigger = true; // Trigger for hit detection
    }
    
    void CreateProjectileVisual()
    {
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        gameObject.hideFlags = HideFlags.HideAndDontSave; // prevent editor caching
        projectileMaterial = spriteRenderer.material;
        if (projectileMaterial != null)
        {
            projectileMaterial.EnableKeyword("_EMISSION");
        }

        // Use cached sprite if available
        if (sharedSprite == null)
        {
            // Create a simple dot texture once
            int pixelSize = 16; // fixed small size
            Texture2D texture = new Texture2D(pixelSize, pixelSize, TextureFormat.ARGB32, false);
            
            Vector2 center = new Vector2(pixelSize / 2f, pixelSize / 2f);
            float radius = pixelSize / 2f - 1;
            
            for (int x = 0; x < pixelSize; x++)
            {
                for (int y = 0; y < pixelSize; y++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance <= radius)
                        texture.SetPixel(x, y, Color.white);
                    else
                        texture.SetPixel(x, y, Color.clear);
                }
            }
            texture.Apply();

            sharedSprite = Sprite.Create(texture, new Rect(0, 0, pixelSize, pixelSize), new Vector2(0.5f, 0.5f), 64);
        }

        spriteRenderer.sprite = sharedSprite;
        // Match world size to 'size' field
        float spriteWorldSize = sharedSprite.bounds.size.x; // assumes square
        baseScaleFactor = size / spriteWorldSize;
        transform.localScale = new Vector3(baseScaleFactor, baseScaleFactor, 1f);
        spriteRenderer.color  = hotColor;
        if (projectileMaterial != null)
        {
            projectileMaterial.SetColor("_EmissionColor", hotColor * 1.5f);
        }
        spriteRenderer.sortingOrder = 10;

        // Add fading trail
        TrailRenderer tr = gameObject.AddComponent<TrailRenderer>();
        tr.hideFlags = HideFlags.HideAndDontSave;
        tr.time = 0.15f;           // shorter trail duration
        tr.startWidth = size;
        tr.endWidth = 0f;
        tr.material = spriteRenderer.material;
        tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        tr.receiveShadows = false;

        // Gradient: hot -> cool -> transparent
        Gradient g = new Gradient();
        g.mode = GradientMode.Blend;
        g.colorKeys = new GradientColorKey[]
        {
            new GradientColorKey(hotColor, 0f),
            new GradientColorKey(Color.Lerp(hotColor,coolColor,0.5f), 0.5f),
            new GradientColorKey(coolColor, 0.8f)
        };
        g.alphaKeys = new GradientAlphaKey[]
        {
            new GradientAlphaKey(1f,0f),
            new GradientAlphaKey(0.5f,0.8f),
            new GradientAlphaKey(0f,1f)
        };
        tr.colorGradient = g;
        // Ensure trail renders in front of tower sprites
        tr.sortingLayerName = spriteRenderer.sortingLayerName;
        tr.sortingOrder     = spriteRenderer.sortingOrder;
    }
    
    public void Initialize(Vector2 direction, float speed, int damage, LayerMask targetMask)
    {
        this.direction = direction.normalized;
        this.speed = speed;
        this.damage = damage;
        this.targetLayerMask = targetMask;
        
        // Always render bullets and trails in front of tower sprites for visibility
        spriteRenderer.sortingOrder = 10;
        if (TryGetComponent<TrailRenderer>(out TrailRenderer tr))
        {
            tr.sortingOrder = 10;
        }
        
        // Set velocity
        if (rb != null)
        {
            rb.linearVelocity = this.direction * this.speed;
        }
        
        // Rotate projectile to face direction
        if (this.direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(this.direction.y, this.direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }
    
    void Update()
    {
        // Track lifetime
        timeAlive += Time.deltaTime;
        float t = Mathf.Clamp01(timeAlive / coolDownDuration);
        // Color & emission cool-down
        Color currentColor = Color.Lerp(hotColor, coolColor, t);
        spriteRenderer.color = currentColor;
        if (projectileMaterial != null)
        {
            projectileMaterial.SetColor("_EmissionColor", currentColor * (1f - t));
        }
        // Scale down to 60% over cooldown duration
        float scaleNow = baseScaleFactor * Mathf.Lerp(1f, 0.6f, t);
        transform.localScale = new Vector3(scaleNow, scaleNow, 1f);

        if (timeAlive >= lifetime)
        {
            DestroyProjectile();
        }
        
        // Manual movement fallback if no Rigidbody2D
        if (rb == null)
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if hit a valid target
        if (((1 << other.gameObject.layer) & targetLayerMask) != 0)
        {
            // Check if it's an enemy by name (same logic as Tower script)
            if (other.gameObject.name.Contains("Enemy") || other.gameObject.name.Contains("enemy"))
            {
                HitTarget(other.gameObject);
            }
        }
    }
    
    void HitTarget(GameObject target)
    {
        // Optional: Deal damage (not implemented here)
        SegmentController segment = target.GetComponent<SegmentController>();
        if (segment != null)
        {
            // segment.TakeDamage(damage);
        }

        // Spawn spark effect at hit point
        SpawnHitEffect(transform.position, spriteRenderer != null ? spriteRenderer.color : Color.white);

        DestroyProjectile();
    }

    static readonly Color[] sparkPalette = new Color[]
    {
        Color.white,
        new Color(1f,0.95f,0.2f), // yellow
        new Color(1f,0.5f,0.1f),  // orange
        Color.red,
        new Color(0.1f,1f,0.5f)   // neon green
    };

    void SpawnHitEffect(Vector3 position, Color baseTint)
    {
        GameObject fx = new GameObject("HitSpark");
        fx.transform.position = position;
        fx.hideFlags = HideFlags.HideAndDontSave;

        ParticleSystem ps = fx.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // ensure not playing while we tweak

        var main = ps.main;
        main.duration = 0.25f;
        main.loop = false;
        main.startLifetime = 0.25f;
        main.startSpeed = 2f;
        main.startSize = 0.05f;
        // pick random palette colour (no blend)
        Color sparkColor = sparkPalette[Random.Range(0, sparkPalette.Length)];
        main.startColor = sparkColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]{ new ParticleSystem.Burst(0f, 12)});

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.01f;

        ps.Play();
        Destroy(fx, 0.5f);
    }
    
    void DestroyProjectile()
    {
        // TODO: Add destruction effects, particle systems, etc.
        Destroy(gameObject);
    }
    
    // Called when projectile goes off-screen or hits obstacle
    void OnBecameInvisible()
    {
        // Small delay to prevent immediate destruction when spawning
        if (timeAlive > 0.1f)
        {
            DestroyProjectile();
        }
    }
}