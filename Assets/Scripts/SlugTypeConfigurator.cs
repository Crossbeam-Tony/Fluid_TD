using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public class SlugTypeConfig
{
    [Header("SlugType Reference")]
    public SlugType slugType;
    
    [Header("Basic Properties")]
    public string slugName = "";
    public string description = "";
    public Color color = Color.white;
    
    [Header("Health & Size")]
    public int maxHealth = 50;
    public int segmentCount = 5;
    public float armor = 1.0f;
    public float minSegmentLength = 0.5f;
    public float maxSegmentLength = 1.0f;
    public int maxSegments = 10;
    
    [Header("Movement")]
    public float moveSpeed = 40f; // px/s
    public float turnSpeed = 5f;
    public float segmentSpacing = 0.6f;
    public float followSpeed = 8f;
    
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
    
    [Header("Advanced Properties")]
    public bool isElite = false;
    public bool isApex = false;
    public float eliteMultiplier = 1.2f;
    public float apexMultiplier = 1.4f;
}

public class SlugTypeConfigurator : MonoBehaviour
{
    [Header("SlugType Configurations")]
    public SlugTypeConfig[] slugConfigs;
    
    void Start()
    {
        if (slugConfigs == null || slugConfigs.Length == 0)
        {
            LoadAndConnectToExistingSlugTypes();
        }
    }
    
    #if UNITY_EDITOR
    [ContextMenu("Load SlugTypes from Assets")]
    public void LoadSlugTypesFromAssets()
    {
        string[] guids = AssetDatabase.FindAssets("t:SlugType", new[] {"Assets/SlugTypes"});
        slugConfigs = new SlugTypeConfig[guids.Length];
        
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            SlugType slugType = AssetDatabase.LoadAssetAtPath<SlugType>(path);
            
            slugConfigs[i] = new SlugTypeConfig();
            slugConfigs[i].slugType = slugType;
            LoadValuesFromSlugType(slugConfigs[i], slugType);
        }
        
        // Sort by difficulty (Early -> Mid -> Late -> Endgame)
        System.Array.Sort(slugConfigs, (a, b) => {
            if (a.slugType == null) return 1;
            if (b.slugType == null) return -1;
            return a.slugType.difficultyTier.CompareTo(b.slugType.difficultyTier);
        });
        
