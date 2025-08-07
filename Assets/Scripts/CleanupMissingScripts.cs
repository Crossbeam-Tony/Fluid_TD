using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
public class CleanupMissingScripts : EditorWindow
{
    [MenuItem("Tools/Cleanup Missing Scripts")]
    public static void ShowWindow()
    {
        GetWindow<CleanupMissingScripts>("Cleanup Missing Scripts");
    }

    [InitializeOnLoadMethod]
    static void AutoCleanup()
    {
        EditorApplication.delayCall += () =>
        {
            CleanSlugObjectPoolReferences();
            CleanSceneObjects();
            CleanAllPrefabs();
        };
    }
    
    static void CleanSlugObjectPoolReferences()
    {
        // Find and destroy SlugObjectPool GameObject and its references
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = allObjects.Length - 1; i >= 0; i--)
        {
            GameObject obj = allObjects[i];
            if (obj != null && obj.name == "SlugObjectPool")
            {
                if (obj.scene.IsValid()) // Only destroy scene objects, not prefab assets
                {
                    DestroyImmediate(obj);
                    Debug.Log("Removed SlugObjectPool GameObject from scene");
                }
            }
        }
    }

    void OnGUI()
    {
        GUILayout.Label("Cleanup Missing Script References", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Clean Scene Objects"))
        {
            CleanSceneObjects();
        }
        
        if (GUILayout.Button("Clean All Prefabs"))
        {
            CleanAllPrefabs();
        }
        
        if (GUILayout.Button("Clean Everything"))
        {
            CleanSceneObjects();
            CleanAllPrefabs();
        }
    }
    
    static void CleanSceneObjects()
    {
        int removedCount = 0;
        
        // Get all GameObjects in the current scene
        Transform[] allTransforms = FindObjectsByType<Transform>(FindObjectsSortMode.None);
        
        foreach (Transform transform in allTransforms)
        {
            GameObject obj = transform.gameObject;
            
            // Get all components
            Component[] components = obj.GetComponents<Component>();
            
            for (int i = components.Length - 1; i >= 0; i--)
            {
                if (components[i] == null)
                {
                    // Remove the missing component
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
                    removedCount++;
                    break; // GameObjectUtility.RemoveMonoBehavioursWithMissingScript removes all missing scripts at once
                }
            }
        }
        
        Debug.Log($"Removed {removedCount} missing script references from scene objects");
        if (SceneManager.GetActiveScene().GetRootGameObjects().Length > 0)
        {
            EditorUtility.SetDirty(SceneManager.GetActiveScene().GetRootGameObjects()[0]);
        }
    }
    
    static void CleanAllPrefabs()
    {
        int removedCount = 0;
        
        // Find all prefab assets
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            
            if (prefab != null)
            {
                bool hadMissingScripts = false;
                
                // Check the prefab and all its children
                Component[] allComponents = prefab.GetComponentsInChildren<Component>(true);
                
                foreach (Component comp in allComponents)
                {
                    if (comp == null)
                    {
                        hadMissingScripts = true;
                        break;
                    }
                }
                
                if (hadMissingScripts)
                {
                    // Load the prefab for editing
                    string prefabPath = AssetDatabase.GetAssetPath(prefab);
                    GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
                    
                    // Remove missing scripts from the prefab and all children
                    Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);
                    GameObject[] allPrefabObjects = new GameObject[allTransforms.Length];
                    for (int j = 0; j < allTransforms.Length; j++)
                    {
                        allPrefabObjects[j] = allTransforms[j].gameObject;
                    }
                    foreach (GameObject obj in allPrefabObjects)
                    {
                        Component[] objComponents = obj.GetComponents<Component>();
                        for (int i = objComponents.Length - 1; i >= 0; i--)
                        {
                            if (objComponents[i] == null)
                            {
                                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
                                removedCount++;
                                break;
                            }
                        }
                    }
                    
                    // Save the changes
                    PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
                    PrefabUtility.UnloadPrefabContents(prefabInstance);
                }
            }
        }
        
        Debug.Log($"Removed missing script references from {removedCount} prefabs");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
#endif