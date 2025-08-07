using UnityEngine;

public class PathSetup : MonoBehaviour
{
    [Header("Lane Setup")]
    public Vector2Int lane1Start = new Vector2Int(0, 10);
    public Vector2Int lane1End = new Vector2Int(24, 10);
    public float lane1Speed = 1.0f;
    
    public Vector2Int lane2Start = new Vector2Int(0, 8);
    public Vector2Int lane2End = new Vector2Int(24, 8);
    public float lane2Speed = 1.0f;
    
    [Header("Merge Point")]
    public Vector2Int mergePosition = new Vector2Int(24, 9);
    public float gapDelay = 1.0f;
    
    [Header("Setup")]
    public bool createPathsOnStart = true;
    
    void Start()
    {
        if (createPathsOnStart)
        {
            SetupPaths();
        }
    }
    
    [ContextMenu("Setup Paths")]
    public void SetupPaths()
    {
        // PathSystem pathSystem = PathSystem.Instance;
        // if (pathSystem == null)
        // {
        //     Debug.LogError("PathSystem not found!");
        //     return;
        // }
        
        // // Clear existing paths
        // pathSystem.lanes.Clear();
        // pathSystem.mergePoints.Clear();
        
        // // Create Lane 1
        // pathSystem.CreateLane(0, lane1Start, lane1End, lane1Speed);
        
        // // Create Lane 2
        // pathSystem.CreateLane(1, lane2Start, lane2End, lane2Speed);
        
        // // Create merge point
        // pathSystem.CreateMergePoint(mergePosition, gapDelay);
        
        // // Add merge point to both lanes
        // pathSystem.AddMergePointToLane(0, mergePosition);
        // pathSystem.AddMergePointToLane(1, mergePosition);
        
        // Debug.Log("Path setup complete!");
    }
    
    [ContextMenu("Clear Paths")]
    public void ClearPaths()
    {
        // PathSystem pathSystem = PathSystem.Instance;
        // if (pathSystem != null)
        // {
        //     pathSystem.lanes.Clear();
        //     pathSystem.mergePoints.Clear();
        //     Debug.Log("Paths cleared!");
        // }
    }
} 