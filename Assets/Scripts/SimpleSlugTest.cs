using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SimpleSlugTest : MonoBehaviour
{
    void Start()
    {
        SpawnNewSlugSystem();
    }
    
    void SpawnNewSlugSystem()
    {
        // Clean up existing slugs first
        CleanupExistingSlugs();
        
        // Load Crimson Drip specifically
        SlugType slugType = null;
        
        #if UNITY_EDITOR
        string[] guids = AssetDatabase.FindAssets("CrimsonDrip t:SlugType", new[] {"Assets/SlugTypes"});
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            slugType = AssetDatabase.LoadAssetAtPath<SlugType>(path);
        }
        #endif
        
        if (slugType == null)
        {
            //Debug.LogError("SimpleSlugTest: Crimson Drip SlugType not found!");
            return;
        }
        
        // Create slug
        GameObject slugObj = new GameObject($"Slug_{slugType.slugName}");
        SlugController slugController = slugObj.AddComponent<SlugController>();
        slugController.slugType = slugType;
        slugController.laneId = 0;

        slugController.showDebugInfo = true;
        
        //Debug.Log($"SimpleSlugTest: Created {slugType.slugName} slug with {slugType.segmentCount} segments, spacing: {slugType.segmentSpacing}, speed: {slugType.GetEffectiveSpeed()}px/s");
    }
    
    void CleanupExistingSlugs()
    {
        // Find and destroy existing slug objects
        SlugController[] existingSlugs = FindObjectsByType<SlugController>(FindObjectsSortMode.None);
        foreach (SlugController slug in existingSlugs)
        {
            if (slug != null)
            {
                DestroyImmediate(slug.gameObject);
            }
        }
        
        // Also clean up any other slug types
        SnakeSlugManager[] existingSnakeSlugs = FindObjectsByType<SnakeSlugManager>(FindObjectsSortMode.None);
        foreach (SnakeSlugManager snakeSlug in existingSnakeSlugs)
        {
            if (snakeSlug != null)
            {
                DestroyImmediate(snakeSlug.gameObject);
            }
        }
        
        //Debug.Log("SimpleSlugTest: Cleaned up existing slugs");
    }
    
    [ContextMenu("Respawn Slug with Updated Values")]
    public void RespawnSlugWithUpdatedValues()
    {
        SpawnNewSlugSystem();
    }
    
    void CreateTestSlug()
    {
        // Find waypoint 0
        WaypointNode startWaypoint = FindStartWaypoint();
        if (startWaypoint == null)
        {
            //Debug.LogError("Could not find starting waypoint!");
            return;
        }
        
        //Debug.Log($"Found start waypoint: {startWaypoint.name} at {startWaypoint.transform.position}");
        
        // Create a simple slug GameObject
        GameObject slug = new GameObject("TestSlug");
        
        // Position at waypoint with proper tile centering
        Vector3 pos = startWaypoint.transform.position;
        pos.x = Mathf.Round(pos.x - 0.5f) + 0.5f;
        pos.y = Mathf.Round(pos.y - 0.5f) + 0.5f;
        pos.z = 0; // Make sure it's in front
        slug.transform.position = pos;
        
        // Add visual component
        SpriteRenderer renderer = slug.AddComponent<SpriteRenderer>();
        renderer.color = Color.green;
        renderer.sortingOrder = 10; // Make sure it's on top
        
        // Create a rectangular sprite (tall and narrow like a snake segment)
        int width = 16;  // Narrow
        int height = 32; // Tall
        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Create sprite with CENTER pivot (like the guide says)
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 32);
        renderer.sprite = sprite;
        
        // Make it a decent size
        slug.transform.localScale = new Vector3(1f, 1f, 1f);
        
        // Set initial rotation to face right
        slug.transform.rotation = Quaternion.Euler(0, 0, 0);
        
        //Debug.Log($"Created rectangular slug at {slug.transform.position} with scale {slug.transform.localScale}");
        
        // Add movement component
        SimpleSlugMover mover = slug.AddComponent<SimpleSlugMover>();
        mover.currentWaypoint = startWaypoint;
        mover.targetWaypoint = startWaypoint.nextNode;
        
        // Log more details
        //Debug.Log($"Slug renderer color: {renderer.color}, sorting order: {renderer.sortingOrder}");
        //Debug.Log($"Slug sprite pivot: {sprite.pivot}, bounds: {sprite.bounds}");
    }
    
    WaypointNode FindStartWaypoint()
    {
        WaypointNode[] waypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        // Look for waypoint 0
        foreach (WaypointNode waypoint in waypoints)
        {
            if (waypoint.name.Contains("Lane0_0"))
            {
                return waypoint;
            }
        }
        
        // Fallback - find any waypoint with no previous node
        foreach (WaypointNode waypoint in waypoints)
        {
            if (waypoint.previousNode == null)
            {
                return waypoint;
            }
        }
        
        return null;
    }
}

