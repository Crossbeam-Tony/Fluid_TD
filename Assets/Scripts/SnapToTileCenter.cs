using UnityEngine;

public class SnapToTileCenter : MonoBehaviour
{
    void OnEnable()
    {
        //Debug.Log($"OnEnable called for {gameObject.name} at position {transform.position}");
        SnapToCenter();
    }
    
    void Start()
    {
        //Debug.Log($"Start called for {gameObject.name} at position {transform.position}");
        SnapToCenter();
    }
    
    void OnValidate()
    {
        // Only log and snap in editor, not during play mode to avoid interference
        if (!Application.isPlaying)
        {
            //Debug.Log($"OnValidate called for {gameObject.name} at position {transform.position}");
            SnapToCenter();
        }
    }
    
    void SnapToCenter()
    {
        //Debug.Log($"SnapToCenter called for {gameObject.name}");
        //Debug.Log($"Original position: {transform.position}");
        
        Vector3 snappedPosition = transform.position;
        // Snap to tile centers (0.5 unit grid for tiles positioned at half-units)
        snappedPosition.x = Mathf.Round(snappedPosition.x * 2) * 0.5f;
        snappedPosition.y = Mathf.Round(snappedPosition.y * 2) * 0.5f;
        snappedPosition.z = 0;
        
        //Debug.Log($"Snapped position: {snappedPosition}");
        
        transform.position = snappedPosition;
        //Debug.Log($"Final position: {transform.position}");
    }
} 