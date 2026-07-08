using UnityEngine;
using UnityEngine.InputSystem;
using TheConquerors.Client.Data;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using NUnit.Framework;

public class BuildingController : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private static Camera mainCamera;

    private static GameObject currentBuilding;
    private static BuildingData buildingData;
    public static bool isDraggingBuilding;
    private static bool canPlace;
    private static Vector3 lastValidPosition;
    private static Retcode popupReason = Retcode.Success;

    void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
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

    public static void BeginBuildingDrag(uint buildingId)
    {
        buildingData = GameData.buildingDataMap[buildingId];
        if (buildingData == null) return;

        GameObject selectedBuilding = Resources.Load<GameObject>(buildingData.prefabPath);

        if (selectedBuilding == null)
        {
            Debug.LogWarning("Selected building is null.");
            return;
        }

        if (currentBuilding != null) Destroy(currentBuilding);

        BuildingUI.ToggleMenu();

        currentBuilding = Instantiate(selectedBuilding);
        SetBuildingColliderEnabled(currentBuilding, false);
        SpriteRenderer sr = currentBuilding.GetComponent<SpriteRenderer>();
        UnityEngine.Vector2 spriteSize = sr.sprite.bounds.size;
        currentBuilding.transform.localScale = new Vector3(
            buildingData.dimensions[0] / spriteSize.x,
            buildingData.dimensions[1] / spriteSize.y,
            1f
        );
        BuildingUI.SetBuildingSorting(currentBuilding, "Building", 10);

        isDraggingBuilding = true;
        UpdateBuildingPosition();
    }

    public static void FinishBuildingDrag()
    {
        if (!isDraggingBuilding || currentBuilding == null) return;

        UpdateBuildingPosition();

        if (canPlace)
        {
            currentBuilding.transform.position = lastValidPosition;
            Destroy(currentBuilding);

            GameClientManager.client.SendPacket(new PlaceBuildingReq
            {
                BuildingId = buildingData.id,
                Pos = Position2D.FromUnityVector(lastValidPosition).ToProtoVector()
            });

            currentBuilding = null;
            isDraggingBuilding = false;
        }
        else
        {
            Debug.Log("Building Placement is invalid!");
            PopUpManager.Instance.ShowWarning(popupReason);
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

        UnityEngine.Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                mouseScreenPosition.x,
                mouseScreenPosition.y,
                Mathf.Abs(mainCamera.transform.position.z)
            )
        );

        mouseWorldPosition.z = 0f;
        lastValidPosition = SnapToGrid(mouseWorldPosition, buildingData.dimensions[0], buildingData.dimensions[1]);
        currentBuilding.transform.position = lastValidPosition;
        SpriteRenderer sr = currentBuilding.GetComponent<SpriteRenderer>();
        Color color = sr.color;

        if (IsValidPlacement(lastValidPosition, out popupReason))
        {
            color.a = 1f;
            sr.color = color;
            canPlace = true;
        }
        else
        {
            color.a = 0.5f;
            sr.color = color;
            canPlace = false;
        }
    }
    private static void SetBuildingColliderEnabled(GameObject obj, bool enabled)
    {
        if (obj == null) return;

        Collider2D[] colliders = obj.GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D col in colliders)
        {
            col.enabled = enabled;
        }
    }

    public static Vector3 SnapToGrid(Vector3 position, int sizeX, int sizeY)
    {
        float tileSize = ClientGameConstants.TILE_SIZE;
        if (tileSize <= 0) return position;

        bool evenX = sizeX % 2 == 0;
        bool evenY = sizeY % 2 == 0;

        if (evenX)
            position.x = Mathf.Floor(position.x / tileSize) * tileSize + tileSize * 0.5f;
        else
            position.x = Mathf.Round(position.x / tileSize) * tileSize;

        if (evenY)
            position.y = Mathf.Ceil(position.y / tileSize) * tileSize - tileSize * 0.5f;
        else
            position.y = Mathf.Round(position.y / tileSize) * tileSize;

        position.z = 0f;
        return position;
    }

    public static bool IsValidPlacement(Vector3 position, out Retcode failReason)
    {
        failReason = Retcode.Success;

        int width = buildingData.dimensions[0];
        int height = buildingData.dimensions[1];

        int anchorX = Mathf.RoundToInt(position.x / ClientGameConstants.TILE_SIZE);
        int anchorY = Mathf.RoundToInt(Mathf.Abs(position.y) / ClientGameConstants.TILE_SIZE);

        bool hasResourceTile = false;

        BuildingFootprintUtils.GetFootprintBounds(
            anchorX,
            anchorY,
            width,
            height,
            out int minX,
            out int maxX,
            out int minY,
            out int maxY
        );

        if (minX < 0 || minY < 0 || maxX >= MapController.mapWorldWidth || maxY >= MapController.mapWorldHeight)
        {
            failReason = Retcode.InvalidPlacementBounds;
            return false;
        }

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                TileData tileData = MapController.GetTileData(x, y);

                if (tileData == null)
                {
                    failReason = Retcode.InvalidPlacementBounds;
                    return false;
                }

                if (tileData.blockedByBuilding)
                {
                    failReason = Retcode.InvalidPlacementOverlap;
                    return false;
                }

                if (!buildingData.terrainType.isValidPosition(tileData))
                {
                    failReason = Retcode.InvalidPlacementTerrain;
                    return false;
                }

                if (tileData.symbol == 'C') hasResourceTile = true;
            }
        }

        if (buildingData.buildingType == BuildingType.RESOURCE && !hasResourceTile)
        {
            failReason = Retcode.InvalidPlacementTerrain;
            return false;
        }

        return true;
    }

    public static class BuildingFootprintUtils
    {
        public static void GetFootprintBounds(int anchorX, int anchorY, int width, int height,
            out int minX, out int maxX, out int minY, out int maxY)
        {
            int minOffsetX = -((width - 1) / 2);
            int maxOffsetX = width / 2;

            int minOffsetY = -((height - 1) / 2);
            int maxOffsetY = height / 2;

            minX = anchorX + minOffsetX;
            maxX = anchorX + maxOffsetX;
            minY = anchorY + minOffsetY;
            maxY = anchorY + maxOffsetY;
        }
    }

    // public static bool IsValidPlacement(Vector3 position)
    // {
    //     int radiusX = buildingData.dimensions[0] / 2;
    //     int radiusY = buildingData.dimensions[1] / 2;
    //     int minX = Mathf.FloorToInt(position.x) - radiusX;
    //     int maxX = Mathf.FloorToInt(position.x) + radiusX;
    //     int minY = -(Mathf.FloorToInt(position.y) + radiusY);
    //     int maxY = -(Mathf.FloorToInt(position.y) - radiusY);

    //     if (minX < 0 || minY < 0 || maxX > MapController.mapWorldWidth || maxY > MapController.mapWorldHeight) return false;

    //     for (int i = minX; i <= maxX; i++)
    //     {
    //         for (int j = minY; j <= maxY; j++)
    //         {
    //             TileData tileData = MapController.GetTileData(i, j);
    //             if (tileData == null || tileData.blockedByBuilding || !buildingData.terrainType.isValidPosition(tileData)) return false;
    //         }
    //     }
    //     return true;
    // }
}