using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

/// <summary>
/// Radial Tower Placement System - SIMPLIFIED VERSION
/// 
/// REQUIRED PREFABS (assign in Inspector):
/// - Tower Prefab: Your tower GameObject (required)
/// 
/// LAYER SETTINGS:
/// - Tile Layer Mask: Set to the layer your tiles are on (usually "Default" = 1)
/// - Obstacle Layer Mask: Set to the layer for obstacles/circles (usually "Default" = 1)
/// </summary>
public class RadialTowerPlacement : MonoBehaviour
{
    [Header("Basic Settings")]
    public GameObject towerPrefab;
    public float circleRadius = 0.4f;
    public float individualCircleSize = 0.2f;
    public int numberOfPositions = 16;
    
    [Header("Visual Settings")]
    public Color circleColor = Color.white;
    public Color selectedTileColor = Color.yellow;
    
    [Header("Layer Settings")]
    public LayerMask tileLayerMask = 1;
    public LayerMask obstacleLayerMask = 1;
    
    [Header("Tilemap Settings")]
    public Tilemap tilemap;
    
    [Header("Grid Integration")]
    public GridManager gridManager;
    
    [Header("Grid Settings")]
    public int gridWidth = 25;
    public int gridHeight = 20;
    public float tileSize = 40f;
    
    [Header("Tile Placement Restrictions")]
    public bool restrictTowerPlacement = true;
    public string[] allowedTileTypes = { "GridSquare", "Buildable", "TowerTile" };
    public string[] blockedTileTypes = { "SolidGridSquare", "Water", "Obstacle", "Path" };
    
    private Camera mainCamera;
    private List<GameObject> placementCircles = new List<GameObject>();
    private Vector3 selectedTilePosition;
    private bool isShowingPlacement = false;
    private GameObject currentTileHighlight;
    private GameObject currentCloseButton;
    
    void Start()
    {
        //Debug.Log("RadialTowerPlacement script starting...");
        
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        //Debug.Log($"Main camera found: {mainCamera != null}");
        
        // Find Tilemap if not assigned
        if (tilemap == null)
        {
            tilemap = FindFirstObjectByType<Tilemap>();
            //Debug.Log($"Tilemap found: {tilemap != null}");
        }
        
        // Find GridManager if not assigned
        if (gridManager == null)
        {
            gridManager = GridManager.Instance;
            if (gridManager == null)
            {
                gridManager = FindFirstObjectByType<GridManager>();
            }
            //Debug.Log($"GridManager found: {gridManager != null}");
        }
        
        // Test sprite creation
        Sprite testXSprite = CreateXSprite();
        //Debug.Log($"Test X sprite created: {testXSprite != null}");
        
        CreatePlacementCircles();
        //Debug.Log("RadialTowerPlacement script started successfully");
    }
    
    void Update()
    {
        HandleInput();
    }
    
    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            //Debug.Log("=== MOUSE CLICK DETECTED ===");
            //Debug.Log($"Menu is showing: {isShowingPlacement}");
            
            Vector3 mousePosition = GetMouseWorldPosition();
            //Debug.Log($"Mouse world position: {mousePosition}");
            
            // If menu is open, check for UI elements first
            if (isShowingPlacement)
            {
                // Check for close button click using direct reference
                if (currentCloseButton != null && currentCloseButton.activeInHierarchy)
                {
                    Collider2D closeButtonCollider = currentCloseButton.GetComponent<Collider2D>();
                    if (closeButtonCollider != null && closeButtonCollider.OverlapPoint(mousePosition))
                    {
                        //Debug.Log("Clicked on close button!");
                        HidePlacementCircles();
                        return;
                    }
                }
                
                // Check for circle clicks using direct references
                foreach (GameObject circle in placementCircles)
                {
                    if (circle != null && circle.activeInHierarchy)
                    {
                        Collider2D circleCollider = circle.GetComponent<Collider2D>();
                        if (circleCollider != null && circleCollider.OverlapPoint(mousePosition))
                        {
                            //Debug.Log($"Clicked on circle: {circle.name}");
                            HandleTowerPlacement(circle);
                            return;
                        }
                    }
                }
                
                // If clicked outside UI elements, close the menu
                //Debug.Log("Clicked outside UI elements - closing menu");
                HidePlacementCircles();
                return;
            }
            
