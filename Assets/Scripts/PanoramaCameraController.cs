using UnityEngine;
using UnityEngine.InputSystem;

public class PanoramaCameraController : MonoBehaviour
{
    [Header("Mouse Look Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxUpAngle = 90f;
    [SerializeField] private float maxDownAngle = 90f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minFOV = 15f;
    [SerializeField] private float maxFOV = 90f;

    private float rotationX = 0f;
    private float rotationY = 0f;
    private Camera cam;
    private Mouse mouse;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }

        mouse = Mouse.current;
        if (mouse != null)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void Update()
    {
        if (mouse == null)
        {
            mouse = Mouse.current;
            return;
        }

        HandleMouseLook();
        HandleZoom();

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void HandleMouseLook()
    {
        Vector2 mouseDelta = mouse.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity * 0.01f;
        float mouseY = mouseDelta.y * mouseSensitivity * 0.01f;

        rotationY += mouseX;
        rotationX -= mouseY;

        rotationX = Mathf.Clamp(rotationX, -maxUpAngle, maxDownAngle);
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }

    private void HandleZoom()
    {
        float scrollInput = mouse.scroll.ReadValue().y;

        if (scrollInput != 0f)
        {
            cam.fieldOfView -= (scrollInput / 120f) * zoomSpeed;
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFOV, maxFOV);
        }
    }
}