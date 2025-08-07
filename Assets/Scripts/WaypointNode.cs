using UnityEngine;
using UnityEngine.Tilemaps;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class WaypointNode : MonoBehaviour
{
    [Header("Waypoint Settings")]
    public int laneId = 0;
    public Color laneColor = Color.red;
    public float connectionRadius = 2f;
    
    [Header("Tile Snapping")]
    public bool snapToGrid = true;
    public float tileSize = 1f; // 1 unit tile size
    
    [Header("Connections")]
    public WaypointNode nextNode;
    public WaypointNode previousNode;
    
    // Serialized fields to preserve connections across play mode
    [SerializeField] public string nextNodeName;
    [SerializeField] public string previousNodeName;
    
    [Header("Visual")]
    public bool showConnections = true;
    public bool showRadius = true;
    
    // Method to preserve connections when entering play mode
    [ContextMenu("Preserve Connections")]
    public void PreserveConnections()
    {
        //Debug.Log($"Preserving connections for {gameObject.name}: nextNode = {(nextNode != null ? nextNode.name : "null")}");
        
        // Save connection names
        nextNodeName = nextNode != null ? nextNode.name : "";
        previousNodeName = previousNode != null ? previousNode.name : "";
    }
    
    // Method to restore connections if they get lost
    [ContextMenu("Restore Connections")]
    public void RestoreConnections()
    {
        //Debug.Log($"Restoring connections for {gameObject.name}");
        
        // Restore nextNode connection
        if (!string.IsNullOrEmpty(nextNodeName))
        {
            GameObject nextObj = GameObject.Find(nextNodeName);
            if (nextObj != null)
            {
                nextNode = nextObj.GetComponent<WaypointNode>();
                //Debug.Log($"Restored nextNode connection: {gameObject.name} -> {nextNodeName}");
            }
        }
        
        // Restore previousNode connection
        if (!string.IsNullOrEmpty(previousNodeName))
        {
            GameObject prevObj = GameObject.Find(previousNodeName);
            if (prevObj != null)
            {
                previousNode = prevObj.GetComponent<WaypointNode>();
                //Debug.Log($"Restored previousNode connection: {previousNodeName} -> {gameObject.name}");
            }
        }
    }
    
    // Auto-restore connections on Start
    void Start()
    {
        RestoreConnections();
    }
    
    public void SnapToTileCenter()
    {
        //Debug.Log($"=== SNAP TO TILE CENTER FOR {gameObject.name} ===");
        //Debug.Log($"Current position: {transform.position}");
        
        // Use the same snapping logic as tower placement
        Vector3 snappedPosition = transform.position;
        // Snap to tile centers ONLY (not edges)
        // First round to nearest 0.5, then ensure we're at a center (odd multiples of 0.5)
        snappedPosition.x = Mathf.Round(snappedPosition.x * 2) * 0.5f;
        snappedPosition.y = Mathf.Round(snappedPosition.y * 2) * 0.5f;
        
        // Ensure we're at a tile center (odd multiples of 0.5)
        // If we're at an even multiple (edge), move to the nearest center
        if (Mathf.Abs(snappedPosition.x - Mathf.Round(snappedPosition.x)) < 0.1f)
        {
            // We're at an edge, move to nearest center
            snappedPosition.x = Mathf.Round(snappedPosition.x) + 0.5f;
        }
        if (Mathf.Abs(snappedPosition.y - Mathf.Round(snappedPosition.y)) < 0.1f)
        {
            // We're at an edge, move to nearest center
            snappedPosition.y = Mathf.Round(snappedPosition.y) + 0.5f;
        }
        
        snappedPosition.z = 0;
        
        //Debug.Log($"Snapped position: {snappedPosition}");
        
        // Check if we need to move
        float distance = Vector3.Distance(transform.position, snappedPosition);
        //Debug.Log($"Distance to snapped position: {distance}");
        
        if (distance > 0.1f)
        {
            transform.position = snappedPosition;
            //Debug.Log($"Position updated to {transform.position}");
        }
        else
        {
            //Debug.Log("Position already at tile center, no change needed");
        }
    }
    
#if UNITY_EDITOR
    void OnValidate()
    {
        // Only log in editor, not during play mode to avoid interference with pathfinding
        if (!Application.isPlaying)
        {
            //Debug.Log($"OnValidate called for {gameObject.name}, snapToGrid: {snapToGrid}");
        }
        // Removed automatic snapping - use SnapToTileCenter script instead
    }
    
    void OnEnable()
    {
        //Debug.Log($"OnEnable called for {gameObject.name}");
        // Removed automatic snapping - use SnapToTileCenter script instead
    }
    
    [ContextMenu("Snap to Tile Center")]
    public void SnapToTileCenterContext()
    {
        //Debug.Log($"Manual snap requested for {gameObject.name}");
        SnapToTileCenter();
    }
    
    [ContextMenu("Snap All Waypoints")]
    public void SnapAllWaypointsInstance()
    {
        //Debug.Log("=== SNAPPING ALL WAYPOINTS ===");
        
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        //Debug.Log($"Found {allWaypoints.Length} waypoints to snap");
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            //Debug.Log($"Snapping {waypoint.name} from {waypoint.transform.position}");
            waypoint.SnapToTileCenter();
        }
        
        //Debug.Log($"Snapped {allWaypoints.Length} waypoints");
    }
    
    [ContextMenu("Toggle Grid Snapping")]
    public void ToggleGridSnapping()
    {
        snapToGrid = !snapToGrid;
        //Debug.Log($"Grid snapping {(snapToGrid ? "enabled" : "disabled")} for {gameObject.name}");
        
        if (snapToGrid)
        {
            SnapToTileCenter();
        }
    }
    
    [ContextMenu("Debug Position")]
    public void DebugPosition()
    {
        //Debug.Log($"=== DEBUG POSITION FOR {gameObject.name} ===");
        //Debug.Log($"Current position: {transform.position}");
        //Debug.Log($"Tile size: {tileSize}");
        //Debug.Log($"Snap to grid: {snapToGrid}");
        
        Grid grid = FindFirstObjectByType<Grid>();
        if (grid != null)
        {
            //Debug.Log($"Grid found: {grid.name}");
            Vector3Int cellPos = grid.WorldToCell(transform.position);
            Vector3 cellCenter = grid.GetCellCenterWorld(cellPos);
            //Debug.Log($"Cell position: {cellPos}, Cell center: {cellCenter}");
        }
        else
        {
            ////Debug.LogError("No Grid found!");
        }
    }
