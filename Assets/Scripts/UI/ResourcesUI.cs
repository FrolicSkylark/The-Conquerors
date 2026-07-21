using UnityEngine;
using UnityEngine.UIElements;

public class ResourcesUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private static Label goldLabel;
    private static Label UsernameLabel;
    private static Label WorldIdLabel;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        goldLabel = root.Q<Label>("GoldLabel");
        UsernameLabel = root.Q<Label>("UsernameLabel");
        WorldIdLabel = root.Q<Label>("WorldIdLabel");

        UsernameLabel.text = $"Username: {GameClientManager.client?.session?.playerName ?? "Unknown"}";
        WorldIdLabel.text = $"World ID: {GameClientManager.client?.session?.worldId ?? 0}";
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
