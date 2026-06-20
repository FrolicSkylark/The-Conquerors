using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Client.Data;
using System.Collections.Generic;

public class TroopsMenuUI : MonoBehaviour
{
    public UIDocument uiDocument;
    public Camera mainCamera;
    public Sprite coinSprite;
    private VisualElement troopMenu;
    private SliderInt slider;
    private VisualElement menuWrapper;
    private BuildingSpawn SelectedBuilding;
    private List<Label> costLabels = new List<Label>();

    private void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    private void Start()
    {
        if (uiDocument == null) Debug.LogError("TroopsMenu: No UIDocument assigned!");
        menuWrapper.style.display = DisplayStyle.None;
    }

    private void OnEnable()
    {
        VisualElement root = uiDocument.rootVisualElement;
        menuWrapper = root.Q<VisualElement>("MenuWrapper");
        troopMenu = root.Q<VisualElement>("TroopMenu");
        slider = root.Q<SliderInt>("Slider");

        if (slider != null) slider.showInputField = true;
        if (menuWrapper != null) menuWrapper.style.display = DisplayStyle.None;

        BuildingSpawn.OnBuildingSelected += ShowBuildingMenu;
        BuildingSpawn.OnBuildingDeselected += HideBuildingMenu;
    }

    private void OnDisable()
    {
        BuildingSpawn.OnBuildingSelected -= ShowBuildingMenu;
        BuildingSpawn.OnBuildingDeselected -= HideBuildingMenu;
    }

    private void LateUpdate()
    {
        if (SelectedBuilding != null && menuWrapper.style.display == DisplayStyle.Flex)
        {
            Vector2 panelPosition = RuntimePanelUtils.CameraTransformWorldToPanel(
                menuWrapper.panel,
                SelectedBuilding.transform.position,
                mainCamera
            );

            float menuWidth = menuWrapper.layout.width;
            menuWrapper.style.left = panelPosition.x - (menuWidth / 2f);
            menuWrapper.style.top = panelPosition.y - 130f;
        }
    }

    private void UpdateAllCosts(int multiplier)
    {
        if (SelectedBuilding == null) return;

        for (int i = 0; i < costLabels.Count; i++)
        {
            uint unitID = SelectedBuilding.spawnableUnitsID[i];
            float baseCost = GameData.troopDataMap[unitID].cost;

            costLabels[i].text = (baseCost * multiplier).ToString();
        }
    }

    private void OnSliderMoved(ChangeEvent<int> evt)
    {
        UpdateAllCosts(evt.newValue);
    }

    private void ShowBuildingMenu(BuildingSpawn building)
    {
        SelectedBuilding = building;
        menuWrapper.style.display = DisplayStyle.Flex;

        if (slider != null)
        {
            slider.UnregisterValueChangedCallback(OnSliderMoved);
            slider.RegisterValueChangedCallback(OnSliderMoved);
        }

        troopMenu.Clear();
        costLabels.Clear();
        int currentMultiplier = slider != null ? slider.value : 1;

        foreach (uint unitId in building.spawnableUnitsID)
        {
            uint baseCost = GameData.troopDataMap[unitId].cost;
            GameObject troopPrefab = Resources.Load<GameObject>(GameData.troopDataMap[unitId].prefabPath);
            Button newButton = new Button();
            SpriteRenderer sr = troopPrefab.GetComponentInChildren<SpriteRenderer>();

            // Create a container for the button and cost label
            VisualElement troopCell = new VisualElement();
            troopCell.style.flexDirection = FlexDirection.Column;
            troopCell.style.alignItems = Align.Center;
            troopCell.style.marginRight = 5;
            troopCell.style.marginBottom = 5;

            if (sr != null)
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
                newButton.text = troopPrefab.name;
            }

            newButton.clicked += () =>
            {
                uint amountToSpawn = slider != null ? (uint)slider.value : 1;
                uint totalCost = baseCost * amountToSpawn;

                if (GameClientManager.client.session.player.IsCanAfford(TheConquerors.Client.Game.Enum.ResourceType.COIN, totalCost))
                {
                    // Send request to server (ability system)
                    //ResourcesManager.Instance.SpendGold(totalCost);
                    SelectedBuilding.StartSpawningUnit(unitId, amountToSpawn);
                    HideBuildingMenu();
                }
                else
                {
                    Debug.LogWarning("Not enough gold to spawn these troops!");
                }
            };

            //Show troop cost below the button
            VisualElement costContainer = new VisualElement();
            costContainer.style.flexDirection = FlexDirection.Row;
            costContainer.style.alignItems = Align.Center;

            VisualElement goldIcon = new VisualElement();
            if (coinSprite != null)
            {
                goldIcon.style.backgroundImage = new StyleBackground(coinSprite);
                goldIcon.style.width = 36;
                goldIcon.style.height = 32;
            }

            Label costLabel = new Label();
            costLabel.text = (baseCost * currentMultiplier).ToString();
            costLabel.style.color = new StyleColor(Color.white);
            costLabel.style.fontSize = 16;

            costContainer.Add(costLabel);
            costLabels.Add(costLabel);
            costContainer.Add(goldIcon);
            troopCell.Add(newButton);
            troopCell.Add(costContainer);
            troopMenu.Add(troopCell);
        }
    }

    private void HideBuildingMenu()
    {
        SelectedBuilding = null;
        if (menuWrapper != null) menuWrapper.style.display = DisplayStyle.None;
    }
}