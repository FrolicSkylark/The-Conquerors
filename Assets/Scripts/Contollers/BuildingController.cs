using UnityEngine;
using UnityEngine.InputSystem;
using TheConquerors.Client.Data;

public class BuildingController : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private static Camera mainCamera;

    private static GameObject currentBuilding;
    public static bool isDraggingBuilding;
    private static bool canPlace;
    private static Vector3 lastValidPosition;
    private static int buildingID;

    public void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    public static void SetCurrentBuildingID(int k)
    {
        buildingID = k;
    }

    private void Update()
    {
        if (isDraggingBuilding && currentBuilding != null)
        {
            UpdateBuildingPosition();
            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) FinishBuildingDrag();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) CancelBuildingDrag();
        }
    }

    public static void BeginBuildingDrag(GameObject selectedBuilding)
    {
        if (selectedBuilding == null)
        {
            Debug.LogWarning("Selected building is null.");
            return;
        }

        if (currentBuilding != null)
        {
            Destroy(currentBuilding);
        }

        BuildingsUI.ToggleMenu();
        currentBuilding = Instantiate(selectedBuilding);
        isDraggingBuilding = true;
        SetBuildingCollidersEnabled(currentBuilding, false);

        BuildingsUI.SetBuildingSorting(currentBuilding, "Buildings", 9);

        UpdateBuildingPosition();
    }

    public static void FinishBuildingDrag()
    {
        if (!isDraggingBuilding || currentBuilding == null)
        {
            return;
        }

        UpdateBuildingPosition();

        if (canPlace)
        {
            currentBuilding.transform.position = lastValidPosition;
            SetBuildingCollidersEnabled(currentBuilding, true);

            currentBuilding = null;
            isDraggingBuilding = false;
        }
        else
        {
            CancelBuildingDrag();
        }
    }

    public static void CancelBuildingDrag()
    {
        if (currentBuilding != null)
        {
            Destroy(currentBuilding);
        }

        currentBuilding = null;
        isDraggingBuilding = false;
        canPlace = false;
    }

    public static void UpdateBuildingPosition()
    {
        canPlace = false;

        if (currentBuilding == null) return;
        if (mainCamera == null) return;
        if (Mouse.current == null) return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                mouseScreenPosition.x,
                mouseScreenPosition.y,
                Mathf.Abs(mainCamera.transform.position.z)
            )
        );

        mouseWorldPosition.z = 0f;
        lastValidPosition = SnapToGrid(mouseWorldPosition);
        currentBuilding.transform.position = lastValidPosition;
        if (IsValidPlacement(lastValidPosition)) canPlace = true;
        else canPlace = false;
    }

    public static Vector3 SnapToGrid(Vector3 position)
    {
        if (ClientGameConstants.TILE_SIZE <= 0) return position;
        position.x = Mathf.Round(position.x / ClientGameConstants.TILE_SIZE) * ClientGameConstants.TILE_SIZE;
        position.y = Mathf.Round(position.y / ClientGameConstants.TILE_SIZE) * ClientGameConstants.TILE_SIZE;
        position.z = 0f;
        return position;
    }

    public static bool IsValidPlacement(Vector3 position)
    {
        float minX = 0;
        float maxX = MapController.MapWorldWidth * ClientGameConstants.TILE_SIZE;
        float minY = -MapController.MapWorldHeight * ClientGameConstants.TILE_SIZE;
        float maxY = 0;

        if (position.x < minX || position.x > maxX || position.y < minY || position.y > maxY) return false;

        if (MapController.GetTile((int)(position.x / ClientGameConstants.TILE_SIZE), (int)(-position.y / ClientGameConstants.TILE_SIZE)) is char tile)
        {
            // TODO: Reference resource for building's valid placements
            if (GameData.buildingDataMap[buildingID].invalidTile.Contains(tile))
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        Collider2D hit = Physics2D.OverlapBox(position, new Vector2(ClientGameConstants.TILE_SIZE * 0.9f, ClientGameConstants.TILE_SIZE * 0.9f), 0);
        if (hit != null)
        {
            return false;
        }

        return true;
    }

    public static void SetBuildingCollidersEnabled(GameObject obj, bool enabled)
    {
        if (obj == null)
        {
            return;
        }

        Collider2D[] colliders = obj.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = enabled;
        }
    }
}