using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class WaypointPlacer : MonoBehaviour
{
    [Header("Placement Settings")]
    public bool isPlacing = false;
    public int currentLaneId = 0;
    public float waypointSize = 0.8f;
    
    [Header("Visual")]
    public Color[] laneColors = { Color.red, Color.blue, Color.green, Color.yellow };
    public GameObject waypointPrefab;
    
    [Header("Tilemap Settings")]
    public Tilemap tilemap;
    
    [Header("Tile Placement Restrictions")]
    public string[] allowedTileTypes = { "SolidGridSquare", "Path" }; // Waypoints on path tiles
    public string[] blockedTileTypes = { "GridSquare", "Buildable", "TowerTile" }; // Not on buildable tiles
    
    private Camera mainCamera;
    private List<GameObject> placedWaypoints = new List<GameObject>();
    
    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        if (tilemap == null)
        {
            tilemap = FindFirstObjectByType<Tilemap>();
        }
    }
    
    void Update()
    {
        if (!isPlacing) return;
        
        // Handle lane switching
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        {
            currentLaneId = 0;
            //Debug.Log($"Switched to Lane {currentLaneId}");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            currentLaneId = 1;
            //Debug.Log($"Switched to Lane {currentLaneId}");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) 
        {
            currentLaneId = 2;
            //Debug.Log($"Switched to Lane {currentLaneId}");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4)) 
        {
            currentLaneId = 3;
            //Debug.Log($"Switched to Lane {currentLaneId}");
        }
        
        // Handle placement mode toggle
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePlacement();
        }
        
        // Handle waypoint placement (same as tower placement)
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            //Debug.Log("Left click detected - attempting to place waypoint");
            PlaceWaypoint();
        }
    }
    
    void PlaceWaypoint()
    {
        Vector3 mouseWorldPos = GetMouseWorldPosition();
        Vector3 snappedPosition = SnapToGrid(mouseWorldPos);
        
        //Debug.Log($"Mouse world position: {mouseWorldPos}");
        //Debug.Log($"Snapped position: {snappedPosition}");
        
        // Check if tile is valid for waypoint placement
        if (IsTileValidForWaypoint(snappedPosition))
        {
            CreateWaypointAtPosition(snappedPosition);
            //Debug.Log($"Successfully placed waypoint for Lane {currentLaneId} at {snappedPosition}");
        }
        else
        {
            //Debug.LogWarning($"Cannot place waypoint at {snappedPosition} - invalid tile type");
        }
    }
    
    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(mousePos);
    }
    
    Vector3 SnapToGrid(Vector3 worldPosition)
    {
        Vector3 snappedPosition = worldPosition;
        // Snap to tile centers (0.5 unit grid for tiles positioned at half-units)
        snappedPosition.x = Mathf.Round(snappedPosition.x * 2) * 0.5f;
        snappedPosition.y = Mathf.Round(snappedPosition.y * 2) * 0.5f;
        snappedPosition.z = 0;
        return snappedPosition;
    }
    
    bool IsTileValidForWaypoint(Vector3 tilePosition)
    {
        if (tilemap == null)
        {
            //Debug.LogWarning("No Tilemap found for waypoint validation");
            return true; // Allow placement if we can't validate
        }
        
        Vector3Int cellPosition = tilemap.WorldToCell(tilePosition);
        TileBase tile = tilemap.GetTile(cellPosition);
        
        if (tile == null)
        {
            // No tile found - might be outside screen (valid for start/end points)
            //Debug.Log($"No tile at {tilePosition} - allowing placement (valid for start/end points)");
            return true;
        }
        
        string tileName = tile.name.ToLower();
        //Debug.Log($"Checking tile at {tilePosition}: {tile.name}");
        
        // Check if tile is explicitly blocked
        foreach (string blockedType in blockedTileTypes)
        {
            string blockedTypeLower = blockedType.ToLower();
            if (tileName.Contains(blockedTypeLower))
            {
                //Debug.Log($"Tile {tile.name} at {tilePosition} is blocked (contains '{blockedType}')");
                return false;
            }
        }
        
        // Check if tile is explicitly allowed
        foreach (string allowedType in allowedTileTypes)
        {
            string allowedTypeLower = allowedType.ToLower();
            if (tileName.Contains(allowedTypeLower))
            {
                //Debug.Log($"Tile {tile.name} at {tilePosition} is allowed (contains '{allowedType}')");
                return true;
            }
        }
        
        // Default behavior: allow placement if no restrictions are set
        //Debug.Log($"Tile {tile.name} at {tilePosition} - no specific rules, defaulting to allowed");
        return true;
    }
    
    void CreateWaypointAtPosition(Vector3 position)
    {
        GameObject waypoint;
        if (waypointPrefab != null)
        {
            waypoint = Instantiate(waypointPrefab, position, Quaternion.identity, transform);
            //Debug.Log("Using waypoint prefab");
        }
        else
        {
            waypoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            waypoint.transform.position = position;
            waypoint.transform.localScale = Vector3.one * waypointSize;
            waypoint.transform.SetParent(transform);
            //Debug.Log("Created primitive sphere waypoint");
        }
        
        // Add WaypointNode component
        WaypointNode waypointNode = waypoint.GetComponent<WaypointNode>();
        if (waypointNode == null)
        {
            waypointNode = waypoint.AddComponent<WaypointNode>();
        }
        
        // Set waypoint properties
        waypointNode.laneId = currentLaneId;
        waypointNode.laneColor = laneColors[currentLaneId % laneColors.Length];
        waypointNode.snapToGrid = false; // Already snapped, don't snap again
        
        // Set color
        Renderer renderer = waypoint.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = waypointNode.laneColor;
            //Debug.Log($"Set waypoint color to {waypointNode.laneColor}");
        }
        
        waypoint.name = $"Lane{currentLaneId}_Waypoint{placedWaypoints.Count}";
        placedWaypoints.Add(waypoint);
        
        //Debug.Log($"Waypoint created: {waypoint.name} at {position}");
    }
    
    [ContextMenu("Toggle Placement Mode")]
    public void TogglePlacement()
    {
        isPlacing = !isPlacing;
        //Debug.Log($"Waypoint placement mode: {(isPlacing ? "ON" : "OFF")}");
        //Debug.Log($"Current lane: {currentLaneId}");
        //Debug.Log("Controls: Left Click = Place, 1-4 = Switch Lanes, Space = Toggle Mode");
    }
    
    [ContextMenu("Auto-Connect All Waypoints")]
    public void AutoConnectAllWaypoints()
    {
        WaypointNode.AutoConnectAllWaypoints();
    }
    
    [ContextMenu("Clear All Waypoints")]
    public void ClearAllWaypoints()
    {
        foreach (GameObject waypoint in placedWaypoints)
        {
            DestroyImmediate(waypoint);
        }
        placedWaypoints.Clear();
        
        //Debug.Log("Cleared all waypoints");
    }
} 