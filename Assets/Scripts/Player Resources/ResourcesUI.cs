using UnityEngine;
using UnityEngine.UIElements;

public class ResourcesUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private Label goldLabel;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        goldLabel = root.Q<Label>("GoldLabel");
        ResourcesManager.OnGoldChanged += UpdateGoldDisplay;
    }

    //Safety for when destroyed
    private void OnDisable()
    {
        ResourcesManager.OnGoldChanged -= UpdateGoldDisplay;
    }

    private void UpdateGoldDisplay(int newGoldAmount)
    {
        if (goldLabel != null)
        {
            goldLabel.text = $"{newGoldAmount}";
        }
    }
}
