using UnityEngine;
using ModTool.Interface;

public class CameraController : ModBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float fastMoveSpeed = 10f;
    public float smoothing = 5f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 2f;
    public bool invertY = false;
    public float minYAngle = -90f;
    public float maxYAngle = 90f;

    private Vector3 targetPosition;
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // Initialize target position to current position
        targetPosition = transform.position;

        // Initialize rotation based on current camera orientation
        Vector3 currentRotation = transform.eulerAngles;
        rotationY = currentRotation.y;
        rotationX = currentRotation.x;

        // Lock and hide cursor for better camera control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();

        // Press Escape to unlock cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Click to re-lock cursor
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void HandleMouseLook()
    {
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Apply invert Y if enabled
        if (invertY)
        {
            mouseY = -mouseY;
        }

        // Calculate rotation
        rotationY += mouseX;
        rotationX -= mouseY;

        // Clamp vertical rotation
        rotationX = Mathf.Clamp(rotationX, minYAngle, maxYAngle);

        // Apply rotation to camera
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right arrows
        float vertical = Input.GetAxis("Vertical");     // W/S or Up/Down arrows

        // Check if shift is held for faster movement
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? fastMoveSpeed : moveSpeed;

        // Calculate movement direction relative to camera orientation
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        // Remove vertical component to keep movement on horizontal plane
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // Calculate desired movement
        Vector3 desiredMove = (forward * vertical + right * horizontal) * currentSpeed;

        // Handle up/down movement with Q and E keys
        if (Input.GetKey(KeyCode.E))
        {
            desiredMove += Vector3.up * currentSpeed;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            desiredMove += Vector3.down * currentSpeed;
        }

        // Update target position
        targetPosition += desiredMove * Time.deltaTime;

        // Smoothly interpolate to target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothing);
    }
}
