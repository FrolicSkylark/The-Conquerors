using UnityEngine;
using UnityEngine.UIElements;

public class ResourcesUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private static Label goldLabel;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        goldLabel = root.Q<Label>("GoldLabel");
    }

    //Safety for when destroyed
    private void OnDisable()
    {
    }

    public static void UpdateGoldDisplay(int newGoldAmount)
    {
        if (goldLabel != null) goldLabel.text = $"{newGoldAmount}";
    }
}
