using UnityEngine;
using System.Collections;

public class TestSegment : MonoBehaviour
{
    private float speed = 1f; // tiles per second
    private Vector2 segmentSize;
    private Vector2 currentDirection = Vector2.right;
    private bool isRotating = false;
    
    [Header("Segment Health")]
    public float health = 100f;
    public float maxHealth = 100f;
    
    // Pivot points - bottom and top center of segment
    private GameObject bottomPivotIndicator;
    private GameObject topPivotIndicator;
    
    void Start()
    {
        UpdateSegmentSize();
        CreateSegment();
        CreatePivotIndicators();
        CreateTileIntersectionIndicators();
        StartCoroutine(FollowPath());
    }
    
    void UpdateSegmentSize()
    {
        // Width ranges from 0.1 to 0.4 based on health percentage
        float healthPercent = health / maxHealth;
        float width = Mathf.Lerp(0.1f, 0.4f, healthPercent);
        segmentSize = new Vector2(width, 1.0f); // Height stays 1.0
    }
    
    void CreateSegment()
    {
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        
        // Create high resolution texture (64 PPU for smoother width scaling)
        int ppu = 64;
        int pixelWidth = Mathf.Max(1, Mathf.RoundToInt(segmentSize.x * ppu));
        int pixelHeight = Mathf.RoundToInt(segmentSize.y * ppu);
        
        Texture2D texture = new Texture2D(pixelWidth, pixelHeight);
        Color[] colors = new Color[pixelWidth * pixelHeight];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.red;
        }
        texture.SetPixels(colors);
        texture.Apply();
        
