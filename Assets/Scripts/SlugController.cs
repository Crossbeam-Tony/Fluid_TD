using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlugController : MonoBehaviour
{
    [Header("Configuration")]
    public SlugType slugType;
    public int laneId = 0;
    

    
    [Header("Debug")]
    public bool showDebugInfo = false;
    
    // Segment management
    private List<SegmentController> segments = new List<SegmentController>();
    private Queue<Vector3> positionHistory = new Queue<Vector3>();
    private Queue<Quaternion> rotationHistory = new Queue<Quaternion>();
    private Queue<Vector2> directionHistory = new Queue<Vector2>();
    
    // Movement state
    private float speed;
    private float segmentSpacing;
    private float followSpeed;
    private float historyStepsPerUnit = 60f; // History resolution (steps per second)
    private bool isInitialized = false;
    
    // Health tracking
    private int totalHealth;
    
    void Start()
    {
        if (slugType != null)
        {
            InitializeSlug();
        }
        else
        {
            //Debug.LogError("SlugController: No SlugType assigned!");
        }
    }
    
    void InitializeSlug()
    {
        // Use SlugType values
        speed = slugType.GetEffectiveSpeed() / 32f; // Convert px/s to tiles/s
        totalHealth = Mathf.RoundToInt(slugType.GetEffectiveHealth());
        segmentSpacing = slugType.segmentSpacing; // Use SlugType spacing
        followSpeed = slugType.followSpeed; // Use SlugType follow speed
        
        CreateSegments();
        
        if (segments.Count > 0)
        {
            // Position at starting waypoint
            WaypointNode startWaypoint = FindStartWaypoint();
            if (startWaypoint != null)
            {
                transform.position = startWaypoint.transform.position;
                segments[0].transform.position = startWaypoint.transform.position;
                
                // Build initial history and position follower segments
                int maxHistoryNeeded = Mathf.RoundToInt(segments.Count * segmentSpacing * 60f / speed) + 100;
                
                for (int i = 0; i < maxHistoryNeeded; i++)
                {
                    Vector3 historyPos = startWaypoint.transform.position - Vector3.right * (i * speed / 60f);
                    positionHistory.Enqueue(historyPos);
                    rotationHistory.Enqueue(Quaternion.identity);
                    directionHistory.Enqueue(Vector2.right);
                }
                
                // Position follower segments using history
                for (int i = 1; i < segments.Count; i++)
                {
                    Vector3 followerPos = startWaypoint.transform.position - Vector3.right * (segmentSpacing * i);
                    segments[i].transform.position = followerPos;
                }
                
                // Start movement for lead segment
                segments[0].StartMovement(speed, laneId);
                segments[0].SetFollowSpeed(followSpeed);
                isInitialized = true;
                
                if (showDebugInfo)
                {
                    //Debug.Log($"SlugController: Initialized {slugType.slugName} with {segments.Count} segments, spacing: {segmentSpacing} tiles, follow speed: {followSpeed}, move speed: {speed} tiles/s");
                }
            }
            else
            {
                //Debug.LogError($"SlugController: Could not find starting waypoint for lane {laneId}");
            }
        }
    }
    
    void CreateSegments()
    {
        // Use SlugType values
        int segmentCount = slugType.segmentCount;
        Color slugColor = slugType.color;
        float baseHealth = totalHealth / (float)segmentCount;
        
        for (int i = 0; i < segmentCount; i++)
        {
            GameObject segmentObj = new GameObject($"Enemy_Segment_{i}");
            segmentObj.transform.SetParent(transform);
            
            SegmentController segment = segmentObj.AddComponent<SegmentController>();
            
            // Use SlugType color with slight variation for segments
            Color segmentColor = slugColor;
            if (i > 0) // Vary follower segments slightly
            {
                segmentColor = Color.Lerp(slugColor, Color.white, 0.1f * i);
            }
            
            int sortingOrder = segmentCount - i; // Leader (i=0) gets highest, followers get lower
            segment.Initialize(baseHealth, segmentColor, i == 0, sortingOrder); // First segment is leader
            segment.SetFollowSpeed(followSpeed);
            segments.Add(segment);
            
            if (showDebugInfo)
            {
                //Debug.Log($"SlugController: Created {slugType?.slugName ?? "Test"} segment {i} with {baseHealth} health, color: {segmentColor}");
            }
        }
    }
    
    WaypointNode FindStartWaypoint()
    {
        string waypointName = $"WaypointPrefab_Lane{laneId}_0";
        GameObject waypointObj = GameObject.Find(waypointName);
        if (waypointObj != null)
        {
            return waypointObj.GetComponent<WaypointNode>();
        }
        return null;
    }
    
    void Update()
    {
        if (!isInitialized || segments.Count == 0) return;
        
        // Update ALL values from SlugType in real-time
        if (slugType != null)
        {
            speed = slugType.GetEffectiveSpeed() / 32f; // Convert px/s to tiles/s
            totalHealth = Mathf.RoundToInt(slugType.GetEffectiveHealth());
            segmentSpacing = slugType.segmentSpacing;
            followSpeed = slugType.followSpeed;
            
            // Update all segment properties
            for (int i = 0; i < segments.Count && i < slugType.segmentCount; i++)
            {
                if (segments[i] != null)
                {
                    float baseHealth = totalHealth / (float)slugType.segmentCount;
                    Color segmentColor = slugType.color;
                    if (i > 0) // Vary follower segments slightly
                    {
                        segmentColor = Color.Lerp(slugType.color, Color.white, 0.1f * i);
                    }
                    
                    segments[i].UpdateProperties(baseHealth, segmentColor, speed);
                    segments[i].SetFollowSpeed(followSpeed);
                }
            }
        }
        
        UpdatePositionHistory();
        UpdateFollowerSegments();
    }
    
    void UpdatePositionHistory()
    {
        // Record leader segment's position and rotation only when it has moved enough distance
        if (segments[0] != null)
        {
            Vector3 currentPos = segments[0].transform.position;
            
            // Only add to history if leader has moved at least 0.1 units since last record
            if (positionHistory.Count == 0 || Vector3.Distance(currentPos, positionHistory.ToArray()[positionHistory.Count - 1]) >= 0.1f)
            {
                positionHistory.Enqueue(currentPos);
                rotationHistory.Enqueue(segments[0].transform.rotation);
                directionHistory.Enqueue(segments[0].GetCurrentDirection());
                
                // Limit history size
                int maxHistorySize = segments.Count * 50; // Plenty of history for all segments
                if (positionHistory.Count > maxHistorySize)
                {
                    positionHistory.Dequeue();
                    rotationHistory.Dequeue();
                    directionHistory.Dequeue();
                }
            }
        }
    }
    
    void UpdateFollowerSegments()
    {
        // Classic snake: each segment moves to where the segment in front WAS
        if (positionHistory.Count < 10) return; // Need some history first
        
        for (int i = 1; i < segments.Count; i++)
        {
            if (segments[i] == null) continue;
            
            // Distance-based: each 0.1 units = 1 history step, so segmentSpacing units = segmentSpacing * 10 steps
            int stepsBack = Mathf.RoundToInt(i * segmentSpacing * 10); // 10 steps per unit of spacing
            
            if (stepsBack < positionHistory.Count)
            {
                Vector3[] positions = positionHistory.ToArray();
                Quaternion[] rotations = rotationHistory.ToArray();
                
                int index = positions.Length - 1 - stepsBack;
                if (index >= 0)
                {
                    segments[i].transform.position = positions[index];
                    segments[i].transform.rotation = rotations[index];
                }
            }
        }
    }
    
    public void TakeDamage(int damage, int segmentIndex = 0)
    {
        if (segmentIndex >= 0 && segmentIndex < segments.Count && segments[segmentIndex] != null)
        {
            segments[segmentIndex].TakeDamage(damage);
            totalHealth -= damage;
            
            if (showDebugInfo)
            {
                //Debug.Log($"SlugController: Segment {segmentIndex} took {damage} damage. Total health: {totalHealth}");
            }
            
            if (totalHealth <= 0)
            {
                DestroySlug();
            }
        }
    }
    
    void DestroySlug()
    {
        if (showDebugInfo)
        {
            //Debug.Log($"SlugController: {slugType.slugName} destroyed");
        }
        
        // Cleanup segments
        foreach (var segment in segments)
        {
            if (segment != null)
            {
                Destroy(segment.gameObject);
            }
        }
        segments.Clear();
        
        // Award currency/experience here if needed
        
        Destroy(gameObject);
    }
    

    
    void OnDestroy()
    {
        // Cleanup
        foreach (var segment in segments)
        {
            if (segment != null)
            {
                Destroy(segment.gameObject);
            }
        }
    }
}