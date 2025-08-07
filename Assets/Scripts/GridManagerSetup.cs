using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;

public class GridManagerSetup : MonoBehaviour
{
    [ContextMenu("Setup GridManager")]
    public void SetupGridManager()
    {
        // Check if GridManager already exists
        GridManager existingManager = FindFirstObjectByType<GridManager>();
        if (existingManager != null)
        {
            //Debug.Log("GridManager already exists in scene!");
            Selection.activeGameObject = existingManager.gameObject;
            return;
        }
        
        // Create GridManager GameObject
        GameObject gridManagerObj = new GameObject("GridManager");
        GridManager gridManager = gridManagerObj.AddComponent<GridManager>();
        
        // Try to find Tilemap
        Tilemap tilemap = FindFirstObjectByType<Tilemap>();
        if (tilemap != null)
        {
            gridManager.tilemap = tilemap;
            //Debug.Log($"Found Tilemap: {tilemap.name}");
        }
        else
        {
            //Debug.LogWarning("No Tilemap found in scene! You'll need to assign one manually.");
        }
        
        //Debug.Log("GridManager created successfully!");
        Selection.activeGameObject = gridManagerObj;
    }
    
    [ContextMenu("Check Scene Setup")]
    public void CheckSceneSetup()
    {
        //Debug.Log("=== SCENE SETUP CHECK ===");
        
        // Check GridManager
        GridManager gridManager = FindFirstObjectByType<GridManager>();
        if (gridManager != null)
        {
            //Debug.Log($"✓ GridManager found: {gridManager.name}");
            //Debug.Log($"  - Grid Size: {gridManager.gridWidth}x{gridManager.gridHeight}");
            //Debug.Log($"  - Tile Size: {gridManager.tileSize}");
            //Debug.Log($"  - Tilemap: {(gridManager.tilemap != null ? gridManager.tilemap.name : "NOT ASSIGNED")}");
        }
        else
        {
            //Debug.LogError("✗ GridManager NOT FOUND in scene!");
        }
        
        // Check Tilemap
        Tilemap tilemap = FindFirstObjectByType<Tilemap>();
        if (tilemap != null)
        {
            //Debug.Log($"✓ Tilemap found: {tilemap.name}");
            //Debug.Log($"  - Grid: {tilemap.GetComponent<Grid>()?.name ?? "NO GRID"}");
        }
        else
        {
            //Debug.LogError("✗ Tilemap NOT FOUND in scene!");
        }
        
        // Check WaypointPlacer
        WaypointPlacer waypointPlacer = FindFirstObjectByType<WaypointPlacer>();
        if (waypointPlacer != null)
        {
            //Debug.Log($"✓ WaypointPlacer found: {waypointPlacer.name}");
            //Debug.Log($"  - Is Placing: {waypointPlacer.isPlacing}");
            //Debug.Log($"  - Current Lane: {waypointPlacer.currentLaneId}");
        }
        else
        {
            //Debug.LogError("✗ WaypointPlacer NOT FOUND in scene!");
        }
        
        // Check PathSystem
        // PathSystem pathSystem = FindFirstObjectByType<PathSystem>();
        // if (pathSystem != null)
        // {
        //     //Debug.Log($"✓ PathSystem found: {pathSystem.name}");
        // }
        // else
        // {
        //     //Debug.LogError("✗ PathSystem NOT FOUND in scene!");
        // }
    }
} 