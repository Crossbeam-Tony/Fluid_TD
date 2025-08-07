using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeSlugManager : MonoBehaviour
{
    [Header("Movement Settings")]
    public float tilesPerSecond = 0.5f;
    
    [Header("Segment Settings")]
    public Vector2 segmentSize = new Vector2(0.2f, 0.8f);
    
    // Snake segments and movement
    private List<Transform> segments = new List<Transform>();
    private Queue<Vector2> pivotHistory = new Queue<Vector2>();
    private Queue<Quaternion> rotationHistory = new Queue<Quaternion>();
    private Vector2 currentDirection = Vector2.right;
    private Vector2 lastDirection = Vector2.right;
    
    // Waypoint system
    public int laneId = 0;
    private WaypointNode currentWaypoint;
    private WaypointNode targetWaypoint;
    
    // SlugType data
    public SlugType slugType;
    private int currentHealth;
    private bool isMoving = false;
    
    void Start()
    {
        if (slugType != null)
        {
            currentHealth = Mathf.RoundToInt(slugType.GetEffectiveHealth());
            InitializeSlug();
        }
    }
    
    void InitializeSlug()
    {
        FindFirstWaypoint();
        if (currentWaypoint != null)
        {
            CreateHead(currentWaypoint.transform.position);
            StartMovement();
        }
    }
    
    void FindFirstWaypoint()
    {
        string waypointName = $"WaypointPrefab_Lane{laneId}_0";
        GameObject waypointObj = GameObject.Find(waypointName);
        if (waypointObj != null)
        {
            currentWaypoint = waypointObj.GetComponent<WaypointNode>();
            if (currentWaypoint != null && currentWaypoint.nextNode != null)
            {
                targetWaypoint = currentWaypoint.nextNode;
            }
        }
    }
    
    void CreateHead(Vector3 startPos)
    {
        GameObject head = new GameObject("SnakeHead");
        head.transform.parent = transform;
        head.transform.position = new Vector3(
            Mathf.Round(startPos.x) + 0.5f,
            Mathf.Round(startPos.y) + 0.5f,
            0
        );
        
        // Create sprite renderer with center pivot
        SpriteRenderer renderer = head.AddComponent<SpriteRenderer>();
        Texture2D texture = new Texture2D(16, 32);
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                texture.SetPixel(x, y, Color.green);
            }
        }
        texture.Apply();
        
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 16, 32), new Vector2(0.5f, 0.5f), 32);
        renderer.sprite = sprite;
        renderer.sortingOrder = 10;
        
        segments.Add(head.transform);
    }
    
    void StartMovement()
    {
        if (!isMoving)
        {
            isMoving = true;
            StartCoroutine(MovementLoop());
        }
    }
    
    IEnumerator MovementLoop()
    {
        while (isMoving && segments.Count > 0)
        {
            yield return StartCoroutine(ProcessMovement());
            yield return new WaitForSeconds(1f / tilesPerSecond);
        }
    }
    
    IEnumerator ProcessMovement()
    {
        if (targetWaypoint == null) yield break;
        
        Vector2 currentPos = segments[0].position;
        Vector2 targetPos = new Vector2(
            Mathf.Round(targetWaypoint.transform.position.x) + 0.5f,
            Mathf.Round(targetWaypoint.transform.position.y) + 0.5f
        );
        
        Vector2 direction = GetDirectionToWaypoint(currentPos, targetPos);
        Vector2 nextPos = currentPos + direction;
        nextPos = new Vector2(
            Mathf.Round(nextPos.x) + 0.5f,
            Mathf.Round(nextPos.y) + 0.5f
        );
        
        // Check if we need to turn
        if (direction != currentDirection)
        {
            yield return StartCoroutine(ExecutePivotTurn(currentPos, nextPos, currentDirection, direction));
            lastDirection = currentDirection;
            currentDirection = direction;
        }
        else
        {
            yield return StartCoroutine(ExecuteStraightMove(currentPos, nextPos));
        }
        
        // Check if we reached the target waypoint
        if (Vector2.Distance(segments[0].position, targetPos) < 0.1f)
        {
            currentWaypoint = targetWaypoint;
            if (currentWaypoint.nextNode != null)
            {
                targetWaypoint = currentWaypoint.nextNode;
            }
            else
            {
                DestroySlug();
            }
        }
    }
    
    IEnumerator ExecuteStraightMove(Vector2 fromPos, Vector2 toPos)
    {
        float moveTime = 1f / tilesPerSecond;
        float elapsedTime = 0f;
        
        while (elapsedTime < moveTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / moveTime;
            Vector3 newPos = Vector2.Lerp(fromPos, toPos, t);
            newPos.z = 0;
            segments[0].position = newPos;
            yield return null;
        }
        
        Vector3 finalPos = toPos;
        finalPos.z = 0;
        segments[0].position = finalPos;
    }
    
    IEnumerator ExecutePivotTurn(Vector2 segmentPosition, Vector2 turnPos, Vector2 fromDir, Vector2 toDir)
    {
        float turnTime = 1f / tilesPerSecond;
        
        // Detect turn type
        float turnAngle = Vector2.SignedAngle(fromDir, toDir);
        bool isClockwise = turnAngle < 0;
        
        // Choose pivot: Bottom for clockwise, top for counter-clockwise
        Vector2 pivotOffset = isClockwise ? new Vector2(0, -segmentSize.y / 2) : new Vector2(0, segmentSize.y / 2);
        
        // Get tile corner for this turn
        Vector2 tileCorner = GetTileCornerForTurn(turnPos, fromDir, toDir);
        Vector2 lockedPivot = tileCorner;
        
        // Calculate the rotation using the guide's exact formula
        Vector2 centerToPivot = segmentPosition + pivotOffset - lockedPivot;
        Quaternion startRotation = segments[0].rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0, 0, turnAngle);
        
        float elapsedTime = 0f;
        while (elapsedTime < turnTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / turnTime;
            
            // Lerp rotation
            Quaternion currentRotation = Quaternion.Lerp(startRotation, endRotation, t);
            segments[0].rotation = currentRotation;
            
            // Calculate position during rotation
            Vector2 rotatedCenterToPivot = currentRotation * centerToPivot;
            Vector2 finalPosition = lockedPivot + rotatedCenterToPivot - pivotOffset;
            Vector3 newPos = finalPosition;
            newPos.z = 0;
            segments[0].position = newPos;
            
            yield return null;
        }
        
        // Ensure final position and rotation
        segments[0].rotation = endRotation;
        Vector2 finalCenterToPivot = endRotation * centerToPivot;
        Vector2 finalPos = lockedPivot + finalCenterToPivot - pivotOffset;
        Vector3 finalPosition3D = finalPos;
        finalPosition3D.z = 0;
        segments[0].position = finalPosition3D;
    }
    
    Vector2 GetDirectionToWaypoint(Vector2 currentPos, Vector2 waypointPos)
    {
        Vector2 direction = (waypointPos - currentPos).normalized;
        
        // Force to cardinal directions only
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            return new Vector2(Mathf.Sign(direction.x), 0);
        }
        else
        {
            return new Vector2(0, Mathf.Sign(direction.y));
        }
    }
    
    Vector2 GetTileCornerForTurn(Vector3 tileCenter, Vector2 fromDir, Vector2 toDir)
    {
        Vector2 halfTile = new Vector2(0.5f, 0.5f);
        
        // +X to -Y (right turn, clockwise): Bottom-left corner
        if (fromDir == Vector2.right && toDir == -Vector2.up)
            return (Vector2)tileCenter + new Vector2(-halfTile.x, -halfTile.y);
        // +X to +Y (left turn, counter-clockwise): Top-left corner
        if (fromDir == Vector2.right && toDir == Vector2.up)
            return (Vector2)tileCenter + new Vector2(-halfTile.x, halfTile.y);
        // +Y to +X (right turn, clockwise): Bottom-right corner
        if (fromDir == Vector2.up && toDir == Vector2.right)
            return (Vector2)tileCenter + new Vector2(halfTile.x, -halfTile.y);
        // +Y to -X (left turn, counter-clockwise): Top-right corner
        if (fromDir == Vector2.up && toDir == -Vector2.right)
            return (Vector2)tileCenter + new Vector2(halfTile.x, halfTile.y);
        // -X to +Y (right turn, clockwise): Top-right corner
        if (fromDir == -Vector2.right && toDir == Vector2.up)
            return (Vector2)tileCenter + new Vector2(halfTile.x, halfTile.y);
        // -X to -Y (left turn, counter-clockwise): Bottom-right corner
        if (fromDir == -Vector2.right && toDir == -Vector2.up)
            return (Vector2)tileCenter + new Vector2(halfTile.x, -halfTile.y);
        // -Y to -X (right turn, clockwise): Top-left corner
        if (fromDir == -Vector2.up && toDir == -Vector2.right)
            return (Vector2)tileCenter + new Vector2(-halfTile.x, halfTile.y);
        // -Y to +X (left turn, counter-clockwise): Bottom-left corner
        if (fromDir == -Vector2.up && toDir == Vector2.right)
            return (Vector2)tileCenter + new Vector2(-halfTile.x, -halfTile.y);
        
        return (Vector2)tileCenter;
    }
    
    void DestroySlug()
    {
        isMoving = false;
        Destroy(gameObject);
    }
}