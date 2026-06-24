using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;

[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    private UIDocument uiDocument;
    private TextField nameInputField;
    private Button loginButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        nameInputField = root.Q<TextField>("Username");
        loginButton = root.Q<Button>("LoginButton");

        if (loginButton != null)
        {
            loginButton.clicked += OnLoginButtonClicked;
        }
    }

    private void OnDisable()
    {
        if (loginButton != null)
        {
            loginButton.clicked -= OnLoginButtonClicked;
        }
    }

    private void OnLoginButtonClicked()
    {
        // Read the text from the box
        string typedName = nameInputField.value;

        // Safety check: Don't start with a blank name
        if (string.IsNullOrWhiteSpace(typedName))
        {
            Debug.LogWarning("Player tried to log in without a name!");
            // TODO: use your PopUpManager here to say "Please enter a name!"
            return;
        }

        Debug.Log($"Logging in as: {typedName}");

        // Send the packet to your PacketRouter
        GameClientManager.client.SendPacket(new PlayerLoginReq
        {
            PlayerName = typedName
        });
    }
}