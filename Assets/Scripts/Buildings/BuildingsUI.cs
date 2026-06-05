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

    [Header("Map Boundaries")]
    public MapGenerator mapGenerator;

    private GameObject currentBuilding;
    public bool isDraggingBuilding;
    private bool canPlace;
    private Vector3 lastValidPosition;
    public List<char> invalidTiles;

    // Pop Up
    private VisualElement menuPanel;
    private Button toggleMenuButton;
    public Vector2 ClosedOffset = new Vector2(0, 0);
    public Vector2 OpenOffset = new Vector2(0, -550);
    private bool isMenuOpen = false;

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
                    float uiScale = 2f; //Button Size
                    newButton.style.width = spriteWidth * uiScale;
                    newButton.style.height = spriteHeight * uiScale;
                    newButton.style.marginLeft = 15;
                    newButton.style.marginRight = 15;
                    newButton.style.marginTop = 15;
                    newButton.style.marginBottom = 15;
                    newButton.style.position = Position.Relative;
                    newButton.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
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

        BuildingsLogic logic = selectedBuilding.prefab.GetComponent<BuildingsLogic>();

        if (logic != null)
        {
            // Copy the rules from the prefab into our UI's memory!
            invalidTiles = logic.invalidTiles;
        }

        ToggleMenu();
        currentBuilding = Instantiate(selectedBuilding.prefab);
        isDraggingBuilding = true;
        SetBuildingCollidersEnabled(currentBuilding, false);

        SetBuildingSorting(currentBuilding, "Buildings", 9);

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
        if (mapGenerator.tileSize <= 0)
        {
            return position;
        }

        position.x = Mathf.Round(position.x / mapGenerator.tileSize) * mapGenerator.tileSize;
        position.y = Mathf.Round(position.y / mapGenerator.tileSize) * mapGenerator.tileSize;
        position.z = 0f;

        return position;
    }

    public bool IsValidPlacement(Vector3 position)
    {
        if (mapGenerator == null)
        {
            return false;
        }

        float minX = 0;
        float maxX = mapGenerator.MapWorldWidth * mapGenerator.tileSize;
        float minY = -mapGenerator.MapWorldHeight * mapGenerator.tileSize;
        float maxY = 0;

        if (position.x < minX || position.x > maxX || position.y < minY || position.y > maxY)
        {
            return false;
        }

        if (mapGenerator.GetTile((int)(position.x / mapGenerator.tileSize), (int)(-position.y / mapGenerator.tileSize)) is char tile)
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

        Collider2D hit = Physics2D.OverlapBox(position, new Vector2(mapGenerator.tileSize * 0.9f, mapGenerator.tileSize * 0.9f), 0);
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

    //Pop Up
    private void OnEnable()
    {
        if (uiDocument == null)
        {
            Debug.LogError("UIDocument is missing in the Inspector!");
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;
        menuPanel = root.Q<VisualElement>(buildingButtonContainer);
        toggleMenuButton = root.Q<Button>("ToggleMenuButton");

        if (menuPanel != null)
        {
            menuPanel.style.display = DisplayStyle.Flex;
            isMenuOpen = false;
        }

        if (toggleMenuButton != null)
        {
            toggleMenuButton.clicked += ToggleMenu;

            toggleMenuButton.style.translate = new Translate(
                new Length(ClosedOffset.x),
                new Length(ClosedOffset.y)
            );

            toggleMenuButton.style.translate = new Translate(
                new Length(ClosedOffset.x),
                new Length(ClosedOffset.y)
            );
        }
    }

    private void OnDisable()
    {
        if (toggleMenuButton != null)
        {
            toggleMenuButton.clicked -= ToggleMenu;
        }
    }

    private void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;

        if (isMenuOpen)
        {
            menuPanel.style.translate = new Translate(
                new Length(OpenOffset.x),
                new Length(OpenOffset.y)
            );

            toggleMenuButton.style.translate = new Translate(
                new Length(OpenOffset.x),
                new Length(OpenOffset.y)
            );
        }
        else
        {
            menuPanel.style.translate = new Translate(
                new Length(ClosedOffset.x),
                new Length(ClosedOffset.y)
            );
            toggleMenuButton.style.translate = new Translate(
                new Length(ClosedOffset.x),
                new Length(ClosedOffset.y)
            );
        }
    }
}