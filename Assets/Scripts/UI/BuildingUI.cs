using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using TheConquerors.Client.Data;
using TheConquerors.Shared.Network;

public class BuildingUI : MonoBehaviour
{
    [Header("UI")]
    public UIDocument uiDocument;
    public Sprite coinSprite;

    [SerializeField] private string buildingButtonContainer = "BuildingButtons";

    // Pop Up
    private static VisualElement menuPanel;
    private static Button toggleMenuButton;
    public static UnityEngine.Vector2 ClosedOffset = new UnityEngine.Vector2(0, 0);
    public static UnityEngine.Vector2 OpenOffset = new UnityEngine.Vector2(0, -550);
    private static bool isMenuOpen = false;
    private List<Label> costLabels = new List<Label>();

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
        ScrollView buttonContainer = root.Q<ScrollView>(buildingButtonContainer);

        if (buttonContainer == null)
        {
            Debug.LogError("Could not find a VisualElement named '" + buildingButtonContainer + "'.", this);
            return;
        }

        buttonContainer.contentContainer.style.flexDirection = FlexDirection.Row;
        buttonContainer.contentContainer.style.flexWrap = Wrap.Wrap;
        buttonContainer.contentContainer.style.justifyContent = Justify.FlexStart;
        buttonContainer.Clear();

        foreach (var (k, v) in GameData.buildingDataMap)
        {
            if (v.isPlayerCannotBuild) continue;

            GameObject buildingPrefab = Resources.Load<GameObject>(v.prefabPath);
            if (buildingPrefab == null) continue;
            Button newButton = new Button();
            newButton.text = v.name;
            newButton.style.color = new StyleColor(Color.white);
            newButton.style.fontSize = 22;
            newButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            uint baseCost = GameData.buildingDataMap[k].cost;
            // Create a container for the button and cost label
            VisualElement buildingCell = new VisualElement();
            buildingCell.style.flexDirection = FlexDirection.Column;
            buildingCell.style.alignItems = Align.Center;
            buildingCell.style.marginRight = 5;
            buildingCell.style.marginBottom = 5;

            if (buildingPrefab != null)
            {
                // For making button
                SpriteRenderer sr = buildingPrefab.GetComponentInChildren<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    newButton.style.backgroundImage = new StyleBackground(sr.sprite);
                    newButton.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));

                    float spriteWidth = 120f;
                    float spriteHeight = 120f;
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
                    Debug.LogWarning($"Prefab for {buildingPrefab} is missing a SpriteRenderer!");
                }

                VisualElement costContainer = new VisualElement();
                costContainer.style.flexDirection = FlexDirection.Row;
                costContainer.style.alignItems = Align.Center;
                VisualElement goldIcon = new VisualElement();

                if (coinSprite != null)
                {
                    goldIcon.style.backgroundImage = new StyleBackground(coinSprite);
                    goldIcon.style.width = 54;
                    goldIcon.style.height = 48;
                }

                Label costLabel = new Label();
                costLabel.text = baseCost.ToString();
                costLabel.style.color = new StyleColor(Color.white);
                costLabel.style.fontSize = 16;

                costContainer.Add(costLabel);
                costContainer.Add(goldIcon);
                buildingCell.Add(newButton);
                buildingCell.Add(costContainer);
            }

            // Begin building dragging using left mouse
            newButton.RegisterCallback<PointerDownEvent>(evt =>
            {
                // Left mouse button
                if (evt.button != 0) return;

                // Check if have enough gold
                if (GameClientManager.client.session.player.IsCanAfford(PlayerPropType.Coin, baseCost))
                {
                    // Pass building ID to BuildingController when button is clicked
                    BuildingController.BeginBuildingDrag(k);

                    // Set pointer to stay at button until release
                    newButton.CapturePointer(evt.pointerId);

                    // Prevent clicking things on the map while dragging
                    evt.StopPropagation();
                }
                else
                {
                    PopUpManager.Instance.ShowWarning(Retcode.InsufficientResource);
                    Debug.LogWarning("Not enough gold to by this building!");
                }
            }, TrickleDown.TrickleDown);

            // Stop dragging and attempt to place building
            newButton.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0) return;
                if (newButton.HasPointerCapture(evt.pointerId)) newButton.ReleasePointer(evt.pointerId);

                BuildingController.FinishBuildingDrag();
                evt.StopPropagation();
            });

            buttonContainer.Add(buildingCell);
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