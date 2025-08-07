using UnityEngine;
using UnityEditor;

public class WaypointPrefabCreator : MonoBehaviour
{
    [ContextMenu("Create Waypoint Prefab")]
    public void CreateWaypointPrefab()
    {
        // Create the waypoint GameObject
        GameObject waypoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        waypoint.name = "WaypointPrefab";
        
        // Set up the material with a bright color
        Renderer renderer = waypoint.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.color = Color.yellow; // Default color
        material.SetFloat("_Metallic", 0.1f);
        material.SetFloat("_Glossiness", 0.8f);
        renderer.material = material;
        
        // Set appropriate scale
        waypoint.transform.localScale = Vector3.one * 0.8f;
        
        // Add the WaypointNode component
        WaypointNode waypointNode = waypoint.AddComponent<WaypointNode>();
        waypointNode.laneId = 0;
        waypointNode.laneColor = Color.red;
        waypointNode.connectionRadius = 5f;
        
        // Position it in the scene
        waypoint.transform.position = Vector3.zero;
        
        // Create the prefab
        string prefabPath = "Assets/Prefabs/WaypointPrefab.prefab";
        
        // Ensure the Prefabs folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        
        // Create the prefab
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(waypoint, prefabPath);
        
        // Clean up the scene object
        DestroyImmediate(waypoint);
        
        //Debug.Log($"Waypoint prefab created at: {prefabPath}");
        //Debug.Log("Drag this prefab into the scene to create waypoints!");
        
        // Select the prefab in the Project window
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
    }
    
    [ContextMenu("Create Multiple Lane Prefabs")]
    public void CreateMultipleLanePrefabs()
    {
        Color[] laneColors = { Color.red, Color.blue, Color.green, Color.yellow };
        
        for (int i = 0; i < laneColors.Length; i++)
        {
            // Create the waypoint GameObject
            GameObject waypoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            waypoint.name = $"WaypointPrefab_Lane{i}";
            
            // Set up the material with lane color
            Renderer renderer = waypoint.GetComponent<Renderer>();
            Material material = new Material(Shader.Find("Standard"));
            material.color = laneColors[i];
            material.SetFloat("_Metallic", 0.1f);
            material.SetFloat("_Glossiness", 0.8f);
            renderer.material = material;
            
            // Set appropriate scale
            waypoint.transform.localScale = Vector3.one * 0.8f;
            
            // Add the WaypointNode component
            WaypointNode waypointNode = waypoint.AddComponent<WaypointNode>();
            waypointNode.laneId = i;
            waypointNode.laneColor = laneColors[i];
            waypointNode.connectionRadius = 5f;
            
            // Position it in the scene
            waypoint.transform.position = Vector3.zero;
            
            // Create the prefab
            string prefabPath = $"Assets/Prefabs/WaypointPrefab_Lane{i}.prefab";
            
            // Ensure the Prefabs folder exists
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }
            
            // Create the prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(waypoint, prefabPath);
            
            // Clean up the scene object
            DestroyImmediate(waypoint);
            
            //Debug.Log($"Waypoint prefab for Lane {i} created at: {prefabPath}");
        }
        
        //Debug.Log("Created waypoint prefabs for all lanes!");
    }
}

// Simple script to handle waypoint visual properties
public class WaypointVisual : MonoBehaviour
{
    public void SetColor(Color color)
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null && renderer.material != null)
        {
            renderer.material.color = color;
        }
    }
    
    public void SetSize(float size)
    {
        transform.localScale = Vector3.one * size;
    }
} 