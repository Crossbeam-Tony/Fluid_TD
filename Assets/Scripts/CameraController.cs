using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Movement")]
    public float panSpeed = 20f;
    public float panBorderThickness = 10f;
    public Vector2 panLimit = new Vector2(50f, 50f); // Much larger bounds for your grid
    
    [Header("Camera Zoom")]
    public float zoomSpeed = 4f;
    public float minZoom = 2f;
    public float maxZoom = 10f;
    public float currentZoom = 5f;
    
    [Header("Input Settings")]
    public bool useEdgeScrolling = true;
    public bool useWASD = true;
    public bool useArrowKeys = true;
    
    private Camera cam;
    private Vector3 initialPosition;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }
        
        initialPosition = transform.position;
        currentZoom = cam.orthographicSize;
    }
    
    void Update()
    {
        HandlePanning();
        HandleZooming();
    }
    
    void HandlePanning()
    {
        Vector3 pos = transform.position;
        
        // Edge scrolling
        if (useEdgeScrolling)
        {
            if (Input.mousePosition.y >= Screen.height - panBorderThickness)
            {
                pos.y += panSpeed * Time.deltaTime;
            }
            if (Input.mousePosition.y <= panBorderThickness)
            {
                pos.y -= panSpeed * Time.deltaTime;
            }
            if (Input.mousePosition.x >= Screen.width - panBorderThickness)
            {
                pos.x += panSpeed * Time.deltaTime;
            }
            if (Input.mousePosition.x <= panBorderThickness)
            {
                pos.x -= panSpeed * Time.deltaTime;
            }
        }
        
        // WASD keys
        if (useWASD)
        {
            if (Input.GetKey(KeyCode.W))
            {
                pos.y += panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.S))
            {
                pos.y -= panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.D))
            {
                pos.x += panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.A))
            {
                pos.x -= panSpeed * Time.deltaTime;
            }
        }
        
        // Arrow keys
        if (useArrowKeys)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                pos.y += panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                pos.y -= panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                pos.x += panSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                pos.x -= panSpeed * Time.deltaTime;
            }
        }
        
        // Clamp position within limits
        pos.x = Mathf.Clamp(pos.x, -panLimit.x, panLimit.x);
        pos.y = Mathf.Clamp(pos.y, -panLimit.y, panLimit.y);
        
        transform.position = pos;
    }
    
    void HandleZooming()
    {
        // Mouse wheel zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            cam.orthographicSize = currentZoom;
        }
        
        // Plus/Minus keys for zoom
        if (Input.GetKey(KeyCode.Plus) || Input.GetKey(KeyCode.KeypadPlus))
        {
            currentZoom -= zoomSpeed * Time.deltaTime;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            cam.orthographicSize = currentZoom;
        }
        if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
        {
            currentZoom += zoomSpeed * Time.deltaTime;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            cam.orthographicSize = currentZoom;
        }
    }
    
    // Public methods for external control
    public void SetZoom(float zoom)
    {
        currentZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        cam.orthographicSize = currentZoom;
    }
    
    public void ResetCamera()
    {
        transform.position = initialPosition;
        currentZoom = 5f;
        cam.orthographicSize = currentZoom;
    }
    
    public void FocusOnPosition(Vector3 position)
    {
        Vector3 newPos = new Vector3(position.x, position.y, transform.position.z);
        newPos.x = Mathf.Clamp(newPos.x, -panLimit.x, panLimit.x);
        newPos.y = Mathf.Clamp(newPos.y, -panLimit.y, panLimit.y);
        transform.position = newPos;
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw camera bounds
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(panLimit.x * 2, panLimit.y * 2, 1));
    }
} 