#endif
    
    void OnDrawGizmos()
    {
        if (!showConnections) return;
        
        // Only show gizmos in editor, not in play mode
        if (Application.isPlaying) return;
        
        // Draw the waypoint node
        Gizmos.color = laneColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // Draw connection to next node
        if (nextNode != null)
        {
            Gizmos.color = laneColor;
            Gizmos.DrawLine(transform.position, nextNode.transform.position);
            
            // Draw arrow in the middle
            Vector3 midPoint = (transform.position + nextNode.transform.position) / 2f;
            Vector3 direction = (nextNode.transform.position - transform.position).normalized;
            Vector3 arrowTip = midPoint + direction * 0.5f;
            Vector3 arrowLeft = midPoint + Quaternion.Euler(0, 0, 135) * direction * 0.3f;
            Vector3 arrowRight = midPoint + Quaternion.Euler(0, 0, -135) * direction * 0.3f;
            
            Gizmos.DrawLine(arrowTip, arrowLeft);
            Gizmos.DrawLine(arrowTip, arrowRight);
        }
        
        // Draw connection radius (REMOVED - no longer showing radius)
        // if (showRadius)
        // {
        //     Gizmos.color = new Color(laneColor.r, laneColor.g, laneColor.b, 0.2f);
        //     Gizmos.DrawWireSphere(transform.position, connectionRadius);
        // }
        
        // Draw grid snapping indicator
        if (snapToGrid)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(transform.position, Vector3.one * (tileSize * 0.8f));
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw additional info when selected
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.7f);
        
        // Show grid position when selected
        if (snapToGrid)
        {
            Vector2Int gridPos = new Vector2Int(
                Mathf.RoundToInt(transform.position.x / tileSize),
                Mathf.RoundToInt(transform.position.y / tileSize)
            );
            
            Handles.Label(transform.position + Vector3.up * 1.5f, $"Grid: ({gridPos.x}, {gridPos.y})");
        }
    }
    
    [ContextMenu("Connect to Nearest Waypoint")]
    public void ConnectToNearestWaypoint()
    {
        WaypointNode[] allNodes = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        WaypointNode nearest = null;
        float nearestDistance = float.MaxValue;
        
        foreach (WaypointNode node in allNodes)
        {
            if (node == this) continue;
            if (node.laneId != this.laneId) continue; // Only connect same lane
            
            float distance = Vector3.Distance(transform.position, node.transform.position);
            if (distance < nearestDistance && distance <= connectionRadius)
            {
                nearestDistance = distance;
                nearest = node;
            }
        }
        
        if (nearest != null)
        {
            nextNode = nearest;
            nearest.previousNode = this;
            //Debug.Log($"Connected {gameObject.name} to {nearest.gameObject.name}");
        }
        else
        {
            //Debug.Log($"No nearby waypoints found for {gameObject.name} within {connectionRadius} units");
        }
    }
    
    [ContextMenu("Auto-Connect All Waypoints")]
    public void AutoConnectAllWaypointsInstance()
    {
        AutoConnectAllWaypoints();
    }
    
    [ContextMenu("Clear All Connections")]
    public void ClearAllConnectionsInstance()
    {
        ClearAllConnections();
    }
    
    [ContextMenu("Validate Placement")]
    public void ValidatePlacement()
    {
        if (IsValidPlacement())
        {
            //Debug.Log($"{gameObject.name} is placed on a valid tile");
        }
        else
        {
            ////Debug.LogWarning($"{gameObject.name} is placed on an invalid tile! Should be on path or outside screen.");
        }
    }
    
    public bool IsValidPlacement()
    {
        // Find Grid and Tilemap
        Grid grid = FindFirstObjectByType<Grid>();
        Tilemap tilemap = FindFirstObjectByType<Tilemap>();
        
        if (grid == null || tilemap == null)
        {
            ////Debug.LogWarning("No Grid or Tilemap found for placement validation");
            return true; // Allow placement if we can't validate
        }
        
        // Get tile at waypoint position using Grid system
        Vector3Int cellPosition = grid.WorldToCell(transform.position);
        TileBase tile = tilemap.GetTile(cellPosition);
        
        //Debug.Log($"{gameObject.name} at cell {cellPosition}, tile: {(tile != null ? tile.name : "null")}");
        
        if (tile == null)
        {
            // No tile found - might be outside screen (valid for start/end points)
            //Debug.Log($"{gameObject.name} is outside tilemap (valid for start/end points)");
            return true;
        }
        
        string tileName = tile.name.ToLower();
        
        // Check if tile is path (valid) or buildable (invalid)
        if (tileName.Contains("path") || tileName.Contains("solidgridsquare"))
        {
            //Debug.Log($"{gameObject.name} is on path tile: {tile.name}");
            return true;
        }
        else if (tileName.Contains("gridsquare") || tileName.Contains("buildable"))
        {
            ////Debug.LogWarning($"{gameObject.name} is on buildable tile: {tile.name} (INVALID!)");
            return false;
        }
        else
        {
            // Unknown tile type - allow placement
            //Debug.Log($"{gameObject.name} is on unknown tile: {tile.name} (allowing placement)");
            return true;
        }
    }
    
    public static void AutoConnectAllWaypoints()
    {
        //Debug.Log("=== AUTO-CONNECT ALL WAYPOINTS ===");
        
        WaypointNode[] allNodes = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        //Debug.Log($"Found {allNodes.Length} waypoint nodes");
        
        // Group by lane
        var lanes = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<WaypointNode>>();
        
        foreach (WaypointNode node in allNodes)
        {
            if (!lanes.ContainsKey(node.laneId))
                lanes[node.laneId] = new System.Collections.Generic.List<WaypointNode>();
            lanes[node.laneId].Add(node);
            //Debug.Log($"Added {node.name} to lane {node.laneId}");
        }
        
        //Debug.Log($"Grouped into {lanes.Count} lanes");
        
        // Connect each lane SEPARATELY
        foreach (var laneEntry in lanes)
        {
            int laneId = laneEntry.Key;
            var lane = laneEntry.Value;
            
            //Debug.Log($"=== PROCESSING LANE {laneId} with {lane.Count} nodes ===");
            
            // Sort by the number in parentheses (numerical order, not alphabetical)
            // This gives us: WaypointPrefab_Lane0, WaypointPrefab_Lane0 (1), WaypointPrefab_Lane0 (2), ..., WaypointPrefab_Lane0 (10), etc.
            lane.Sort((a, b) => {
                // Extract numbers from names like "WaypointPrefab_Lane0 (5)" -> 5
                int aNum = ExtractNumberFromName(a.name);
                int bNum = ExtractNumberFromName(b.name);
                return aNum.CompareTo(bNum);
            });
            
            //Debug.Log($"Sorted lane {laneId} order: {string.Join(" -> ", lane.ConvertAll(n => n.name))}");
            
            // Clear existing connections for THIS LANE ONLY
            foreach (var node in lane)
            {
                node.nextNode = null;
                node.previousNode = null;
            }
            
            // Connect linearly from first to last in THIS LANE ONLY
            // IMPORTANT: The last waypoint in the list gets NO nextNode assignment
            for (int i = 0; i < lane.Count - 1; i++)
            {
                WaypointNode currentWaypoint = lane[i];
                WaypointNode nextWaypoint = lane[i + 1];
                
                // Assign nextNode to current waypoint (except the last one)
                currentWaypoint.nextNode = nextWaypoint;
                nextWaypoint.previousNode = currentWaypoint;
                
                // Save the connections so they persist across play mode
                currentWaypoint.PreserveConnections();
                nextWaypoint.PreserveConnections();
                
                //Debug.Log($"✓ ASSIGNED: {currentWaypoint.name}.nextNode = {nextWaypoint.name} (Lane {laneId})");
            }
            
            // CRITICAL: The last waypoint in the list gets NO nextNode assignment
            if (lane.Count > 0)
            {
                WaypointNode lastNode = lane[lane.Count - 1];
                lastNode.nextNode = null; // Explicitly set to null - NO forward connection
                //Debug.Log($"🚫 LAST WAYPOINT: {lastNode.name} gets NO nextNode assignment (end of Lane {laneId})");
                
                // Verify the last node has no forward connection
                if (lastNode.nextNode == null)
                {
                    //Debug.Log($"✓ VERIFIED: {lastNode.name} has no forward connection");
                }
                else
                {
                    ////Debug.LogError($"✗ ERROR: {lastNode.name} still has forward connection!");
                }
            }
        }
        
        //Debug.Log($"Auto-connected waypoints across {lanes.Count} lanes");
    }
    
    public static void ClearAllConnections()
    {
        WaypointNode[] allNodes = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        foreach (WaypointNode node in allNodes)
        {
            node.nextNode = null;
            node.previousNode = null;
        }
        //Debug.Log("Cleared all waypoint connections");
    }

    private static int ExtractNumberFromName(string name)
    {
        // This regex extracts the number from a string like "WaypointPrefab_Lane0_5" -> 5
        System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"_(\d+)$");
        System.Text.RegularExpressions.Match match = regex.Match(name);
        if (match.Success)
        {
            return int.Parse(match.Groups[1].Value);
        }
        
        // If no underscore number found, check if it's the base waypoint (like "WaypointPrefab_Lane0")
        // The base waypoint should be treated as number 0
        if (name.Contains("WaypointPrefab_Lane"))
        {
            return 0;
        }
        
        return 0; // Default to 0 if no number found
    }
} 