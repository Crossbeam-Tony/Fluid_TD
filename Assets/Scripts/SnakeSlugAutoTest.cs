using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SnakeSlugAutoTest : MonoBehaviour
{
    [Header("Auto Test Settings")]
    public bool runTestOnStart = true;
    public float testDelay = 3f;
    public int testSlugCount = 3;
    
    [Header("Test Results")]
    [SerializeField] private bool testCompleted = false;
    [SerializeField] private string testStatus = "Not started";
    
    void Start()
    {
        //Debug.Log("=== CLEANING UP BROKEN SCRIPTS AND TESTING SLUG SYSTEM ===");
        
        // Clean up broken script references first
        CleanupBrokenScripts();
        
        // Wait a frame, then run the test
        StartCoroutine(RunTestAfterCleanup());
    }
    
    void CleanupBrokenScripts()
    {
        //Debug.Log("Cleaning up broken script references...");
        
        #if UNITY_EDITOR
        // Find all GameObjects with missing scripts
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        int cleanedCount = 0;
        
        foreach (GameObject obj in allObjects)
        {
            // Get all components
            Component[] components = obj.GetComponents<Component>();
            
            // Check for null (missing) components
            for (int i = components.Length - 1; i >= 0; i--)
            {
                if (components[i] == null)
                {
                    // Remove the missing component using GameObjectUtility
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
                    cleanedCount++;
                    break; // Only need to call this once per object
                }
            }
        }
        
        //Debug.Log($"Cleaned up {cleanedCount} broken script references");
        #else
        //Debug.Log("Cleanup only works in editor mode");
        #endif
    }
    
    IEnumerator RunTestAfterCleanup()
    {
        yield return null; // Wait one frame
        
        //Debug.Log("Starting clean slug system test...");
        RunAutoTest();
    }
    
    void RunAutoTest()
    {
        //Debug.Log("=== SNAKE SLUG AUTO TEST STARTING ===");
        testStatus = "Running test...";
        
        // Step 1: Check if SnakeSlugSetup exists
        SnakeSlugSetup setup = FindFirstObjectByType<SnakeSlugSetup>();
        if (setup == null)
        {
            //Debug.Log("Creating SnakeSlugSetup...");
            GameObject setupObj = new GameObject("SnakeSlugSetup");
            setup = setupObj.AddComponent<SnakeSlugSetup>();
        }
        
        // Step 2: Run setup
        //Debug.Log("Running SnakeSlugSetup...");
        setup.SetupSnakeSlugSystem();
        
        // Step 3: Check SimpleWaveSpawner
        SimpleWaveSpawner spawner = FindFirstObjectByType<SimpleWaveSpawner>();
        if (spawner == null)
        {
            testStatus = "FAILED: No SimpleWaveSpawner found after setup";
            //Debug.LogError(testStatus);
            return;
        }
        
        // Step 4: Check waypoints
        WaypointNode[] waypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        if (waypoints.Length == 0)
        {
            testStatus = "WARNING: No waypoints found - slugs won't move";
            //Debug.LogWarning(testStatus);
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
            
            //Debug.Log($"Waypoint connections: {connectedWaypoints} connected, {unconnectedWaypoints} unconnected");
            
            // Auto-connect if needed
            if (unconnectedWaypoints > 0)
            {
                //Debug.Log("Auto-connecting waypoints...");
                WaypointNode.AutoConnectAllWaypoints();
                
                // Re-check connections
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
            
            // Show waypoint details
            //Debug.Log("=== WAYPOINT DETAILS ===");
            foreach (WaypointNode waypoint in waypoints)
            {
                string status = waypoint.nextNode != null ? "CONNECTED" : "UNCONNECTED";
                //Debug.Log($"Waypoint {waypoint.name} (Lane {waypoint.laneId}): {status}");
            }
        }
        
        // Step 5: Check slug types
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:SlugType");
        if (guids.Length == 0)
        {
            testStatus = "FAILED: No SlugType assets found";
            //Debug.LogError(testStatus);
            return;
        }
        //Debug.Log($"Found {guids.Length} slug types");
        
        // Step 6: Test spawning
        //Debug.Log("Testing slug spawning...");
        for (int i = 0; i < testSlugCount; i++)
        {
            spawner.SpawnSingleSlug();
        }
        
        // Step 7: Check active slugs
        SnakeSlugManager[] activeSlugs = FindObjectsByType<SnakeSlugManager>(FindObjectsSortMode.None);
        //Debug.Log($"Successfully spawned {activeSlugs.Length} test slugs");
        
        testCompleted = true;
        testStatus = $"SUCCESS: Test completed. {activeSlugs.Length} slugs active.";
        
        //Debug.Log("=== SNAKE SLUG AUTO TEST COMPLETE ===");
        //Debug.Log(testStatus);
        //Debug.Log("The SnakeSlug system is working correctly!");
    }
    
    void Update()
    {
        // Display test status in console
        if (Input.GetKeyDown(KeyCode.T))
        {
            //Debug.Log($"=== TEST STATUS ===");
            //Debug.Log($"Completed: {testCompleted}");
            //Debug.Log($"Status: {testStatus}");
            
            // Show current system state
            SimpleWaveSpawner spawner = FindFirstObjectByType<SimpleWaveSpawner>();
            SnakeSlugManager[] slugs = FindObjectsByType<SnakeSlugManager>(FindObjectsSortMode.None);
            WaypointNode[] waypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
            
            //Debug.Log($"Active spawner: {(spawner != null ? "YES" : "NO")}");
            //Debug.Log($"Active slugs: {slugs.Length}");
            //Debug.Log($"Waypoints: {waypoints.Length}");
        }
    }
}