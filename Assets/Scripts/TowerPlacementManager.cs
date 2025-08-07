using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacementManager : MonoBehaviour
{
    [Header("Tower Placement Settings")]
    public GameObject towerPrefab;
    public LayerMask gridLayerMask = 1;
    public LayerMask obstacleLayerMask = 1;
    
    [Header("Visual Feedback")]
    public Material validPlacementMaterial;
    public Material invalidPlacementMaterial;
    public Material previewMaterial;
    
    [Header("Grid Settings")]
    public float gridSize = 1f;
    public Vector2 gridOffset = Vector2.zero;
    
    private Camera mainCamera;
    private GameObject previewTower;
    private SpriteRenderer previewRenderer;
    private bool isPlacing = false;
    private bool canPlace = false;
    
    // Input System
    private PlayerInput playerInput;
    private InputAction placeAction;
    private InputAction cancelAction;
    
    void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        // Set up input system
        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            playerInput = gameObject.AddComponent<PlayerInput>();
            playerInput.actions = Resources.Load<InputActionAsset>("InputSystem_Actions");
        }
        
        // Try to get actions, but fall back to legacy input if needed
        try
        {
            placeAction = playerInput.actions["Attack"];
            cancelAction = playerInput.actions["Crouch"];
        }
        catch
        {

            placeAction = null;
            cancelAction = null;
        }
    }
    
    void Start()
    {
        CreatePreviewTower();
    }
    
    void OnEnable()
    {
        if (placeAction != null)
            placeAction.performed += OnPlaceTower;
        if (cancelAction != null)
            cancelAction.performed += OnCancelPlacement;
    }
    
    void OnDisable()
    {
        if (placeAction != null)
            placeAction.performed -= OnPlaceTower;
        if (cancelAction != null)
            cancelAction.performed -= OnCancelPlacement;
    }
    
    public void StartTowerPlacement()
    {
        isPlacing = true;
        previewTower.SetActive(true);

    }
    
    public void StopTowerPlacement()
    {
        isPlacing = false;
        previewTower.SetActive(false);

    }
    
    private void CreatePreviewTower()
    {
        if (towerPrefab == null)
        {

            return;
        }
        
        previewTower = Instantiate(towerPrefab);
        previewTower.name = "TowerPreview";
        
        // Set up preview components
        previewRenderer = previewTower.GetComponent<SpriteRenderer>();
        if (previewRenderer != null)
        {
            previewRenderer.material = previewMaterial;
            Color previewColor = previewRenderer.color;
            previewColor.a = 0.7f;
            previewRenderer.color = previewColor;
        }
        
        // Disable any scripts on the preview
        MonoBehaviour[] scripts = previewTower.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            script.enabled = false;
        }
        
        // Disable colliders on preview
        Collider2D[] colliders = previewTower.GetComponents<Collider2D>();
        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }
        
        previewTower.SetActive(false);
    }
    
    private void UpdateTowerPlacement()
    {
        Vector3 mousePosition = GetMouseWorldPosition();
        Vector3 snappedPosition = SnapToGrid(mousePosition);
        
        previewTower.transform.position = snappedPosition;
        
        // Check if placement is valid
        canPlace = IsValidPlacement(snappedPosition);
        
        // Update visual feedback
        if (previewRenderer != null)
        {
            previewRenderer.material = canPlace ? validPlacementMaterial : invalidPlacementMaterial;
        }
    }
    
    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(mousePos);
    }
    
    private Vector3 SnapToGrid(Vector3 worldPosition)
    {
        Vector3 snappedPosition = worldPosition;
        // Your grid tiles are positioned at half-unit offsets
        // So we need to snap to 0.5 unit intervals
        snappedPosition.x = Mathf.Round(snappedPosition.x * 2) * 0.5f;
        snappedPosition.y = Mathf.Round(snappedPosition.y * 2) * 0.5f;
        snappedPosition.z = 0;
        return snappedPosition;
    }
    
    private bool IsValidPlacement(Vector3 position)
    {
        // Check if position is within grid bounds
        if (!IsWithinGridBounds(position))
            return false;
        
        // Check if there's already a tower at this position
        Collider2D existingTower = Physics2D.OverlapPoint(position, obstacleLayerMask);
        if (existingTower != null)
            return false;
        
        // Check if the grid cell is valid for placement
        Collider2D gridCell = Physics2D.OverlapPoint(position, gridLayerMask);
        if (gridCell == null)
            return false;
        
        return true;
    }
    
    private bool IsWithinGridBounds(Vector3 position)
    {
        // Check if position is within your tilemap bounds
        // Based on your grid layout, adjust these bounds as needed
        return position.x >= -15 && position.x <= 15 && 
               position.y >= -15 && position.y <= 15;
    }
    
    private void OnPlaceTower(InputAction.CallbackContext context)
    {
        if (!isPlacing || !canPlace)
            return;
        
        PlaceTower();
    }
    
    private void OnCancelPlacement(InputAction.CallbackContext context)
    {
        if (isPlacing)
        {
            StopTowerPlacement();
        }
    }
    
    private void PlaceTower()
    {
        Vector3 placementPosition = previewTower.transform.position;
        
        // Create the actual tower
        GameObject newTower = Instantiate(towerPrefab, placementPosition, Quaternion.identity);
        newTower.name = "Tower_" + System.DateTime.Now.Ticks;
        
        // Add tower to a parent object for organization
        GameObject towersParent = GameObject.Find("Towers");
        if (towersParent == null)
        {
            towersParent = new GameObject("Towers");
        }
        newTower.transform.SetParent(towersParent.transform);
        

        
        // Stop placement mode
        StopTowerPlacement();
    }
    
    // Public method to be called from UI buttons
    public void OnTowerButtonClicked()
    {
        if (isPlacing)
        {
            StopTowerPlacement();
        }
        else
        {
            StartTowerPlacement();
        }
    }
    
    // Simple way to start placement for testing
    void Update()
    {
        // Start placement with T key for testing
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (!isPlacing)
            {
                StartTowerPlacement();
    
            }
        }
        
        if (isPlacing)
        {
            UpdateTowerPlacement();
            
            // Legacy input fallback
            if (placeAction == null)
            {
                if (Input.GetMouseButtonDown(0)) // Left click
                {
                    OnPlaceTower(new InputAction.CallbackContext());
                }
                if (Input.GetKeyDown(KeyCode.C)) // C key
                {
                    OnCancelPlacement(new InputAction.CallbackContext());
                }
            }
        }
    }
} 