using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SimpleWaveSpawner : MonoBehaviour
{
    [Header("Spawn Configuration")]
    public Transform spawnPoint;
    public int laneId = 0;
    public float spawnInterval = 2f;
    public Sprite slugSprite; // Optional sprite for slugs
    
    [Header("Wave Configuration")]
    public List<SlugType> availableSlugTypes = new List<SlugType>();
    public int slugsPerWave = 1; // Only spawn 1 slug
    public float delayBetweenWaves = 5f;
    
    [Header("Manual Slug Type Assignment")]
    public SlugType[] manualSlugTypes; // Manually assign slug types here if auto-loading fails
    
    [Header("Debug")]
    public bool autoStart = false; // Disable auto start
    public bool showDebugInfo = true;
    
    private float nextSpawnTime;
    private int currentWave = 0;
    private int slugsSpawnedThisWave = 0;
    private bool isWaveActive = false;
    
    void Start()
    {
        LoadSlugTypes();
        
        if (autoStart)
        {
            Invoke(nameof(StartNextWave), 2f);
        }
    }
    
    void LoadSlugTypes()
    {
        availableSlugTypes.Clear();
        
        // Try manual assignment first
        if (manualSlugTypes != null && manualSlugTypes.Length > 0)
        {
            foreach (var slugType in manualSlugTypes)
            {
                if (slugType != null)
                {
                    availableSlugTypes.Add(slugType);
                }
            }
            //Debug.Log($"SimpleWaveSpawner: Loaded {availableSlugTypes.Count} slug types from manual assignment");
            return;
        }
        
        // Load from Assets/SlugTypes folder using AssetDatabase
        #if UNITY_EDITOR
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:SlugType", new[] {"Assets/SlugTypes"});
        //Debug.Log($"SimpleWaveSpawner: Found {guids.Length} SlugType assets");
        
        foreach (string guid in guids)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            SlugType slugType = UnityEditor.AssetDatabase.LoadAssetAtPath<SlugType>(path);
            if (slugType != null)
            {
                availableSlugTypes.Add(slugType);
                //Debug.Log($"SimpleWaveSpawner: Loaded {slugType.slugName}");
            }
        }
        #else
        //Debug.LogError("SimpleWaveSpawner: In build mode - manually assign slug types in inspector!");
        #endif
        
        if (availableSlugTypes.Count == 0)
        {
            //Debug.LogError("SimpleWaveSpawner: No slug types found! Make sure SlugType assets exist in Assets/SlugTypes folder.");
            //Debug.LogError("If running in build mode, manually assign slug types in the inspector.");
        }
        else
        {
            //Debug.Log($"SimpleWaveSpawner: Successfully loaded {availableSlugTypes.Count} slug types");
        }
    }
    
    void Update()
    {
        if (isWaveActive && Time.time >= nextSpawnTime)
        {
            SpawnNextSlug();
        }
    }
    
    void SpawnNextSlug()
    {
        if (availableSlugTypes.Count == 0)
        {
            //Debug.LogError("SimpleWaveSpawner: No slug types available!");
            return;
        }
        
        // Select a random slug type
        SlugType selectedType = availableSlugTypes[Random.Range(0, availableSlugTypes.Count)];
        
        // Create the slug
        SpawnSlug(selectedType);
        
        // Schedule next spawn
        nextSpawnTime = Time.time + spawnInterval;
        slugsSpawnedThisWave++;
        
        // Check if wave is complete
        if (slugsSpawnedThisWave >= slugsPerWave)
        {
            CompleteWave();
        }
    }
    
    void SpawnSlug(SlugType slugType)
    {
        if (spawnPoint == null)
        {
            //Debug.LogError("SimpleWaveSpawner: No spawn point assigned!");
            return;
        }
        
        // Create slug GameObject
        GameObject slugObject = new GameObject($"SnakeSlug_{slugType.slugName}_{currentWave}_{slugsSpawnedThisWave}");
        slugObject.transform.position = spawnPoint.position;
        
        // Add SnakeSlugManager component
        SnakeSlugManager slugManager = slugObject.AddComponent<SnakeSlugManager>();
        // Configure the slug
        slugManager.slugType = slugType;
        slugManager.laneId = laneId;
        
        if (showDebugInfo)
        {
            //Debug.Log($"SimpleWaveSpawner: Spawned {slugType.slugName} (Wave {currentWave + 1}, Slug {slugsSpawnedThisWave + 1})");
        }
    }
    
    void CompleteWave()
    {
        isWaveActive = false;
        currentWave++;
        
        if (showDebugInfo)
        {
            //Debug.Log($"SimpleWaveSpawner: Wave {currentWave} complete! Spawned {slugsSpawnedThisWave} slugs");
        }
        
        // Start next wave after delay
        Invoke(nameof(StartNextWave), delayBetweenWaves);
    }
    
    [ContextMenu("Start Next Wave")]
    public void StartNextWave()
    {
        isWaveActive = true;
        slugsSpawnedThisWave = 0;
        nextSpawnTime = Time.time + spawnInterval;
        
        if (showDebugInfo)
        {
            //Debug.Log($"SimpleWaveSpawner: Starting Wave {currentWave + 1}");
        }
    }
    
    public void SpawnSingleSlug()
    {
        if (availableSlugTypes == null || availableSlugTypes.Count == 0)
        {
            //Debug.LogError("SimpleWaveSpawner: No slug types available!");
            return;
        }
        
        // Get random slug type
        SlugType randomSlugType = availableSlugTypes[Random.Range(0, availableSlugTypes.Count)];
        
        // Spawn the slug
        SpawnSlug(randomSlugType);
        
        //Debug.Log($"SimpleWaveSpawner: Manually spawned single slug: {randomSlugType.slugName}");
    }
    
    [ContextMenu("Debug Status")]
    public void DebugStatus()
    {
        //Debug.Log($"=== SimpleWaveSpawner Status ===");
        //Debug.Log($"Current Wave: {currentWave + 1}");
        //Debug.Log($"Slugs Spawned This Wave: {slugsSpawnedThisWave}/{slugsPerWave}");
        //Debug.Log($"Wave Active: {isWaveActive}");
        //Debug.Log($"Available Slug Types: {availableSlugTypes.Count}");
        //Debug.Log($"Spawn Point: {(spawnPoint != null ? spawnPoint.name : "null")}");
        //Debug.Log($"Lane ID: {laneId}");
    }
}