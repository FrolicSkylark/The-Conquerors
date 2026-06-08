using UnityEngine;
using UnityEngine.UIElements;

public class TroopsMenu : MonoBehaviour
{
    public UIDocument uiDocument;
    public Camera mainCamera;
    private VisualElement troopMenu;
    private SliderInt slider;
    private VisualElement menuWrapper;
    private BuildingsLogic SelectedBuilding;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Start()
    {
        if (uiDocument == null)
        {
            Debug.LogError("TroopsMenu: No UIDocument assigned!");
        }
        menuWrapper.style.display = DisplayStyle.None;
    }

    private void OnEnable()
    {
        if (menuWrapper != null) menuWrapper.style.display = DisplayStyle.None;

        VisualElement root = uiDocument.rootVisualElement;
        menuWrapper = root.Q<VisualElement>("MenuWrapper");
        troopMenu = root.Q<VisualElement>("TroopMenu");
        slider = root.Q<SliderInt>("Slider");
        slider.showInputField = true;
        BuildingsLogic.OnBuildingSelected += ShowBuildingMenu;
        BuildingsLogic.OnBuildingDeselected += HideBuildingMenu;
    }

    private void OnDisable()
    {
        BuildingsLogic.OnBuildingSelected -= ShowBuildingMenu;
        BuildingsLogic.OnBuildingDeselected -= HideBuildingMenu;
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

    private void ShowBuildingMenu(BuildingsLogic building)
    {
        SelectedBuilding = building;
        menuWrapper.style.display = DisplayStyle.Flex;
        troopMenu.Clear();

        for (int i = 0; i < building.spawnableUnits.Count; i++)
        {
            int unitIndex = i;
            GameObject troopPrefab = building.spawnableUnits[i];
            Button newButton = new Button();
            SpriteRenderer sr = troopPrefab.GetComponentInChildren<SpriteRenderer>();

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
                int amountToSpawn = slider != null ? slider.value : 1;
                SelectedBuilding.StartSpawningUnit(unitIndex, amountToSpawn);
                HideBuildingMenu();
            };

            troopMenu.Add(newButton);
        }
    }

    private void HideBuildingMenu()
    {
        SelectedBuilding = null;
        if (menuWrapper != null) menuWrapper.style.display = DisplayStyle.None;
    }
}