using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections.Generic;
using TheConquerors.Client.Data;

public class BuildingsUI : MonoBehaviour
{
    [Header("UI")]
    public UIDocument uiDocument;

    [SerializeField] private string buildingButtonContainer = "BuildingButtons";

    // Pop Up
    private static VisualElement menuPanel;
    private static Button toggleMenuButton;
    public static Vector2 ClosedOffset = new Vector2(0, 0);
    public static Vector2 OpenOffset = new Vector2(0, -550);
    private static bool isMenuOpen = false;

    private void Start()
    {
        CreateBuildingButtons();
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

        foreach (var (k, v) in GameData.buildingDataMap)
        {
            GameObject buildingData = Resources.Load<GameObject>(v.prefabPath);
            if (buildingData == null) continue;
            Button newButton = new Button();
            newButton.text = "";
            if (buildingData != null && buildingData != null)
            {
                // For making button
                SpriteRenderer sr = buildingData.GetComponentInChildren<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    newButton.style.backgroundImage = new StyleBackground(sr.sprite);
                    newButton.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));

                    float spriteWidth = sr.sprite.rect.width;
                    float spriteHeight = sr.sprite.rect.height;
                    float uiScale = 2f; // Button Size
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
                    Debug.LogWarning($"Prefab for {buildingData} is missing a SpriteRenderer!");
                }
            }

            // Begin building dragging using left mouse
            newButton.RegisterCallback<PointerDownEvent>(evt =>
            {
                // Left mouse button
                if (evt.button != 0) return;

                // Pass building ID to BuildingController when button is clicked
                BuildingController.SetCurrentBuildingID(k);
                BuildingController.BeginBuildingDrag(buildingData);

                // Set pointer to stay at button until release
                newButton.CapturePointer(evt.pointerId);

                // Prevent clicking things on the map while dragging
                evt.StopPropagation();
            }, TrickleDown.TrickleDown);

            // Stop dragging and attempt to place building
            newButton.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0) return;
                if (newButton.HasPointerCapture(evt.pointerId)) newButton.ReleasePointer(evt.pointerId);

                BuildingController.FinishBuildingDrag();
                evt.StopPropagation();
            });

            buttonContainer.Add(newButton);
        }
    }

    public static void SetBuildingSorting(GameObject obj, string layerName, int order)
    {
        if (obj == null) return;

        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingLayerName = layerName;
            sr.sortingOrder = order;
        }
    }

    // Pop Up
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
        if (toggleMenuButton != null) toggleMenuButton.clicked -= ToggleMenu;
    }

    public static void ToggleMenu()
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