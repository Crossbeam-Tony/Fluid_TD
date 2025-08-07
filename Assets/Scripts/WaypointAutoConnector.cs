using UnityEngine;

public class WaypointAutoConnector : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool autoConnectOnStart = true;
    public bool preserveConnections = true;
    
    void Start()
    {
        if (autoConnectOnStart)
        {
            //Debug.Log("=== AUTO-CONNECTING WAYPOINTS ON START ===");
            ConnectAllWaypoints();
        }
    }
    
    [ContextMenu("Connect All Waypoints")]
    public void ConnectAllWaypoints()
    {
        // Find all waypoints
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        //Debug.Log($"Found {allWaypoints.Length} waypoints to connect");
        
        if (allWaypoints.Length > 0)
        {
            // Use the first waypoint's auto-connect method
            allWaypoints[0].AutoConnectAllWaypointsInstance();
            
            if (preserveConnections)
            {
                // Preserve all connections
                foreach (WaypointNode waypoint in allWaypoints)
                {
                    waypoint.PreserveConnections();
                }
                //Debug.Log("Preserved all waypoint connections");
            }
            
            // Debug the connections
            DebugConnections();
        }
        else
        {
            //Debug.LogWarning("No waypoints found to connect!");
        }
    }
    
    void DebugConnections()
    {
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        //Debug.Log("=== WAYPOINT CONNECTIONS ===");
        foreach (WaypointNode waypoint in allWaypoints)
        {
            string nextName = waypoint.nextNode != null ? waypoint.nextNode.name : "null";
            string prevName = waypoint.previousNode != null ? waypoint.previousNode.name : "null";
            //Debug.Log($"{waypoint.name}: prev={prevName}, next={nextName}");
        }
    }
    
    [ContextMenu("Clear All Connections")]
    public void ClearAllConnections()
    {
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        foreach (WaypointNode waypoint in allWaypoints)
        {
            waypoint.ClearAllConnectionsInstance();
        }
        //Debug.Log("Cleared all waypoint connections");
    }
    
    [ContextMenu("Force Reconnect")]
    public void ForceReconnect()
    {
        ClearAllConnections();
        ConnectAllWaypoints();
    }
} 