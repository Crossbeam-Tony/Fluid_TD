using UnityEngine;

public class SimpleEnemy : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 0.2f;
    public float waypointReachDistance = 0.1f;
    
    [Header("Segment Properties")]
    public float baseScale = 0.8f;
    public float healthScale = 1f;
    public float speedScale = 1f;
    
    [Header("Current Path")]
    public WaypointNode currentWaypoint;
    public WaypointNode targetWaypoint;
    
    [Header("Debug")]
    public bool showPath = true;
    
    void Start()
    {
        //Debug.Log($"SimpleEnemy Start called on {gameObject.name}");
        FindFirstWaypoint();
        ApplyScaling();
        //Debug.Log($"SimpleEnemy initialized - currentWaypoint: {(currentWaypoint != null ? currentWaypoint.name : "null")}, targetWaypoint: {(targetWaypoint != null ? targetWaypoint.name : "null")}");
    }
    
    void Update()
    {
        if (targetWaypoint == null) return;
        
        // Move towards waypoint with smooth interpolation
        Vector3 direction = (targetWaypoint.transform.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        

        
        // Check if reached waypoint EXACTLY at the .5 position
        if (Vector3.Distance(transform.position, targetWaypoint.transform.position) < 0.01f)
        {
            // Turn to face next waypoint
            if (targetWaypoint.nextNode != null)
            {
                Vector3 nextDirection = (targetWaypoint.nextNode.transform.position - targetWaypoint.transform.position).normalized;
                float angle = Mathf.Atan2(nextDirection.y, nextDirection.x) * Mathf.Rad2Deg;
                angle = Mathf.Round(angle / 90f) * 90f; // Snap to 90 degrees
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
            
            // Move to next waypoint
            currentWaypoint = targetWaypoint;
            targetWaypoint = currentWaypoint.nextNode;
            
            if (targetWaypoint == null)
            {
                Destroy(gameObject);
            }
        }
    }
    
    void FindFirstWaypoint()
    {
        WaypointNode[] allWaypoints = FindObjectsByType<WaypointNode>(FindObjectsSortMode.None);
        
        foreach (WaypointNode waypoint in allWaypoints)
        {
            if (waypoint.previousNode == null)
            {
                currentWaypoint = waypoint;
                targetWaypoint = waypoint.nextNode;
                transform.position = waypoint.transform.position;
                break;
            }
        }
        
        if (currentWaypoint == null && allWaypoints.Length > 0)
        {
            currentWaypoint = allWaypoints[0];
            targetWaypoint = currentWaypoint.nextNode;
            transform.position = currentWaypoint.transform.position;
        }
    }
    
    void ApplyScaling()
    {
        transform.localScale = new Vector3(baseScale * 0.6f, baseScale, 1f);
        moveSpeed *= speedScale;
    }
    
    public void SetScale(float scale)
    {
        baseScale = scale;
        transform.localScale = new Vector3(baseScale * 0.6f, baseScale, 1f);
    }
    
    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }
    
    void OnDrawGizmos()
    {
        if (!showPath) return;
        
        if (currentWaypoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(currentWaypoint.transform.position, 0.3f);
            
            if (targetWaypoint != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(currentWaypoint.transform.position, targetWaypoint.transform.position);
                Gizmos.DrawWireSphere(targetWaypoint.transform.position, 0.2f);
            }
        }
        
        if (targetWaypoint != null)
        {
            Vector3 direction = (targetWaypoint.transform.position - transform.position).normalized;
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, direction * 2f);
        }
    }
} 