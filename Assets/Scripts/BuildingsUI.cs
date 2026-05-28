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

    private GameObject currentBuilding;
    private bool isDraggingBuilding;
    private bool canPlace;
    private Vector3 lastValidPosition;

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

        canPlace = true;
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