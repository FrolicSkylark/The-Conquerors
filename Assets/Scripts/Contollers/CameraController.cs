using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [Header("Movement")]
    public float panSpeed;
    public float fastPan;

    [Header("Zoom")]
    public float zoomSpeed;
    public float minZoom;
    public float maxZoom;

    private Camera cam;

    private void Awake()
    {
        Instance = this;

        cam = GetComponent<Camera>();

        panSpeed = ClientGameConstants.PAN_SPEED;
        zoomSpeed = ClientGameConstants.ZOOM_SPEED;
        minZoom = ClientGameConstants.MIN_ZOOM;
        maxZoom = ClientGameConstants.MAX_ZOOM;
        fastPan = ClientGameConstants.FAST_PAN;

    }

    private void LateUpdate()
    {
        HandleZoom();
        HandleMovement();
        HandleClamping();
    }

    private void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0)
        {
            cam.orthographicSize -= scroll * zoomSpeed * Time.deltaTime * 0.1f;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void HandleMovement()
    {
        Vector3 movement = Vector3.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) movement.y += 1;
            if (Keyboard.current.sKey.isPressed) movement.y -= 1;
            if (Keyboard.current.aKey.isPressed) movement.x -= 1;
            if (Keyboard.current.dKey.isPressed) movement.x += 1;
            if (Keyboard.current.shiftKey.isPressed) panSpeed = fastPan;
            if (Keyboard.current.shiftKey.wasReleasedThisFrame) panSpeed = ClientGameConstants.PAN_SPEED;
        }

        transform.position += movement.normalized * panSpeed * Time.deltaTime;
    }

    private void HandleClamping()
    {
        if (MapController.mapWorldWidth <= 0) return;
        float minX = 0f;
        float maxX = (MapController.mapWorldWidth - 1) * ClientGameConstants.TILE_SIZE;
        float minY = (1 - MapController.mapWorldHeight) * ClientGameConstants.TILE_SIZE;
        float maxY = 0f;
        if (maxX < minX) maxX = minX = MapController.mapWorldWidth / 2f;
        if (maxY < minY) maxY = minY = -MapController.mapWorldHeight / 2f;
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    public static void MoveCameraTo(Vector2 targetPosition)
    {
        if (Instance == null) return;
        Instance.transform.position = new Vector3(targetPosition.x, targetPosition.y, Instance.transform.position.z);
        Instance.HandleClamping();
    }
}