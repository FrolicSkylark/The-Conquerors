using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Movement")]
    public float panSpeed = 15f;

    [Header("Zoom")]
    public float zoomSpeed = 100f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    [Header("Map Boundaries")]
    public MapGenerator mapGenerator;

    private Camera cam;
    public float OutofBoundsBuffer = 5f;

    private void Awake()
    {
        cam = GetComponent<Camera>();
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
            if (Keyboard.current.wKey.isPressed)
                movement.y += 1;

            if (Keyboard.current.sKey.isPressed)
                movement.y -= 1;

            if (Keyboard.current.aKey.isPressed)
                movement.x -= 1;

            if (Keyboard.current.dKey.isPressed)
                movement.x += 1;
        }
        transform.position += movement.normalized * panSpeed * Time.deltaTime;
    }

    private void HandleClamping()
    {
        if (mapGenerator == null || mapGenerator.MapWorldWidth <= 0) return;
        float minX = 0f;
        float maxX = (mapGenerator.MapWorldWidth - 1) * mapGenerator.tileSize;
        float minY = (1 - mapGenerator.MapWorldHeight) * mapGenerator.tileSize;
        float maxY = 0f;
        if (maxX < minX) maxX = minX = mapGenerator.MapWorldWidth / 2f;
        if (maxY < minY) maxY = minY = -mapGenerator.MapWorldHeight / 2f;
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
