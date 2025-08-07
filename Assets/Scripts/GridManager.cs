using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 25;
    public int gridHeight = 20;
    public float tileSize = 1f; // 1 unit tile size
    public Vector2 gridOffset = new Vector2(-0.5f, 0.5f); // Offset from origin to top-left tile center
    public Vector2 backgroundPadding = new Vector2(200f, 200f);
    
    [Header("Components")]
    public Tilemap tilemap;
    
    public static GridManager Instance;
    
    void Awake()
    {
        //Debug.Log($"GridManager Awake called on {gameObject.name}");
        
        if (Instance == null)
        {
            Instance = this;
            //Debug.Log($"GridManager Instance set to {gameObject.name}");
        }
        else
        {
            //Debug.Log($"GridManager Instance already exists ({Instance.gameObject.name}), destroying {gameObject.name}");
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        SetupTilemap();
        
        // Ensure Instance is set
        if (Instance == null)
        {
            Instance = this;
            //Debug.Log($"GridManager Instance set in Start to {gameObject.name}");
        }
    }
    
    [ContextMenu("Force Set Instance")]
    public void ForceSetInstance()
    {
        Instance = this;
        //Debug.Log($"GridManager Instance manually set to {gameObject.name}");
    }
    
    void SetupTilemap()
    {
        if (tilemap == null)
        {
            tilemap = FindFirstObjectByType<Tilemap>();
        }
        
        // Set tilemap cell size through the Grid component
        Grid grid = tilemap.GetComponent<Grid>();
        if (grid != null)
        {
            grid.cellSize = new Vector3(tileSize, tileSize, 1);
        }
    }
    
    // Convert grid position to world position
    public Vector3 GetWorldPosition(int gridX, int gridY)
    {
        return new Vector3(
            gridX * tileSize + gridOffset.x,
            gridY * tileSize + gridOffset.y,
            0
        );
    }
    
    // Convert world position to grid position
    public Vector2Int GetGridPosition(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.RoundToInt((worldPos.x - gridOffset.x) / tileSize),
            Mathf.RoundToInt((worldPos.y - gridOffset.y) / tileSize)
        );
    }
    
    // Check if grid position is valid
    public bool IsValidGridPosition(int gridX, int gridY)
    {
        return gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight;
    }
    
    // Get grid center position
    public Vector3 GetGridCenter()
    {
        return new Vector3(
            (gridWidth * tileSize) / 2f,
            (gridHeight * tileSize) / 2f,
            0
        );
    }
} 