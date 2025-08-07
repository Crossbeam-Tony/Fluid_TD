using UnityEngine;

public class SnakeSlugSetup : MonoBehaviour
{
    [Header("Setup References")]
    public SimpleWaveSpawner waveSpawner;
    public Transform spawnPoint;
    
    [Header("Auto Setup")]
    public bool autoSetupOnStart = true;
    public bool createTestSpawnPoint = true;
    
    void Start()
    {
        if (autoSetupOnStart)
        {
            SetupSnakeSlugSystem();
        }
    }
    
    [ContextMenu("Setup Snake Slug System")]
    public void SetupSnakeSlugSystem()
    {
        //Debug.Log("=== SETTING UP SNAKE SLUG SYSTEM ===");
        
        // Find or create SimpleWaveSpawner
        if (waveSpawner == null)
        {
            waveSpawner = FindFirstObjectByType<SimpleWaveSpawner>();
            if (waveSpawner == null)
            {
                GameObject spawnerObj = new GameObject("SimpleWaveSpawner");
                waveSpawner = spawnerObj.AddComponent<SimpleWaveSpawner>();
                //Debug.Log("Created new SimpleWaveSpawner");
            }
        }
        
        // Find or create spawn point
        if (spawnPoint == null)
        {
            spawnPoint = GameObject.Find("SpawnPoint")?.transform;
            if (spawnPoint == null && createTestSpawnPoint)
            {
                GameObject spawnPointObj = new GameObject("SpawnPoint");
                spawnPoint = spawnPointObj.transform;
                spawnPoint.position = new Vector3(-10f, 0f, 0f); // Left side of screen
                //Debug.Log("Created test spawn point at (-10, 0, 0)");
            }
        }
        
        // Configure wave spawner
        if (waveSpawner != null && spawnPoint != null)
        {
            waveSpawner.spawnPoint = spawnPoint;
            waveSpawner.laneId = 0;
            waveSpawner.spawnInterval = 3f;
            waveSpawner.slugsPerWave = 3;
            waveSpawner.delayBetweenWaves = 5f;
            waveSpawner.autoStart = true;
            waveSpawner.showDebugInfo = true;
            
            //Debug.Log("Configured SimpleWaveSpawner");
        }
        
        // Verify waypoints exist
        WaypointNode[] waypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        if (waypoints.Length == 0)
        {
            //Debug.LogWarning("No waypoints found! Create waypoints for slugs to follow.");
        }
        else
        {
            //Debug.Log($"Found {waypoints.Length} waypoints");
            
            // Check waypoint connections
            int connectedWaypoints = 0;
            int unconnectedWaypoints = 0;
            
            foreach (WaypointNode waypoint in waypoints)
            {
                if (waypoint.nextNode != null || waypoint.previousNode != null)
                {
                    connectedWaypoints++;
                }
                else
                {
                    unconnectedWaypoints++;
                }
            }
            
            //Debug.Log($"Waypoint connection status: {connectedWaypoints} connected, {unconnectedWaypoints} unconnected");
            
            // Auto-connect waypoints if needed
            if (unconnectedWaypoints > 0)
            {
                //Debug.Log("Auto-connecting waypoints...");
                WaypointNode.AutoConnectAllWaypoints();
                
                // Verify connections after auto-connect
                connectedWaypoints = 0;
                unconnectedWaypoints = 0;
                
                foreach (WaypointNode waypoint in waypoints)
                {
                    if (waypoint.nextNode != null || waypoint.previousNode != null)
                    {
                        connectedWaypoints++;
                    }
                    else
                    {
                        unconnectedWaypoints++;
                    }
                }
                
                //Debug.Log($"After auto-connect: {connectedWaypoints} connected, {unconnectedWaypoints} unconnected");
            }
            
            // Show waypoint details for debugging
            if (waveSpawner != null && waveSpawner.showDebugInfo)
            {
                //Debug.Log("=== WAYPOINT DETAILS ===");
                foreach (WaypointNode waypoint in waypoints)
                {
                    string status = waypoint.nextNode != null ? "CONNECTED" : "UNCONNECTED";
                    //Debug.Log($"Waypoint {waypoint.name} (Lane {waypoint.laneId}): {status}");
                }
            }
        }
        
        //Debug.Log("=== SNAKE SLUG SYSTEM SETUP COMPLETE ===");
        //Debug.Log("The system will automatically start spawning slugs in 2 seconds");
        //Debug.Log("Use 'Spawn Single Slug' context menu to test individual slugs");
    }
    
    [ContextMenu("Test Single Slug")]
    public void TestSingleSlug()
    {
        if (waveSpawner == null)
        {
            //Debug.LogError("No SimpleWaveSpawner found! Run setup first.");
            return;
        }
        
        waveSpawner.SpawnSingleSlug();
    }
    
    [ContextMenu("Start Wave")]
    public void StartWave()
    {
        if (waveSpawner == null)
        {
            //Debug.LogError("No SimpleWaveSpawner found! Run setup first.");
            return;
        }
        
        waveSpawner.StartNextWave();
    }
    
    [ContextMenu("Debug System Status")]
    public void DebugSystemStatus()
    {
        //Debug.Log("=== SNAKE SLUG SYSTEM STATUS ===");
        
        // Check wave spawner
        if (waveSpawner != null)
        {
            //Debug.Log("✓ SimpleWaveSpawner found");
            waveSpawner.DebugStatus();
        }
        else
        {
            //Debug.LogError("✗ SimpleWaveSpawner not found");
        }
        
        // Check spawn point
        if (spawnPoint != null)
        {
            //Debug.Log($"✓ Spawn point found: {spawnPoint.name} at {spawnPoint.position}");
        }
        else
        {
            //Debug.LogError("✗ Spawn point not found");
        }
        
        // Check waypoints
        WaypointNode[] waypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        //Debug.Log($"✓ Found {waypoints.Length} waypoints");
        
        // Check slug types
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:SlugType");
        //Debug.Log($"✓ Found {guids.Length} slug types");
        
        // Check active slugs
        SnakeSlugManager[] activeSlugs = FindObjectsByType<SnakeSlugManager>(FindObjectsSortMode.None);
        //Debug.Log($"✓ {activeSlugs.Length} active slugs in scene");
    }
    
    [ContextMenu("Reset System")]
    public void ResetSystem()
    {
        //Debug.Log("=== RESETTING SNAKE SLUG SYSTEM ===");
        
        // Destroy all active slugs
        SnakeSlugManager[] activeSlugs = FindObjectsByType<SnakeSlugManager>(FindObjectsSortMode.None);
        foreach (SnakeSlugManager slug in activeSlugs)
        {
            DestroyImmediate(slug.gameObject);
        }
        //Debug.Log($"Destroyed {activeSlugs.Length} active slugs");
        
        // Reset wave spawner
        if (waveSpawner != null)
        {
            waveSpawner.CancelInvoke();
            //Debug.Log("Reset wave spawner");
        }
        
        //Debug.Log("System reset complete");
    }
}