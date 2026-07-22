using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public class MainMenuUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private TextField nameInputField;
    private TextField worldIdInputField;
    private Button EnterGameButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        nameInputField = root.Q<TextField>("Username");
        EnterGameButton = root.Q<Button>("EnterGame");

        if (EnterGameButton != null)
        {
            EnterGameButton.clicked += OnEnterGameButtonClicked;
        }
    }

    private void OnDisable()
    {
        if (EnterGameButton != null)
        {
            EnterGameButton.clicked -= OnEnterGameButtonClicked;
        }
    }

    private void OnEnterGameButtonClicked()
    {
        // Read the text from the box
        string typedName = nameInputField.value;

        // Don't start with a blank name
        if (string.IsNullOrWhiteSpace(typedName) || typedName.Length > 10)
        {
            Debug.LogWarning("Player tried to create a world without a name or with a name that is too long!");
            PopUpManager.Instance.ShowWarning(Retcode.NoUsername);
            return;
        }

        Debug.Log($"Adding player as: {typedName}");

        // Send the packet to PacketRouter
        GameClientManager.client.SendPacket(new PlayerLoginReq
        {
            PlayerName = typedName,
        });
    }

    public static void LoadWorldMenu()
    {
        SceneManager.LoadScene("WorldMenu");
    }
}