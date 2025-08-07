using UnityEngine;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    [Header("Tower Configuration")]
    public TowerType towerType;
    
    [Header("Targeting")]
    public LayerMask enemyLayerMask = 1;
    public Transform firePoint;
    public GameObject projectilePrefab;
    
    [Header("Visual")]
    public SpriteRenderer towerRenderer;
    public Color normalColor = Color.white;
    public Color targetingColor = Color.red;
    
    private float lastFireTime;
    private float nextFireInterval;
    private Transform currentTarget;
    private List<Transform> enemiesInrange = new List<Transform>();
    
    // Properties to get values from TowerType - NO FALLBACKS
    public float range => towerType.range;
    public float fireRate => towerType.fireRate;
    public int damage => towerType.baseDamage;
    public float projectileSpeed => towerType.projectileSpeed;
    
    void Start()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }
        
        if (towerRenderer == null)
        {
            towerRenderer = GetComponent<SpriteRenderer>();
        }
        
        // Initialize lastFireTime so tower can fire immediately
        lastFireTime = -999f;
        nextFireInterval = GetRandomInterval();
        
        // Force check what values we're actually getting
        if (towerType != null)
        {
            //Debug.Log($"Tower START: TowerType={towerType.towerName}, fireRate={towerType.fireRate}");
        }
        else
        {
            //Debug.Log("Tower START: NO TOWERTYPE ASSIGNED!");
        }
    }
    
    void Update()
    {
        UpdateTargeting();
        UpdateFiring();
    }
    
    void UpdateTargeting()
    {
        // Find enemies in range
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemyLayerMask);
        
        enemiesInrange.Clear();
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.gameObject.name.Contains("Enemy") || enemy.gameObject.name.Contains("enemy") || 
                enemy.gameObject.name.Contains("Segment") || enemy.gameObject.name.Contains("segment"))
            {
                enemiesInrange.Add(enemy.transform);
            }
        }
        
        // Check if current target is still valid and in range
        if (currentTarget != null)
        {
            bool targetStillValid = false;
            foreach (Transform enemy in enemiesInrange)
            {
                if (enemy == currentTarget)
                {
                    targetStillValid = true;
                    break;
                }
            }
            
            if (!targetStillValid)
            {
                currentTarget = null;
            }
        }
        
        // Select new target only if we don't have one
        if (currentTarget == null && enemiesInrange.Count > 0)
        {
            currentTarget = enemiesInrange[0];
        }
        
        // Visual feedback
        if (currentTarget != null)
        {
            if (towerRenderer != null)
            {
                towerRenderer.color = targetingColor;
            }
        }
        else
        {
            if (towerRenderer != null)
            {
                towerRenderer.color = normalColor;
            }

        }
    }
    
    void UpdateFiring()
    {
        if (currentTarget == null)
            return;
        

        
        if (Time.time - lastFireTime >= nextFireInterval)
        {
            FireAtTarget();
            lastFireTime = Time.time;
            nextFireInterval = GetRandomInterval();
        }
    }

    float GetRandomInterval()
    {
        // 50% to 150% of base interval – tweak as needed
        return (1f / fireRate) * Random.Range(0.5f, 1.5f);
    }
    
    void FireAtTarget()
    {
        GameObject projectile = CreateSimpleProjectile();
        
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            Vector2 direction = (currentTarget.position - firePoint.position).normalized;
            float speedVariant = projectileSpeed * 0.35f * Random.Range(0.95f, 1.05f); // slow 65% total then ±5% variation
            projectileScript.Initialize(direction, speedVariant, damage, enemyLayerMask);
        }
    }
    
    GameObject CreateSimpleProjectile()
    {
        // Create a simple projectile GameObject
        GameObject projectile = new GameObject("Projectile");
        projectile.transform.position = firePoint.position;
        
        // Add Projectile script - it handles all component creation
        projectile.AddComponent<Projectile>();
        
        return projectile;
    }
    
    Sprite CreateProjectileSprite()
    {
        Texture2D texture = new Texture2D(16, 16);
        Color[] pixels = new Color[16 * 16];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        // Create a simple circle projectile
        Vector2 center = new Vector2(8, 8);
        float radius = 6f;
        
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance <= radius)
                {
                    pixels[y * 16 + x] = Color.white;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f));
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw range in scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
        
        // Draw line to current target
        if (currentTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }
    }
    
    // Draw range even when not selected (for debugging)
    void OnDrawGizmos()
    {
        // Draw range in scene view (always visible)
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f); // Semi-transparent yellow
        Gizmos.DrawWireSphere(transform.position, range);
    }
    
    // Public methods for upgrading towers
    public void Upgraderange(float rangeIncrease)
    {
        if (towerType != null)
            towerType.range += rangeIncrease;
    }
    
    public void Upgradedamage(int damageIncrease)
    {
        if (towerType != null)
            towerType.baseDamage += damageIncrease;
    }
    
    public void UpgradefireRate(float fireRateIncrease)
    {
        if (towerType != null)
            towerType.fireRate += fireRateIncrease;
    }
} 