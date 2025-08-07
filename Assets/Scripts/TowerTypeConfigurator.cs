using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public class TowerTypeConfig
{
    [Header(">>> TOWER ASSIGNMENT <<<")]
    [Space(5)]
    public TowerType towerType; // DRAG TOWER ASSET HERE
    
    [Header(">>> TOWER INFO <<<")]
    [Space(5)]
    public string towerName = "Basic Tower";
    [TextArea(3, 6)]
    public string description = "A basic defensive tower";
    public Color towerColor = Color.white;
    
    [Header("Combat Stats")]
    public int baseDamage = 10;
    public float fireRate = 1f;
    public float range = 3f;
    public float projectileSpeed = 10f;
    public DamageType damageType = DamageType.Physical;
    
    [Header("Cost & Upgrades")]
    public int baseCost = 50;
    public int upgradeCostMultiplier = 2;
    public int maxLevel = 10;
    
    [Header("Tower Category")]
    public TowerCategory category = TowerCategory.Basic;
    public bool hasSpecialAbility = false;
    public string specialAbilityName = "None";
    public float specialCooldown = 30f;
    
    [Header("Visual")]
    public Color projectileColor = Color.yellow;
    
    [Header("Advanced Properties")]
    public bool canTargetAir = true;
    public bool canTargetGround = true;
    public bool piercesTargets = false;
    public int maxPierceTargets = 1;
    public float splashRadius = 0f;
}

public class TowerTypeConfigurator : MonoBehaviour
{
    [Header("Tower Configuration")]
    public TowerTypeConfig[] towerConfigs = new TowerTypeConfig[16];
    
    void Start()
    {
        // Auto-populate if empty
        if (towerConfigs == null || towerConfigs.Length == 0 || towerConfigs[0] == null)
        {
            LoadAndConnectToExistingTowerTypes();
        }
    }
    
    void OnValidate()
    {
        // Auto-save changes to ScriptableObject assets when values change in Inspector
        ApplyAllConfigurationsToTowerTypes();
    }
    
    public void LoadAndConnectToExistingTowerTypes()
    {
#if UNITY_EDITOR
        string[] guids = AssetDatabase.FindAssets("t:TowerType", new[] { "Assets/TowerTypes" });
        List<TowerType> foundTowerTypes = new List<TowerType>();
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TowerType towerType = AssetDatabase.LoadAssetAtPath<TowerType>(path);
            if (towerType != null)
            {
                foundTowerTypes.Add(towerType);
            }
        }
        
        // Sort by category, then by name
        foundTowerTypes.Sort((a, b) => {
            int categoryCompare = a.category.CompareTo(b.category);
            if (categoryCompare != 0) return categoryCompare;
            return a.towerName.CompareTo(b.towerName);
        });
        
        // Ensure we have exactly 16 configs
        towerConfigs = new TowerTypeConfig[16];
        
