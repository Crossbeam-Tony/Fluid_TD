using UnityEngine;

public class SetupHelper : MonoBehaviour
{
    [Header("Setup Options")]
    public bool autoConnectWaypointsOnStart = true;
    public bool createEnemyTag = true;
    
    void OnEnable()
    {
        if (autoConnectWaypointsOnStart)
        {
            //Debug.Log("SetupHelper enabled - auto-connecting waypoints");
            AutoConnectWaypoints();
        }
    }
    
    void Start()
    {
        // Force preserve connections when entering Play Mode
        //Debug.Log("SetupHelper Start - preserving connections for Play Mode");
        ForcePreserveAllConnections();
    }
    
    [ContextMenu("Auto-Connect Waypoints")]
    public void AutoConnectWaypoints()
    {
        //Debug.Log("=== AUTO-CONNECTING WAYPOINTS ===");
        
        // Find all waypoints
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        //Debug.Log($"Found {allWaypoints.Length} waypoints to connect");
        
        if (allWaypoints.Length > 0)
        {
            // Use the first waypoint's auto-connect method
            allWaypoints[0].AutoConnectAllWaypointsInstance();
            
            // Preserve all connections
            PreserveAllConnections();
            
            // Debug the connections after connecting
            DebugWaypointConnections();
        }
        else
        {
            //Debug.LogWarning("No waypoints found to connect!");
        }
    }
    
    [ContextMenu("Preserve All Connections")]
    public void PreserveAllConnections()
    {
        //Debug.Log("=== PRESERVING ALL CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.PreserveConnections();
        }
        