        // Create sprite with center pivot
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, pixelWidth, pixelHeight), new Vector2(0.5f, 0.5f), ppu);
        renderer.sprite = sprite;
        renderer.sortingOrder = 20;
        
        transform.localScale = Vector3.one;
        
        // Start at waypoint 0
        WaypointNode startWaypoint = GameObject.Find("WaypointPrefab_Lane0_0")?.GetComponent<WaypointNode>();
        if (startWaypoint != null)
        {
            transform.position = startWaypoint.transform.position;
        }
    }
    
    void CreatePivotIndicators()
    {
        // Bottom pivot indicator (blue) - PARENTED to segment
        bottomPivotIndicator = new GameObject("BottomPivot");
        bottomPivotIndicator.transform.SetParent(transform);
        bottomPivotIndicator.transform.localPosition = new Vector3(0, -segmentSize.y / 2, 0); // Bottom of segment
        
        SpriteRenderer bottomRenderer = bottomPivotIndicator.AddComponent<SpriteRenderer>();
        if (Application.isPlaying)
            bottomRenderer.enabled = false;
        Texture2D bottomTexture = new Texture2D(4, 4);
        // Create ACTUAL round circle - fill more pixels
        bottomTexture.SetPixel(1, 0, Color.blue);
        bottomTexture.SetPixel(2, 0, Color.blue);
        bottomTexture.SetPixel(0, 1, Color.blue);
        bottomTexture.SetPixel(1, 1, Color.blue);
        bottomTexture.SetPixel(2, 1, Color.blue);
        bottomTexture.SetPixel(3, 1, Color.blue);
        bottomTexture.SetPixel(0, 2, Color.blue);
        bottomTexture.SetPixel(1, 2, Color.blue);
        bottomTexture.SetPixel(2, 2, Color.blue);
        bottomTexture.SetPixel(3, 2, Color.blue);
        bottomTexture.SetPixel(1, 3, Color.blue);
        bottomTexture.SetPixel(2, 3, Color.blue);
        bottomTexture.Apply();
        bottomRenderer.sprite = Sprite.Create(bottomTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 32);
        bottomRenderer.sortingOrder = 25;
        
        // Top pivot indicator (yellow) - PARENTED to segment
        topPivotIndicator = new GameObject("TopPivot");
        topPivotIndicator.transform.SetParent(transform);
        topPivotIndicator.transform.localPosition = new Vector3(0, segmentSize.y / 2, 0); // Top of segment
        
        SpriteRenderer topRenderer = topPivotIndicator.AddComponent<SpriteRenderer>();
        Texture2D topTexture = new Texture2D(4, 4);
        // Create ACTUAL round circle - fill more pixels
        topTexture.SetPixel(1, 0, Color.yellow);
        topTexture.SetPixel(2, 0, Color.yellow);
        topTexture.SetPixel(0, 1, Color.yellow);
        topTexture.SetPixel(1, 1, Color.yellow);
        topTexture.SetPixel(2, 1, Color.yellow);
        topTexture.SetPixel(3, 1, Color.yellow);
        topTexture.SetPixel(0, 2, Color.yellow);
        topTexture.SetPixel(1, 2, Color.yellow);
        topTexture.SetPixel(2, 2, Color.yellow);
        topTexture.SetPixel(3, 2, Color.yellow);
        topTexture.SetPixel(1, 3, Color.yellow);
        topTexture.SetPixel(2, 3, Color.yellow);
        topTexture.Apply();
        topRenderer.sprite = Sprite.Create(topTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 32);
        topRenderer.sortingOrder = 25;
    }
    
    void CreateTileIntersectionIndicators()
    {
        // Create ACTUAL ROUND green dots at tile intersections
        for (int x = -10; x <= 10; x++)
        {
            for (int y = -10; y <= 10; y++)
            {
                GameObject dot = new GameObject($"Intersection_{x}_{y}");
                SpriteRenderer renderer = dot.AddComponent<SpriteRenderer>();
                Texture2D texture = new Texture2D(4, 4);
                // Create ACTUAL round circle - fill ALL pixels for full circle
                texture.SetPixel(0, 0, Color.clear);
                texture.SetPixel(1, 0, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(2, 0, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(3, 0, Color.clear);
                texture.SetPixel(0, 1, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(1, 1, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(2, 1, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(3, 1, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(0, 2, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(1, 2, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(2, 2, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(3, 2, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(0, 3, Color.clear);
                texture.SetPixel(1, 3, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(2, 3, new Color(0, 1, 0, 0.8f));
                texture.SetPixel(3, 3, Color.clear);
                texture.Apply();
                renderer.sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 32);
                renderer.sortingOrder = 15;
                dot.transform.position = new Vector3(x, y, 0);
            }
        }
    }
    
    void UpdatePivotPositions()
    {
        Vector3 segmentPos = transform.position;
        
        // TRAVELING: Seg pivots naturally at segment center offsets
        Vector3 bottomPivotPos = new Vector3(
            segmentPos.x,
            segmentPos.y - segmentSize.y / 2,
            0
        );
        
        Vector3 topPivotPos = new Vector3(
            segmentPos.x,
            segmentPos.y + segmentSize.y / 2,
            0
        );
        
        bottomPivotIndicator.transform.position = bottomPivotPos;
        topPivotIndicator.transform.position = topPivotPos;
    }

    IEnumerator FollowPath()
    {
        WaypointNode current = GameObject.Find("WaypointPrefab_Lane0_0")?.GetComponent<WaypointNode>();
        
        while (current != null && current.nextNode != null)
        {
            WaypointNode next = current.nextNode;
            
            // Move toward next waypoint until 0.5 units away (seg pivots on grid intersections)
            yield return StartCoroutine(MoveToTurnPosition(next));
            

            
            // Check if we need to turn - compare current direction to direction AFTER this waypoint
            Vector2 newDirection;
            if (next.nextNode != null)
            {
                // Direction from next waypoint to the one after it
                newDirection = (next.nextNode.transform.position - next.transform.position).normalized;
            }
            else
            {
                // No waypoint after, keep current direction
                newDirection = currentDirection;
            }
            
            float dotProduct = Vector2.Dot(currentDirection, newDirection);
    
            if (dotProduct < 0.99f)
            {
    
                yield return StartCoroutine(ExecuteHingeTurn(newDirection));
    
                currentDirection = newDirection;
            }
            else
            {
    
                // If no turn, move to waypoint center
                yield return StartCoroutine(MoveToWaypointCenter(next));
    
            }
            
            // Continue to next waypoint
            current = next;
        }
        

    }
    
    IEnumerator MoveToTurnPosition(WaypointNode targetWaypoint)
    {
        Vector3 startPos = transform.position;
        Vector3 waypointCenter = targetWaypoint.transform.position;
        
        // Stop when locked seg pivot is 0.5 units from waypoint center
        Vector2 directionToWaypoint = (waypointCenter - startPos).normalized;
        Vector3 stopPosition = waypointCenter - (Vector3)directionToWaypoint * 0.5f;
        
        // Move to stop position
        float distance = Vector3.Distance(startPos, stopPosition);
        float elapsed = 0f;
        
        while (true)
        {
            elapsed += Time.deltaTime;
            float currentDistance = speed * elapsed;
            if (currentDistance >= distance) break; // Stop exactly at target distance
            float t = currentDistance / distance;
            transform.position = Vector3.Lerp(startPos, stopPosition, t);
            yield return null;
        }
        
        transform.position = stopPosition;
    }
    
    IEnumerator MoveToWaypointCenter(WaypointNode targetWaypoint)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = targetWaypoint.transform.position;
        
        float distance = Vector3.Distance(startPos, endPos);
        float duration = distance / speed;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        
        transform.position = endPos;
    }
    
    IEnumerator ExecuteHingeTurn(Vector2 newDirection)
    {
        isRotating = true;
        
        // Determine turn direction
        float cross = Vector3.Cross(currentDirection, newDirection).z;
        bool isRightTurn = cross < 0;
        
        // LOCK one pivot, let other move freely during turn
        Vector3 lockedPivotPos;
        GameObject lockedPivotIndicator;
        GameObject unlockedPivotIndicator;
        
        if (isRightTurn)
        {
            // Right turn: LOCK bottom pivot
            lockedPivotPos = bottomPivotIndicator.transform.position;
            lockedPivotIndicator = bottomPivotIndicator;
            unlockedPivotIndicator = topPivotIndicator;
        }
        else
        {
            // Left turn: LOCK top pivot
            lockedPivotPos = topPivotIndicator.transform.position;
            lockedPivotIndicator = topPivotIndicator;
            unlockedPivotIndicator = bottomPivotIndicator;
        }
        
        // Calculate rotation angles
        float startAngle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
        float endAngle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
        float angleDifference = Mathf.DeltaAngle(startAngle, endAngle);
        endAngle = startAngle + angleDifference;
        
        // Rotation duration matches movement speed
        float rotationDuration = 1f / speed;
        float elapsed = 0f;
        
        // Calculate initial offset from locked pivot to segment center
        Vector3 initialOffset = transform.position - lockedPivotPos;
        
        // Temporarily unparent the locked pivot so it stays fixed at grid intersection
        lockedPivotIndicator.transform.SetParent(null);
        lockedPivotIndicator.transform.position = lockedPivotPos;
        
        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;
            
            float currentAngle = Mathf.LerpAngle(startAngle, endAngle, t);
            
            // HINGE TURN: Rotate segment around LOCKED pivot point
            Vector3 rotatedOffset = Quaternion.Euler(0, 0, currentAngle - startAngle) * initialOffset;
            transform.position = lockedPivotPos + rotatedOffset;
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
            
            // Keep locked pivot exactly where it is (it's unparented)
            lockedPivotIndicator.transform.position = lockedPivotPos;
            
            // Unlocked pivot rotates naturally with segment (it's still parented)
            
            yield return null;
        }
        
        // Ensure final position/rotation
        Vector3 finalOffset = Quaternion.Euler(0, 0, endAngle - startAngle) * initialOffset;
        transform.position = lockedPivotPos + finalOffset;
        transform.rotation = Quaternion.Euler(0, 0, endAngle);
        
        // Re-parent the locked pivot back to the segment
        // Use worldPositionStays=true to maintain its current world position
        lockedPivotIndicator.transform.SetParent(transform, true);
        
        isRotating = false;
    }
} 