        for (int i = 0; i < 16; i++)
        {
            towerConfigs[i] = new TowerTypeConfig();
            
            if (i < foundTowerTypes.Count)
            {
                // Assign the TowerType and load its values
                towerConfigs[i].towerType = foundTowerTypes[i];
                LoadConfigFromTowerType(towerConfigs[i]);
            }
        }
        

#endif
    }
    
    void LoadConfigFromTowerType(TowerTypeConfig config)
    {
        if (config.towerType == null) return;
        
        TowerType tower = config.towerType;
        config.towerName = tower.towerName;
        config.description = GetFullTowerDescription(tower.towerName, tower.description);
        config.towerColor = tower.towerColor;
        config.baseDamage = tower.baseDamage;
        config.fireRate = tower.fireRate;
        config.range = tower.range;
        config.projectileSpeed = tower.projectileSpeed;
        config.damageType = tower.damageType;
        config.baseCost = tower.baseCost;
        config.upgradeCostMultiplier = tower.upgradeCostMultiplier;
        config.maxLevel = tower.maxLevel;
        config.category = tower.category;
        config.hasSpecialAbility = tower.hasSpecialAbility;
        config.specialAbilityName = tower.specialAbilityName;
        config.specialCooldown = tower.specialCooldown;
        config.projectileColor = tower.projectileColor;
        config.canTargetAir = tower.canTargetAir;
        config.canTargetGround = tower.canTargetGround;
        config.piercesTargets = tower.piercesTargets;
        config.maxPierceTargets = tower.maxPierceTargets;
        config.splashRadius = tower.splashRadius;
    }
    
    string GetFullTowerDescription(string towerName, string shortDescription)
    {
        switch (towerName)
        {
            case "Bolt Turret":
                return "Rapid-fire DPS tower for consistent damage output, with low weak-point accuracy. Fires 5 shots per second with good range. Special: Rapid Burst increases fire rate by 300-1000%.";
            
            case "Sniper Array":
                return "Long-range precision tower with bonus damage to slug heads and high weak-point accuracy (80-95%). 2x damage to head sections. Special: Precision Shot with guaranteed head-shots.";
            
            case "Arc Bomber":
                return "AoE explosive tower for armor-busting and crowd control, effective against grouped slugs. Immune to basic gun resistance. Special: Mega-Bomb with massive area damage.";
            
            case "Cryo Launcher":
                return "AoE frost tower that slows slugs in its chilling field (5-60% slow). Continuous damage when enemies in range. Special: Freeze Blast stops all slugs in area.";
            
            case "Disruptor Node":
                return "Link-sever specialist focused on breaking slug chains and preventing re-linking for 5-10 seconds. Low damage but essential for chain control. Special: EMP Burst.";
            
            case "Phase Splitter":
                return "Modular support tower with six switchable tools (Gravity Surge, Magnetic Pulse, Phase Dart, EMP Spiker, Overlink Jammer, Stability Erosion). +5% attack boost to nearby towers.";
            
            case "Flux Cannon":
                return "High-energy tower with continuous beam that erodes slug armor (10-30% reduction per second). Sustained damage ideal for tanky targets. Special: Overcharge Beam.";
            
            case "Laser Lattice":
                return "Laser tower that creates web connections with other Laser Lattice towers in 7x7 grid. Modest damage but powerful lattice synergy. Special: Lattice Sync creates laser web.";
            
            case "Quantum Resonator":
                return "Area-effect tower that exposes weak points via Special Attack and applies random debuffs (slow, phase skip, armor reduction). Essential for DPS tower synergy.";
            
            case "Corrosive Plinth":
                return "Mid-range tower that applies stacking damage-over-time effects (up to 3 stacks). +10% damage taken per link in target's chain. Special: Corrosion Burst.";
            
            case "Plasma Cycler":
                return "High-DPS tower that fires powerful plasma bolts but overheats (2s active/2s cooldown). 30-50% weak-point accuracy. Special: Overheat Bypass.";
            
            case "Void Pulser":
                return "Mid-range crowd-control tower that creates void zones, teleporting slugs backward 2 tiles and breaking links. Head-targeting only. Special: Multiple Void Rifts.";
            
            case "Chain Arc Emitter":
                return "Short-range chain-damage tower that arcs to 2-5 smaller slugs or damages sections on larger slugs. 40-60% weak-point accuracy. Special: Chain Storm.";
            
            case "Pulse Chainer":
                return "Long-range artillery tower with slow, powerful ballistic projectiles. 5-50% chain chance to second section. 60-80% weak-point accuracy. Special: Artillery Volley.";
            
            case "Disruptive Blaster":
                return "Mid-range piercing tower that fires shots in straight lines, penetrating all slugs with stacking armor debuff (-5 to -15% per hit). Special: Massive Piercing Blast.";
            
            case "Rewind Spire":
                return "Mid-range DPS/AoE hybrid tower with shrink effect (20-50% path progress reduction). 50-70% weak-point accuracy. Special: Temporal Shrink affects all slugs in area.";
            
            default:
                return shortDescription;
        }
    }
    
    public void ApplyAllConfigurationsToTowerTypes()
    {
#if UNITY_EDITOR
        if (towerConfigs == null) return;
        
        foreach (var config in towerConfigs)
        {
            if (config?.towerType != null)
            {
                ApplyConfigToTowerType(config);
            }
        }
        
        // Force save all assets to disk
        AssetDatabase.SaveAssets();
#endif
    }
    
    void ApplyConfigToTowerType(TowerTypeConfig config)
    {
#if UNITY_EDITOR
        TowerType tower = config.towerType;

        tower.towerName = config.towerName;
        tower.description = GetFullTowerDescription(config.towerName, config.description);
        tower.towerColor = config.towerColor;
        tower.baseDamage = config.baseDamage;
        tower.fireRate = config.fireRate;
        tower.range = config.range;
        tower.projectileSpeed = config.projectileSpeed;
        tower.damageType = config.damageType;
        tower.baseCost = config.baseCost;
        tower.upgradeCostMultiplier = config.upgradeCostMultiplier;
        tower.maxLevel = config.maxLevel;
        tower.category = config.category;
        tower.hasSpecialAbility = config.hasSpecialAbility;
        tower.specialAbilityName = config.specialAbilityName;
        tower.specialCooldown = config.specialCooldown;
        tower.projectileColor = config.projectileColor;
        tower.canTargetAir = config.canTargetAir;
        tower.canTargetGround = config.canTargetGround;
        tower.piercesTargets = config.piercesTargets;
        tower.maxPierceTargets = config.maxPierceTargets;
        tower.splashRadius = config.splashRadius;
        
        EditorUtility.SetDirty(tower);
#endif
    }
    
    // Context menu methods for manual control
    [ContextMenu("Load Tower Types from Assets")]
    public void LoadTowerTypesFromAssets()
    {
        LoadAndConnectToExistingTowerTypes();
    }
    
    [ContextMenu("Reload All Values from Tower Types")]
    public void ReloadAllValuesFromTowerTypes()
    {
        foreach (var config in towerConfigs)
        {
            if (config?.towerType != null)
            {
                LoadConfigFromTowerType(config);
            }
        }
    }
    
    [ContextMenu("Apply All Configurations to Tower Types")]
    public void ApplyAllConfigurationsManual()
    {
        ApplyAllConfigurationsToTowerTypes();
    }
    
    [ContextMenu("Create All 16 Standard Tower Configs")]
    public void CreateAll16StandardTowerConfigs()
    {
        towerConfigs = new TowerTypeConfig[16];
        
        string[] towerNames = {
            "Bolt Turret", "Sniper Array", "Arc Bomber", "Cryo Launcher",
            "Disruptor Node", "Phase Splitter", "Flux Cannon", "Laser Lattice",
            "Quantum Resonator", "Corrosive Plinth", "Plasma Cycler", "Void Pulser",
            "Chain Arc Emitter", "Pulse Chainer", "Disruptive Blaster", "Rewind Spire"
        };
        
        for (int i = 0; i < 16; i++)
        {
            towerConfigs[i] = new TowerTypeConfig();
            towerConfigs[i].towerName = towerNames[i];
            towerConfigs[i].description = GetFullTowerDescription(towerNames[i], "");
            // Set other default values based on tower type
            SetDefaultTowerStats(towerConfigs[i], towerNames[i]);
        }
        

    }
    
    void SetDefaultTowerStats(TowerTypeConfig config, string towerName)
    {
        switch (towerName)
        {
            case "Bolt Turret":
                config.baseDamage = 5; config.fireRate = 5f; config.range = 3f; config.baseCost = 100; config.category = TowerCategory.Basic;
                config.towerColor = new Color(0.8f, 0.8f, 0.8f); config.projectileColor = Color.yellow; break;
            case "Sniper Array":
                config.baseDamage = 50; config.fireRate = 0.33f; config.range = 7.5f; config.baseCost = 250; config.category = TowerCategory.Basic;
                config.towerColor = new Color(0.5f, 0.3f, 0.1f); config.projectileColor = new Color(1f, 0.8f, 0.2f); break;
            case "Arc Bomber":
                config.baseDamage = 30; config.fireRate = 0.5f; config.range = 2.5f; config.baseCost = 200; config.category = TowerCategory.Basic;
                config.towerColor = new Color(1f, 0.5f, 0f); config.splashRadius = 0.75f; break;
            case "Cryo Launcher":
                config.baseDamage = 10; config.fireRate = 1f; config.range = 3.5f; config.baseCost = 150; config.category = TowerCategory.Basic;
                config.towerColor = new Color(0.3f, 0.6f, 1f); config.upgradeCostMultiplier = 3; config.splashRadius = 3.5f; break;
            case "Disruptor Node":
                config.baseDamage = 2; config.fireRate = 2f; config.range = 4f; config.baseCost = 300; config.category = TowerCategory.Advanced;
                config.towerColor = new Color(1f, 0.5f, 0f); break;
            case "Phase Splitter":
                config.baseDamage = 3; config.fireRate = 0.5f; config.range = 2.5f; config.baseCost = 450; config.category = TowerCategory.Advanced;
                config.towerColor = new Color(0.2f, 1f, 1f); config.splashRadius = 2f; break;
            case "Flux Cannon":
                config.baseDamage = 15; config.fireRate = 1f; config.range = 3.75f; config.baseCost = 400; config.category = TowerCategory.Advanced;
                config.towerColor = new Color(1f, 0.2f, 0.8f); config.piercesTargets = true; config.maxPierceTargets = 2; break;
            case "Laser Lattice":
                config.baseDamage = 10; config.fireRate = 1.43f; config.range = 5f; config.baseCost = 350; config.category = TowerCategory.Advanced;
                config.towerColor = new Color(1f, 0.2f, 0.2f); config.piercesTargets = true; config.maxPierceTargets = 3; break;
            case "Quantum Resonator":
                config.baseDamage = 8; config.fireRate = 0.5f; config.range = 3f; config.baseCost = 500; config.category = TowerCategory.Special;
                config.towerColor = new Color(0.8f, 0.2f, 1f); config.splashRadius = 3f; break;
            case "Corrosive Plinth":
                config.baseDamage = 5; config.fireRate = 1f; config.range = 4f; config.baseCost = 275; config.category = TowerCategory.Special;
                config.towerColor = new Color(0.4f, 0.8f, 0.2f); break;
            case "Plasma Cycler":
                config.baseDamage = 30; config.fireRate = 1f; config.range = 3.25f; config.baseCost = 325; config.category = TowerCategory.Special;
                config.towerColor = new Color(1f, 0.2f, 1f); break;
            case "Void Pulser":
                config.baseDamage = 3; config.fireRate = 0.33f; config.range = 2.5f; config.baseCost = 400; config.category = TowerCategory.Special;
                config.towerColor = new Color(0.3f, 0.1f, 0.3f); config.splashRadius = 1f; break;
            case "Chain Arc Emitter":
                config.baseDamage = 10; config.fireRate = 1.25f; config.range = 3f; config.baseCost = 200; config.category = TowerCategory.Elite;
                config.towerColor = new Color(0.8f, 1f, 0.2f); config.piercesTargets = true; config.maxPierceTargets = 5; break;
            case "Pulse Chainer":
                config.baseDamage = 15; config.fireRate = 1f; config.range = 5f; config.baseCost = 300; config.category = TowerCategory.Elite;
                config.towerColor = new Color(0.6f, 0.6f, 0.9f); config.piercesTargets = true; config.maxPierceTargets = 2; break;
            case "Disruptive Blaster":
                config.baseDamage = 20; config.fireRate = 1.25f; config.range = 3.75f; config.baseCost = 250; config.category = TowerCategory.Elite;
                config.towerColor = new Color(1f, 0.8f, 0.2f); config.piercesTargets = true; config.maxPierceTargets = 10; break;
            case "Rewind Spire":
                config.baseDamage = 15; config.fireRate = 1.43f; config.range = 4f; config.baseCost = 300; config.category = TowerCategory.Elite;
                config.towerColor = new Color(0.7f, 0.4f, 0.9f); config.splashRadius = 3f; break;
        }
        
        // Set common defaults
        config.hasSpecialAbility = true;
        config.specialCooldown = 20f + (config.baseCost / 50f); // Scale cooldown with cost
        config.maxLevel = 10;
        config.upgradeCostMultiplier = (config.upgradeCostMultiplier == 0) ? 2 : config.upgradeCostMultiplier;
        config.canTargetAir = true;
        config.canTargetGround = true;
    }
    
    [ContextMenu("Create All 16 Standard TowerType Assets")]
    public void CreateAll16StandardTowerTypeAssets()
    {
#if UNITY_EDITOR
        string[] towerNames = {
            "Bolt Turret", "Sniper Array", "Arc Bomber", "Cryo Launcher",
            "Disruptor Node", "Phase Splitter", "Flux Cannon", "Laser Lattice",
            "Quantum Resonator", "Corrosive Plinth", "Plasma Cycler", "Void Pulser",
            "Chain Arc Emitter", "Pulse Chainer", "Disruptive Blaster", "Rewind Spire"
        };
        
        for (int i = 0; i < 16; i++)
        {
            // Create the TowerType ScriptableObject instance
            TowerType newTower = ScriptableObject.CreateInstance<TowerType>();
            
            // Set the name and basic properties
            newTower.towerName = towerNames[i];
            newTower.description = GetFullTowerDescription(towerNames[i], "");
            
            // Set stats based on tower type
            SetTowerTypeStats(newTower, towerNames[i]);
            
            // Create the asset file
            string fileName = towerNames[i].Replace(" ", "");
            string assetPath = $"Assets/TowerTypes/{fileName}.asset";
            
            // Delete existing asset if it exists
            if (UnityEditor.AssetDatabase.LoadAssetAtPath<TowerType>(assetPath) != null)
            {
                UnityEditor.AssetDatabase.DeleteAsset(assetPath);
            }
            
            // Create new asset
            UnityEditor.AssetDatabase.CreateAsset(newTower, assetPath);
        }
        
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();

#endif
    }
    
    void SetTowerTypeStats(TowerType tower, string towerName)
    {
        switch (towerName)
        {
            case "Bolt Turret":
                tower.baseDamage = 5; tower.fireRate = 5f; tower.range = 3f; tower.baseCost = 100; tower.category = TowerCategory.Basic;
                tower.towerColor = new Color(0.8f, 0.8f, 0.8f); tower.projectileColor = Color.yellow; break;
            case "Sniper Array":
                tower.baseDamage = 50; tower.fireRate = 0.33f; tower.range = 7.5f; tower.baseCost = 250; tower.category = TowerCategory.Basic;
                tower.towerColor = new Color(0.5f, 0.3f, 0.1f); tower.projectileColor = new Color(1f, 0.8f, 0.2f); break;
            case "Arc Bomber":
                tower.baseDamage = 30; tower.fireRate = 0.5f; tower.range = 2.5f; tower.baseCost = 200; tower.category = TowerCategory.Basic;
                tower.towerColor = new Color(1f, 0.5f, 0f); tower.splashRadius = 0.75f; break;
            case "Cryo Launcher":
                tower.baseDamage = 10; tower.fireRate = 1f; tower.range = 3.5f; tower.baseCost = 150; tower.category = TowerCategory.Basic;
                tower.towerColor = new Color(0.3f, 0.6f, 1f); tower.upgradeCostMultiplier = 3; tower.splashRadius = 3.5f; break;
            case "Disruptor Node":
                tower.baseDamage = 2; tower.fireRate = 2f; tower.range = 4f; tower.baseCost = 300; tower.category = TowerCategory.Advanced;
                tower.towerColor = new Color(1f, 0.5f, 0f); break;
            case "Phase Splitter":
                tower.baseDamage = 3; tower.fireRate = 0.5f; tower.range = 2.5f; tower.baseCost = 450; tower.category = TowerCategory.Advanced;
                tower.towerColor = new Color(0.2f, 1f, 1f); tower.splashRadius = 2f; break;
            case "Flux Cannon":
                tower.baseDamage = 15; tower.fireRate = 1f; tower.range = 3.75f; tower.baseCost = 400; tower.category = TowerCategory.Advanced;
                tower.towerColor = new Color(1f, 0.2f, 0.8f); tower.piercesTargets = true; tower.maxPierceTargets = 2; break;
            case "Laser Lattice":
                tower.baseDamage = 10; tower.fireRate = 1.43f; tower.range = 5f; tower.baseCost = 350; tower.category = TowerCategory.Advanced;
                tower.towerColor = new Color(1f, 0.2f, 0.2f); tower.piercesTargets = true; tower.maxPierceTargets = 3; break;
            case "Quantum Resonator":
                tower.baseDamage = 8; tower.fireRate = 0.5f; tower.range = 3f; tower.baseCost = 500; tower.category = TowerCategory.Special;
                tower.towerColor = new Color(0.8f, 0.2f, 1f); tower.splashRadius = 3f; break;
            case "Corrosive Plinth":
                tower.baseDamage = 5; tower.fireRate = 1f; tower.range = 4f; tower.baseCost = 275; tower.category = TowerCategory.Special;
                tower.towerColor = new Color(0.4f, 0.8f, 0.2f); break;
            case "Plasma Cycler":
                tower.baseDamage = 30; tower.fireRate = 1f; tower.range = 3.25f; tower.baseCost = 325; tower.category = TowerCategory.Special;
                tower.towerColor = new Color(1f, 0.2f, 1f); break;
            case "Void Pulser":
                tower.baseDamage = 3; tower.fireRate = 0.33f; tower.range = 2.5f; tower.baseCost = 400; tower.category = TowerCategory.Special;
                tower.towerColor = new Color(0.3f, 0.1f, 0.3f); tower.splashRadius = 1f; break;
            case "Chain Arc Emitter":
                tower.baseDamage = 10; tower.fireRate = 1.25f; tower.range = 3f; tower.baseCost = 200; tower.category = TowerCategory.Elite;
                tower.towerColor = new Color(0.8f, 1f, 0.2f); tower.piercesTargets = true; tower.maxPierceTargets = 5; break;
            case "Pulse Chainer":
                tower.baseDamage = 15; tower.fireRate = 1f; tower.range = 5f; tower.baseCost = 300; tower.category = TowerCategory.Elite;
                tower.towerColor = new Color(0.6f, 0.6f, 0.9f); tower.piercesTargets = true; tower.maxPierceTargets = 2; break;
            case "Disruptive Blaster":
                tower.baseDamage = 20; tower.fireRate = 1.25f; tower.range = 3.75f; tower.baseCost = 250; tower.category = TowerCategory.Elite;
                tower.towerColor = new Color(1f, 0.8f, 0.2f); tower.piercesTargets = true; tower.maxPierceTargets = 10; break;
            case "Rewind Spire":
                tower.baseDamage = 15; tower.fireRate = 1.43f; tower.range = 4f; tower.baseCost = 300; tower.category = TowerCategory.Elite;
                tower.towerColor = new Color(0.7f, 0.4f, 0.9f); tower.splashRadius = 3f; break;
        }
        
        // Set common defaults
        tower.hasSpecialAbility = true;
        tower.specialCooldown = 20f + (tower.baseCost / 50f);
        tower.maxLevel = 10;
        tower.upgradeCostMultiplier = (tower.upgradeCostMultiplier == 0) ? 2 : tower.upgradeCostMultiplier;
        tower.canTargetAir = true;
        tower.canTargetGround = true;
    }

    [ContextMenu("Debug All Tower Type Values")]
    public void DebugAllTowerTypeValues()
    {
        for (int i = 0; i < towerConfigs.Length; i++)
        {
            var config = towerConfigs[i];
            if (config?.towerType != null)
            {
    
            }
        }
    }
}