        //Debug.Log($"Preserved connections for {allWaypoints.Length} waypoints");
    }
    
    [ContextMenu("Restore All Connections")]
    public void RestoreAllConnections()
    {
        //Debug.Log("=== RESTORING ALL CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.RestoreConnections();
        }
        
        //Debug.Log($"Restored connections for {allWaypoints.Length} waypoints");
    }
    
    [ContextMenu("Force Reconnect Waypoints")]
    public void ForceReconnectWaypoints()
    {
        //Debug.Log("=== FORCE RECONNECTING WAYPOINTS ===");
        
        // First clear all connections
        ClearAllConnections();
        
        // Then reconnect them
        AutoConnectWaypoints();
    }
    
    [ContextMenu("Clear All Connections")]
    public void ClearAllConnections()
    {
        //Debug.Log("=== CLEARING ALL CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.ClearAllConnectionsInstance();
        }
        
        //Debug.Log("Cleared all waypoint connections");
    }
    
    [ContextMenu("Debug Waypoint Connections")]
    public void DebugWaypointConnections()
    {
        //Debug.Log("=== DEBUGGING WAYPOINT CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            //Debug.Log($"Waypoint: {waypoint.name}, Lane: {waypoint.laneId}, Next: {(waypoint.nextNode != null ? waypoint.nextNode.name : "null")}");
        }
    }
    
    [ContextMenu("Debug Waypoint Connections Detailed")]
    public void DebugWaypointConnectionsDetailed()
    {
        //Debug.Log("=== DETAILED WAYPOINT CONNECTION DEBUG ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        // Group by lane
        var lanes = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<WaypointNode>>();
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            if (!lanes.ContainsKey(waypoint.laneId))
                lanes[waypoint.laneId] = new System.Collections.Generic.List<WaypointNode>();
            lanes[waypoint.laneId].Add(waypoint);
        }
        
        foreach (var laneEntry in lanes)
        {
            int laneId = laneEntry.Key;
            var lane = laneEntry.Value;
            
            //Debug.Log($"=== LANE {laneId} ===");
            //Debug.Log($"Waypoints in lane: {lane.Count}");
            
            // Sort by name
            lane.Sort((a, b) => string.Compare(a.name, b.name));
            
            for (int i = 0; i < lane.Count; i++)
            {
                var waypoint = lane[i];
                string nextName = waypoint.nextNode != null ? waypoint.nextNode.name : "null";
                string prevName = waypoint.previousNode != null ? waypoint.previousNode.name : "null";
                
                //Debug.Log($"  {i}: {waypoint.name} -> {nextName} (prev: {prevName})");
            }
        }
    }
    
    [ContextMenu("Spawn Test Slugs")]
    public void SpawnTestSlugs()
    {
        //Debug.Log("=== SPAWNING TEST SLUGS ===");
        
        // WaveManager waveManager = FindObjectOfType<WaveManager>();
        // if (waveManager != null)
        // {
        //     waveManager.StartNextWave();
        // }
        // else
        // {
        //     //Debug.LogWarning("No WaveManager found in scene!");
        // }
    }
    
    [ContextMenu("Clear All Slugs")]
    public void ClearAllSlugs()
    {
        //Debug.Log("=== CLEARING ALL SLUGS ===");
        
        // SlugManager[] allSlugs = FindObjectsOfType<SlugManager>();
        // foreach (SlugManager slug in allSlugs)
        // {
        //     DestroyImmediate(slug.gameObject);
        // }
        
        // //Debug.Log($"Cleared {allSlugs.Length} slugs");
    }
    
    [ContextMenu("Fix Missing Scripts")]
    public void FixMissingScripts()
    {
        //Debug.Log("=== FIXING MISSING SCRIPTS ===");
        
        // Find all GameObjects that look like waypoints but might be missing the script
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        int fixedCount = 0;
        
        foreach (GameObject obj in allObjects)
        {
            // Only fix actual waypoint objects, not other scripts or slugs
            if ((obj.name.Contains("Waypoint") || obj.name.Contains("Lane")) && 
                !obj.name.Contains("Slug_") && 
                !obj.name.Contains("Creator") && 
                !obj.name.Contains("Placer"))
            {
                // Check if it's missing the WaypointNode component
                WaypointNode waypointNode = obj.GetComponent<WaypointNode>();
                if (waypointNode == null)
                {
                    //Debug.Log($"Adding missing WaypointNode script to: {obj.name}");
                    waypointNode = obj.AddComponent<WaypointNode>();
                    fixedCount++;
                }
            }
        }
        
        //Debug.Log($"Fixed {fixedCount} missing WaypointNode scripts");
    }
    
    [ContextMenu("Setup All Waypoints")]
    public void SetupAllWaypoints()
    {
        //Debug.Log("=== SETTING UP ALL WAYPOINTS ===");
        FixBrokenScriptReferences(); // Fix broken references first
        FixMissingScripts(); // Then add any missing scripts
        AutoConnectWaypoints(); // Finally connect everything
    }

    [ContextMenu("Check Script References")]
    public void CheckScriptReferences()
    {
        //Debug.Log("=== CHECKING SCRIPT REFERENCES ===");
        
        // Find all GameObjects that look like waypoints
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        int waypointCount = 0;
        int brokenCount = 0;
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("Waypoint") || obj.name.Contains("Lane"))
            {
                waypointCount++;
                
                // Check for broken script references
                Component[] components = obj.GetComponents<Component>();
                bool hasWaypointNode = false;
                bool hasBrokenReference = false;
                
                foreach (Component comp in components)
                {
                    if (comp == null)
                    {
                        hasBrokenReference = true;
                        //Debug.LogError($"BROKEN REFERENCE found on: {obj.name}");
                    }
                    else if (comp.GetType().Name == "WaypointNode")
                    {
                        hasWaypointNode = true;
                    }
                }
                
                if (hasBrokenReference)
                {
                    brokenCount++;
                }
                
                if (!hasWaypointNode)
                {
                    //Debug.LogWarning($"Missing WaypointNode script on: {obj.name}");
                }
                else
                {
                    //Debug.Log($"✓ Valid waypoint: {obj.name}");
                }
            }
        }
        
        //Debug.Log($"Found {waypointCount} waypoint objects, {brokenCount} with broken references");
        
        if (brokenCount > 0)
        {
            //Debug.LogError("RECOMMENDATION: Delete and recreate waypoints with broken references!");
        }
    }

    [ContextMenu("Fix Broken Script References")]
    public void FixBrokenScriptReferences()
    {
        //Debug.Log("=== FIXING BROKEN SCRIPT REFERENCES ===");
        
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        int fixedCount = 0;
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("Waypoint") || obj.name.Contains("Lane"))
            {
                Component[] components = obj.GetComponents<Component>();
                bool hasBrokenReference = false;
                
                // Check for broken references
                foreach (Component comp in components)
                {
                    if (comp == null)
                    {
                        hasBrokenReference = true;
                        break;
                    }
                }
                
                if (hasBrokenReference)
                {
                    //Debug.Log($"Fixing broken references on: {obj.name}");
                    
                    // Remove all components except Transform
                    Component[] allComps = obj.GetComponents<Component>();
                    foreach (Component comp in allComps)
                    {
                        if (comp != null && comp.GetType() != typeof(Transform))
                        {
                            //Debug.Log($"Removing broken component: {comp.GetType().Name}");
                            DestroyImmediate(comp);
                        }
                    }
                    
                    // Add WaypointNode script back
                    obj.AddComponent<WaypointNode>();
                    fixedCount++;
                    
                    //Debug.Log($"✓ Fixed {obj.name}");
                }
            }
        }
        
        //Debug.Log($"Fixed {fixedCount} objects with broken script references");
    }

    [ContextMenu("Check Connection Persistence")]
    public void CheckConnectionPersistence()
    {
        //Debug.Log("=== CHECKING CONNECTION PERSISTENCE ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            //Debug.Log($"=== {waypoint.name} ===");
            //Debug.Log($"  nextNode: {(waypoint.nextNode != null ? waypoint.nextNode.name : "null")}");
            //Debug.Log($"  previousNode: {(waypoint.previousNode != null ? waypoint.previousNode.name : "null")}");
            //Debug.Log($"  nextNodeName (saved): {waypoint.nextNodeName}");
            //Debug.Log($"  previousNodeName (saved): {waypoint.previousNodeName}");
        }
    }
    
    [ContextMenu("Force Preserve All Connections")]
    public void ForcePreserveAllConnections()
    {
        //Debug.Log("=== FORCE PRESERVING ALL CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.PreserveConnections();
        }
        
        //Debug.Log($"Preserved connections for {allWaypoints.Length} waypoints");
    }
    
    [ContextMenu("Force Restore All Connections")]
    public void ForceRestoreAllConnections()
    {
        //Debug.Log("=== FORCE RESTORING ALL CONNECTIONS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.RestoreConnections();
        }
        
        //Debug.Log($"Restored connections for {allWaypoints.Length} waypoints");
    }

    [ContextMenu("Fix Lane Assignments")]
    public void FixLaneAssignments()
    {
        //Debug.Log("=== FIXING LANE ASSIGNMENTS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        // Find all waypoints that are connected to each other
        var connectedGroups = new System.Collections.Generic.List<System.Collections.Generic.List<WaypointNode>>();
        var processedWaypoints = new System.Collections.Generic.HashSet<WaypointNode>();
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            if (processedWaypoints.Contains(waypoint)) continue;
            
            // Start a new connected group
            var group = new System.Collections.Generic.List<WaypointNode>();
            var toProcess = new System.Collections.Generic.Queue<WaypointNode>();
            toProcess.Enqueue(waypoint);
            
            while (toProcess.Count > 0)
            {
                WaypointNode current = toProcess.Dequeue();
                if (processedWaypoints.Contains(current)) continue;
                
                processedWaypoints.Add(current);
                group.Add(current);
                
                // Add connected waypoints to processing queue
                if (current.nextNode != null && !processedWaypoints.Contains(current.nextNode))
                    toProcess.Enqueue(current.nextNode);
                if (current.previousNode != null && !processedWaypoints.Contains(current.previousNode))
                    toProcess.Enqueue(current.previousNode);
            }
            
            if (group.Count > 0)
            {
                connectedGroups.Add(group);
                //Debug.Log($"Found connected group with {group.Count} waypoints");
            }
        }
        
        // Assign lane IDs to each connected group
        for (int i = 0; i < connectedGroups.Count; i++)
        {
            int laneId = i;
            var group = connectedGroups[i];
            
            //Debug.Log($"Assigning Lane {laneId} to {group.Count} waypoints");
            
            foreach (WaypointNode waypoint in group)
            {
                int oldLaneId = waypoint.laneId;
                waypoint.laneId = laneId;
                //Debug.Log($"Changed {waypoint.name} from Lane {oldLaneId} to Lane {laneId}");
            }
        }
        
        //Debug.Log($"Fixed lane assignments for {connectedGroups.Count} connected groups");
    }
} 