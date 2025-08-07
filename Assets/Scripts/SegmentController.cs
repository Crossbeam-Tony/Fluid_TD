using System.Collections;
using UnityEngine;

public class SegmentController : MonoBehaviour
{
    [Header("Segment Properties")]
    public float health = 100f;
    public float maxHealth = 100f;
    public bool isLeader = false;
    
    // Visual and size
    private Vector2 segmentSize;
    private SpriteRenderer spriteRenderer;
    private Color segmentColor = Color.red;
    
    // Movement (for leader segment)
    private float speed = 1f;
    private Vector2 currentDirection = Vector2.right;
    private bool isMoving = false;
    private int laneId = 0;
    
    // Pivot indicators
    private GameObject bottomPivotIndicator;
    private GameObject topPivotIndicator;
    
    // Follower segment positioning
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Vector2 targetDirection;
    private bool hasTarget = false;
    private float followSpeed = 8f;
    
    public void Initialize(float segmentHealth, Color color, bool leader = false, int sortingOrder = 0)
    {
        health = segmentHealth;
        maxHealth = segmentHealth;
        segmentColor = color;
        isLeader = leader;
        
        UpdateSegmentSize();
        CreateSegmentVisual();
        
        // Set sorting order for layering
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = sortingOrder;
        }
        
