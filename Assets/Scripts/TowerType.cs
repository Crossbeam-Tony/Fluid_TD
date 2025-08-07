using UnityEngine;

// Enum definitions for tower types
public enum TowerCategory
{
    Basic,
    Advanced,
    Special,
    Elite
}

public enum DamageType
{
    Physical,
    Energy,
    Frost,
    Poison,
    Lightning
}

[CreateAssetMenu(fileName = "New Tower Type", menuName = "Fluid TD/Tower Type")]
public class TowerType : ScriptableObject
{
    [Header("Basic Properties")]
    public string towerName = "Basic Tower";
    public string description = "A basic defensive tower";
    public Color towerColor = Color.white;
    public Sprite towerSprite;
    
    [Header("Combat Stats")]
    public int baseDamage = 10;
    public float fireRate = 1f; // Shots per second
    public float range = 3f;
    public float projectileSpeed = 10f;
    public DamageType damageType = DamageType.Physical;
    
    [Header("Cost & Upgrades")]
    public int baseCost = 50;
    public int upgradeCostMultiplier = 2; // Cost increases by this factor per level
    public int maxLevel = 10;
    
    [Header("Tower Category")]
    public TowerCategory category = TowerCategory.Basic;
    public bool hasSpecialAbility = false;
    public string specialAbilityName = "None";
    public float specialCooldown = 30f; // seconds
    
    [Header("Visual & Audio")]
    public Color projectileColor = Color.yellow;
    public GameObject muzzleEffect;
    public AudioClip fireSound;
    public AudioClip specialSound;
    
    [Header("Advanced Properties")]
    public bool canTargetAir = true;
    public bool canTargetGround = true;
    public bool piercesTargets = false;
    public int maxPierceTargets = 1;
    public float splashRadius = 0f; // 0 = no splash damage
    
    // Helper methods for scaling with level
    public int GetDamageAtLevel(int level)
    {
        return Mathf.RoundToInt(baseDamage * (1f + (level - 1) * 0.2f)); // +20% per level
    }
    
    public float GetRangeAtLevel(int level)
    {
        return range * (1f + (level - 1) * 0.1f); // +10% per level
    }
    
    public float GetFireRateAtLevel(int level)
    {
        return fireRate * (1f + (level - 1) * 0.15f); // +15% per level
    }
    
    public int GetUpgradeCost(int fromLevel)
    {
        return Mathf.RoundToInt(baseCost * Mathf.Pow(upgradeCostMultiplier, fromLevel));
    }
}