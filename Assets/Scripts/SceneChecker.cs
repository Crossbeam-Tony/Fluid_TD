using UnityEngine;
using UnityEngine.Tilemaps;

public class SceneChecker : MonoBehaviour
{
    [ContextMenu("Check Scene")]
    public void CheckScene()
    {
        ////Debug.Log("=== SCENE CHECK ===");
        
        // Check GridManager
        GridManager gridManager = FindFirstObjectByType<GridManager>();
        if (gridManager != null)
        {
            ////Debug.Log($"✓ GridManager found: {gridManager.name}");
            ////Debug.Log($"  - Tilemap: {(gridManager.tilemap != null ? gridManager.tilemap.name : "NOT ASSIGNED")}");
        }
        else
        {
            ////Debug.LogError("✗ GridManager NOT FOUND!");
        }
        
        // Check Tilemap
        Tilemap tilemap = FindFirstObjectByType<Tilemap>();
        if (tilemap != null)
        {
            ////Debug.Log($"✓ Tilemap found: {tilemap.name}");
        }
        else
        {
            ////Debug.LogError("✗ Tilemap NOT FOUND!");
        }
        
        // Check WaypointPlacer
        WaypointPlacer waypointPlacer = FindFirstObjectByType<WaypointPlacer>();
        if (waypointPlacer != null)
        {
            ////Debug.Log($"✓ WaypointPlacer found: {waypointPlacer.name}");
        }
        else
        {
            ////Debug.LogError("✗ WaypointPlacer NOT FOUND!");
        }
    }
    
    [ContextMenu("Fix GridManager")]
    public void FixGridManager()
    {
        GridManager gridManager = FindFirstObjectByType<GridManager>();
        if (gridManager == null)
        {
            ////Debug.LogError("No GridManager found! Create one manually.");
            return;
        }
        
        Tilemap tilemap = FindFirstObjectByType<Tilemap>();
        if (tilemap != null)
        {
            gridManager.tilemap = tilemap;
            ////Debug.Log($"Assigned Tilemap {tilemap.name} to GridManager");
        }
        else
        {
            ////Debug.LogError("No Tilemap found in scene!");
        }
    }
} 