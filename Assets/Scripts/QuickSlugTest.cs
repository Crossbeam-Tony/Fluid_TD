using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuickSlugTest : MonoBehaviour
{
    void Start()
    {
        SpawnTestSlug();
    }
    
    void SpawnTestSlug()
    {
        SlugType slugType = null;
        
        #if UNITY_EDITOR
        // Load SlugType from Assets/SlugTypes folder
        string[] guids = AssetDatabase.FindAssets("t:SlugType", new[] {"Assets/SlugTypes"});
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            slugType = AssetDatabase.LoadAssetAtPath<SlugType>(path);
        }
        #endif
        
        if (slugType == null)
        {
            //Debug.LogError("No SlugType found!");
            return;
        }
        
        // Create slug at waypoint 0
        WaypointNode startWaypoint = GameObject.Find("WaypointPrefab_Lane0_0")?.GetComponent<WaypointNode>();
        if (startWaypoint == null)
        {
            //Debug.LogError("WaypointPrefab_Lane0_0 not found!");
            return;
        }
        
        // Create the slug GameObject
        GameObject slug = new GameObject("TestSlug");
        slug.transform.position = startWaypoint.transform.position;
        
        // Add SnakeSlugManager
        SnakeSlugManager manager = slug.AddComponent<SnakeSlugManager>();
        manager.slugType = slugType;
        manager.laneId = 0;
        manager.tilesPerSecond = 1.0f; // Slow for testing
        
        //Debug.Log($"Spawned test slug '{slugType.slugName}' at {slug.transform.position}");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnTestSlug();
        }
    }
}