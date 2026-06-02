using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class BuildingsUI : MonoBehaviour
{

    [Header("UI")]
    public UIDocument uiDocument;

    [SerializeField] private string buildingButtonContainer = "BuildingButtons";

    [System.Serializable]
    public class Building
    {
        public string name;
        public GameObject prefab;
    }

    [Header("Buildings")]
    public List<Building> buildings = new List<Building>();

    [Header("Placement")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float gridSize = 2f;

    [Header("Map Boundaries")]
    public MapGenerator mapGenerator;

    private GameObject currentBuilding;
    public bool isDraggingBuilding;
    private bool canPlace;
    private Vector3 lastValidPosition;
    public List<char> invalidTiles = new List<char> { ' ', 'W' };

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Start()
    {
        CreateBuildingButtons();
    }

    private void Update()
    {
        if (isDraggingBuilding && currentBuilding != null)
        {
            UpdateBuildingPosition();

            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
            {
                FinishBuildingDrag();
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CancelBuildingDrag();
            }
        }
    }


    private void CreateBuildingButtons()
    {
        if (uiDocument == null)
        {
            Debug.LogError("UIDocument is not assigned.", this);
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        VisualElement buttonContainer = root.Q<VisualElement>(buildingButtonContainer);

        if (buttonContainer == null)
        {
            Debug.LogError("Could not find a VisualElement named '" + buildingButtonContainer + "'.", this);
            return;
        }

        buttonContainer.Clear();

        for (int i = 0; i < buildings.Count; i++)
        {
            Building buildingData = buildings[i];

            Button newButton = new Button();
            newButton.text = "";
            if (buildingData != null && buildingData.prefab != null)
            {
                //For making button
                SpriteRenderer sr = buildingData.prefab.GetComponentInChildren<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    newButton.style.backgroundImage = new StyleBackground(sr.sprite);
                    newButton.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));

                    float spriteWidth = sr.sprite.rect.width;
                    float spriteHeight = sr.sprite.rect.height;
                    float uiScale = 1f; //Button Size
                    newButton.style.width = spriteWidth * uiScale;
                    newButton.style.height = spriteHeight * uiScale;
                    newButton.style.marginLeft = 10;
                    newButton.style.marginRight = 10;
                    newButton.style.marginTop = 10;
                    newButton.style.marginBottom = 10;
                    newButton.style.position = Position.Relative;
                }
                else
                {
                    Debug.LogWarning($"Prefab for {buildingData.name} is missing a SpriteRenderer!");
                }
            }

            newButton.RegisterCallback<PointerDownEvent>(evt =>
            {
                //left mouse button
                if (evt.button != 0)
                {
                    return;
                }

                BeginBuildingDrag(buildingData);

                // Set pointer to stay at button until release
                newButton.CapturePointer(evt.pointerId);
                // Prevent clicking things on the map while dragging
                evt.StopPropagation();
            }, TrickleDown.TrickleDown);

            newButton.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }

                if (newButton.HasPointerCapture(evt.pointerId))
                {
                    newButton.ReleasePointer(evt.pointerId);
                }

                FinishBuildingDrag();

                evt.StopPropagation();
            });

            buttonContainer.Add(newButton);
        }
    }

    private void BeginBuildingDrag(Building selectedBuilding)
    {
        if (selectedBuilding == null)
        {
            Debug.LogWarning("Selected building is null.", this);
            return;
        }

        if (selectedBuilding.prefab == null)
        {
            Debug.LogWarning("Selected building has no prefab assigned.", this);
            return;
        }

        if (currentBuilding != null)
        {
            Destroy(currentBuilding);
        }

        currentBuilding = Instantiate(selectedBuilding.prefab);
        isDraggingBuilding = true;
        SetBuildingCollidersEnabled(currentBuilding, false);

        SetBuildingSorting(currentBuilding, "Buildings", 10);

        UpdateBuildingPosition();
    }

    private void FinishBuildingDrag()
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

    private void CancelBuildingDrag()
    {
        if (currentBuilding != null)
        {
            Destroy(currentBuilding);
        }

        currentBuilding = null;
        isDraggingBuilding = false;
        canPlace = false;
    }

    private void UpdateBuildingPosition()
    {
        canPlace = false;

        if (currentBuilding == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            Debug.LogError("Main Camera is not assigned.", this);
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        float CameraDistance = Mathf.Abs(mainCamera.transform.position.z);

        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                mouseScreenPosition.x,
                mouseScreenPosition.y,
                CameraDistance
            )
        );

        mouseWorldPosition.z = 0f;
        lastValidPosition = SnapToGrid(mouseWorldPosition);
        currentBuilding.transform.position = lastValidPosition;
        if (IsValidPlacement(lastValidPosition)) canPlace = true;
        else canPlace = false;
    }

    private Vector3 SnapToGrid(Vector3 position)
    {
        if (gridSize <= 0)
        {
            return position;
        }

        position.x = Mathf.Round(position.x / gridSize) * gridSize;
        position.y = Mathf.Round(position.y / gridSize) * gridSize;
        position.z = 0f;

        return position;
    }

    private bool IsValidPlacement(Vector3 position)
    {
        if (mapGenerator == null)
        {
            return false;
        }

        float minX = 0;
        float maxX = mapGenerator.MapWorldWidth * gridSize;
        float minY = -mapGenerator.MapWorldHeight * gridSize;
        float maxY = 0;

        if (position.x < minX || position.x > maxX || position.y < minY || position.y > maxY)
        {
            return false;
        }

        if (mapGenerator.GetTile((int)(position.x / gridSize), (int)(-position.y / gridSize)) is char tile)
        {
            if (invalidTiles.Contains(tile))
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        Collider2D hit = Physics2D.OverlapBox(position, new Vector2(gridSize * 0.9f, gridSize * 0.9f), 0);
        if (hit != null)
        {
            return false;
        }

        return true;
    }

    private void SetBuildingCollidersEnabled(GameObject obj, bool enabled)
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
    private void SetBuildingSorting(GameObject obj, string layerName, int order)
    {
        if (obj == null) return;

        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingLayerName = layerName;
            sr.sortingOrder = order;
        }
    }
}