        if (isLeader)
        {
            CreatePivotIndicators();
        }
    }
    
    void UpdateSegmentSize()
    {
        // Width ranges from 0.1 to 0.4 based on health percentage
        float healthPercent = health / maxHealth;
        float width = Mathf.Lerp(0.1f, 0.4f, healthPercent);
        segmentSize = new Vector2(width, 1.0f); // Height stays 1.0
    }
    
    void CreateSegmentVisual()
    {
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        // Create high resolution texture (64 PPU for smoother width scaling)
        int ppu = 64;
        int pixelWidth = Mathf.Max(1, Mathf.RoundToInt(segmentSize.x * ppu));
        int pixelHeight = Mathf.RoundToInt(segmentSize.y * ppu);
        
        // All segments are wider, leader is 20% wider than that
        pixelWidth = Mathf.RoundToInt(pixelWidth * 1.4f); // Base width increase
        if (isLeader)
        {
            pixelWidth = Mathf.RoundToInt(pixelWidth * 1.2f); // Leader even wider
        }
        
        Texture2D texture = new Texture2D(pixelWidth, pixelHeight);
        Color[] colors = new Color[pixelWidth * pixelHeight];
        
        for (int y = 0; y < pixelHeight; y++)
        {
            for (int x = 0; x < pixelWidth; x++)
            {
                int index = y * pixelWidth + x;
                Color color = segmentColor;
                
                // Fade front (right) and rear (left) edges to transparent
                float frontFade = (float)x / pixelWidth; // 0 at rear (left), 1 at front (right)
                float rearFade = 1f - frontFade; // 1 at rear (left), 0 at front (right)
                
                // Apply fade on first/last 20% of width
                if (frontFade > 0.8f) // Front edge fade
                {
                    float fadeAmount = (frontFade - 0.8f) / 0.2f; // 0 to 1
                    color.a = Mathf.Lerp(1f, 0f, fadeAmount);
                }
                else if (rearFade > 0.8f) // Rear edge fade
                {
                    float fadeAmount = (rearFade - 0.8f) / 0.2f; // 0 to 1
                    color.a = Mathf.Lerp(1f, 0f, fadeAmount);
                }
                
                colors[index] = color;
            }
        }
        texture.SetPixels(colors);
        texture.Apply();
        
        // Create sprite with center pivot
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, pixelWidth, pixelHeight), new Vector2(0.5f, 0.5f), ppu);
        spriteRenderer.sprite = sprite;
        
        spriteRenderer.sortingOrder = isLeader ? 25 : 20; // Leader on top
        transform.localScale = Vector3.one;
        
        // Add collider for tower targeting
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(segmentSize.x, segmentSize.y);
        collider.isTrigger = true; // So segments don't physically collide
    }
    
    void CreatePivotIndicators()
    {
        // Only create pivot indicators for leader segment
        if (!isLeader) return;
        
        // Bottom pivot indicator (blue) - PARENTED to segment
        bottomPivotIndicator = new GameObject("BottomPivot");
        bottomPivotIndicator.transform.SetParent(transform);
        bottomPivotIndicator.transform.localPosition = new Vector3(0, -segmentSize.y / 2, 0);
        
        SpriteRenderer bottomRenderer = bottomPivotIndicator.AddComponent<SpriteRenderer>();
        Texture2D bottomTexture = new Texture2D(4, 4);
        // Create round circle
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
        bottomRenderer.sortingOrder = 30;
        
        // Top pivot indicator (yellow) - PARENTED to segment
        topPivotIndicator = new GameObject("TopPivot");
        topPivotIndicator.transform.SetParent(transform);
        topPivotIndicator.transform.localPosition = new Vector3(0, segmentSize.y / 2, 0);
        
        SpriteRenderer topRenderer = topPivotIndicator.AddComponent<SpriteRenderer>();
        Texture2D topTexture = new Texture2D(4, 4);
        // Create round circle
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
        topRenderer.sortingOrder = 30;
    }
    
    public void StartMovement(float moveSpeed, int lane)
    {
        if (!isLeader) return;
        
        speed = moveSpeed;
        laneId = lane;
        isMoving = true;
        
        StartCoroutine(FollowPath());
    }
    
    IEnumerator FollowPath()
    {
        if (!isLeader) yield break;
        
        WaypointNode current = GameObject.Find($"WaypointPrefab_Lane{laneId}_0")?.GetComponent<WaypointNode>();
        
        while (current != null && current.nextNode != null)
        {
            WaypointNode next = current.nextNode;
            
            // Move toward next waypoint until 0.5 units away (pivot position)
            yield return StartCoroutine(MoveToTurnPosition(next));
            
            // Check if we need to turn
            Vector2 newDirection;
            if (next.nextNode != null)
            {
                newDirection = (next.nextNode.transform.position - next.transform.position).normalized;
            }
            else
            {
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
            
            current = next;
        }
    }
    
    IEnumerator MoveToTurnPosition(WaypointNode targetWaypoint)
    {
        Vector3 startPos = transform.position;
        Vector3 waypointCenter = targetWaypoint.transform.position;
        Vector2 directionToWaypoint = (waypointCenter - startPos).normalized;
        Vector3 stopPosition = waypointCenter - (Vector3)directionToWaypoint * 0.5f;
        
        float distance = Vector3.Distance(startPos, stopPosition);
        float elapsed = 0f;
        
        while (true)
        {
            elapsed += Time.deltaTime;
            float currentDistance = speed * elapsed;
            if (currentDistance >= distance) break;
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
        if (!isLeader) yield break;
        
        // Determine turn direction
        float cross = Vector3.Cross(currentDirection, newDirection).z;
        bool isRightTurn = cross < 0;
        
        // Determine which pivot locks and which moves
        Vector3 lockedPivotPos;
        GameObject lockedPivotIndicator;
        
        if (isRightTurn)
        {
            lockedPivotPos = bottomPivotIndicator.transform.position;
            lockedPivotIndicator = bottomPivotIndicator;
        }
        else
        {
            lockedPivotPos = topPivotIndicator.transform.position;
            lockedPivotIndicator = topPivotIndicator;
        }
        
        // Calculate rotation angles
        float startAngle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
        float endAngle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
        float angleDifference = Mathf.DeltaAngle(startAngle, endAngle);
        endAngle = startAngle + angleDifference;
        
        float rotationDuration = 1f / speed;
        float elapsed = 0f;
        Vector3 initialOffset = transform.position - lockedPivotPos;
        
        // Temporarily unparent locked pivot
        lockedPivotIndicator.transform.SetParent(null);
        lockedPivotIndicator.transform.position = lockedPivotPos;
        
        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;
            float currentAngle = Mathf.LerpAngle(startAngle, endAngle, t);
            
            // Rotate segment around locked pivot
            Vector3 rotatedOffset = Quaternion.Euler(0, 0, currentAngle - startAngle) * initialOffset;
            transform.position = lockedPivotPos + rotatedOffset;
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
            
            // Keep locked pivot at grid intersection
            lockedPivotIndicator.transform.position = lockedPivotPos;
            
            yield return null;
        }
        
        // Final position and rotation
        Vector3 finalOffset = Quaternion.Euler(0, 0, endAngle - startAngle) * initialOffset;
        transform.position = lockedPivotPos + finalOffset;
        transform.rotation = Quaternion.Euler(0, 0, endAngle);
        
        // Re-parent locked pivot
        lockedPivotIndicator.transform.SetParent(transform, true);
    }
    
    public void SetTargetTransform(Vector3 position, Quaternion rotation, Vector2 direction)
    {
        if (isLeader) return; // Leaders don't follow targets
        
        targetPosition = position;
        targetRotation = rotation;
        targetDirection = direction;
        hasTarget = true;
    }
    
    void Update()
    {
        // Only leader segments handle their own movement
        // Followers are positioned directly by SlugController
        if (isLeader)
        {
            // Leader continues its own movement logic (handled in FollowPath)
        }
    }
    
    public Vector2 GetCurrentDirection()
    {
        return currentDirection;
    }
    
    public void SetFollowSpeed(float speed)
    {
        followSpeed = speed;
    }

    
    public void UpdateProperties(float newHealth, Color newColor, float newSpeed)
    {
        health = newHealth;
        maxHealth = newHealth;
        speed = newSpeed;
        
        // Update segment visual with new color and size
        UpdateSegmentSize();
        
        // Update segment sprite color
        if (GetComponent<SpriteRenderer>() != null)
        {
            GetComponent<SpriteRenderer>().color = newColor;
        }
    }
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Max(0, health);
        
        // Update visual size based on health
        UpdateSegmentSize();
        CreateSegmentVisual(); // Recreate sprite with new size
        
        // Recreate pivot indicators if this is the leader
        if (isLeader)
        {
            if (bottomPivotIndicator != null) Destroy(bottomPivotIndicator);
            if (topPivotIndicator != null) Destroy(topPivotIndicator);
            CreatePivotIndicators();
        }
    }
    
    void OnDestroy()
    {
        if (bottomPivotIndicator != null) Destroy(bottomPivotIndicator);
        if (topPivotIndicator != null) Destroy(topPivotIndicator);
    }
}