public class SimpleSlugMover : MonoBehaviour
{
    public WaypointNode currentWaypoint;
    public WaypointNode targetWaypoint;
    public float tilesPerSecond = 0.5f; // Variable speed - how many tiles per second
    
    private bool isMoving = false;
    private bool isPivoting = false;
    
    void Start()
    {
        // Calculate movement interval based on speed
        float moveInterval = 1f / tilesPerSecond; // Time to move one tile
        InvokeRepeating(nameof(ProcessMovement), 1f, moveInterval);
        
        //Debug.Log($"Slug speed: {tilesPerSecond} tiles/sec, move interval: {moveInterval} seconds");
    }
    
    void ProcessMovement()
    {
        if (isMoving || isPivoting) return; // Don't start new movement if already moving
        
        if (targetWaypoint == null)
        {
            //Debug.Log("Slug reached end of path");
            return;
        }
        
        // Check if this is a turn (direction change)
        Vector2 currentDir = GetDirectionToWaypoint(currentWaypoint, targetWaypoint);
        Vector2 nextDir = Vector2.zero;
        
        if (targetWaypoint.nextNode != null)
        {
            nextDir = GetDirectionToWaypoint(targetWaypoint, targetWaypoint.nextNode);
        }
        
        bool isTurn = (nextDir != Vector2.zero && currentDir != nextDir);
        
        if (isTurn)
        {
            //Debug.Log($"Turn detected at {targetWaypoint.name}: {currentDir} -> {nextDir}");
            StartCoroutine(ExecutePivotTurn(currentDir, nextDir));
        }
        else
        {
            //Debug.Log($"Straight move from {currentWaypoint.name} to {targetWaypoint.name}");
            StartCoroutine(ExecuteStraightMove());
        }
    }
    
    Vector2 GetDirectionToWaypoint(WaypointNode from, WaypointNode to)
    {
        Vector2 dir = (to.transform.position - from.transform.position).normalized;
        
        // Force to cardinal directions
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return new Vector2(Mathf.Sign(dir.x), 0);
        else
            return new Vector2(0, Mathf.Sign(dir.y));
    }
    
    System.Collections.IEnumerator ExecuteStraightMove()
    {
        isMoving = true;
        
        Vector3 startPos = transform.position;
        Vector3 endPos = targetWaypoint.transform.position;
        endPos.x = Mathf.Round(endPos.x - 0.5f) + 0.5f;
        endPos.y = Mathf.Round(endPos.y - 0.5f) + 0.5f;
        endPos.z = 0;
        
        float moveTime = 1f / tilesPerSecond; // Time to move one tile
        float elapsed = 0f;
        
        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveTime;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        
        transform.position = endPos;
        
        // Update waypoints
        currentWaypoint = targetWaypoint;
        targetWaypoint = currentWaypoint.nextNode;
        
        //Debug.Log($"Completed straight move to {transform.position}");
        isMoving = false;
    }
    
    System.Collections.IEnumerator ExecutePivotTurn(Vector2 fromDir, Vector2 toDir)
    {
        isPivoting = true;
        
        // Move to the turn waypoint first
        Vector3 turnPos = targetWaypoint.transform.position;
        turnPos.x = Mathf.Round(turnPos.x - 0.5f) + 0.5f;
        turnPos.y = Mathf.Round(turnPos.y - 0.5f) + 0.5f;
        turnPos.z = 0;
        
        Vector3 startPos = transform.position;
        float moveTime = 1f / tilesPerSecond; // Same time as tile movement
        float elapsed = 0f;
        
        // Move to turn position
        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveTime;
            transform.position = Vector3.Lerp(startPos, turnPos, t);
            yield return null;
        }
        