        //Debug.Log($"SlugTypeConfigurator: Loaded {slugConfigs.Length} SlugTypes with individual configs (sorted by difficulty)");
    }
    
    [ContextMenu("Load and Connect to Existing SlugTypes")]
    public void LoadAndConnectToExistingSlugTypes()
    {
        string[] guids = AssetDatabase.FindAssets("t:SlugType", new[] {"Assets/SlugTypes"});
        slugConfigs = new SlugTypeConfig[guids.Length];
        
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            SlugType slugType = AssetDatabase.LoadAssetAtPath<SlugType>(path);
            
            slugConfigs[i] = new SlugTypeConfig();
            slugConfigs[i].slugType = slugType; // This assigns the reference automatically
            LoadValuesFromSlugType(slugConfigs[i], slugType);
        }
        
        // Sort by difficulty (Early -> Mid -> Late)
        System.Array.Sort(slugConfigs, (a, b) => {
            if (a.slugType == null) return 1;
            if (b.slugType == null) return -1;
            return a.slugType.difficultyTier.CompareTo(b.slugType.difficultyTier);
        });
        
        //Debug.Log($"SlugTypeConfigurator: Auto-assigned references and connected to {slugConfigs.Length} existing SlugTypes (sorted by difficulty)");
        
        // Force Inspector refresh to show the assigned references
        #if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }
    
    SlugTypeConfig CreateSlugConfig(string name, string desc, Color color, int health, int segments, float armor, float speed, DifficultyTier tier, string ability, int reward, int exp)
    {
        SlugTypeConfig config = new SlugTypeConfig();
        config.slugName = name;
        config.description = desc;
        config.color = color;
        config.maxHealth = health;
        config.segmentCount = segments;
        config.armor = armor;
        config.moveSpeed = speed;
        config.difficultyTier = tier;
        config.specialAbility = ability;
        config.currencyReward = reward;
        config.experienceReward = exp;
        
        // Set reasonable defaults for other properties
        config.minSegmentLength = 0.5f;
        config.maxSegmentLength = 1.0f;
        config.maxSegments = 10;
        config.turnSpeed = 5f;
        config.segmentSpacing = 0.6f;
        config.followSpeed = 8f;
        config.weakPointCount = 1;
        config.canLink = true;
        config.linkDistance = 1.5f;
        config.weakPointDamageMultiplier = 1.5f;
        config.linkingBehavior = LinkingBehavior.Medium;
        config.isElite = false;
        config.isApex = false;
        config.eliteMultiplier = 1.2f;
        config.apexMultiplier = 1.4f;
        
        return config;
    }
    
    void LoadValuesFromSlugType(SlugTypeConfig config, SlugType slugType)
    {
        if (slugType == null) return;
        
        config.slugName = slugType.slugName;
        config.description = slugType.description;
        config.color = slugType.color;
        config.maxHealth = slugType.maxHealth;
        config.segmentCount = slugType.segmentCount;
        config.armor = slugType.armor;
        config.minSegmentLength = slugType.minSegmentLength;
        config.maxSegmentLength = slugType.maxSegmentLength;
        config.maxSegments = slugType.maxSegments;
        config.moveSpeed = slugType.moveSpeed;
        config.turnSpeed = slugType.turnSpeed;
        config.segmentSpacing = slugType.segmentSpacing;
        config.followSpeed = slugType.followSpeed;
        config.specialAbility = slugType.specialAbility;
        config.weakPointCount = slugType.weakPointCount;
        config.canLink = slugType.canLink;
        config.linkDistance = slugType.linkDistance;
        config.weakPointDamageMultiplier = slugType.weakPointDamageMultiplier;
        config.difficultyTier = slugType.difficultyTier;
        config.linkingBehavior = slugType.linkingBehavior;
        config.currencyReward = slugType.currencyReward;
        config.experienceReward = slugType.experienceReward;
        config.isElite = slugType.isElite;
        config.isApex = slugType.isApex;
        config.eliteMultiplier = slugType.eliteMultiplier;
        config.apexMultiplier = slugType.apexMultiplier;
    }
    
    void OnValidate()
    {
        // Auto-apply changes when values change in Inspector
        if (slugConfigs != null)
        {
            foreach (SlugTypeConfig config in slugConfigs)
            {
                if (config.slugType != null)
                {
                    ApplyConfigToSlugType(config, config.slugType);
                }
            }
            AssetDatabase.SaveAssets();
        }
    }
    
    [ContextMenu("Reload All Values from SlugTypes")]
    public void ReloadAllValuesFromSlugTypes()
    {
        if (slugConfigs == null || slugConfigs.Length == 0)
        {
            //Debug.LogError("No SlugType configs loaded!");
            return;
        }
        
        int reloadedCount = 0;
        foreach (SlugTypeConfig config in slugConfigs)
        {
            if (config.slugType != null)
            {
                LoadValuesFromSlugType(config, config.slugType);
                reloadedCount++;
            }
        }
        
        //Debug.Log($"SlugTypeConfigurator: Reloaded values for {reloadedCount} SlugTypes");
    }
    
    [ContextMenu("Apply All Configurations to SlugTypes")]
    public void ApplyAllConfigurationsToSlugTypes()
    {
        if (slugConfigs == null || slugConfigs.Length == 0)
        {
            //Debug.LogError("No SlugType configs to apply!");
            return;
        }
        
        int configuredCount = 0;
        
        foreach (SlugTypeConfig config in slugConfigs)
        {
            if (config.slugType == null) continue;
            
            ApplyConfigToSlugType(config, config.slugType);
            configuredCount++;
        }
        
        // Save assets
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        //Debug.Log($"SlugTypeConfigurator: Applied {configuredCount} configurations to SlugTypes");
    }
    
    void ApplyConfigToSlugType(SlugTypeConfig config, SlugType slugType)
    {
        if (!string.IsNullOrEmpty(config.slugName)) slugType.slugName = config.slugName;
        if (!string.IsNullOrEmpty(config.description)) slugType.description = config.description;
        slugType.color = config.color;
        slugType.maxHealth = config.maxHealth;
        slugType.segmentCount = config.segmentCount;
        slugType.armor = config.armor;
        slugType.minSegmentLength = config.minSegmentLength;
        slugType.maxSegmentLength = config.maxSegmentLength;
        slugType.maxSegments = config.maxSegments;
        slugType.moveSpeed = config.moveSpeed;
        slugType.turnSpeed = config.turnSpeed;
        slugType.segmentSpacing = config.segmentSpacing;
        slugType.followSpeed = config.followSpeed;
        if (!string.IsNullOrEmpty(config.specialAbility)) slugType.specialAbility = config.specialAbility;
        slugType.weakPointCount = config.weakPointCount;
        slugType.canLink = config.canLink;
        slugType.linkDistance = config.linkDistance;
        slugType.weakPointDamageMultiplier = config.weakPointDamageMultiplier;
        slugType.difficultyTier = config.difficultyTier;
        slugType.linkingBehavior = config.linkingBehavior;
        slugType.currencyReward = config.currencyReward;
        slugType.experienceReward = config.experienceReward;
        slugType.isElite = config.isElite;
        slugType.isApex = config.isApex;
        slugType.eliteMultiplier = config.eliteMultiplier;
        slugType.apexMultiplier = config.apexMultiplier;
        
        // Mark as dirty for saving
        EditorUtility.SetDirty(slugType);
        
        //Debug.Log($"SlugTypeConfigurator: Applied config to {slugType.slugName}");
    }
    
    [ContextMenu("Create New SlugType")]
    public void CreateNewSlugType()
    {
        SlugType newSlugType = ScriptableObject.CreateInstance<SlugType>();
        
        // Apply default configuration
        newSlugType.slugName = "New Slug";
        newSlugType.description = "A new slug enemy";
        newSlugType.color = Color.white;
        newSlugType.maxHealth = 50;
        newSlugType.segmentCount = 5;
        newSlugType.armor = 1.0f;
        newSlugType.minSegmentLength = 0.5f;
        newSlugType.maxSegmentLength = 1.0f;
        newSlugType.maxSegments = 10;
        newSlugType.moveSpeed = 40f;
        newSlugType.turnSpeed = 5f;
        newSlugType.segmentSpacing = 0.6f;
        newSlugType.followSpeed = 8f;
        newSlugType.specialAbility = "None";
        newSlugType.weakPointCount = 1;
        newSlugType.canLink = true;
        newSlugType.linkDistance = 1.5f;
        newSlugType.weakPointDamageMultiplier = 1.5f;
        newSlugType.difficultyTier = DifficultyTier.Early;
        newSlugType.linkingBehavior = LinkingBehavior.Medium;
        newSlugType.currencyReward = 25;
        newSlugType.experienceReward = 5;
        newSlugType.isElite = false;
        newSlugType.isApex = false;
        newSlugType.eliteMultiplier = 1.2f;
        newSlugType.apexMultiplier = 1.4f;
        
        // Save to Assets/SlugTypes folder
        string path = $"Assets/SlugTypes/{newSlugType.slugName}.asset";
        AssetDatabase.CreateAsset(newSlugType, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        //Debug.Log($"SlugTypeConfigurator: Created new SlugType: {newSlugType.slugName} at {path}");
    }
    
    [ContextMenu("Debug All SlugType Values")]
    public void DebugAllSlugTypeValues()
    {
        if (slugConfigs == null || slugConfigs.Length == 0)
        {
            //Debug.LogError("No SlugType configs loaded!");
            return;
        }
        
        foreach (SlugTypeConfig config in slugConfigs)
        {
            if (config.slugType == null) continue;
            
            SlugType slugType = config.slugType;
            //Debug.Log($"=== {slugType.slugName} ===");
            //Debug.Log($"Health: {slugType.maxHealth}, Segments: {slugType.segmentCount}");
            //Debug.Log($"Speed: {slugType.moveSpeed}px/s, Effective: {slugType.GetEffectiveSpeed()}px/s");
            //Debug.Log($"Armor: {slugType.armor}, Effective: {slugType.GetEffectiveArmor()}");
            //Debug.Log($"Elite: {slugType.isElite}, Apex: {slugType.isApex}");
            //Debug.Log($"Reward: {slugType.currencyReward}, Effective: {slugType.GetEffectiveReward()}");
        }
    }
    #endif
} 