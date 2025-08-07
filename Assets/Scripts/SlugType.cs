using UnityEngine;

// Enum definitions that were missing
public enum DifficultyTier
{
    Early,
    Mid,
    Late,
    Endgame
}

public enum LinkingBehavior
{
    Low,
    Medium,
    High,
    Extreme
}

[CreateAssetMenu(fileName = "New Slug Type", menuName = "Fluid TD/Slug Type")]
public class SlugType : ScriptableObject
{
    [Header("Basic Properties")]
    public string slugName = "Basic Slug";
    public string description = "A basic slug enemy";
    public Color color = Color.white;
    public Color slugColor = Color.white; // For backward compatibility
    public Sprite slugSprite;
    
    [Header("Health & Size")]
    public int maxHealth = 50;
    public int segmentCount = 5;
    public float armor = 1.0f;
    public float minSegmentLength = 0.5f; // Minimum segment length
    public float maxSegmentLength = 1.0f; // Maximum segment length
    public int maxSegments = 10; // Maximum number of segments
    
    [Header("Movement")]
    public float moveSpeed = 40f; // px/s
    public float turnSpeed = 5f;
    public float segmentSpacing = 0.6f;
    public float followSpeed = 8f; // How fast follower segments catch up
    
    [Header("Special Properties")]
    public string specialAbility = "None";
    public int weakPointCount = 1;
    public bool canLink = true;
    public float linkDistance = 1.5f;
    public float weakPointDamageMultiplier = 1.5f;
    
    [Header("Difficulty & Behavior")]
    public DifficultyTier difficultyTier = DifficultyTier.Early;
    public LinkingBehavior linkingBehavior = LinkingBehavior.Medium;
    
    [Header("Rewards")]
    public int currencyReward = 25;
    public int experienceReward = 5;
    
    [Header("Visual Effects")]
    public GameObject deathEffect;
    public GameObject hitEffect;
    public AudioClip hitSound;
    public AudioClip deathSound;
    
    [Header("Advanced Properties")]
    public bool isElite = false;
    public bool isApex = false;
    public float eliteMultiplier = 1.2f; // +20% for Elite
    public float apexMultiplier = 1.4f;  // +40% for Apex
    
    // Helper methods for variant calculations
    public float GetEffectiveHealth()
    {
        float multiplier = 1f;
        if (isApex) multiplier = apexMultiplier;
        else if (isElite) multiplier = eliteMultiplier;
        return maxHealth * multiplier;
    }
    
    public float GetEffectiveSpeed()
    {
        float multiplier = 1f;
        if (isApex) multiplier = apexMultiplier;
        else if (isElite) multiplier = eliteMultiplier;
        return moveSpeed * multiplier;
    }
    
    public float GetEffectiveArmor()
    {
        float multiplier = 1f;
        if (isApex) multiplier = apexMultiplier;
        else if (isElite) multiplier = eliteMultiplier;
        return armor * multiplier;
    }
    
    public int GetEffectiveReward()
    {
        float multiplier = 1f;
        if (isApex) multiplier = 1.25f; // +25% reward for Apex
        else if (isElite) multiplier = 1.1f; // +10% reward for Elite
        return Mathf.RoundToInt(currencyReward * multiplier);
    }
} 