        transform.position = turnPos;
        
        // Now execute edge pivot turn
        //Debug.Log($"Starting edge pivot turn: {fromDir} -> {toDir}, duration: {moveTime}s");
        
        // Calculate angles
        float startAngle = Mathf.Atan2(fromDir.y, fromDir.x) * Mathf.Rad2Deg;
        float endAngle = Mathf.Atan2(toDir.y, toDir.x) * Mathf.Rad2Deg;
        
        // Handle angle wrapping for shortest rotation
        if (Mathf.Abs(endAngle - startAngle) > 180f)
        {
            if (endAngle > startAngle)
                startAngle += 360f;
            else
                endAngle += 360f;
        }
        
        // Determine which edge to pivot around based on turn direction
        bool isClockwise = (endAngle - startAngle) < 0;
        if (Mathf.Abs(endAngle - startAngle) > 180f) isClockwise = !isClockwise;
        
        // Calculate pivot point at the edge of the current tile
        Vector3 pivotPoint = GetPivotPoint(turnPos, fromDir, toDir, isClockwise);
        
        //Debug.Log($"Pivot point: {pivotPoint}, clockwise: {isClockwise}");
        
        // Store initial position relative to pivot
        Vector3 initialOffset = transform.position - pivotPoint;
        Quaternion initialRotation = transform.rotation;
        
        elapsed = 0f;
        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveTime;
            
            // Interpolate rotation
            float currentAngle = Mathf.Lerp(startAngle, endAngle, t);
            Quaternion currentRotation = Quaternion.Euler(0, 0, currentAngle);
            
            // Calculate new position by rotating around pivot point
            Vector3 rotatedOffset = Quaternion.Lerp(initialRotation, currentRotation, t) * initialOffset;
            Vector3 newPosition = pivotPoint + rotatedOffset;
            
            transform.position = newPosition;
            transform.rotation = currentRotation;
            
            yield return null;
        }
        
        // Ensure final position and rotation
        transform.rotation = Quaternion.Euler(0, 0, endAngle);
        
        // Update waypoints
        currentWaypoint = targetWaypoint;
        targetWaypoint = currentWaypoint.nextNode;
        
        //Debug.Log($"Completed edge pivot turn at {transform.position}");
        isPivoting = false;
    }
    
    Vector3 GetPivotPoint(Vector3 tileCenter, Vector2 fromDir, Vector2 toDir, bool isClockwise)
    {
        // For edge pivoting, the pivot point is at the corner of the tile
        // Choose corner based on turn direction and current facing
        
        Vector3 pivotOffset = Vector3.zero;
        
        // Determine which tile corner to use as pivot
        if (fromDir == Vector2.right && toDir == Vector2.up) // Right to Up (counter-clockwise)
            pivotOffset = new Vector3(-0.5f, -0.5f, 0); // Bottom-left corner
        else if (fromDir == Vector2.right && toDir == -Vector2.up) // Right to Down (clockwise)
            pivotOffset = new Vector3(-0.5f, 0.5f, 0); // Top-left corner
        else if (fromDir == Vector2.up && toDir == -Vector2.right) // Up to Left (counter-clockwise)
            pivotOffset = new Vector3(0.5f, -0.5f, 0); // Bottom-right corner
        else if (fromDir == Vector2.up && toDir == Vector2.right) // Up to Right (clockwise)
            pivotOffset = new Vector3(-0.5f, -0.5f, 0); // Bottom-left corner
        else if (fromDir == -Vector2.right && toDir == -Vector2.up) // Left to Down (counter-clockwise)
            pivotOffset = new Vector3(0.5f, 0.5f, 0); // Top-right corner
        else if (fromDir == -Vector2.right && toDir == Vector2.up) // Left to Up (clockwise)
            pivotOffset = new Vector3(0.5f, -0.5f, 0); // Bottom-right corner
        else if (fromDir == -Vector2.up && toDir == Vector2.right) // Down to Right (counter-clockwise)
            pivotOffset = new Vector3(-0.5f, 0.5f, 0); // Top-left corner
        else if (fromDir == -Vector2.up && toDir == -Vector2.right) // Down to Left (clockwise)
            pivotOffset = new Vector3(0.5f, 0.5f, 0); // Top-right corner
        
        return tileCenter + pivotOffset;
    }
}