            // If menu is not open, check for tile selection
            Vector3Int cellPosition = tilemap.WorldToCell(mousePosition);
            Vector3 tileCenter = tilemap.GetCellCenterWorld(cellPosition);
            
            // Check if there's actually a tile at this cell
            TileBase tile = tilemap.GetTile(cellPosition);
            if (tile == null)
            {
                return;
            }
            
            // Use the actual tile center instead of snapped position
            Vector3 actualTileCenter = tileCenter;
            
            Collider2D tileCollider = Physics2D.OverlapPoint(actualTileCenter, tileLayerMask);
            
            if (tileCollider != null)
            {
                //Debug.Log($"Tile name: {tileCollider.name}");
                //Debug.Log($"Tile tag: {tileCollider.tag}");
                
                // Check if tower placement is allowed on this tile
                if (restrictTowerPlacement && !IsTilePlaceable(actualTileCenter))
                {
                    //Debug.Log($"Tower placement not allowed on tile at {actualTileCenter}");
                    return;
                }
                
                //Debug.Log($"Tile placement allowed - showing menu at {actualTileCenter}");
                ShowPlacementCircles(actualTileCenter);
            }
            else
            {
                //Debug.Log($"No tile collider found at snapped position - REJECTING CLICK");
            }
        }
        
        // Right click to cancel
        if (Input.GetMouseButtonDown(1))
        {
            //Debug.Log("Right click - hiding placement circles");
            HidePlacementCircles();
        }
    }
    
    void CreatePlacementCircles()
    {
        //Debug.Log($"Creating {numberOfPositions} placement circles...");
        
        for (int i = 0; i < numberOfPositions; i++)
        {
            GameObject circle = new GameObject($"PlacementCircle_{i}");
            circle.transform.position = Vector3.zero;
            circle.SetActive(false);
            
            // Add sprite renderer
            SpriteRenderer renderer = circle.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateCircleSprite();
            renderer.color = circleColor;
            renderer.sortingOrder = 10;
            
            // Add collider
            CircleCollider2D collider = circle.AddComponent<CircleCollider2D>();
            collider.radius = individualCircleSize * 1.2f; // Make collider slightly larger than visual
            collider.isTrigger = true;
            
            // Set scale
            circle.transform.localScale = Vector3.one * (individualCircleSize * 2.5f);
            
            // Force layer to Default (layer 0)
            circle.layer = 0;
            
            placementCircles.Add(circle);
            //Debug.Log($"Created placement circle {i}: {circle.name}, Collider: {collider != null}, Radius: {collider.radius}, Layer: {circle.layer}");
        }
        
        //Debug.Log($"Created {placementCircles.Count} placement circles total");
    }
    
    void ShowPlacementCircles(Vector3 tilePosition)
    {
        selectedTilePosition = tilePosition;
        isShowingPlacement = true;
        
        //Debug.Log($"Opening tower menu at {tilePosition}");
        
        // Create tile highlight
        CreateTileHighlight(tilePosition);
        
        // Create close button
        CreateCloseButton(tilePosition);
        
        // Show all circles
        for (int i = 0; i < numberOfPositions && i < placementCircles.Count; i++)
        {
            if (placementCircles[i] != null)
            {
                placementCircles[i].SetActive(true);
                
                // Position the circle
                float angle = (360f / numberOfPositions) * i;
                float radians = angle * Mathf.Deg2Rad;
                
                Vector3 offset = new Vector3(
                    Mathf.Cos(radians) * circleRadius,
                    Mathf.Sin(radians) * circleRadius,
                    0
                );
                
                placementCircles[i].transform.position = tilePosition + offset;
                
                // Verify collider
                Collider2D circleCollider = placementCircles[i].GetComponent<Collider2D>();
                //Debug.Log($"Circle {i} positioned at {placementCircles[i].transform.position}, Collider: {circleCollider != null}");
                
                // Add tower to first position
                if (i == 0)
                {
                    AddTowerToCircle(placementCircles[i]);
                }
            }
        }
        
        //Debug.Log($"Showing {numberOfPositions} circles around tile at {tilePosition}");
        //Debug.Log($"Close button active: {currentCloseButton != null && currentCloseButton.activeInHierarchy}");
        //Debug.Log($"Menu is now open: {isShowingPlacement}");
    }
    
    void HidePlacementCircles()
    {
        isShowingPlacement = false;
        
        foreach (GameObject circle in placementCircles)
        {
            if (circle != null)
            {
                circle.SetActive(false);
            }
        }
        
        RemoveTileHighlight();
        RemoveCloseButton();
        
        //Debug.Log("Hiding placement circles");
    }
    
    void CreateTileHighlight(Vector3 position)
    {
        RemoveTileHighlight();
        
        currentTileHighlight = new GameObject("TileHighlight");
        currentTileHighlight.transform.position = position;
        
        SpriteRenderer renderer = currentTileHighlight.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSquareSprite();
        renderer.color = selectedTileColor;
        renderer.sortingOrder = 5;
    }
    
    void RemoveTileHighlight()
    {
        if (currentTileHighlight != null)
        {
            Destroy(currentTileHighlight);
            currentTileHighlight = null;
        }
    }
    
    void CreateCloseButton(Vector3 position)
    {
        RemoveCloseButton();
        
        //Debug.Log($"Creating close button at position {position}");
        
        currentCloseButton = new GameObject("CloseButton");
        // Position the X button above the tile
        currentCloseButton.transform.position = position + Vector3.up * 0.8f;
        currentCloseButton.SetActive(true);
        
        SpriteRenderer renderer = currentCloseButton.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateXSprite();
        renderer.color = Color.red;
        renderer.sortingOrder = 20;
        
        // Make the X much bigger and more visible
        currentCloseButton.transform.localScale = Vector3.one * 1.0f;
        
        CircleCollider2D collider = currentCloseButton.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = true;
        
        // Force the button to be on Default layer (layer 0)
        currentCloseButton.layer = 0;
        
        //Debug.Log($"Close button created successfully! Active: {currentCloseButton.activeInHierarchy}, Position: {currentCloseButton.transform.position}");
        //Debug.Log($"Close button renderer: {renderer != null}, Sprite: {renderer.sprite != null}, Color: {renderer.color}");
        //Debug.Log($"Close button collider: {collider != null}, Radius: {collider.radius}, Layer: {currentCloseButton.layer}");
    }
    
    void RemoveCloseButton()
    {
        if (currentCloseButton != null)
        {
            Destroy(currentCloseButton);
            currentCloseButton = null;
        }
    }
    
    void AddTowerToCircle(GameObject circle)
    {
        // Create a child for the tower
        GameObject towerChild = new GameObject("Tower");
        towerChild.transform.SetParent(circle.transform);
        towerChild.transform.localPosition = Vector3.zero;
        towerChild.transform.localScale = Vector3.one * 0.5f; // Half size
        
        SpriteRenderer towerRenderer = towerChild.AddComponent<SpriteRenderer>();
        towerRenderer.sprite = CreateDefaultTowerIcon();
        towerRenderer.color = Color.white;
        towerRenderer.sortingOrder = 12;
        
        //Debug.Log("Tower added to circle");
    }
    
    void HandleTowerPlacement(GameObject circle)
    {
        //Debug.Log($"HandleTowerPlacement called for: {circle.name}");
        
        // Check if this circle has a tower (first circle should have tower)
        string circleName = circle.name;
        if (circleName.StartsWith("PlacementCircle_"))
        {
            string[] parts = circleName.Split('_');
            if (parts.Length >= 2 && int.TryParse(parts[1], out int circleIndex))
            {
                //Debug.Log($"Circle index: {circleIndex}");
                
                // Only position 0 has a tower
                if (circleIndex == 0)
                {
                    //Debug.Log("Placing tower!");
                    
                    GameObject newTower;
                    
                    // Adjust position to center tower on tile
                    Vector3 towerPosition = selectedTilePosition + Vector3.up * 0.5f;
                    
                    if (towerPrefab != null)
                    {
                        //Debug.Log($"Using tower prefab: {towerPrefab.name}");
                        newTower = Instantiate(towerPrefab, towerPosition, Quaternion.identity);
                        //Debug.Log($"Instantiated tower: {newTower.name}");
                    }
                    else
                    {
                        //Debug.Log("No tower prefab assigned, creating dynamic tower");
                        // Create a simple tower dynamically
                        newTower = CreateSimpleTower();
                        newTower.transform.position = towerPosition;
                    }
                    
                    newTower.name = "Tower_" + System.DateTime.Now.Ticks;
                    
                    // Ensure the tower has the Tower script
                    Tower towerScript = newTower.GetComponent<Tower>();
                    if (towerScript == null)
                    {
                        //Debug.Log("Adding Tower script to tower");
                        towerScript = newTower.AddComponent<Tower>();
                    }
                    
                    // Assign BoltTurret TowerType specifically
                    #if UNITY_EDITOR
                    TowerType boltTurret = UnityEditor.AssetDatabase.LoadAssetAtPath<TowerType>("Assets/TowerTypes/BoltTurret.asset");
                    if (boltTurret != null)
                    {
                        towerScript.towerType = boltTurret;
                    }
                    #endif
                    
                    // Check for SpriteRenderer
                    SpriteRenderer spriteRenderer = newTower.GetComponent<SpriteRenderer>();
                    if (spriteRenderer == null)
                    {
                        //Debug.LogWarning("Tower has no SpriteRenderer - it may not be visible!");
                    }
                    else
                    {
                        //Debug.Log($"Tower has SpriteRenderer: {(spriteRenderer.sprite != null ? spriteRenderer.sprite.name : "No sprite")}");
                    }
                    
                    // Add to parent
                    GameObject towersParent = GameObject.Find("Towers");
                    if (towersParent == null)
                    {
                        towersParent = new GameObject("Towers");
                        //Debug.Log("Created Towers parent object");
                    }
                    newTower.transform.SetParent(towersParent.transform);
                    
                    //Debug.Log($"Tower placed at {selectedTilePosition}");
                    //Debug.Log($"Tower active in hierarchy: {newTower.activeInHierarchy}");
                }
                else
                {
                    //Debug.Log($"Circle {circleIndex} has no tower");
                }
            }
        }
        
        HidePlacementCircles();
    }
    
    Sprite CreateCircleSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        Vector2 center = new Vector2(16, 16);
        float radius = 14f;
        
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance <= radius)
                {
                    pixels[y * 32 + x] = Color.white;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    Sprite CreateXSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        // Create a simple, thick X
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                // Main diagonal lines with thickness
                if (x == y || x == (31 - y))
                {
                    pixels[y * 32 + x] = Color.white;
                }
                // Add thickness to the lines
                else if (x == y + 1 || x == y - 1 || x == (31 - y) + 1 || x == (31 - y) - 1)
                {
                    pixels[y * 32 + x] = Color.white;
                }
                // Add more thickness
                else if (x == y + 2 || x == y - 2 || x == (31 - y) + 2 || x == (31 - y) - 2)
                {
                    pixels[y * 32 + x] = Color.white;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        //Debug.Log($"X sprite created: {sprite != null}");
        return sprite;
    }
    
    Sprite CreateDefaultTowerIcon()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                if (y >= 16 && y <= 28 && x >= 8 && x <= 24)
                {
                    pixels[y * 32 + x] = Color.gray;
                }
                else if (y >= 8 && y <= 16 && x >= 12 && x <= 20)
                {
                    int centerX = 16;
                    int distanceFromCenter = Mathf.Abs(x - centerX);
                    int maxDistance = 8 - (y - 8);
                    if (distanceFromCenter <= maxDistance)
                    {
                        pixels[y * 32 + x] = Color.blue;
                    }
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    GameObject CreateSimpleTower()
    {
        // Create a simple tower GameObject
        GameObject tower = new GameObject("SimpleTower");
        
        // Add visual representation
        SpriteRenderer renderer = tower.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateTowerSprite();
        renderer.color = Color.white;
        renderer.sortingOrder = 8;
        
        // Add collider
        CircleCollider2D collider = tower.AddComponent<CircleCollider2D>();
        collider.radius = 0.3f;
        collider.isTrigger = true;
        
        // Add Tower script
        Tower towerScript = tower.AddComponent<Tower>();
        
        // Set tower properties
        towerScript.enemyLayerMask = 1; // Default layer
        // Note: range, fireRate, damage, projectileSpeed now come from TowerType
        
        //Debug.Log("Created simple tower with Tower script");
        return tower;
    }
    
    Sprite CreateTowerSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        // Create a simple tower shape (base + turret)
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                // Base (bottom half)
                if (y >= 0 && y <= 16 && x >= 8 && x <= 24)
                {
                    pixels[y * 32 + x] = Color.gray;
                }
                // Turret (top half)
                else if (y >= 12 && y <= 24 && x >= 12 && x <= 20)
                {
                    pixels[y * 32 + x] = Color.blue;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(mousePos);
    }
    
    Vector3 SnapToGrid(Vector3 worldPosition)
    {
        Vector3 snappedPosition = worldPosition;
        // Snap to tile centers (0.5 unit grid for tiles positioned at half-units)
        snappedPosition.x = Mathf.Round(snappedPosition.x * 2) * 0.5f;
        snappedPosition.y = Mathf.Round(snappedPosition.y * 2) * 0.5f;
        snappedPosition.z = 0;
        return snappedPosition;
    }

    bool IsTilePlaceable(Vector3 tilePosition)
    {
        Vector3Int cellPosition = tilemap.WorldToCell(tilePosition);
        TileBase tile = tilemap.GetTile(cellPosition);

        if (tile == null)
        {
            //Debug.Log($"No tile at position {tilePosition}");
            return false;
        }

        string tileName = tile.name.ToLower();
        //Debug.Log($"Checking tile at {tilePosition}: {tile.name}");
        //Debug.Log($"Tile name lowercase: {tileName}");
        
        // Check if tile is explicitly blocked
        foreach (string blockedType in blockedTileTypes)
        {
            string blockedTypeLower = blockedType.ToLower();
            if (tileName.Contains(blockedTypeLower))
            {
                //Debug.Log($"Tile {tile.name} at {tilePosition} is blocked (contains '{blockedType}')");
                return false;
            }
        }
        
        // Check if tile is explicitly allowed
        foreach (string allowedType in allowedTileTypes)
        {
            string allowedTypeLower = allowedType.ToLower();
            if (tileName.Contains(allowedTypeLower))
            {
                //Debug.Log($"Tile {tile.name} at {tilePosition} is allowed (contains '{allowedType}')");
                return true;
            }
        }
        
        // Default behavior: allow placement if no restrictions are set
        //Debug.Log($"Tile {tile.name} at {tilePosition} - no specific rules, defaulting to allowed");
        return true;
    }
} 